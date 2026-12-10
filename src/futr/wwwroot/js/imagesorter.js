// Image Sorter (localhost only): drag and drop images between the areas of one universe, then save to /data.
(function () {
    const root = document.getElementById('isort');
    if (!root || !window.Sortable) return;

    const status = document.getElementById('isort-status');
    const saveBtn = document.getElementById('isort-save');
    const discardBtn = document.getElementById('isort-discard');
    const resultBox = document.getElementById('isort-result');
    const trash = document.getElementById('isort-trash');
    const areas = [...root.querySelectorAll('.isort-area')];
    const order = grid => [...grid.children].map(t => t.dataset.src);
    const gridOf = area => area.querySelector('.isort-grid');
    const initial = new Map(areas.map(a => [a, order(gridOf(a)).join('\n')]));
    const resultKey = 'futr-isort-result';
    let saving = false;

    function changedAreas() {
        return areas.filter(a => order(gridOf(a)).join('\n') !== initial.get(a));
    }

    function refresh() {
        areas.forEach(a => {
            const grid = gridOf(a);
            a.querySelector('.isort-count').textContent = grid.children.length;
            const peek = a.querySelector('.isort-peek');
            const first = grid.querySelector('.isort-tile img');
            if (peek && first) peek.src = first.src;
            if (peek) peek.hidden = !first;
        });
        const n = changedAreas().length;
        status.textContent = n ? n + (n === 1 ? ' Bereich' : ' Bereiche') + ' geändert, nicht gespeichert' : 'keine Änderungen';
        status.className = 'isort-status' + (n ? '' : ' clean');
        saveBtn.disabled = discardBtn.disabled = !n || saving;
    }

    function showResult(text, isError) {
        resultBox.textContent = text;
        resultBox.classList.toggle('error', !!isError);
        resultBox.hidden = !text;
    }

    // Collapsible areas
    function setCollapsed(area, collapsed) {
        area.classList.toggle('collapsed', collapsed);
        area.querySelector('.isort-toggle').setAttribute('aria-expanded', collapsed ? 'false' : 'true');
    }
    areas.forEach(area => {
        area.querySelector('.isort-toggle').addEventListener('click', () => setCollapsed(area, !area.classList.contains('collapsed')));

        // Holding a dragged image over a collapsed area opens it
        const header = area.querySelector('header');
        let timer = 0;
        header.addEventListener('dragenter', () => {
            if (!area.classList.contains('collapsed')) return;
            area.classList.add('drop-hover');
            clearTimeout(timer);
            timer = setTimeout(() => { area.classList.remove('drop-hover'); setCollapsed(area, false); }, 450);
        });
        header.addEventListener('dragleave', e => {
            if (header.contains(e.relatedTarget)) return;
            clearTimeout(timer);
            area.classList.remove('drop-hover');
        });
        header.addEventListener('drop', () => { clearTimeout(timer); area.classList.remove('drop-hover'); });
    });

    // Drag and drop: move, reorder, Ctrl = copy
    [...areas.map(gridOf), trash].forEach(grid => {
        Sortable.create(grid, {
            group: {
                name: 'images',
                pull: (to, from, dragEl, evt) => (evt && evt.ctrlKey && grid !== trash) ? 'clone' : true,
                put: true,
            },
            animation: 150,
            onAdd: e => {
                const src = e.item.dataset.src;
                const duplicate = e.to !== trash && [...e.to.children].some(t => t !== e.item && t.dataset.src === src);
                if (duplicate) {
                    if (e.pullMode === 'clone') {
                        e.item.remove();
                    } else {
                        e.from.insertBefore(e.item, e.from.children[e.oldIndex] || null);
                    }
                } else {
                    e.item.classList.add('changed');
                }
                refresh();
            },
            onUpdate: e => { e.item.classList.add('changed'); refresh(); },
            onRemove: () => refresh(),
        });
    });

    discardBtn.addEventListener('click', () => {
        if (confirm('Alle ungespeicherten Änderungen verwerfen?')) {
            window.removeEventListener('beforeunload', warnUnsaved);
            location.reload();
        }
    });

    saveBtn.addEventListener('click', async () => {
        const body = { version: root.dataset.version, areas: {} };
        changedAreas().forEach(a => { body.areas[a.dataset.key] = order(gridOf(a)); });
        saving = true;
        refresh();
        status.textContent = 'speichere …';
        try {
            const token = root.querySelector('input[name="__RequestVerificationToken"]').value;
            const response = await fetch(root.dataset.saveUrl, {
                method: 'POST',
                headers: { 'Content-Type': 'application/json', 'RequestVerificationToken': token },
                body: JSON.stringify(body),
            });
            const data = await response.json().catch(() => ({ ok: false, error: 'HTTP ' + response.status }));
            if (!data.ok) throw new Error(data.error || 'Fehler beim Speichern');
            let text = data.changed.length
                ? 'Gespeichert, ' + data.changed.length + ' Dateien geändert:\n' + data.changed.join('\n')
                : 'Keine Änderung in den Dateien.';
            if (data.orphaned.length) {
                text += '\n\nNicht mehr verwendet (Dateien bleiben liegen):\n' + data.orphaned.join('\n');
            }
            try { sessionStorage.setItem(resultKey, text); } catch (e) { }
            window.removeEventListener('beforeunload', warnUnsaved);
            location.reload();
        } catch (err) {
            saving = false;
            refresh();
            status.textContent = 'nicht gespeichert';
            status.className = 'isort-status error';
            showResult(err.message, true);
        }
    });

    function warnUnsaved(e) {
        if (changedAreas().length) { e.preventDefault(); e.returnValue = ''; }
    }
    window.addEventListener('beforeunload', warnUnsaved);

    try {
        const text = sessionStorage.getItem(resultKey);
        if (text) { sessionStorage.removeItem(resultKey); showResult(text, false); }
    } catch (e) { }

    refresh();
})();
