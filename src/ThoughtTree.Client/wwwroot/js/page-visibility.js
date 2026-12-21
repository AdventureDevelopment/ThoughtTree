const keyboardThreshold = 120;
const settleTime = 350;
const keyboardAttribute = 'data-on-screen-keyboard';
const hardwareAttribute = 'data-hardware-keyboard';
const none = 'none';
const onScreen = 'onScreen';
const hardware = 'hardware';
const now = 'now';
const settled = 'settled';
const touchFirst = window.matchMedia('(pointer: coarse)');
const leftMethod = 'Left';
const returnedMethod = 'Returned';
const textFields = ['TEXTAREA', 'INPUT'];
const fullHeights = new Map();
const viewport = window.visualViewport;
let receiver = null;
let listening = false;
let typedIn = null;
let keyboardUp = false;
let typedInWhenHidden = null;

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
    const root = document.documentElement;
    root.toggleAttribute(keyboardAttribute, keyboard === onScreen);
    if (moment === settled || keyboard === onScreen) {
        root.toggleAttribute(hardwareAttribute, keyboard === hardware);
    }
}

const lookNow = () => lookAtTheKeyboard(now);
const lookOnceSettled = () => setTimeout(() => lookAtTheKeyboard(settled), settleTime);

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
        lookNow();
    }
}

export function unwatch() {
    receiver = null;
}
