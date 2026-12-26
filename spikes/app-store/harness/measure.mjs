// Time per event in both published apps, one after the other, alternating, on the published AOT build.
// Usage: node measure.mjs [rounds] ; each round opens a fresh page per app, size and mode.
import path from 'node:path';
import { createServer } from '../../spike-1/harness/server.mjs';
import { chromium } from '../../spike-1/harness/pw.mjs';

const rounds = Number(process.argv[2] ?? 3);
const apps = { OwnApp: 5201, FluxApp: 5202 };
const servers = await Promise.all(Object.entries(apps).map(([app, port]) => {
  const root = path.resolve(import.meta.dirname, '../publish', app, 'wwwroot');
  return createServer({ port, root, data: root });
}));
const browser = await chromium.launch();
const results = {};
for (const mode of [{ screen: 'off', runs: 30, events: 500 }, { screen: 'on', runs: 10, events: 5 }]) {
  for (const items of [1000, 10000]) {
    for (let round = 0; round < rounds; round++) {
      for (const [app, port] of Object.entries(apps)) {
        const page = await browser.newPage();
        await page.goto(`http://localhost:${port}/?items=${items}&screen=${mode.screen}`);
        await page.waitForFunction(() => window.measurement, null, { timeout: 60000 });
        const timings = await page.evaluate(({ runs, events }) => window.measurement.invokeMethodAsync('Run', runs, events), mode);
        for (const timing of timings) {
          const key = `screen ${mode.screen} | ${items} | ${timing.event}`;
          ((results[key] ??= {})[app] ??= []).push(timing);
        }
        await page.close();
      }
    }
  }
}
const middle = values => values.toSorted((one, two) => one - two)[Math.floor(values.length / 2)];
console.log('case | app | median of rounds µs | rounds min..max µs | p90 µs | pane draws per event');
for (const [key, byApp] of Object.entries(results)) {
  for (const [app, timings] of Object.entries(byApp)) {
    const medians = timings.map(timing => timing.medianMicroseconds);
    console.log(`${key} | ${app} | ${middle(medians).toFixed(1)} | ${Math.min(...medians).toFixed(1)}..${Math.max(...medians).toFixed(1)} | ${middle(timings.map(timing => timing.p90Microseconds)).toFixed(1)} | ${timings[0].paneDraws}`);
  }
}
await browser.close();
servers.forEach(server => server.close());
