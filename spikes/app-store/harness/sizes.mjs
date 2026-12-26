// Compressed download of a page load: the bodies the server sends (Brotli), by group. Usage: node sizes.mjs
import path from 'node:path';
import { createServer } from '../../spike-1/harness/server.mjs';
import { chromium } from '../../spike-1/harness/pw.mjs';
const browser = await chromium.launch();
let port = 5301;
for (const app of ['OwnApp', 'FluxApp']) {
  const root = path.resolve(import.meta.dirname, '../publish', app, 'wwwroot');
  const server = await createServer({ port, root, data: root });
  const page = await browser.newPage();
  const sizes = {};
  page.on('response', response => {
    const name = response.url().split('/').pop();
    const group = /^dotnet\.native.*wasm$/.test(name) ? 'native (runtime and AOT code)' : /^AppStore/.test(name) ? 'our assemblies' : /^Fluxor/.test(name) ? 'Fluxor assemblies' : 'everything else';
    sizes[group] = (sizes[group] ?? 0) + Number(response.headers()['content-length'] ?? 0);
  });
  await page.goto(`http://localhost:${port}/`);
  await page.waitForFunction(() => window.measurement);
  const total = Object.values(sizes).reduce((sum, size) => sum + size, 0);
  console.log(app, `total ${(total / 1024).toFixed(0)} KiB`, Object.entries(sizes).map(([group, size]) => `${group} ${(size / 1024).toFixed(1)}`).join('; '));
  await page.close();
  server.close();
  port++;
}
await browser.close();
