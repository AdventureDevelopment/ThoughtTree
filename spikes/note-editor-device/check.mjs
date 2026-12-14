import { createRequire } from "node:module";
import { mkdirSync, writeFileSync } from "node:fs";
import { start } from "./serve.mjs";

const { chromium, firefox } = createRequire(import.meta.url)("playwright");
const [site, firefoxPath] = process.argv.slice(2);
if (!site) { throw new Error("usage: node check.mjs <published site folder> [firefox executable]"); }
const stop = start(site, 8096);
mkdirSync("results", { recursive: true });

const engines = [["chromium", chromium, {}]];
if (firefoxPath) { engines.push(["firefox", firefox, { executablePath: firefoxPath }]); }
const sizes = [["phone", { width: 360, height: 740 }], ["tablet", { width: 800, height: 1200 }]];
const report = [];

const doc = (page) => page.evaluate(() => window.noteEditor.state.doc.toString());
const lineText = (page, number) => page.evaluate((index) => document.querySelectorAll(".cm-line")[index].textContent, number);
const toolbarState = (page) => page.evaluate(() => {
  const toolbar = document.getElementById("note-toolbar");
  const second = toolbar.querySelector(".second-row");
  const expand = toolbar.querySelector("[data-expand]");
  return {
    hidden: toolbar.hidden, rows: toolbar.dataset.rows, place: toolbar.dataset.place,
    expandShown: expand.offsetWidth > 0, secondRowShown: second.offsetHeight > 0,
    overflowing: toolbar.scrollWidth > toolbar.clientWidth + 1,
    unnamedButtons: [...toolbar.querySelectorAll("button")].filter((button) => !button.getAttribute("aria-label")).length,
  };
});
const cursorTo = (page, text) => page.evaluate((needle) => {
  const view = window.noteEditor;
  const at = view.state.doc.toString().indexOf(needle);
  view.dispatch({ selection: { anchor: at + needle.length } });
  view.focus();
}, text);

for (const [engineName, engine, options] of engines) {
  const browser = await engine.launch(options);
  for (const [sizeName, viewport] of sizes) {
    const context = await browser.newContext({ viewport, hasTouch: sizeName === "phone", deviceScaleFactor: 1 });
    const page = await context.newPage();
    const result = { engine: engineName, size: sizeName, width: viewport.width };
    await page.goto("http://localhost:8096/spike/note-editor.html");
    await page.waitForFunction(() => window.noteEditorReady);
    result.policy = await page.evaluate(async () => (await fetch(location.href)).headers.get("content-security-policy"));
    result.before = await toolbarState(page);
    await page.locator(".cm-content").click();
    await cursorTo(page, "for the numbers.");
    result.writing = await toolbarState(page);
    if (result.writing.expandShown) {
      await page.locator("[data-expand]").click();
      result.expanded = await toolbarState(page);
      result.focusKeptAfterExpand = await page.evaluate(() => window.noteEditor.hasFocus);
    }
    result.headingOffCursor = await lineText(page, 0);
    await cursorTo(page, "Why we forget");
    result.headingOnCursor = await lineText(page, 0);
    await cursorTo(page, "for the numbers.");
    await cursorTo(page, "Reading ");
    result.linkOffCursor = await page.evaluate(() => [...document.querySelectorAll(".cm-line")].map((line) => line.textContent).find((text) => text.includes("forgetting curve")));
    result.boldOffCursor = await page.evaluate(() => [...document.querySelectorAll(".cm-line")].map((line) => line.textContent).find((text) => text.includes("Reading")));
    result.listOffCursor = await page.evaluate(() => [...document.querySelectorAll(".cm-line")].map((line) => line.textContent).find((text) => text.includes("own words")));
    await cursorTo(page, "for the numbers.");
    await page.keyboard.press("End");
    await page.keyboard.type(" Next ");
    await page.keyboard.press("Control+b");
    await page.keyboard.type("bold");
    result.afterCtrlB = (await doc(page)).includes("Next **bold**");
    await page.keyboard.press("Control+z");
    result.afterUndo = (await doc(page)).includes("**bold**") === false;
    await page.keyboard.press("Control+Shift+Z");
    result.afterRedo = (await doc(page)).includes("**bold**");
    await cursorTo(page, "in my own words");
    result.indentEnabledOnListLine = await page.evaluate(() => document.querySelector("[data-command=indent]").getAttribute("aria-disabled") === "false");
    await page.keyboard.press("Control+BracketLeft");
    result.afterOutdent = (await doc(page)).includes("\n- in my own words");
    await page.keyboard.press("Control+BracketRight");
    result.afterIndent = (await doc(page)).includes("\n  - in my own words");
    await page.locator("[data-command=outdent]").click();
    result.outdentButton = (await doc(page)).includes("\n- in my own words");
    result.focusKeptAfterButton = await page.evaluate(() => window.noteEditor.hasFocus);
    await page.locator("[data-command=indent]").click();
    await cursorTo(page, "Reading ");
    result.indentDisabledOffList = await page.evaluate(() => document.querySelector("[data-command=indent]").getAttribute("aria-disabled") === "true");
    if (sizeName === "phone") {
      await page.screenshot({ path: `results/${engineName}-phone.png` });
    }
    const before = await doc(page);
    await page.keyboard.press("Shift+Tab");
    result.shiftTabLeavesEditor = await page.evaluate(() => (window.noteEditor.hasFocus ? "editor" : document.activeElement.getAttribute("aria-label") ?? document.activeElement.tagName));
    await page.locator(".cm-content").focus();
    await page.keyboard.press("Tab");
    result.tabLeavesEditor = await page.evaluate(() => (window.noteEditor.hasFocus ? "editor" : document.activeElement.textContent));
    result.toolbarHiddenAfterTab = await page.evaluate(() => document.getElementById("note-toolbar").hidden);
    result.tabInsertedText = (await doc(page)) !== before;
    result.styles = await page.evaluate(() => {
      const recorded = globalThis[Symbol.for("static-style-mod")].flatMap((module) => module.rules);
      const parsed = new CSSStyleSheet();
      parsed.replaceSync(recorded.join("\n"));
      const linked = [...document.styleSheets].find((sheet) => sheet.href && sheet.href.endsWith("/codemirror.css"));
      const shipped = new Set([...linked.cssRules].map((rule) => rule.cssText));
      return {
        styleElements: document.querySelectorAll("style").length,
        adoptedSheets: document.adoptedStyleSheets.length,
        recordedRules: parsed.cssRules.length,
        missingFromSheet: [...parsed.cssRules].map((rule) => rule.cssText).filter((rule) => !shipped.has(rule)),
      };
    });
    result.violations = await page.evaluate(() => window.cspViolations);
    result.panel = await page.locator("#csp-count").textContent();
    report.push(result);
    await context.close();
  }
  await browser.close();
}
stop();
writeFileSync("results/report.json", JSON.stringify(report, null, 1) + "\n");
for (const result of report) {
  const { policy, ...rest } = result;
  console.log(JSON.stringify(rest));
}
console.log("policy:", report[0].policy);
