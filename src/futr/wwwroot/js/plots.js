/* FUTR — hero plots on the home page, plain SVG + JS, no libraries.
   Several plots over the same civilization set, switched by a tab bar.
   The data comes from the page: <script type="application/json" id="plot-data">
   { universes: [{ id, name, acid }], civs: [{ u, name, href, pop, k, tl, dom, reach, pl, ships, names }] }
   names holds the tooltip texts of metrics with named levels, e.g. { tl: 'FTL (TL 9)', dom: 'Interstellar Empire (12)' }. */
(function () {
  'use strict';

  let UNIVERSES = [];
  let CIVS = [];
  let UMAP = {};

  /* ---------------- metric definitions ----------------
     pop = Population, k = Kardashev, tl = Techlevel, dom = Domain, reach = Reach, pl = Planets, ships = Warships.
     Logarithmic axes get their bounds from the data, see fitLogAxis. */
  const METRICS = {
    pop:   { label: 'Population', scale: 'log', min: 1e4,  max: 1e18, ticks: [], fmt: pow10 },
    k:     { label: 'Kardashev',  scale: 'lin', min: 0,    max: 3,    ticks: [0, 0.5, 1, 1.5, 2, 2.5, 3], fmt: v => v.toFixed(1) },
    tl:    { label: 'Techlevel',  scale: 'lin', min: 0,    max: 15,   ticks: [0, 3, 6, 9, 12, 15], fmt: v => 'TL ' + v },
    dom:   { label: 'Domain',     scale: 'lin', min: 0,    max: 20,   ticks: [0, 5, 10, 15, 20], fmt: v => String(v) },
    reach: { label: 'Reach',      scale: 'lin', min: 0,    max: 20,   ticks: [0, 5, 10, 15, 20], fmt: v => String(v) },
    pl:    { label: 'Planets',    scale: 'log', min: 0.5,  max: 1e7,  ticks: [], fmt: v => v < 1000 ? String(v) : pow10(v) },
    ships: { label: 'Warships',   scale: 'log', min: 5,    max: 2e6,  ticks: [], fmt: v => v < 1000 ? String(v) : pow10(v) },
  };

  /* ---------------- plots: the tab bar ---------------- */
  const PLOTS = [
    { id: 'tech',     tab: 'Tech',     title: 'Size against technology',   sub: 'Population × Techlevel · size = Reach',
      x: 'pop', y: 'tl', size: 'reach' },
    { id: 'kardashev', tab: 'Energy', title: 'Size against energy',        sub: 'Population × Kardashev · size = Planets', note: 'Energy use grows with population, but not for everybody at the same rate.',
      x: 'pop', y: 'k', size: 'pl' },
    { id: 'k-tl',     tab: 'Energy vs Tech', title: 'Energy against technology', sub: 'Kardashev × Techlevel · size = Population', note: 'High tech on little energy is possible: a Matrioshka brain running on fusion is still TL 7.',
      x: 'k', y: 'tl', size: 'pop' },
    { id: 'reach',    tab: 'Reach',    title: 'What they rule against where they can get', sub: 'Domain × Reach · size = Population', note: 'Above the line a civilization is present beyond what it governs.',
      x: 'dom', y: 'reach', size: 'pop', diag: true },
    { id: 'planets',  tab: 'Planets',  title: 'People per world',           sub: 'Planets × Population · size = Techlevel', note: 'Above the guide line worlds are crowded, below it they are thinly settled.',
      x: 'pl', y: 'pop', size: 'tl' },
    { id: 'fleet',    tab: 'Fleets',   title: 'Militarization',             sub: 'Population × Warships · size = Techlevel', note: 'Ships per head differ by orders of magnitude between the universes.',
      x: 'pop', y: 'ships', size: 'tl' },
  ];

  /* ---------------- helpers ---------------- */
  const SVGNS = 'http://www.w3.org/2000/svg';
  function el(tag, attrs, parent) {
    const n = document.createElementNS(SVGNS, tag);
    for (const k in attrs) n.setAttribute(k, attrs[k]);
    if (parent) parent.appendChild(n);
    return n;
  }
  function txt(parent, x, y, s, attrs) {
    const t = el('text', Object.assign({ x, y }, attrs || {}), parent);
    t.textContent = s;
    return t;
  }
  function esc(s) {
    return String(s).replace(/[&<>"']/g, c => ({ '&': '&amp;', '<': '&lt;', '>': '&gt;', '"': '&quot;', "'": '&#39;' }[c]));
  }
  const NAMES = ['', 'thousand', 'million', 'billion', 'trillion', 'quadrillion', 'quintillion'];
  function human(n) {
    if (n === null || n === undefined || isNaN(n)) return 'n/a';
    if (Math.abs(n) < 1000) return (Math.round(n * 100) / 100).toString();
    let e = Math.floor(Math.log10(Math.abs(n)) / 3);
    if (e >= NAMES.length) return n.toExponential(1);
    const m = n / Math.pow(10, e * 3);
    const s = m >= 100 ? Math.round(m) : (Math.round(m * 10) / 10);
    return s + ' ' + NAMES[e];
  }
  function pow10(v) {
    const sup = '⁰¹²³⁴⁵⁶⁷⁸⁹';
    const e = Math.round(Math.log10(v));
    return '10' + String(e).split('').map(d => d === '-' ? '⁻' : sup[+d]).join('');
  }
  function scaleFn(m, out0, out1) {
    if (m.scale === 'log') {
      const a = Math.log10(m.min), b = Math.log10(m.max);
      return v => out0 + (Math.log10(v) - a) / (b - a) * (out1 - out0);
    }
    return v => out0 + (v - m.min) / (m.max - m.min) * (out1 - out0);
  }
  function sizeFn(key) {
    const m = METRICS[key];
    if (m.scale === 'log') return v => v == null ? 6 : Math.max(6, Math.min(34, 4 + Math.log10(v) * 2.2));
    return v => v == null ? 6 : Math.max(6, Math.min(34, 5 + (v - m.min) / (m.max - m.min) * 26));
  }
  function has(c, key) { return c[key] !== null && c[key] !== undefined && !isNaN(c[key]); }
  // a value can be drawn if it exists and, on a logarithmic axis, is above zero
  function plottable(c, key) { return has(c, key) && (METRICS[key].scale !== 'log' || c[key] > 0); }
  const UNITS = { pop: 'Population', k: 'Kardashev', tl: 'Techlevel', dom: 'Domain', reach: 'Reach', pl: 'Planets', ships: 'Warships' };
  function fmtVal(key, v) {
    if (v == null) return 'n/a';
    if (key === 'k') return String(v);
    if (key === 'tl') return 'TL ' + v;
    return human(v);
  }

  /* Fit a logarithmic axis to the data: whole decades, half a decade of air where a value sits on the edge. */
  function fitLogAxis(key) {
    const m = METRICS[key];
    const values = CIVS.filter(c => has(c, key) && c[key] > 0).map(c => c[key]);
    if (!values.length) return;
    const lo = Math.min.apply(null, values), hi = Math.max.apply(null, values);
    let a = Math.floor(Math.log10(lo)), b = Math.ceil(Math.log10(hi));
    if (b <= a) b = a + 1;
    m.min = Math.pow(10, a) * (lo < Math.pow(10, a) * 1.5 ? 0.5 : 1);
    m.max = Math.pow(10, b) * (hi > Math.pow(10, b) / 1.5 ? 2 : 1);
    const step = (b - a) > 8 ? 2 : 1;
    m.ticks = [];
    for (let e = a; e <= b; e += step) m.ticks.push(Math.pow(10, e));
  }
  /* Linear axes keep their fixed range unless a value lies outside of it. */
  function fitLinAxis(key) {
    const m = METRICS[key];
    const values = CIVS.filter(c => has(c, key)).map(c => c[key]);
    if (!values.length) return;
    const hi = Math.max.apply(null, values);
    if (hi <= m.max) return;
    const step = m.ticks[1] - m.ticks[0];
    while (m.max < hi) { m.max += step; m.ticks.push(m.max); }
  }

  /* Labels for orientation: the civilizations at the edges of the plot. */
  function pickLabels(shown, plot) {
    const picks = [];
    function add(c) { if (c && picks.indexOf(c) === -1) picks.push(c); }
    function extreme(key, sign) {
      return shown.reduce((best, c) => best === null || sign * (c[key] - best[key]) > 0 ? c : best, null);
    }
    add(extreme(plot.x, 1));
    add(extreme(plot.y, 1));
    add(extreme(plot.x, -1));
    add(extreme(plot.y, -1));
    // the newest snapshot of the real world as a reference point
    const real = shown.filter(c => UMAP[c.u] && UMAP[c.u].acid);
    if (real.length) add(real.reduce((best, c) => c[plot.x] + c[plot.y] > best[plot.x] + best[plot.y] ? c : best));
    return picks.slice(0, 5);
  }

  /* ---------------- one plot ---------------- */
  function drawPlot(root, plot, state) {
    const host = root.querySelector('.chart-host');
    host.innerHTML = '';
    const W = 640, H = 470, m = { t: 34, r: 28, b: 54, l: 58 };
    const MX = METRICS[plot.x], MY = METRICS[plot.y];
    const svg = el('svg', { viewBox: `0 0 ${W} ${H}`, role: 'img', 'aria-label': `${MX.label} versus ${MY.label} of all civilizations` });
    host.appendChild(svg);

    const x = scaleFn(MX, m.l, W - m.r);
    const y = scaleFn(MY, H - m.b, m.t);
    const r = sizeFn(plot.size);

    // grid + axes
    MX.ticks.forEach(v => {
      el('line', { x1: x(v), x2: x(v), y1: m.t, y2: H - m.b, class: 'grid-line' }, svg);
      txt(svg, x(v), H - m.b + 18, MX.fmt(v), { class: 'tick', 'text-anchor': 'middle' });
    });
    MY.ticks.forEach(v => {
      el('line', { x1: m.l, x2: W - m.r, y1: y(v), y2: y(v), class: 'grid-line' }, svg);
      txt(svg, m.l - 10, y(v) + 4, MY.fmt(v), { class: 'tick', 'text-anchor': 'end' });
    });
    if (plot.diag) {
      const lo = Math.max(MX.min, MY.min), hi = Math.min(MX.max, MY.max);
      el('line', { x1: x(lo), y1: y(lo), x2: x(hi), y2: y(hi), class: 'guide-line' }, svg);
      txt(svg, x(hi) - 6, y(hi) + 14, 'DOMAIN = REACH', { class: 'guide-label', 'text-anchor': 'end' });
    }
    if (plot.id === 'planets') {
      // guide: 10 billion people per planet, clipped to the plot area
      const a = Math.max(MX.min, MY.min / 1e10), b = Math.min(MX.max, MY.max / 1e10);
      if (b > a) {
        el('line', { x1: x(a), y1: y(a * 1e10), x2: x(b), y2: y(b * 1e10), class: 'guide-line' }, svg);
        txt(svg, x(b) - 8, y(b * 1e10) + 16, '10 BILLION PER WORLD', { class: 'guide-label', 'text-anchor': 'end' });
      }
    }
    el('line', { x1: m.l, x2: W - m.r, y1: H - m.b, y2: H - m.b, class: 'axis-line' }, svg);
    el('line', { x1: m.l, x2: m.l, y1: m.t, y2: H - m.b, class: 'axis-line' }, svg);
    txt(svg, W - m.r, H - 12, MX.label.toUpperCase() + ' →', { class: 'axis-label', 'text-anchor': 'end' });
    txt(svg, m.l, m.t - 12, '↑ ' + MY.label.toUpperCase(), { class: 'axis-label', 'text-anchor': 'start' });

    // bubbles, biggest first so small ones stay clickable
    const shown = CIVS.filter(c => plottable(c, plot.x) && plottable(c, plot.y));
    const sorted = shown.slice().sort((a, b) => (b[plot.size] || 0) - (a[plot.size] || 0));
    const groups = {};
    const tip = root.querySelector('.chart-tip');
    sorted.forEach(c => {
      const u = UMAP[c.u];
      if (!u) return;
      const g = groups[c.u] || (groups[c.u] = el('g', { 'data-u': c.u, class: u.acid ? 'series acid' : 'series' }, svg));
      const link = c.href ? el('a', { href: c.href }, g) : g;
      const circ = el('circle', { cx: x(c[plot.x]), cy: y(c[plot.y]), r: r(c[plot.size]), class: 'bubble', tabindex: c.href ? -1 : 0 }, link);
      const title = el('title', {}, circ);
      title.textContent = `${c.name} · ${u.name}`;
      const show = () => {
        tip.innerHTML = `<b>${esc(c.name)}</b><span class="u">${esc(u.name)}</span>` +
          [plot.x, plot.y, plot.size].map(k => `${UNITS[k]} ${esc(c.names && c.names[k] || fmtVal(k, c[k]))}`).join('<br>');
        const bb = circ.getBoundingClientRect(), rb = root.getBoundingClientRect();
        tip.style.left = (bb.left - rb.left + bb.width / 2) + 'px';
        tip.style.top = (bb.top - rb.top) + 'px';
        tip.classList.add('show');
      };
      const hide = () => tip.classList.remove('show');
      link.addEventListener('mouseenter', show);
      link.addEventListener('focus', show, true);
      link.addEventListener('mouseleave', hide);
      link.addEventListener('blur', hide, true);
    });

    // orientation labels, pushed up or down so they do not sit on the bubble
    pickLabels(shown, plot).forEach((c, i) => {
      const above = i % 2 === 0;
      const dy = above ? -(r(c[plot.size]) + 6) : (r(c[plot.size]) + 14);
      // near the edges the label grows inwards, so it is never cut off
      const cx = x(c[plot.x]);
      const anchor = cx < m.l + 110 ? 'start' : cx > W - m.r - 110 ? 'end' : 'middle';
      const name = c.name.length > 26 ? c.name.slice(0, 25).trim() + '…' : c.name;
      txt(svg, cx, y(c[plot.y]) + dy, name.toUpperCase(), { class: 'bubble-label', 'text-anchor': anchor });
    });

    // footer: how many civilizations this plot can show
    root.querySelector('.chart-count').textContent = `${shown.length} of ${CIVS.length} civilizations have both values. ${plot.note || ''}`;

    state.groups = groups;
    state.present = UNIVERSES.filter(u => groups[u.id]);
    applyLegend(root, state);
  }

  /* ---------------- legend: click to isolate a universe ---------------- */
  function applyLegend(root, state) {
    const legend = root.querySelector('.legend');
    legend.innerHTML = '';
    const present = state.present;
    // keep the user's selection across plots, but never end up with nothing visible
    if (![...state.active].some(id => present.find(u => u.id === id))) present.forEach(u => state.active.add(u.id));
    const all = present.every(u => state.active.has(u.id));
    function paint() {
      present.forEach(u => state.groups[u.id].classList.toggle('series-dim', !state.active.has(u.id)));
      legend.querySelectorAll('button[data-u]').forEach(b => b.setAttribute('aria-pressed', String(state.active.has(b.dataset.u))));
    }
    const MAXVIS = 8;
    function makeBtn(u) {
      const b = document.createElement('button');
      b.type = 'button'; b.dataset.u = u.id;
      if (u.acid) b.classList.add('acid');
      b.appendChild(document.createElement('i'));
      b.appendChild(document.createTextNode(u.name));
      b.addEventListener('click', () => {
        const on = state.active.has(u.id);
        const allOn = present.every(p => state.active.has(p.id));
        if (on && allOn) { present.forEach(p => state.active.delete(p.id)); state.active.add(u.id); }
        else if (on) state.active.delete(u.id); else state.active.add(u.id);
        if (!present.some(p => state.active.has(p.id))) present.forEach(p => state.active.add(p.id));
        paint();
      });
      return b;
    }
    present.slice(0, MAXVIS).forEach(u => legend.appendChild(makeBtn(u)));
    if (present.length > MAXVIS) {
      const more = document.createElement('button');
      more.type = 'button'; more.className = 'legend-more'; more.textContent = `+${present.length - MAXVIS} more`;
      more.addEventListener('click', () => {
        present.slice(MAXVIS).forEach(u => legend.insertBefore(makeBtn(u), more));
        more.remove(); paint();
      });
      legend.appendChild(more);
    }
    if (all) present.forEach(u => state.active.add(u.id));
    paint();
  }

  /* ---------------- tab bar ---------------- */
  function chartPanel(root) {
    const tabs = root.querySelector('.chart-tabs');
    const state = { active: new Set(UNIVERSES.map(u => u.id)), groups: {}, present: [] };
    function select(plot) {
      tabs.querySelectorAll('button').forEach(b => b.setAttribute('aria-selected', String(b.dataset.plot === plot.id)));
      root.querySelector('.chart-title h2').textContent = plot.title;
      root.querySelector('.chart-title span').textContent = plot.sub;
      drawPlot(root, plot, state);
    }
    PLOTS.forEach(p => {
      const b = document.createElement('button');
      b.type = 'button'; b.role = 'tab'; b.dataset.plot = p.id; b.textContent = p.tab;
      b.addEventListener('click', () => select(p));
      tabs.appendChild(b);
    });
    const fromHash = PLOTS.find(p => '#plot-' + p.id === location.hash);
    select(fromHash || PLOTS[0]);
  }

  function init() {
    const panel = document.querySelector('[data-plots]');
    const source = document.getElementById('plot-data');
    if (!panel || !source) return;
    let data;
    try { data = JSON.parse(source.textContent); } catch (e) { return; }
    UNIVERSES = data.universes || [];
    CIVS = data.civs || [];
    UMAP = Object.fromEntries(UNIVERSES.map(u => [u.id, u]));
    Object.keys(METRICS).forEach(key => (METRICS[key].scale === 'log' ? fitLogAxis : fitLinAxis)(key));
    chartPanel(panel);
  }
  if (document.readyState === 'loading') document.addEventListener('DOMContentLoaded', init); else init();
})();
