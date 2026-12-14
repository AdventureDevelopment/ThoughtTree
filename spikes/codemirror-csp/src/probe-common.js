window.violations = [];
document.addEventListener("securitypolicyviolation", (violation) => {
  window.violations.push({
    directive: violation.effectiveDirective || violation.violatedDirective,
    blocked: String(violation.blockedURI || ""),
    sample: String(violation.sample || "").slice(0, 60),
    element: violation.target && violation.target.id ? violation.target.id : (violation.target && violation.target.nodeName) || "",
  });
}, true);

function shadowRoots(node, found = []) {
  for (const element of node.querySelectorAll("*")) {
    if (element.shadowRoot) { found.push(element.shadowRoot); shadowRoots(element.shadowRoot, found); }
  }
  return found;
}

window.auditStyles = function (allowedSheetPath) {
  const roots = [document, ...shadowRoots(document)];
  const findings = [];
  roots.forEach((root, index) => {
    const where = index === 0 ? "document" : `shadow root ${index}`;
    for (const sheet of root.adoptedStyleSheets ?? []) {
      findings.push({ where, kind: "adopted (constructed) sheet", rules: sheet.cssRules.length });
    }
    for (const style of root.querySelectorAll("style")) {
      findings.push({ where, kind: "<style> element", rules: style.sheet ? style.sheet.cssRules.length : -1 });
    }
    for (const link of root.querySelectorAll("link[rel=stylesheet]")) {
      const path = new URL(link.href).pathname;
      if (!allowedSheetPath.includes(path)) { findings.push({ where, kind: "unlisted <link> sheet", path }); }
    }
  });
  return findings;
};
