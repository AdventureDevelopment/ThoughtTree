// The pretend device's storage: a log of batches and a table of slices in IndexedDB.
(() => {
  const opened = new Promise((resolve, reject) => {
    const request = indexedDB.open('app-store-spike', 1);
    request.onupgradeneeded = () => {
      request.result.createObjectStore('log', { autoIncrement: true });
      request.result.createObjectStore('slices');
    };
    request.onsuccess = () => resolve(request.result);
    request.onerror = () => reject(request.error);
  });
  const run = async (table, mode, act) => {
    const transaction = (await opened).transaction(table, mode, { durability: table === 'log' ? 'strict' : 'relaxed' });
    const request = act(transaction.objectStore(table));
    return new Promise((resolve, reject) => {
      transaction.oncomplete = () => resolve(request.result);
      transaction.onerror = () => reject(transaction.error);
    });
  };
  window.deviceStore = {
    loadLog: () => run('log', 'readonly', table => table.getAll()),
    appendLog: async batch => { await run('log', 'readwrite', table => table.add(batch)); },
    loadSlice: async key => (await run('slices', 'readonly', table => table.get(key))) ?? null,
    saveSlice: async (key, content) => { await run('slices', 'readwrite', table => table.put(content, key)); },
    address: () => location.href,
    ready: measurement => { window.measurement = measurement; },
  };
})();
