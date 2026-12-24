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

  /* Image gallery: a click on a figure opens an overlay with all figures of the page instead of following the link.
     Arrows and thumbnails switch the image, Escape or the close button lead back. The page itself does not navigate. */
  var gal = null, galItems = [], galIndex = 0, galReturn = null;

  function galBuild() {
    gal = document.createElement('div');
    gal.className = 'gal';
    gal.hidden = true;
    gal.setAttribute('role', 'dialog');
    gal.setAttribute('aria-modal', 'true');
    gal.setAttribute('aria-label', 'Image gallery');
    gal.innerHTML =
      '<div class="gal-bar"><span class="gal-count"></span><button type="button" class="gal-close" aria-label="Close gallery">Close \u00d7</button></div>' +
      '<div class="gal-stage">' +
        '<button type="button" class="gal-nav prev" aria-label="Previous image"></button>' +
        '<img class="gal-img" alt="">' +
        '<button type="button" class="gal-nav next" aria-label="Next image"></button>' +
      '</div>' +
      '<div class="gal-cap"><b class="gal-text"></b><p class="gal-desc"></p><p class="gal-credits"></p><a class="gal-source" target="_blank" rel="noopener">Source</a></div>' +
      '<div class="gal-thumbs"></div>';
    document.body.appendChild(gal);
    gal.addEventListener('click', function (ev) {
      if (ev.target.closest('.gal-close')) { galClose(false); return; }
      var nav = ev.target.closest('.gal-nav');
      if (nav) { galShow(galIndex + (nav.classList.contains('prev') ? -1 : 1)); return; }
      var thumb = ev.target.closest('.gal-thumbs button');
      if (thumb) { galShow(Array.prototype.indexOf.call(thumb.parentNode.children, thumb)); return; }
      // a click beside the image, on the dark ground, switches like the areas in the image: left half back, right half on
      if ((ev.target === gal || ev.target.classList.contains('gal-stage')) && galItems.length > 1) {
        galShow(galIndex + (ev.clientX < window.innerWidth / 2 ? -1 : 1));
      }
    });
    // the areas for previous and next lie over the left and right third of the image, whatever its size,
    // and reach from there over the ground beside the image to the edge
    var shown = gal.querySelector('.gal-img');
    function placeNav() {
      var third = Math.round(shown.offsetWidth / 3), full = shown.parentNode.clientWidth;
      Array.prototype.forEach.call(gal.querySelectorAll('.gal-nav'), function (b) {
        var prev = b.classList.contains('prev');
        var from = prev ? 0 : shown.offsetLeft + shown.offsetWidth - third;
        var to = prev ? shown.offsetLeft + third : full;
        b.style.top = '0';
        b.style.height = '100%';
        b.style.left = from + 'px';
        b.style.width = (to - from) + 'px';
      });
    }
    shown.addEventListener('load', placeNav);
    window.addEventListener('resize', placeNav);
    if (window.ResizeObserver) new ResizeObserver(placeNav).observe(shown);
    // Swipe on the image: left and right switch, down closes. Text and thumbnails keep their own scrolling.
    var stage = gal.querySelector('.gal-stage'), swipe = null;
    stage.addEventListener('touchstart', function (ev) {
      swipe = ev.touches.length === 1 ? { x: ev.touches[0].clientX, y: ev.touches[0].clientY } : null;
    }, { passive: true });
    stage.addEventListener('touchcancel', function () { swipe = null; });
    stage.addEventListener('touchend', function (ev) {
      if (!swipe) return;
      var t = ev.changedTouches[0], dx = t.clientX - swipe.x, dy = t.clientY - swipe.y;
      swipe = null;
      var done = true;
      if (Math.abs(dx) >= 50 && Math.abs(dx) > Math.abs(dy) * 1.5) { if (galItems.length > 1) galShow(galIndex + (dx < 0 ? 1 : -1)); }
      else if (dy >= 70 && dy > Math.abs(dx) * 1.5) galClose();
      else done = false;
      // no click after a swipe, it would hit an arrow or the ground beside the image
      if (done && ev.cancelable) ev.preventDefault();
    });
  }
  function galShow(index) {
    var n = galItems.length;
    galIndex = ((index % n) + n) % n;
    var item = galItems[galIndex];
    var img = gal.querySelector('.gal-img');
    img.src = item.src;
    img.alt = item.text;
    gal.querySelector('.gal-count').textContent = 'Fig. ' + (galIndex + 1) + ' / ' + n;
    gal.querySelector('.gal-text').textContent = item.text;
    gal.querySelector('.gal-desc').textContent = item.description;
    gal.querySelector('.gal-credits').textContent = item.credits;
    var source = gal.querySelector('.gal-source');
    source.hidden = !item.link || item.link === item.src;
    source.href = item.link || '#';
    Array.prototype.forEach.call(gal.querySelector('.gal-thumbs').children, function (b, i) {
      b.classList.toggle('on', i === galIndex);
      if (i === galIndex) {
        b.setAttribute('aria-current', 'true');
        if (b.scrollIntoView) b.scrollIntoView({ block: 'nearest', inline: 'center' });
      } else {
        b.removeAttribute('aria-current');
      }
    });
  }
  function galOpen(link, fromHistory) {
    var links = Array.prototype.slice.call(document.querySelectorAll('a[data-gallery]'));
    galItems = links.map(function (a) {
      var img = a.querySelector('img');
      return {
        src: img ? img.currentSrc || img.src : a.href,
        link: a.getAttribute('href') || '',
        text: a.getAttribute('data-text') || '',
        description: a.getAttribute('data-description') || '',
        credits: a.getAttribute('data-credits') || ''
      };
    });
    if (!galItems.length) return;
    if (!gal) galBuild();
    var thumbs = gal.querySelector('.gal-thumbs');
    thumbs.textContent = '';
    galItems.forEach(function (item, i) {
      var b = document.createElement('button');
      b.type = 'button';
      b.setAttribute('aria-label', 'Image ' + (i + 1) + (item.text ? ': ' + item.text : ''));
      var t = document.createElement('img');
      t.src = item.src; t.alt = ''; t.loading = 'lazy';
      b.appendChild(t);
      thumbs.appendChild(b);
    });
    gal.classList.toggle('single', galItems.length < 2);
    galReturn = link;
    gal.hidden = false;
    root.classList.add('gal-open');
    galShow(links.indexOf(link));
    gal.querySelector('.gal-close').focus();
    // the open gallery is a step in the browser history, so the back button closes it and stays on the page
    if (!fromHistory) { try { history.pushState({ gallery: galIndex }, ''); } catch (e) {} }
  }
  function galClose(fromHistory) {
    if (!gal || gal.hidden) return;
    // closing by hand takes the same way as the back button: one step back, which then closes here
    if (!fromHistory && history.state && history.state.gallery !== undefined) { history.back(); return; }
    gal.hidden = true;
    root.classList.remove('gal-open');
    gal.querySelector('.gal-img').removeAttribute('src');
    if (galReturn && galReturn.focus) galReturn.focus({ preventScroll: true });
    galReturn = null;
  }
  window.addEventListener('popstate', function (ev) {
    var open = gal && !gal.hidden;
    if (ev.state && ev.state.gallery !== undefined) {
      // forward again after closing: the gallery comes back with the image it was opened with
      var link = document.querySelectorAll('a[data-gallery]')[ev.state.gallery];
      if (!open && link) galOpen(link, true);
    } else if (open) {
      galClose(true);
    }
  });
  document.addEventListener('click', function (ev) {
    if (ev.button !== 0 || ev.ctrlKey || ev.metaKey || ev.shiftKey || ev.altKey) return;
    var a = ev.target.closest('a[data-gallery]');
    if (!a) return;
    ev.preventDefault();
    galOpen(a);
  });
  document.addEventListener('keydown', function (ev) {
    if (!gal || gal.hidden) return;
    if (ev.key === 'Escape') { ev.preventDefault(); galClose(); }
    else if (ev.key === 'ArrowLeft') { ev.preventDefault(); galShow(galIndex - 1); }
    else if (ev.key === 'ArrowRight') { ev.preventDefault(); galShow(galIndex + 1); }
    else if (ev.key === 'Tab') {
      // keep the focus inside the overlay
      var stops = Array.prototype.filter.call(gal.querySelectorAll('button, a[href]'), function (el) { return el.offsetParent !== null; });
      if (!stops.length) return;
      var first = stops[0], last = stops[stops.length - 1];
      if (ev.shiftKey && document.activeElement === first) { ev.preventDefault(); last.focus(); }
      else if (!ev.shiftKey && document.activeElement === last) { ev.preventDefault(); first.focus(); }
    }
  });

  if (document.readyState === 'loading') document.addEventListener('DOMContentLoaded', syncToggle); else syncToggle();
  if (document.readyState === 'loading') document.addEventListener('DOMContentLoaded', thinAxisLabels); else thinAxisLabels();
})();
