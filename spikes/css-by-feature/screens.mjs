// node screens.mjs <published wwwroot> <output folder>: walks the app on phone and tablet, light and dark, and saves each
// screen as a picture and as the computed styles of all its elements; prints policy violations, page errors and the requests of the first load.
import { mkdirSync, writeFileSync } from 'node:fs';
import { createRequire } from 'node:module';
import { join } from 'node:path';
import { serve } from './serve.mjs';

const { chromium, devices } = createRequire('/opt/node22/lib/')('playwright');
const [folder, out] = process.argv.slice(2);
mkdirSync(out, { recursive: true });
const site = await serve(folder);
const browser = await chromium.launch();
const problems = [];
let firstLoad;

const looks = [['phone', 'Pixel 7'], ['tablet', 'Galaxy Tab S4 landscape']].flatMap(([name, device]) => ['light', 'dark'].map(scheme => ({ name: `${name}-${scheme}`, device, scheme })));

const computedStyles = () => {
    const seen = new Map();
    const firstTwoOfAKind = element => {
        const kind = `${element.tagName}.${element.getAttribute('class') ?? ''}`;
        seen.set(kind, (seen.get(kind) ?? 0) + 1);
        return seen.get(kind) <= 2;
    };
    return [...document.querySelectorAll('body, #app *')]
        .filter(element => !/^capture-(button|toolbar)-place$/.test(element.getAttribute('class')))
        .filter(firstTwoOfAKind)
        .flatMap(element => [null, '::before', '::after', '::placeholder'].map(part => {
            const style = getComputedStyle(element, part);
            return part && part !== '::placeholder' && style.content === 'none' ? null
                : [`${element.tagName}.${element.getAttribute('class') ?? ''}${part ?? ''}`, Object.fromEntries([...style].map(name => [name, style.getPropertyValue(name)]))];
        }).filter(Boolean));
};

