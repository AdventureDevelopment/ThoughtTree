import { EditorSelection, Transaction } from "@codemirror/state";
import { syntaxTree } from "@codemirror/language";
import { createEditor, undo, redo } from "./editor.js";
import { watchKeyboard, keyboardCameBack } from "./keyboard.js";

const editEvent = "noteedit";
const commandEvent = "notecommand";
const typed = "Typed";
const pasted = "Pasted";
const moved = "Moved";
const focused = "Focused";
const blurred = "Blurred";
const pasteEvent = "input.paste";
const shownEvent = "set.shown";
const linkSelector = "a";
const fieldSelector = "[data-note-field]";
const writingAttribute = "data-writing";
const hiddenAttribute = "aria-hidden";
const views = new WeakMap();

function report(host, type, detail) {
  host.dispatchEvent(new CustomEvent(type, { bubbles: true, detail }));
}

function kindOf(update) {
  if (!update.docChanged) { return moved; }
  return update.transactions.some((transaction) => transaction.isUserEvent(pasteEvent)) ? pasted : typed;
}

function showWriting(host) {
  host.closest(fieldSelector)?.setAttribute(writingAttribute, "true");
  host.removeAttribute(hiddenAttribute);
}

function startWritingAt(host, view, position) {
  showWriting(host);
  view.dispatch({ selection: EditorSelection.cursor(position), scrollIntoView: true });
  view.focus();
}

function startWritingAtTheEnd(host, view) {
  startWritingAt(host, view, view.state.doc.length);
}

function isInside(element, x, y) {
  const box = element.getBoundingClientRect();
  return x >= box.left && x <= box.right && y >= box.top && y <= box.bottom;
}

function startWritingWhereTapped(host, view, event) {
  const tapped = isInside(event.currentTarget, event.clientX, event.clientY) ? view.posAtCoords({ x: event.clientX, y: event.clientY }) : null;
  startWritingAt(host, view, tapped ?? view.state.doc.length);
}

export function mount(host, reader, text, texts) {
  views.get(host)?.destroy();
  const view = createEditor(host, text, texts,
    (update) => {
      const { anchor, head } = update.state.selection.main;
      const text = () => update.state.doc.toString();
      if (update.focusChanged) {
        report(host, editEvent, { kind: update.view.hasFocus ? focused : blurred, text: text(), anchor, head });
      }
      const fromApp = update.transactions.some((transaction) => transaction.isUserEvent(shownEvent));
      if (fromApp && update.view.hasFocus) {
        report(host, editEvent, { kind: moved, text: text(), anchor, head });
      } else if (!fromApp && (update.docChanged || (update.selectionSet && update.view.hasFocus))) {
        report(host, editEvent, { kind: kindOf(update), text: text(), anchor, head });
      }
    },
    (command) => report(host, commandEvent, { command }));
  views.set(host, view);
  host.addEventListener("focus", () => startWritingAtTheEnd(host, view));
  host.addEventListener("focusin", () => showWriting(host));
  reader.addEventListener("click", (event) => {
    if (!event.target.closest(linkSelector)) { startWritingWhereTapped(host, view, event); }
  });
  watchKeyboard(host, view);
}

function changedPart(before, after) {
  let start = 0;
  while (start < before.length && start < after.length && before[start] === after[start]) { start++; }
  let end = 0;
  while (end < before.length - start && end < after.length - start && before[before.length - 1 - end] === after[after.length - 1 - end]) { end++; }
  return { from: start, to: before.length - end, insert: after.slice(start, after.length - end) };
}

export function show(host, text) {
  const view = views.get(host);
  if (view && view.state.doc.toString() !== text) {
    view.dispatch({ changes: changedPart(view.state.doc.toString(), text), annotations: [Transaction.addToHistory.of(false), Transaction.userEvent.of(shownEvent)] });
  }
}

export function change(host, from, to, insert, anchor, head) {
  views.get(host)?.dispatch({ changes: { from, to, insert }, selection: EditorSelection.range(anchor, head), userEvent: "input.format", scrollIntoView: true });
}

export function undoTyping(host) {
  const view = views.get(host);
  if (view) { undo(view); }
}

export function redoTyping(host) {
  const view = views.get(host);
  if (view) { redo(view); }
}

export async function reopenKeyboard(host) {
  const view = views.get(host);
  const writing = host.closest(fieldSelector)?.getAttribute(writingAttribute) === "true";
  return view && writing ? keyboardCameBack(view) : true;
}

export function unmount(host) {
  views.get(host)?.destroy();
  views.delete(host);
}

export function textOf(host) {
  return views.get(host)?.state.doc.toString() ?? null;
}

const readNames = {
  ATXHeading1: "h1", ATXHeading2: "h2", ATXHeading3: "h3", ATXHeading4: "h4", ATXHeading5: "h5", ATXHeading6: "h6",
  Paragraph: "p", BulletList: "ul", OrderedList: "ol", ListItem: "li", Blockquote: "blockquote", Table: "table",
  HorizontalRule: "hr", StrongEmphasis: "strong", Emphasis: "em", Strikethrough: "s", InlineCode: "code", Link: "a", Image: "picture",
};

export function structureOf(host) {
  const view = views.get(host);
  const names = [];
  syntaxTree(view.state).iterate({
    enter: (node) => {
      const name = readNames[node.name];
      if (name) { names.push(name); }
      return name !== "picture";
    },
  });
  return names;
}
