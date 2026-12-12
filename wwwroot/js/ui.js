(() => {
    const targetOf = trigger => document.getElementById(trigger.dataset.uiTarget?.slice(1));
    const setCollapse = (trigger, expanded) => {
        targetOf(trigger)?.classList.toggle('show', expanded);
        trigger.setAttribute('aria-expanded', String(expanded));
    };

    const navToggle = document.querySelector('.navbar-toggler');
    const navigation = navToggle && targetOf(navToggle);

    function positionPopup(popup, anchor, alignEnd = false) {
        const margin = 8;
        const anchorRect = anchor.getBoundingClientRect();
        const width = popup.offsetWidth;
        const height = popup.offsetHeight;
        const viewportWidth = document.documentElement.clientWidth;
        const viewportHeight = document.documentElement.clientHeight;
        const left = alignEnd ? anchorRect.right - width : anchorRect.left;
        const below = anchorRect.bottom + 4;
        const top = below + height <= viewportHeight ? below : anchorRect.top - height - 4;
        popup.style.left = Math.max(margin, Math.min(left, viewportWidth - width - margin)) + 'px';
        popup.style.top = Math.max(margin, top) + 'px';
    }

    let repositionDropdown;
    document.querySelectorAll('[data-ui-toggle="dropdown"]').forEach((trigger, index) => {
        const menu = trigger.parentElement.querySelector('.dropdown-menu');
        if (!menu) return;

        menu.id ||= 'dropdown-menu-' + index;
        menu.setAttribute('popover', 'auto');
        trigger.setAttribute('popovertarget', menu.id);
        trigger.setAttribute('aria-controls', menu.id);

        const position = () => positionPopup(menu, trigger, menu.classList.contains('dropdown-menu-end'));
        menu.addEventListener('toggle', event => {
            const expanded = event.newState === 'open';
            trigger.setAttribute('aria-expanded', String(expanded));
            trigger.closest('td, th')?.classList.toggle('dropdown-cell-open', expanded);
            if (expanded) {
                repositionDropdown = position;
                position();
            } else if (repositionDropdown === position) {
                repositionDropdown = undefined;
            }
        });
        menu.addEventListener('click', event => {
            if (event.target.closest('.dropdown-item') && menu.matches(':popover-open')) {
                menu.hidePopover();
            }
        });
        const handleArrowKey = event => {
            if (event.key !== 'ArrowDown' && event.key !== 'ArrowUp') return;
            const items = Array.from(menu.querySelectorAll('.dropdown-item:not([disabled]):not(.disabled)'));
            if (!items.length) return;

            event.preventDefault();
            if (!menu.matches(':popover-open')) menu.showPopover({ source: trigger });
            const index = items.indexOf(document.activeElement);
            const next = event.key === 'ArrowDown' ? index + 1 : index < 0 ? items.length - 1 : index - 1;
            items[(next + items.length) % items.length].focus();
        };
        trigger.addEventListener('keydown', handleArrowKey);
        menu.addEventListener('keydown', handleArrowKey);
    });

    window.addEventListener('resize', () => repositionDropdown?.());
    document.addEventListener('scroll', () => repositionDropdown?.(), true);

    document.addEventListener('click', event => {
        const trigger = event.target.closest('[data-ui-toggle]');
        if (trigger?.dataset.uiToggle === 'collapse') {
            const expanded = trigger.getAttribute('aria-expanded') !== 'true';
            setCollapse(trigger, expanded);
        }

        const dismiss = event.target.closest('[data-ui-dismiss]');
        if (dismiss?.dataset.uiDismiss === 'alert') dismiss.closest('.alert')?.remove();
        if (dismiss?.dataset.uiDismiss === 'dialog') dismiss.closest('dialog')?.close();

        if (trigger?.dataset.uiToggle === 'dialog') {
            const dialog = targetOf(trigger);
            if (dialog && !dialog.open) dialog.showModal();
        } else if (event.target instanceof HTMLDialogElement && !event.target.hasAttribute('data-dialog-required')) {
            const rect = event.target.getBoundingClientRect();
            if (event.clientX < rect.left || event.clientX > rect.right ||
                event.clientY < rect.top || event.clientY > rect.bottom) {
                event.target.close();
            }
        }

        if (navigation?.classList.contains('show') && !navigation.contains(event.target) && !navToggle.contains(event.target)) {
            setCollapse(navToggle, false);
        }
    });

    document.addEventListener('cancel', event => {
        if (event.target.hasAttribute('data-dialog-required')) event.preventDefault();
    }, true);

    document.addEventListener('keydown', event => {
        if (event.key === 'Escape' && navigation?.classList.contains('show') && navigation.contains(event.target) &&
            !event.target.closest('[popover]') && !document.querySelector('.dropdown-menu:popover-open')) {
            setCollapse(navToggle, false);
            navToggle.focus();
        }
    });

    document.querySelectorAll('[data-tooltip]').forEach((trigger, index) => {
        const tooltip = document.createElement('span');
        tooltip.id = 'ui-tooltip-' + index;
        tooltip.className = 'ui-tooltip';
        tooltip.setAttribute('role', 'tooltip');
        tooltip.setAttribute('popover', 'manual');
        tooltip.textContent = trigger.dataset.tooltip.replace(/<br\s*\/?\s*>/gi, '\n');
        trigger.after(tooltip);
        trigger.setAttribute('aria-describedby', tooltip.id);

        const show = () => {
            tooltip.showPopover();
            positionPopup(tooltip, trigger);
        };
        const hide = () => tooltip.hidePopover();
        trigger.addEventListener('mouseenter', show);
        trigger.addEventListener('focus', show);
        trigger.addEventListener('mouseleave', () => {
            if (document.activeElement !== trigger) hide();
        });
        trigger.addEventListener('blur', hide);
        trigger.addEventListener('keydown', event => {
            if (event.key === 'Escape') hide();
        });
        document.addEventListener('scroll', hide, true);
    });

    if (document.body.classList.contains('archive-app')) {
        setTimeout(() => {
            document.querySelectorAll('.alert-dismissible:not(.alert-persistent)').forEach(alert => alert.remove());
        }, 5000);
    }
})();
