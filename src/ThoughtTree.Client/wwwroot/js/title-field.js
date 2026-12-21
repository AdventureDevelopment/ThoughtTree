const TitleCommandEvent = 'titlecommand';
const TitleField = 'data-title-field';
const Commands = { b: 'Bold', i: 'Italic' };
const Backward = 'backward';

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
    const backward = field.selectionDirection === Backward;
    const anchor = backward ? field.selectionEnd : field.selectionStart;
    const head = backward ? field.selectionStart : field.selectionEnd;
    field.dispatchEvent(new CustomEvent(TitleCommandEvent, { bubbles: true, detail: { command, text: field.value, anchor, head } }));
}
