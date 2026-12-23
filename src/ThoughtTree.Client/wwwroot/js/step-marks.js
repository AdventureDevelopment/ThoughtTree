const listeners = [];

export const markName = step => `step.${step}`;

export function onStep(listener) {
    listeners.push(listener);
}

export function set(step, figures = {}) {
    const startTime = globalThis.event?.timeStamp ?? performance.now();
    performance.clearMarks(markName(step));
    performance.mark(markName(step), { startTime });
    listeners.forEach(listener => listener(step, figures, startTime));
}
