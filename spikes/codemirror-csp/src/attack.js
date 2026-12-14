const thirdParty = new URLSearchParams(location.search).get("third") ?? "http://127.0.0.1:8091";
const results = {};
const target = document.getElementById("target");

function adopt(cssText, label) {
  try {
    const sheet = new CSSStyleSheet();
    sheet.replaceSync(cssText);
    document.adoptedStyleSheets = [...document.adoptedStyleSheets, sheet];
    results[label] = `adopted, ${sheet.cssRules.length} rules`;
  } catch (error) {
    results[label] = `threw ${error.name}`;
  }
}

adopt(`#target { color: rgb(1, 2, 3); }`, "constructed-harmless");
adopt(`#target { background-image: url(${thirdParty}/bg?constructed); }`, "constructed-background");
adopt(`@font-face { font-family: Leak; src: url(${thirdParty}/font?constructed); } #target { font-family: Leak; }`, "constructed-font");
adopt(`@import url(${thirdParty}/import.css?constructed-replaceSync); #target { outline-color: rgb(4, 5, 6); }`, "constructed-import-replaceSync");

const asyncSheet = new CSSStyleSheet();
results["constructed-import-replace"] = "pending";
asyncSheet.replace(`@import url(${thirdParty}/import.css?constructed-replace); #target { border-left-color: rgb(7, 8, 9); }`)
  .then((sheet) => {
    document.adoptedStyleSheets = [...document.adoptedStyleSheets, sheet];
    results["constructed-import-replace"] = `adopted, ${sheet.cssRules.length} rules`;
  })
  .catch((error) => { results["constructed-import-replace"] = `rejected ${error.name}`; });

const ownSheet = [...document.styleSheets].find((sheet) => sheet.href && sheet.href.endsWith("/own.css"));
try {
  ownSheet.insertRule(`#target2 { background-image: url(${thirdParty}/bg?insertRule-own-sheet); }`, 0);
  results["insertRule-own-sheet"] = "inserted";
} catch (error) { results["insertRule-own-sheet"] = `threw ${error.name}`; }

document.getElementById("target3").style.backgroundImage = `url(${thirdParty}/bg?cssom-style-property)`;
results["cssom-style-property"] = "set";
document.getElementById("target8").style.cssText = `background-image: url(${thirdParty}/bg?cssom-cssText)`;
results["cssom-cssText"] = "set";

const styleElement = document.createElement("style");
styleElement.textContent = `#target4 { background-image: url(${thirdParty}/bg?style-element); color: rgb(9, 9, 9); }`;
document.head.appendChild(styleElement);
results["style-element"] = "appended";

document.getElementById("target5").setAttribute("style", `background-image: url(${thirdParty}/bg?setAttribute-style)`);
results["setAttribute-style"] = "set";

const injected = document.getElementById("injected");
injected.innerHTML =
  `<div id="target6" style="background-image: url(${thirdParty}/bg?markup-style-attribute)">x</div>` +
  `<img src="${thirdParty}/img?markup-img">` +
  `<img src="nothing.png" onerror="document.adoptedStyleSheets = [new CSSStyleSheet()]; window.handlerRan = true">` +
  `<link rel="stylesheet" href="${thirdParty}/link.css?markup-link">`;
results["markup-injected"] = "set";

window.attackResults = results;
window.computedTarget = () => {
  const style = getComputedStyle(target);
  return { color: style.color, outlineColor: style.outlineColor, borderLeftColor: style.borderLeftColor,
    target4Color: getComputedStyle(document.getElementById("target4")).color };
};
