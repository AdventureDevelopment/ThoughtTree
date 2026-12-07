export function goBack() {
    history.back();
}

export function scrollOffsetOf(element) {
    return element.scrollTop;
}

export function scrollTo(element, offset) {
    element.scrollTop = offset;
}

export function leaveField(field) {
    field.blur();
}
