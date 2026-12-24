// Image Sorter (localhost only): drag and drop images between the areas of one universe, then save to /data.
(function () {
    const root = document.getElementById('isort');
    if (!root || !window.Sortable) return;

    const status = document.getElementById('isort-status');
    const saveBtn = document.getElementById('isort-save');
    const discardBtn = document.getElementById('isort-discard');
    const resultBox = document.getElementById('isort-result');
    const areas = [...root.querySelectorAll('.isort-area')];
    const order = grid => [...grid.children].map(t => t.dataset.src);
    const gridOf = area => area.querySelector('.isort-grid');
    const unused = gridOf(document.getElementById('isort-unused'));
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
    });

    // Dragging an image onto the header of a collapsed area opens it temporarily.
    // It closes again on drop or as soon as the pointer leaves the area.
    const tempOpen = new Set();
    let dragging = false;
    let flashArea = null;

    function closeTemp(except) {
        tempOpen.forEach(a => {
            if (a === except) return;
            tempOpen.delete(a);
            a.classList.remove('temp-open');
            setCollapsed(a, true);
        });
    }

    // Ctrl at the start of a drag leaves the original standing while dragging.
    // Ctrl at drop time decides in the end: copy (original stays or comes back)
    // or move (original goes). Native drag and drop delivers no key events,
    // so read ctrlKey from pointerdown, dragstart, dragover and drop.
    let ctrl = false;
    let startCtrl = false;
    const readStartCtrl = e => { if (!dragging) startCtrl = e.ctrlKey; };
    document.addEventListener('pointerdown', readStartCtrl, true);
    document.addEventListener('dragstart', readStartCtrl, true);
    function trackCtrl(e) {
        if (!dragging) return;
        ctrl = e.ctrlKey;
        root.classList.toggle('copy-mode', ctrl);
    }
    document.addEventListener('drop', trackCtrl, true);

    // Capture phase: Sortable stops dragover from bubbling out of its lists
    document.addEventListener('dragover', e => {
        trackCtrl(e);
        if (!dragging || !(e.target instanceof Element)) return;
        const area = e.target.closest('.isort-area');
        closeTemp(area);
        if (area && area.classList.contains('collapsed') && e.target.closest('header')) {
            setCollapsed(area, false);
            area.classList.add('temp-open');
            tempOpen.add(area);
        }
    }, true);

    // Detail view: a click on a tile (not a drag) opens the image at half the page width
    // under the pointer. The next click anywhere closes it and does nothing else.
    const detail = document.createElement('div');
    detail.className = 'isort-detail';
    detail.hidden = true;
    const detailImg = detail.appendChild(document.createElement('img'));
    detailImg.alt = '';
    const detailCap = detail.appendChild(document.createElement('div'));
    detailCap.className = 'isort-detail-cap';
    document.body.appendChild(detail);

    function closeDetail() {
        detail.hidden = true;
    }

    function openDetail(tile, x, y) {
        const place = () => {
            if (detail.hidden) return;
            const margin = 8;
            const r = detail.getBoundingClientRect();
            const clamp = (v, size, max) => Math.max(margin, Math.min(v - size / 2, max - size - margin));
            detail.style.left = clamp(x, r.width, document.documentElement.clientWidth) + 'px';
            detail.style.top = clamp(y, r.height, window.innerHeight) + 'px';
            detail.style.visibility = '';
        };
        detailImg.onload = detailImg.onerror = place;
        detailImg.src = tile.querySelector('img').src;
        detailCap.textContent = tile.title || tile.getAttribute("data-tip") || "";
        detail.style.visibility = 'hidden';
        detail.hidden = false;
        if (detailImg.complete) place();
    }

    document.addEventListener('click', e => {
        if (!detail.hidden) {
            closeDetail();
            e.preventDefault();
            e.stopPropagation();
            return;
        }
        const tile = e.target instanceof Element ? e.target.closest('.isort-tile') : null;
        if (tile && root.contains(tile)) openDetail(tile, e.clientX, e.clientY);
    }, true);
    document.addEventListener('keydown', e => { if (e.key === 'Escape') closeDetail(); });

    function dragStart() {
        closeDetail();
        dragging = true;
        ctrl = startCtrl;
        root.classList.toggle('copy-mode', ctrl);
    }
    function dragEnd() {
        dragging = false;
        root.classList.remove('copy-mode', 'from-unused');
        closeTemp(null);
        if (flashArea) {
            const a = flashArea;
            flashArea = null;
            a.classList.add('flash');
            setTimeout(() => a.classList.remove('flash'), 900);
        }
    }

    // Leave a copy of a moved tile at its old place
    function copyBack(e) {
        const copy = e.item.cloneNode(true);
        copy.classList.remove('sortable-chosen', 'sortable-ghost', 'sortable-drag');
        copy.removeAttribute('style');
        copy.removeAttribute('draggable');
        e.from.insertBefore(copy, e.from.children[e.oldIndex] || null);
    }

    // Drag and drop: move, reorder, Ctrl = copy
    areas.map(gridOf).forEach(grid => {
        const sortable = Sortable.create(grid, {
            group: {
                name: 'images',
                pull: () => (startCtrl && grid !== unused) ? 'clone' : true,
                put: true,
            },
            animation: 150,
            sort: grid !== unused,   // the order of Unbenutzt does not matter
            revertOnSpill: true,
            onStart: () => {
                dragStart();
                root.classList.toggle('from-unused', grid === unused);
                // Copy mode from the start: the original stays, so no reordering in its own area
                if (startCtrl && grid !== unused) sortable.option('sort', false);
            },
            onEnd: () => {
                sortable.option('sort', grid !== unused);
                dragEnd();
            },
            onAdd: e => {
                const src = e.item.dataset.src;
                const duplicate = [...e.to.children].some(t => t !== e.item && t.dataset.src === src);
                const cloned = e.pullMode === 'clone';
                if (duplicate) {
                    // Already in Unbenutzt: the image just leaves its area. Elsewhere: undo.
                    if (cloned || e.to === unused) e.item.remove();
                    else e.from.insertBefore(e.item, e.from.children[e.oldIndex] || null);
                } else {
                    const copy = ctrl && e.from !== unused && e.to !== unused;
                    if (copy && !cloned) copyBack(e);
                    if (!copy && cloned) e.clone.remove();
                    e.item.classList.add('changed');
                    const area = e.to.closest('.isort-area');
                    if (area && tempOpen.has(area)) flashArea = area;
                }
                refresh();
            },
            onUpdate: e => { e.item.classList.add('changed'); refresh(); },
            onRemove: () => refresh(),
        });
    });

    // Trash can: only images of Unbenutzt that are unused in the saved data can be dropped here.
    // The tile goes back to Unbenutzt at once; it only disappears after the dialog and the server confirmed.
    const unusedArea = document.getElementById('isort-unused');
    const savedUnused = new Set(order(unused));
    const dialog = document.getElementById('isort-delete-dialog');
    const deleteOk = document.getElementById('isort-delete-ok');
    let deleteTile = null;

    // The server says whether something still uses the image. Then only its entry goes and the file stays.
    async function askDelete(tile) {
        const src = tile.dataset.src;
        let usedIn;
        try {
            const response = await fetch(root.dataset.usageUrl + '&src=' + encodeURIComponent(src));
            if (!response.ok) throw new Error('HTTP ' + response.status);
            usedIn = (await response.json()).usedIn;
        } catch (err) {
            showResult('Verwendung nicht prüfbar, nichts gelöscht: ' + err.message, true);
            return;
        }
        if (dialog.open) return;
        const local = src.startsWith(root.dataset.artworkUrl) || src.startsWith('/proxy/');
        deleteTile = tile;
        document.getElementById('isort-delete-img').src = tile.querySelector('img').src;
        document.getElementById('isort-delete-cap').textContent = tile.title || tile.getAttribute("data-tip") || "";
        document.getElementById('isort-delete-src').textContent = src;
        document.getElementById('isort-delete-title').textContent = usedIn ? 'Bild aus Unbenutzt entfernen?' : 'Bild wirklich löschen?';
        deleteOk.textContent = usedIn ? 'Entfernen' : 'Löschen';
        document.getElementById('isort-delete-warn').textContent = usedIn
            ? 'Wird noch benutzt in ' + usedIn + '. Nur der Eintrag in unused.yaml wird entfernt, die Bilddatei bleibt.'
            : local
                ? 'Wird nirgends mehr benutzt. Die Bilddatei und die Metadaten in unused.yaml werden gelöscht.'
                : 'Externes Bild: nur die Metadaten in unused.yaml werden gelöscht.';
        deleteOk.disabled = false;
        dialog.showModal();
        document.getElementById('isort-delete-cancel').focus();
    }

    document.getElementById('isort-delete-cancel').addEventListener('click', () => dialog.close());
    dialog.addEventListener('close', () => { deleteTile = null; });

    deleteOk.addEventListener('click', async () => {
        const tile = deleteTile;
        if (!tile) return;
        const src = tile.dataset.src;
        deleteOk.disabled = true;
        try {
            const token = root.querySelector('input[name="__RequestVerificationToken"]').value;
            const response = await fetch(root.dataset.deleteUrl, {
                method: 'POST',
                headers: { 'Content-Type': 'application/json', 'RequestVerificationToken': token },
                body: JSON.stringify({ version: root.dataset.version, src: src }),
            });
            const data = await response.json().catch(() => ({ ok: false, error: 'HTTP ' + response.status }));
            if (!data.ok) throw new Error(data.error || 'Fehler beim Löschen');
            // Other unsaved changes stay valid: only unused.yaml and the image file changed
            root.dataset.version = data.version;
            savedUnused.delete(src);
            initial.set(unusedArea, initial.get(unusedArea).split('\n').filter(s => s !== src).join('\n'));
            tile.remove();
            const lines = data.deleted.map(f => 'Datei gelöscht: ' + f).concat(data.changed.map(f => 'Geändert: ' + f));
            if (data.usedIn) lines.unshift('Bilddatei bleibt, benutzt in: ' + data.usedIn);
            showResult((data.usedIn ? 'Aus Unbenutzt entfernt: ' : 'Gelöscht: ') + src + (lines.length ? '\n' + lines.join('\n') : ''), false);
        } catch (err) {
            showResult(err.message, true);
        }
        dialog.close();
        refresh();
    });

    Sortable.create(document.getElementById('isort-trash-drop'), {
        group: { name: 'images', pull: false, put: (to, from) => from.el === unused },
        sort: false,
        animation: 0,
        onAdd: e => {
            const tile = e.item;
            unused.insertBefore(tile, unused.children[e.oldIndex] || null);
            refresh();
            if (savedUnused.has(tile.dataset.src)) {
                askDelete(tile);
            } else {
                showResult('Dieses Bild ist erst nach dem Speichern unbenutzt. Erst speichern, dann löschen:\n' + tile.dataset.src, true);
            }
        },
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
                text += '\n\nJetzt unbenutzt:\n' + data.orphaned.join('\n');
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
