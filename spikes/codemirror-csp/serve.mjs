import { createServer } from "node:http";
import { readFileSync, existsSync } from "node:fs";
import { extname, join } from "node:path";

const config = JSON.parse(readFileSync(new URL("../../src/ThoughtTree.Client/wwwroot/staticwebapp.config.json", import.meta.url)));
export const policy = config.globalHeaders["Content-Security-Policy"].replace(" '{importmap-hash}'", "");
export const thirdPartyHits = [];
const types = { ".js": "text/javascript", ".css": "text/css", ".html": "text/html" };

function editorPage(query) {
  const variant = query.get("variant");
  const sheet = variant === "static" ? `<link rel="stylesheet" href="/dist/codemirror.css" data-editor-sheet>` : "";
  return `<!doctype html><html><head><meta charset="utf-8"><title>editor</title>
<script src="/dist/probe-common.js"></script>${sheet}<link rel="stylesheet" href="/pages/own.css">
<script type="module" src="/dist/editor-${variant}.js"></script></head>
<body><div id="editor-host"></div></body></html>`;
}

function attackPage() {
  return `<!doctype html><html><head><meta charset="utf-8"><title>attack</title>
<script src="/dist/probe-common.js"></script><link rel="stylesheet" href="/pages/own.css">
<style>#target7 { background-image: url(http://127.0.0.1:8091/bg?inline-style-element); }</style>
<script>document.adoptedStyleSheets = [new CSSStyleSheet()]; window.inlineScriptRan = true;</script>
</head><body><div id="target">target</div><div id="target2">2</div><div id="target3">3</div><div id="target4">4</div>
<div id="target5">5</div><div id="target7">7</div><div id="target8">8</div><div id="injected"></div>
<script type="module" src="/dist/attack.js"></script></body></html>`;
}

export function start() {
  const self = createServer((request, response) => {
    const url = new URL(request.url, "http://localhost");
    const headers = {};
    if (url.searchParams.get("csp") !== "none") {
      headers["Content-Security-Policy"] = policy + (url.searchParams.get("tt") ? "; require-trusted-types-for 'script'" : "");
    }
    if (url.pathname === "/editor.html") { response.writeHead(200, { ...headers, "Content-Type": "text/html" }); return response.end(editorPage(url.searchParams)); }
    if (url.pathname === "/attack.html") { response.writeHead(200, { ...headers, "Content-Type": "text/html" }); return response.end(attackPage()); }
    const file = join(process.cwd(), url.pathname);
    if (!existsSync(file)) { response.writeHead(404); return response.end(); }
    response.writeHead(200, { ...headers, "Content-Type": types[extname(file)] ?? "application/octet-stream" });
    response.end(readFileSync(file));
  }).listen(8090);
  const third = createServer((request, response) => {
    thirdPartyHits.push(request.url);
    response.writeHead(200, { "Content-Type": "text/plain", "Access-Control-Allow-Origin": "*" });
    response.end("");
  }).listen(8091);
  return () => { self.close(); third.close(); };
}
