const keyboardThreshold = 120;
const settleTime = 350;
const none = 'none';
const onScreen = 'onScreen';
const hardware = 'hardware';
const now = 'now';
const settled = 'settled';
const touchFirst = window.matchMedia('(pointer: coarse)');
const leftMethod = 'Left';
const returnedMethod = 'Returned';
const keyboardMethod = 'KeyboardChanged';
const textFields = ['TEXTAREA', 'INPUT'];
const fullHeights = new Map();
const viewport = window.visualViewport;
let receiver = null;
let listening = false;
let typedIn = null;
let keyboardUp = false;
let typedInWhenHidden = null;
let reported = none;
let pressing = false;
let lookWaits = false;

const orientation = () => (screen.orientation ? screen.orientation.type : String(window.innerWidth > window.innerHeight));
const viewportHeight = () => (viewport ? viewport.height : window.innerHeight);
const takesTyping = element => element !== null && (element.isContentEditable || textFields.includes(element.tagName));

function lookAtTheKeyboard(moment) {
    if (document.hidden) {
        return;
    }
    const key = orientation();
    const full = Math.max(fullHeights.get(key) ?? 0, viewportHeight());
    fullHeights.set(key, full);
    const active = document.activeElement;
    typedIn = takesTyping(active) ? active : null;
    keyboardUp = typedIn !== null && full - viewportHeight() > keyboardThreshold;
    showKeyboard(keyboardInUse(), moment);
}

function keyboardInUse() {
    if (keyboardUp) {
        return onScreen;
    }
    return typedIn !== null && touchFirst.matches ? hardware : none;
}

function showKeyboard(keyboard, moment) {
    const shown = keyboard === onScreen || moment === settled ? keyboard : keptHardware();
    if (receiver !== null && shown !== reported) {
        reported = shown;
        receiver.invokeMethodAsync(keyboardMethod, shown);
    }
}

function keptHardware() {
    return reported === hardware ? hardware : none;
}

const lookNow = () => lookAtTheKeyboard(now);
const lookOnceSettled = () => setTimeout(lookUnlessPressing, settleTime);

function lookUnlessPressing() {
    if (pressing) {
        lookWaits = true;
    } else {
        lookAtTheKeyboard(settled);
    }
}

function press() {
    pressing = true;
}

function letGo() {
    pressing = false;
    if (lookWaits) {
        lookWaits = false;
        lookOnceSettled();
    }
}

async function keyboardUsable() {
    const field = typedInWhenHidden;
    typedInWhenHidden = null;
    if (field === null || !field.isConnected) {
        return true;
    }
    field.focus();
    await new Promise(resolve => setTimeout(resolve, settleTime));
    lookNow();
    return keyboardUp;
}

async function onVisibilityChange() {
    if (document.hidden) {
        typedInWhenHidden = keyboardUp ? typedIn : null;
        await receiver?.invokeMethodAsync(leftMethod);
    } else {
        const usable = await keyboardUsable();
        await receiver?.invokeMethodAsync(returnedMethod, usable);
    }
}

export function watch(reportTo) {
    receiver = reportTo;
    if (!listening) {
        listening = true;
        (viewport ?? window).addEventListener('resize', lookNow);
        document.addEventListener('focusin', () => { lookNow(); lookOnceSettled(); });
        document.addEventListener('focusout', lookOnceSettled);
        document.addEventListener('visibilitychange', onVisibilityChange);
        document.addEventListener('pointerdown', press, true);
        document.addEventListener('pointerup', letGo, true);
        document.addEventListener('pointercancel', letGo, true);
        lookNow();
    }
}

export function unwatch() {
    receiver = null;
}
