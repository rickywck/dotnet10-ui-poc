// Light / dark colour theme.
// Identical copy in all three apps - keep them byte-for-byte the same.
// Load synchronously in <head>, before the stylesheets, so the theme is set before first paint.
(function () {
    var storageKey = 'theme';
    var root = document.documentElement;
    var current;

    function readSaved() {
        try {
            var value = window.localStorage.getItem(storageKey);
            return value === 'light' || value === 'dark' ? value : null;
        } catch (e) {
            return null;
        }
    }

    function save(theme) {
        try {
            window.localStorage.setItem(storageKey, theme);
        } catch (e) {
            // Storage unavailable: the choice applies to the current page view only.
        }
    }

    function preferred() {
        var saved = readSaved();
        if (saved) {
            return saved;
        }
        return window.matchMedia && window.matchMedia('(prefers-color-scheme: dark)').matches ? 'dark' : 'light';
    }

    function syncSwitch() {
        var groups = document.querySelectorAll('.theme-switch');
        for (var i = 0; i < groups.length; i++) {
            groups[i].hidden = false;
        }
        var buttons = document.querySelectorAll('[data-theme-value]');
        for (var j = 0; j < buttons.length; j++) {
            buttons[j].setAttribute('aria-pressed', buttons[j].getAttribute('data-theme-value') === current ? 'true' : 'false');
        }
    }

    function apply(theme) {
        current = theme;
        if (root.getAttribute('data-bs-theme') !== theme) {
            root.setAttribute('data-bs-theme', theme);
        }
        syncSwitch();
    }

    apply(preferred());

    document.addEventListener('click', function (event) {
        var target = event.target;
        var button = target && target.closest ? target.closest('[data-theme-value]') : null;
        if (!button) {
            return;
        }
        var theme = button.getAttribute('data-theme-value');
        if (theme !== 'light' && theme !== 'dark') {
            return;
        }
        save(theme);
        apply(theme);
    });

    // Blazor enhanced navigation patches the DOM from the server response, which can drop the
    // <html> attribute and reset the switch; restore both whenever that happens.
    if (window.MutationObserver) {
        new MutationObserver(function () {
            if (root.getAttribute('data-bs-theme') !== current) {
                root.setAttribute('data-bs-theme', current);
            }
        }).observe(root, { attributes: true, attributeFilter: ['data-bs-theme'] });
    }

    document.addEventListener('DOMContentLoaded', function () {
        syncSwitch();
        if (window.Blazor && typeof window.Blazor.addEventListener === 'function') {
            window.Blazor.addEventListener('enhancedload', function () {
                apply(current);
            });
        }
    });
})();
