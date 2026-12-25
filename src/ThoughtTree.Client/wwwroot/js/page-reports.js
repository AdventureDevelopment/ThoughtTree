const part = '[data-testid]';
const controls = 'button, a, label';
const rowClass = 'node';
const servedByTheBrowser = 'a, input, textarea, select, label, [contenteditable]';
const textFields = 'textarea, input:not([type=checkbox], [type=radio], [type=file]), [contenteditable]';
const commandKeysInTextFields = ['Enter', 'Tab', 'Escape'];
const keyPress = 'keydown';
const typing = 'input';
const typingEvents = [keyPress, 'beforeinput', typing];
const scrollIsOverAfter = 150;
const early = { capture: true, passive: true };
const kinds = { tap: 'tap', click: 'click', key: 'key', drag: 'drag', touch: 'touch', wheel: 'wheel' };
const mouse = 'mouse';
const failure = 'error';
const answerTimes = 'event';
const failedMethod = 'Failed';

let receiver = null;
let listeners = null;
let answers = null;
let edit = null;
let scroll = null;
let scrolledBy = null;
let dragged = null;

const elementOf = event => event.target instanceof Element ? event.target : document.body;
const partOf = element => (element.closest(controls) ?? element).closest(part)?.dataset.testid ?? '';
const waited = event => Math.max(0, performance.now() - event.timeStamp);

function rowOf(element) {
    const row = element.closest(`.${rowClass}`);
    return row === null ? null : Array.prototype.indexOf.call(document.getElementsByClassName(rowClass), row) + 1;
}

function report(input, event) {
    receiver.invokeMethod('Arrived', { repeated: false, row: null, ...input, waited: waited(event) });
    const isServed = elementOf(event).closest(servedByTheBrowser) !== null;
    setTimeout(() => receiver?.invokeMethod('Passed', isServed));
}

function onClick(event) {
    const element = elementOf(event);
    const by = event.detail === 0 ? kinds.key : event.pointerType === mouse ? kinds.click : kinds.tap;
    report({ by, part: partOf(element), row: rowOf(element) }, event);
}

function onKey(event) {
    const element = elementOf(event);
    const isTyped = event.key.length === 1 && !event.ctrlKey && !event.metaKey && !event.altKey;
    const isInText = element.closest(textFields) !== null && !event.altKey && !commandKeysInTextFields.includes(event.key);
    if (!isTyped && !isInText && !event.isComposing) {
        report({ by: kinds.key, part: partOf(element), repeated: event.repeat }, event);
    }
}

function onPress(event) {
    const element = elementOf(event);
    dragged = { part: partOf(element), row: rowOf(element) };
}

function onDragReport(event) {
    if (event.detail.report === 'Drop') {
        report({ by: kinds.drag, ...dragged }, event);
    }
}

function onInput(event) {
    const element = elementOf(event);
    if (edit === null && element.closest(textFields) !== null) {
        const by = document.querySelector('[data-keyboard="on-screen"]') === null ? kinds.key : kinds.touch;
        edit = { by, part: partOf(element), from: event.timeStamp, slowest: null };
    }
}

function noteAnswers(entries) {
    for (const { name, duration } of entries) {
        if (edit !== null && typingEvents.includes(name)) {
            edit.slowest = Math.max(edit.slowest ?? 0, duration);
        }
    }
}

function endEdit() {
    if (edit !== null) {
        noteAnswers(answers?.takeRecords() ?? []);
        const { by, part, from, slowest } = edit;
        edit = null;
        receiver?.invokeMethod('Edited', { by, part, lasted: performance.now() - from, slowest });
    }
}

function onScroll(event) {
    const now = performance.now();
    if (scroll !== null) {
        scroll.movedAt = now;
    } else if (scrolledBy !== null) {
        scroll = { by: scrolledBy, part: partOf(elementOf(event)), from: now, movedAt: now, pictureAt: now, stutter: 0 };
        requestAnimationFrame(onScrollPicture);
    }
}

function onScrollPicture() {
    const now = performance.now();
    const { by, part, from, movedAt, pictureAt } = scroll;
    if (now - movedAt > scrollIsOverAfter) {
        const { stutter } = scroll;
        scroll = null;
        scrolledBy = null;
        receiver?.invokeMethod('Scrolled', { by, part, lasted: movedAt - from, stutter });
        return;
    }
    scroll.stutter = Math.max(scroll.stutter, now - pictureAt);
    scroll.pictureAt = now;
    requestAnimationFrame(onScrollPicture);
}

function tellOfAFailure(error) {
    queueMicrotask(() => receiver?.invokeMethod(failedMethod, error?.name ?? ''));
}

const orientation = window.matchMedia('(orientation: landscape)');

const watched = () => [
    [document, kinds.click, onClick],
    [document, keyPress, onKey],
    [document, 'pointerdown', onPress],
    [document, 'dragreport', onDragReport],
    [document, typing, onInput],
    [document, 'focusout', () => queueMicrotask(endEdit)],
    [document, 'touchmove', () => { scrolledBy = kinds.touch; }],
    [document, kinds.wheel, () => { scrolledBy = kinds.wheel; }],
    [document, 'scroll', onScroll],
    [orientation, 'change', () => receiver.invokeMethod('Turned', orientation.matches)],
    [window, 'pagehide', () => { endEdit(); receiver.invokeMethod('Closing'); }],
    [window, failure, event => tellOfAFailure(event.error)],
    [window, 'unhandledrejection', event => tellOfAFailure(event.reason)],
];

export function watch(reportTo) {
    unwatch();
    receiver = reportTo;
    listeners = watched();
    listeners.forEach(([target, type, listener]) => target.addEventListener(type, listener, early));
    if (PerformanceObserver.supportedEntryTypes.includes(answerTimes)) {
        answers = new PerformanceObserver(list => noteAnswers(list.getEntries()));
        answers.observe({ type: answerTimes, durationThreshold: 16 });
    }
}

export function unwatch() {
    listeners?.forEach(([target, type, listener]) => target.removeEventListener(type, listener, early));
    answers?.disconnect();
    receiver = listeners = answers = edit = scrolledBy = null;
}

export function nextPicture() {
    return new Promise(resolve => {
        if (document.hidden) {
            resolve();
            return;
        }
        requestAnimationFrame(() => {
            const channel = new MessageChannel();
            channel.port1.onmessage = () => {
                channel.port1.close();
                resolve();
            };
            channel.port2.postMessage(null);
        });
    });
}

export const facts = () => ({
    agent: navigator.userAgent,
    touchPoints: navigator.maxTouchPoints,
    shortSide: Math.min(screen.width, screen.height),
});

export function memory() {
    return globalThis.getDotnetRuntime(0).localHeapViewU8().length;
}
