/* Capture standard Web Audio contexts before Unity loads. No Unity private API.
   Resume is requested only from actual pointer/touch/key gestures. */
(function (host) {
  'use strict';
  const contexts = new Set();
  for (const name of ['AudioContext', 'webkitAudioContext']) {
    const Native = host[name];
    if (typeof Native !== 'function') continue;
    try {
      host[name] = new Proxy(Native, {
        construct(Target, args) {
          const context = Reflect.construct(Target, args);
          contexts.add(context);
          return context;
        }
      });
    } catch (_) { /* Unity's normal gesture handling remains available. */ }
  }
  function resume() {
    const pending = [];
    for (const context of contexts) {
      if (context.state === 'closed' || context.state === 'running') continue;
      try { pending.push(Promise.resolve(context.resume()).catch(() => false)); }
      catch (_) { /* A later genuine gesture may retry an interrupted session. */ }
    }
    return Promise.all(pending);
  }
  host.CoinboundAudio = { resume };
  for (const event of ['pointerdown', 'touchend', 'keydown'])
    host.addEventListener(event, resume, { capture: true, passive: true });
})(window);
