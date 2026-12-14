import playwright from "playwright";
import { mkdirSync, writeFileSync, readFileSync } from "node:fs";
import { start, thirdPartyHits, policy } from "./serve.mjs";

const browsers = (process.argv[2] ?? "chromium,firefox").split(",");
const allowedSheets = ["/dist/codemirror.css", "/pages/own.css"];
const staticCss = readFileSync("dist/codemirror.css", "utf8");
const fingerprintProps = ["display", "position", "font-family", "font-size", "line-height", "color", "background-color",
  "padding-left", "padding-top", "white-space", "overflow-x", "overflow-y", "outline-style", "flex-direction", "box-sizing",
  "caret-color", "font-weight", "font-style", "text-decoration-line", "width", "height", "visibility"];
mkdirSync("results", { recursive: true });
const stop = start();
const report = { policy, browsers: {} };

async function openEditor(page, query) {
  await page.goto(`http://localhost:8090/editor.html?${query}`);
  await page.waitForFunction(() => window.editorReady === true, null, { timeout: 10000 });
  await page.locator(".cm-content").click();
  await page.keyboard.press("Control+End");
  await page.keyboard.type(" more **x**");
  await page.keyboard.press("Control+Home");
  await page.waitForTimeout(300);
  return page.evaluate(({ allowedSheets, props }) => {
    const view = window.editorView;
    const elements = [view.dom, ...view.dom.querySelectorAll("*")];
    const fingerprint = elements.map((element) => {
      const style = getComputedStyle(element);
      return element.tagName + "." + [...element.classList].filter((name) => name.startsWith("cm-")).join(".") + " " +
        props.map((prop) => style.getPropertyValue(prop)).join("|");
    });
    const host = document.getElementById("editor-host");
    return {
      markdownEnd: view.state.doc.toString().split("\n").slice(-2).join("\\n"),
      firstLineShown: view.contentDOM.querySelector(".cm-line").textContent,
      thirdLineShown: view.contentDOM.querySelectorAll(".cm-line")[2].textContent,
      violations: window.violations,
      styleAudit: window.auditStyles(allowedSheets),
      documentAdopted: document.adoptedStyleSheets.length,
      shadowAdopted: host.shadowRoot ? host.shadowRoot.adoptedStyleSheets.length : null,
      styleElements: document.querySelectorAll("style").length + (host.shadowRoot ? host.shadowRoot.querySelectorAll("style").length : 0),
      recordedRules: (globalThis[Symbol.for("static-style-mod")] ?? []).flatMap((module) => module.rules),
      baseThemeApplied: getComputedStyle(view.dom).display === "flex" && getComputedStyle(view.scrollDOM).overflowX === "auto",
      trustedTypes: typeof window.trustedTypes,
      fingerprint,
      elementCount: elements.length,
    };
  }, { allowedSheets, props: fingerprintProps });
}

for (const name of browsers) {
  const browser = await playwright[name].launch();
  const result = { version: browser.version(), editor: {}, attack: null, trustedTypes: {} };
  for (const variant of ["runtime", "static"]) {
    for (const mount of ["page", "shadow"]) {
      const page = await browser.newPage({ viewport: { width: 560, height: 360 } });
      const outcome = await openEditor(page, `variant=${variant}&mount=${mount}`);
      await page.screenshot({ path: `results/${name}-${variant}-${mount}.png` });
      outcome.missingFromStaticSheet = outcome.recordedRules.filter((rule) => !staticCss.includes(rule)).length;
      outcome.recordedRules = outcome.recordedRules.length;
      result.editor[`${variant}/${mount}`] = outcome;
      await page.close();
    }
    const page = await browser.newPage();
    const outcome = await openEditor(page, `variant=${variant}&mount=page&tt=1`);
    result.trustedTypes[variant] = { trustedTypes: outcome.trustedTypes, violations: outcome.violations, markdownEnd: outcome.markdownEnd };
    await page.close();
  }
  for (const variant of ["runtime", "static"]) {
    const page = await browser.newPage();
    const outcome = await openEditor(page, `variant=${variant}&mount=page&extra=theme`);
    result[`lateTheme/${variant}`] = {
      violations: outcome.violations.length,
      missingFromStaticSheet: outcome.recordedRules.filter((rule) => !staticCss.includes(rule)),
      letterSpacing: await page.evaluate(() => getComputedStyle(document.querySelector(".cm-line")).letterSpacing),
    };
    await page.close();
  }
  const reference = result.editor["runtime/shadow"].fingerprint;
  for (const [key, outcome] of Object.entries(result.editor)) {
    outcome.fingerprintDiffersFromRuntimeShadow = outcome.fingerprint.length !== reference.length
      ? `element count ${outcome.fingerprint.length} vs ${reference.length}`
      : outcome.fingerprint.filter((line, index) => line !== reference[index]);
    if (key !== "runtime/shadow") { delete outcome.fingerprint; }
  }
  delete result.editor["runtime/shadow"].fingerprint;

  thirdPartyHits.length = 0;
  const page = await browser.newPage();
  await page.goto("http://localhost:8090/attack.html");
  await page.waitForTimeout(2500);
  result.attack = await page.evaluate(() => ({
    results: window.attackResults,
    computed: window.computedTarget(),
    violations: window.violations,
    inlineScriptRan: window.inlineScriptRan === true,
    handlerRan: window.handlerRan === true,
    documentAdopted: document.adoptedStyleSheets.length,
  }));
  result.attack.thirdPartyHits = [...thirdPartyHits];
  await page.close();
  report.browsers[name] = result;
  await browser.close();
}
stop();
writeFileSync("results/report.json", JSON.stringify(report, null, 1));
console.log(JSON.stringify(report, null, 1));
