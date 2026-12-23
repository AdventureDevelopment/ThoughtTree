import { currentRun, describe, end } from './step-log.js';
import { megabytes, seconds } from './step-words.js';

const featureName = 'import';
const fetching = 'fetching';
const sheet = 'sheet';
const adding = 'adding';
const shown = 'shown';
const cancelled = 'cancelled';
const refused = 'refused';
const closed = 'closed';
const ownPage = 'own-page';
const expanded = 'expanded';
const collapsed = 'collapsed';

const lookForClosedSheet = 500;

const targetWords = { [ownPage]: 'opened on its own page', expanded, collapsed, empty: 'without thoughts inside' };
const formatWords = { markdown: 'Markdown', opml: 'OPML', other: 'other ending' };

function figuresAtTheStart() {
    const lines = [...document.querySelectorAll('[role="treeitem"]')];
    const target = lines.find(line => line.ariaSelected === 'true');
    return {
        format: null,
        bytes: null,
        items: null,
        target: target ? { true: expanded, false: collapsed }[target.ariaExpanded] ?? 'empty' : ownPage,
        targetLevel: target ? Number(target.ariaLevel) : null,
        drawnItemsBefore: lines.length,
        deepestDrawnLevelBefore: Math.max(0, ...lines.map(line => Number(line.ariaLevel))),
    };
}

function headline({ format, bytes, items, target }) {
    const file = bytes === null ? 'no file yet' : `${formatWords[format]}, ${megabytes(bytes)}`;
    return `${file}${items === null ? '' : `, ${items.toLocaleString('en')} thoughts`}, target ${targetWords[target]}`;
}

function spanWords({ durationsMs: took }) {
    const lines = [];
    if (took.untilSheet !== undefined) {
        lines.push(`File to sheet: ${seconds(took.untilSheet)} (getting the file ${seconds(took.fetching)}, reading ${seconds(took.reading)}).`);
    }
    if (took.untilVisible !== undefined) {
        const parts = took.drawing === undefined ? 'all adding, nothing announced to draw' : `adding ${seconds(took.adding)}, drawing ${seconds(took.drawing)}`;
        lines.push(`Import to thoughts visible: ${seconds(took.untilVisible)} (${parts}).`);
    }

    return lines;
}

describe(featureName, {
    title: 'Import',
    firstStep: 'choosing',
    stepOfNoInterest: 'unchosen',
    work: [fetching, 'reading', adding, 'drawing'],
    stepsReachedWithThePicture: [sheet, refused, shown],
    endings: [refused, cancelled, closed, shown],
    endingWhenLeft: closed,
    endingToFollow: shown,
    spans: { untilSheet: [fetching, sheet], untilVisible: [adding, shown] },
    stepWords: {
        choosing: 'choosing a file',
        [fetching]: 'getting the file from the device',
        reading: 'reading the file',
        [sheet]: 'the sheet being open',
        [adding]: 'adding the thoughts',
        drawing: 'drawing the thoughts',
        [shown]: 'imported',
        cancelled,
        [refused]: 'refused by the app',
        [closed]: 'sheet closed without importing',
    },
    figuresAtTheStart,
    headline,
    spanWords,
});

setInterval(() => {
    const run = currentRun();
    if (run?.feature === featureName && run.step === sheet && !run.outcome && !document.querySelector('.file-sheet')) {
        end(closed);
    }
}, lookForClosedSheet);
