import { build } from "esbuild";
import { readFileSync, writeFileSync, mkdirSync } from "node:fs";

mkdirSync("dist", { recursive: true });

function replaceOnce(source, pattern, replacement, what) {
  const matches = source.match(new RegExp(pattern.source, "g")) ?? [];
  if (matches.length !== 1) {
    throw new Error(`static-style-mod: expected one ${what} in style-mod, found ${matches.length}; style-mod changed, review the shim`);
  }
  return source.replace(pattern, replacement);
}

const upstreamPath = new URL("node_modules/style-mod/src/style-mod.js", import.meta.url).pathname;
let shim = readFileSync(upstreamPath, "utf8");
shim = replaceOnce(shim, /  static mount\(root, modules, options\) \{[\s\S]*?\n  \}\n/, `  static mount(root, modules) {
    const registry = top[REGISTRY] || (top[REGISTRY] = [])
    for (const module of Array.isArray(modules) ? modules : [modules])
      if (!registry.includes(module)) registry.push(module)
  }
`, "mount()");
shim = replaceOnce(shim, /let adoptedSet = new Map[\s\S]*?\nclass StyleSet \{[\s\S]*?\n\}\n/, "", "StyleSet");
shim = `const REGISTRY = Symbol.for("static-style-mod")\n` + shim +
  `\nexport function recordedRules() { return (top[REGISTRY] || []).flatMap(module => module.rules) }\n`;
writeFileSync("dist/static-style-mod.js", shim);

const staticStyleMod = {
  name: "static-style-mod",
  setup(builder) {
    builder.onResolve({ filter: /^style-mod$/ }, () => ({ path: new URL("dist/static-style-mod.js", import.meta.url).pathname }));
  },
};

const common = { bundle: true, minify: true, format: "esm", logLevel: "warning" };
await build({ ...common, entryPoints: ["src/main.js"], outfile: "dist/editor-runtime.js" });
await build({ ...common, entryPoints: ["src/main.js"], outfile: "dist/editor-static.js", plugins: [staticStyleMod] });
await build({ ...common, entryPoints: ["src/attack.js"], outfile: "dist/attack.js" });
await build({ ...common, entryPoints: ["src/probe-common.js"], outfile: "dist/probe-common.js", format: "iife" });
console.log("built", upstreamPath);
