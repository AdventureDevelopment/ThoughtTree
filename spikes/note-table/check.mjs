import { createRequire } from "node:module";
import { mkdirSync, writeFileSync } from "node:fs";
import { start } from "./serve.mjs";

const { chromium, firefox } = createRequire(import.meta.url)("playwright");
const site = process.argv[2];
const firefoxPath = process.argv[3];
if (!site) { throw new Error("usage: node check.mjs <published site folder> [firefox executable]"); }
mkdirSync("results", { recursive: true });
const stop = start(site, 8096);
const report = [];
const engines = [["chromium", chromium, undefined]];
if (firefoxPath) { engines.push(["firefox", firefox, firefoxPath]); }

async function state(page) {
  return page.evaluate(() => ({
    drawnRows: document.querySelectorAll(".cm-table-row").length,
    cells: document.querySelectorAll(".cm-table-cell").length,
    textLines: document.querySelectorAll(".cm-md-table-line").length,
    pipesVisible: [...document.querySelectorAll(".cm-table-row")].some((row) => row.textContent.includes("|")),
    scrollWidth: document.documentElement.scrollWidth,
    clientWidth: document.documentElement.clientWidth,
    caret: document.getElementById("caret-state").textContent,
    drawing: document.getElementById("drawing-state").textContent,
    violations: window.cspViolations.length,
  }));
}

for (const [name, engine, executablePath] of engines) {
  const browser = await engine.launch(executablePath ? { executablePath } : {});
  for (const [width, scheme] of [[360, "light"], [360, "dark"], [800, "light"]]) {
    const page = await browser.newPage({ viewport: { width, height: 760 }, colorScheme: scheme });
    await page.goto("http://localhost:8096/spike/note-table.html");
    await page.waitForFunction(() => window.noteTableReady);
    for (const sample of ["plain", "formatted", "wide", "rtl", "malformed", "long"]) {
      await page.selectOption("#sample-picker", sample);
      await page.evaluate(() => document.activeElement.blur());
      const drawn = await state(page);
      await page.screenshot({ path: `results/${name}-${width}-${scheme}-${sample}.png`, fullPage: sample !== "long" });
      const cell = page.locator(".cm-table-cell").nth(4);
      let tapped = null;
      if (await cell.count()) {
        await cell.click();
        tapped = await state(page);
        await page.screenshot({ path: `results/${name}-${width}-${scheme}-${sample}-tapped.png`, fullPage: sample !== "long" });
      }
      report.push({ engine: name, width, scheme, sample, drawn, tapped });
    }
    await page.close();
  }
  await browser.close();
}
stop();
writeFileSync("results/report.json", JSON.stringify(report, null, 2));
for (const row of report) {
  console.log(row.engine, row.width, row.scheme, row.sample, JSON.stringify({ ...row.drawn, caret: undefined }), row.tapped ? `tapped: rows ${row.tapped.drawnRows}, text lines ${row.tapped.textLines}, ${row.tapped.caret}` : "");
}
