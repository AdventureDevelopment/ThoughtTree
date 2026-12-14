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
        const longPress = new MouseEvent('contextmenu', { bubbles: true, cancelable: true, clientX, clientY });
        document.elementFromPoint(clientX, clientY).dispatchEvent(longPress);
        return longPress.defaultPrevented;
    });
}

function pageClockNow() {
    return Math.floor(Date.now());
}
