// The pile of pages of a pane, as the browser shows it. Usage: node pile.mjs [wwwroot]
import assert from 'node:assert/strict';
import { check, everything, finish } from './check.mjs';

const helpers = ({ page, pane, until }) => ({
  node: (side, title) => pane(side).getByTestId('node').filter({ has: page.getByTestId('node-title').getByText(title, { exact: true }) }),
  shows: (side, expected) => until(() => pane(side).getByTestId('node-title').allInnerTexts(), expected),
  onNode: expected => until(() => page.evaluate(() => document.activeElement.closest('[data-testid=node]')?.dataset.item ?? document.activeElement.dataset.testid ?? document.activeElement.tagName), expected),
  scrolled: (side, expected) => until(() => pane(side).getByTestId('outline').evaluate(one => one.scrollTop), expected),
});
const aroundRome = ['Rome', 'Write a book', 'Notebook', 'Lisbon'];
const heading = pane => pane.getByTestId('focus-title');

await Promise.all([
  ...['Left', 'Right'].map(side => check(`${side}: Focus from the map, a map from inside that Focus, and all the way back`, async all => {
    const { page, pane, row, titles, depth, keyboardIs } = all;
    const { node, shows, onNode } = helpers(all);
    const other = side === 'Left' ? 'Right' : 'Left';
    await row(side, 'Travel').focus();
    await pane(side).getByTestId('map').click();
    await shows(side, ['Travel', 'Garden', 'Write a book']);
    await pane(side).getByTestId('focus').click();
    await titles(side, ['Rome', 'Lisbon']);
    assert.equal(await pane(side).getByTestId('map').and(page.locator('div')).count(), 0);
    assert.equal(await heading(pane(side)).innerText(), 'Travel');
    await row(side, 'Lisbon').focus();
    await pane(side).getByTestId('map').click();
    await shows(side, ['Lisbon', 'Ideas', 'Rome']);
    assert.equal(await heading(pane(side)).count(), 0);
    await onNode('lisbon');
    await titles(other, everything);
    await depth(3);
    await page.evaluate(() => history.back());
    await titles(side, ['Rome', 'Lisbon']);
    await keyboardIs(`pane-${side} / Lisbon / row`);
    await page.evaluate(() => history.back());
    await shows(side, ['Travel', 'Garden', 'Write a book']);
    await onNode('travel');
    await pane(side).getByTestId('map-close').click();
    await titles(side, everything);
    await keyboardIs(`pane-${side} / Travel / row`);
    await depth(0);
  })),
  ...Object.entries({
    'the button': page => page.getByTestId('back').click(),
    "the browser's": page => page.evaluate(() => history.back()),
    'the close mark': page => page.getByTestId('map-close').click(),
  }).map(([name, back]) => check(`Back from the map, by ${name}: the row is selected and the list stands where it stood`, async all => {
    const { page, pane, row, keyboardIs } = all;
    const list = pane('Left').getByTestId('outline');
    await list.evaluate(one => { one.scrollTop = 4000; });
    await row('Left', 'Thought 170').focus();
    const before = await list.evaluate(one => one.scrollTop);
    assert.ok(before > 3000, `${before}`);
    await pane('Left').getByTestId('map').click();
    await pane('Left').getByTestId('node').waitFor();
    await back(page);
    await list.waitFor();
    await helpers(all).scrolled('Left', before);
    await keyboardIs('pane-Left / Thought 170 / row');
    await helpers(all).scrolled('Right', 0);
  }, '?items=300')),
  check('the browser takes three pages at once: the position is there too', async all => {
    const { page, pane, row, depth } = all;
    const { node, scrolled } = helpers(all);
    const list = pane('Left').getByTestId('outline');
    await list.evaluate(one => { one.scrollTop = 4000; });
    await row('Left', 'Thought 170').focus();
    await pane('Left').getByTestId('map').click();
    await node('Left', 'Thought 170').waitFor();
    await pane('Left').getByTestId('focus').click();
    await pane('Left').getByTestId('focus-title').waitFor();
    await pane('Left').getByTestId('map').click();
    await depth(3);
    await page.evaluate(() => history.go(-3));
    await scrolled('Left', 4000);
    await depth(0);
  }, '?items=300'),
  check('a menu over the rows, and the list stands where it stood', async all => {
    const { page, pane, row } = all;
    const list = pane('Left').getByTestId('outline');
    await list.evaluate(one => { one.scrollTop = 4000; });
    await row('Left', 'Thought 170').focus();
    await row('Left', 'Thought 170').getByTestId('more').click();
    await page.getByTestId('overlay-menu').waitFor();
    await page.keyboard.press('Escape');
    await all.keyboardIs('pane-Left / Thought 170 / row');
    await helpers(all).scrolled('Left', 4000);
  }, '?items=300'),
  check('archived elsewhere: a page below goes without a sign, the top one with its map', async all => {
    const { page, pane, row, titles, depth, tell, keyboardIs } = all;
    const { node, shows, onNode } = helpers(all);
    await row('Left', 'Garden').focus();
    await pane('Left').getByTestId('map').click();
    await node('Left', 'Travel').click();
    await node('Left', 'Travel').click();
    await depth(2);
    await tell('ArchiveElsewhere', 'garden');
    await depth(1);
    await shows('Left', ['Travel', 'Write a book']);
    await onNode('travel');
    await tell('ArchiveElsewhere', 'travel');
    await titles('Left', ['Ideas', 'Write a book', 'First chapter', 'Notebook']);
    await depth(0);
    await keyboardIs('pane-Left / First chapter / row');
  }),
  check('a page goes below while the user types in the search field: the keyboard stays there', async all => {
    const { page, pane, row, tell, keyboardIs, depth } = all;
    await row('Left', 'Travel').focus();
    await pane('Left').getByTestId('focus').click();
    await pane('Left').getByTestId('search').click();
    await page.keyboard.type('n');
    await depth(2);
    await tell('ArchiveElsewhere', 'travel');
    await depth(1);
    await keyboardIs('pane-Left / search');
  }),
  check('Focus from the menu over a title being written: the heading has the new title, Back finds it in the row', async all => {
    const { page, pane, title, titles } = all;
    await title('Left', 'Travel');
    await page.keyboard.press('End');
    await page.keyboard.type('s');
    await pane('Left').getByTestId('more').click();
    await page.getByTestId('menu-focus').click();
    await heading(pane('Left')).getByText('Travels', { exact: true }).waitFor();
    await titles('Left', ['Rome', 'Lisbon']);
    await page.getByTestId('back').click();
    await titles('Left', everything.with(4, 'Travels'));
  }),
]);
await finish();
