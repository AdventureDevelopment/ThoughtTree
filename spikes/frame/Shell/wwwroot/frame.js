window.frame = {
  keyboard: app => {
    let last = null;
    document.addEventListener('focusin', ({ target }) => {
      last = target;
      if (!target.closest('[data-keyboard=own]')) app.invokeMethod('Went', target.closest('[data-pane]')?.dataset.pane ?? null);
    });
    // Buttons in a row are for finger and mouse: a tap on one leaves the keyboard where it is.
    document.addEventListener('mousedown', pressed => { if (pressed.target.closest('[data-rows] button')) pressed.preventDefault(); });
    // Not at once: on the way from one element to the next the browser has the keyboard nowhere for a moment, and taking it then lands it in the wrong place.
    const look = () => {
      if (last && !last.isConnected && document.activeElement === document.body) {
        last = null;
        app.invokeMethod('Lost');
      }
    };
    new MutationObserver(() => { if (last && !last.isConnected) setTimeout(look); }).observe(document.body, { childList: true, subtree: true });
  },

  // Depth -1 is the entry before the first one: whoever gets there has gone back past the start.
  history: (() => {
    let app, at, top, wanted = 0, travelling = false, planned = false;
    const go = by => { travelling = true; history.go(by); };
    const settle = () => {
      planned = false;
      if (travelling || at === wanted) return;
      if (wanted <= top) go(wanted - at);
      else {
        while (at < wanted) history.pushState({ depth: ++at }, '');
        top = at;
      }
    };
    // Closing one thing and opening the next in one tap is no way at all.
    const plan = () => { if (!planned) { planned = true; queueMicrotask(settle); } };
    return {
      begin: started => {
        app = started;
        at = history.state?.depth;
        if (at === undefined) {
          history.replaceState({ depth: -1 }, '');
          at = -1;
        }
        top = at;
        addEventListener('popstate', ({ state }) => {
          at = state?.depth ?? -1;
          const byTheUser = !travelling;
          travelling = false;
          if (byTheUser) for (let step = wanted - at; step > 0; step--) app.invokeMethod('Back');
          plan();
        });
        plan();
      },
      follow: count => { wanted = count; plan(); },
    };
  })(),

  scroll: {
    of: list => list.scrollTop,
    to: (list, position) => { list.scrollTop = position; },
    showTheKeyboard: () => requestAnimationFrame(() => document.activeElement.scrollIntoView({ block: 'nearest' })),
  },
};
