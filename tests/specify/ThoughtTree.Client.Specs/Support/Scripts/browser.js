const Hidden = 'hidden';
function holdsFocus(element) {
    return element === document.activeElement;
}

function showsFocusRing(element) {
    return element.matches(':focus-visible');
}

function writeClipboard(text) {
    return navigator.clipboard.writeText(text);
}

function scrollToTheEnd(element) {
    element.scrollTop = element.scrollHeight;
}

function scrollOffset(element) {
    return element.scrollTop;
}

function takesTheFingerForScrolling(element) {
    return getComputedStyle(element).overflowY !== Hidden;
}

function pullsToRefresh() {
    return getComputedStyle(document.documentElement).overscrollBehaviorY !== 'none';
}

function showPageAs({ hidden }) {
    const visibility = hidden ? Hidden : 'visible';
    Object.defineProperty(document, Hidden, { configurable: true, get: () => hidden });
    Object.defineProperty(document, 'visibilityState', { configurable: true, get: () => visibility });
    document.dispatchEvent(new Event('visibilitychange'));
}
