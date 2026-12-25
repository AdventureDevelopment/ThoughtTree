import { endTheEdit, stopWatchingEditsAndScrolls, watchEditsAndScrolls } from './edits-and-scrolls.js';
import { currentCause, forgetTheInput, rememberTheInput, tellOfUnaskedTaps } from './input-cause.js';

export { currentCause, forgetTheInput, rememberTheInput };
export { nextPicture, opening, treeShown, watchTheFirstPicture } from './opening-and-pictures.js';

const orientation = window.matchMedia('(orientation: landscape)');

let listeners = null;

const listenersFor = report => {
    const fail = error => queueMicrotask(() => report('Failed', error?.name ?? ''));
    return [
        [orientation, 'change', () => report('Turned', orientation.matches)],
        [window, 'pagehide', () => { endTheEdit(); report('Closing'); }],
        [window, 'error', event => fail(event.error)],
        [window, 'unhandledrejection', event => fail(event.reason)],
    ];
};

export function watch(receiver) {
    unwatch();
    const report = (method, ...facts) => receiver.invokeMethod(method, ...facts);
    listeners = listenersFor(report);
    listeners.forEach(([target, type, listener]) => target.addEventListener(type, listener));
    rememberTheInput();
    tellOfUnaskedTaps(cause => report('TappedWithoutEffect', cause));
    watchEditsAndScrolls(report);
}

export function unwatch() {
    listeners?.forEach(([target, type, listener]) => target.removeEventListener(type, listener));
    listeners = null;
    stopWatchingEditsAndScrolls();
    forgetTheInput();
}

export const facts = () => ({
    agent: navigator.userAgent,
    touchPoints: navigator.maxTouchPoints,
    shortSide: Math.min(screen.width, screen.height),
});

export function memory() {
    return globalThis.getDotnetRuntime(0).localHeapViewU8().length;
}
