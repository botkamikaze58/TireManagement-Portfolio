(function () {
    'use strict';
    const from = document.getElementById('FromAccountId');
    const to = document.getElementById('ToAccountId');
    const amount = document.getElementById('Amount');
    if (!amount) {
        return;
    }

    const format = new Intl.NumberFormat(undefined, {
        minimumFractionDigits: 2,
        maximumFractionDigits: 4
    });

    function update() {
        const selected = (from || to)?.selectedOptions[0];
        const currency = selected?.dataset.currency;
        const code = selected?.dataset.code || '';
        if (from) {
            document.getElementById('fromBalance').textContent = currency
                ? 'Available: ' + format.format(Number(selected.dataset.balance)) + ' ' + code
                : '';
        }

        if (from && to) {
            for (const option of to.options) {
                if (option.value) {
                    option.disabled = Boolean(currency) &&
                        (option.value === from.value || option.dataset.currency !== currency);
                }
            }

            if (to.selectedOptions[0]?.disabled) {
                to.value = '';
            }
        }

        document.getElementById('amountPreview').textContent = amount.value
            ? format.format(Number(amount.value)) + ' ' + code
            : '';
    }

    from?.addEventListener('change', update);
    to?.addEventListener('change', update);
    amount.addEventListener('input', update);
    update();
})();
