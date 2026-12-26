// Milliseconds with screen. Usage: node measure.mjs <items> <rounds> [name=wwwroot ...]
// Builds of the earlier spike can be measured beside this one: their pages take the same query.
import path from 'node:path';
import { launch, ownBuild, serve } from './open.mjs';

const items = Number(process.argv[2]);
const rounds = Number(process.argv[3] ?? 3);
const others = process.argv.slice(4).map(one => one.split('='));
const own = await serve(ownBuild, 5611);
const ways = { 'every row': `${own}?items=${items}`, 'rows near the screen': `${own}?items=${items}&rows=near`, 'every row, browser skips far ones': `${own}?items=${items}&rows=skipped` };
for (const [index, [name, root]] of others.entries()) ways[name] = `${await serve(path.resolve(root), 5620 + index)}?items=${items}`;

const browser = await launch();
const results = {};
for (let round = 0; round < rounds; round++) {
  for (const [way, address] of Object.entries(ways)) {
    const add = (what, value) => ((results[what] ??= {})[way] ??= []).push(value);
    const page = await browser.newPage({ viewport: { width: 1200, height: 800 } });
    const rows = way === 'rows near the screen' ? 'count > 20' : `count === ${2 * items}`;
    const opened = performance.now();
    await page.goto(address);
    await page.waitForFunction(`(count => window.measurement && ${rows})(document.querySelectorAll('[data-testid=row]').length)`, null, { timeout: 60000 });
    add('opening the page', performance.now() - opened);
    await page.waitForTimeout(300);
    for (const timing of await page.evaluate(() => window.measurement.invokeMethodAsync('Run', 10, 2))) {
      add(timing.event, timing.medianMilliseconds ?? timing.medianMicroseconds / 1000);
    }
    const begun = performance.now();
    if (!await page.evaluate(() => window.measurement.invokeMethodAsync('ArchiveAllButOne').then(() => true, () => false))) {
      await page.close();
      continue;
    }
    await page.waitForFunction(() => document.querySelectorAll('[data-testid=row]').length === 2, null, { timeout: 60000 });
    add('all rows but one go', performance.now() - begun);
    await page.close();
  }
}
for (const [what, byWay] of Object.entries(results)) {
  for (const [way, values] of Object.entries(byWay)) {
    const sorted = values.toSorted((one, two) => one - two);
    console.log(`${items} | ${what} | ${way} | ${sorted[Math.floor(sorted.length / 2)].toFixed(2)} (${sorted[0].toFixed(2)} to ${sorted.at(-1).toFixed(2)})`);
  }
}
await browser.close();
process.exit();
