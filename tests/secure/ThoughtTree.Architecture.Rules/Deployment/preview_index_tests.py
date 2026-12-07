"""Tests of eng/deploy/preview_index.py (ADR-046): the index of open previews runs with the preview identity and
shows pull request headings and descriptions, which are untrusted text. These tests pin that the text is escaped,
cut to its limit, never turned into a link, and that the page's policy allows no script and no unhashed style.

No network: the GitHub API and the screenshots probe are replaced by recorded answers; the redirect test uses a
server on the loopback address. Run by
PreviewIndexScriptRules.cs (dotnet test) as
  python3 -I tests/secure/ThoughtTree.Architecture.Rules/Deployment/preview_index_tests.py <repository root>
"""

import base64
import hashlib
import http.server
import pathlib
import re
import sys
import tempfile
import threading
import unittest

ROOT = pathlib.Path(sys.argv.pop(1) if len(sys.argv) > 1 else ".").resolve()
sys.path.insert(0, str(ROOT / "eng" / "deploy"))
import preview_index  # noqa: E402

HOST = "brave-rock-0a31ba70f-pr7.eastus2.4.azurestaticapps.net"
BASELINE_HOST = "calm-water-0b12cd34e.6.azurestaticapps.net"
def actions_deployment(number, ref="main"):
    return {"id": number, "ref": ref, "creator": {"login": "ProductOwnerRole"}, "performed_via_github_app": {"slug": "github-actions"}}


MAIN = "0123456789abcdef0123456789abcdef01234567"
BASE = "fedcba9876543210fedcba9876543210fedcba98"
ATTACK = '<script>alert(1)</script><img src=x onerror=alert(2)> "quoted" \'single\' & [link](https://evil.example) https://evil.example/raw'


def entry(**changes):
    preview = {"number": 7, "heading": "Add a thing", "host": HOST, "screenshots": False, "instructions": "Open it.\nTap the button.",
               "base": BASE}
    preview.update(changes)
    return preview


def links(page):
    return re.findall(r'href="([^"]*)"', page)


class Escaping(unittest.TestCase):
    def test_a_heading_with_markup_is_shown_as_text(self):
        page = preview_index.render([entry(heading=ATTACK)])
        self.assertNotIn("<script>", page)
        self.assertNotIn("<img", page)
        self.assertIn("&lt;script&gt;alert(1)&lt;/script&gt;", page)
        self.assertIn("&quot;quoted&quot; &#x27;single&#x27; &amp;", page)

    def test_instructions_with_markup_are_shown_as_text(self):
        page = preview_index.render([entry(instructions=ATTACK)])
        self.assertNotIn("<script>", page)
        self.assertNotIn("<img", page)
        self.assertIn("&lt;img src=x onerror=alert(2)&gt;", page)

    def test_no_link_comes_from_pull_request_text(self):
        page = preview_index.render([entry(heading=ATTACK, instructions=ATTACK)])
        self.assertEqual(links(page), [f"https://{HOST}/"])

    def test_the_screenshots_link_is_built_from_the_preview_address(self):
        page = preview_index.render([entry(screenshots=True)])
        self.assertEqual(links(page), [f"https://{HOST}/", f"https://{HOST}/screenshots/index.html"])

    def test_an_address_outside_the_static_web_apps_domain_gets_no_link(self):
        for host in ("evil.example", f"{HOST}.evil.example", 'x.azurestaticapps.net" onclick="a', "", "a/b.azurestaticapps.net"):
            page = preview_index.render([entry(host=host, screenshots=True)])
            self.assertEqual(links(page), [], host)
            self.assertIn("Address not known", page)

    def test_control_characters_are_removed(self):
        page = preview_index.render([entry(heading="a\x00b\x1bc\x7fd")])
        self.assertIn("#7 abcd", page)

    def test_a_long_heading_and_long_instructions_are_cut(self):
        page = preview_index.render([entry(heading="h" * 500, instructions="i" * 5000)])
        self.assertIn("h" * preview_index.MAX_HEADING + "…", page)
        self.assertNotIn("h" * (preview_index.MAX_HEADING + 1), page)
        self.assertIn("i" * preview_index.MAX_INSTRUCTIONS + "…", page)
        self.assertNotIn("i" * (preview_index.MAX_INSTRUCTIONS + 1), page)

    def test_the_limit_applies_before_escaping_so_an_entity_is_never_cut(self):
        page = preview_index.render([entry(heading="&" * 500)])
        self.assertIn("&amp;" * preview_index.MAX_HEADING + "…", page)


