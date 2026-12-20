export function goBack() {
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

export function replaceText(field, from, to, inserted, anchor, head) {
    field.setRangeText(inserted, from, to);
    field.setSelectionRange(Math.min(anchor, head), Math.max(anchor, head), anchor > head ? 'backward' : 'forward');
    field.dispatchEvent(new Event('input', { bubbles: true }));
}
