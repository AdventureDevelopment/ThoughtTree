const keyboardThreshold = 120;
const settleTime = 350;
const keyboardAttribute = 'data-on-screen-keyboard';
const hardwareAttribute = 'data-hardware-keyboard';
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

function lookAtTheKeyboard() {
    if (document.hidden) {
        return;
    }
    const key = orientation();
    const full = Math.max(fullHeights.get(key) ?? 0, viewportHeight());
    fullHeights.set(key, full);
    const active = document.activeElement;
    typedIn = takesTyping(active) ? active : null;
    keyboardUp = typedIn !== null && full - viewportHeight() > keyboardThreshold;
    document.documentElement.toggleAttribute(keyboardAttribute, keyboardUp);
    if (keyboardUp) {
        document.documentElement.removeAttribute(hardwareAttribute);
    }
}

function settleTheKeyboard() {
    lookAtTheKeyboard();
    document.documentElement.toggleAttribute(hardwareAttribute, touchFirst.matches && typedIn !== null && !keyboardUp);
}

async function keyboardUsable() {
    const field = typedInWhenHidden;
    typedInWhenHidden = null;
    if (field === null || !field.isConnected) {
        return true;
    }
    field.focus();
    await new Promise(resolve => setTimeout(resolve, settleTime));
    lookAtTheKeyboard();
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
        (viewport ?? window).addEventListener('resize', lookAtTheKeyboard);
        document.addEventListener('focusin', () => { lookAtTheKeyboard(); setTimeout(settleTheKeyboard, settleTime); });
        document.addEventListener('focusout', () => setTimeout(settleTheKeyboard, settleTime));
        document.addEventListener('visibilitychange', onVisibilityChange);
        lookAtTheKeyboard();
    }
}

export function unwatch() {
    receiver = null;
}
