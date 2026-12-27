// Milliseconds and memory, builds in turn, the same steps in every one. Each time holds the event, the drawing by Blazor and the browser's layout; painting is not in it.
// Usage: node measure.mjs <items> <rounds> <name=wwwroot> ...
import path from 'node:path';
import { launch, serve } from './open.mjs';

const items = Number(process.argv[2]);
const rounds = Number(process.argv[3]);
const ways = {};
for (const [index, one] of process.argv.slice(4).entries()) {
  const [name, root] = one.split('=');
  ways[name] = `${await serve(path.resolve(root), 5920 + index)}?items=${items}`;
}

async function steps(runs) {
  const pane = document.querySelector('[data-testid=pane-Left]');
  const of = (row, id) => row.querySelector(`[data-testid=${id}]`);
  const row = item => pane.querySelector(`[data-row="${item}"]`);
  const field = () => pane.querySelector('[data-testid=title-input]');
  const type = (input, text) => { input.value = text; input.dispatchEvent(new Event('input', { bubbles: true })); };
  const key = name => field()?.dispatchEvent(new KeyboardEvent('keydown', { key: name, bubbles: true }));
  const rest = () => new Promise(next => setTimeout(next, 20));
  const results = {};
  const time = async (what, happens, prepare = () => {}, after = () => {}) => {
    const times = [];
    for (let run = 0; run < runs + 2; run++) {
      await prepare(run);
      await rest();
      const started = performance.now();
      happens(run);
      document.body.offsetHeight;
      if (run > 1) times.push(performance.now() - started);
      await after(run);
    }
    results[what] = times.toSorted((one, two) => one - two)[Math.floor(runs / 2)];
  };
  const expect = (what, holds) => { if (!holds) throw new Error(what); };
  const open = async item => { of(row(item), 'title').click(); await rest(); };

  await open('seed-2');
  await time('typed letter in a title', run => type(field(), `Thought 2 ${'x'.repeat(run)}`));
  field().blur();
  await rest();
  await time('finishing a title', () => field().blur(), async run => { await open('seed-3'); type(field(), `Thought 3 ${run}`); });
  expect('finished', of(row('seed-3'), 'title').innerText.startsWith('Thought 3 '));
  const marks = 'note' in window.measured;
  if (marks) {
    await open('seed-4');
    type(field(), 'Thought 4 @@Essays @@Echo');
    field().blur();
    await open('seed-2');
    await time('letter after @@ with suggestions', run => type(field(), `Thought 2 @@${run % 2 ? 'E' : 'Es'}`));
    expect('suggested', pane.querySelector('[data-testid=suggestion]'));
    type(field(), 'Thought 2');
    field().blur();
    await time('finishing a title with ::, ## and @@', () => field().blur(), async run => { await open(`seed-${10 + run}`); type(field(), `::trip Rome ## in May @@quiet${run}`); });
    expect('all three', of(row('seed-10'), 'title').innerText === 'Trip to Rome' && of(row('seed-10'), 'chip') && of(row('seed-10'), 'fold'));
  }

  pane.querySelector('[data-testid=select]').click();
  await rest();
  await time('tick', () => of(row('seed-5'), 'circle').click());
  pane.querySelector('[data-testid=done]').click();
  await rest();

  row('seed-6').focus();
  await rest();
  pane.querySelector('[data-testid=focus]').click();
  await rest();
  pane.querySelector('[data-testid=add-here]').click();
  await rest();
  type(field(), 'Inside');
  key('Enter');
  await rest();
  key('Escape');
  await rest();
  pane.querySelector('[data-testid=focus-close]').click();
  await new Promise(next => setTimeout(next, 500));
  const back = document.querySelector('[data-testid=back]');
  const covered = async () => { if (!pane.querySelector('[data-testid=outline]')) { back.click(); await rest(); } };
  const map = pane.querySelector('button[data-testid=map]'), focus = pane.querySelector('[data-testid=focus]');
  await time('opening a map', () => map.click(), covered);
  await time('back from the map to the rows', () => back.click(), async () => { if (pane.querySelector('[data-testid=outline]')) { map.click(); await rest(); } });
  await time('opening a Focus', () => focus.click(), async () => { if (pane.querySelector('[data-testid=focus-heading]')) { back.click(); await rest(); } });
  await time('back from a Focus', () => back.click(), async () => { if (!pane.querySelector('[data-testid=focus-heading]')) { focus.click(); await rest(); } });
  await time('collapsing or opening one item', () => of(row('seed-6'), 'fold').click());
  await time('letter in the search field', run => type(pane.querySelector('[data-testid=search]'), run % 2 ? 'Thou' : 'Thoug'));
  return results;
}

const browser = await launch();
const results = {};
for (let round = 0; round < rounds; round++) {
  for (const [way, address] of Object.entries(ways)) {
    const add = (what, value) => ((results[what] ??= {})[way] ??= []).push(value);
    const context = await browser.newContext({ viewport: { width: 1200, height: 800 } });
    const page = await context.newPage();
    page.on('pageerror', error => console.log(way, String(error)));
    page.on('console', message => { if (message.type() === 'error') console.log(way, message.text().slice(0, 400)); });
    const opened = performance.now();
    await page.goto(address);
    await page.waitForFunction(`window.measurement && document.querySelectorAll('[data-testid=row]').length === ${2 * items}`, null, { timeout: 60000 });
    add('opening', performance.now() - opened);
    await page.waitForTimeout(300);
    add('memory after opening, .NET, MB', await page.evaluate(() => window.measurement.invokeMethodAsync('MegabytesInUse')));
    await page.evaluate(marks => { window.measured = marks ? { note: true } : {}; }, way !== 'frame');
    for (const [what, milliseconds] of Object.entries(await page.evaluate(steps, items >= 10000 ? 5 : 9))) add(what, milliseconds);
    await context.close();
  }
}
for (const [what, byWay] of Object.entries(results)) {
  for (const [way, values] of Object.entries(byWay)) {
    const sorted = values.toSorted((one, two) => one - two);
    console.log(`${items} | ${what} | ${way} | ${sorted[Math.floor(sorted.length / 2)].toFixed(1)} (${sorted[0].toFixed(1)} to ${sorted.at(-1).toFixed(1)})`);
  }
}
await browser.close();
process.exit();
