import { featureOf, runs, wantedTaps } from './step-log.js';
import { megabytes, seconds } from './step-words.js';

const schema = { schema: 'thoughttree-diagnostics', version: 1 };
const ios = 'ios';

const phoneUpTo = 600;
const tabletUpTo = 1024;

const extraWords = [];

export function addWords(words) {
    extraWords.push(words);
}

function platformFamily() {
    const agent = navigator.userAgent;
    if (agent.includes('Macintosh') && navigator.maxTouchPoints > 1) {
        return ios;
    }

    const families = [['android', /Android/], [ios, /iPhone|iPad/], ['windows', /Windows/], ['macos', /Macintosh/], ['linux', /Linux/]];
    return families.find(([, pattern]) => pattern.test(agent))?.[0] ?? 'other';
}

function screenClass() {
    const shortSide = Math.min(screen.width, screen.height);
    return shortSide < phoneUpTo ? 'phone' : shortSide < tabletUpTo ? 'tablet' : 'desktop';
}

const appBuild = () => document.querySelector('script[type="importmap"]').textContent.match(/dotnet\.(\w+)\.js/)?.[1] ?? 'unknown';

export function wordsOf(run) {
    const feature = featureOf(run);
    const { endedDuring, step, outcome, longestFreezeMs, memoryBytes } = run;
    const state = endedDuring ? `ENDED DURING ${feature.stepWords[endedDuring]}` : outcome ? feature.stepWords[outcome] : `${feature.stepWords[step]} …`;
    const lines = [`${feature.title} ${run.number}: ${feature.headline(run.figures)}: ${state}.`, ...feature.spanWords(run)];
    const freezes = Object.entries(longestFreezeMs);
    if (freezes.length > 0) {
        const each = freezes.map(([name, gap]) => `${name} ${seconds(gap)}`).join(', ');
        lines.push(`Longest freeze: ${seconds(Math.max(...Object.values(longestFreezeMs)))} (${each}); longest without a new picture: ${seconds(run.longestWithoutPictureMs)}.`);
    }

    extraWords.forEach(words => lines.push(...words(run)));
    if (outcome === feature.endingToFollow) {
        const missing = wantedTaps(run) > 0 ? ` (${wantedTaps(run)} more wanted)` : '';
        lines.push(`Taps afterwards: ${run.tapsMs.map(seconds).join(', ') || 'none yet'}${missing}.`);
        lines.push(`Longest gap between pictures in the first scroll: ${run.scrollGapMs === null ? 'no scroll yet' : seconds(run.scrollGapMs)}.`);
    }
    if (memoryBytes.wasmBefore) {
        lines.push(`WebAssembly memory: ${megabytes(memoryBytes.wasmBefore)} before${memoryBytes.wasmAfter ? `, ${megabytes(memoryBytes.wasmAfter)} after` : ''}.`);
    }
    if (run.wasInBackground) {
        lines.push('The page was in the background for a part of this: the times may be wrong.');
    }

    return [...lines, `Cost of this log: ${seconds(run.logCostMs)}.`];
}

const rounded = (name, value) => typeof value === 'number' ? Math.round(value) : value;

const figuresOf = ({ feature, step, taps, figures, endedDuring = null, ...measured }) => ({ feature, ...measured, endedDuring, [feature]: figures });

export const reportText = () => [
    ...runs.map(run => wordsOf(run).join('\n')),
    `\`\`\`json\n${JSON.stringify({ ...schema, build: appBuild(), platform: platformFamily(), screenClass: screenClass(), runs: runs.map(figuresOf) }, rounded)}\n\`\`\``,
].join('\n\n');
