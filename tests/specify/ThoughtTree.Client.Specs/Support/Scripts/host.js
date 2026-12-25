const keptStateKey = 'specHostState';
const logStore = 'log';

window.specHost = {
    hooks: null,
    loadedState() {
        const kept = sessionStorage.getItem(keptStateKey);
        return kept === null ? window.specHostState : JSON.parse(kept);
    },
    attach(hooks) {
        this.hooks = hooks;
    },
};

document.addEventListener('DOMContentLoaded', () => {
    pageSettings.stillTokens.forEach(token => document.documentElement.style.setProperty(token, '0s'));
});

async function afterNextFrame() {
    await DotNet.invokeMethodAsync(pageSettings.specHost, 'YieldToTheApp');
    await new Promise(resolve => requestAnimationFrame(resolve));
}

function forgetTheAppLog() {
    return new Promise((resolve, reject) => {
        const request = indexedDB.open('app-log');
        request.onerror = () => reject(request.error);
        request.onsuccess = () => {
            const database = request.result;
            if (database.objectStoreNames.length > 0) {
                const cleared = database.transaction(logStore, 'readwrite');
                cleared.objectStore(logStore).clear();
                cleared.oncomplete = resolve;
            } else {
                resolve();
            }
            database.close();
        };
    });
}

async function startAgainWith(state) {
    sessionStorage.setItem(keptStateKey, JSON.stringify(state));
    window.scrollTo(0, 0);
    await forgetTheAppLog();
    await window.specHost.hooks.invokeMethodAsync('StartAgainWith', state);
}

async function advanceTime(seconds) {
    await window.specHost.hooks.invokeMethodAsync('AdvanceTime', seconds);
}

async function letTimePassWithEachLook(seconds) {
    await window.specHost.hooks.invokeMethodAsync('LetTimePassWithEachLook', seconds);
}

async function timeNow() {
    return await window.specHost.hooks.invokeMethodAsync('Now');
}
