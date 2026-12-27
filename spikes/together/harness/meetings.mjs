// A line with typed text, and something else begins or ends. Usage: node meetings.mjs [wwwroot]
import assert from 'node:assert/strict';
import { check, everything, finger, finish } from './check.mjs';

const field = 'pane-Left / title-input';
const writing = async ({ page, title }, at, text) => {
  await title('Left', at);
  await page.keyboard.press('End');
  await page.keyboard.type(text);
};

await Promise.all([
  check('line: Enter, space and Backspace keep the keyboard, also when the row passes others', async ({ page, pane, row, titles, keyboardIs }) => {
    await row('Left', 'Rome').focus();
    await pane('Left').getByTestId('add-here').click();
    await page.keyboard.type('Florence\n Uffizi');
    await titles('Left', everything.toSpliced(6, 0, 'Florence', '[Uffizi]'));
    for (let press = 0; press < 8; press++) await page.keyboard.press('Backspace');
    await titles('Left', everything.toSpliced(6, 0, 'Florence').toSpliced(8, 0, '[]'));
    await keyboardIs(field);
    await page.keyboard.type('Work');
    await titles('Left', everything.toSpliced(6, 0, 'Florence').toSpliced(8, 0, '[Work]'));
  }),
  check('Back with nothing open: the line and the keyboard stay, by button and by browser', async all => {
    const { page, titles, keyboardIs } = all;
    await writing(all, 'Rome', '!');
    await page.getByTestId('back').click();
    await page.getByTestId('at-the-start').waitFor();
    await page.evaluate(() => history.back());
    await page.waitForTimeout(100);
    await titles('Left', everything.with(5, '[Rome!]'));
    await keyboardIs(field);
  }),
  check("Back, the browser's, out of a Focus: the line is saved, the keyboard on the row of before", async all => {
    const { page, pane, row, titles, keyboardIs, depth } = all;
    await row('Left', 'Travel').focus();
    await pane('Left').getByTestId('focus').click();
    await titles('Left', ['Rome', 'Lisbon']);
    await depth(1);
    await writing(all, 'Rome', '!');
    await page.evaluate(() => history.back());
    await titles('Left', everything.with(5, 'Rome!'));
    await keyboardIs('pane-Left / Travel / row');
    await depth(0);
  }),
  check('a tap into the other pane: saved, and the keyboard where the tap was', async all => {
    const { row, titles, keyboardIs, title } = all;
    await writing(all, 'Rome', '!');
    await row('Right', 'Travel').click({ position: { x: 200, y: 5 } });
    await titles('Left', everything.with(5, 'Rome!'));
    await keyboardIs('pane-Right / Travel / row');
    await writing(all, 'Rome!', '?');
    await title('Right', 'Lisbon');
    await titles('Right', everything.with(5, 'Rome!?').with(6, '[Lisbon]'));
    await keyboardIs('pane-Right / title-input');
  }),
  check('ticking: a circle is ticked while the title is open; the button Select ends the writing', async all => {
    const { page, pane, titles, keyboardIs } = all;
    await writing(all, 'Rome', '!');
    await pane('Left').getByTestId('select').click();
    await titles('Left', everything.with(5, 'Rome!'));
    await writing(all, 'Rome!', '?');
    await pane('Left').getByRole('checkbox', { name: 'Select Rome!' }).click();
    await keyboardIs(field);
    await page.keyboard.type('.');
    await titles('Left', everything.with(5, '[Rome!?.]'));
    assert.equal(await pane('Left').getByTestId('counter').innerText(), '1 selected');
  }),
  check('drag by touch: another row, the title stays open with the keyboard', async all => {
    const { page, titles, middle, keyboardIs } = all;
    const touch = await finger(page);
    await writing(all, 'Lisbon', '!');
    await touch.down(await middle('Left', 'Notebook'));
    await page.getByTestId('finger').waitFor();
    await touch.move(await middle('Left', 'Rome', 0.8));
    await touch.up();
    await titles('Left', ['Ideas', 'Write a book', 'First chapter', 'Garden', 'Travel', 'Rome', 'Notebook', '[Lisbon!]']);
    await keyboardIs(field);
  }, '', undefined, { hasTouch: true }),
  check('drag by touch: the row written in goes with its text and keeps the keyboard', async all => {
    const { page, pane, titles, middle, keyboardIs } = all;
    const touch = await finger(page);
    await writing(all, 'Lisbon', '!');
    const box = await pane('Left').getByTestId('row').nth(6).boundingBox();
    await touch.down({ x: box.x + box.width - 20, y: box.y + 10 });
    await page.getByTestId('finger').waitFor();
    await touch.move(await middle('Left', 'Ideas', 0.2));
    await touch.up();
    await titles('Left', ['[Lisbon!]', ...everything.toSpliced(6, 1)]);
    await keyboardIs(field);
    await page.keyboard.type('?');
    await titles('Left', ['[Lisbon!?]', ...everything.toSpliced(6, 1)]);
  }, '', undefined, { hasTouch: true }),
  check('drag by mouse: pressing beside the field ends the writing, then lifts the row', async all => {
    const { page, pane, titles, middle } = all;
    await writing(all, 'Lisbon', '!');
    const box = await pane('Left').getByTestId('row').nth(6).boundingBox();
    const to = await middle('Left', 'Ideas', 0.2);
    await page.mouse.move(box.x + box.width - 20, box.y + 10);
    await page.mouse.down();
    await page.getByTestId('finger').waitFor();
    await page.mouse.move(to.x, to.y, { steps: 3 });
    await page.mouse.up();
    await titles('Left', ['Lisbon!', ...everything.toSpliced(6, 1)]);
  }),
  check('menu over the title: saved, ✕ and Escape bring the caret back to where it was', async all => {
    const { page, pane, titles, keyboardIs } = all;
    await writing(all, 'Rome', '!');
    await page.keyboard.press('Home');
    await page.keyboard.press('ArrowRight');
    await pane('Left').getByTestId('more').click();
    await keyboardIs('overlay-menu');
    await titles('Right', everything.with(5, 'Rome!'));
    await page.keyboard.press('Escape');
    await keyboardIs(field);
    await page.keyboard.type('X');
    await titles('Left', everything.with(5, '[RXome!]'));
  }),
  check('archive from the menu over the title: the row goes, its neighbour has the keyboard', async all => {
    const { page, pane, titles, keyboardIs } = all;
    await writing(all, 'Rome', '!');
    await pane('Left').getByTestId('more').click();
    await page.getByTestId('menu-archive').click();
    await titles('Left', everything.toSpliced(5, 1));
    await keyboardIs('pane-Left / Travel / row');
  }),
  check('Capture over the title, by the button; Escape and the caret is where it was', async all => {
    const { page, titles, keyboardIs, depth } = all;
    await writing(all, 'Rome', '!');
    await page.keyboard.press('Home');
    await page.keyboard.press('ArrowRight');
    await page.getByTestId('capture').click();
    await keyboardIs('title-input');
    await depth(1);
    await page.keyboard.type('Milk\n Oat');
    await page.keyboard.press('Escape');
    await page.getByTestId('capture-sheet').waitFor({ state: 'detached' });
    await titles('Left', [...everything.with(5, '[Rome!]'), 'Milk', 'Oat']);
    await keyboardIs(field);
    await depth(0);
    await page.keyboard.type('X');
    await titles('Left', [...everything.with(5, '[RXome!]'), 'Milk', 'Oat']);
  }),
  check("Capture over a selected row: tapping outside, Close and the browser's Back keep the text", async ({ page, row, titles, keyboardIs }) => {
    await row('Left', 'Rome').focus();
    const kept = [];
    for (const [text, close] of Object.entries({
      Milk: () => page.getByTestId('capture-outside').click({ position: { x: 5, y: 300 } }),
      Bread: () => page.getByTestId('capture-close').click(),
      Eggs: () => page.evaluate(() => history.back()),
    })) {
      await page.getByTestId('capture').click();
      await keyboardIs('title-input');
      await page.keyboard.type(text);
      await close();
      await page.getByTestId('capture-sheet').waitFor({ state: 'detached' });
      kept.unshift(text);
      await titles('Left', [...everything, ...kept]);
      await keyboardIs('pane-Left / Rome / row');
    }
  }),
  check('a tag filter begins by a tap on a chip while a title is open: the row goes to the end with the keyboard', async all => {
    const { page, pane, row, titles, keyboardIs, depth } = all;
    await row('Left', 'Lisbon').focus();
    await pane('Left').getByTestId('tag').click();
    await writing(all, 'Rome', '!');
    await row('Left', 'Lisbon').getByTestId('chip').click();
    await titles('Left', ['Travel', 'Lisbon', '[Rome!]']);
    await keyboardIs(field);
    await page.keyboard.type('?');
    await depth(1);
    await page.getByTestId('back').click();
    await titles('Left', everything.with(5, '[Rome!?]'));
    await keyboardIs(field);
  }),
  check('a search begins: the title is saved, the keyboard is in the search field', async all => {
    const { page, pane, titles, keyboardIs } = all;
    await writing(all, 'Rome', '!');
    await pane('Left').getByTestId('search').click();
    await page.keyboard.type('book');
    await titles('Left', ['Ideas', 'Write a book', 'Notebook']);
    await titles('Right', everything.with(5, 'Rome!'));
    await keyboardIs('pane-Left / search');
  }),
  check('archived and moved elsewhere: the field keeps text and keyboard', async all => {
    const { page, titles, keyboardIs, tell } = all;
    await writing(all, 'Lisbon', '!');
    await tell('MoveElsewhere', 'lisbon', 'ideas');
    await titles('Left', ['Ideas', '[Lisbon!]', 'Write a book', 'First chapter', 'Garden', 'Travel', 'Rome', 'Notebook']);
    await keyboardIs(field);
    await page.keyboard.type('?');
    await tell('ArchiveElsewhere', 'lisbon');
    await titles('Left', [...everything.toSpliced(6, 1), '[Lisbon!?]']);
    await keyboardIs(field);
    await page.keyboard.type('.');
    await titles('Left', [...everything.toSpliced(6, 1), '[Lisbon!?.]']);
    await page.keyboard.press('Escape');
    await titles('Left', everything.toSpliced(6, 1));
    await keyboardIs('pane-Left / Ideas / row');
  }),
  check('a sheet that arrives waits, then takes the keyboard and gives it back', async all => {
    const { page, keyboardIs, tell, depth } = all;
    await writing(all, 'Rome', '!');
    await tell('SheetArrives');
    await page.keyboard.type('?');
    await keyboardIs(field);
    await depth(0);
    await page.keyboard.press('Escape');
    await keyboardIs('overlay-arrived');
    await depth(1);
    await page.keyboard.press('Escape');
    await keyboardIs('pane-Left / Rome / row');
  }),
  check('the page goes to the background: saved, and the field goes on', async all => {
    const { page, titles, keyboardIs } = all;
    await writing(all, 'Rome', '!');
    await page.evaluate(() => {
      Object.defineProperty(document, 'visibilityState', { value: 'hidden', configurable: true });
      document.dispatchEvent(new Event('visibilitychange'));
    });
    await titles('Right', everything.with(5, 'Rome!'));
    await keyboardIs(field);
  }),
  check("the title of a Focus: the same field; Enter ends it and leaves the rows alone", async all => {
    const { page, pane, row, titles } = all;
    await row('Left', 'Travel').focus();
    await pane('Left').getByTestId('focus').click();
    await page.getByTestId('focus-title').click();
    await page.keyboard.press('End');
    await page.keyboard.type('s');
    await titles('Left', ['Rome', 'Lisbon']);
    await page.keyboard.press('Enter');
    await page.getByTestId('focus-title').getByText('Travels', { exact: true }).waitFor();
  }),
]);
await finish();
