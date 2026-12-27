// Times on this device, from what the user does. They stay in this page: nothing is stored or sent.
// Computed: the event, the drawing by Blazor and the browser's layout, as in harness/measure.mjs. On screen: until after the next picture.
(() => {
  const steps = ['Opening, all of it', 'Opening, without the start of .NET', 'Typed letter in a title', 'Tick', 'Collapsing', 'Expanding', 'Back from the map'];
  const times = Object.fromEntries(steps.map(step => [step, []]));
  const panel = document.getElementById('times'), button = document.getElementById('times-button');
  const median = values => values.toSorted((one, two) => one - two)[Math.floor(values.length / 2)];
  const shown = value => value === undefined ? '–' : value.toFixed(value < 100 ? 1 : 0);

  const draw = () => {
    if (panel.hidden) return;
    panel.querySelector('tbody').replaceChildren(...steps.map(step => {
      const taken = times[step], row = document.createElement('tr');
      const onScreen = taken.map(time => time.onScreen).filter(time => time !== undefined);
      const cells = [step, shown(taken.at(-1)?.computed), taken.length ? `${shown(median(taken.map(time => time.computed)))} (${taken.length})` : '–', shown(median(onScreen))];
      row.append(...cells.map(text => Object.assign(document.createElement('td'), { textContent: text })));
      return row;
    }));
  };

  const add = (step, started) => {
    document.body.offsetHeight;
    const time = { computed: performance.now() - started };
    times[step].push(time);
    requestAnimationFrame(() => setTimeout(() => { time.onScreen = performance.now() - started; draw(); }));
  };

  const inApp = event => event.target instanceof Element && event.target.closest('#app');
  const maps = () => document.querySelectorAll('[data-testid=map].map').length;
  const look = target => {
    const row = target?.closest?.('[data-row]'), pane = target?.closest?.('[data-pane]');
    const now = row && pane?.querySelector(`[data-row="${CSS.escape(row.dataset.row)}"]`);
    return {
      maps: maps(),
      tick: now?.querySelector('[data-testid=circle]')?.ariaChecked,
      fold: now?.querySelector('[data-testid=fold]')?.getAttribute('aria-label'),
      again: () => pane?.querySelector(`[data-row="${CSS.escape(row?.dataset.row ?? '')}"]`),
    };
  };
  const seen = row => ({ tick: row?.querySelector('[data-testid=circle]')?.ariaChecked, fold: row?.querySelector('[data-testid=fold]')?.getAttribute('aria-label') });

  let before, started;
  const begins = event => {
    before = event.type === 'popstate' ? { maps: maps() } : inApp(event) ? look(event.target) : null;
    started = performance.now();
  };
  const ends = () => {
    if (!before) return;
    const was = before, after = seen(was.again?.());
    before = null;
    if (maps() < was.maps) add('Back from the map', started);
    else if (was.tick && after.tick && was.tick !== after.tick) add('Tick', started);
    else if (was.fold && after.fold && was.fold !== after.fold) add(was.fold === 'Collapse' ? 'Collapsing' : 'Expanding', started);
  };

  addEventListener('click', begins, { capture: true });
  addEventListener('click', ends);
  addEventListener('popstate', begins);
  addEventListener('input', event => { if (event.target.dataset?.testid === 'title-input') started = performance.now(); }, { capture: true });
  addEventListener('input', event => { if (event.target.dataset?.testid === 'title-input') add('Typed letter in a title', started); });
  // Only now: the app listens to popstate as well, and this has to hear it after the app.
  addEventListener('spike-ready', () => addEventListener('popstate', ends), { once: true });

  const rows = new MutationObserver(() => {
    if (!document.querySelector('[data-testid=row]')) return;
    rows.disconnect();
    add('Opening, all of it', 0);
    add('Opening, without the start of .NET', window.programStarted);
  });
  rows.observe(document.getElementById('app'), { childList: true, subtree: true });

  // The keyboard stays where it is, so a title that is being written stays open.
  button.addEventListener('mousedown', event => event.preventDefault());
  panel.addEventListener('mousedown', event => event.preventDefault());
  button.addEventListener('click', () => {
    panel.hidden = !panel.hidden;
    button.setAttribute('aria-expanded', String(!panel.hidden));
    const thoughts = Number(new URLSearchParams(location.search).get('thoughts')).toLocaleString('en');
    const panes = document.querySelectorAll('[data-pane]').length;
    document.getElementById('times-setting').textContent = `Opened with ${thoughts} thoughts in ${panes === 2 ? 'two panes' : 'one pane'}.`;
    draw();
  });
})();
