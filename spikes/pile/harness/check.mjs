// What the browser checks share: a page per check, six at a time, and what a user sees on it.
import path from 'node:path';
import assert from 'node:assert/strict';
import { keyboard, launch, open, ownBuild, serve } from './open.mjs';

// ONLY=text: just the checks whose name holds that text.
const only = process.env.ONLY ?? '';
const port = 5601 + Math.floor(Math.random() * 300);
const at = await serve(path.resolve(process.argv[2] ?? ownBuild), port);
const browser = await launch();
const errors = [];
export const everything = ['Ideas', 'Write a book', 'First chapter', 'Garden', 'Travel', 'Rome', 'Lisbon', 'Notebook'];

// Real touch, as the browser gets it from a finger.
export async function finger(page) {
  const devtools = await page.context().newCDPSession(page);
  const send = (type, points) => devtools.send('Input.dispatchTouchEvent', { type, touchPoints: points });
  return { down: at => send('touchStart', [at]), move: at => send('touchMove', [at]), up: () => send('touchEnd', []) };
}

// Six pages at a time: with all of them at once, some do not start in time.
const waiting = [];
let running = 0;
export async function check(name, ...rest) {
  if (!name.includes(only)) return;
  if (running >= 6) await new Promise(next => waiting.push(next));
  running++;
  await run(name, ...rest);
  running--;
  waiting.shift()?.();
}

async function run(name, steps, query = '', ready, device = {}) {
  const context = await browser.newContext(device);
  try {
    const page = await open(context, at + query, ready, errors);
    const pane = side => page.getByTestId(`pane-${side}`);
    const until = async (read, expected) => {
      for (let wait = 0; wait < 60 && JSON.stringify(await read()) !== JSON.stringify(expected); wait++) await page.waitForTimeout(25);
      assert.deepEqual(await read(), expected);
    };
    const middle = async (side, title, part = 0.5) => {
      const box = await row(side, title).boundingBox();
      return { x: box.x + 100, y: box.y + box.height * part };
    };
    const row = (side, title) => pane(side).getByTestId('row').filter({ has: page.getByTestId('title').getByText(title, { exact: true }) });
    await steps({
      page, pane, row, middle, until,
      tell: (what, ...rest) => page.evaluate(([what, ...rest]) => window.measurement.invokeMethodAsync(what, ...rest), [what, ...rest]),
      title: (side, title) => row(side, title).getByTestId('title').click(),
      titles: (side, expected) => until(() => pane(side).getByTestId('row').evaluateAll(rows => rows.map(row => row.querySelector('[data-testid=title]')?.innerText ?? `[${row.querySelector('input')?.value}]`)), expected),
      depth: expected => until(() => page.evaluate(() => history.state?.depth), expected),
      keyboardIs: expected => until(() => keyboard(page), expected),
    });
    console.log(`ok   ${name}`);
  } catch (error) {
    console.log(`FAIL ${name}: ${error.message.split('\n').slice(0, 30).join(' | ')}`);
    process.exitCode = 1;
  }
  await context.close();
}

export async function finish() {
  console.log(`console errors: ${errors.length}`, errors.slice(0, 3));
  if (errors.length > 0) process.exitCode = 1;
  await browser.close();
  process.exit();
}
