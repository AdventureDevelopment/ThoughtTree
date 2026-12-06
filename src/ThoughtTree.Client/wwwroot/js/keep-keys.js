const tabKey = "Tab";
const keepsTab = "[data-keeps-tab]";

document.addEventListener("keydown", (keyEvent) => {
    if (keyEvent.target instanceof Element && keyEvent.key === tabKey && keyEvent.target.matches(keepsTab)) {
        keyEvent.preventDefault();
    }
});
