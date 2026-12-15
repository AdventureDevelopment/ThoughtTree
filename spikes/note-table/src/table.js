import { ViewPlugin, Decoration, WidgetType } from "@codemirror/view";
import { syntaxTree } from "@codemirror/language";

const maxColumns = 12;
const maxWeight = 6;
const charactersPerWeight = 10;
const minBasis = 2;
const maxBasis = 8;

const firstStrongLetter = /\p{L}/u;
const rightToLeftLetter = /[\p{Script=Arabic}\p{Script=Hebrew}\p{Script=Syriac}\p{Script=Thaana}\p{Script=Nko}]/u;
const hidden = Decoration.replace({});
const lines = {
  ltr: lineDecorations("ltr"),
  rtl: lineDecorations("rtl"),
};
const cellMarks = new Map();
const emptyCells = new Map();

function lineDecorations(direction) {
  const attributes = { dir: direction };
  return {
    rule: Decoration.line({ class: "cm-table-row cm-table-rule", attributes }),
    header: Decoration.line({ class: "cm-table-row cm-table-header", attributes }),
    body: Decoration.line({ class: "cm-table-row", attributes }),
  };
}

class EmptyCell extends WidgetType {
  constructor(classes) {
    super();
    this.classes = classes;
  }

  eq(other) { return other.classes === this.classes; }

  toDOM() {
    const element = document.createElement("span");
    element.className = this.classes;
    return element;
  }
}

function cellClasses({ weight, basis }, alignment) {
  return `cm-table-cell cm-table-weight-${weight} cm-table-basis-${basis} cm-table-align-${alignment}`;
}

function emptyCell(classes) {
  if (!emptyCells.has(classes)) { emptyCells.set(classes, new EmptyCell(classes)); }
  return emptyCells.get(classes);
}

function cellMark(classes) {
  if (!cellMarks.has(classes)) { cellMarks.set(classes, Decoration.mark({ class: classes, inclusive: true })); }
  return cellMarks.get(classes);
}

function directionOf(text) {
  const letter = text.match(firstStrongLetter);
  return letter && rightToLeftLetter.test(letter[0]) ? "rtl" : "ltr";
}

function drawCell(state, cell, classes, found) {
  const text = state.doc.sliceString(cell.from, cell.to);
  const start = cell.from + (text.length - text.trimStart().length);
  const end = cell.to - (text.length - text.trimEnd().length);
  if (end <= start) {
    const widget = emptyCell(classes);
    found.push(cell.to > cell.from ? Decoration.replace({ widget }).range(cell.from, cell.to) : Decoration.widget({ widget }).range(cell.from));
    return;
  }
  if (start > cell.from) { found.push(hidden.range(cell.from, start)); }
  found.push(cellMark(classes).range(start, end));
  if (cell.to > end) { found.push(hidden.range(end, cell.to)); }
}

export const drawingTime = { last: 0, tables: 0 };

export function touchesSelection(state, focused, from, to) {
  if (!focused) { return false; }
  const first = state.doc.lineAt(from).from;
  const last = state.doc.lineAt(to).to;
  return state.selection.ranges.some((range) => range.from <= last && range.to >= first);
}

function alignmentsOf(text) {
  return text.split("|").map((part) => part.trim()).filter((part) => part.length > 0).map((part) => {
    const left = part.startsWith(":");
    const right = part.endsWith(":");
    if (left && right) { return "center"; }
    return right ? "end" : "start";
  });
}

function cellsOf(state, row) {
  const line = state.doc.lineAt(row.from);
  const pipes = [];
  for (let child = row.firstChild; child; child = child.nextSibling) {
    if (child.name === "TableDelimiter") { pipes.push(child); }
  }
  const edges = [line.from, ...pipes.flatMap((pipe) => [pipe.from, pipe.to]), line.to];
  const cells = [];
  for (let index = 0; index < edges.length; index += 2) {
    const from = edges[index];
    const to = edges[index + 1];
    const isOuter = index === 0 || index === edges.length - 2;
    if (to > from && !(isOuter && state.doc.sliceString(from, to).trim() === "")) {
      const text = state.doc.sliceString(from, to).trim();
      const longestWord = Math.max(0, ...text.split(/\s+/).map((word) => word.length));
      cells.push({ from, to, length: text.length, longestWord });
    }
  }
  return { line, pipes, cells };
}

function drawTable(state, table, found) {
  let delimiterLine = null;
  const rows = [];
  for (let child = table.node.firstChild; child; child = child.nextSibling) {
    if (child.name === "TableHeader" || child.name === "TableRow") {
      rows.push({ header: child.name === "TableHeader", ...cellsOf(state, child) });
    } else if (child.name === "TableDelimiter") {
      delimiterLine = state.doc.lineAt(child.from);
    }
  }
  if (!delimiterLine) { return; }
  const alignments = alignmentsOf(delimiterLine.text);
  const columns = Math.min(Math.max(alignments.length, 1), maxColumns);
  const sizes = Array.from({ length: columns }, () => ({ longest: 1, longestWord: minBasis }));
  for (const row of rows) {
    row.cells.forEach((cell, index) => {
      if (index < columns) {
        sizes[index].longest = Math.max(sizes[index].longest, cell.length);
        sizes[index].longestWord = Math.max(sizes[index].longestWord, cell.longestWord);
      }
    });
  }
  const widths = sizes.map((size) => ({
    weight: Math.min(maxWeight, Math.ceil(size.longest / charactersPerWeight)),
    basis: Math.min(maxBasis, size.longestWord),
  }));
  const narrowest = { weight: 1, basis: minBasis };
  const line = lines[directionOf(rows[0]?.line.text ?? "")];
  found.push(line.rule.range(delimiterLine.from));
  if (delimiterLine.to > delimiterLine.from) { found.push(hidden.range(delimiterLine.from, delimiterLine.to)); }
  for (const row of rows) {
    found.push((row.header ? line.header : line.body).range(row.line.from));
    for (const pipe of row.pipes) { found.push(hidden.range(pipe.from, pipe.to)); }
    row.cells.forEach((cell, index) => {
      drawCell(state, cell, cellClasses(widths[index] ?? narrowest, alignments[index] ?? "start"), found);
    });
  }
}

function tableDecorations(view) {
  const started = performance.now();
  const { state } = view;
  const found = [];
  const drawn = new Set();
  for (const { from, to } of view.visibleRanges) {
    syntaxTree(state).iterate({
      from, to,
      enter: (node) => {
        if (node.name !== "Table") { return undefined; }
        if (!drawn.has(node.from) && !touchesSelection(state, view.hasFocus, node.from, node.to)) {
          drawn.add(node.from);
          drawTable(state, node, found);
        }
        return false;
      },
    });
  }
  drawingTime.last = performance.now() - started;
  drawingTime.tables = drawn.size;
  return Decoration.set(found, true);
}

export const tablePlugin = ViewPlugin.fromClass(
  class {
    constructor(view) { this.decorations = tableDecorations(view); }

    update(update) {
      if (update.docChanged || update.selectionSet || update.viewportChanged || update.focusChanged) {
        this.decorations = tableDecorations(update.view);
      }
    }
  },
  { decorations: (plugin) => plugin.decorations },
);
