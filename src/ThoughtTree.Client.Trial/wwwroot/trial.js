const shareOfTheWindowLeftByAKeyboard = 0.8;

export function moveKeyboardTo(id) {
    const element = document.getElementById(id);
    element?.focus();
    element?.setSelectionRange?.(element.value.length, element.value.length);
}

export function isKeyboardIn(id) {
    return document.getElementById(id)?.contains(document.activeElement) ?? false;
}

export function isKeyboardOpen() {
    return window.visualViewport.height < window.innerHeight * shareOfTheWindowLeftByAKeyboard;
}

export function askForKeyboard() {
    const isNeeded = document.activeElement instanceof HTMLTextAreaElement && window.matchMedia("(pointer: coarse)").matches;
    if (isNeeded) {
        navigator.virtualKeyboard?.show();
    }
    return isNeeded;
}

export function drawn() {
    return new Promise(resolve => requestAnimationFrame(() => setTimeout(() => resolve(true))));
}

export async function writeToClipboard(text) {
    try {
        await navigator.clipboard.writeText(text);
        return true;
    } catch {
        return false;
    }
}

export function watchPage(page) {
    let wasOpen = isKeyboardOpen();
    document.addEventListener("visibilitychange", () => page.invokeMethod(document.hidden ? "ReportHidden" : "ReportShown"));
    window.visualViewport.addEventListener("resize", () => {
        const isOpen = isKeyboardOpen();
        if (isOpen && !wasOpen) {
            page.invokeMethod("ReportKeyboardOpened");
        }
        wasOpen = isOpen;
    });
}
