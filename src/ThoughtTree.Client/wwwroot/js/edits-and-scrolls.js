import { elementOf, partOf, textFields } from './page-parts.js';

const byKey = 'key';
const byTouch = 'touch';
const byWheel = 'wheel';
const wheelEvent = 'wheel';
const keyDownEvent = 'keydown';
const inputEvent = 'input';
const typingEvents = [keyDownEvent, 'beforeinput', inputEvent];
const eventTimings = 'event';
const shortestTiming = 16;
const scrollIsOverAfter = 150;
const onScreenKeyboard = '[data-keyboard="on-screen"]';
const early = { capture: true, passive: true };

let watch = null;

class Watch {
    constructor(report) {
        this.report = report;
        this.edit = null;
        this.scroll = null;
        this.scrolledBy = null;
        this.listeners = [
            ['pointerdown', () => { this.scrolledBy = null; }],
            [keyDownEvent, () => { this.scrolledBy = null; }],
            ['touchmove', () => { this.scrolledBy = byTouch; }],
            [wheelEvent, () => { this.scrolledBy = byWheel; }],
            ['scroll', event => this.onScroll(event)],
            [inputEvent, event => this.onInput(event)],
            ['focusout', () => queueMicrotask(() => this.endEdit())],
        ];
        this.listeners.forEach(([type, listener]) => document.addEventListener(type, listener, early));
        if (PerformanceObserver.supportedEntryTypes.includes(eventTimings)) {
            this.timings = new PerformanceObserver(list => this.noteTimings(list.getEntries()));
            this.timings.observe({ type: eventTimings, durationThreshold: shortestTiming });
        }
    }

    stop() {
        this.listeners.forEach(([type, listener]) => document.removeEventListener(type, listener, early));
        this.timings?.disconnect();
        this.edit = this.scroll = null;
    }

    onInput(event) {
        const element = elementOf(event);
        if (this.edit === null && element.closest(textFields) !== null) {
            const by = document.querySelector(onScreenKeyboard) === null ? byKey : byTouch;
            this.edit = { by, part: partOf(element), from: event.timeStamp, slowest: null };
        }
    }

    noteTimings(entries) {
        for (const { name, duration } of entries) {
            if (this.edit !== null && typingEvents.includes(name)) {
                this.edit.slowest = Math.max(this.edit.slowest ?? 0, duration);
            }
        }
    }

    endEdit() {
        if (this.edit !== null) {
            this.noteTimings(this.timings?.takeRecords() ?? []);
            const { by, part, from, slowest } = this.edit;
            this.edit = null;
            this.report('Edited', by, part, performance.now() - from, slowest);
        }
    }

    onScroll(event) {
        const now = performance.now();
        if (this.scroll !== null) {
            this.scroll.movedAt = now;
        } else if (this.scrolledBy !== null) {
            this.scroll = { by: this.scrolledBy, part: partOf(elementOf(event)), from: now, movedAt: now, pictureAt: now, stutter: 0 };
            requestAnimationFrame(() => this.onScrollPicture());
        }
    }

    onScrollPicture() {
        if (this.scroll === null) {
            return;
        }
        const now = performance.now();
        const { by, part, from, movedAt, pictureAt, stutter } = this.scroll;
        if (now - movedAt > scrollIsOverAfter) {
            this.scroll = this.scrolledBy = null;
            this.report('Scrolled', by, part, movedAt - from, stutter);
            return;
        }
        this.scroll.stutter = Math.max(stutter, now - pictureAt);
        this.scroll.pictureAt = now;
        requestAnimationFrame(() => this.onScrollPicture());
    }
}

export function watchEditsAndScrolls(report) {
    stopWatchingEditsAndScrolls();
    watch = new Watch(report);
}

export function endTheEdit() {
    watch?.endEdit();
}

export function stopWatchingEditsAndScrolls() {
    watch?.stop();
    watch = null;
}
