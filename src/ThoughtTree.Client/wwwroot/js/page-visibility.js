const keyboardThreshold = 120;
const settleTime = 350;
const keyboardAttribute = 'data-on-screen-keyboard';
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
}

async function keyboardCameBack() {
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
        const cameBack = await keyboardCameBack();
        await receiver?.invokeMethodAsync(returnedMethod, cameBack);
    }
}

export function watch(reportTo) {
    receiver = reportTo;
    if (!listening) {
        listening = true;
        (viewport ?? window).addEventListener('resize', lookAtTheKeyboard);
        document.addEventListener('focusin', () => { lookAtTheKeyboard(); setTimeout(lookAtTheKeyboard, settleTime); });
        document.addEventListener('focusout', () => document.documentElement.removeAttribute(keyboardAttribute));
        document.addEventListener('visibilitychange', onVisibilityChange);
        lookAtTheKeyboard();
    }
}

export function unwatch() {
    receiver = null;
}
