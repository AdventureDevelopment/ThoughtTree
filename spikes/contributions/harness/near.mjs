// What drawing only some rows does to heights, keyboard, scrolling, the screen reader's list and the browser's find.
// It reports what happens; it does not judge. Usage: node near.mjs [wwwroot]
import path from 'node:path';
import { keyboard, launch, open, ownBuild, serve } from './open.mjs';

const root = path.resolve(process.argv[2] ?? ownBuild);
const plain = await serve(root, 5651);
const strict = await serve(root, 5652, { 'content-security-policy': "style-src 'self'" });
const browser = await launch();
const ways = { every: '', near: '&rows=near', skipped: '&rows=skipped' };
const left = '[data-testid=pane-Left] ';
const shown = page => page.evaluate(at => {
  const all = [...document.querySelectorAll(`${at}[data-testid=row]`)];
  const seen = all.filter(row => row.getBoundingClientRect().bottom > 0 && row.getBoundingClientRect().top < innerHeight);
  return `${all.length} rows, ${seen.length} on screen, first there: ${(seen[0]?.innerText ?? 'none').slice(0, 14).trim()}`;
}, left);

for (const [way, query] of Object.entries(ways)) {
  const say = (what, found) => console.log(`${way} | ${what} | ${found}`);
  const fresh = async (more = '', at = plain) => {
    const errors = [];
    const page = await open(await browser.newContext({ viewport: { width: 1200, height: 800 } }), `${at}?items=1000${query}${more}`, undefined, errors);
    await page.waitForTimeout(400);
    return { page, errors, row: title => page.locator(`${left}[data-testid=row]`).filter({ has: page.getByText(title, { exact: true }) }) };
  };
  const steps = [
    async () => {
      const { page } = await fresh();
      say('drawn at the start', await shown(page));
      const snapshot = await page.locator(`${left}[data-testid=outline]`).ariaSnapshot();
      say('list items for a screen reader', snapshot.split('\n').filter(line => line.includes('listitem')).length);
      say('find "Thought 900" in the page', await page.evaluate(() => window.find('Thought 900')));
    },
    async () => {
      const { page } = await fresh();
      await page.evaluate(() => scrollTo(0, 12000));
      const right = await page.evaluate(at => [...document.querySelectorAll(`${at}[data-testid=row]`)].some(row => row.getBoundingClientRect().bottom > 0 && row.getBoundingClientRect().top < innerHeight), left);
      const begun = performance.now();
      await page.waitForFunction(at => [...document.querySelectorAll(`${at}[data-testid=row]`)].some(row => row.getBoundingClientRect().bottom > 0 && row.getBoundingClientRect().top < innerHeight), left);
      say('jump of 12,000 pixels', `rows there at once: ${right}, after ${(performance.now() - begun).toFixed(0)} ms; ${await shown(page)}`);
    },
    async () => {
      const { page, row } = await fresh();
      await row('Thought 3').focus();
      for (let press = 0; press < 60; press++) { await page.keyboard.press('ArrowDown'); await page.waitForTimeout(33); }
      await page.waitForTimeout(300);
      say('60 times arrow down from Thought 3, 33 ms apart', await keyboard(page));
    },
    async () => {
      const { page, row } = await fresh();
      await row('Thought 3').focus();
      await page.keyboard.press('End');
      await page.waitForTimeout(500);
      say('End on Thought 3', `${await keyboard(page)}; ${await shown(page)}`);
    },
    async () => {
      const { page, row } = await fresh();
      await row('Thought 3').focus();
      await page.evaluate(() => scrollTo(0, 12000));
      await page.waitForTimeout(500);
      say('keyboard on Thought 3, scrolled away', await keyboard(page));
      await page.keyboard.press('ArrowDown');
      await page.waitForTimeout(300);
      say('then arrow down', `${await keyboard(page)}; ${await shown(page)}`);
      await page.evaluate(() => scrollTo(0, 0));
      await page.waitForTimeout(300);
      say('then scrolled back', await keyboard(page));
    },
    async () => {
      const { page, row } = await fresh();
      await row('Thought 3').getByTestId('title').click();
      await page.waitForTimeout(200);
      await page.keyboard.type('unfinished ');
      await page.evaluate(() => scrollTo(0, 12000));
      await page.waitForTimeout(500);
      say('writing in Thought 3, scrolled away', `field there: ${await page.getByTestId('title-input').count() > 0}, keyboard: ${await keyboard(page)}`);
      await page.keyboard.type('more');
      await page.evaluate(() => scrollTo(0, 0));
      await page.waitForTimeout(500);
      const field = page.getByTestId('title-input');
      say('typed "more" and scrolled back', await field.count() > 0 ? `field: ${await field.inputValue()}` : `row: ${await page.locator(`${left}[data-testid=row]`).nth(2).innerText()}`);
    },
    async () => {
      const { page, row } = await fresh();
      await row('Thought 3').getByTestId('title').click();
      await page.waitForTimeout(200);
      await page.keyboard.press('End');
      await page.waitForTimeout(500);
      await page.keyboard.type('unfinished');
      say('End inside the title field of Thought 3, then typing', `${await keyboard(page)}; ${await shown(page)}`);
      await page.evaluate(() => scrollTo(0, 0));
      await page.waitForTimeout(500);
      say('then scrolled back', `field: ${await page.getByTestId('title-input').inputValue()}`);
    },
    async () => {
      const { page } = await fresh('&titles=mixed');
      const heights = await page.locator(`${left}[data-testid=row]`).evaluateAll(rows => [...new Set(rows.slice(0, 40).map(row => Math.round(row.getBoundingClientRect().height)))]);
      const height = () => page.evaluate(() => document.documentElement.scrollHeight);
      const before = await height();
      const seen = [];
      const jumps = await page.evaluate(async at => {
        const top = () => [...document.querySelectorAll(`${at}[data-testid=row]`)].find(row => row.getBoundingClientRect().bottom > 0);
        let worst = 0; let empty = 0;
        for (let step = 0; step < 60; step++) {
          const row = top(); const was = row?.getBoundingClientRect().top;
          scrollBy(0, 200);
          await new Promise(done => requestAnimationFrame(() => requestAnimationFrame(done)));
          await new Promise(done => setTimeout(done, 40));
          if (!top()) empty++;
          if (row?.isConnected) worst = Math.max(worst, Math.abs(was - 200 - row.getBoundingClientRect().top));
        }
        return { worst: Math.round(worst), empty };
      }, left);
      say('rows of different height', `heights ${heights.join(', ')}; page height ${before} at first, ${await height()} after scrolling; a row jumped by at most ${jumps.worst} pixels in 60 steps, ${jumps.empty} steps without rows`);
      await page.evaluate(() => scrollTo(0, document.documentElement.scrollHeight));
      await page.waitForTimeout(500);
      say('rows of different height, to the end', await shown(page));
    },
    async () => {
      const { page, errors } = await fresh('', strict);
      const blocked = errors.filter(text => text.includes('style')).length;
      await page.evaluate(() => scrollTo(0, 12000));
      await page.waitForTimeout(400);
      say("with the site's rule style-src 'self'", `${blocked} styles blocked at the start; page height ${await page.evaluate(() => document.documentElement.scrollHeight)}; ${await shown(page)}`);
    },
  ];
  await Promise.all(steps.map(step => step().catch(error => say('FAIL', error.message.split('\n')[0]))));
}
await browser.close();
process.exit();
