import { elementOf, partOf, rowOf, textFields } from './page-parts.js';

const servedByTheBrowser = 'a, input, textarea, select, label, [contenteditable]';
const clickEvent = 'click';
const dropReport = 'Drop';
const editorTookTheFocus = 'Focused';
const between = '|';
const clickFollowsWithin = 500;
const early = { capture: true, passive: true };

let press = null;
let handled = null;
let entered = null;
let lastAsked = null;
let tellOfAnUnaskedTap = null;
let listeners = null;

const factsOf = (event, { part, row }) => ({
    event: event.type,
    pointer: event.pointerType ?? '',
    clicks: event.detail,
    part,
    row,
    waited: Math.max(0, performance.now() - event.timeStamp),
    repeated: event.repeat ?? false,
    tookEffect: false,
});

const plain = ({ event, pointer, clicks, part, row, waited, repeated }) => [event, pointer, clicks, part, row, waited, repeated].join(between);

const placeOf = element => ({ part: partOf(element), row: rowOf(element) });

function handle(facts, afterwards = () => {}) {
    handled = facts;
    setTimeout(() => {
        afterwards();
        if (handled === facts) {
            handled = null;
        }
    });
}

function onPress(event) {
    handled = lastAsked = null;
    press = factsOf(event, placeOf(elementOf(event)));
}

function onRelease() {
    const released = press;
    setTimeout(() => {
        if (press === released) {
            press = null;
        }
    }, clickFollowsWithin);
}

function onClick(event) {
    const element = elementOf(event);
    const pressed = press;
    const facts = factsOf(event, placeOf(element));
    press = null;
    handle(facts, () => {
        if (!facts.tookEffect && !pressed?.tookEffect && element.closest(servedByTheBrowser) === null) {
            tellOfAnUnaskedTap?.(plain(facts));
        }
    });
}

function onKeyOrPaste(event) {
    press = lastAsked = null;
    handle(factsOf(event, { part: partOf(elementOf(event)), row: '' }));
}

function onDragReport(event) {
    if (event.detail.report === dropReport) {
        handle(factsOf(event, press ?? placeOf(elementOf(event))));
        press = null;
    }
}

function onFocusIn(event) {
    entered = handled ?? press ?? lastAsked;
    if (entered !== null && elementOf(event).closest(textFields) !== null) {
        entered.tookEffect = true;
    }
}

function onNoteEdit(event) {
    if (event.detail.kind === editorTookTheFocus && handled === null && entered !== null) {
        handle(entered);
    }
    entered = null;
}

function forget() {
    press = handled = entered = lastAsked = null;
}

function forgetWithTheWindow(event) {
    if (event.target === window) {
        forget();
    }
}

const byTheUser = listener => event => {
    if (event.isTrusted) {
        listener(event);
    }
};

const listenersOfTheInput = () => [
    [document, 'pointerdown', byTheUser(onPress)],
    [document, 'pointerup', onRelease],
    [document, 'pointercancel', () => { press = null; }],
    [document, clickEvent, byTheUser(onClick)],
    [window, 'keydown', byTheUser(onKeyOrPaste)],
    [document, 'paste', byTheUser(onKeyOrPaste)],
    [document, 'dragreport', onDragReport],
    [document, 'focusin', onFocusIn],
    [document, 'noteedit', onNoteEdit],
    [document, 'visibilitychange', forget],
    [window, 'blur', forgetWithTheWindow],
    [window, 'pagehide', forget],
];

export function rememberTheInput() {
    if (listeners === null) {
        listeners = listenersOfTheInput();
        listeners.forEach(([target, type, listener]) => target.addEventListener(type, listener, early));
    }
}

export function forgetTheInput() {
    listeners?.forEach(([target, type, listener]) => target.removeEventListener(type, listener, early));
    listeners = tellOfAnUnaskedTap = null;
    forget();
}

export function forgetWhatHadItsEffect() {
    const unlessItHad = cause => cause?.tookEffect ? null : cause;
    handled = unlessItHad(handled);
    press = unlessItHad(press);
    entered = lastAsked = null;
}

export function tellOfUnaskedTaps(tell) {
    tellOfAnUnaskedTap = tell;
}

export function currentCause() {
    const cause = handled ?? press;
    if (cause === null) {
        return null;
    }
    cause.tookEffect = true;
    lastAsked = cause;
    return plain(cause);
}
