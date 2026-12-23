import { addWords } from './diagnostics-report.js';
import { currentRun, keep, onChange } from './step-log.js';

const buttonTag = 'button';
const shown = 'shown';

const barShownAfter = 600;

const showedABar = ({ durationsMs: took }) => took.drawing !== undefined || Math.max(took.untilSheet ?? 0, took.untilVisible ?? 0) > barShownAfter;

const question = document.createElement('div');
question.className = 'bar-question';
question.append('Did the loading bar keep moving the whole time?', answerButton('Yes', 'yes'), answerButton('No', 'no'));
question.hidden = true;

function answerButton(text, barKeptMoving) {
    const button = document.createElement(buttonTag);
    button.type = buttonTag;
    button.className = 'diagnostics-button';
    button.textContent = text;
    button.addEventListener('click', () => keep({ barKeptMoving }));
    return button;
}

onChange(() => {
    const run = currentRun();
    question.hidden = !(run?.outcome === shown && showedABar(run) && !run.figures.barKeptMoving);
});

addWords(run => run.outcome === shown ? [`Loading bar kept moving: ${run.figures.barKeptMoving ?? (showedABar(run) ? 'not answered' : 'no bar was shown')}.`] : []);

document.body.append(question);
