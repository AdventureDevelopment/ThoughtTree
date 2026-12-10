document.addEventListener('DOMContentLoaded', () => {
    const root = document.documentElement;
    Object.assign(root.style, pageSettings.rootStyles);
    Object.entries(pageSettings.rootTokens).forEach(([token, value]) => root.style.setProperty(token, value));
});
