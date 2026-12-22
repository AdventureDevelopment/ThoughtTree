function itemOf(ids, element) {
    return element.closest(byTestId(ids.item));
}

function parentItemOf(ids, element) {
    return itemOf(ids, itemOf(ids, element).parentElement);
}

function shownLines(ids) {
    return testElements(ids.item).map(item => {
        let depth = 0;
        for (let outer = parentItemOf(ids, item); outer; outer = parentItemOf(ids, outer)) {
            depth++;
        }
        const title = [...item.querySelectorAll(byTestId(ids.title))].find(found => itemOf(ids, found) === item);
        return { depth, title: titleOf(title), isEdited: title.tagName === 'TEXTAREA' };
    });
}

function editedLine(ids) {
    const field = document.querySelector(`textarea${byTestId(ids.title)}`);
    const fieldStyle = getComputedStyle(field);
    return {
        lineBackground: getComputedStyle(field.closest(byTestId(ids.node))).backgroundColor,
        outlineBackground: getComputedStyle(testElement(ids.outline)).backgroundColor,
        fieldBackground: fieldStyle.backgroundColor,
        fieldBorder: fieldStyle.borderTopStyle,
        fieldOutline: fieldStyle.outlineStyle,
        caret: fieldStyle.caretColor,
        accent: colourOf('var(--accent)'),
    };
}

function lineOfTitle({ ids, title }) {
    return readNodeOfTitle(ids, title, line => {
        const outline = testElement(ids.outline);
        const lineBox = line.getBoundingClientRect();
        return {
            start: lineBox.left - outline.getBoundingClientRect().left,
            width: lineBox.width,
            outlineWidth: outline.clientWidth,
            lineBackground: getComputedStyle(line).backgroundColor,
            outlineBackground: getComputedStyle(outline).backgroundColor,
            divider: getComputedStyle(line).borderBottomStyle,
        };
    });
}

function markedAsSelected(ids) {
    const titleOfNode = node => titleOf(node.querySelector(byTestId(ids.title)));
    return {
        selected: [...document.querySelectorAll(`${byTestId(ids.item)}[aria-selected="true"]`)]
            .map(item => titleOfNode(item.querySelector(byTestId(ids.node)))),
        tinted: testElements(ids.node)
            .filter(node => getComputedStyle(node).backgroundColor !== ids.transparent)
            .map(titleOfNode),
    };
}

function marksOfLine({ ids, title }) {
    return readNodeOfTitle(ids, title, line => {
        const style = getComputedStyle(line);
        return [style.outlineStyle, style.borderTopStyle, style.borderInlineStartStyle, style.borderInlineEndStyle];
    });
}

function linesOfTitle({ ids, title }) {
    return readTitleOf(ids, title, found => {
        const style = getComputedStyle(found);
        const textHeight = found.clientHeight - parseFloat(style.paddingTop) - parseFloat(style.paddingBottom);
        return Math.round(textHeight / parseFloat(style.lineHeight));
    });
}

function linesOf(element) {
    const style = getComputedStyle(element);
    return {
        lines: Math.round(element.clientHeight / parseFloat(style.lineHeight)),
        isCutWithEllipsis: style.textOverflow === 'ellipsis' && element.scrollWidth > element.clientWidth + pageSettings.subPixel,
    };
}

function partsOfNodeWithNote(node, ids) {
    const box = selector => node.querySelector(selector).getBoundingClientRect();
    const mark = box(`${byTestId(ids.dot)}, ${byTestId(ids.arrow)}`);
    const title = box(byTestId(ids.title));
    const note = box(byTestId(ids.note));
    const subPixel = pageSettings.subPixel;
    return {
        isTitleBesideMark: title.left >= mark.right - subPixel && title.top < mark.bottom,
        isNoteUnderTitle: note.top >= title.bottom - subPixel,
    };
}

function titlesWithLineBreak(ids) {
    return testElements(ids.title)
        .map(titleOf)
        .filter(title => /[\r\n]/.test(title));
}

function clippedTitles(ids) {
    return testElements(ids.title)
        .filter(title => title.scrollHeight > title.clientHeight + pageSettings.subPixel)
        .map(titleOf);
}

function titlesDirectlyUnder({ ids, title }) {
    return readTitleOf(ids, title, found => {
        const item = itemOf(ids, found);
        return [...item.querySelectorAll(byTestId(ids.title))]
            .filter(child => parentItemOf(ids, child) === item)
            .map(titleOf);
    });
}

function insideCountPlace({ ids, count, menuButton, title }) {
    const node = nodeOfTitle(ids, title);
    const titleBox = titleElementOf(ids, title).getBoundingClientRect();
    const countBox = node.querySelector(byTestId(count)).getBoundingClientRect();
    const menu = node.querySelector(byTestId(menuButton));
    const rowEnd = menu ? menu.getBoundingClientRect().left : node.getBoundingClientRect().right;
    return { titleEnd: titleBox.right, countStart: countBox.left, countEnd: countBox.right, rowEnd };
}

function childMarkUnderParentTitle({ ids, mark, parent, child }) {
    const textStart = textStartOf(titleElementOf(ids, parent));
    const childMark = nodeOfTitle(ids, child).querySelector(byTestId(mark)).getBoundingClientRect();
    return { textStart, markStart: childMark.left };
}

function partAndFirstLine({ ids, part, title }) {
    const titleElement = titleElementOf(ids, title);
    const style = getComputedStyle(titleElement);
    const titleTop = titleElement.getBoundingClientRect().top + parseFloat(style.paddingTop);
    const partBox = nodeOfTitle(ids, title).querySelector(byTestId(part)).getBoundingClientRect();
    return { partMiddle: partBox.top + partBox.height / 2, firstLineMiddle: titleTop + parseFloat(style.lineHeight) / 2 };
}

function markColumn(node) {
    const column = pixelsOf('var(--mark-column)');
    const mark = node.firstElementChild.getBoundingClientRect();
    return { column, width: mark.width, height: mark.height, rowHeight: node.clientHeight };
}

function markColours(mark) {
    return { fill: getComputedStyle(mark).fill, leaf: colourOf('var(--mark-leaf)') };
}
