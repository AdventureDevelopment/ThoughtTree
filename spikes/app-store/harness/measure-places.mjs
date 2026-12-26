// The Fluxor version before and after the places, with screen; own store beside it for removing rows.
// Usage: node measure-places.mjs <wwwroot of the build before> [rounds]
import path from 'node:path';
import { createServer } from '../../spike-1/harness/server.mjs';
import { chromium } from '../../spike-1/harness/pw.mjs';

const published = app => path.resolve(import.meta.dirname, '../publish', app, 'wwwroot');
const builds = { before: path.resolve(process.argv[2]), after: published('FluxApp'), own: published('OwnApp') };
const rounds = Number(process.argv[3] ?? 3);
const browser = await chromium.launch();
const results = {};
const add = (key, build, value) => ((results[key] ??= {})[build] ??= []).push(value);
let port = 5401;
for (const [build, root] of Object.entries(builds)) {
  builds[build] = port;
  await createServer({ port: port++, root, data: root });
}
for (const items of [1000, 10000]) {
  for (let round = 0; round < rounds; round++) {
    for (const [build, at] of Object.entries(builds)) {
      const page = await browser.newPage();
      const opened = performance.now();
      await page.goto(`http://localhost:${at}/?items=${items}`);
      await page.waitForFunction(count => window.measurement && document.querySelectorAll('[data-testid=row]').length === 2 * count, items, { timeout: 60000 });
      add(`${items} | opening the page, ms`, build, performance.now() - opened);
      for (const timing of await page.evaluate(() => window.measurement.invokeMethodAsync('Run', 10, 2))) {
        add(`${items} | ${timing.event}, ms`, build, timing.medianMicroseconds / 1000);
      }
      if (build !== 'before') {
        const begun = performance.now();
        await page.evaluate(() => window.measurement.invokeMethodAsync('ArchiveAllButOne'));
        await page.waitForFunction(() => document.querySelectorAll('[data-testid=row]').length === 2, null, { timeout: 60000 });
        add(`${items} | all but one row goes, ms`, build, performance.now() - begun);
      }
      await page.close();
    }
  }
}
for (const [key, byBuild] of Object.entries(results)) {
  for (const [build, values] of Object.entries(byBuild)) {
    const sorted = values.toSorted((one, two) => one - two);
    console.log(`${key} | ${build} | ${sorted[Math.floor(sorted.length / 2)].toFixed(2)} (${sorted[0].toFixed(2)} to ${sorted.at(-1).toFixed(2)})`);
  }
}
await browser.close();
process.exit();
