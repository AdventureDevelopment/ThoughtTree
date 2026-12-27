// The app's content policy blocks style attributes (ADR-045), so depth and the points of the map are classes. A sheet built by script is allowed.
const places = new CSSStyleSheet();
places.replaceSync([
  ...Array.from({ length: 21 }, (_, depth) => `.depth-${depth} { margin-left: ${depth}em }`),
  ...Array.from({ length: 101 }, (_, percent) => `.x-${percent} { left: ${percent}% } .y-${percent} { top: ${percent}% }`),
].join('\n'));
document.adoptedStyleSheets = [...document.adoptedStyleSheets, places];