class TestSection(unittest.TestCase):
    def test_the_section_under_its_heading_is_taken_up_to_the_next_heading(self):
        body = "## What and why\nx\n\n## How to test the preview\n\n1. Open it\n### Detail\n2. Tap\n\n## Kind of change\n- [x] Feature\n"
        self.assertEqual(preview_index.test_section(body), "1. Open it\n### Detail\n2. Tap")

    def test_the_template_comment_alone_counts_as_missing(self):
        body = "## How to test the preview\r\n\r\n<!-- Short steps -->\r\n\r\n## Kind of change\r\n"
        self.assertEqual(preview_index.test_section(body), "")
        page = preview_index.render([entry(instructions=preview_index.test_section(body))])
        self.assertIn("No test instructions", page)

    def test_an_unclosed_comment_hides_the_rest(self):
        self.assertEqual(preview_index.test_section("## How to test the preview\nstep\n<!-- open"), "step")

    def test_a_description_without_the_section_or_without_text(self):
        self.assertEqual(preview_index.test_section("## What and why\nx"), "")
        self.assertEqual(preview_index.test_section(None), "")


class Policy(unittest.TestCase):
    def test_the_page_allows_no_script_and_only_its_own_style_by_hash(self):
        page = preview_index.render([entry()])
        style = re.search(r"<style>(.*?)</style>", page, re.DOTALL).group(1)
        digest = base64.b64encode(hashlib.sha256(style.encode("utf-8")).digest()).decode("ascii")
        policy = preview_index.config()["globalHeaders"]["Content-Security-Policy"]
        self.assertTrue(policy.startswith("default-src 'self'"))
        self.assertIn("script-src 'none'", policy)
        self.assertIn(f"style-src 'sha256-{digest}'", policy)
        self.assertNotIn("unsafe", policy)
        self.assertNotIn("<script", page)

    def test_headers_come_only_from_global_headers_and_sign_in_is_off(self):
        settings = preview_index.config()
        self.assertEqual(settings["globalHeaders"]["Referrer-Policy"], "no-referrer")
        self.assertTrue(all("headers" not in route for route in settings["routes"]))
        self.assertEqual({route["route"] for route in settings["routes"] if route["statusCode"] == 404},
                         {"/.auth/login/github", "/.auth/login/aad"})


class Previews(unittest.TestCase):
    def api(self, pulls):
        return lambda path: pulls[path]

    def test_only_open_pull_requests_with_a_preview_name_are_listed(self):
        environments = [
            {"name": "default", "hostname": "brave-rock-0a31ba70f.eastus2.4.azurestaticapps.net"},
            {"name": "pr7", "hostname": HOST},
            {"name": "pr8", "hostname": "x-pr8.eastus2.4.azurestaticapps.net"},
            {"name": "pr07", "hostname": HOST},
            {"name": "pr9/../1", "hostname": HOST},
        ]
        pulls = {
            "/pulls/7": {"state": "open", "title": "Seven", "body": "## How to test the preview\nTap"},
            "/pulls/8": {"state": "closed", "title": "Eight", "body": ""},
        }
        found = preview_index.previews(environments, api=self.api(pulls), probe=lambda host: True, read_base=lambda host: BASE)
        self.assertEqual(found, [{"number": 7, "heading": "Seven", "host": HOST, "screenshots": True, "instructions": "Tap",
                                  "base": BASE}])

    def test_no_probe_for_an_address_outside_the_domain(self):
        probed = []
        pulls = {"/pulls/7": {"state": "open", "title": "Seven", "body": None}}
        found = preview_index.previews([{"name": "pr7", "hostname": "evil.example"}], api=self.api(pulls),
                                       probe=lambda host: probed.append(host) or True,
                                       read_base=lambda host: probed.append(host) or BASE)
        self.assertEqual(probed, [])
        self.assertFalse(found[0]["screenshots"])
        self.assertEqual(found[0]["base"], "")

    def test_an_empty_list_says_so(self):
        self.assertIn("No open pull request has a preview.", preview_index.render([]))


