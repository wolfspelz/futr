/* FUTR — site behaviour, plain JS without libraries */
(function () {
  var root = document.documentElement;

  /* Paper mode toggle (white paper, blue ink). The stored choice is applied in the page head. */
  function syncToggle() {
    var on = root.getAttribute('data-theme') === 'paper';
    document.querySelectorAll('[data-toggle-theme]').forEach(function (b) {
      b.textContent = on ? 'Blueprint' : 'Paper mode';
      b.setAttribute('aria-pressed', on ? 'true' : 'false');
    });
  }
  document.addEventListener('click', function (ev) {
    var b = ev.target.closest('[data-toggle-theme]');
    if (!b) return;
    var on = root.getAttribute('data-theme') === 'paper';
    if (on) root.removeAttribute('data-theme'); else root.setAttribute('data-theme', 'paper');
    try { localStorage.setItem('futr-bp-theme', on ? 'blueprint' : 'paper'); } catch (e) {}
    syncToggle();
  });

  /* Image fallback: swap to the placeholder on error (capture phase catches img errors) */
  document.addEventListener('error', function (ev) {
    var img = ev.target;
    if (!(img instanceof HTMLImageElement) || img.classList.contains('fallback')) return;
    img.classList.add('fallback');
    img.src = '/images/placeholder.svg';
  }, true);

  /* Expand / collapse long lists */
  document.addEventListener('click', function (ev) {
    var b = ev.target.closest('[data-expand]');
    if (!b) return;
    var list = document.getElementById(b.getAttribute('data-expand'));
    if (!list) return;
    var open = list.classList.toggle('expanded');
    b.textContent = open ? b.getAttribute('data-less') : b.getAttribute('data-more');
  });

  /* Filtering: a text filter (data-filter="#box") and the "latest only" switch work on the
     children of the box that carry data-name. Both are combined here. */
  function applyFilter(selector) {
    var box = document.querySelector(selector);
    if (!box) return;
    var inp = document.querySelector('[data-filter="' + selector + '"]');
    var q = inp ? inp.value.trim().toLowerCase() : '';
    var latestOnly = box.hasAttribute('data-latest-only');
    var n = 0;
    box.querySelectorAll('[data-name]').forEach(function (el) {
      var hit = (!q || el.getAttribute('data-name').toLowerCase().indexOf(q) !== -1)
        && (!latestOnly || el.hasAttribute('data-latest'));
      el.style.display = hit ? '' : 'none';
      if (hit) n++;
    });
    var out = document.querySelector('[data-filter-count="' + selector + '"]');
    if (out) out.textContent = n;
  }
  document.addEventListener('input', function (ev) {
    var inp = ev.target.closest('[data-filter]');
    if (inp) applyFilter(inp.getAttribute('data-filter'));
  });

  function selectSegment(button) {
    button.parentNode.querySelectorAll('button').forEach(function (b) { b.classList.toggle('on', b === button); });
  }

  /* Switch: all dates / latest snapshot of each power only */
  document.addEventListener('click', function (ev) {
    var b = ev.target.closest('[data-latest-target] button');
    if (!b) return;
    var selector = b.parentNode.getAttribute('data-latest-target');
    var box = document.querySelector(selector);
    if (!box) return;
    if (b.getAttribute('data-latest') === 'latest') box.setAttribute('data-latest-only', ''); else box.removeAttribute('data-latest-only');
    selectSegment(b);
    applyFilter(selector);
  });

  /* Sort tiles: buttons with data-sort-key read the data attribute of the same name */
  document.addEventListener('click', function (ev) {
    var b = ev.target.closest('[data-sort-target] button');
    if (!b) return;
    var box = document.querySelector(b.parentNode.getAttribute('data-sort-target'));
    if (!box) return;
    var key = b.getAttribute('data-sort-key');
    var dir = b.hasAttribute('data-sort-desc') ? -1 : 1;
    var items = Array.prototype.slice.call(box.children);
    items.sort(function (x, y) {
      var a = x.getAttribute('data-' + key) || '', c = y.getAttribute('data-' + key) || '';
      var na = parseFloat(a), nc = parseFloat(c);
      var cmp = (key === 'count' && !isNaN(na) && !isNaN(nc)) ? na - nc : a.localeCompare(c);
      if (cmp === 0) cmp = dir * (x.getAttribute('data-name') || '').localeCompare(y.getAttribute('data-name') || '');
      return cmp * dir;
    });
    items.forEach(function (el) { box.appendChild(el); });
    selectSegment(b);
  });

  /* Sort a table by clicking a column head. Numeric columns carry data-v on their cells,
     cells without a value always go to the end. */
  document.addEventListener('click', function (ev) {
    var th = ev.target.closest('th[data-sort]');
    if (!th) return;
    var table = th.closest('table'), tbody = table.tBodies[0];
    var idx = Array.prototype.indexOf.call(th.parentNode.children, th);
    var dir = th.getAttribute('aria-sort') === 'ascending' ? -1 : 1;
    table.querySelectorAll('th').forEach(function (h) { h.removeAttribute('aria-sort'); });
    th.setAttribute('aria-sort', dir === 1 ? 'ascending' : 'descending');
    var rows = Array.prototype.slice.call(tbody.rows);
    var numeric = rows.some(function (r) { return r.cells[idx].hasAttribute('data-v'); });
    function num(row) {
      var v = row.cells[idx].getAttribute('data-v');
      var n = v === null ? NaN : parseFloat(v);
      return isNaN(n) ? null : n;
    }
    rows.sort(function (a, b) {
      if (numeric) {
        var va = num(a), vb = num(b);
        if (va === null && vb === null) return 0;
        if (va === null) return 1;
        if (vb === null) return -1;
        return (va - vb) * dir;
      }
      var ta = a.cells[idx].textContent.trim(), tb = b.cells[idx].textContent.trim();
      if (ta === '\u2014') ta = '';
      if (tb === '\u2014') tb = '';
      if (!ta && tb) return 1;
      if (ta && !tb) return -1;
      return ta.localeCompare(tb) * dir;
    });
    rows.forEach(function (r) { tbody.appendChild(r); });
  });

  // scale strip on metric pages: hide axis labels that would overlap their left neighbour, the last label always stays
  function thinAxisLabels() {
    document.querySelectorAll('.strip-axis').forEach(function (axis) {
      var labels = Array.prototype.slice.call(axis.querySelectorAll('.mk span'));
      labels.forEach(function (l) { l.classList.remove('hidden'); });
      var shown = [];
      labels.forEach(function (l, i) {
        var box = l.getBoundingClientRect();
        var prev = shown[shown.length - 1];
        if (!prev || box.left >= prev.box.right + 8) { shown.push({ el: l, box: box }); return; }
        if (i === labels.length - 1) {
          while (prev && box.left < prev.box.right + 8 && shown.length > 1) { prev.el.classList.add('hidden'); shown.pop(); prev = shown[shown.length - 1]; }
          shown.push({ el: l, box: box });
        } else {
          l.classList.add('hidden');
        }
      });
    });
  }
  var thinTimer;
  window.addEventListener('resize', function () { clearTimeout(thinTimer); thinTimer = setTimeout(thinAxisLabels, 100); });
  if (document.fonts && document.fonts.ready) document.fonts.ready.then(thinAxisLabels);

  /* Hover text: our own box instead of the browser's tooltip, at most half the window wide and high.
     The title attribute moves to data-tip on the first hover, so the browser shows nothing of its own. */
  if (window.matchMedia && window.matchMedia('(hover: hover)').matches) {
    var tip = null, tipOwner = null, tipTimer = null, tipX = 0, tipY = 0;

    function tipElement(target) {
      var owner = null;
      for (var el = target; el && el.nodeType === 1; el = el.parentNode) {
        var title = el.getAttribute('title');
        if (title) { el.setAttribute('data-tip', title); el.removeAttribute('title'); }
        // drawings carry their hover text as a <title> child element
        if (el instanceof SVGElement) {
          for (var i = 0; i < el.children.length; i++) {
            var child = el.children[i];
            if (child.tagName.toLowerCase() !== 'title') continue;
            if (child.textContent.trim() && el.tagName.toLowerCase() !== 'svg') el.setAttribute('data-tip', child.textContent.trim());
            if (el.tagName.toLowerCase() !== 'svg') el.removeChild(child);
            break;
          }
        }
        if (!owner && el.getAttribute('data-tip')) owner = el;
      }
      return owner;
    }
    function placeTip() {
      if (!tip) return;
      var gap = 14, w = tip.offsetWidth, h = tip.offsetHeight;
      var x = tipX + gap, y = tipY + gap;
      if (x + w > window.innerWidth - 4) x = tipX - gap - w;
      if (y + h > window.innerHeight - 4) y = tipY - gap - h;
      tip.style.left = Math.max(4, x) + 'px';
      tip.style.top = Math.max(4, y) + 'px';
    }
    function hideTip() {
      clearTimeout(tipTimer);
      tipOwner = null;
      if (tip) tip.hidden = true;
    }
    function showTip() {
      if (!tipOwner || !document.contains(tipOwner)) return;
      if (!tip) {
        tip = document.createElement('div');
        tip.className = 'tip';
        tip.setAttribute('role', 'tooltip');
        document.body.appendChild(tip);
      }
      tip.textContent = tipOwner.getAttribute('data-tip');
      tip.hidden = false;
      placeTip();
    }
    document.addEventListener('mouseover', function (ev) {
      var owner = tipElement(ev.target);
      if (owner === tipOwner) return;
      hideTip();
      if (!owner) return;
      tipOwner = owner;
      tipX = ev.clientX; tipY = ev.clientY;
      tipTimer = setTimeout(showTip, 350);
    });
    document.addEventListener('mousemove', function (ev) {
      tipX = ev.clientX; tipY = ev.clientY;
      if (tip && !tip.hidden) placeTip();
    });
    document.addEventListener('mouseleave', hideTip);
    document.addEventListener('mousedown', hideTip);
    document.addEventListener('keydown', hideTip);
    window.addEventListener('scroll', hideTip, true);
    window.addEventListener('blur', hideTip);
  }

  if (document.readyState === 'loading') document.addEventListener('DOMContentLoaded', syncToggle); else syncToggle();
  if (document.readyState === 'loading') document.addEventListener('DOMContentLoaded', thinAxisLabels); else thinAxisLabels();
})();
