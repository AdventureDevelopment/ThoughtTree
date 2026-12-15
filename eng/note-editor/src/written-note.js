import { EditorView } from "@codemirror/view";
import { markdownLanguage } from "@codemirror/lang-markdown";

const readNames = {
  ATXHeading1: "h1", ATXHeading2: "h2", ATXHeading3: "h3", ATXHeading4: "h4", ATXHeading5: "h5", ATXHeading6: "h6",
  Paragraph: "p", BulletList: "ul", OrderedList: "ol", ListItem: "li", Blockquote: "blockquote", Table: "table",
  HorizontalRule: "hr", StrongEmphasis: "strong", Emphasis: "em", Strikethrough: "s", InlineCode: "code", Link: "a", Image: "picture",
};

export function textOf(host) {
  return EditorView.findFromDOM(host)?.state.doc.toString() ?? null;
}

export function structureOf(host) {
  const names = [];
  markdownLanguage.parser.parse(textOf(host)).iterate({
    enter: (node) => {
      const name = readNames[node.name];
      if (name) { names.push(name); }
      return name !== "picture";
    },
  });
  return names;
}
