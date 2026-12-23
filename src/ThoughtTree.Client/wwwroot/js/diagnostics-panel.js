import './import-steps.js';
import { reportText, wordsOf } from './diagnostics-report.js';
import { clear, currentRun, featureOf, onChange, runs, storage, wantedTaps } from './step-log.js';

const buttonTag = 'button';
const block = 'div';
const openerName = 'Log';

function element(name, className, text = '') {
    const made = document.createElement(name);
    made.className = className;
    made.textContent = text;
    return made;
}

function button(text, action) {
    const made = element(buttonTag, 'diagnostics-button', text);
    made.type = buttonTag;
    made.addEventListener('click', action);
    return made;
}

const line = text => element('p', 'diagnostics-line', text);

const panel = element(block, 'diagnostics-panel');
const copying = element(block, 'diagnostics-copying');
const copyNote = line('');
const copyText = element('textarea', 'diagnostics-text');
const actions = element(block, 'diagnostics-actions');
const list = element(block, 'diagnostics-list');
const opener = button(openerName, () => show(panel.hidden));
opener.classList.add('diagnostics-opener');
copyText.setAttribute('aria-label', 'Text to copy');
copying.append(copyNote, copyText, button('Copy', copy), button('Cancel', () => { copying.hidden = true; }));
actions.append(button('Copy all', showText), button('Clear', clear), button('Close', () => show(false)));
panel.append(actions, copying, list);
panel.hidden = copying.hidden = true;

function show(isShown) {
    panel.hidden = !isShown;
    copying.hidden = true;
    draw();
}

function showText() {
    copyNote.textContent = 'This text will be copied. Nothing is sent. You can change it first.';
    copyText.value = reportText();
    copying.hidden = false;
}

async function copy() {
    try {
        await navigator.clipboard.writeText(copyText.value);
        copyNote.textContent = 'Copied. Paste it into the chat.';
    } catch {
        copyText.select();
        copyNote.textContent = 'This browser did not copy it: the text is selected, copy it yourself.';
    }
}

function openerWords() {
    const run = currentRun();
    if (!run) {
        return runs.at(-1)?.endedDuring ? 'Log: app was ended' : openerName;
    }

    if (run.outcome !== featureOf(run).endingToFollow) {
        return openerName;
    }

    const wanted = [wantedTaps(run) > 0 ? `${wantedTaps(run)} taps` : '', run.scrollGapMs === null ? 'a scroll' : ''].filter(words => words);
    return wanted.length > 0 ? `Log: wants ${wanted.join(', ')}` : 'Log: complete';
}

function draw() {
    opener.textContent = openerWords();
    if (panel.hidden) {
        return;
    }

    const notes = storage.fails ? [line('This browser keeps no log: it is lost when the page ends.')] : [];
    const rows = runs.map(run => {
        const row = element(block, 'diagnostics-run');
        row.append(...wordsOf(run).map(line));
        return row;
    });
    list.replaceChildren(...notes, ...rows.reverse(), ...rows.length === 0 ? [line('Nothing measured yet. The log stays on this device until you copy it.')] : []);
}

onChange(draw);
document.body.append(opener, panel);
draw();
