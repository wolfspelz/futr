/* FUTR editorial menu (localhost only): approve, reject and restore entries that are researched but not verified yet.
   Every entry that can be decided has a button with data-editorial="<key>". The menu is one element for the whole page.
   New menu entries go into ITEMS. Buttons with data-review="approve|reject|restore" and data-key do the same without the menu. */
(function () {
  var NAME_KEY = 'futr-reviewer';
  var NAME_RX = /^[A-Za-z0-9](?:-?[A-Za-z0-9]){0,38}$/;

  var ITEMS = [
    { id: 'approve', label: 'Freigeben', run: approve },
    { id: 'reject', label: 'Ablehnen', run: reject },
    { id: 'edit', label: 'Ändern', disabled: true, hint: 'Kommt später' }
  ];

  function reviewer() {
    try { return localStorage.getItem(NAME_KEY) || ''; } catch (e) { return ''; }
  }
  function setReviewer(name) {
    try { localStorage.setItem(NAME_KEY, name); } catch (e) {}
  }

  function el(tag, attrs, text) {
    var node = document.createElement(tag);
    Object.keys(attrs || {}).forEach(function (k) { node.setAttribute(k, attrs[k]); });
    if (text != null) node.textContent = text;
    return node;
  }

  /* ---- requests ---- */
  function post(action, body) {
    var token = document.querySelector('input[name="__RequestVerificationToken"]');
    return fetch('/Incoming?handler=' + action, {
      method: 'POST',
      headers: { 'Content-Type': 'application/json', 'RequestVerificationToken': token ? token.value : '' },
      body: JSON.stringify(body)
    }).then(function (response) {
      return response.json().catch(function () { return { ok: false, error: 'Fehler ' + response.status }; });
    }, function () {
      return { ok: false, error: 'Der Server antwortet nicht.' };
    });
  }

  /* ---- dialog: asks for the name of the reviewer and, when rejecting, for the reason ---- */
  var dialog = null;
  function ask(options) {
    if (!dialog) {
      dialog = el('dialog', { 'class': 'ed-dialog' });
      document.body.appendChild(dialog);
    }
    dialog.textContent = '';
    var form = el('form', { method: 'dialog' });
    form.appendChild(el('h2', {}, options.heading));
    form.appendChild(el('p', { 'class': 'ed-sub' }, options.title || ''));
    form.appendChild(el('label', { 'for': 'ed-name' }, 'Dein GitHub-Name'));
    var name = el('input', { id: 'ed-name', type: 'text', autocomplete: 'off', spellcheck: 'false', maxlength: '39' });
    name.value = reviewer();
    form.appendChild(name);
    var reason = null;
    if (options.reason) {
      form.appendChild(el('label', { 'for': 'ed-reason' }, 'Grund (kann leer bleiben)'));
      reason = el('textarea', { id: 'ed-reason', maxlength: '500' });
      form.appendChild(reason);
    }
    var error = el('p', { 'class': 'ed-error', role: 'alert' });
    form.appendChild(error);
    var actions = el('div', { 'class': 'ed-actions' });
    var cancel = el('button', { type: 'button', 'class': 'btn' }, 'Abbrechen');
    var ok = el('button', { type: 'submit', 'class': 'btn primary' }, options.ok);
    actions.appendChild(cancel);
    actions.appendChild(ok);
    form.appendChild(actions);
    dialog.appendChild(form);

    cancel.addEventListener('click', function () { dialog.close(); });
    form.addEventListener('submit', function (ev) {
      ev.preventDefault();
      var value = name.value.trim();
      if (!NAME_RX.test(value)) {
        error.textContent = 'Das ist kein GitHub-Name.';
        name.focus();
        return;
      }
      setReviewer(value);
      if (!options.run) {
        dialog.close();
        return;
      }
      ok.disabled = true;
      options.run(value, reason ? reason.value : '').then(function (result) {
        ok.disabled = false;
        if (result.ok) {
          dialog.close();
          location.reload();
        } else {
          error.textContent = result.error || 'Das hat nicht geklappt.';
        }
      });
    });
    dialog.showModal();
    (reason && name.value ? reason : name).focus();
  }

  /* ---- actions ---- */
  function done(result) {
    if (result.ok) {
      location.reload();
    } else {
      ask({ heading: 'Das hat nicht geklappt', title: result.error || '', ok: 'Schließen' });
    }
  }

  function approve(key, title) {
    var name = reviewer();
    if (NAME_RX.test(name)) {
      post('Approve', { key: key, name: name }).then(done);
    } else {
      ask({ heading: 'Freigeben', title: title, ok: 'Freigeben', run: function (n) { return post('Approve', { key: key, name: n }); } });
    }
  }

  function reject(key, title) {
    ask({ heading: 'Ablehnen', title: title, ok: 'Ablehnen', reason: true, run: function (n, reason) { return post('Reject', { key: key, name: n, reason: reason }); } });
  }

  function restore(key) {
    post('Restore', { key: key }).then(done);
  }

  /* ---- menu ---- */
  var menu = null;
  var opener = null;

  function closeMenu() {
    if (menu) menu.remove();
    if (opener) opener.setAttribute('aria-expanded', 'false');
    menu = null;
    opener = null;
  }

  function openMenu(button) {
    closeMenu();
    var key = button.getAttribute('data-editorial');
    var title = button.getAttribute('data-editorial-title') || '';
    menu = el('div', { 'class': 'ed-menu', role: 'menu' });
    menu.appendChild(el('div', { 'class': 'ed-title' }, title));
    ITEMS.forEach(function (item) {
      var b = el('button', { type: 'button', role: 'menuitem' }, item.label);
      if (item.disabled) {
        b.disabled = true;
        if (item.hint) b.title = item.hint;
      } else {
        b.addEventListener('click', function () {
          closeMenu();
          item.run(key, title);
        });
      }
      menu.appendChild(b);
    });
    var who = el('button', { type: 'button', role: 'menuitem', 'class': 'ed-who' }, reviewer() ? 'als ' + reviewer() : 'Name eintragen');
    who.addEventListener('click', function () {
      closeMenu();
      ask({ heading: 'Wer gibt frei?', title: 'Der Name steht in verifiedBy und rejectedBy.', ok: 'Merken' });
    });
    menu.appendChild(who);

    document.body.appendChild(menu);
    var box = button.getBoundingClientRect();
    var left = Math.min(box.left + window.scrollX, window.scrollX + document.documentElement.clientWidth - menu.offsetWidth - 8);
    menu.style.left = Math.max(window.scrollX + 8, left) + 'px';
    menu.style.top = (box.bottom + window.scrollY + 4) + 'px';
    opener = button;
    button.setAttribute('aria-expanded', 'true');
    var first = menu.querySelector('button:not(:disabled)');
    if (first) first.focus();
  }

  document.addEventListener('click', function (ev) {
    var target = ev.target instanceof Element ? ev.target : null;
    var button = target && target.closest('[data-editorial]');
    if (button) {
      ev.preventDefault();
      ev.stopPropagation();
      if (opener === button) closeMenu(); else openMenu(button);
      return;
    }
    var direct = target && target.closest('[data-review]');
    if (direct) {
      var key = direct.getAttribute('data-key');
      var title = direct.getAttribute('data-title') || '';
      var action = direct.getAttribute('data-review');
      if (action === 'approve') approve(key, title);
      else if (action === 'reject') reject(key, title);
      else if (action === 'restore') restore(key);
      return;
    }
    if (menu && !(target && menu.contains(target))) closeMenu();
  });
  document.addEventListener('keydown', function (ev) {
    if (ev.key === 'Escape' && menu) {
      var back = opener;
      closeMenu();
      if (back) back.focus();
    }
  });
})();
