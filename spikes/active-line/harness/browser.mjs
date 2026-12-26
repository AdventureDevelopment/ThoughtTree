// Drives the published app in headless Chromium, every variant with the same checks. Usage: node browser.mjs [variants]
import path from 'node:path';
import assert from 'node:assert/strict';
import { createServer } from '../../spike-1/harness/server.mjs';
import { chromium } from '../../spike-1/harness/pw.mjs';

const root = path.resolve(import.meta.dirname, '../publish/wwwroot');
await createServer({ port: 5611, root, data: root, extraHeaders: {} });
const browser = await chromium.launch();
const everything = ['Ideas', 'Write a book', 'Travel', 'Rome', 'Lisbon', 'Inbox'];

const checks = {
  'rename: tap, type, tap elsewhere saves': async ({ tap, page, rows }) => {
    await tap('Rome');
    await page.keyboard.press('End');
    await page.keyboard.type(' in May');
    await rows(everything.with(3, '[Rome in May]'));
    await page.mouse.click(600, 500);
    await rows(everything.with(3, 'Rome in May'));
  },
  'from one title straight into the next': async ({ tap, page, rows, hasKeyboard }) => {
    await tap('Rome');
    await page.keyboard.press('End');
    await page.keyboard.type('!');
    await tap('Lisbon');
    await rows(everything.with(3, 'Rome!').with(4, '[Lisbon]'));
    await hasKeyboard('Lisbon');
  },
  'space nests, Backspace moves out: the field keeps the keyboard': async ({ below, page, rows, hasKeyboard, depth }) => {
    await below('Rome');
    await hasKeyboard('');
    await page.keyboard.press('Space');
    await depth(2);
    await hasKeyboard('');
    await page.keyboard.type('Forum');
    await rows(everything.toSpliced(4, 0, '[Forum]'));
    for (let letter = 0; letter < 5; letter++) await page.keyboard.press('Backspace');
    await depth(2);
    await page.keyboard.press('Backspace');
    await depth(1);
    await hasKeyboard('');
  },
  'Backspace moves the line past the rows after it: the field keeps the keyboard': async ({ below, page, rows, hasKeyboard, depth }) => {
    await below('Rome');
    await page.keyboard.press('Backspace');
    await depth(0);
    await rows(everything.toSpliced(5, 0, '[]'));
    await hasKeyboard('');
    await page.keyboard.type('Work');
    await rows(everything.toSpliced(5, 0, '[Work]'));
  },
  'Backspace moves an item that exists past the rows after it': async ({ tap, page, rows, hasKeyboard, depth }) => {
    await tap('Rome');
    await page.keyboard.press('Control+A');
    await page.keyboard.press('Backspace');
    await page.keyboard.press('Backspace');
    await depth(0);
    await hasKeyboard('');
    await page.keyboard.type('Work');
    await rows(['Ideas', 'Write a book', 'Travel', 'Lisbon', '[Work]', 'Inbox']);
    await page.keyboard.press('Escape');
    await rows(everything);
  },
  'Enter: typing goes on while the line before is still being saved': async ({ below, page, rows, tell }) => {
    await tell('SaveSlowly');
    await below('Rome');
    await page.keyboard.type('Florence\nPisa\n Tower');
    await rows(everything.toSpliced(4, 0, 'Florence', 'Pisa', '[Tower]'));
    assert.equal(await tell('Written'), 0);
    await tell('SaveNow');
    await page.keyboard.type('!\n');
    await rows(everything.toSpliced(4, 0, 'Florence', 'Pisa', 'Tower!', '[]'));
  },
  'Enter in the middle of the text saves all of it': async ({ tap, page, rows }) => {
    await tap('Rome');
    await page.keyboard.press('End');
    await page.keyboard.press('ArrowLeft');
    await page.keyboard.press('Enter');
    await rows(everything.toSpliced(4, 0, '[]'));
  },
  'the caret stays when another device changes the tree': async ({ tap, page, tell, field, hasKeyboard }) => {
    await tap('Lisbon');
    await page.keyboard.press('End');
    await page.keyboard.press('ArrowLeft');
    await tell('RenamedElsewhere', 'lisbon', 'Lisboa');
    await tell('ArchivedElsewhere', 'rome');
    await hasKeyboard('Lisbon');
    await page.keyboard.type('X');
    assert.equal(await field().inputValue(), 'LisboXn');
  },
  'the item is archived elsewhere: the field moves to the end and keeps the keyboard': async ({ tap, page, tell, rows, hasKeyboard }) => {
    await tap('Rome');
    await page.keyboard.press('End');
    await page.keyboard.type('!');
    await tell('ArchivedElsewhere', 'travel');
    await rows(['Ideas', 'Write a book', 'Inbox', '[Rome!]']);
    await hasKeyboard('Rome!');
    await page.keyboard.type('?');
    await rows(['Ideas', 'Write a book', 'Inbox', '[Rome!?]']);
  },
  'Capture over an open title and back to it, the caret where it was': async ({ tap, page, rows, hasKeyboard, field }) => {
    await tap('Rome');
    await page.keyboard.press('Home');
    await page.keyboard.press('ArrowRight');
    await page.getByTestId('capture').click();
    await page.getByTestId('capture-sheet').waitFor();
    await hasKeyboard('');
    await page.keyboard.type('Milk\n Oat');
    await page.keyboard.press('Escape');
    await page.getByTestId('capture-sheet').waitFor({ state: 'detached' });
    await rows([...everything.with(3, '[Rome]'), 'Milk', 'Oat']);
    await hasKeyboard('Rome');
    await page.keyboard.type('X');
    assert.equal(await field().inputValue(), 'RXome');
  },
  'the title of the Focus: the same field, Enter only ends it': async ({ page, rows }) => {
    await page.getByTestId('focus-travel').click();
    await page.getByTestId('heading-title').click();
    await page.keyboard.press('End');
    await page.keyboard.type('s\n');
    await page.getByTestId('heading-title').getByText('Travels', { exact: true }).waitFor();
    await rows(['Rome', 'Lisbon']);
  },
  'a sheet that arrives by itself waits and leaves the keyboard alone': async ({ below, page, tell, hasKeyboard }) => {
    await below('Rome');
    await page.keyboard.type('Flor');
    await tell('Arrives', 'import');
    await page.keyboard.type('ence');
    await hasKeyboard('Florence');
    assert.equal(await page.getByTestId('sheet').count(), 0);
    await page.keyboard.press('Escape');
    await page.getByTestId('sheet').waitFor();
  },
  'the page goes to the background: saved, and the field goes on': async ({ tap, page, tell, hasKeyboard }) => {
    await tap('Rome');
    await page.keyboard.press('End');
    await page.keyboard.type('!');
    await page.evaluate(() => {
      Object.defineProperty(document, 'visibilityState', { value: 'hidden', configurable: true });
      document.dispatchEvent(new Event('visibilitychange'));
    });
    await page.waitForTimeout(50);
    assert.equal(await tell('Written'), 1);
    await hasKeyboard('Rome!');
  },
  'a reload in the middle of a new line under Rome': async ({ below, page, rows, hasKeyboard, depth, ready }) => {
    await below('Rome');
    await page.keyboard.type(' Forum');
    await rows(everything.toSpliced(4, 0, '[Forum]'));
    await page.reload();
    await ready();
    await rows(everything.toSpliced(4, 0, '[Forum]'));
    await depth(2);
    await hasKeyboard('Forum');
  },
  'a typed letter draws only the one row again': async ({ tap, page, field, hasKeyboard }) => {
    await tap('Rome');
    await hasKeyboard('Rome');
    const drawn = () => page.getByTestId('row').evaluateAll(all => all.map(row => Number(row.dataset.drawn)));
    const before = await drawn();
    await page.keyboard.press('End');
    await page.keyboard.type('abc');
    assert.equal(await field().inputValue(), 'Romeabc');
    const more = (await drawn()).map((times, index) => times - before[index]);
    assert.deepEqual(more.toSpliced(3, 1), [0, 0, 0, 0, 0]);
    return `row itself drawn ${more[3]} times for 3 letters`;
  },
};

