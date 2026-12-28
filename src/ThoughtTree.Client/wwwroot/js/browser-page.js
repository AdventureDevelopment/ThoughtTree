import { forgetWhatHadItsEffect } from './input-cause.js';
import { select } from './text-selection.js';

export function goBack() {
    forgetWhatHadItsEffect();
    history.back();
}

export function blazorEntryState() {
    return history.state?.userState ?? null;
}

export function focusWithoutRing(element) {
    element.focus({ focusVisible: false });
}

export function focusUnlessInside(element) {
    if (!element.contains(document.activeElement)) {
        element.focus();
    }
}

function controlsInside(element) {
    return [...element.querySelectorAll('a[href], button, input, select, textarea')].filter(control => !control.disabled);
}

export function focusFirstInside(element) {
    controlsInside(element).at(0)?.focus();
}

export function focusLastInside(element) {
    controlsInside(element).at(-1)?.focus();
}

export function moveFocusOnto(onto, left) {
    if (left.some(element => element.contains(document.activeElement))) {
        focusWithoutRing(onto);
    }
}

export function scrollOffsetOf(element) {
    return element.scrollTop;
}

export function scrollTo(element, offset) {
    element.scrollTop = offset;
}

export function scrollToTheEnd(element) {
    element.scrollTop = element.scrollHeight;
}

export function replaceText(field, change) {
    field.setRangeText(change.inserted, change.from, change.to);
    select(field, change.anchor, change.head);
    field.dispatchEvent(new Event('input', { bubbles: true }));
}
