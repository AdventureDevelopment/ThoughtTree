window.spike = {
  address: () => location.href,
  ready: measurement => { window.measurement = measurement; },
};
if (location.search.includes('rows=skipped')) document.documentElement.classList.add('skipped');
