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
import threading
import unittest

ROOT = pathlib.Path(sys.argv.pop(1) if len(sys.argv) > 1 else ".").resolve()
sys.path.insert(0, str(ROOT / "eng" / "deploy"))
import preview_index  # noqa: E402

HOST = "brave-rock-0a31ba70f-pr7.eastus2.4.azurestaticapps.net"
ATTACK = '<script>alert(1)</script><img src=x onerror=alert(2)> "quoted" \'single\' & [link](https://evil.example) https://evil.example/raw'


def entry(**changes):
    preview = {"number": 7, "heading": "Add a thing", "host": HOST, "screenshots": False, "instructions": "Open it.\nTap the button."}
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
        found = preview_index.previews(environments, api=self.api(pulls), probe=lambda host: True)
        self.assertEqual(found, [{"number": 7, "heading": "Seven", "host": HOST, "screenshots": True, "instructions": "Tap"}])

    def test_no_probe_for_an_address_outside_the_domain(self):
        probed = []
        pulls = {"/pulls/7": {"state": "open", "title": "Seven", "body": None}}
        found = preview_index.previews([{"name": "pr7", "hostname": "evil.example"}], api=self.api(pulls),
                                       probe=lambda host: probed.append(host) or True)
        self.assertEqual(probed, [])
        self.assertFalse(found[0]["screenshots"])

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


if __name__ == "__main__":
    unittest.main(verbosity=1)
