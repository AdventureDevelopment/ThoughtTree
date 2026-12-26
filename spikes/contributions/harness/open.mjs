// Serves a published build and opens pages on it.
import path from 'node:path';
import { createServer } from '../../spike-1/harness/server.mjs';
import { chromium } from '../../spike-1/harness/pw.mjs';

export const ownBuild = path.resolve(import.meta.dirname, '../publish/wwwroot');

export async function serve(root, port, extraHeaders = {}) {
  await createServer({ port, root, data: root, extraHeaders });
  return `http://localhost:${port}/`;
}

export const launch = () => chromium.launch();

export async function open(context, address, ready = '[data-testid=row]', errors = []) {
  const page = await context.newPage();
  page.on('console', message => { if (message.type() === 'error') errors.push(message.text()); });
  page.on('pageerror', error => errors.push(String(error)));
  await page.goto(address);
  await page.waitForFunction(shown => window.measurement && document.querySelector(shown), ready, { timeout: 60000 });
  return page;
}

// The element that really has the keyboard, as pane, row and kind.
export const keyboard = page => page.evaluate(() => {
  const element = document.activeElement;
  const pane = element.closest('[data-testid^=pane-]')?.dataset.testid;
  const row = element.closest('[data-testid=row]')?.querySelector('[data-testid=title]')?.innerText;
  return [pane, row, element.dataset.testid ?? element.tagName].filter(Boolean).join(' / ');
});
