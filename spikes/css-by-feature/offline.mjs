// node offline.mjs <published wwwroot v1> <published wwwroot v2>: loads v1 with the service worker of the PWA template, reloads without the server,
// updates to v2 (the capture button is square instead of round, a change in the feature's own styles) and reloads without the server again.
import { createRequire } from 'node:module';
import { serve } from './serve.mjs';

const { chromium, devices } = createRequire('/opt/node22/lib/')('playwright');
const [first, second] = process.argv.slice(2);
const site = await serve(first);
const browser = await chromium.launch();
const context = await browser.newContext({ ...devices['Pixel 7'] });
const problems = [];
context.on('console', message => message.type() === 'error' && problems.push(message.text()));

async function look(page) {
    await page.getByTestId('outline').waitFor();
    return page.evaluate(async () => ({
        radius: getComputedStyle(document.querySelector('.capture-button')).borderRadius,
        position: getComputedStyle(document.querySelector('.capture-button')).position,
        caches: (await caches.keys()).length,
        styles: (await Promise.all((await caches.keys()).map(async key => (await (await caches.open(key)).keys()).map(request => new URL(request.url).pathname)))).flat().filter(path => path.endsWith('.css')),
    }));
}

let page = await context.newPage();
await page.goto(site.address);
await page.getByTestId('outline').waitFor();
await page.evaluate(async () => { await navigator.serviceWorker.register('service-worker.js', { updateViaCache: 'none' }); await navigator.serviceWorker.ready; });
await context.setOffline(true);
await page.reload();
console.log('v1 offline ', JSON.stringify(await look(page)));
await context.setOffline(false);
site.folder = second;
await page.evaluate(async () => {
    const registration = await navigator.serviceWorker.getRegistration();
    await registration.update();
    while (!registration.waiting) { await new Promise(done => setTimeout(done, 100)); }
});
await page.reload();
console.log('v2 waiting ', JSON.stringify(await look(page)));
await page.close();
await new Promise(done => setTimeout(done, 1500));
await context.setOffline(true);
page = await context.newPage();
await page.goto(site.address);
console.log('v2 offline ', JSON.stringify(await look(page)));
console.log('problems   ', JSON.stringify(problems));
await browser.close();
await site.stop();
