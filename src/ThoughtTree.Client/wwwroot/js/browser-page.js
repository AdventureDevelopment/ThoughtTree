export function goBack() {
    history.back();
}

export function blazorEntryState() {
    return history.state?.userState ?? null;
}

export function focusWithoutRing(element) {
    element.focus({ focusVisible: false });
}

export function scrollOffsetOf(element) {
    return element.scrollTop;
}

export function scrollTo(element, offset) {
    element.scrollTop = offset;
}
