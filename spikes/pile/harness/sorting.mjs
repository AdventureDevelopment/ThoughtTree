// Sorting is on (D-88). Usage: node sorting.mjs [wwwroot]
import assert from 'node:assert/strict';
import { check, everything, finish } from './check.mjs';

const touch = ['', undefined, { hasTouch: true }];
const select = pane => pane.getByRole('button', { name: 'Select', exact: true });
const ticked = ({ pane, until }, side, expected) => until(() => pane(side).getByRole('checkbox', { checked: true }).evaluateAll(all => all.map(one => one.getAttribute('aria-label').replace('Select ', ''))), expected);

await Promise.all([
  check('begun by the button while a title is open: saved, no field, no Capture button; both are back after Done', async all => {
    const { page, pane, title, titles, keyboardIs } = all;
    await title('Left', 'Rome');
    await page.keyboard.press('End');
    await page.keyboard.type('!');
    await select(pane('Left')).tap();
    await titles('Right', everything.with(5, 'Rome!'));
    assert.equal(await page.getByTestId('title-input').count(), 0);
    assert.equal(await page.getByTestId('capture').count(), 0);
    await pane('Left').getByTestId('done').tap();
    await page.getByTestId('capture').waitFor();
    await title('Left', 'Rome!');
    await keyboardIs('pane-Left / title-input');
  }, ...touch),
  check('begun from the menu over the open title: saved, and the row has the keyboard', async all => {
    const { page, pane, title, titles, keyboardIs } = all;
    await title('Left', 'Rome');
    await page.keyboard.press('End');
    await page.keyboard.type('!');
    await pane('Left').getByTestId('more').tap();
    await page.getByTestId('menu-select').tap();
    await titles('Left', everything.with(5, 'Rome!'));
    await keyboardIs('pane-Left / Rome! / row');
  }, ...touch),
  check('a tap on a title: ticks an item without children, expands and collapses one with, opens nothing', async all => {
    const { page, pane, row, titles, keyboardIs } = all;
    const tap = title => row('Left', title).getByTestId('title').tap();
    await select(pane('Left')).tap();
    await tap('Rome');
    await ticked(all, 'Left', ['Rome']);
    await keyboardIs('pane-Left / Rome / row');
    await tap('Garden');
    await ticked(all, 'Left', ['Garden', 'Rome']);
    await tap('Rome');
    await ticked(all, 'Left', ['Garden']);
    await tap('Travel');
    await titles('Left', everything.toSpliced(5, 2));
    await ticked(all, 'Left', ['Garden']);
    await tap('Travel');
    await titles('Left', everything);
    await row('Left', 'Travel').getByRole('checkbox').tap();
    await ticked(all, 'Left', ['Garden', 'Travel']);
    assert.equal(await page.getByTestId('title-input').count(), 0);
    assert.equal(await pane('Left').getByTestId('counter').innerText(), '2 selected');
  }, ...touch),
  check('the other pane: writing there ends, a tap on a title selects the row and opens nothing', async all => {
    const { page, pane, title, titles, keyboardIs } = all;
    await title('Right', 'Lisbon');
    await page.keyboard.press('End');
    await page.keyboard.type('!');
    await select(pane('Left')).tap();
    await titles('Right', everything.with(6, 'Lisbon!'));
    await title('Right', 'Garden');
    await keyboardIs('pane-Right / Garden / row');
    assert.equal(await page.getByTestId('title-input').count(), 0);
    assert.equal(await pane('Right').getByTestId('add-here').isDisabled(), true);
  }, ...touch),
]);
await finish();
