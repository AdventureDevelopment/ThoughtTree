import { markName, onStep } from './step-marks.js';

const keyStart = 'step-log-';
const mostTaps = 5;
const scrollIsOverAfter = 300;
const heartbeat = 16;

const features = new Map();
const listeners = [];
const enteredAt = new Map();

export const runs = loadRuns();
export const storage = { fails: false };

let run = null;
let pictureAt = 0;
let turnAt = 0;
let watching = false;
let pressedAt = null;
let scrollMeant = false;
let scroll = null;

export const currentRun = () => run;
export const featureOf = told => features.get(told.feature);
export const wantedTaps = told => mostTaps - told.taps.length;

export function describe(name, feature) {
    features.set(name, feature);
}

export function onChange(listener) {
    listeners.push(listener);
}

export function keep(figures) {
    Object.assign(run.figures, figures);
    changed(run);
}

export function clear() {
    runs.forEach(forget);
    runs.length = 0;
    run = null;
    tellTheListeners();
}

export function end(outcome) {
    run.outcome = outcome;
    run.memoryBytes.wasmAfter = wasmBytes();
    run.memoryBytes.scriptAfter = performance.memory?.usedJSHeapSize ?? null;
    changed(run);
}

function charged(work) {
    return (...values) => {
        const from = performance.now();
        const measured = run;
        try {
            return work(...values);
        } finally {
            if (measured) {
                measured.logCostMs += performance.now() - from;
            }
        }
    };
}

export function afterThePicture(work) {
    requestAnimationFrame(() => {
        const channel = new MessageChannel();
        channel.port1.onmessage = () => {
            channel.port1.close();
            work(performance.now());
        };
        channel.port2.postMessage(null);
    });
}

function loadRuns() {
    try {
        return Object.keys(localStorage)
            .filter(key => key.startsWith(keyStart))
            .map(key => JSON.parse(localStorage.getItem(key)))
            .sort((one, other) => one.number - other.number)
            .map(old => old.outcome ? old : { ...old, outcome: 'app-ended', endedDuring: old.step });
    } catch {
        return [];
    }
}

function save(saved) {
    try {
        localStorage.setItem(keyStart + saved.number, JSON.stringify(saved));
    } catch {
        storage.fails = true;
    }
}

function forget(old) {
    try {
        localStorage.removeItem(keyStart + old.number);
    } catch {
        storage.fails = true;
    }
}

const tellTheListeners = () => listeners.forEach(listener => listener());

function changed(saved) {
    save(saved);
    tellTheListeners();
}

function wasmBytes() {
    try {
        return globalThis.getDotnetRuntime(0).localHeapViewU8().length;
    } catch {
        return null;
    }
}

function begin(name, feature) {
    if (run && !run.outcome) {
        end(feature.endingWhenLeft);
    } else if (run) {
        save(run);
    }

    enteredAt.clear();
    scroll = null;
    scrollMeant = false;
    run = {
        feature: name,
        number: (runs.at(-1)?.number ?? 0) + 1,
        step: null,
        outcome: null,
        wasInBackground: false,
        durationsMs: {},
        longestFreezeMs: {},
        longestWithoutPictureMs: 0,
        tapsMs: [],
        taps: [],
        scrollGapMs: null,
        memoryBytes: { wasmBefore: wasmBytes(), wasmAfter: null, scriptAfter: null },
        logCostMs: 0,
        figures: feature.figuresAtTheStart(),
    };
    runs.push(run);
}

onStep(charged((mark, figures, at) => {
    const [name, step] = mark.split('.');
    const feature = features.get(name);
    if (!feature) {
        return;
    }

    if (step === feature.firstStep) {
        begin(name, feature);
    }

    if (run?.feature !== name || run.outcome) {
        return;
    }

    if (step === feature.stepOfNoInterest) {
        forget(runs.pop());
        run = null;
        tellTheListeners();
        return;
    }

    Object.assign(run.figures, figures);
    if (!feature.stepsReachedWithThePicture.includes(step)) {
        enter(feature, step, at);
        return;
    }

    const { number, step: stepBefore } = run;
    afterThePicture(charged(now => {
        if (run?.number === number && run.step === stepBefore && !run.outcome) {
            enter(feature, step, now);
        }
    }));
}));

