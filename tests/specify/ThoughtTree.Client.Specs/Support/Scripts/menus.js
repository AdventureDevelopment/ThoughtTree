function moreMenuLook({ menu, bar }) {
    const menuElement = testElement(menu);
    menuElement.getAnimations().forEach(animation => animation.finish());
    const barElement = testElement(bar);
    const menuStyle = getComputedStyle(menuElement);
    return {
        border: menuStyle.borderTopColor,
        strongDivider: colourOf('var(--divider-strong)'),
        background: menuStyle.backgroundColor,
        barBackground: getComputedStyle(barElement).backgroundColor,
        gap: barElement.getBoundingClientRect().top - menuElement.getBoundingClientRect().bottom,
    };
}

function moreButtonLook(button) {
    return { background: getComputedStyle(button).backgroundColor, selection: colourOf('var(--selection)') };
}

function menuEntryBoxes(menu) {
    const touchTarget = pixelsOf('var(--touch-target)');
    return [...menu.querySelectorAll('[role="menuitem"]')].map(entry => {
        const box = entry.getBoundingClientRect();
        const label = entry.lastElementChild.getBoundingClientRect();
        return { height: box.height, touchTarget, gapBeforeLabel: label.left - box.left, gapAfterLabel: box.right - label.right };
    });
}

function animationName(element) {
    return getComputedStyle(element).animationName;
}