async function check(variant, name) {
  const context = await browser.newContext();
  const page = await context.newPage();
  page.setDefaultTimeout(4000);
  const errors = [];
  page.on('pageerror', error => errors.push(String(error)));
  page.on('console', message => { if (message.type() === 'error') errors.push(message.text()); });
  const until = async (read, expected) => {
    for (let wait = 0; wait < 40 && JSON.stringify(await read()) !== JSON.stringify(expected); wait++) await page.waitForTimeout(25);
    assert.deepEqual(await read(), expected);
  };
  const row = title => page.getByTestId('row').filter({ has: page.getByTestId('title').getByText(title, { exact: true }) });
  const field = () => page.getByTestId('title-input');
  const ready = () => page.getByTestId('row').first().waitFor({ timeout: 30000 });
  try {
    await page.goto(`http://localhost:5611/?${variant}`);
    await ready();
    const noted = await checks[name]({
      page, field, ready,
      tap: title => row(title).getByTestId('title').click(),
      below: title => row(title).getByTestId('below').click(),
      rows: expected => until(() => page.getByTestId('outline').getByTestId('row').evaluateAll(rows => rows.map(one => one.querySelector('[data-testid=title]')?.innerText ?? `[${one.querySelector('input')?.value}]`)), expected),
      depth: expected => until(() => page.getByTestId('outline').getByTestId('row').filter({ has: field() }).evaluate(one => parseInt(one.style.marginLeft)), expected),
      hasKeyboard: text => until(() => page.evaluate(() => document.activeElement.dataset.testid === 'title-input' ? document.activeElement.value : 'elsewhere'), text),
      tell: (...told) => page.evaluate(all => DotNet.invokeMethodAsync('LineSpike.Shell', ...all), told),
    });
    assert.deepEqual(errors, []);
    return `ok   ${variant} ${name}${noted ? `: ${noted}` : ''}`;
  } catch (error) {
    process.exitCode = 1;
    return `FAIL ${variant} ${name}: ${error.message.split('\n').slice(0, 22).join(' | ')} ${errors.slice(0, 1)}`;
  } finally {
    await context.close();
  }
}

const jobs = [...(process.argv[2] ?? 'ABCD')].flatMap(variant => Object.keys(checks).map(name => [variant, name]));
const results = [];
await Promise.all(Array.from({ length: 4 }, async () => {
  while (jobs.length > 0) results.push(await check(...jobs.shift()));
}));
console.log(results.sort((one, other) => one.slice(5).localeCompare(other.slice(5))).join('\n'));
await browser.close();
process.exit();
