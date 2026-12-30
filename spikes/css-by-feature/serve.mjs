// Serves a published site as Azure Static Web Apps does for this app: headers of staticwebapp.config.json, Brotli files, start page as fallback.
import { createServer } from 'node:http';
import { existsSync, readFileSync, statSync } from 'node:fs';
import { extname, join, normalize } from 'node:path';

const types = { '.html': 'text/html', '.css': 'text/css', '.js': 'text/javascript', '.mjs': 'text/javascript', '.json': 'application/json', '.wasm': 'application/wasm', '.woff2': 'font/woff2' };

export async function serve(folder) {
    const site = { folder };
    const server = createServer((request, response) => {
        const headers = JSON.parse(readFileSync(join(site.folder, 'staticwebapp.config.json'), 'utf8')).globalHeaders;
        const path = normalize(decodeURIComponent(new URL(request.url, 'http://x').pathname)).replace(/^\/+/, '');
        let file = join(site.folder, path);
        if (!path || !existsSync(file) || !statSync(file).isFile()) {
            if (extname(path)) { response.writeHead(404, headers); response.end(); return; }
            file = join(site.folder, 'index.html');
        }
        const type = types[extname(file)] ?? 'application/octet-stream';
        const brotli = existsSync(file + '.br') && (request.headers['accept-encoding'] ?? '').includes('br');
        const body = readFileSync(brotli ? file + '.br' : file);
        response.writeHead(200, { ...headers, 'Content-Type': type, 'Cache-Control': 'no-cache', 'Content-Length': body.length, ...(brotli ? { 'Content-Encoding': 'br' } : {}) });
        response.end(body);
    });
    await new Promise(done => server.listen(0, '127.0.0.1', done));
    site.address = `http://localhost:${server.address().port}/`;
    site.stop = () => new Promise(done => { server.closeAllConnections(); server.close(done); });
    return site;
}