class ScreenshotsProbe(unittest.TestCase):
    def test_a_page_of_its_own_counts(self):
        answers = {f"https://{HOST}/screenshots/index.html": (200, b"shots"), f"https://{HOST}/": (200, b"app")}
        self.assertTrue(preview_index.has_screenshots(HOST, get=answers.get))

    def test_the_start_page_served_for_an_unknown_path_does_not_count(self):
        answers = {f"https://{HOST}/screenshots/index.html": (200, b"app"), f"https://{HOST}/": (200, b"app")}
        self.assertFalse(preview_index.has_screenshots(HOST, get=answers.get))

    def test_an_error_does_not_count(self):
        for status in (404, None):
            answers = {f"https://{HOST}/screenshots/index.html": (status, b""), f"https://{HOST}/": (200, b"app")}
            self.assertFalse(preview_index.has_screenshots(HOST, get=answers.get))

    def test_no_request_for_a_host_outside_the_domain(self):
        asked = []
        self.assertFalse(preview_index.has_screenshots("evil.example", get=lambda url: asked.append(url) or (200, b"x")))
        self.assertEqual(asked, [])

    def test_only_https_of_the_preview_host_is_asked(self):
        asked = []
        preview_index.has_screenshots(HOST, get=lambda url: asked.append(url) or (200, url.encode()))
        self.assertEqual(asked, [f"https://{HOST}/screenshots/index.html", f"https://{HOST}/"])

    def test_a_redirect_is_not_followed(self):
        class Redirect(http.server.BaseHTTPRequestHandler):
            def do_GET(self):
                self.send_response(302)
                self.send_header("Location", "http://127.0.0.1:1/elsewhere")
                self.end_headers()

            def log_message(self, *args):
                pass

        server = http.server.HTTPServer(("127.0.0.1", 0), Redirect)
        thread = threading.Thread(target=server.handle_request, daemon=True)
        thread.start()
        try:
            status, body = preview_index._get(f"http://127.0.0.1:{server.server_port}/screenshots/index.html")
        finally:
            thread.join(5)
            server.server_close()
        self.assertEqual((status, body), (None, b""))


class Baseline(unittest.TestCase):
    def test_the_baseline_links_the_test_site_and_names_main(self):
        page = preview_index.render([], baseline={"host": BASELINE_HOST, "main": MAIN})
        self.assertIn(f'Baseline: <a href="https://{BASELINE_HOST}/">main on the test site</a>', page)
        self.assertIn("main at <code>0123456</code>", page)
        self.assertEqual(links(page), [f"https://{BASELINE_HOST}/"])

    def test_the_baseline_comes_before_the_previews(self):
        page = preview_index.render([entry()], baseline={"host": BASELINE_HOST, "main": MAIN})
        self.assertEqual(links(page), [f"https://{BASELINE_HOST}/", f"https://{HOST}/"])

    def test_a_baseline_address_outside_the_static_web_apps_domain_gets_no_link(self):
        for host in ("evil.example", f"{BASELINE_HOST}.evil.example", 'x.azurestaticapps.net" onclick="a', ""):
            page = preview_index.render([], baseline={"host": host, "main": MAIN})
            self.assertEqual(links(page), [], host)
            self.assertIn("Baseline: main on the test site (address not known)", page)

    def test_a_commit_that_is_not_a_full_sha_is_not_shown(self):
        for commit in ("", "0123456", MAIN.upper(), MAIN + "0", "<b>" + MAIN[3:]):
            page = preview_index.render([entry(base=commit)], baseline={"host": BASELINE_HOST, "main": commit})
            self.assertIn("main at an unknown commit", page, commit)
            self.assertIn("built on main at an unknown commit", page, commit)
            self.assertNotIn("<b>", page)

    def test_without_a_baseline_the_page_has_no_baseline_line(self):
        self.assertNotIn("Baseline", preview_index.render([entry()]))

    def test_each_preview_names_the_main_commit_its_build_was_based_on(self):
        page = preview_index.render([entry()], baseline={"host": BASELINE_HOST, "main": MAIN})
        self.assertIn("built on main at <code>fedcba9</code>", page)


