// Drives a published app in headless Chromium. Usage: node browser.mjs <OwnApp|FluxApp> [other wwwroot] [port]
import path from 'node:path';
import assert from 'node:assert/strict';
import { createServer } from '../../spike-1/harness/server.mjs';
import { chromium } from '../../spike-1/harness/pw.mjs';

const app = process.argv[2];
const port = Number(process.argv[4] ?? (app === 'OwnApp' ? 5101 : 5102));
const root = path.resolve(process.argv[3] ?? path.join(import.meta.dirname, '../publish', app, 'wwwroot'));
const server = await createServer({ port, root, data: root });
const browser = await chromium.launch();
const errors = [];

async function open(context, query = '', ready = '[data-testid=row]') {
  const page = await context.newPage();
  page.on('console', message => { if (message.type() === 'error') errors.push(message.text()); });
  page.on('pageerror', error => errors.push(String(error)));
  await page.goto(`http://localhost:${port}/${query}`);
  await page.waitForFunction(shown => window.measurement && document.querySelector(shown), ready);
  return page;
}

async function check(name, steps, query, ready) {
  const context = await browser.newContext();
  const page = await open(context, query, ready);
  const pane = side => page.getByTestId(`pane-${side}`);
  const kit = {
    page, pane,
    row: (side, title) => pane(side).getByTestId('row').filter({ hasText: title }),
    tick: (side, title) => pane(side).getByTestId('row').filter({ hasText: title }).getByTestId('tick').click(),
    ticks: side => pane(side).getByTestId('tick').evaluateAll(all => all.filter(one => one.checked).length),
    rows: side => pane(side).getByTestId('row').count(),
    text: (id, expected) => page.getByTestId(id).filter({ hasText: expected }).waitFor(),
    gone: id => page.getByTestId(id).waitFor({ state: 'detached' }),
  };
  try {
    await steps(kit);
    console.log(`${app} ok   ${name}`);
  } catch (error) {
    console.log(`${app} FAIL ${name}: ${error.message.split('\n').slice(0, 6).join(' | ')}`);
    process.exitCode = 1;
  }
  await context.close();
}

// The element that really has the keyboard, as pane, row and kind.
const keyboard = page => page.evaluate(() => {
  const element = document.activeElement;
  const pane = element.closest('[data-testid^=pane-]')?.dataset.testid;
  const row = element.closest('[data-testid=row]')?.querySelector('[data-testid=title]')?.innerText;
  return [pane, row, element.dataset.testid ?? element.tagName].filter(Boolean).join(' / ');
});
const keyboardIs = async (page, expected) => {
  for (let wait = 0; wait < 40 && await keyboard(page) !== expected; wait++) await page.waitForTimeout(25);
  assert.equal(await keyboard(page), expected);
};
// Presses a button without giving it the keyboard, as an event from elsewhere would arrive.
const fromElsewhere = page => page.evaluate(() => document.querySelector('[data-testid=other-device]').click());

