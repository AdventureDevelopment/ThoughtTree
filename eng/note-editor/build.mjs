import { build } from "esbuild";
import { readFileSync, writeFileSync, mkdirSync, mkdtempSync } from "node:fs";
import { tmpdir } from "node:os";
import { dirname, join } from "node:path";

const bundles = [
  { entry: "src/main.js", path: "../../src/ThoughtTree.Client/wwwroot/js/note-editor.js" },
  { entry: "src/written-note.js", path: "../../tests/support/ThoughtTree.Client.SpecHost/wwwroot/js/written-note.js" },
].map(({ entry, path }) => ({ entry: new URL(entry, import.meta.url).pathname, path: new URL(path, import.meta.url).pathname }));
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

let differs = false;
for (const bundle of bundles) {
  const outfile = checking ? join(mkdtempSync(join(tmpdir(), "bundle-")), "bundle.js") : bundle.path;
  mkdirSync(dirname(outfile), { recursive: true });
  await build({
    bundle: true, minify: true, format: "esm", logLevel: "warning", legalComments: "eof", charset: "utf8",
    entryPoints: [bundle.entry], outfile, plugins: [staticStyleMod],
  });
  if (!checking) {
    console.log(`built ${bundle.path}`);
  } else if (!readFileSync(outfile).equals(readFileSync(bundle.path))) {
    console.error(`${bundle.path} differs from the bundle built from the locked packages; run node eng/note-editor/build.mjs and commit it`);
    differs = true;
  }
}

if (differs) {
  process.exit(1);
}
if (checking) {
  console.log("bundles match the locked build");
}
