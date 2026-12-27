// Drives the published app in headless Chromium. Usage: node browser.mjs [wwwroot] [port]
import path from 'node:path';
import assert from 'node:assert/strict';
import { keyboard, launch, open, ownBuild, serve } from './open.mjs';

const at = await serve(path.resolve(process.argv[2] ?? ownBuild), Number(process.argv[3] ?? 5601));
const browser = await launch();
const errors = [];
const everything = ['Ideas', 'Write a book', 'First chapter', 'Garden', 'Travel', 'Rome', 'Lisbon', 'Notebook'];

async function check(name, steps, query = '', ready) {
  const context = await browser.newContext();
  try {
    const page = await open(context, at + query, ready, errors);
    const pane = side => page.getByTestId(`pane-${side}`);
    const until = async (read, expected) => {
      for (let wait = 0; wait < 60 && JSON.stringify(await read()) !== JSON.stringify(expected); wait++) await page.waitForTimeout(25);
      assert.deepEqual(await read(), expected);
    };
    await steps({
      page, pane,
      row: (side, title) => pane(side).getByTestId('row').filter({ has: page.getByTestId('title').getByText(title, { exact: true }) }),
      titles: (side, expected) => until(() => pane(side).getByTestId('row').evaluateAll(rows => rows.map(row => row.querySelector('[data-testid=title]')?.innerText ?? `[${row.querySelector('input')?.value}]`)), expected),
      keyboardIs: expected => until(() => keyboard(page), expected),
    });
    console.log(`ok   ${name}`);
  } catch (error) {
    console.log(`FAIL ${name}: ${error.message.split('\n').slice(0, 30).join(' | ')}`);
    process.exitCode = 1;
  }
  await context.close();
}