async function walk({ name, device, scheme }) {
    const context = await browser.newContext({ ...devices[device], colorScheme: scheme, locale: 'en-GB' });
    context.setDefaultTimeout(12000);
    await context.addInitScript(() => { window.violations = []; document.addEventListener('securitypolicyviolation', event => window.violations.push(`${event.violatedDirective} ${event.blockedURI} ${event.sourceFile}`)); });
    const page = await context.newPage();
    page.on('console', message => { if (['error', 'warning'].includes(message.type())) problems.push(`${name}: ${message.text()}`); });
    page.on('pageerror', error => problems.push(`${name}: ${error}`));
    const requests = [];
    page.on('requestfinished', async request => { const url = new URL(request.url()).pathname; requests.push(request.sizes().then(sizes => ({ url, bytes: sizes.responseBodySize }))); });
    const id = testId => page.getByTestId(testId).first();
    const row = title => page.getByTestId('item-title').filter({ hasText: title }).first();
    const save = async state => {
        await page.waitForTimeout(500);
        await page.screenshot({ path: join(out, `${state}-${name}.png`), animations: 'disabled' });
        writeFileSync(join(out, `${state}-${name}.json`), JSON.stringify(await page.evaluate(computedStyles)));
    };
    const keyboard = shown => page.evaluate(mark => document.querySelector('.screen').setAttribute('data-keyboard', mark), shown);

    const showFocusRing = async selector => {
        const session = await context.newCDPSession(page);
        await session.send('DOM.enable'); await session.send('CSS.enable');
        const { root } = await session.send('DOM.getDocument');
        const { nodeId } = await session.send('DOM.querySelector', { nodeId: root.nodeId, selector });
        await session.send('CSS.forcePseudoState', { nodeId, forcedPseudoClasses: ['focus-visible'] });
    };

    await page.goto(site.address);
    await id('outline').waitFor();
    await page.evaluate(() => document.fonts.ready); await page.waitForLoadState('networkidle');
    firstLoad ??= await Promise.all(requests);
    await save('01-outline');
    await page.keyboard.press('Shift'); await id('capture-button').focus();
    await save('02-capture-button-by-keyboard');
    await id('more').tap(); await save('03-more-menu');
    await id('menu-backdrop').tap({ position: { x: 5, y: 5 } });
    await id('capture-button').tap(); await id('capture-sheet').waitFor();
    await page.keyboard.type('Call Anna'); await page.keyboard.press('Enter'); await page.keyboard.type('Buy tickets');
    await save('05-capture-sheet');
    await showFocusRing('[data-testid=capture-close]');
    await save('06-capture-close-by-keyboard');
    await id('capture-close').tap();
    await id('message').waitFor({ state: 'hidden', timeout: 8000 });

    await row('Formatting text').tap(); await id('item-menu-button').tap(); await save('07-item-menu');
    await id('open-export').tap(); await id('export-sheet').waitFor(); await save('04-export-sheet'); await id('sheet-close').tap();
    await id('item-menu-button').tap();
    await id('open-focus').tap(); await id('note-toolbar').waitFor();
    await page.keyboard.insertText('Some **bold**, *italic*, `code` and ~~struck~~ words\n\n# Heading\n\n- one\n- two\n\n> quote\n\n| a | b |\n| - | - |\n| 1 | 2 |\n\n[link](https://example.org) ![picture](a.png)');
    await page.waitForTimeout(500); await page.keyboard.insertText('.');
    await save('08-focus-writing-the-note');
    await keyboard('on-screen'); await save('09-focus-writing-with-keyboard-on-screen');
    if (await id('more-formatting').isVisible()) { await id('more-formatting').tap(); await keyboard('on-screen'); await save('10-focus-second-toolbar-row'); await id('more-formatting').tap(); }
    await keyboard('none'); await save('11-focus-writing-with-no-keyboard');
    await keyboard('on-screen');
    await page.evaluate(() => {
        const clipboardData = new DataTransfer();
        clipboardData.setData('text/plain', '# One\n\ntext\n\n## Two\n\nmore');
        document.querySelector('.cm-content').dispatchEvent(new ClipboardEvent('paste', { clipboardData, bubbles: true, cancelable: true }));
    });
    await id('paste-sheet').waitFor(); await save('12-paste-sheet');
    await id('sheet-other-answer').tap();
    await id('tool-done').tap(); await id('note-toolbar').waitFor({ state: 'hidden' }); await save('13-focus-reading');
    await page.keyboard.press('Shift'); await id('back').focus(); await save('14-back-by-keyboard');
    await id('focus-title').tap(); await save('15-focus-writing-the-title');
    await id('tool-done').tap();
    await id('capture-button').tap(); await id('capture-sheet').waitFor(); await page.keyboard.type('From Focus'); await save('16-capture-in-focus');
    await id('capture-close').tap(); await id('message').waitFor({ state: 'hidden', timeout: 8000 });
    await id('back').tap(); await id('outline').waitFor(); await save('17-back-in-the-outline');
    problems.push(...(await page.evaluate(() => window.violations)).map(violation => `${name}: policy ${violation}`));
    await context.close();
}

const results = await Promise.allSettled(looks.map(walk));
results.forEach((result, index) => result.status === 'rejected' && console.log(`${looks[index].name} FAILED ${String(result.reason.stack).split('\n').filter(line => !line.includes('pid=')).slice(0, 12).join('\n')}`));
const styles = firstLoad.filter(request => request.url.endsWith('.css'));
writeFileSync(join(out, 'requests.txt'), firstLoad.map(request => request.url).sort().join('\n'));
console.log(JSON.stringify({ problems, requests: firstLoad.length, bytes: firstLoad.reduce((sum, request) => sum + request.bytes, 0), styles, styleBytes: styles.reduce((sum, request) => sum + request.bytes, 0) }, null, 1));
await browser.close();
await site.stop();
