(function () {
    'use strict';
    const reason = document.getElementById('Reason');
    const options = document.getElementById('paymentOptions');
    if (!reason || !options) {
        return;
    }

    const customer = document.getElementById('CustomerId');
    const supplier = document.getElementById('SupplierId');
    const salesInvoice = document.getElementById('SalesInvoiceId');
    const purchaseInvoice = document.getElementById('PurchaseInvoiceId');
    const bank = document.getElementById('FromAccountId') || document.getElementById('ToAccountId');
    const amount = document.getElementById('Amount');
    const submit = reason.closest('form').querySelector('button[type="submit"]');
    const error = document.getElementById('invoiceError');
    let pending;
    let requestNumber = 0;

    function toggleField(field, container, enabled, required) {
        document.getElementById(container).hidden = !enabled;
        field.disabled = !enabled;
        field.required = enabled && required;
    }

    function updateFields() {
        const isCustomer = reason.value === 'CustomerPayment';
        const isSupplier = reason.value === 'SupplierPayment';
        toggleField(customer, 'customerFields', isCustomer, true);
        toggleField(supplier, 'supplierFields', isSupplier, true);
        toggleField(salesInvoice, 'salesInvoiceFields', isCustomer, false);
        toggleField(purchaseInvoice, 'purchaseInvoiceFields', isSupplier, false);
        amount.step = isCustomer || isSupplier ? '0.01' : '0.0001';
        amount.min = amount.step;
        const currency = bank?.selectedOptions[0]?.dataset.currency;
        for (const option of supplier.options) {
            if (option.value) {
                option.disabled = Boolean(currency) && option.dataset.currency !== currency;
            }
        }
        if (supplier.selectedOptions[0]?.disabled) {
            supplier.value = '';
        }
    }

    async function loadInvoices() {
        updateFields();
        pending?.abort();
        const currentRequest = ++requestNumber;
        error.hidden = true;
        const isCustomer = reason.value === 'CustomerPayment';
        const isSupplier = reason.value === 'SupplierPayment';
        const invoice = isCustomer ? salesInvoice : purchaseInvoice;
        invoice.replaceChildren(new Option('No invoice — on account', ''));
        const partyId = isCustomer ? customer.value : supplier.value;
        const currencyId = bank?.selectedOptions[0]?.dataset.currency;
        if ((!isCustomer && !isSupplier) || !partyId || !currencyId) {
            submit.disabled = false;
            return;
        }

        pending = new AbortController();
        invoice.disabled = true;
        submit.disabled = true;
        try {
            const url = new URL(options.dataset.invoicesUrl, window.location.origin);
            url.searchParams.set(isCustomer ? 'customerId' : 'supplierId', partyId);
            url.searchParams.set('currencyId', currencyId);
            const response = await fetch(url, { signal: pending.signal });
            if (!response.ok) {
                throw new Error('Unable to load invoices. Change the selection to retry.');
            }
            const invoices = await response.json();
            if (currentRequest !== requestNumber) {
                return;
            }
            const format = new Intl.NumberFormat(undefined, { minimumFractionDigits: 2 });
            for (const item of invoices) {
                invoice.add(new Option(item.number + ' — Remaining: ' + format.format(item.remainingAmount), item.id));
            }
            invoice.disabled = false;
            submit.disabled = false;
        } catch (failure) {
            if (failure.name !== 'AbortError' && currentRequest === requestNumber) {
                error.textContent = failure.message;
                error.hidden = false;
            }
        }
    }

    reason.addEventListener('change', loadInvoices);
    customer.addEventListener('change', loadInvoices);
    supplier.addEventListener('change', loadInvoices);
    bank?.addEventListener('change', loadInvoices);
    updateFields();
})();
