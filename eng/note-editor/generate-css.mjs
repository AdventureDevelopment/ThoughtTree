import { createRequire } from "node:module";
import { readFileSync, writeFileSync } from "node:fs";

const { chromium } = createRequire(import.meta.url)("playwright");
const bundle = readFileSync(new URL("../../src/ThoughtTree.Client/wwwroot/js/note-editor.js", import.meta.url), "utf8");
const sheetPath = new URL("../../src/ThoughtTree.Client/wwwroot/css/codemirror.css", import.meta.url);
const sample = "# Heading\n\n**bold** *italic* ~~gone~~ `code` [link](https://example.org) ![picture](https://example.org/p.png)\n\n- one\n  - two\n1. first\n> quote\n\n| a | b |\n| --- | --- |\n| 1 | 2 |\n";

const browser = await chromium.launch();
const page = await browser.newPage();
const origin = "http://bundle.invalid";
const html = `<div id="reader"></div><div id="host"></div><script type="module">
import { mount } from "./note-editor.js";
mount(document.getElementById("host"), document.getElementById("reader"), ${JSON.stringify(sample)}, { label: "Note", placeholder: "Write", picture: "Picture" });
window.mounted = true;
</script>`;
await page.route(`${origin}/**`, (route) => route.fulfill(route.request().url().endsWith(".js")
  ? { contentType: "text/javascript", body: bundle }
  : { contentType: "text/html", body: html }));
page.on("pageerror", (error) => console.error(error));
await page.goto(`${origin}/`);
await page.waitForFunction(() => window.mounted);
await page.focus(".cm-content");
const rules = await page.evaluate(() => globalThis[Symbol.for("static-style-mod")].flatMap((module) => module.rules));
writeFileSync(sheetPath, `${rules.join("\n")}\n`);
console.log(`codemirror.css: ${rules.length} rules`);
await browser.close();
