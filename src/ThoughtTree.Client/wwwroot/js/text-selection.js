const Backward = 'backward';
const Forward = 'forward';

export function selectionOf(field) {
    const backward = field.selectionDirection === Backward;
    return {
        anchor: backward ? field.selectionEnd : field.selectionStart,
        head: backward ? field.selectionStart : field.selectionEnd,
    };
}

export function select(field, anchor, head) {
    field.setSelectionRange(Math.min(anchor, head), Math.max(anchor, head), anchor > head ? Backward : Forward);
}
