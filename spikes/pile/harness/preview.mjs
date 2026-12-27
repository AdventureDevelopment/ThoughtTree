// The site of preview-site.sh at phone and tablet size with touch, served with the headers of its own staticwebapp.config.json.
// Usage: node harness/preview.mjs <site> <folder for screenshots>
import fs from 'node:fs';
import path from 'node:path';
import { launch, serve } from './open.mjs';

const [site, pictures] = process.argv.slice(2).map(folder => path.resolve(folder));
fs.mkdirSync(pictures, { recursive: true });
const { globalHeaders } = JSON.parse(fs.readFileSync(path.join(site, 'staticwebapp.config.json'), 'utf8'));
const address = await serve(site, 5960, globalHeaders);
const browser = await launch();
let failed = 0;
const check = (what, holds, found = '') => { if (!holds) failed++; console.log(`${holds ? 'ok  ' : 'FAIL'} ${what}${holds ? '' : ` ${JSON.stringify(found)}`}`); };

async function device(name, width, height, extra = {}) {
  const context = await browser.newContext({ viewport: { width, height }, deviceScaleFactor: 2, hasTouch: true, isMobile: true, ...extra });
  const page = await context.newPage();
  const errors = [], outside = [];
  page.on('console', message => { if (['error', 'warning'].includes(message.type())) errors.push(message.text()); });
  page.on('pageerror', error => errors.push(String(error)));
  page.on('request', request => { if (!request.url().startsWith(address) || request.method() !== 'GET') outside.push(`${request.method()} ${request.url()}`); });
  const picture = what => page.screenshot({ path: path.join(pictures, `${name}-${what}.png`) });
  // Nothing sticks out sideways, and what can be tapped is at least 44 px.
  const fits = async what => {
    const found = await page.evaluate(() => {
      const shown = [...document.querySelectorAll('body *')].filter(one => one.getClientRects().length > 0);
      const boxOf = one => one.getBoundingClientRect();
      const nameOf = one => `${one.dataset.testid ?? one.id ?? ''} ${one.textContent.slice(0, 20)}`;
      return {
        wide: document.documentElement.scrollWidth > innerWidth || scrollX > 0,
        out: shown.filter(one => boxOf(one).right > innerWidth + 1 || boxOf(one).left < -1).map(nameOf).slice(0, 5),
        small: shown.filter(one => one.matches('button, a, input, [data-testid=title], [data-testid=node]') && (boxOf(one).height < 43.5 || boxOf(one).width < 43.5)).map(one => `${nameOf(one)} ${boxOf(one).width}x${boxOf(one).height}`).slice(0, 5),
      };
    });
    check(`${name}: ${what} fits, targets are large enough`, !found.wide && !found.out.length && !found.small.length, found);
  };
  const open = async thoughts => {
    await page.goto(address);
    await page.locator(`a[href$="thoughts=${thoughts}"]`).tap();
    await page.waitForFunction(() => window.measurement && document.querySelector('[data-testid=row]'), null, { timeout: 120000 });
  };
  const pane = side => page.locator(`[data-pane=${side}]`);
  const row = (side, item) => pane(side).locator(`[data-row="${item}"]`);
  const select = async (side, item) => {
    const box = await row(side, item).boundingBox();
    await page.touchscreen.tap(box.x + box.width - 60, box.y + 22);
  };
  const part = (inside, id) => inside.locator(`[data-testid=${id}]`);
  const done = async () => {
    check(`${name}: no error, no breach of the content policy`, errors.length === 0, errors.slice(0, 5));
    check(`${name}: only its own files are asked for`, outside.length === 0, outside.slice(0, 5));
    await context.close();
  };
  return { page, picture, fits, open, pane, row, select, part, done };
}

