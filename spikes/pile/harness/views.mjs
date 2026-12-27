// Collapsed items per view, "All", and Back out of a filter. Usage: node views.mjs [wwwroot]
import assert from 'node:assert/strict';
import { check, everything, finish } from './check.mjs';

await Promise.all([
  check('collapsed: a saved view has its own, a search leaves nothing behind', async ({ pane, row, titles }) => {
    const collapsed = everything.toSpliced(5, 2);
    await row('Left', 'Travel').getByTestId('fold').click();
    await titles('Left', collapsed);
    await titles('Right', collapsed);
    await pane('Left').getByTestId('saved-view').click();
    await titles('Left', ['Ideas', 'Write a book', 'First chapter', 'Garden', 'Travel', 'Rome', 'Notebook']);
    await row('Left', 'Ideas').getByTestId('fold').click();
    await titles('Left', ['Ideas', 'Travel', 'Rome', 'Notebook']);
    await titles('Right', collapsed);
    await pane('Right').getByTestId('saved-view').click();
    await titles('Right', ['Ideas', 'Travel', 'Rome', 'Notebook']);
    await pane('Left').getByTestId('saved-view').click();
    await titles('Left', collapsed);
    await pane('Left').getByTestId('search').fill('lisbon');
    await titles('Left', ['Travel', 'Lisbon']);
    await row('Left', 'Travel').getByTestId('fold').click();
    await titles('Left', ['Travel']);
    await pane('Left').getByTestId('search').fill('');
    await titles('Left', collapsed);
  }),
  check('collapsing while a title is written saves it first', async ({ page, row, title, titles, keyboardIs }) => {
    await title('Left', 'Rome');
    await page.keyboard.press('End');
    await page.keyboard.type('!');
    await row('Left', 'Travel').getByTestId('fold').click();
    await titles('Left', everything.toSpliced(5, 2));
    await keyboardIs('pane-Left / Travel / row');
    await row('Left', 'Travel').getByTestId('fold').click();
    await titles('Left', everything.with(5, 'Rome!'));
  }),
  check('All: what shows when it is tapped; the label follows what shows', async ({ pane, row }) => {
    await pane('Left').getByTestId('select').click();
    await pane('Left').getByTestId('search').fill('rome');
    await pane('Left').getByTestId('all').click();
    assert.equal(await pane('Left').getByTestId('counter').innerText(), '2 selected');
    assert.equal(await pane('Left').getByTestId('all').innerText(), 'None');
    await pane('Left').getByTestId('search').fill('');
    await row('Left', 'Ideas').waitFor();
    assert.equal(await pane('Left').getByTestId('all').innerText(), 'All');
  }),
  check("Back, the browser's, ends a tag filter", async ({ page, pane, row, titles, depth, keyboardIs }) => {
    await row('Left', 'Rome').focus();
    await pane('Left').getByTestId('tag').click();
    await row('Left', 'Rome').getByTestId('chip').click();
    await titles('Left', ['Travel', 'Rome']);
    await depth(1);
    await page.evaluate(() => history.back());
    await titles('Left', everything);
    await depth(0);
  }),
]);
await finish();
