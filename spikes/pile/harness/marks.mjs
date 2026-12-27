// Marks in a title, typed and tapped. Usage: node marks.mjs [wwwroot]
import assert from 'node:assert/strict';
import { check, everything, finish } from './check.mjs';

const chips = (pane, row, title) => row('Left', title).getByTestId('chip').evaluateAll(all => all.map(one => one.innerText));

await Promise.all([
  check('outline: title, note and tag from one line; a tap on a suggestion leaves the keyboard in the field', async ({ page, pane, row, titles, keyboardIs, until }) => {
    await row('Left', 'Rome').focus();
    await pane('Left').getByTestId('add-here').click();
    await page.keyboard.type('Silence @@Essays\n');
    await titles('Left', everything.toSpliced(6, 0, 'Silence', '[]'));
    await page.keyboard.type('Paper ## beats screens @@E');
    await page.getByTestId('suggestion').getByText('Essays').click();
    await keyboardIs('pane-Left / title-input');
    assert.equal(await page.getByTestId('title-input').inputValue(), 'Paper ## beats screens @@Essays ');
    assert.equal(await page.getByTestId('suggestion').count(), 0);
    await page.keyboard.type('@@warm');
    await page.keyboard.press('Enter');
    await page.keyboard.press('Escape');
    await titles('Right', everything.toSpliced(6, 0, 'Silence', 'Paper'));
    await until(() => chips(pane, row, 'Paper'), ['Essays', 'warm']);
    await keyboardIs('pane-Left / Paper / row');
    await pane('Left').getByTestId('focus').click();
    assert.equal(await page.getByTestId('focus-note').innerText(), 'beats screens');
  }),
  check('Capture: a template by tap, and its child', async ({ page, titles }) => {
    await page.getByTestId('capture').click();
    await page.keyboard.type('::');
    assert.equal(await page.getByTestId('suggestion').count(), 2);
    await page.getByTestId('suggestion').getByText('trip').tap();
    await page.keyboard.type('Siena @@quiet\n');
    await page.keyboard.press('Escape');
    await titles('Left', [...everything, 'Trip to Siena', 'What stayed with me']);
  }, '', undefined, { hasTouch: true }),
  check('the title of a Focus: the same marks', async ({ page, pane, row }) => {
    await row('Left', 'Rome').focus();
    await pane('Left').getByTestId('focus').click();
    await page.getByTestId('focus-title').click();
    await page.keyboard.press('End');
    await page.keyboard.type(' ## in May @@quiet\n');
    await page.getByTestId('focus-title').getByText('Rome', { exact: true }).waitFor();
    assert.equal(await page.getByTestId('focus-note').innerText(), 'in May');
    await row('Right', 'Rome').getByRole('button', { name: 'Tag quiet' }).waitFor();
  }),
  check('the page goes to the background in the middle of a mark: saved as typed, the field goes on, Enter finishes it', async ({ page, pane, title, titles, row, until, keyboardIs }) => {
    await title('Left', 'Rome');
    await page.keyboard.press('End');
    await page.keyboard.type(' @@la');
    await page.evaluate(() => {
      Object.defineProperty(document, 'visibilityState', { value: 'hidden', configurable: true });
      document.dispatchEvent(new Event('visibilitychange'));
    });
    await titles('Right', everything.with(5, 'Rome @@la'));
    await keyboardIs('pane-Left / title-input');
    await page.keyboard.type('ter');
    await titles('Right', everything.with(5, 'Rome @@la'));
    await page.keyboard.press('Enter');
    await page.keyboard.press('Escape');
    await titles('Right', everything);
    await until(() => row('Right', 'Rome').getByTestId('chip').allInnerTexts(), ['later']);
  }),
  check('a template in the title of an item that is there: no suggestions, it stays text', async ({ page, title, titles }) => {
    await title('Left', 'Rome');
    await page.keyboard.press('Home');
    await page.keyboard.type('::');
    assert.equal(await page.getByTestId('suggestion').count(), 0);
    await page.keyboard.type('trip ');
    await page.keyboard.press('Enter');
    await page.keyboard.press('Escape');
    await titles('Right', everything.with(5, '::trip Rome'));
  }),
  check('a backslash keeps the mark', async ({ page, title, titles }) => {
    await title('Left', 'Rome');
    await page.keyboard.press('End');
    await page.keyboard.type(' \\## and \\@@no');
    await page.keyboard.press('Enter');
    await page.keyboard.press('Escape');
    await titles('Left', everything.with(5, 'Rome \\## and \\@@no'));
  }),
]);
await finish();
