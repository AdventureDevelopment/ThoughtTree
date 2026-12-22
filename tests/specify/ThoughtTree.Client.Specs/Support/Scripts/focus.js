const WrittenNoteModule = './js/written-note.js';
const CodeMirrorSheet = 'css/codemirror.css';
const ListTags = ['UL', 'OL'];
const LinkTag = 'A';
const ButtonTag = 'button';
const AnyElement = '*';

function startsOfFocus({ title, note, branch, mark }) {
    const textStart = id => textStartOf(testElement(id));
    const firstMarkInBranch = document.querySelector(`${byTestId(branch)} ${byTestId(mark)}`).getBoundingClientRect();
    return { titleStart: textStart(title), noteStart: textStart(note), branchMarkStart: firstMarkInBranch.left };
}

async function noteText({ note }) {
    const writtenNote = await import(WrittenNoteModule);
    return writtenNote.textOf(testElement(note));
}

function writtenLines({ note }) {
    return [...testElement(note).querySelectorAll('.cm-line')].map(line => line.textContent);
}

function toolbarPlacement({ toolbar, column }) {
    const bar = testElement(toolbar).getBoundingClientRect();
    const content = testElement(column).getBoundingClientRect();
    const tops = new Set([...testElement(toolbar).querySelectorAll(ButtonTag)]
        .filter(button => button.getClientRects().length > 0)
        .map(button => Math.round(button.getBoundingClientRect().top)));
    return {
        rowsOfButtons: tops.size,
        toolbarWidth: bar.width,
        columnWidth: content.width,
        toolbarCentre: bar.left + bar.width / 2,
        columnCentre: content.left + content.width / 2,
    };
}

function focusColumn({ page, content, branch, toolbar, capture }) {
    const sidesOf = element => {
        if (element === null) {
            return null;
        }
        const box = element.getBoundingClientRect();
        const style = getComputedStyle(element);
        return {
            left: box.left,
            right: box.right,
            borderWidths: [parseFloat(style.borderInlineStartWidth), parseFloat(style.borderInlineEndWidth)],
            borderColours: [style.borderInlineStartColor, style.borderInlineEndColor],
        };
    };
    return {
        page: sidesOf(testElement(page)),
        content: sidesOf(testElement(content)),
        branch: sidesOf(testElement(branch)),
        toolbar: sidesOf(testElement(toolbar)),
        capture: sidesOf(testElement(capture)),
        dividerWidth: parseFloat(getComputedStyle(document.documentElement).getPropertyValue('--divider-width')),
        dividerColour: colourOf('var(--divider-strong)'),
    };
}

function buttonsUnderCaptureButton({ capture, toolbar }) {
    const button = testElement(capture).getBoundingClientRect();
    const overlaps = rect => rect.left < button.right && button.left < rect.right && rect.top < button.bottom && button.top < rect.bottom;
    return [...testElement(toolbar).querySelectorAll(ButtonTag)]
        .filter(tool => tool.getClientRects().length > 0 && overlaps(tool.getBoundingClientRect()))
        .map(tool => tool.getAttribute('aria-label') ?? tool.textContent);
}

function pastTheKeyboardSettleTime({ milliseconds }) {
    return new Promise(resolve => setTimeout(resolve, milliseconds));
}

function onScreenKeyboardPlaced({ screen, attribute, onScreen }) {
    const writesTheNote = document.activeElement?.closest('[data-note-field]') != null;
    return !writesTheNote || testElement(screen).getAttribute(attribute) === onScreen;
}

function readerTakesTouchOn({ reader, text }) {
    const read = [...testElement(reader).querySelectorAll(AnyElement)].find(element => element.textContent === text);
    const box = read.getBoundingClientRect();
    const touched = document.elementFromPoint(box.left + box.width / 2, box.top + box.height / 2);
    return testElement(reader).contains(touched);
}

function readNoteStructure({ reader }) {
    const read = [];
    const visit = element => {
        if (/^H[1-6]$/.test(element.tagName)) {
            read.push(`heading ${element.tagName[1]}: ${element.textContent}`);
        } else if (ListTags.includes(element.tagName)) {
            read.push(`list of ${[...element.children].filter(child => child.tagName === 'LI').length}`);
        } else if (element.tagName === LinkTag) {
            read.push(`link: ${element.textContent}`);
        }
        [...element.children].forEach(visit);
    };
    [...testElement(reader).children].forEach(visit);
    return read;
}

function recordPolicyViolations() {
    window.policyViolations = [];
    document.addEventListener('securitypolicyviolation', event => window.policyViolations.push(`${event.violatedDirective} ${event.blockedURI}`));
}

async function pageStyles() {
    const roots = [document];
    document.querySelectorAll(AnyElement).forEach(element => element.shadowRoot && roots.push(element.shadowRoot));
    const listedSheets = ['css/tokens.css', CodeMirrorSheet, 'css/app.css'].map(path => new URL(path, document.baseURI).href);
    const recorded = globalThis[Symbol.for('static-style-mod')] ?? [];
    const sheet = await (await fetch(new URL(CodeMirrorSheet, document.baseURI))).text();
    const sheetRules = new Set(sheet.split('\n'));
    return {
        violations: window.policyViolations ?? ['violations were not recorded'],
        styleElements: roots.flatMap(root => [...root.querySelectorAll('style')].map(style => style.outerHTML.slice(0, 80))),
        adoptedSheets: roots.filter(root => root.adoptedStyleSheets?.length > 0).map(root => root.nodeName),
        unlistedSheets: roots.flatMap(root => [...root.querySelectorAll('link[rel=stylesheet]')].map(link => link.href)).filter(href => !listedSheets.includes(href)),
        missingRules: recorded.flatMap(module => module.rules).filter(rule => !sheetRules.has(rule)),
        recordedModules: recorded.length,
    };
}

async function readAndWrittenStructure({ reader, note }) {
    const writtenNote = await import(WrittenNoteModule);
    const names = new Set(['H1', 'H2', 'H3', 'H4', 'H5', 'H6', 'P', ...ListTags, 'LI', 'BLOCKQUOTE', 'TABLE', 'HR', 'STRONG', 'EM', 'S', 'CODE', LinkTag]);
    const read = [];
    const visit = element => {
        if (names.has(element.tagName)) {
            read.push(element.tagName.toLowerCase());
        } else if (element.classList.contains('picture-placeholder')) {
            read.push('picture');
        }
        [...element.children].forEach(visit);
    };
    [...testElement(reader).children].forEach(visit);
    return { read, written: writtenNote.structureOf(testElement(note)) };
}

function activateLikeAScreenReader(element) {
    element.click();
}

function readNoteParts({ reader }) {
    const read = testElement(reader);
    return { elements: elementsInside(read), text: read.textContent };
}

function elementsInside(element) {
    return [...element.querySelectorAll(AnyElement)].map(inside => inside.tagName.toLowerCase());
}

function watchTheNoteToolbar({ toolbar, title }) {
    window.noteToolbarShownAtTheTop = false;
    const look = () => {
        const shown = testElement(toolbar);
        if (shown !== null && shown.getClientRects().length > 0 && shown.getBoundingClientRect().top < testElement(title).getBoundingClientRect().top) {
            window.noteToolbarShownAtTheTop = true;
        }
    };
    new MutationObserver(look).observe(document.documentElement, { subtree: true, childList: true, attributes: true });
}

function noteToolbarShownAtTheTop() {
    return window.noteToolbarShownAtTheTop;
}
