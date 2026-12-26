// What one page load downloads, in KiB, Brotli. Usage: node sizes.mjs [name=wwwroot ...]
import path from 'node:path';
import { launch, open, ownBuild, serve } from './open.mjs';

const browser = await launch();
const builds = [['contributions', ownBuild], ...process.argv.slice(2).map(one => one.split('='))];
for (const [index, [name, root]] of builds.entries()) {
  const context = await browser.newContext();
  const sizes = {};
  context.on('response', response => {
    const file = response.url().split('/').pop();
    const group = /^dotnet\.native.*wasm$/.test(file) ? 'native' : /^(Contributions|AppStore)/.test(file) ? 'our assemblies' : /^Fluxor/.test(file) ? 'Fluxor' : 'everything else';
    sizes[group] = (sizes[group] ?? 0) + Number(response.headers()['content-length'] ?? 0);
  });
  await open(context, await serve(path.resolve(root), 5641 + index));
  const total = Object.values(sizes).reduce((sum, size) => sum + size, 0);
  console.log(name, `total ${(total / 1024).toFixed(0)}`, Object.entries(sizes).map(([group, size]) => `${group} ${(size / 1024).toFixed(1)}`).join('; '));
}
await browser.close();
process.exit();
