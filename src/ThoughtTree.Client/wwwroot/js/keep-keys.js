const arrowKeys = ["ArrowUp", "ArrowDown", "ArrowLeft", "ArrowRight", "Home", "End"];
const tabKey = "Tab";
const keepsTab = "[data-keeps-tab]";
const keepsArrows = "[data-keeps-arrows]";

document.addEventListener("keydown", (keyEvent) => {
    if (!(keyEvent.target instanceof Element)) {
        return;
    }

    const keptTab = keyEvent.key === tabKey && keyEvent.target.matches(keepsTab);
    const keptArrow = arrowKeys.includes(keyEvent.key) && keyEvent.target.matches(keepsArrows);
    if (keptTab || keptArrow) {
        keyEvent.preventDefault();
    }
});
