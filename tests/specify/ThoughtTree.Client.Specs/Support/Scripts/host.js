window.specHost = {
    hooks: null,
    loadedState() {
        return window.specHostState;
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

async function advanceTime(seconds) {
    await window.specHost.hooks.invokeMethodAsync('AdvanceTime', seconds);
}

async function timeNow() {
    return await window.specHost.hooks.invokeMethodAsync('Now');
}
