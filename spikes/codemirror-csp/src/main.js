import { StateEffect } from "@codemirror/state";
import { EditorView } from "@codemirror/view";
import { mountEditor } from "./editor.js";

const note = "# Ideas\n\nHello **bold** and *it*\n\n- one\n- two\n\n![pic](https://third-party.invalid/a.png)\n";
const mount = new URLSearchParams(location.search).get("mount") ?? "page";
const host = document.getElementById("editor-host");
let root = document;
let parent = host;
if (mount === "shadow") {
  const shadow = host.attachShadow({ mode: "open" });
  const sheetLink = document.querySelector("link[data-editor-sheet]");
  if (sheetLink) {
    const inner = document.createElement("link");
    inner.rel = "stylesheet";
    inner.href = sheetLink.href;
    shadow.appendChild(inner);
  }
  parent = document.createElement("div");
  shadow.appendChild(parent);
  root = shadow;
}
window.editorView = mountEditor(parent, root, note);
window.editorReady = true;

if (new URLSearchParams(location.search).get("extra") === "theme") {
  window.editorView.dispatch({
    effects: StateEffect.appendConfig.of(EditorView.theme({ ".cm-line": { letterSpacing: "3px" } })),
  });
}
