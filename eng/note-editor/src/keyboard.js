const keyboardThreshold = 120;
const settleTime = 350;
const keyboardAttribute = "data-on-screen-keyboard";
const fullHeights = new Map();
const viewport = window.visualViewport;

const orientation = () => (screen.orientation ? screen.orientation.type : String(window.innerWidth > window.innerHeight));
const viewportHeight = () => (viewport ? viewport.height : window.innerHeight);

function rememberFullHeight(view) {
  const key = orientation();
  if (!view.hasFocus || !fullHeights.has(key)) {
    fullHeights.set(key, Math.max(fullHeights.get(key) ?? 0, viewportHeight()));
  }
}

let keptUp = false;
let upWhenHidden = false;

function place(view) {
  const full = fullHeights.get(orientation()) ?? viewportHeight();
  const shown = view.hasFocus && full - viewportHeight() > keyboardThreshold;
  document.documentElement.toggleAttribute(keyboardAttribute, shown);
  if (view.hasFocus && !document.hidden) { keptUp = shown; }
}

let watched = null;

function onResize() {
  if (watched) { rememberFullHeight(watched); place(watched); }
}

(viewport ?? window).addEventListener("resize", onResize);
document.addEventListener("visibilitychange", () => { if (document.hidden) { upWhenHidden = keptUp; } });

export async function keyboardCameBack(view) {
  if (!upWhenHidden) { return true; }
  view.focus();
  await new Promise((resolve) => setTimeout(resolve, settleTime));
  place(view);
  return document.documentElement.hasAttribute(keyboardAttribute);
}

export function watchKeyboard(host, view) {
  watched = view;
  rememberFullHeight(view);
  host.addEventListener("focusin", () => { place(view); setTimeout(() => place(view), settleTime); });
  host.addEventListener("focusout", () => document.documentElement.removeAttribute(keyboardAttribute));
}
