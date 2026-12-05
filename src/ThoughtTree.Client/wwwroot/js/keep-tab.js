document.addEventListener("keydown", (key) => {
    if (key.key === "Tab" && key.target instanceof Element && key.target.matches("[data-keeps-tab]")) {
        key.preventDefault();
    }
});
