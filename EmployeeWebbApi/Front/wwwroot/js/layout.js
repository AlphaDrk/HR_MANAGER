(function () {
    const storageKey = 'hrms.layoutPrefs.v1';

    function safeParse(value) {
        try {
            return JSON.parse(value);
        } catch (_) {
            return null;
        }
    }

    function ensureBodyDataset(mode) {
        if (!document.body) {
            return;
        }
        document.body.dataset.mode = mode ? 'dark' : 'light';
        document.documentElement.classList.toggle('dark', !!mode);
    }

    window.layoutPrefs = {
        load: function () {
            const stored = safeParse(localStorage.getItem(storageKey));
            if (stored && typeof stored === 'object') {
                ensureBodyDataset(!!stored.darkMode);
                if (typeof stored.sidebarCollapsed !== 'boolean') {
                    stored.sidebarCollapsed = false;
                }
                if (typeof stored.globalSearch !== 'string') {
                    stored.globalSearch = '';
                }
                return stored;
            }
            ensureBodyDataset(false);
            return { sidebarCollapsed: false, darkMode: false, globalSearch: '' };
        },
        save: function (preferences) {
            if (!preferences || typeof preferences !== 'object') {
                return;
            }
            localStorage.setItem(storageKey, JSON.stringify(preferences));
            ensureBodyDataset(!!preferences.darkMode);
        },
        applyTheme: function (isDarkMode) {
            ensureBodyDataset(!!isDarkMode);
        }
    };
})();
