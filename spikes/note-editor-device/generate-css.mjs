import { createRequire } from "node:module";
import { writeFileSync, cpSync } from "node:fs";
import { start } from "./serve.mjs";

const { chromium } = createRequire(import.meta.url)("playwright");
const site = process.argv[2];
if (!site) { throw new Error("usage: node generate-css.mjs <published site folder>"); }
cpSync("page", `${site}/spike`, { recursive: true });
const stop = start(site, 8095, { headers: false });
const browser = await chromium.launch();
const page = await browser.newPage();
await page.goto("http://localhost:8095/spike/note-editor.html");
await page.waitForFunction(() => window.noteEditorReady);
await page.evaluate(() => window.noteEditor.focus());
const rules = await page.evaluate(() => globalThis[Symbol.for("static-style-mod")].flatMap((module) => module.rules));
writeFileSync("page/codemirror.css", rules.join("\n") + "\n");
console.log(`page/codemirror.css: ${rules.length} rules`);
await browser.close();
stop();
