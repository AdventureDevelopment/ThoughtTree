// The plain connection map in a pane. Usage: node map.mjs [wwwroot]
import assert from 'node:assert/strict';
import { check, everything, finish } from './check.mjs';

const helpers = ({ page, pane, until }) => ({
  node: title => pane('Left').getByTestId('node').filter({ has: page.getByTestId('node-title').getByText(title, { exact: true }) }),
  shows: expected => until(() => pane('Left').getByTestId('node-title').allInnerTexts(), expected),
  has: expected => until(() => page.evaluate(() => document.activeElement.closest('[data-testid=node]')?.dataset.item ?? document.activeElement.dataset.testid ?? document.activeElement.tagName), expected),
});
const aroundRome = ['Rome', 'Write a book', 'Notebook', 'Lisbon'];

await Promise.all([
  check('one tap selects, a second one puts it in the middle, the browser\'s Back returns', async all => {
    const { page, pane, row, titles, depth, keyboardIs } = all;
    const { node, shows, has } = helpers(all);
    await row('Left', 'Rome').focus();
    await pane('Left').getByTestId('map').click();
    await shows(aroundRome);
    await has('rome');
    assert.equal(await pane('Left').getByTestId('outline').count(), 0);
    await titles('Right', everything);
    await node('Lisbon').tap();
    await has('lisbon');
    await shows(aroundRome);
    await node('Lisbon').tap();
    await shows(['Lisbon', 'Ideas', 'Rome']);
    await has('lisbon');
    await depth(2);
    await page.evaluate(() => history.back());
    await shows(aroundRome);
    await has('lisbon');
    await page.evaluate(() => history.back());
    await titles('Left', everything);
    await keyboardIs('pane-Left / Rome / row');
  }, '', undefined, { hasTouch: true }),
  check('keyboard: arrows go round, Enter puts it in the middle, the other pane and back', async all => {
    const { page, pane, row, keyboardIs } = all;
    const { node, shows, has } = helpers(all);
    await row('Left', 'Rome').focus();
    await pane('Left').getByTestId('map').click();
    await has('rome');
    await page.keyboard.press('ArrowRight');
    await has('book');
    await row('Right', 'Travel').click({ position: { x: 200, y: 5 } });
    await keyboardIs('pane-Right / Travel / row');
    await node('Lisbon').click();
    await has('lisbon');
    await page.keyboard.press('Enter');
    await shows(['Lisbon', 'Ideas', 'Rome']);
  }),
  check('ticking on the map: circles, All, a command on the ticked ones, chips', async all => {
    const { pane, row } = all;
    const { node, shows, has } = helpers(all);
    await row('Left', 'Rome').focus();
    await pane('Left').getByTestId('map').click();
    await pane('Left').getByTestId('select').click();
    await node('Lisbon').getByRole('checkbox').click();
    assert.equal(await pane('Left').getByTestId('counter').innerText(), '1 selected');
    await shows(aroundRome);
    await pane('Left').getByTestId('all').click();
    assert.equal(await pane('Left').getByRole('checkbox', { checked: true }).count(), 4);
    await pane('Left').getByTestId('tag').click();
    await pane('Left').getByTestId('done').click();
    assert.equal(await pane('Left').getByTestId('chip').count(), 4);
    await row('Right', 'Lisbon').getByTestId('chip').waitFor();
    await pane('Left').getByTestId('search').fill('book');
    await shows(['Rome', 'Write a book', 'Notebook']);
    assert.equal(await pane('Left').locator('.node.faded').count(), 1);
  }),
  check('menu on a node: Escape gives the keyboard back to it; archived elsewhere', async all => {
    const { page, pane, row, keyboardIs, tell } = all;
    const { node, shows, has } = helpers(all);
    await row('Left', 'Rome').focus();
    await pane('Left').getByTestId('map').click();
    await node('Lisbon').click();
    await node('Lisbon').getByTestId('more').click();
    await keyboardIs('overlay-menu');
    await page.keyboard.press('Escape');
    await has('lisbon');
    await tell('ArchiveElsewhere', 'lisbon');
    await shows(aroundRome.slice(0, 3));
    await has('rome');
  }),
  // Does not fit yet: the position lives in the outline's component, and that is gone while the map shows.
  check('Back from the map: the row is selected again, the scroll position is lost', async all => {
    const { page, pane, row } = all;
    const list = pane('Left').getByTestId('outline');
    await list.evaluate(one => { one.scrollTop = 4000; });
    await row('Left', 'Thought 170').focus();
    await pane('Left').getByTestId('map').click();
    await pane('Left').getByTestId('node').waitFor();
    await page.getByTestId('back').click();
    await list.waitFor();
    await page.waitForTimeout(100);
    await all.keyboardIs('pane-Left / Thought 170 / row');
    assert.equal(await list.evaluate(one => one.scrollTop), 0);
  }, '?items=300'),
  check('without the outline the map is drawn and works', async all => {
    const { pane } = all;
    const { node, shows } = helpers(all);
    await pane('Left').getByTestId('map').click();
    await shows(['Ideas', 'Lisbon']);
    await node('Lisbon').click();
    await node('Lisbon').click();
    await shows(['Lisbon', 'Ideas', 'Rome']);
  }, '?without=outline', 'section'),
]);
await finish();
