const holdTime = 500;
const holdTolerance = 8;
const restTime = 600;
const vibrationTime = 15;
const edgeSize = 48;
const edgeStep = 6;
const clickAfterDropTime = 400;
const reportEvent = 'dragreport';
const clickEvent = 'click';
const pressEvent = 'pointerdown';
const fingerMoveEvent = 'touchmove';
const mousePointer = 'mouse';
const scrollProperty = 'overflow-y';
const scrollLock = 'hidden';
const rowSelector = '[data-key]';
const ignoredTargets = 'button, textarea, input';
const ghostClass = 'drag-ghost';
const draggingClass = 'dragging';
const listening = { capture: true, passive: false };
const liftMethod = 'Lift';
const escapeKey = 'Escape';
const thirds = {
    top: 'top',
    middle: 'middle',
    bottom: 'bottom',
};
const reports = {
    top: 'HoverTop',
    middle: 'HoverMiddle',
    bottom: 'HoverBottom',
    outside: 'HoverOutside',
    rest: 'Rest',
    drop: 'Drop',
    cancel: 'Cancel',
};
const hoverReports = {
    [thirds.top]: reports.top,
    [thirds.middle]: reports.middle,
    [thirds.bottom]: reports.bottom,
};

export function attach(outline, lifting) {
    let gesture = null;
    outline.addEventListener(pressEvent, start => {
        const row = start.target.closest(rowSelector);
        if (start.isPrimary && start.button === 0 && row && outline.contains(row) && !start.target.closest(ignoredTargets)) {
            gesture = new Gesture(outline, lifting, row, start);
        }
    });
    outline.addEventListener(fingerMoveEvent, event => gesture?.holdStill(event), listening);
}

class Gesture {
    constructor(outline, lifting, row, start) {
        this.outline = outline;
        this.lifting = lifting;
        this.key = row.dataset.key;
        this.pointer = start.pointerId;
        this.byTouch = start.pointerType !== mousePointer;
        this.startX = start.clientX;
        this.startY = start.clientY;
        this.x = start.clientX;
        this.y = start.clientY;
        this.offsetY = 0;
        this.hovered = null;
        this.ghost = null;
        this.restTimer = 0;
        this.scrolling = 0;
        this.stopped = false;
        this.listeners = {
            pointermove: event => this.ofThisPointer(event) && this.move(event),
            pointerup: event => this.ofThisPointer(event) && this.release(),
            pointercancel: event => this.ofThisPointer(event) && this.end(reports.cancel),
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
        const lifted = await this.lifting.invokeMethodAsync(liftMethod, this.key);
        if (!lifted) {
            this.stop();
            return;
        }
        if (this.stopped) {
            this.report(reports.cancel);
            return;
        }
        const row = this.outline.querySelector(`[data-key="${CSS.escape(this.key)}"]`);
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
            document.documentElement.classList.add(draggingClass);
        }
    }

    unlockNativeScrolling() {
        this.outline.style.removeProperty(scrollProperty);
        document.documentElement.classList.remove(draggingClass);
    }

    press(event) {
        if (this.isLifted && event.key === escapeKey) {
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
        this.stopped = true;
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
        this.report(hoverReports[over.third], over.key);
        if (over.third === thirds.middle) {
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

function thirdOf(row, y) {
    const box = row.getBoundingClientRect();
    const third = box.height / 3;
    return y < box.top + third ? thirds.top : y > box.bottom - third ? thirds.bottom : thirds.middle;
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