const keyboardChecks = [
  check('keyboard: opening a title moves it there, Enter and Escape move it to the row', async ({ page, row }) => {
    for (const key of ['Enter', 'Escape']) {
      await row('Right', 'Thought 3').getByTestId('title').click();
      await keyboardIs(page, 'pane-Right / title-input');
      await page.keyboard.press(key);
      await keyboardIs(page, 'pane-Right / Thought 3 / tick');
    }
  }),
  check('keyboard: an event from another device while writing leaves field and caret alone', async ({ page, row, rows }) => {
    await row('Right', 'Thought 4').getByTestId('title').click();
    await keyboardIs(page, 'pane-Right / title-input');
    await page.keyboard.press('End');
    await page.keyboard.press('ArrowLeft');
    await fromElsewhere(page);
    await row('Right', 'Thought 1').waitFor({ state: 'detached' });
    assert.equal(await rows('Right'), 4);
    await keyboardIs(page, 'pane-Right / title-input');
    await page.keyboard.type('X');
    assert.equal(await page.getByTestId('title-input').inputValue(), 'Thought X4');
  }),
  ...['Left', 'Right'].map(side => check(`keyboard: the sheet takes it and gives it back to the ${side} pane`, async ({ page, row, text, gone }) => {
    await row(side, 'Thought 2').getByTestId('tick').focus();
    await page.getByTestId('import').click();
    await text('sheet', 'Import');
    await keyboardIs(page, 'sheet');
    await page.getByTestId('no').click();
    await gone('sheet');
    await keyboardIs(page, `pane-${side} / Thought 2 / tick`);
  })),
  check('keyboard: a sheet that waited for a title gives it back to the row of that title', async ({ page, row, text, gone }) => {
    await page.getByTestId('import').click();
    await row('Right', 'Thought 5').getByTestId('title').click();
    await page.waitForTimeout(1000);
    await keyboardIs(page, 'pane-Right / title-input');
    await page.keyboard.press('Enter');
    await text('sheet', 'Import');
    await keyboardIs(page, 'sheet');
    await page.getByTestId('no').click();
    await gone('sheet');
    await keyboardIs(page, 'pane-Right / Thought 5 / tick');
  }),
  check('keyboard: leaving an open title for the other pane is not undone by the next redraw', async ({ page, row }) => {
    await row('Left', 'Thought 4').getByTestId('title').click();
    await keyboardIs(page, 'pane-Left / title-input');
    await row('Right', 'Thought 3').getByTestId('tick').focus();
    await fromElsewhere(page);
    await row('Right', 'Thought 1').waitFor({ state: 'detached' });
    await keyboardIs(page, 'pane-Right / Thought 3 / tick');
  }),
  check('keyboard: a reload brings it back to the open title in the other pane', async ({ page, row }) => {
    await row('Right', 'Thought 4').getByTestId('title').click();
    await keyboardIs(page, 'pane-Right / title-input');
    await page.waitForTimeout(200);
    await page.reload();
    await page.getByTestId('title-input').waitFor();
    await keyboardIs(page, 'pane-Right / title-input');
  }),
  check('keyboard: when its row is archived elsewhere it is nowhere', async ({ page, row }) => {
    await row('Right', 'Thought 1').getByTestId('tick').focus();
    await keyboardIs(page, 'pane-Right / Thought 1 / tick');
    await fromElsewhere(page);
    await row('Right', 'Thought 1').waitFor({ state: 'detached' });
    await keyboardIs(page, 'BODY');
  }),
];

const stricterChecks = app !== 'FluxApp' ? [] : [
  check('stricter rule: the bar offers import again once it is over, and the message says imported', async ({ page, text, gone }) => {
    const offered = async () => !(await page.getByTestId('import').isDisabled());
    assert.equal(await offered(), true);
    await page.getByTestId('import').click();
    await text('sheet', 'Import');
    assert.equal(await offered(), false);
    await page.getByTestId('yes').click();
    await text('import-progress', /Preparing [1-9]/);
    await page.getByTestId('cancel-import').click();
    await gone('import-progress');
    await page.waitForFunction(() => !document.querySelector('[data-testid=import]').disabled);
    await page.getByTestId('import').click();
    await page.getByTestId('yes').click();
    await text('message', 'Imported 5,000 thoughts');
    assert.equal(await page.getByTestId('undo').count(), 0);
  }),
  check('capture: the title field adds a thought, and the keyboard is in it', async ({ page, pane, row }) => {
    await pane('Right').getByTestId('add').click();
    await keyboardIs(page, 'pane-Right / title-input');
    await page.keyboard.type('Books');
    await page.keyboard.press('Enter');
    await row('Left', 'Books').waitFor();
    await pane('Right').getByTestId('add').waitFor();
    await keyboardIs(page, 'pane-Right / Books / tick');
  }),
  check('capture: a draft for a new thought survives a reload', async ({ page, pane, row }) => {
    await pane('Right').getByTestId('add').click();
    await keyboardIs(page, 'pane-Right / title-input');
    await page.keyboard.type('Books');
    await page.waitForTimeout(200);
    await page.reload();
    await page.getByTestId('title-input').waitFor();
    assert.equal(await page.getByTestId('title-input').inputValue(), 'Books');
    await page.getByTestId('title-input').press('Enter');
    await row('Left', 'Books').waitFor();
  }),
  check('capture: a sheet that waited comes after the captured title', async ({ page, pane, text }) => {
    await page.getByTestId('import').click();
    await pane('Left').getByTestId('add').click();
    await page.waitForTimeout(1000);
    assert.equal(await page.getByTestId('sheet').count(), 0);
    await page.keyboard.press('Escape');
    await text('sheet', 'Import');
  }),
  ...['outline', 'archive', 'capture', 'import', 'message', 'undo', 'bar', 'persist'].map(without => check(`without ${without} the rest is drawn and works`, async ({ page, pane, row }) => {
    const there = async id => await page.getByTestId(id).count() > 0;
    assert.equal(await there('row'), without !== 'outline');
    assert.equal(await there('archive'), without !== 'archive' && without !== 'bar');
    assert.equal(await there('import'), without !== 'import' && without !== 'bar');
    assert.equal(await there('add'), without !== 'capture');
    if (without !== 'capture' && without !== 'outline') {
      await pane('Left').getByTestId('add').click();
      await page.keyboard.type('Books');
      await page.keyboard.press('Enter');
      await row('Right', 'Books').waitFor();
    }
    if (without !== 'outline') {
      await row('Left', 'Thought 3').getByTestId('title').click();
      await page.keyboard.press('End');
      await page.keyboard.type('!');
      await page.keyboard.press('Enter');
      await row('Right', 'Thought 3!').getByTestId('title').waitFor();
    }
  }, `?without=${without}`, 'section')),
];

