const changedMethod = 'Changed';
let receiver = null;
let listening = false;

export function watch(reportTo) {
    receiver = reportTo;
    if (!listening) {
        listening = true;
        document.addEventListener('visibilitychange', () => receiver?.invokeMethodAsync(changedMethod, document.hidden));
    }
}

export function unwatch() {
    receiver = null;
}
