const holdTime = 500;
const holdTolerance = 8;
const restTime = 600;
const vibrationTime = 15;
const edgeSize = 48;
const edgeStep = 6;
const framesUntilLifted = 10;
const clickAfterDropTime = 400;
const reportEvent = 'dragreport';
const clickEvent = 'click';
const pressEvent = 'pointerdown';
const mousePointer = 'mouse';
const scrollProperty = 'overflow-y';
const scrollLock = 'hidden';
const rowSelector = '[data-key]';
const ignoredTargets = 'button, textarea, input';
const liftedClass = 'lifted';
const ghostClass = 'drag-ghost';
const listening = { capture: true, passive: false };
const reports = {
    lift: 'Lift',
    top: 'HoverTop',
    middle: 'HoverMiddle',
    bottom: 'HoverBottom',
    outside: 'HoverOutside',
    rest: 'Rest',
    drop: 'Drop',
    cancel: 'Cancel',
};

export function attach(outline) {
    outline.addEventListener(pressEvent, start => {
        const row = start.target.closest(rowSelector);
        if (start.isPrimary && start.button === 0 && row && outline.contains(row) && !start.target.closest(ignoredTargets)) {
            new Gesture(outline, row, start);
        }
    });
}

class Gesture {
    constructor(outline, row, start) {
        this.outline = outline;
        this.key = row.dataset.key;
        this.pointer = start.pointerId;
        this.byTouch = start.pointerType !== mousePointer;
        this.startX = start.clientX;
        this.startY = start.clientY;
        this.x = start.clientX;
        this.y = start.clientY;
        this.hovered = null;
        this.ghost = null;
        this.restTimer = 0;
        this.scrolling = 0;
        this.listeners = {
            pointermove: event => this.ofThisPointer(event) && this.move(event),
            pointerup: event => this.ofThisPointer(event) && this.release(),
            pointercancel: event => this.ofThisPointer(event) && this.end(reports.cancel),
            touchmove: event => this.holdStill(event),
            contextmenu: event => this.leaveTheLongPressToTheBrowser(event),
            keydown: event => this.press(event),
        };
        for (const [type, listener] of Object.entries(this.listeners)) {
            window.addEventListener(type, listener, listening);
        }
        this.holdTimer = setTimeout(() => this.lift(), holdTime);
    }

    get isLifted() {
        return this.ghost !== null;
    }

    ofThisPointer(event) {
        return event.pointerId === this.pointer;
    }

    async lift() {
        this.report(reports.lift, this.key);
        const row = await liftedRow(this.outline, this.key);
        if (!row) {
            this.stop();
            return;
        }
        navigator.vibrate?.(vibrationTime);
        this.offsetY = this.startY - row.getBoundingClientRect().top;
        this.ghost = ghostOf(row);
        this.lockNativeScrolling();
        this.place();
        this.scrolling = requestAnimationFrame(() => this.scrollAtEdges());
    }

    move(event) {
        this.x = event.clientX;
        this.y = event.clientY;
        if (this.isLifted) {
            event.preventDefault();
            this.place();
            this.hover();
        } else if (Math.hypot(this.x - this.startX, this.y - this.startY) > holdTolerance) {
            this.stop();
        }
    }

    holdStill(event) {
        if (this.isLifted) {
            event.preventDefault();
        }
    }

    leaveTheLongPressToTheBrowser(event) {
        if (this.byTouch) {
            event.stopPropagation();
        }
    }

    lockNativeScrolling() {
        if (this.byTouch) {
            this.outline.style.setProperty(scrollProperty, scrollLock);
        }
    }

    unlockNativeScrolling() {
        this.outline.style.removeProperty(scrollProperty);
    }

    press(event) {
        if (this.isLifted && event.key === 'Escape') {
            event.preventDefault();
            this.end(reports.cancel);
        }
    }

    release() {
        if (this.isLifted) {
            this.end(reports.drop);
        } else {
            this.stop();
        }
    }

    end(report) {
        const wasLifted = this.isLifted;
        this.stop();
        if (wasLifted) {
            swallowNextClick();
            this.report(report);
        }
    }

    stop() {
        clearTimeout(this.holdTimer);
        clearTimeout(this.restTimer);
        cancelAnimationFrame(this.scrolling);
        this.ghost?.remove();
        this.ghost = null;
        this.unlockNativeScrolling();
        for (const [type, listener] of Object.entries(this.listeners)) {
            window.removeEventListener(type, listener, listening);
        }
    }

    place() {
        this.ghost.style.transform = `translateY(${this.y - this.offsetY}px)`;
    }

    hover() {
        const row = document.elementFromPoint(this.x, this.y)?.closest(rowSelector);
        const over = row && this.outline.contains(row) ? { key: row.dataset.key, third: thirdOf(row, this.y) } : null;
        if (over?.key === this.hovered?.key && over?.third === this.hovered?.third) {
            return;
        }
        this.hovered = over;
        clearTimeout(this.restTimer);
        if (!over) {
            this.report(reports.outside);
            return;
        }
        this.report(over.third, over.key);
        if (over.third === reports.middle) {
            this.restTimer = setTimeout(() => this.report(reports.rest, over.key), restTime);
        }
    }

    scrollAtEdges() {
        const box = this.outline.getBoundingClientRect();
        const step = this.y < box.top + edgeSize ? -edgeStep : this.y > box.bottom - edgeSize ? edgeStep : 0;
        if (step !== 0) {
            this.outline.scrollTop += step;
            this.hover();
        }
        this.scrolling = requestAnimationFrame(() => this.scrollAtEdges());
    }

    report(report, key) {
        this.outline.dispatchEvent(new CustomEvent(reportEvent, { bubbles: true, detail: { report, key: key ?? '' } }));
    }
}

async function liftedRow(outline, key) {
    for (let frame = 0; frame < framesUntilLifted; frame++) {
        const row = outline.querySelector(`[data-key="${CSS.escape(key)}"]`);
        if (row?.classList.contains(liftedClass)) {
            return row;
        }
        await new Promise(requestAnimationFrame);
    }
    return null;
}

function thirdOf(row, y) {
    const box = row.getBoundingClientRect();
    const third = box.height / 3;
    return y < box.top + third ? reports.top : y > box.bottom - third ? reports.bottom : reports.middle;
}

function ghostOf(row) {
    const box = row.getBoundingClientRect();
    const ghost = row.cloneNode(true);
    for (const marked of [ghost, ...ghost.querySelectorAll('[id], [data-testid], [data-key]')]) {
        marked.removeAttribute('id');
        marked.removeAttribute('data-testid');
        marked.removeAttribute('data-key');
    }
    ghost.classList.add(ghostClass);
    ghost.setAttribute('aria-hidden', 'true');
    ghost.style.left = `${box.left}px`;
    ghost.style.width = `${box.width}px`;
    ghost.style.paddingInlineStart = getComputedStyle(row).paddingInlineStart;
    document.body.append(ghost);
    return ghost;
}

function swallowNextClick() {
    const swallow = event => {
        event.stopPropagation();
        event.preventDefault();
    };
    const stopSwallowing = () => window.removeEventListener(clickEvent, swallow, { capture: true });
    window.addEventListener(clickEvent, swallow, { capture: true, once: true });
    window.addEventListener(pressEvent, stopSwallowing, { capture: true, once: true });
    setTimeout(stopSwallowing, clickAfterDropTime);
}
