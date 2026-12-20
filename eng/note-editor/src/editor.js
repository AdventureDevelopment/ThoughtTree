import { EditorState, Prec } from "@codemirror/state";
import { EditorView, keymap, drawSelection, placeholder } from "@codemirror/view";
import { defaultKeymap, history, historyKeymap, undo, redo } from "@codemirror/commands";
import { syntaxHighlighting, HighlightStyle } from "@codemirror/language";
import { markdownLanguage, markdownKeymap } from "@codemirror/lang-markdown";
import { tags } from "@lezer/highlight";
import { markerPlugin } from "./markers.js";

const noteStyle = HighlightStyle.define([
  { tag: tags.heading, class: "note-heading" },
  { tag: tags.strong, class: "note-strong" },
  { tag: tags.emphasis, class: "note-emphasis" },
  { tag: tags.strikethrough, class: "note-struck" },
  { tag: tags.monospace, class: "note-code" },
  { tag: tags.link, class: "note-link" },
  { tag: tags.url, class: "note-address" },
  { tag: tags.quote, class: "note-quote" },
]);

const commandKeys = {
  "Mod-b": "Bold",
  "Mod-i": "Italic",
  "Mod-k": "WebLink",
  "Mod-]": "Indent",
  "Mod-[": "Outdent",
};

function keysFor(report) {
  const bindings = Object.entries(commandKeys).map(([key, command]) => ({
    key, preventDefault: true, run: () => { report(command); return true; },
  }));
  return bindings.concat([
    { key: "Mod-z", run: undo, preventDefault: true },
    { key: "Mod-y", run: redo, preventDefault: true },
    { key: "Mod-Shift-z", run: redo, preventDefault: true },
  ]);
}

export function createEditor(parent, text, texts, onUpdate, onCommand) {
  return new EditorView({
    parent,
    state: EditorState.create({
      doc: text,
      extensions: [
        history(),
        drawSelection(),
        Prec.highest(keymap.of(keysFor(onCommand))),
        keymap.of([...markdownKeymap, ...defaultKeymap, ...historyKeymap]),
        markdownLanguage,
        syntaxHighlighting(noteStyle),
        EditorView.lineWrapping,
        EditorView.perLineTextDirection.of(true),
        EditorView.contentAttributes.of({ "aria-label": texts.label, "aria-multiline": "true", spellcheck: "true", autocorrect: "on", autocapitalize: "sentences" }),
        placeholder(texts.placeholder),
        markerPlugin(texts.picture),
        EditorView.updateListener.of(onUpdate),
      ],
    }),
  });
}

export { undo, redo };
