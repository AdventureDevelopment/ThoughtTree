import { RangeSetBuilder } from "@codemirror/state";
import { ViewPlugin, Decoration, WidgetType } from "@codemirror/view";
import { syntaxTree } from "@codemirror/language";

const inlineMarkers = new Set(["EmphasisMark", "CodeMark", "StrikethroughMark", "LinkMark"]);
const faintOnly = new Set(["ListMark", "QuoteMark"]);

class BulletWidget extends WidgetType {
  eq() { return true; }
  toDOM() {
    const bullet = document.createElement("span");
    bullet.className = "cm-md-bullet";
    bullet.textContent = "•";
    return bullet;
  }
}

const hidden = Decoration.replace({});
const bullet = Decoration.replace({ widget: new BulletWidget() });
const faint = Decoration.mark({ class: "cm-md-marker" });
const tableLine = Decoration.line({ class: "cm-md-table-line" });

function activeLines(state) {
  const lines = new Set();
  for (const range of state.selection.ranges) {
    const first = state.doc.lineAt(range.from).number;
    const last = state.doc.lineAt(range.to).number;
    for (let number = first; number <= last; number++) { lines.add(number); }
  }
  return lines;
}

function markerDecorations(view) {
  const { state } = view;
  const active = activeLines(state);
  const found = [];
  const onActiveLine = (position) => active.has(state.doc.lineAt(position).number);
  for (const { from, to } of view.visibleRanges) {
    syntaxTree(state).iterate({
      from, to,
      enter: (node) => {
        const name = node.name;
        if (name === "Table") {
          for (let position = node.from; position <= node.to;) {
            const line = state.doc.lineAt(position);
            found.push([line.from, line.from, tableLine]);
            position = line.to + 1;
          }
          return false;
        }
        const isLinkUrl = name === "URL" && node.node.parent?.name === "Link";
        if (name === "HeaderMark") {
          const end = state.doc.sliceString(node.to, node.to + 1) === " " ? node.to + 1 : node.to;
          found.push([node.from, end, onActiveLine(node.from) ? faint : hidden]);
        } else if (inlineMarkers.has(name) || isLinkUrl) {
          found.push([node.from, node.to, onActiveLine(node.from) ? faint : hidden]);
        } else if (name === "ListMark") {
          const text = state.doc.sliceString(node.from, node.to);
          const isBullet = text === "-" || text === "*" || text === "+";
          found.push([node.from, node.to, isBullet && !onActiveLine(node.from) ? bullet : faint]);
        } else if (faintOnly.has(name)) {
          found.push([node.from, node.to, faint]);
        }
        return undefined;
      },
    });
  }
  found.sort((left, right) => left[0] - right[0] || left[1] - right[1]);
  const builder = new RangeSetBuilder();
  let lastEnd = -1;
  for (const [from, to, decoration] of found) {
    if (from < lastEnd && from !== to) { continue; }
    builder.add(from, to, decoration);
    lastEnd = Math.max(lastEnd, to);
  }
  return builder.finish();
}

export const markerPlugin = ViewPlugin.fromClass(
  class {
    constructor(view) { this.decorations = markerDecorations(view); }
    update(update) {
      if (update.docChanged || update.selectionSet || update.viewportChanged) {
        this.decorations = markerDecorations(update.view);
      }
    }
  },
  { decorations: (plugin) => plugin.decorations },
);
