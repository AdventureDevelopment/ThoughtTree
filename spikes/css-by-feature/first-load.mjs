// node first-load.mjs <published wwwroot>...: requests and bytes (Brotli) of the first load of each site, three times.
import { createRequire } from 'node:module';
import { serve } from './serve.mjs';

const { chromium, devices } = createRequire('/opt/node22/lib/')('playwright');
const browser = await chromium.launch();
for (const folder of process.argv.slice(2)) {
    const site = await serve(folder);
    for (let run = 0; run < 3; run++) {
        const context = await browser.newContext({ ...devices['Pixel 7'], locale: 'en-GB' });
        const page = await context.newPage();
        const sizes = [];
        page.on('requestfinished', request => sizes.push(request.sizes().then(size => [new URL(request.url()).pathname, size.responseBodySize])));
        await page.goto(site.address);
        await page.getByTestId('outline').waitFor();
        await page.waitForLoadState('networkidle');
        await page.waitForTimeout(1500);
        const all = await Promise.all(sizes);
        const styles = all.filter(([path]) => path.endsWith('.css'));
        const sum = list => list.reduce((total, [, bytes]) => total + bytes, 0);
        console.log(folder.split('/').at(-2), 'requests', all.length, 'bytes', sum(all), 'style requests', styles.length, 'style bytes', sum(styles));
        await context.close();
    }
    await site.stop();
}
await browser.close();
