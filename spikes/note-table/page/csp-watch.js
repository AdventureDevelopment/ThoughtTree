window.cspViolations = [];
document.addEventListener("securitypolicyviolation", (event) => {
  window.cspViolations.push({ directive: event.effectiveDirective || event.violatedDirective, blocked: event.blockedURI || "inline", sample: event.sample || "" });
  window.dispatchEvent(new Event("csp-violation"));
});
