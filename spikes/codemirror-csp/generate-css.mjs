import { chromium } from "playwright";
import { writeFileSync } from "node:fs";
import { start } from "./serve.mjs";

const stop = start();
const browser = await chromium.launch();
const page = await browser.newPage();

await page.goto("http://localhost:8090/editor.html?variant=static&mount=page&csp=none");
await page.waitForFunction(() => window.editorReady);
const rules = await page.evaluate(() => globalThis[Symbol.for("static-style-mod")].flatMap((module) => module.rules));
const css = rules.join("\n") + "\n";
writeFileSync("dist/codemirror.css", css);

await page.goto("http://localhost:8090/editor.html?variant=runtime&mount=shadow&csp=none");
await page.waitForFunction(() => window.editorReady);
const comparison = await page.evaluate((staticCss) => {
  const shadow = document.getElementById("editor-host").shadowRoot;
  const upstream = shadow.adoptedStyleSheets.flatMap((sheet) => [...sheet.cssRules].map((rule) => rule.cssText));
  const parsed = new CSSStyleSheet();
  parsed.replaceSync(staticCss);
  const ours = [...parsed.cssRules].map((rule) => rule.cssText);
  const upstreamSet = new Set(upstream);
  const oursSet = new Set(ours);
  return {
    upstreamRules: upstream.length,
    staticRules: ours.length,
    onlyUpstream: upstream.filter((rule) => !oursSet.has(rule)),
    onlyStatic: ours.filter((rule) => !upstreamSet.has(rule)),
    sameOrder: JSON.stringify(upstream) === JSON.stringify(ours),
  };
}, css);
console.log(JSON.stringify({ bytes: Buffer.byteLength(css), sourceRules: rules.length, ...comparison }, null, 1));
await browser.close();
stop();
