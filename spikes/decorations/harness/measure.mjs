// Milliseconds with screen and memory, several builds in turn. Usage: node measure.mjs <items> <rounds> <name=wwwroot[?query]> ...
import path from 'node:path';
import { launch, serve } from './open.mjs';

const items = Number(process.argv[2]);
const rounds = Number(process.argv[3]);
const ways = {};
for (const [index, one] of process.argv.slice(4).entries()) {
  const [, name, root, query] = one.match(/^([^=]+)=([^?]+)\??(.*)$/);
  ways[name] = `${await serve(path.resolve(root), 5620 + index)}?items=${items}&${query}`;
}

const browser = await launch();
const results = {};
for (let round = 0; round < rounds; round++) {
  for (const [way, address] of Object.entries(ways)) {
    const add = (what, value) => ((results[what] ??= {})[way] ??= []).push(value);
    const context = await browser.newContext({ viewport: { width: 1200, height: 800 } });
    const page = await context.newPage();
    const failed = [];
    page.on('pageerror', error => failed.push(String(error)));
    page.on('console', message => { if (message.type() === 'error') failed.push(message.text()); });
    const opened = performance.now();
    await page.goto(address);
    await page.waitForFunction(`window.measurement && document.querySelectorAll('[data-testid=row]').length === ${2 * items}`, null, { timeout: 60000 });
    add('opening', performance.now() - opened);
    await page.waitForTimeout(300);
    add('memory in use, .NET, MB', await page.evaluate(() => window.measurement.invokeMethodAsync('MegabytesInUse')));
    for (const timing of await page.evaluate(() => window.measurement.invokeMethodAsync('Run', 10, 2))) add(timing.event, timing.medianMilliseconds);
    const begun = performance.now();
    await page.evaluate(() => window.measurement.invokeMethodAsync('ArchiveAllButOne'));
    await page.waitForFunction(() => document.querySelectorAll('[data-testid=row]').length === 2, null, { timeout: 60000 });
    add('all rows but one go', performance.now() - begun);
    if (failed.length > 0) console.log(way, failed.slice(0, 2));
    await context.close();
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
