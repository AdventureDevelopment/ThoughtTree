const part = '[data-testid]';
const controls = 'button, a, label';
const rowClass = 'node';

export const textFields = 'textarea, input:not([type=checkbox], [type=radio], [type=file]), [contenteditable]';

export const elementOf = event => event.target instanceof Element ? event.target : document.body;

export const partOf = element => (element.closest(controls) ?? element).closest(part)?.dataset.testid ?? '';

export function rowOf(element) {
    const row = element.closest(`.${rowClass}`);
    return row === null ? '' : Array.prototype.indexOf.call(document.getElementsByClassName(rowClass), row) + 1;
}