class BaselineSources(unittest.TestCase):
    def test_the_address_is_the_one_of_the_newest_successful_deployment(self):
        answers = {
            "/deployments?environment=test&ref=main&per_page=10": [actions_deployment(3), actions_deployment(2), actions_deployment(1)],
            "/deployments/3/statuses?per_page=1": [{"state": "in_progress", "environment_url": ""}],
            "/deployments/2/statuses?per_page=1": [{"state": "success", "environment_url": f"https://{BASELINE_HOST}"}],
            "/deployments/1/statuses?per_page=1": [{"state": "success", "environment_url": "https://old.azurestaticapps.net"}],
        }
        self.assertEqual(preview_index.baseline_host("test", "main", api=answers.__getitem__), BASELINE_HOST)

    def test_an_address_that_is_not_a_plain_https_site_address_is_not_taken(self):
        for url in ("http://" + BASELINE_HOST, f"https://{BASELINE_HOST}/path", f"https://user@{BASELINE_HOST}",
                    "https://evil.example", f"https://{BASELINE_HOST}:8443", f"https://{BASELINE_HOST}/?q=1", None):
            answers = {
                "/deployments?environment=test&ref=main&per_page=10": [actions_deployment(1)],
                "/deployments/1/statuses?per_page=1": [{"state": "success", "environment_url": url}],
            }
            self.assertEqual(preview_index.baseline_host("test", "main", api=answers.__getitem__), "", url)

    def test_no_deployment_means_no_address(self):
        answers = {"/deployments?environment=test&ref=main&per_page=10": []}
        self.assertEqual(preview_index.baseline_host("test", "main", api=answers.__getitem__), "")

    def test_an_environment_name_with_other_characters_is_refused(self):
        for name in ("test&ref=x", "a/b", "", "a b"):
            with self.assertRaises(SystemExit, msg=name):
                preview_index.baseline_host(name, "main", api=lambda path: self.fail(path))

    def test_main_is_the_head_of_the_default_branch(self):
        answers = {"": {"default_branch": "main"}, "/commits/main": {"sha": MAIN}}
        branch = preview_index.default_branch(api=answers.__getitem__)
        self.assertEqual(preview_index.main_commit(branch, api=answers.__getitem__), MAIN)

    def test_a_deployment_not_made_by_github_actions_from_the_branch_is_not_taken(self):
        answers = {
            "/deployments?environment=test&ref=main&per_page=10": [
                {"id": 4, "ref": "main", "creator": {"login": "github-actions[bot]"}},
                {"id": 3, "ref": "main", "creator": {"login": "someone"}, "performed_via_github_app": {"slug": "other-app"}},
                actions_deployment(2, ref="other"),
                {"id": 1, "ref": "main", "creator": None, "performed_via_github_app": None},
            ],
        }
        self.assertEqual(preview_index.baseline_host("test", "main", api=answers.__getitem__), "")


class BuildRecord(unittest.TestCase):
    def test_the_record_written_by_the_build_is_read_back_from_the_preview(self):
        with tempfile.TemporaryDirectory() as folder:
            preview_index.record_build(folder, BASE)
            written = (pathlib.Path(folder) / "preview-build.json").read_bytes()
        answers = {f"https://{HOST}/preview-build.json": (200, written)}
        self.assertEqual(preview_index.build_base(HOST, get=answers.get), BASE)

    def test_the_build_refuses_a_commit_that_is_not_a_full_sha(self):
        with tempfile.TemporaryDirectory() as folder:
            for commit in ("", "HEAD", "0123456", MAIN.upper()):
                with self.assertRaises(SystemExit, msg=commit):
                    preview_index.record_build(folder, commit)

    def test_a_missing_or_malformed_record_counts_as_unknown(self):
        for answer in ((404, b""), (None, b""), (200, b"<!doctype html>"), (200, b'{"mainCommit": "HEAD"}'),
                       (200, b'["x"]'), (200, b"\xff"), (200, b"[" * 100_000)):
            answers = {f"https://{HOST}/preview-build.json": answer}
            self.assertEqual(preview_index.build_base(HOST, get=answers.get), "", answer)

    def test_no_request_for_a_host_outside_the_domain(self):
        asked = []
        self.assertEqual(preview_index.build_base("evil.example", get=lambda url: asked.append(url) or (200, b"")), "")
        self.assertEqual(asked, [])


if __name__ == "__main__":
    unittest.main(verbosity=1)
