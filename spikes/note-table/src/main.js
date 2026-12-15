import { EditorSelection } from "@codemirror/state";
import { createEditor } from "./editor.js";
import { drawingTime } from "./table.js";
import { samples } from "./samples.js";

const texts = { label: "Note", placeholder: "Write a note", picture: "Picture" };
const host = document.getElementById("note-editor");
const picker = document.getElementById("sample-picker");
const resetButton = document.getElementById("reset-note");
const edited = new Map();
let current = samples[0];
let view = null;

function show(id, text) {
  document.getElementById(id).textContent = text;
}

function showState(state) {
  const head = state.selection.main.head;
  const line = state.doc.lineAt(head);
  show("caret-state", `Caret: line ${line.number}, column ${head - line.from + 1}${view && view.hasFocus ? "" : " (not writing)"}`);
  show("drawing-state", `Tables drawn: ${drawingTime.tables}, last drawing ${drawingTime.last.toFixed(1)} ms`);
}

function open(sample) {
  if (view) {
    edited.set(current.key, view.state.doc.toString());
    view.destroy();
  }
  current = sample;
  view = createEditor(host, edited.get(sample.key) ?? sample.text, texts, (update) => {
    if (update.docChanged || update.selectionSet || update.focusChanged || update.viewportChanged) { showState(update.state); }
  }, () => {});
  window.noteEditor = view;
  showState(view.state);
}

for (const sample of samples) {
  const option = document.createElement("option");
  option.value = sample.key;
  option.textContent = sample.label;
  picker.append(option);
}
picker.addEventListener("change", () => open(samples.find((sample) => sample.key === picker.value)));
resetButton.addEventListener("click", () => {
  edited.delete(current.key);
  view.destroy();
  view = null;
  open(current);
});

function showViolations() {
  const count = window.cspViolations.length;
  show("csp-count", `${count} CSP violation${count === 1 ? "" : "s"}`);
  show("csp-list", window.cspViolations.map((item) => `${item.directive}: ${item.blocked}`).join("; "));
}

window.addEventListener("csp-violation", showViolations);
showViolations();
show("user-agent", navigator.userAgent);
open(current);
window.placeCaret = (position) => view.dispatch({ selection: EditorSelection.cursor(position) });
window.noteTableReady = true;
