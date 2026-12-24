const keptStateKey = 'specHostState';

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

async function startAgainWith(state) {
    sessionStorage.setItem(keptStateKey, JSON.stringify(state));
    window.scrollTo(0, 0);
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
