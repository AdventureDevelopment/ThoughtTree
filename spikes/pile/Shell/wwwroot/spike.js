window.spike = {
  address: () => { window.programStarted ??= performance.now(); return location.href; },
  fitsTwoPanes: () => matchMedia('(min-width: 44rem)').matches,
  ready: measurement => { window.measurement = measurement; dispatchEvent(new Event('spike-ready')); },
};
if (location.search.includes('rows=skipped')) document.documentElement.classList.add('skipped');
// The preview: the start page opens the app with a number of thoughts. Without one, everything looks as the scripts in harness/ expect it.
if (new URLSearchParams(location.search).has('thoughts')) {
  document.documentElement.classList.add('preview');
  // The on-screen keyboard came, or suggestions did: the row that is written must not lie behind the keyboard.
  const showTheLine = () => requestAnimationFrame(() => document.activeElement.closest('.written')?.scrollIntoView({ block: 'nearest' }));
  addEventListener('resize', showTheLine);
  addEventListener('input', showTheLine);
}
