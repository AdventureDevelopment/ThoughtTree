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
      if (!last || document.activeElement !== document.body) return;
      if (last.isConnected) return last.focus({ preventScroll: true });
      last = null;
      app.invokeMethod('Lost');
    };
    // An element that only moves in the page is taken out and put in again, and loses the keyboard on the way.
    new MutationObserver(changes => { if (last && changes.some(change => [...change.removedNodes].some(gone => gone.contains(last)))) setTimeout(look); }).observe(document.body, { childList: true, subtree: true });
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

  dragging: (list, app) => {
    const holdMilliseconds = 500, stillWithin = 8;
    const over = { row: null, half: null };
    let timer, pressed, lifted;
    const mark = (row, half) => {
      if (over.row) delete over.row.dataset.drop;
      Object.assign(over, { row, half });
      if (row) row.dataset.drop = half;
    };
    const follow = at => {
      const finger = list.parentElement.querySelector('.finger');
      if (finger) finger.style.transform = `translate(${at.clientX + 12}px, ${at.clientY + 12}px)`;
      const row = document.elementFromPoint(at.clientX, at.clientY)?.closest('[data-row]');
      if (!row || !list.contains(row)) return mark(null, null);
      const { top, height } = row.getBoundingClientRect();
      mark(row, at.clientY < top + height / 2 ? 'Upper' : 'Lower');
    };
    const end = dropped => {
      clearTimeout(timer);
      if (lifted) {
        app.invokeMethod('Released', lifted, dropped ? over.row?.dataset.row ?? null : null, over.half ?? 'Upper');
        // The click that follows letting go is no tap.
        const noTap = click => { click.stopPropagation(); click.preventDefault(); };
        addEventListener('click', noTap, { capture: true, once: true });
        setTimeout(() => removeEventListener('click', noTap, { capture: true }));
      }
      mark(null, null);
      pressed = lifted = undefined;
    };
    const stop = new AbortController(), { signal } = stop;
    list.addEventListener('pointerdown', down => {
      const row = down.target.closest('[data-row]');
      if (!down.isPrimary || down.button !== 0 || !row || down.target.closest('button, input')) return;
      pressed = down;
      timer = setTimeout(() => {
        lifted = row.dataset.row;
        app.invokeMethod('Lifted', lifted);
        navigator.vibrate?.(20);
        follow(pressed);
      }, holdMilliseconds);
    }, { signal });
    addEventListener('pointermove', move => {
      if (lifted) follow(move);
      else if (pressed && Math.hypot(move.clientX - pressed.clientX, move.clientY - pressed.clientY) > stillWithin) end(false);
    }, { signal });
    addEventListener('pointerup', () => { if (pressed) end(true); }, { signal });
    addEventListener('pointercancel', () => { if (pressed) end(false); }, { signal });
    addEventListener('keydown', key => { if (lifted && key.key === 'Escape') end(false); }, { signal });
    // Once lifted, the finger drags and no longer scrolls; the browser asks only a listener that was there from the start.
    list.addEventListener('touchmove', move => { if (lifted) move.preventDefault(); }, { passive: false, signal });
    list.addEventListener('contextmenu', menu => { if (pressed) menu.preventDefault(); }, { signal });
    return { stop: () => { clearTimeout(timer); stop.abort(); } };
  },
};
