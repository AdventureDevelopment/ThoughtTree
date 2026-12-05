const arrowKeys = ["ArrowUp", "ArrowDown", "ArrowLeft", "ArrowRight", "Home", "End"];

document.addEventListener("keydown", (key) => {
    if (!(key.target instanceof Element)) {
        return;
    }

    const keepsTab = key.key === "Tab" && key.target.matches("[data-keeps-tab]");
    const keepsArrows = arrowKeys.includes(key.key) && key.target.matches("[data-keeps-arrows]");
    if (keepsTab || keepsArrows) {
        key.preventDefault();
    }
});
