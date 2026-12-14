import { EditorSelection } from "@codemirror/state";
import { syntaxTree } from "@codemirror/language";
import { undo, redo, undoDepth, redoDepth } from "@codemirror/commands";

export const inlineFormats = {
  bold: { node: "StrongEmphasis", marker: "**" },
  italic: { node: "Emphasis", marker: "*" },
  strike: { node: "Strikethrough", marker: "~~" },
  code: { node: "InlineCode", marker: "`" },
};

const listLine = /^(\s*)([-*+]|\d+[.)])(\s+)/;
const headingLine = /^#{1,6}\s/;

function enclosing(state, from, to, nodeName) {
  for (let node = syntaxTree(state).resolveInner(from, 1); node; node = node.parent) {
    if (node.name === nodeName && node.from <= from && node.to >= to) { return node; }
  }
  for (let node = syntaxTree(state).resolveInner(from, -1); node; node = node.parent) {
    if (node.name === nodeName && node.from <= from && node.to >= to) { return node; }
  }
  return null;
}

export function isActive(state, format) {
  const { from, to } = state.selection.main;
  return enclosing(state, from, to, inlineFormats[format].node) !== null;
}

export function toggleInline(format) {
  const { node: nodeName, marker } = inlineFormats[format];
  return (view) => {
    const { state } = view;
    const { from, to } = state.selection.main;
    const existing = enclosing(state, from, to, nodeName);
    if (existing) {
      const open = existing.firstChild;
      const close = existing.lastChild;
      const openLength = open ? open.to - open.from : marker.length;
      const closeLength = close ? close.to - close.from : marker.length;
      view.dispatch({
        changes: [
          { from: existing.from, to: existing.from + openLength },
          { from: existing.to - closeLength, to: existing.to },
        ],
        userEvent: "input.format",
      });
      return true;
    }
    view.dispatch({
      changes: [{ from, insert: marker }, { from: to, insert: marker }],
      selection: EditorSelection.range(from + marker.length, to + marker.length),
      userEvent: "input.format",
    });
    return true;
  };
}

export function insertLink(view) {
  const { state } = view;
  const { from, to } = state.selection.main;
  const placeholder = "https://";
  if (from === to) {
    const label = "link";
    view.dispatch({
      changes: { from, insert: `[${label}](${placeholder})` },
      selection: EditorSelection.range(from + 1, from + 1 + label.length),
      userEvent: "input.format",
    });
    return true;
  }
  const urlStart = to + 3;
  view.dispatch({
    changes: [{ from, insert: "[" }, { from: to, insert: `](${placeholder})` }],
    selection: EditorSelection.range(urlStart, urlStart + placeholder.length),
    userEvent: "input.format",
  });
  return true;
}

function selectedLines(state) {
  const { from, to } = state.selection.main;
  const lines = [];
  for (let position = from; ;) {
    const line = state.doc.lineAt(position);
    lines.push(line);
    if (line.to >= to) { break; }
    position = line.to + 1;
  }
  return lines;
}

export function toggleList(kind) {
  return (view) => {
    const { state } = view;
    const changes = [];
    let number = 1;
    for (const line of selectedLines(state)) {
      const match = listLine.exec(line.text);
      const wanted = kind === "bullet" ? "- " : `${number++}. `;
      if (match) {
        const isSameKind = kind === "bullet" ? /[-*+]/.test(match[2]) : /\d/.test(match[2]);
        const markerFrom = line.from + match[1].length;
        const markerTo = line.from + match[0].length;
        changes.push({ from: markerFrom, to: markerTo, insert: isSameKind ? "" : wanted });
      } else {
        changes.push({ from: line.from, insert: wanted });
      }
    }
    view.dispatch({ changes, userEvent: "input.format" });
    return true;
  };
}

export function toggleHeading(view) {
  const line = view.state.doc.lineAt(view.state.selection.main.head);
  const match = /^#{1,6}\s+/.exec(line.text);
  view.dispatch({
    changes: match ? { from: line.from, to: line.from + match[0].length } : { from: line.from, insert: "## " },
    userEvent: "input.format",
  });
  return true;
}

export function isListLine(state) {
  return listLine.test(state.doc.lineAt(state.selection.main.head).text);
}

export function isHeadingLine(state) {
  return headingLine.test(state.doc.lineAt(state.selection.main.head).text);
}

function previousListLine(state, line, accept) {
  for (let number = line.number - 1; number >= 1; number--) {
    const candidate = state.doc.line(number);
    const match = listLine.exec(candidate.text);
    if (match && accept(match)) { return match; }
    if (!match && candidate.text.trim() !== "" && !/^\s/.test(candidate.text)) { return null; }
  }
  return null;
}

export function indentListLine(view) {
  const { state } = view;
  const changes = [];
  for (const line of selectedLines(state)) {
    const match = listLine.exec(line.text);
    if (!match) { continue; }
    const indent = match[1].length;
    const sibling = previousListLine(state, line, (candidate) => candidate[1].length <= indent);
    const width = sibling && sibling[1].length === indent ? sibling[0].length - indent : match[2].length + 1;
    changes.push({ from: line.from, insert: " ".repeat(width) });
  }
  if (changes.length > 0) { view.dispatch({ changes, userEvent: "input.indent" }); }
  return true;
}

export function outdentListLine(view) {
  const { state } = view;
  const changes = [];
  for (const line of selectedLines(state)) {
    const match = listLine.exec(line.text);
    if (!match || match[1].length === 0) { continue; }
    const indent = match[1].length;
    const parent = previousListLine(state, line, (candidate) => candidate[1].length < indent);
    const target = parent ? parent[1].length : 0;
    changes.push({ from: line.from, to: line.from + indent - target });
  }
  if (changes.length > 0) { view.dispatch({ changes, userEvent: "delete.dedent" }); }
  return true;
}

export const canUndo = (state) => undoDepth(state) > 0;
export const canRedo = (state) => redoDepth(state) > 0;
export { undo, redo };
