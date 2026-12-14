import { EditorState } from "@codemirror/state";
import { EditorView, keymap, drawSelection, ViewPlugin, Decoration } from "@codemirror/view";
import { defaultKeymap, history, historyKeymap } from "@codemirror/commands";
import { syntaxHighlighting, defaultHighlightStyle, syntaxTree } from "@codemirror/language";
import { markdown, markdownLanguage } from "@codemirror/lang-markdown";

const hiddenMarker = Decoration.replace({});
const markerNames = new Set(["EmphasisMark", "HeaderMark", "CodeMark", "LinkMark", "StrikethroughMark"]);

function hideMarkers(view) {
  const cursorLine = view.state.doc.lineAt(view.state.selection.main.head).number;
  const ranges = [];
  syntaxTree(view.state).iterate({
    enter: (node) => {
      if (markerNames.has(node.name) && view.state.doc.lineAt(node.from).number !== cursorLine) {
        ranges.push(hiddenMarker.range(node.from, node.to));
      }
    },
  });
  return Decoration.set(ranges, true);
}

const markerPlugin = ViewPlugin.fromClass(
  class {
    constructor(view) { this.decorations = hideMarkers(view); }
    update(update) { if (update.docChanged || update.selectionSet) { this.decorations = hideMarkers(update.view); } }
  },
  { decorations: (plugin) => plugin.decorations },
);

const tokenTheme = EditorView.theme({
  "&": { color: "var(--color-text, #222)", backgroundColor: "var(--color-surface, #fff)", fontSize: "16px" },
  ".cm-content": { fontFamily: "system-ui, sans-serif", padding: "8px 0" },
  "&.cm-focused": { outline: "2px solid var(--color-focus, #36c)" },
  ".cm-line": { padding: "0 8px" },
});

export function mountEditor(parent, root, text) {
  const view = new EditorView({
    parent,
    root,
    state: EditorState.create({
      doc: text,
      extensions: [
        history(),
        drawSelection(),
        keymap.of([...defaultKeymap, ...historyKeymap]),
        markdown({ base: markdownLanguage }),
        syntaxHighlighting(defaultHighlightStyle),
        EditorView.lineWrapping,
        tokenTheme,
        markerPlugin,
      ],
    }),
  });
  return view;
}