const isWork = () => run !== null && !run.outcome && featureOf(run).work.includes(run.step);

function enter(feature, step, at) {
    if (isWork()) {
        noteStandstill(at);
        run.durationsMs[run.step] = at - enteredAt.get(run.step);
        run.longestWithoutPictureMs = Math.max(run.longestWithoutPictureMs, at - pictureAt);
    }

    enteredAt.set(step, at);
    for (const [span, [from, to]] of Object.entries(feature.spans)) {
        if (to === step && enteredAt.has(from) && !(span in run.durationsMs)) {
            run.durationsMs[span] = performance.measure(markName(`${run.feature}.${span}`), { start: enteredAt.get(from), end: at }).duration;
        }
    }

    run.step = step;
    if (feature.endings.includes(step)) {
        end(step);
        return;
    }

    save(run);
    if (isWork()) {
        run.wasInBackground ||= document.hidden;
        watch();
    }
}

function watch() {
    pictureAt = turnAt = performance.now();
    if (!watching) {
        watching = true;
        requestAnimationFrame(onPicture);
        setTimeout(onTurn, heartbeat);
    }
}

function noteStandstill(now) {
    if (document.hidden) {
        run.wasInBackground = true;
        return;
    }

    run.longestFreezeMs[run.step] = Math.max(run.longestFreezeMs[run.step] ?? 0, now - Math.max(pictureAt, turnAt));
}

const onTurn = charged(() => {
    if (isWork()) {
        const now = performance.now();
        noteStandstill(now);
        turnAt = now;
    }

    if (watching) {
        setTimeout(onTurn, heartbeat);
    }
});

const onPicture = charged(() => {
    if (!isWork()) {
        watching = false;
        return;
    }

    const now = performance.now();
    noteStandstill(now);
    if (!document.hidden) {
        run.longestWithoutPictureMs = Math.max(run.longestWithoutPictureMs, now - pictureAt);
    }
    pictureAt = turnAt = now;
    requestAnimationFrame(onPicture);
});

document.addEventListener('visibilitychange', () => {
    if (isWork()) {
        run.wasInBackground = true;
    }
    pictureAt = turnAt = performance.now();
});

const isFollowed = event => run !== null && run.outcome === featureOf(run).endingToFollow && event.target.closest?.('#app');

document.addEventListener('pointerup', event => {
    pressedAt = event.timeStamp;
}, { capture: true, passive: true });

document.addEventListener('click', event => {
    const from = pressedAt;
    pressedAt = null;
    if (from === null || !isFollowed(event) || wantedTaps(run) === 0) {
        return;
    }

    const measured = run;
    const index = measured.taps.push('waiting') - 1;
    afterThePicture(now => {
        measured.taps[index] = 'measured';
        measured.tapsMs[index] = now - from;
        changed(measured);
    });
}, true);

function noteMeantScroll(event) {
    scrollMeant ||= isFollowed(event) && run.scrollGapMs === null;
}

document.addEventListener('touchmove', noteMeantScroll, { capture: true, passive: true });
document.addEventListener('wheel', noteMeantScroll, { capture: true, passive: true });

document.addEventListener('scroll', () => {
    const now = performance.now();
    if (scroll) {
        scroll.movedAt = now;
    } else if (scrollMeant) {
        scroll = { measured: run, movedAt: now, pictureAt: now, gap: 0 };
        requestAnimationFrame(onScrollPicture);
    }
}, { capture: true, passive: true });

function onScrollPicture() {
    const now = performance.now();
    if (scroll?.measured !== run) {
        scroll = null;
        return;
    }

    const gap = now - scroll.pictureAt;
    if (gap < scrollIsOverAfter && now - scroll.movedAt > scrollIsOverAfter) {
        run.scrollGapMs = scroll.gap;
        scroll = null;
        scrollMeant = false;
        changed(run);
        return;
    }

    scroll.gap = Math.max(scroll.gap, gap);
    scroll.pictureAt = now;
    requestAnimationFrame(onScrollPicture);
}

runs.forEach(save);