await Promise.all([
  ...keyboardChecks,
  ...stricterChecks,
  check('three ticked thoughts are archived with one message, Undo brings them back', async ({ page, pane, tick, ticks, rows, text, gone }) => {
    for (const title of ['Thought 1', 'Thought 2', 'Thought 3']) await tick('Left', title);
    assert.equal(await ticks('Right'), 0);
    await pane('Left').getByTestId('archive').click();
    await text('message', 'Archived 3 thoughts');
    assert.equal(await rows('Right'), 2);
    await page.getByTestId('undo').click();
    await gone('message');
    assert.equal(await rows('Left'), 5);
  }),
  check('another device takes the tick away and no message shows', async ({ page, tick, ticks, row }) => {
    await tick('Left', 'Thought 2');
    await page.getByTestId('other-device').click();
    await row('Left', 'Thought 2').waitFor({ state: 'detached' });
    assert.equal(await ticks('Left'), 0);
    assert.equal(await page.getByTestId('message').count(), 0);
  }),
  check('a draft survives a reload and is finished afterwards', async ({ page, row, tick, ticks }) => {
    await tick('Right', 'Thought 5');
    await row('Left', 'Thought 4').getByTestId('title').click();
    await page.getByTestId('title-input').press('End');
    await page.getByTestId('title-input').pressSequentially(' and more');
    assert.equal(await page.getByTestId('title-input').inputValue(), 'Thought 4 and more');
    await page.waitForTimeout(200);
    await page.reload();
    await page.getByTestId('title-input').waitFor();
    assert.equal(await page.getByTestId('title-input').inputValue(), 'Thought 4 and more');
    assert.equal(await ticks('Right'), 1);
    await page.getByTestId('title-input').press('Enter');
    await row('Right', 'Thought 4 and more').getByTestId('title').waitFor();
    await page.reload();
    await row('Right', 'Thought 4 and more').getByTestId('title').waitFor();
  }),
  check('a tick on a thought that another tab archived is gone after a reload', async ({ page, tick, ticks, rows }) => {
    const other = await open(page.context());
    await tick('Right', 'Thought 1');
    await page.waitForTimeout(200);
    await other.getByTestId('other-device').click();
    await other.getByTestId('pane-Right').getByTestId('row').filter({ hasText: 'Thought 1' }).waitFor({ state: 'detached' });
    await page.reload();
    await page.getByTestId('row').first().waitFor();
    assert.equal(await rows('Right'), 4);
    assert.equal(await ticks('Right'), 0);
  }),
  check('the sheet waits for the title, the import counts while the user works, cancel changes nothing', async ({ page, row, tick, rows, text, gone }) => {
    await page.getByTestId('import').click();
    await row('Left', 'Thought 4').getByTestId('title').click();
    await page.waitForTimeout(1200);
    assert.equal(await page.getByTestId('sheet').count(), 0);
    await page.getByTestId('title-input').press('Enter');
    await text('sheet', 'Import 5,000 thoughts?');
    await page.getByTestId('yes').click();
    await text('import-progress', /Preparing [1-9]/);
    await tick('Left', 'Thought 1');
    await page.getByTestId('cancel-import').click();
    await gone('import-progress');
    await page.waitForTimeout(500);
    assert.equal(await rows('Left'), 5);
  }),
  check('the import takes in a change made while it prepares', async ({ page, row, rows, text, gone }) => {
    await page.getByTestId('import').click();
    await page.getByTestId('yes').click();
    await text('import-progress', /Preparing [1-9]/);
    await row('Left', 'Thought 4').getByTestId('title').click();
    await page.getByTestId('title-input').fill('Imported 42');
    await page.getByTestId('title-input').press('Enter');
    await page.waitForFunction(() => document.querySelectorAll('[data-testid=pane-Left] [data-testid=row]').length === 5005, null, { timeout: 60000 });
    await gone('import-progress');
    assert.equal(await row('Left', 'Imported 42 (2)').count(), 1);
    assert.equal(await rows('Right'), 5005);
  }),
]);

console.log(`${app} console errors: ${errors.length}`, errors.slice(0, 3));
if (errors.length > 0) process.exitCode = 1;
await browser.close();
server.close();
