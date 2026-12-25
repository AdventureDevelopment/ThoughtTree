const nothing = { name: null, size: 0, content: null };

export function choose(mostBytes, receiver) {
    return new Promise(resolve => {
        const input = document.createElement('input');
        input.type = 'file';
        input.hidden = true;
        const answer = file => {
            input.remove();
            resolve(file);
        };
        input.addEventListener('cancel', () => answer(nothing));
        input.addEventListener('change', async () => {
            if (input.files.length === 0) {
                answer(nothing);
                return;
            }
            receiver.invokeMethod('Chosen', input.files[0].size);
            answer(await read(input.files[0], mostBytes));
        });
        document.body.append(input);
        input.click();
    });
}

async function read(file, mostBytes) {
    const { name, size } = file;
    if (size > mostBytes) {
        return { name, size, content: null };
    }

    try {
        return { name, size, content: new Uint8Array(await file.arrayBuffer()) };
    } catch {
        return { name, size, content: null };
    }
}
