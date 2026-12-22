const ContextMenuEvent = 'contextmenu';

function lookOfDragRow({ ids, title }) {
    return readNodeOfTitle(ids, title, node => {
        const accent = colourOf('var(--accent)');
        const showsLine = pseudo => {
            const style = getComputedStyle(node, pseudo);
            return style.content !== 'none' && style.backgroundColor === accent;
        };
        const style = getComputedStyle(node);
        const liftedOpacity = parseFloat(getComputedStyle(document.documentElement).getPropertyValue('--lifted-opacity'));
        return {
            isFaint: parseFloat(style.opacity) === liftedOpacity,
            showsLineAbove: showsLine('::before'),
            isFramed: style.outlineStyle === 'solid' && style.outlineColor === accent,
            showsLineBelow: showsLine('::after'),
        };
    });
}

function pointsOfRow({ ids, title }) {
    return readNodeOfTitle(ids, title, node => {
        const box = node.getBoundingClientRect();
        const x = box.left + box.width / 2;
        return {
            x,
            top: box.top + box.height / 6,
            middle: box.top + box.height / 2,
            bottom: box.bottom - box.height / 6,
        };
    });
}

function cancelsTheLongPress({ ids, title }) {
    return readNodeOfTitle(ids, title, node => {
        const box = node.getBoundingClientRect();
        const clientX = box.left + box.width / 2;
        const clientY = box.top + box.height / 2;
        const longPress = new MouseEvent(ContextMenuEvent, { bubbles: true, cancelable: true, clientX, clientY });
        document.elementFromPoint(clientX, clientY).dispatchEvent(longPress);
        return longPress.defaultPrevented;
    });
}

function pageClockNow() {
    return Math.floor(Date.now());
}

function watchTheDrag() {
    if (window.recentDragEvents) {
        return;
    }
    window.recentDragEvents = [];
    const note = entry => {
        window.recentDragEvents.push(`${Math.round(performance.now())} ms ${entry}`);
        if (window.recentDragEvents.length > 40) {
            window.recentDragEvents.shift();
        }
    };
    const described = target => target?.closest?.('[data-testid]')?.dataset.testid ?? target?.tagName ?? 'page';
    for (const type of ['pointerdown', 'pointerup', 'pointercancel', 'click', 'keydown', ContextMenuEvent, 'focusin']) {
        window.addEventListener(type, event => note(`${type} on ${described(event.target)}${event.key ? ` ${event.key}` : ''}`), true);
    }
    document.addEventListener('dragreport', event => note(`report ${event.detail.report} ${event.detail.key}`), true);
    const lifted = classes => (classes ?? '').split(' ').includes('lifted');
    new MutationObserver(changes => {
        for (const change of changes) {
            const row = change.target;
            if (row.dataset?.key && lifted(row.className) !== lifted(change.oldValue)) {
                note(`row ${row.dataset.key} ${lifted(row.className) ? 'lifted' : 'no longer lifted'}`);
            }
        }
    }).observe(document.body, { subtree: true, attributes: true, attributeFilter: ['class'], attributeOldValue: true });
}

function recentDragEvents() {
    return (window.recentDragEvents ?? []).join('\n');
}
