import { set } from './step-marks.js';

const nothing = { name: null, size: 0, content: null };

const formatOf = name => /\.(md|markdown)$/i.test(name) ? 'markdown' : /\.opml$/i.test(name) ? 'opml' : 'other';

export function choose(mostBytes) {
    return new Promise(resolve => {
        const input = document.createElement('input');
        input.type = 'file';
        input.hidden = true;
        const answer = file => {
            input.remove();
            resolve(file);
        };
        input.addEventListener('cancel', () => {
            set('import.unchosen');
            answer(nothing);
        });
        input.addEventListener('change', async () => answer(input.files.length > 0 ? await read(input.files[0], mostBytes) : nothing));
        document.body.append(input);
        set('import.choosing');
        input.click();
    });
}

async function read(file, mostBytes) {
    const { name, size } = file;
    set('import.fetching', { format: formatOf(name), bytes: size });
    if (size > mostBytes) {
        return { name, size, content: null };
    }

    try {
        return { name, size, content: new Uint8Array(await file.arrayBuffer()) };
    } catch {
        return { name, size, content: null };
    }
}
