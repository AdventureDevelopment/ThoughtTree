import { createServer } from "node:http";
import { readFileSync, existsSync, statSync } from "node:fs";
import { join, extname, normalize } from "node:path";

const types = { ".html": "text/html; charset=utf-8", ".js": "text/javascript", ".mjs": "text/javascript", ".css": "text/css",
  ".json": "application/json", ".wasm": "application/wasm", ".woff2": "font/woff2", ".svg": "image/svg+xml", ".png": "image/png", ".dat": "application/octet-stream" };

export function start(root, port, { headers = true } = {}) {
  const configPath = join(root, "staticwebapp.config.json");
  const globalHeaders = headers && existsSync(configPath) ? JSON.parse(readFileSync(configPath, "utf8")).globalHeaders : {};
  const server = createServer((request, response) => {
    const path = normalize(decodeURIComponent(new URL(request.url, "http://x").pathname)).replace(/^(\.\.[/\\])+/, "");
    let file = join(root, path);
    if (existsSync(file) && statSync(file).isDirectory()) { file = join(file, "index.html"); }
    if (!existsSync(file)) { response.writeHead(404); response.end(); return; }
    response.writeHead(200, { ...globalHeaders, "Content-Type": types[extname(file)] ?? "application/octet-stream" });
    response.end(readFileSync(file));
  });
  server.listen(port);
  return () => server.close();
}
