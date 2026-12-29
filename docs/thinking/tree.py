"""Works out thinking.md, the tree for importing, from thinking.events.jsonl."""
import json
from pathlib import Path

EVENTS_FILE = Path(__file__).parent / "thinking.events.jsonl"
TREE_FILE = EVENTS_FILE.with_name("thinking.md")
MOST_HEADING_LEVELS = 6


def read_events():
    lines = EVENTS_FILE.read_text(encoding="utf-8").splitlines()
    return [json.loads(line) for line in lines]


def changed_in(events, action):
    return {entry["item"] for entry in events if entry["action"] == action and "item" in entry}


def project(events):
    thoughts, tags, links = {}, {}, []
    for entry in events:
        kind = entry["event"]
        if kind == "item.created":
            assert entry["item"] not in thoughts, entry
            assert entry["parent"] is None or entry["parent"] in thoughts, entry
            thoughts[entry["item"]] = {"parent": entry["parent"], "title": entry["title"], "note": entry.get("note", "")}
        elif kind == "item.title-changed":
            thoughts[entry["item"]]["title"] = entry["title"]
        elif kind == "item.note-changed":
            thoughts[entry["item"]]["note"] = entry["note"]
        elif kind == "item.moved":
            moved = thoughts.pop(entry["item"])
            thoughts[entry["item"]] = {**moved, "parent": entry["parent"]}
        elif kind == "item.lifecycle-changed":
            thoughts[entry["item"]]["lifecycle"] = entry["to"]
        elif kind == "item.tagged":
            assert entry["item"] in thoughts, entry
            tags.setdefault(entry["item"], {})[entry["tag"]] = entry.get("why", "")
        elif kind == "item.untagged":
            del tags[entry["item"]][entry["tag"]]
        elif kind == "relation.added":
            assert entry["from"] in thoughts and entry["to"] in thoughts, entry
            links.append((entry["from"], entry["type"], entry["to"]))
        elif kind == "why.added":
            assert set(entry["items"]) <= changed_in(events, entry["of"]), entry
        else:
            raise ValueError(f"unknown event {kind}")
    return thoughts, tags, links


def write(thoughts, tags, links):
    blocks = ["---\nthoughttree-document: 1\n---"]

    def add(item, level):
        assert level <= MOST_HEADING_LEVELS, item
        thought = thoughts[item]
        blocks.append(f"{'#' * level} {thought['title']}")
        note = [thought["note"]] if thought["note"] else []
        note += [f"**{tag}**: {why}" if why else f"**{tag}**" for tag, why in tags.get(item, {}).items()]
        note += [f"{kind} → {thoughts[target]['title']}" for source, kind, target in links if source == item]
        blocks.extend(note)
        for child, other in thoughts.items():
            if other["parent"] == item and other.get("lifecycle") != "archived":
                add(child, level + 1)

    for item, thought in thoughts.items():
        if thought["parent"] is None:
            add(item, 1)
    TREE_FILE.write_text("\n\n".join(blocks) + "\n", encoding="utf-8")


write(*project(read_events()))
