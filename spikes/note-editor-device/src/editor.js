import { EditorState, Prec } from "@codemirror/state";
import { EditorView, keymap, drawSelection } from "@codemirror/view";
import { defaultKeymap, history, historyKeymap } from "@codemirror/commands";
import { syntaxHighlighting, HighlightStyle } from "@codemirror/language";
import { markdown, markdownLanguage, markdownKeymap } from "@codemirror/lang-markdown";
import { tags } from "@lezer/highlight";
import { markerPlugin } from "./markers.js";
import {
  toggleInline, insertLink, toggleList, toggleHeading, indentListLine, outdentListLine, undo, redo,
} from "./commands.js";

const noteStyle = HighlightStyle.define([
  { tag: tags.heading1, fontSize: "1.375em", fontWeight: "var(--font-weight-strong)" },
  { tag: tags.heading2, fontSize: "1.2em", fontWeight: "var(--font-weight-strong)" },
  { tag: [tags.heading3, tags.heading4, tags.heading5, tags.heading6], fontSize: "1.05em", fontWeight: "var(--font-weight-strong)" },
  { tag: tags.strong, fontWeight: "var(--font-weight-strong)" },
  { tag: tags.emphasis, fontStyle: "italic" },
  { tag: tags.strikethrough, textDecoration: "line-through" },
  { tag: tags.monospace, fontFamily: "ui-monospace, Menlo, Consolas, monospace", fontSize: "0.875em", backgroundColor: "var(--selection)", borderRadius: "var(--space-small)" },
  { tag: tags.link, color: "var(--accent-text)", textDecoration: "underline", textUnderlineOffset: "2px" },
  { tag: tags.url, color: "var(--text-muted)" },
  { tag: tags.quote, color: "var(--text-muted)" },
]);

const noteTheme = EditorView.theme({
  "&": { color: "var(--text)", backgroundColor: "var(--surface-content)", fontSize: "var(--text-size)" },
  "&.cm-focused": { outline: "none" },
  ".cm-scroller": { fontFamily: "var(--font)", lineHeight: "var(--line-height-note)" },
  ".cm-content": { padding: "var(--space) 0", caretColor: "var(--accent)" },
  ".cm-line": { padding: "0 var(--space)" },
  ".cm-cursor, .cm-dropCursor": { borderLeftColor: "var(--accent)", borderLeftWidth: "2px" },
  "&.cm-focused > .cm-scroller > .cm-selectionLayer .cm-selectionBackground, .cm-selectionBackground, .cm-content ::selection": { backgroundColor: "var(--selection)" },
  ".cm-md-marker": { color: "var(--text-muted)", opacity: "0.6" },
  ".cm-md-bullet": { color: "var(--text-muted)" },
  ".cm-md-table-line": { fontFamily: "ui-monospace, Menlo, Consolas, monospace", fontSize: "0.875em" },
});

export const commandKeys = [
  { key: "Mod-b", run: toggleInline("bold"), preventDefault: true },
  { key: "Mod-i", run: toggleInline("italic"), preventDefault: true },
  { key: "Mod-k", run: insertLink, preventDefault: true },
  { key: "Mod-]", run: indentListLine, preventDefault: true },
  { key: "Mod-[", run: outdentListLine, preventDefault: true },
  { key: "Mod-z", run: undo, preventDefault: true },
  { key: "Mod-y", run: redo, preventDefault: true },
  { key: "Mod-Shift-z", run: redo, preventDefault: true },
];

export const commands = {
  bold: toggleInline("bold"),
  italic: toggleInline("italic"),
  strike: toggleInline("strike"),
  code: toggleInline("code"),
  link: insertLink,
  bullet: toggleList("bullet"),
  numbered: toggleList("numbered"),
  outdent: outdentListLine,
  indent: indentListLine,
  heading: toggleHeading,
  undo,
  redo,
};

export function mountEditor(parent, text, onUpdate) {
  return new EditorView({
    parent,
    state: EditorState.create({
      doc: text,
      extensions: [
        history(),
        drawSelection(),
        Prec.high(keymap.of(commandKeys)),
        keymap.of([...markdownKeymap, ...defaultKeymap, ...historyKeymap]),
        markdown({ base: markdownLanguage }),
        syntaxHighlighting(noteStyle),
        EditorView.lineWrapping,
        EditorView.perLineTextDirection.of(true),
        EditorView.contentAttributes.of({ "aria-label": "Note", spellcheck: "true", autocorrect: "on", autocapitalize: "sentences" }),
        noteTheme,
        markerPlugin,
        EditorView.updateListener.of(onUpdate),
      ],
    }),
  });
}
