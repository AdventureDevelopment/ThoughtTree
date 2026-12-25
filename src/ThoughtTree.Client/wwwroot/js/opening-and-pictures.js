const appFiles = '/_framework/';
const mostResourcesKept = 250;
const paintTimings = 'paint';

let firstPicture = Promise.resolve(null);

export function watchTheFirstPicture() {
    firstPicture = new Promise(resolve => {
        let wasHidden = document.hidden;
        document.addEventListener('visibilitychange', () => { wasHidden ||= document.hidden; });
        if (!PerformanceObserver.supportedEntryTypes.includes(paintTimings)) {
            resolve(null);
            return;
        }

        new PerformanceObserver((list, observer) => {
            const [picture] = list.getEntriesByName('first-contentful-paint');
            if (picture !== undefined) {
                observer.disconnect();
                resolve({ at: picture.startTime, wasHidden });
            }
        }).observe({ type: paintTimings, buffered: true });
    });
}

export const treeShown = () => firstPicture;

export function nextPicture() {
    return new Promise(resolve => {
        if (document.hidden) {
            resolve(null);
            return;
        }
        requestAnimationFrame(() => {
            const finishedAt = performance.now();
            const channel = new MessageChannel();
            channel.port1.onmessage = () => {
                channel.port1.close();
                resolve(performance.now() - finishedAt);
            };
            channel.port2.postMessage(null);
        });
    });
}

function fetchedFiles() {
    const kept = performance.getEntriesByType('resource');
    const files = kept.filter(file => file.name.includes(appFiles) && file.responseEnd > 0);
    if (files.length === 0 || kept.length >= mostResourcesKept) {
        return {};
    }

    const filesFetched = Math.max(...files.map(file => file.responseEnd));
    const withContent = files.filter(file => file.decodedBodySize > 0);
    return withContent.length > 0
        ? { filesFetched, anyFromNetwork: withContent.some(file => file.transferSize > 0), anyFromCache: withContent.some(file => file.transferSize === 0) }
        : { filesFetched };
}

export const opening = () => ({
    openedAgo: performance.now(),
    firstAnswer: performance.getEntriesByType('navigation')[0]?.responseStart || null,
    ...fetchedFiles(),
});
