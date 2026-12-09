function iconSelector(iconId) {
    return `svg${byTestId(iconId)}`;
}

function buttonBoxOf(element) {
    return element.closest('button').getBoundingClientRect();
}

function largeSymbolSize() {
    return pixelsOf('var(--text-size-symbol-large)');
}

function slotsOfBar(bar) {
    return [...testElement(bar).children].map(slot => {
        const shownText = [...slot.childNodes]
            .filter(part => part.nodeType === Node.TEXT_NODE || (part.nodeType === Node.ELEMENT_NODE && part.getAttribute('aria-hidden') !== 'true'))
            .map(part => part.textContent)
            .join('')
            .trim();
        const box = slot.getBoundingClientRect();
        return {
            reservedFor: slot.dataset.reservedFor ?? null,
            label: slot.getAttribute('aria-label') ?? shownText,
            isButton: slot.tagName === 'BUTTON',
            width: box.width,
            height: box.height,
        };
    });
}

function endButtonOfBar(bar) {
    const shown = testElement(bar);
    const endButton = shown.lastElementChild;
    const button = endButton.getBoundingClientRect();
    const box = shown.getBoundingClientRect();
    const style = getComputedStyle(shown);
    const paddingEnd = parseFloat(style.paddingInlineEnd);
    return {
        gap: style.direction === 'rtl' ? button.left - (box.left + paddingEnd) : box.right - paddingEnd - button.right,
        isWhole: [...endButton.children].every(part => isInside(part.getBoundingClientRect(), button)),
    };
}

function sidewaysOverflow(bar) {
    const shown = testElement(bar);
    const root = document.documentElement;
    return {
        page: Math.max(0, root.scrollWidth - root.clientWidth),
        bar: Math.max(0, shown.scrollWidth - shown.clientWidth),
    };
}

function heightOfBar({ bar, touchTarget }) {
    return {
        shown: testElement(bar).getBoundingClientRect().height,
        touchTargetWithDivider: pixelsOf(`calc(var(${touchTarget}) + var(--divider-width))`),
    };
}

function iconOfEndButton({ bar, iconId }) {
    const icon = testElement(bar).lastElementChild.querySelector(byTestId(iconId));
    const box = icon.getBoundingClientRect();
    const drawing = icon.viewBox?.baseVal;
    return {
        size: Math.min(box.width, box.height),
        tokenSize: largeSymbolSize(),
        stroke: drawing ? parseFloat(getComputedStyle(icon).strokeWidth) * box.width / drawing.width : 0,
        isInside: isInside(box, buttonBoxOf(icon)),
    };
}

function iconsOfBar({ bar, iconId }) {
    return [...document.querySelectorAll(`${byTestId(bar)} button`)].map(button => {
        const symbol = button.querySelector(iconSelector(iconId));
        if (!symbol) {
            return { isIcon: false, width: 0, height: 0, stroke: 0, middle: 0, tokenSize: 0, tokenStroke: 0 };
        }
        const box = symbol.getBoundingClientRect();
        const scale = box.width / symbol.viewBox.baseVal.width;
        return {
            isIcon: true,
            width: box.width,
            height: box.height,
            stroke: parseFloat(getComputedStyle(symbol).strokeWidth) * scale,
            middle: box.top + box.height / 2,
            tokenSize: largeSymbolSize(),
            tokenStroke: parseFloat(getComputedStyle(document.documentElement).getPropertyValue('--icon-stroke-width')) * scale,
        };
    });
}

function iconColoursOfBar({ bar, part, iconId, colourToken }) {
    const shown = testElement(bar);
    const drawn = testElement(part);
    const channels = colour => colour.match(/[\d.]+/g).slice(0, 3).map(Number);
    return {
        token: channels(colourOf(`var(${colourToken})`)),
        bar: channels(getComputedStyle(shown).backgroundColor),
        icons: [...drawn.querySelectorAll(iconSelector(iconId))].map(symbol => channels(getComputedStyle(symbol).stroke)),
    };
}

function labelInItsBar({ labelId, bars }) {
    const label = testElement(labelId);
    const text = document.createRange();
    text.selectNodeContents(label);
    const lineTops = new Set([...text.getClientRects()].map(line => Math.round(line.top)));
    const shown = text.getBoundingClientRect();
    const bar = label.closest(bars.map(byTestId).join(','));
    return {
        lines: lineTops.size,
        isWhole: isInside(shown, buttonBoxOf(label))
            && isInside(shown, bar.getBoundingClientRect()),
    };
}
