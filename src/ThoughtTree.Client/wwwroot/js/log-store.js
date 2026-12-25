const databaseName = 'app-log';
const storeName = 'log';
const keepingKey = 'keeping';
const relaxed = { durability: 'relaxed' };

let database = null;

const answerOf = request => new Promise((resolve, reject) => {
    request.onsuccess = () => resolve(request.result);
    request.onerror = () => reject(request.error);
});

function open() {
    const request = indexedDB.open(databaseName, 1);
    request.onupgradeneeded = () => request.result.createObjectStore(storeName);
    return answerOf(request);
}

export async function read() {
    database ??= await open();
    const store = database.transaction(storeName).objectStore(storeName);
    const [keys, values] = await Promise.all([answerOf(store.getAllKeys()), answerOf(store.getAll())]);
    const blocks = keys.map((key, index) => ({ key, text: values[index] })).filter(block => block.key !== keepingKey);
    return { keeping: values[keys.indexOf(keepingKey)] ?? null, blocks };
}

function change(ask) {
    const transaction = database.transaction(storeName, 'readwrite', relaxed);
    const answer = ask(transaction.objectStore(storeName));
    transaction.commit();
    return new Promise((resolve, reject) => {
        transaction.oncomplete = () => resolve(answer?.result);
        transaction.onabort = () => reject(transaction.error);
    });
}

function put(store, { written, dropped }) {
    dropped.forEach(key => store.delete(key));
    written.forEach(({ key, text }) => store.put(text, key));
    return store.get(keepingKey);
}

export const write = async blocks => ({ keeping: await change(store => put(store, blocks)) ?? null });

export const startOver = async blocks => ({
    keeping: await change(store => {
        store.delete(IDBKeyRange.upperBound(keepingKey, true));
        store.delete(IDBKeyRange.lowerBound(keepingKey, true));
        return put(store, blocks);
    }) ?? null,
});

export const choose = keeping => change(store => store.put(keeping, keepingKey));
