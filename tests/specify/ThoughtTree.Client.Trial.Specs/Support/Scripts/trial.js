function tapInOneTask(testId, title) {
    const row = [...document.querySelectorAll(`[data-testid="${testId}"]`)].find(candidate => candidate.textContent.trim() === title);
    row.click();
    return document.activeElement.tagName;
}

function setHidden(isHidden) {
    Object.defineProperty(document, "hidden", { configurable: true, value: isHidden });
    document.dispatchEvent(new Event("visibilitychange"));
}

function caretOfTheField() {
    return document.activeElement.selectionStart;
}
