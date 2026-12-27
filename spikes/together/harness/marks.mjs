// Marks in a title, typed and tapped. Usage: node marks.mjs [wwwroot]
import assert from 'node:assert/strict';
import { check, everything, finish } from './check.mjs';

const chips = (pane, row, title) => row('Left', title).getByTestId('chip').evaluateAll(all => all.map(one => one.innerText));

await Promise.all([
  check('outline: title, note and tag from one line; a tap on a suggestion leaves the keyboard in the field', async ({ page, pane, row, titles, keyboardIs, until }) => {
    await row('Left', 'Rome').focus();
    await pane('Left').getByTestId('add-here').click();
    await page.keyboard.type('Milk @@Einkauf\n');
    await titles('Left', everything.toSpliced(6, 0, 'Milk', '[]'));
    await page.keyboard.type('Socken ## the grey ones @@E');
    await page.getByTestId('suggestion').getByText('Einkauf').click();
    await keyboardIs('pane-Left / title-input');
    assert.equal(await page.getByTestId('title-input').inputValue(), 'Socken ## the grey ones @@Einkauf ');
    assert.equal(await page.getByTestId('suggestion').count(), 0);
    await page.keyboard.type('@@warm');
    await page.keyboard.press('Enter');
    await page.keyboard.press('Escape');
    await titles('Right', everything.toSpliced(6, 0, 'Milk', 'Socken'));
    await until(() => chips(pane, row, 'Socken'), ['Einkauf', 'warm']);
    await keyboardIs('pane-Left / Socken / row');
    await pane('Left').getByTestId('focus').click();
    assert.equal(await page.getByTestId('focus-note').innerText(), 'the grey ones');
  }),
  check('Capture: a template by tap, and its child', async ({ page, titles }) => {
    await page.getByTestId('capture').click();
    await page.keyboard.type('::');
    assert.equal(await page.getByTestId('suggestion').count(), 2);
    await page.getByTestId('suggestion').getByText('trip').tap();
    await page.keyboard.type('Siena @@bald\n');
    await page.keyboard.press('Escape');
    await titles('Left', [...everything, 'Trip to Siena', 'Packing list']);
  }, '', undefined, { hasTouch: true }),
  check('the title of a Focus: the same marks', async ({ page, pane, row }) => {
    await row('Left', 'Rome').focus();
    await pane('Left').getByTestId('focus').click();
    await page.getByTestId('focus-title').click();
    await page.keyboard.press('End');
    await page.keyboard.type(' ## in May @@bald\n');
    await page.getByTestId('focus-title').getByText('Rome', { exact: true }).waitFor();
    assert.equal(await page.getByTestId('focus-note').innerText(), 'in May');
    await row('Right', 'Rome').getByRole('button', { name: 'Tag bald' }).waitFor();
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
