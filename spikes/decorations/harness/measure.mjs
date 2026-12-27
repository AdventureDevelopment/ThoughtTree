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

// The same by a real tap: Blazor then draws everything the tap changes in one go. Timed until the page shows it.
async function realTaps() {
  const pane = document.querySelector('[data-testid=pane-Left]');
  const until = async done => { while (!done()) await new Promise(next => { const channel = new MessageChannel(); channel.port1.onmessage = next; channel.port2.postMessage(0); }); };
  const median = async (happens, done) => {
    const times = [];
    for (let run = 0; run < 7; run++) {
      const before = performance.now();
      happens(run);
      await until(() => done(run));
      times.push(performance.now() - before);
    }
    return times.toSorted((one, two) => one - two)[3];
  };
  const last = kind => [...pane.querySelectorAll('[data-testid=row]')].at(-1).querySelector(kind);
  const select = pane.querySelector('[data-testid=select]');
  const ticking = await median(() => select.click(), run => !last('[data-testid=circle]') === (run % 2 === 1));
  const circle = pane.querySelectorAll('[data-testid=row]')[2].querySelector('[data-testid=circle]');
  const tick = await median(() => circle.click(), run => circle.getAttribute('aria-checked') === (run % 2 === 0 ? 'true' : 'false'));
  select.click();
  await until(() => !last('[data-testid=circle]'));
  const field = pane.querySelector('[data-testid=search]');
  const word = run => run % 2 === 0 ? 'Thou' : 'Thoug';
  const search = await median(run => { field.value = word(run); field.dispatchEvent(new Event('input', { bubbles: true })); }, run => last('mark')?.innerText === word(run));
  return { 'tick, real tap': tick, 'ticking begins or ends, real tap': ticking, 'letter in the search field, real one': search };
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
    for (const timing of await page.evaluate(runs => window.measurement.invokeMethodAsync('Run', runs, 2), items >= 10000 ? 5 : 10)) add(timing.event, timing.medianMilliseconds);
    await page.evaluate(() => { const search = document.querySelector('[data-testid=search]'); search.value = ''; search.dispatchEvent(new Event('input', { bubbles: true })); });
    await page.waitForTimeout(100);
    for (const [what, milliseconds] of Object.entries(await page.evaluate(realTaps))) add(what, milliseconds);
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