await Promise.all([
  check('views: focus and search reach the outline, each pane has its own', async ({ page, pane, row, titles }) => {
    await titles('Left', everything);
    await row('Left', 'Ideas').getByTestId('title').click();
    await page.keyboard.press('Escape');
    await pane('Left').getByTestId('focus').click();
    await titles('Left', ['Write a book', 'First chapter', 'Garden']);
    await pane('Left').getByTestId('search').fill('BOOK');
    await titles('Left', ['Write a book']);
    assert.equal(await pane('Left').locator('mark').innerText(), 'book');
    await pane('Left').getByTestId('search').fill('');
    await pane('Left').getByTestId('focus-back').click();
    await titles('Left', everything);
    await titles('Right', everything);
  }),
  check('new line: it opens between two rows with the keyboard in it, Enter makes it an item', async ({ page, pane, row, titles, keyboardIs }) => {
    await row('Left', 'Rome').focus();
    await pane('Left').getByTestId('add-here').click();
    await keyboardIs('pane-Left / title-input');
    await page.keyboard.type('Florence');
    await titles('Left', everything.toSpliced(6, 0, '[Florence]'));
    await titles('Right', everything);
    assert.equal(await page.getByTestId('title-input').count(), 1);
    await page.keyboard.press('Enter');
    await titles('Right', everything.toSpliced(6, 0, 'Florence'));
    await keyboardIs('pane-Left / Florence / row');
  }),
  check('new line: Escape drops it and the keyboard goes back to the row above', async ({ page, pane, row, titles, keyboardIs }) => {
    await row('Right', 'Lisbon').focus();
    await pane('Right').getByTestId('add-here').click();
    await page.keyboard.type('Porto');
    await page.keyboard.press('Escape');
    await titles('Right', everything);
    await keyboardIs('pane-Right / Lisbon / row');
  }),
  check('renaming in place: Enter and leaving the field save, the keyboard stays where the user put it', async ({ page, pane, row, titles, keyboardIs }) => {
    await row('Left', 'Rome').getByTestId('title').click();
    await keyboardIs('pane-Left / title-input');
    await page.keyboard.press('End');
    await page.keyboard.type('!');
    await page.keyboard.press('Enter');
    await keyboardIs('pane-Left / Rome! / row');
    await row('Left', 'Lisbon').getByTestId('title').click();
    await page.keyboard.press('End');
    await page.keyboard.type('?');
    await pane('Right').getByTestId('search').click();
    await titles('Right', everything.with(5, 'Rome!').with(6, 'Lisbon?'));
    await keyboardIs('pane-Right / search');
  }),
  check('renaming: from one title straight into the next', async ({ page, row, titles, keyboardIs }) => {
    await row('Left', 'Rome').getByTestId('title').click();
    await page.keyboard.press('End');
    await page.keyboard.type('!');
    await row('Left', 'Lisbon').getByTestId('title').click();
    await keyboardIs('pane-Left / title-input');
    await titles('Left', everything.with(5, 'Rome!').with(6, '[Lisbon]'));
  }),
  check('renaming: an event from another device leaves field and caret alone', async ({ page, row, titles, keyboardIs }) => {
    await row('Left', 'Lisbon').getByTestId('title').click();
    await keyboardIs('pane-Left / title-input');
    await page.keyboard.press('End');
    await page.keyboard.press('ArrowLeft');
    await page.evaluate(() => document.querySelector('[data-testid=other-device]').click());
    await titles('Left', everything.toSpliced(5, 1).with(5, '[Lisbon]'));
    await keyboardIs('pane-Left / title-input');
    await page.keyboard.type('X');
    assert.equal(await page.getByTestId('title-input').inputValue(), 'LisboXn');
  }),
  check('circles: empty and full while selecting, read out as a checkbox with a name', async ({ page, pane, titles }) => {
    assert.equal(await page.getByTestId('circle').count(), 0);
    await pane('Left').getByTestId('select').click();
    assert.equal(await pane('Left').getByRole('checkbox').count(), 8);
    await pane('Left').getByRole('checkbox', { name: 'Select Rome', checked: false }).click();
    await pane('Left').getByRole('checkbox', { name: 'Select Rome', checked: true }).waitFor();
    assert.equal(await pane('Right').getByRole('checkbox').count(), 0);
    await pane('Left').getByTestId('archive').click();
    await titles('Right', everything.toSpliced(5, 1));
    await pane('Left').getByTestId('done').click();
    assert.equal(await page.getByTestId('circle').count(), 0);
  }),
  check('ticking: counter, All, None and Done stand in the bar while its usual contents wait', async ({ pane, row }) => {
    const bar = () => pane('Left').locator('> button').evaluateAll(all => all.map(one => one.innerText));
    await row('Left', 'Travel').getByTestId('fold').click();
    await pane('Left').getByTestId('select').click();
    assert.deepEqual(await bar(), ['All', 'Done', 'Archive', 'Tag “later”', 'Star']);
    await pane('Left').getByTestId('all').click();
    assert.equal(await pane('Left').getByTestId('counter').innerText(), '6 selected');
    assert.equal(await pane('Left').getByRole('checkbox', { checked: true }).count(), 6);
    assert.equal(await pane('Left').getByTestId('all').innerText(), 'None');
    await pane('Left').getByTestId('all').click();
    assert.equal(await pane('Left').getByTestId('counter').innerText(), '0 selected');
    await pane('Left').getByTestId('done').click();
    assert.equal((await bar()).length, 6);
  }),
  check('tags: a chip with a name, a tap filters, a second one ends it', async ({ pane, row, titles }) => {
    await row('Left', 'Rome').focus();
    await pane('Left').getByTestId('tag').click();
    await pane('Left').getByRole('button', { name: 'Tag later: show all with it' }).click();
    await titles('Left', ['Travel', 'Rome']);
    await titles('Right', everything);
    await pane('Left').getByTestId('chip').click();
    await titles('Left', everything);
  }),
  check('star: in both panes, gives way to the circle in one; ancestors in a search are faded', async ({ page, pane, row }) => {
    await row('Left', 'Rome').focus();
    await pane('Left').getByTestId('star').first().click();
    for (const side of ['Left', 'Right']) await pane(side).getByRole('button', { name: 'Take the star off Rome' }).waitFor();
    await pane('Left').getByTestId('select').click();
    await pane('Left').getByRole('button', { name: 'Take the star off Rome' }).waitFor({ state: 'detached' });
    await pane('Right').getByRole('button', { name: 'Take the star off Rome' }).click();
    await pane('Right').getByRole('button', { name: 'Take the star off Rome' }).waitFor({ state: 'detached' });
    await pane('Right').getByTestId('search').fill('rome');
    await page.waitForFunction(() => document.querySelectorAll('.faded').length === 1);
    assert.match(await pane('Right').locator('.faded').innerText(), /Travel/);
  }),
  check('added last: a look that depends on another item follows it', async ({ page, row, pane }) => {
    await row('Left', 'Travel').getByTestId('title').click();
    await page.keyboard.press('End');
    await page.keyboard.type('s');
    await page.keyboard.press('Enter');
    await pane('Right').getByRole('button', { name: 'In Travels' }).first().waitFor();
    assert.equal(await pane('Right').getByRole('button', { name: 'In Travels' }).count(), 2);
  }, '?with=where'),
  check('keyboard: arrows go from row to row, and a hit stays a tap on the title', async ({ page, pane, row, keyboardIs }) => {
    await row('Left', 'Travel').focus();
    await page.keyboard.press('ArrowDown');
    await keyboardIs('pane-Left / Rome / row');
    await page.keyboard.press('End');
    await keyboardIs('pane-Left / Notebook / row');
    await pane('Left').getByTestId('search').fill('rome');
    await pane('Left').locator('mark').click();
    await keyboardIs('pane-Left / title-input');
  }),
  ...['outline', 'multi-select', 'focus', 'search', 'archive', 'tags', 'star', 'bar', 'targets', 'interaction', 'decorations'].map(without => check(`without ${without} the rest is drawn and works`, async ({ page, pane, row, titles }) => {
    const there = async id => await pane('Left').getByTestId(id).count() > 0;
    for (const [id, owner] of Object.entries({ row: 'outline', 'add-here': 'outline', focus: 'focus', search: 'search', archive: 'archive', tag: 'tags', select: 'multi-select', star: 'star' })) {
      const needsBar = !['row', 'search'].includes(id);
      assert.equal(await there(id), without !== owner && !(needsBar && without === 'bar'), id);
    }
    if (!['outline', 'bar', 'targets', 'interaction'].includes(without)) {
      await row('Left', 'Rome').focus();
      await pane('Left').getByTestId('add-here').click();
      await page.keyboard.type('Florence');
      await page.keyboard.press('Enter');
      await titles('Right', everything.toSpliced(6, 0, 'Florence'));
    }
  }, `?without=${without}`, 'section')),
]);

console.log(`console errors: ${errors.length}`, errors.slice(0, 3));
if (errors.length > 0) process.exitCode = 1;
await browser.close();
process.exit();
