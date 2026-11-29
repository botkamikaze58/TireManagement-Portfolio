(function () {
    'use strict';

    const search = document.querySelector('[data-finance-search]');
    search?.addEventListener('input', function () {
        const value = search.value.trim().toLowerCase();
        let visibleCount = 0;

        document.querySelectorAll('[data-finance-row]').forEach(function (row) {
            row.hidden = !row.textContent.toLowerCase().includes(value);
            if (!row.hidden) {
                visibleCount++;
            }
        });

        document.querySelector('[data-finance-empty]').hidden = visibleCount > 0;
    });

    const modal = document.getElementById('financeModal');
    if (modal) {
        document.body.appendChild(modal);
        new bootstrap.Modal(modal).show();
        modal.addEventListener('hidden.bs.modal', function () {
            window.location.assign(modal.dataset.indexUrl);
        });
    }
})();
