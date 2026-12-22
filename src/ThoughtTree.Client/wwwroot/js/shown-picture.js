const longestWaitInAHiddenPage = 200;

export function next() {
    return new Promise(resolve => {
        setTimeout(resolve, longestWaitInAHiddenPage);
        requestAnimationFrame(() => setTimeout(resolve));
    });
}
