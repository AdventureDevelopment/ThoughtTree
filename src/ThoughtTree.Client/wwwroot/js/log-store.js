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
    const pages = keys.map((key, index) => ({ key, text: values[index] })).filter(page => page.key !== keepingKey);
    return { keeping: values[keys.indexOf(keepingKey)] ?? null, pages };
}

export function write({ written, dropped, keeping }) {
    const transaction = database.transaction(storeName, 'readwrite', relaxed);
    const store = transaction.objectStore(storeName);
    dropped.forEach(key => store.delete(key));
    written.forEach(({ key, text }) => store.put(text, key));
    store.put(keeping, keepingKey);
    transaction.commit();
    return new Promise((resolve, reject) => {
        transaction.oncomplete = () => resolve();
        transaction.onabort = () => reject(transaction.error);
    });
}
