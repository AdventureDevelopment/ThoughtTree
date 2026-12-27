// Drives the published app in headless Chromium. Usage: node browser.mjs [wwwroot] [port]
import path from 'node:path';
import assert from 'node:assert/strict';
import { keyboard, launch, open, ownBuild, serve } from './open.mjs';

// ONLY=text: just the checks whose name holds that text.
const only = process.env.ONLY ?? '';
const at = await serve(path.resolve(process.argv[2] ?? ownBuild), Number(process.argv[3] ?? 5601));
const browser = await launch();
const errors = [];
const everything = ['Ideas', 'Write a book', 'First chapter', 'Garden', 'Travel', 'Rome', 'Lisbon', 'Notebook'];

// Real touch, as the browser gets it from a finger.
async function finger(page) {
  const devtools = await page.context().newCDPSession(page);
  const send = (type, points) => devtools.send('Input.dispatchTouchEvent', { type, touchPoints: points });
  return { down: at => send('touchStart', [at]), move: at => send('touchMove', [at]), up: () => send('touchEnd', []) };
}

// Six pages at a time: with all of them at once, some do not start in time.
const waiting = [];
let running = 0;
async function check(name, ...rest) {
  if (!name.includes(only)) return;
  if (running >= 6) await new Promise(next => waiting.push(next));
  running++;
  await run(name, ...rest);
  running--;
  waiting.shift()?.();
}