for (const [width, height] of [[360, 640], [390, 844], [430, 932]]) {
  const phone = await device(`phone-${width}`, width, height, width === 390 ? { colorScheme: 'dark' } : {});
  const { page, picture, fits, open, pane, row, select, part } = phone;
  const left = pane('Left');
  await page.goto(address);
  await fits('the start page');
  await picture('start');
  await open(100);
  check(`${phone.page.viewportSize().width}: one pane, 100 thoughts`, await page.locator('[data-pane]').count() === 1 && await part(page, 'row').count() === 100, await part(page, 'row').count());
  await fits('the outline');
  await picture('outline');
  const list = await part(left, 'outline').evaluate(one => { one.scrollTop = 1e6; const last = one.lastElementChild.getBoundingClientRect(); const found = { scrolled: one.scrollTop, last: last.bottom, screen: innerHeight }; one.scrollTop = 0; return found; });
  check(`${width}: the list scrolls to its last row`, list.scrolled > 0 && list.last <= list.screen + 1, list);

  await part(row('Left', 'lisbon'), 'title').tap();
  await page.setViewportSize({ width, height: Math.round(height * 0.55) });
  await part(left, 'title-input').pressSequentially(' @@wri');
  await part(left, 'suggestion').first().waitFor();
  await page.waitForTimeout(100);
  const field = await part(left, 'title-input').boundingBox();
  check(`${width}: the field shows above the keyboard`, field.y > 0 && field.y + field.height <= height * 0.55, field);
  const suggested = await part(left, 'suggestion').first().boundingBox();
  check(`${width}: the suggestions too`, suggested.y + suggested.height <= height * 0.55, suggested);
  await fits('writing with the keyboard open');
  await picture('writing');
  await page.evaluate(() => { Object.defineProperty(document, 'visibilityState', { value: 'hidden', configurable: true }); document.dispatchEvent(new Event('visibilitychange')); delete document.visibilityState; });
  check(`${width}: the mark waits after the app was left`, (await part(left, 'title-input').inputValue()).endsWith('@@wri'));
  await part(left, 'suggestion').first().tap();
  await page.setViewportSize({ width, height });
  await select('Left', 'rome');
  check(`${width}: finished, the mark is a tag`, await part(row('Left', 'lisbon'), 'chip').count() === 2 && (await part(row('Left', 'lisbon'), 'title').innerText()).trim() === 'The light of Lisbon', await row('Left', 'lisbon').innerText());

  await part(left, 'select').tap();
  await part(row('Left', 'chapter'), 'circle').tap();
  await part(row('Left', 'garden'), 'title').tap();
  check(`${width}: two ticked`, (await part(left, 'counter').innerText()).startsWith('2'));
  await fits('sorting');
  const beside = await part(left, 'row').evaluateAll(rows => rows.every(one => { const at = id => one.querySelector(`[data-testid=${id}]`).getBoundingClientRect(); return at('title').left >= at('circle').right - 1; }));
  check(`${width}: every title stands beside its circle`, beside);
  await picture('sorting');
  await part(left, 'done').tap();
  await part(row('Left', 'ideas'), 'fold').tap();
  check(`${width}: collapsed`, await row('Left', 'book').count() === 0);
  await part(row('Left', 'ideas'), 'fold').tap();

  await select('Left', 'rome');
  await page.locator('button[data-testid=map]').tap();
  await part(left, 'node').first().waitFor();
  const places = await part(left, 'node').evaluateAll(nodes => new Set(nodes.map(node => `${node.offsetLeft} ${node.offsetTop}`)).size);
  check(`${width}: four points in four places`, places === 4, places);
  await fits('the map');
  await picture('map');
  await page.locator('[data-item=book] [data-testid=node-title]').tap();
  await part(left, 'focus').tap();
  await part(left, 'focus-heading').waitFor();
  await fits('Focus from the map');
  await picture('focus');
  await page.goBack();
  await part(left, 'node').first().waitFor();
  check(`${width}: the device's Back leads from Focus to the map, the book still selected`, await page.locator('[data-item=book].current').count() === 1);
  await page.goBack();
  await part(left, 'row').first().waitFor();
  check(`${width}: and from the map to the rows`, await part(left, 'node').count() === 0);

  await part(row('Left', 'rome'), 'more').tap();
  await fits('the menu');
  await picture('menu');
  await part(page, 'overlay-close').tap();
  await part(page, 'capture').tap();
  await part(part(page, 'capture-sheet'), 'title-input').pressSequentially('Rain sounds different on tin');
  await fits('Capture');
  await picture('capture');
  await part(page, 'capture-close').tap();
  await page.locator('#times-button').tap();
  await page.waitForTimeout(100);
  await fits('the times');
  await picture('times');
  const taken = await page.locator('#times tbody tr').evaluateAll(rows => rows.map(one => [...one.cells].map(cell => cell.textContent)));
  check(`${width}: every step has a time`, taken.length === 7 && taken.every(cells => cells.slice(1).every(cell => /^\d/.test(cell))), taken);
  if (width === 390) console.table(taken);
  await phone.done();
}

for (const [width, height] of [[820, 1180], [1180, 820]]) {
  const tablet = await device(`tablet-${width}`, width, height);
  const { page, picture, fits, open, pane, row, select, part } = tablet;
  await page.goto(address);
  await fits('the start page');
  await picture('start');
  await open(100);
  check(`${width}: two panes`, await page.locator('[data-pane]').count() === 2);
  await part(pane('Left'), 'select').tap();
  await part(row('Left', 'chapter'), 'circle').tap();
  await part(row('Right', 'rome'), 'title').tap();
  await page.waitForTimeout(50);
  check(`${width}: while the left one sorts, a tap on a title on the right selects`, await part(pane('Right'), 'title-input').count() === 0 && await row('Right', 'rome').evaluate(one => one.classList.contains('current')));
  await fits('sorting on the left');
  await picture('sorting');
  await part(pane('Left'), 'done').tap();
  await part(row('Right', 'rome'), 'title').tap();
  await part(pane('Right'), 'title-input').pressSequentially(' at noon');
  await part(pane('Left'), 'select').tap();
  await part(row('Left', 'garden'), 'circle').tap();
  check(`${width}: ticking on the left finishes the title on the right`, await part(pane('Right'), 'title-input').count() === 0 && (await part(row('Right', 'rome'), 'title').innerText()).includes('at noon'));
  await part(pane('Left'), 'done').tap();
  await select('Left', 'rome');
  await part(pane('Left'), 'map').tap();
  await part(pane('Left'), 'node').first().waitFor();
  await fits('a map next to the rows');
  await picture('map');
  await tablet.done();
}

for (const thoughts of [3000, 10000]) {
  const phone = await device(`phone-${thoughts}`, 390, 844);
  await phone.open(thoughts);
  check(`${thoughts} thoughts show`, await phone.part(phone.page, 'row').count() === thoughts);
  await phone.page.locator('#times-button').tap();
  await phone.page.waitForTimeout(500);
  console.log(await phone.page.locator('#times tbody tr').evaluateAll(rows => rows.slice(0, 2).map(one => one.innerText).join(' | ')));
  await phone.page.locator('#times-button').tap();
  await phone.fits('the outline');
  await phone.done();
}

await browser.close();
console.log(failed ? `${failed} failed` : 'all fine');
process.exit(failed ? 1 : 0);
