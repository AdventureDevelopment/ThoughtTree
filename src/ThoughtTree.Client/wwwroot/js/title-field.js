import { selectionOf } from './text-selection.js';

const TitleCommandEvent = 'titlecommand';
const TitleField = 'data-title-field';
const Commands = { b: 'Bold', i: 'Italic' };

export function reportTitleCommands() {
    document.addEventListener('keydown', reportTitleCommand, true);
}

function reportTitleCommand(event) {
    const command = Commands[event.key.toLowerCase()];
    const field = event.target;
    const chord = (event.ctrlKey || event.metaKey) && !event.altKey && !event.shiftKey;
    if (!command || !chord || !field.hasAttribute?.(TitleField)) {
        return;
    }

    event.preventDefault();
    const { anchor, head } = selectionOf(field);
    field.dispatchEvent(new CustomEvent(TitleCommandEvent, { bubbles: true, detail: { command, text: field.value, anchor, head } }));
}
