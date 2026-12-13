document.addEventListener('DOMContentLoaded', function () {
    const toggle = document.getElementById('app-menu-toggle');
    const navigation = document.getElementById('app-navigation');
    if (toggle && navigation) {
        const desktop = window.matchMedia('(min-width: 1152px)');
        const isOpen = () => !navigation.hasAttribute('data-collapsed');
        const setOpen = (open, restoreFocus = false) => {
            navigation.toggleAttribute('data-collapsed', !open);
            toggle.setAttribute('aria-expanded', String(open));
            if (restoreFocus) toggle.focus();
        };
        setOpen(desktop.matches);
        toggle.hidden = false;
        desktop.addEventListener('change', (event) => {
            const restoreFocus = !event.matches && navigation.contains(document.activeElement);
            setOpen(event.matches, restoreFocus);
        });
        toggle.addEventListener('click', () => {
            const open = !isOpen();
            setOpen(open);
            if (open) (navigation.querySelector('[aria-current="page"]') || navigation.querySelector('.app-sidebar-link'))?.focus();
        });
        document.addEventListener('keydown', (event) => {
            if (event.key === 'Escape' && !event.defaultPrevented && !desktop.matches && isOpen()
                && (navigation.contains(document.activeElement) || document.activeElement === toggle)) {
                event.preventDefault();
                setOpen(false, true);
            }
        });
    }

    const density = document.getElementById('app-sidebar-density');
    if (density) {
        const root = document.documentElement;
        const icon = density.querySelector('i');
        const applyDensity = compact => {
            root.toggleAttribute('data-sidebar-compact', compact);
            density.setAttribute('aria-pressed', String(compact));
            if (icon) icon.className = compact ? 'fa-solid fa-angles-right' : 'fa-solid fa-angles-left';
        };
        let compact = false;
        try { compact = localStorage.getItem('mail-archiver-sidebar') === 'compact'; } catch { /* Storage is optional. */ }
        applyDensity(compact);
        density.hidden = false;
        density.addEventListener('click', () => {
            const next = !root.hasAttribute('data-sidebar-compact');
            applyDensity(next);
            try { localStorage.setItem('mail-archiver-sidebar', next ? 'compact' : 'full'); } catch { /* Storage is optional. */ }
        });
    }

    const themeToggle = document.getElementById('theme-toggle');
    if (themeToggle) {
        const root = document.documentElement;
        const icon = themeToggle.querySelector('i');
        const setThemeButton = () => {
            const dark = root.getAttribute('data-theme') === 'dark';
            themeToggle.setAttribute('aria-pressed', String(dark));
            if (icon) icon.className = dark ? 'fa-solid fa-sun' : 'fa-solid fa-moon';
        };
        setThemeButton();
        themeToggle.addEventListener('click', () => {
            const dark = root.getAttribute('data-theme') !== 'dark';
            if (dark) root.setAttribute('data-theme', 'dark');
            else root.removeAttribute('data-theme');
            try { localStorage.setItem('theme', dark ? 'dark' : 'light'); } catch { /* Storage is optional. */ }
            setThemeButton();
        });
    }
});

// Funktion zum Formatieren von Dateigröße
function formatFileSize(bytes) {
    if (bytes === 0) return '0 Bytes';
    
    const sizes = ['Bytes', 'KB', 'MB', 'GB', 'TB'];
    const i = Math.floor(Math.log(bytes) / Math.log(1024));
    
    return parseFloat((bytes / Math.pow(1024, i)).toFixed(2)) + ' ' + sizes[i];
}

// Bestätigungsdialog für gefährliche Aktionen
function confirmAction(message) {
    return confirm(message || 'Sind Sie sicher, dass Sie diese Aktion ausführen möchten?');
}

// Datum-Formatter
function formatDate(dateString) {
    const date = new Date(dateString);
    return date.toLocaleDateString('de-DE', {
        day: '2-digit',
        month: '2-digit',
        year: 'numeric',
        hour: '2-digit',
        minute: '2-digit'
    });
}
