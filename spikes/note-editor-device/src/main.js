import { mountEditor, commands } from "./editor.js";
import { isActive, isListLine, isHeadingLine, canUndo, canRedo } from "./commands.js";

const sampleNote = `# Notes from the book

Reading **fast** feels good, but *recall* drops after a day. ~~Rereading~~ helps less than \`retrieval\`. 📚

## What helps

- Write one line after each chapter
  - in my own words
  - without looking back
- Explain it to someone ✨
1. Read
2. Close the book
3. Write what stayed

See [the forgetting curve](https://en.wikipedia.org/wiki/Forgetting_curve) for the numbers.

| Method | After a week |
| --- | --- |
| Rereading | little |
| Retrieval | much more |
`;

const toolbar = document.getElementById("note-toolbar");
const editorHost = document.getElementById("note-editor");
const expandButton = toolbar.querySelector("[data-expand]");
const commandButtons = [...toolbar.querySelectorAll("[data-command]")];
const doneButton = toolbar.querySelector("[data-done]");
const keyboardThreshold = 120;

const view = mountEditor(editorHost, sampleNote, (update) => {
  if (update.docChanged || update.selectionSet || update.focusChanged) { refreshButtons(update.state); }
  if (update.focusChanged) { onFocusChanged(update.view.hasFocus); }
});
window.noteEditor = view;

function setFlag(button, attribute, on) {
  button.setAttribute(attribute, on ? "true" : "false");
}

function refreshButtons(state) {
  for (const button of commandButtons) {
    const name = button.dataset.command;
    if (name in { bold: 1, italic: 1, strike: 1, code: 1 }) { setFlag(button, "aria-pressed", isActive(state, name)); }
    if (name === "heading") { setFlag(button, "aria-pressed", isHeadingLine(state)); }
    if (name === "indent" || name === "outdent") { setFlag(button, "aria-disabled", !isListLine(state)); }
    if (name === "undo") { setFlag(button, "aria-disabled", !canUndo(state)); }
    if (name === "redo") { setFlag(button, "aria-disabled", !canRedo(state)); }
  }
}

for (const button of toolbar.querySelectorAll("button")) {
  button.addEventListener("mousedown", (event) => event.preventDefault());
}

for (const button of commandButtons) {
  button.addEventListener("click", () => {
    if (button.getAttribute("aria-disabled") !== "true") { commands[button.dataset.command](view); }
    view.focus();
  });
}

expandButton.addEventListener("click", () => {
  setExpanded(expandButton.getAttribute("aria-expanded") !== "true");
});

doneButton.addEventListener("click", () => {
  view.contentDOM.blur();
  stopWriting();
});

function setExpanded(open) {
  setFlag(expandButton, "aria-expanded", open);
  expandButton.setAttribute("aria-label", "More formatting");
  toolbar.dataset.expanded = open ? "true" : "false";
  placeToolbar();
}

function chooseRows() {
  toolbar.dataset.rows = "one";
  const overflows = toolbar.scrollWidth > toolbar.clientWidth + 1;
  toolbar.dataset.rows = overflows ? "two" : "one";
}

let lastToolbarWidth = 0;
new ResizeObserver(() => {
  if (toolbar.clientWidth !== lastToolbarWidth) {
    lastToolbarWidth = toolbar.clientWidth;
    chooseRows();
  }
}).observe(toolbar);

const viewport = window.visualViewport;
const fullHeights = new Map();
const orientationKey = () => (screen.orientation ? screen.orientation.type : String(window.innerWidth > window.innerHeight));
const viewportHeight = () => (viewport ? viewport.height : window.innerHeight);

function rememberFullHeight() {
  const key = orientationKey();
  if (!view.hasFocus || !fullHeights.has(key)) {
    fullHeights.set(key, Math.max(fullHeights.get(key) ?? 0, viewportHeight()));
  }
}

function keyboardIsOpen() {
  const full = fullHeights.get(orientationKey()) ?? viewportHeight();
  return full - viewportHeight() > keyboardThreshold;
}

function placeToolbar() {
  if (toolbar.hidden) { return; }
  const atKeyboard = keyboardIsOpen();
  toolbar.dataset.place = atKeyboard ? "keyboard" : "above";
  document.body.dataset.keyboard = atKeyboard ? "open" : "closed";
  if (atKeyboard) {
    const bottom = (viewport ? viewport.offsetTop + viewport.height : window.innerHeight);
    toolbar.style.setProperty("top", `${bottom - toolbar.offsetHeight}px`);
    document.body.style.setProperty("padding-bottom", `${toolbar.offsetHeight}px`);
  } else {
    toolbar.style.removeProperty("top");
    document.body.style.removeProperty("padding-bottom");
  }
  updatePanel();
}

function onFocusChanged(hasFocus) {
  if (hasFocus) {
    if (toolbar.hidden) {
      toolbar.hidden = false;
      setExpanded(false);
      chooseRows();
    }
    placeToolbar();
    setTimeout(placeToolbar, 350);
  }
}

function stopWriting() {
  toolbar.hidden = true;
  delete document.body.dataset.keyboard;
  document.body.style.removeProperty("padding-bottom");
  updatePanel();
}

editorHost.addEventListener("focusout", (event) => {
  if (!toolbar.contains(event.relatedTarget) && !editorHost.contains(event.relatedTarget)) { stopWriting(); }
});
toolbar.addEventListener("focusout", (event) => {
  if (!toolbar.contains(event.relatedTarget) && !editorHost.contains(event.relatedTarget)) { stopWriting(); }
});

rememberFullHeight();
const onViewportChange = () => { rememberFullHeight(); placeToolbar(); };
(viewport ?? window).addEventListener("resize", onViewportChange);
if (viewport) { viewport.addEventListener("scroll", placeToolbar); }
window.addEventListener("resize", onViewportChange);

const panel = {
  count: document.getElementById("csp-count"),
  list: document.getElementById("csp-list"),
  styles: document.getElementById("style-count"),
  agent: document.getElementById("user-agent"),
  placement: document.getElementById("toolbar-state"),
};

function countStyles() {
  const styleElements = document.querySelectorAll("style").length;
  const adopted = document.adoptedStyleSheets ? document.adoptedStyleSheets.length : 0;
  return `${styleElements} <style> elements, ${adopted} adopted sheets`;
}

function updatePanel() {
  const violations = window.cspViolations ?? [];
  panel.count.textContent = `${violations.length} CSP violation${violations.length === 1 ? "" : "s"}`;
  panel.list.textContent = violations.map((violation) => `${violation.directive} ${violation.blocked}`).join("; ");
  panel.styles.textContent = countStyles();
  panel.agent.textContent = navigator.userAgent;
  const placement = toolbar.hidden ? "hidden (not writing)" : `${toolbar.dataset.place}, ${toolbar.dataset.rows} row(s)`;
  panel.placement.textContent = `Toolbar: ${placement}; viewport ${Math.round(viewportHeight())} px of ${Math.round(fullHeights.get(orientationKey()) ?? 0)} px`;
}

document.getElementById("reset-note").addEventListener("click", () => {
  view.dispatch({ changes: { from: 0, to: view.state.doc.length, insert: sampleNote }, selection: { anchor: 0 } });
});

window.addEventListener("csp-violation", updatePanel);
refreshButtons(view.state);
updatePanel();
window.noteEditorReady = true;
