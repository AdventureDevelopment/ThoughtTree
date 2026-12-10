function byTestId(id) {
    return `[data-testid="${id}"]`;
}

function testElement(id) {
    return document.querySelector(byTestId(id));
}

function testElements(id) {
    return [...document.querySelectorAll(byTestId(id))];
}

function titleOf(element) {
    if (element.tagName === 'TEXTAREA') {
        return element.value;
    }
    return element.querySelector('.untitled') ? '' : element.textContent.trim();
}

function titleElementOf(ids, title) {
    return testElements(ids.title).find(element => titleOf(element) === title) ?? null;
}

function textStartOf(element) {
    return element.getBoundingClientRect().left + parseFloat(getComputedStyle(element).paddingInlineStart);
}

function nodeOfTitle(ids, title) {
    return titleElementOf(ids, title)?.closest(byTestId(ids.node)) ?? null;
}

function readTitleOf(ids, title, read) {
    const found = titleElementOf(ids, title);
    return found ? read(found) : null;
}

function readNodeOfTitle(ids, title, read) {
    const node = nodeOfTitle(ids, title);
    return node ? read(node) : null;
}

function colourOf(value) {
    const probe = document.createElement('span');
    probe.style.color = value;
    document.body.append(probe);
    const colour = getComputedStyle(probe).color;
    probe.remove();
    return colour;
}

function pixelsOf(size) {
    const probe = document.createElement('div');
    probe.style.inlineSize = size;
    document.body.append(probe);
    const pixels = probe.getBoundingClientRect().width;
    probe.remove();
    return pixels;
}

function isInside(part, whole) {
    const tolerance = pageSettings.subPixel;
    return part.top >= whole.top - tolerance && part.bottom <= whole.bottom + tolerance
        && part.left >= whole.left - tolerance && part.right <= whole.right + tolerance;
}
