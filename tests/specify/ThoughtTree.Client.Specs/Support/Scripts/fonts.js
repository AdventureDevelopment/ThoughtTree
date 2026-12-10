function fontsLoaded() {
    return document.fonts.ready.then(() => undefined);
}

function unquoted(family) {
    return family.replaceAll('"', '');
}

function familyOf(element) {
    return unquoted(getComputedStyle(element).fontFamily.split(',')[0].trim());
}

function textsInAnotherFont(family) {
    return [...document.querySelectorAll('body *')]
        .filter(element => [...element.childNodes].some(child => child.nodeType === Node.TEXT_NODE && child.textContent.trim()))
        .filter(element => familyOf(element) !== family)
        .map(element => element.textContent.trim());
}

function fontIsLoaded(family) {
    return [...document.fonts].some(face => unquoted(face.family) === family && face.status === 'loaded');
}

function fontFiles() {
    return performance.getEntriesByType('resource')
        .map(entry => entry.name)
        .filter(name => name.endsWith('.woff2'))
        .map(name => ({ url: name, isOwnSite: new URL(name).origin === location.origin }));
}

function stemOfText(textId) {
    const style = getComputedStyle(testElement(textId));
    const magnified = 320;
    const canvas = document.createElement('canvas');
    canvas.width = magnified;
    canvas.height = magnified;
    const drawing = canvas.getContext('2d');
    drawing.font = `${style.fontWeight} ${magnified}px ${style.fontFamily}`;
    drawing.fillText('l', magnified / 4, magnified * 0.9);
    const row = drawing.getImageData(0, magnified / 2, magnified, 1).data;
    let ink = 0;
    for (let pixel = 3; pixel < row.length; pixel += 4) {
        ink += row[pixel] / 255;
    }
    return ink / magnified * parseFloat(style.fontSize);
}
