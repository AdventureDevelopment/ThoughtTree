import { EditorState, Prec } from "@codemirror/state";
import { EditorView, keymap, drawSelection, placeholder } from "@codemirror/view";
import { defaultKeymap, history, historyKeymap, undo, redo } from "@codemirror/commands";
import { syntaxHighlighting, HighlightStyle } from "@codemirror/language";
import { markdownLanguage, markdownKeymap } from "@codemirror/lang-markdown";
import { tags } from "@lezer/highlight";
import { markerPlugin } from "./markers.js";
import { tablePlugin } from "./table.js";

const monospace = "ui-monospace, Menlo, Consolas, monospace";

const noteStyle = HighlightStyle.define([
  { tag: tags.heading1, fontSize: "1.375em", fontWeight: "var(--font-weight-strong)" },
  { tag: tags.heading2, fontSize: "1.2em", fontWeight: "var(--font-weight-strong)" },
  { tag: [tags.heading3, tags.heading4, tags.heading5, tags.heading6], fontSize: "1.05em", fontWeight: "var(--font-weight-strong)" },
  { tag: tags.strong, fontWeight: "var(--font-weight-strong)" },
  { tag: tags.emphasis, fontStyle: "italic" },
  { tag: tags.strikethrough, textDecoration: "line-through" },
  { tag: tags.monospace, fontFamily: monospace, fontSize: "0.875em", backgroundColor: "var(--selection)", borderRadius: "var(--space-small)" },
  { tag: tags.link, color: "var(--accent-text)", textDecoration: "underline", textUnderlineOffset: "2px" },
  { tag: tags.url, color: "var(--text-muted)" },
  { tag: tags.quote, color: "var(--text-muted)" },
]);

const noteTheme = EditorView.theme({
  "&": { color: "var(--text)", backgroundColor: "transparent", fontSize: "inherit" },
  "&.cm-focused": { outline: "none" },
  ".cm-scroller": { fontFamily: "inherit", lineHeight: "inherit", overflow: "visible" },
  ".cm-content": { padding: "0", caretColor: "var(--accent)" },
  ".cm-line": { padding: "0" },
  ".cm-placeholder": { color: "var(--text-muted)" },
  ".cm-cursor, .cm-dropCursor": { borderLeftColor: "var(--accent)", borderLeftWidth: "2px" },
  "&.cm-focused > .cm-scroller > .cm-selectionLayer .cm-selectionBackground, .cm-selectionBackground, .cm-content ::selection": { backgroundColor: "var(--selection)" },
  ".cm-md-marker": { color: "var(--text-muted)", opacity: "0.6" },
  ".cm-md-bullet": { color: "var(--text-muted)" },
  ".cm-md-picture": { color: "var(--text-muted)", fontStyle: "italic" },
  ".cm-md-table-line": { fontFamily: monospace, fontSize: "0.875em" },
});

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
        noteTheme,
        markerPlugin(texts.picture),
        tablePlugin,
        EditorView.updateListener.of(onUpdate),
      ],
    }),
  });
}

export { undo, redo };
