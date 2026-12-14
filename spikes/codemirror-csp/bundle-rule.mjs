import { readFileSync } from "node:fs";

const styleInjection = [
  ["CSSStyleSheet", /CSSStyleSheet/g],
  ["replaceSync / replace on a sheet", /\.replaceSync\(|\.replace\(\s*["'`]@/g],
  ["insertRule", /\.insertRule\(/g],
  ["adoptedStyleSheets", /adoptedStyleSheets/g],
  ["createElement(\"style\")", /createElement\(\s*["'`]style["'`]\s*\)/g],
  ["setAttribute(\"style\")", /setAttribute\(\s*["'`]style["'`]/g],
];
const reportedOnly = [["style.cssText (CSSOM, outside style-src)", /\.style\.cssText\s*=/g], ["innerHTML", /\.innerHTML\s*=/g], ["eval(", /\beval\(/g], ["new Function", /new Function\(/g]];

const bundles = process.argv.slice(2);
let failed = false;
for (const bundle of bundles) {
  const source = readFileSync(bundle, "utf8");
  const counts = Object.fromEntries([...styleInjection, ...reportedOnly].map(([name, pattern]) => [name, (source.match(pattern) ?? []).length]));
  const injection = styleInjection.reduce((sum, [name]) => sum + counts[name], 0);
  console.log(bundle, injection === 0 ? "PASS" : "FAIL", JSON.stringify(counts));
  failed ||= injection > 0;
}
process.exit(failed ? 1 : 0);
