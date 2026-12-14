import { build } from "esbuild";
import { readFileSync, writeFileSync, mkdirSync, mkdtempSync } from "node:fs";
import { tmpdir } from "node:os";
import { join } from "node:path";

const bundlePath = new URL("../../src/ThoughtTree.Client/wwwroot/js/note-editor.js", import.meta.url).pathname;
const checking = process.argv.includes("--check");

function replaceOnce(source, pattern, replacement, what) {
  const matches = source.match(new RegExp(pattern.source, "g")) ?? [];
  if (matches.length !== 1) {
    throw new Error(`static style-mod: expected one ${what} in style-mod, found ${matches.length}`);
  }
  return source.replace(pattern, replacement);
}

function writeShim() {
  const upstream = readFileSync(new URL("node_modules/style-mod/src/style-mod.js", import.meta.url), "utf8");
  let shim = replaceOnce(upstream, /  static mount\(root, modules, options\) \{[\s\S]*?\n  \}\n/, `  static mount(root, modules) {
    const registry = top[REGISTRY] || (top[REGISTRY] = [])
    for (const module of Array.isArray(modules) ? modules : [modules])
      if (!registry.includes(module)) registry.push(module)
  }
`, "mount()");
  shim = replaceOnce(shim, /let adoptedSet = new Map[\s\S]*?\nclass StyleSet \{[\s\S]*?\n\}\n/, "", "StyleSet");
  const folder = new URL("dist/", import.meta.url).pathname;
  mkdirSync(folder, { recursive: true });
  writeFileSync(join(folder, "static-style-mod.js"), `const REGISTRY = Symbol.for("static-style-mod")\n${shim}`);
  return join(folder, "static-style-mod.js");
}

const shimPath = writeShim();
const staticStyleMod = {
  name: "static-style-mod",
  setup(builder) {
    builder.onResolve({ filter: /^style-mod$/ }, () => ({ path: shimPath }));
  },
};

const outfile = checking ? join(mkdtempSync(join(tmpdir(), "bundle-")), "bundle.js") : bundlePath;
await build({
  bundle: true, minify: true, format: "esm", logLevel: "warning", legalComments: "eof", charset: "utf8",
  entryPoints: [new URL("src/main.js", import.meta.url).pathname], outfile, plugins: [staticStyleMod],
});

if (checking) {
  if (!readFileSync(outfile).equals(readFileSync(bundlePath))) {
    console.error(`${bundlePath} differs from the bundle built from the locked packages; run node eng/note-editor/build.mjs and commit it`);
    process.exit(1);
  }
  console.log("bundle matches the locked build");
} else {
  console.log(`built ${bundlePath}`);
}
