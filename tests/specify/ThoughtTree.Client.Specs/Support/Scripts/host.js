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

function openTheStoredAppLog() {
    return new Promise(resolve => {
        const request = indexedDB.open('app-log');
        request.onupgradeneeded = () => request.transaction.abort();
        request.onerror = () => resolve(null);
        request.onsuccess = () => resolve(request.result);
    });
}

async function inTheStoredAppLog(mode, ask) {
    const database = await openTheStoredAppLog();
    if (database === null) {
        return undefined;
    }

    const transaction = database.transaction(logStore, mode);
    const asked = ask(transaction.objectStore(logStore));
    database.close();
    return await new Promise((resolve, reject) => {
        transaction.oncomplete = () => resolve(asked.result);
        transaction.onabort = () => reject(transaction.error);
    });
}

async function appLogIsStored() {
    return await inTheStoredAppLog('readonly', store => store.count()) > 0;
}

async function startAgainWith(state) {
    sessionStorage.setItem(keptStateKey, JSON.stringify(state));
    window.scrollTo(0, 0);
    await inTheStoredAppLog('readwrite', store => store.clear());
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