async function run(name, steps, query = '', ready, device = {}) {
  const context = await browser.newContext(device);
  try {
    const page = await open(context, at + query, ready, errors);
    const pane = side => page.getByTestId(`pane-${side}`);
    const until = async (read, expected) => {
      for (let wait = 0; wait < 60 && JSON.stringify(await read()) !== JSON.stringify(expected); wait++) await page.waitForTimeout(25);
      assert.deepEqual(await read(), expected);
    };
    const middle = async (side, title, part = 0.5) => {
      const box = await row(side, title).boundingBox();
      return { x: box.x + 100, y: box.y + box.height * part };
    };
    const row = (side, title) => pane(side).getByTestId('row').filter({ has: page.getByTestId('title').getByText(title, { exact: true }) });
    await steps({
      page, pane, row, middle,
      titles: (side, expected) => until(() => pane(side).getByTestId('row').evaluateAll(rows => rows.map(row => row.querySelector('[data-testid=title]')?.innerText ?? `[${row.querySelector('input')?.value}]`)), expected),
      depth: expected => until(() => page.evaluate(() => history.state?.depth), expected),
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
    await pane('Left').getByTestId('focus-close').click();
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
    assert.deepEqual(await bar(), ['All', 'Done', 'Archive', 'Tag “later”', 'Star', 'Export']);
    await pane('Left').getByTestId('all').click();
    assert.equal(await pane('Left').getByTestId('counter').innerText(), '6 selected');
    assert.equal(await pane('Left').getByRole('checkbox', { checked: true }).count(), 6);
    assert.equal(await pane('Left').getByTestId('all').innerText(), 'None');
    await pane('Left').getByTestId('all').click();
    assert.equal(await pane('Left').getByTestId('counter').innerText(), '0 selected');
    await pane('Left').getByTestId('done').click();
    assert.equal((await bar()).length, 7);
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
  check('Back, in the app: closes menu, search and Focus, last one first, and says when nothing is left', async ({ page, pane, row, titles, keyboardIs }) => {
    await row('Left', 'Ideas').focus();
    await pane('Left').getByTestId('focus').click();
    await pane('Left').getByTestId('search').fill('book');
    await row('Left', 'Write a book').focus();
    await row('Left', 'Write a book').getByTestId('more').click();
    await keyboardIs('overlay-menu');
    await page.getByTestId('back').click();
    await keyboardIs('pane-Left / Write a book / row');
    await page.getByTestId('back').click();
    await titles('Left', ['Write a book', 'First chapter', 'Garden']);
    assert.equal(await pane('Left').getByTestId('search').inputValue(), '');
    await page.getByTestId('back').click();
    await titles('Left', everything);
    await keyboardIs('pane-Left / Ideas / row');
    await page.getByTestId('back').click();
    await page.getByTestId('at-the-start').waitFor();
  }),
  check("Back, the browser's: the same, stays in the app at the start, and Forward opens nothing", async ({ page, pane, row, titles, keyboardIs, depth }) => {
    await row('Left', 'Travel').focus();
    await pane('Left').getByTestId('focus').click();
    await titles('Left', ['Rome', 'Lisbon']);
    await depth(1);
    await row('Left', 'Lisbon').focus();
    await pane('Left').getByTestId('export').click();
    await keyboardIs('overlay-export');
    await depth(2);
    await page.evaluate(() => history.back());
    await keyboardIs('pane-Left / Lisbon / row');
    await titles('Left', ['Rome', 'Lisbon']);
    await page.evaluate(() => history.back());
    await titles('Left', everything);
    await keyboardIs('pane-Left / Travel / row');
    await depth(0);
    await page.evaluate(() => history.forward());
    await page.waitForTimeout(150);
    await titles('Left', everything);
    await depth(0);
    for (let press = 0; press < 3; press++) {
      await page.evaluate(() => history.back());
      await page.getByTestId('at-the-start').waitFor();
      await depth(0);
    }
    await titles('Left', everything);
  }),
  check('history: closed another way, also from the middle, the browser follows', async ({ page, pane, row, titles, depth }) => {
    await row('Left', 'Ideas').focus();
    await pane('Left').getByTestId('focus').click();
    await pane('Left').getByTestId('search').fill('book');
    await depth(2);
    await pane('Left').getByTestId('focus-close').click();
    await depth(1);
    await page.evaluate(() => history.back());
    await titles('Left', everything);
    await depth(0);
    await row('Right', 'Rome').focus();
    await row('Right', 'Rome').getByTestId('more').click();
    await page.getByTestId('menu-focus').click();
    await titles('Right', []);
    await depth(1);
    await page.evaluate(() => history.back());
    await titles('Right', everything);
  }),
  check('history: a long press on Back that goes two entries at once closes two things', async ({ page, pane, row, titles, depth }) => {
    await row('Left', 'Ideas').focus();
    await pane('Left').getByTestId('focus').click();
    await pane('Left').getByTestId('search').fill('book');
    await depth(2);
    await page.evaluate(() => history.go(-2));
    await titles('Left', everything);
    await depth(0);
  }),
  check('history: after a reload nothing is open, and Back says so at the first press', async ({ page, pane, row, titles, depth }) => {
    await row('Left', 'Ideas').focus();
    await pane('Left').getByTestId('focus').click();
    await pane('Left').getByTestId('search').fill('book');
    await depth(2);
    await page.reload();
    await page.waitForFunction(() => window.measurement && document.querySelector('[data-testid=row]'));
    await titles('Left', everything);
    await depth(0);
    await page.evaluate(() => history.back());
    await page.getByTestId('at-the-start').waitFor();
    await depth(0);
  }),
  check('back restores the scroll position, by the app and by the browser', async ({ page, pane, row }) => {
    const list = pane('Left').getByTestId('outline');
    const scrolled = () => list.evaluate(one => one.scrollTop);
    for (const back of [() => page.getByTestId('back').click(), () => page.evaluate(() => history.back()), () => pane('Left').getByTestId('focus-close').click()]) {
      await list.evaluate(one => { one.scrollTop = 4000; });
      await row('Left', 'Thought 170').getByTestId('title').click();
      await page.keyboard.press('Escape');
      const before = await scrolled();
      assert.ok(before > 3000, `${before}`);
      await pane('Left').getByTestId('focus').click();
      await page.waitForFunction(() => document.querySelectorAll('[data-testid=pane-Left] [data-testid=row]').length === 0);
      await back();
      await page.waitForFunction(() => document.querySelectorAll('[data-testid=pane-Left] [data-testid=row]').length === 300);
      await page.waitForTimeout(50);
      assert.equal(await scrolled(), before);
    }
  }, '?items=300'),
  check('panes: a tap into the other pane lands in the row that was tapped, back and forth', async ({ row, keyboardIs, page }) => {
    await row('Right', 'Travel').click({ position: { x: 200, y: 5 } });
    await keyboardIs('pane-Right / Travel / row');
    await row('Left', 'Rome').click({ position: { x: 200, y: 5 } });
    await keyboardIs('pane-Left / Rome / row');
    await row('Right', 'Notebook').click({ position: { x: 200, y: 5 } });
    await keyboardIs('pane-Right / Notebook / row');
    await page.keyboard.press('ArrowUp');
    await keyboardIs('pane-Right / Lisbon / row');
  }),
  check("panes: Back into the other pane lands in the row of before, by the browser's Back too", async ({ page, pane, row, titles, keyboardIs }) => {
    await row('Right', 'Travel').focus();
    await pane('Right').getByTestId('focus').click();
    await row('Right', 'Lisbon').focus();
    await row('Left', 'Ideas').focus();
    await page.evaluate(() => history.back());
    await titles('Right', everything);
    await keyboardIs('pane-Right / Travel / row');
  }),
  check('panes: a jump that changes pane and selected item in one event lands in its row, not in the one selected before', async ({ page, row, keyboardIs }) => {
    await row('Right', 'Lisbon').focus();
    await row('Left', 'Ideas').focus();
    await page.evaluate(() => window.measurement.invokeMethodAsync('JumpTo', 'Right', 'rome'));
    await keyboardIs('pane-Right / Rome / row');
    await page.waitForTimeout(100);
    await keyboardIs('pane-Right / Rome / row');
  }),
  check('keyboard: a row archived elsewhere hands it to its neighbour; typing in the search field keeps it there', async ({ page, pane, row, keyboardIs }) => {
    await row('Left', 'Rome').focus();
    await page.evaluate(() => window.measurement.invokeMethodAsync('ArchiveElsewhere', 'rome'));
    await keyboardIs('pane-Left / Travel / row');
    await pane('Left').getByTestId('search').click();
    await page.keyboard.type('note');
    await keyboardIs('pane-Left / search');
    assert.equal(await pane('Left').getByTestId('search').inputValue(), 'note');
    await page.keyboard.press('Backspace');
    for (let letter = 0; letter < 3; letter++) await page.keyboard.press('Backspace');
    await keyboardIs('pane-Left / search');
  }),
  check('keyboard: a sheet takes it, Escape and ✕ give it back; a button that vanishes hands it to the selected row', async ({ page, pane, row, keyboardIs }) => {
    await row('Right', 'Rome').focus();
    await row('Right', 'Rome').getByTestId('more').click();
    await page.keyboard.press('Escape');
    await keyboardIs('pane-Right / Rome / row');
    await pane('Right').getByTestId('export').click();
    await keyboardIs('overlay-export');
    await page.getByTestId('overlay-close').click();
    await keyboardIs('pane-Right / Rome / row');
    await pane('Right').getByTestId('select').click();
    await pane('Right').getByTestId('done').click();
    await keyboardIs('pane-Right / Rome / row');
  }),
  check('drag with the mouse: hold lifts, letting go drops, and the click that follows opens nothing', async ({ page, titles, middle, keyboardIs }) => {
    const from = await middle('Left', 'Notebook'), to = await middle('Left', 'Rome', 0.8);
    await page.mouse.move(from.x, from.y);
    await page.mouse.down();
    await page.getByTestId('finger').waitFor();
    assert.equal(await page.getByTestId('finger').innerText(), 'Notebook');
    await page.mouse.move(to.x, to.y, { steps: 4 });
    assert.equal(await page.locator('[data-drop=Lower]').count(), 1);
    await page.mouse.up();
    await titles('Right', ['Ideas', 'Write a book', 'First chapter', 'Garden', 'Travel', 'Rome', 'Notebook', 'Lisbon']);
    assert.equal(await page.getByTestId('finger').count() + await page.locator('[data-drop]').count() + await page.getByTestId('title-input').count(), 0);
    await keyboardIs('pane-Left / Notebook / row');
    await page.keyboard.press('ArrowUp');
    await keyboardIs('pane-Left / Rome / row');
  }),
  check('drag: held on a title and let go in place it neither moves nor opens; a short tap opens it', async ({ page, row, titles, keyboardIs }) => {
    await row('Left', 'Rome').getByTestId('title').click({ delay: 700 });
    await titles('Left', everything);
    await keyboardIs('pane-Left / Rome / row');
    await row('Left', 'Rome').getByTestId('title').click();
    await keyboardIs('pane-Left / title-input');
  }),
  check('drag: Escape gives up', async ({ page, titles, middle }) => {
    const from = await middle('Left', 'Notebook'), to = await middle('Left', 'Rome', 0.8);
    await page.mouse.move(from.x, from.y);
    await page.mouse.down();
    await page.getByTestId('finger').waitFor();
    await page.mouse.move(to.x, to.y);
    await page.keyboard.press('Escape');
    await page.mouse.up();
    await page.getByTestId('finger').waitFor({ state: 'detached' });
    await titles('Left', everything);
  }),
  check('drag by touch while ticking: a ticked one takes all along and shows how many, one that is not ticked goes alone', async ({ page, pane, titles, middle }) => {
    const touch = await finger(page);
    await pane('Left').getByRole('button', { name: 'Select', exact: true }).tap();
    await pane('Left').getByRole('checkbox', { name: 'Select Rome' }).tap();
    await pane('Left').getByRole('checkbox', { name: 'Select Garden' }).tap();
    await touch.down(await middle('Left', 'Rome'));
    await page.getByTestId('finger').waitFor();
    assert.equal(await page.getByTestId('finger').innerText(), '2 items');
    await touch.move(await middle('Left', 'Notebook', 0.8));
    await touch.up();
    await titles('Right', ['Ideas', 'Write a book', 'First chapter', 'Travel', 'Lisbon', 'Notebook', 'Garden', 'Rome']);
    await touch.down(await middle('Left', 'Lisbon'));
    await page.getByTestId('finger').waitFor();
    assert.equal(await page.getByTestId('finger').innerText(), 'Lisbon');
    await touch.move(await middle('Left', 'Ideas', 0.2));
    await touch.up();
    await titles('Right', ['Lisbon', 'Ideas', 'Write a book', 'First chapter', 'Travel', 'Notebook', 'Garden', 'Rome']);
    assert.equal(await pane('Left').getByTestId('counter').innerText(), '2 selected');
    assert.equal(await page.getByTestId('title-input').count(), 0);
  }, '', undefined, { hasTouch: true }),
  check('drag by touch: moving at once scrolls and lifts nothing; once lifted, the list no longer scrolls', async ({ page, pane, middle }) => {
    const touch = await finger(page);
    const list = pane('Left').getByTestId('outline');
    const at = await middle('Left', 'Thought 12');
    await touch.down(at);
    for (let step = 1; step <= 10; step++) await touch.move({ x: at.x, y: at.y - 20 * step });
    await page.waitForTimeout(600);
    assert.equal(await page.getByTestId('finger').count(), 0);
    await touch.up();
    await page.waitForTimeout(300);
    const scrolled = await list.evaluate(one => one.scrollTop);
    assert.ok(scrolled > 50, `scrolled ${scrolled}`);
    const again = await middle('Left', 'Thought 20');
    await touch.down(again);
    await page.getByTestId('finger').waitFor();
    for (let step = 1; step <= 5; step++) await touch.move({ x: again.x, y: again.y - 20 * step });
    await touch.up();
    await page.getByTestId('finger').waitFor({ state: 'detached' });
    assert.equal(await list.evaluate(one => one.scrollTop), scrolled);
    const order = await pane('Left').getByTestId('title').evaluateAll(all => all.map(one => one.innerText));
    assert.ok(order.indexOf('Thought 20') < 18, `at ${order.indexOf('Thought 20')}`);
  }, '?items=300', undefined, { hasTouch: true, isMobile: true, viewport: { width: 800, height: 700 } }),
  check('without move a row can be lifted, and nothing happens when it is dropped', async ({ page, titles, middle }) => {
    const from = await middle('Left', 'Notebook'), to = await middle('Left', 'Rome', 0.8);
    await page.mouse.move(from.x, from.y);
    await page.mouse.down();
    await page.getByTestId('finger').waitFor();
    await page.mouse.move(to.x, to.y);
    await page.mouse.up();
    await page.getByTestId('finger').waitFor({ state: 'detached' });
    await titles('Left', everything);
  }, '?without=move'),
  ...['outline', 'multi-select', 'focus', 'search', 'archive', 'tags', 'star', 'export', 'history', 'overlays', 'menu', 'bar', 'targets', 'writing', 'decorations'].map(without => check(`without ${without} the rest is drawn and works`, async ({ page, pane, row, titles }) => {
    const there = async id => await pane('Left').getByTestId(id).count() > 0;
    for (const [id, owner] of Object.entries({ row: 'outline', 'add-here': 'outline', focus: 'focus', search: 'search', archive: 'archive', tag: 'tags', select: 'multi-select', star: 'star', export: 'export' })) {
      const needsBar = !['row', 'search'].includes(id);
      assert.equal(await there(id), without !== owner && !(needsBar && without === 'bar'), id);
    }
    if (!['outline', 'bar', 'targets', 'writing'].includes(without)) {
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
