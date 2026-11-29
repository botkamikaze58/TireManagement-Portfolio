// Please see documentation at https://learn.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.


// =========================================================
// Toast Auto-Dismiss
// =========================================================

(function () {
    var toasts = document.querySelectorAll('.tm-toast');
    toasts.forEach(function (t) {
        setTimeout(function () {
            t.style.animation = 'tmToastOut 0.3s ease-in forwards';
            setTimeout(function () {
                if (t.parentElement) t.remove();
            }, 300);
        }, 4000);
    });
})();

// Shared master-data list behavior used by Categories, Brands, Units and Products.
window.tmInitializeMasterData = function (options) {
    var table = $(options.table);
    if (!table.length || !$.fn.DataTable) return null;

    $.fn.dataTable.ext.search.push(function (settings, data, dataIndex) {
        if (settings.nTable !== table[0]) return true;
        var selected = $(options.statusFilter).val();
        if (!selected || selected === 'all') return true;
        return $(settings.aoData[dataIndex].nTr).data('status') === selected;
    });

    var dataTable = table.DataTable({
        pageLength: 5,
        lengthChange: false,
        searching: true,
        ordering: true,
        responsive: true,
        order: [[0, 'asc']],
        columnDefs: [{ targets: options.actionColumn, orderable: false, searchable: false }],
        dom: 'rtip',
        language: {
            emptyTable: 'No ' + options.plural.toLowerCase() + ' found',
            zeroRecords: 'No matching ' + options.plural.toLowerCase(),
            info: 'Showing _START_ to _END_ of _TOTAL_ ' + options.plural.toLowerCase(),
            infoEmpty: 'No ' + options.plural.toLowerCase() + ' found'
        }
    });

    $(options.search).on('input', function () { dataTable.search(this.value).draw(); });
    $(options.statusFilter).on('change', function () { dataTable.draw(); });

    table.on('click', options.editSelector, function () {
        if (options.onEdit) options.onEdit($(this).closest('tr'));
    });

    table.on('click', options.deleteSelector, function () {
        var row = $(this).closest('tr');
        $('#tmMasterDeleteName').text(row.data('name'));
        $('#tmMasterDeleteForm').attr('action', options.deleteUrl + '/' + encodeURIComponent(row.data('id')));
        bootstrap.Modal.getOrCreateInstance(document.getElementById('tmMasterDeleteModal')).show();
    });

    return dataTable;
};

// Live validation for modal forms. Errors are shown after the first submit
// attempt and disappear as soon as the corresponding field becomes valid.
(function () {
    function messageFor(field) {
        if (field.validity.valueMissing) return 'Please fill out this field.';
        return field.validationMessage || 'Please enter a valid value.';
    }

    function removeError(field) {
        field.classList.remove('tm-field-invalid');
        field.removeAttribute('aria-invalid');
        var message = field.parentElement && field.parentElement.querySelector('.tm-validation-message');
        if (message) message.remove();
    }

    function showError(field) {
        removeError(field);
        field.classList.add('tm-field-invalid');
        field.setAttribute('aria-invalid', 'true');

        var message = document.createElement('div');
        message.className = 'tm-validation-message';
        message.textContent = messageFor(field);
        field.insertAdjacentElement('afterend', message);
    }

    function validateField(field, force) {
        if (field.disabled || !field.willValidate) return true;
        // Reading validity does not fire the browser's native `invalid` event.
        // Calling checkValidity() here would create a second persistent warning in Edge.
        if (field.validity.valid) {
            removeError(field);
            return true;
        }

        if (force) showError(field);
        return false;
    }

    function initializeForm(form) {
        form.setAttribute('novalidate', 'novalidate');
        var fields = form.querySelectorAll('input, select, textarea');

        form.addEventListener('invalid', function (event) {
            event.preventDefault();
        }, true);

        fields.forEach(function (field) {
            field.addEventListener('input', function () {
                validateField(field, form.classList.contains('tm-validation-attempted'));
            });
            field.addEventListener('change', function () {
                validateField(field, form.classList.contains('tm-validation-attempted'));
            });
        });

        form.addEventListener('submit', function (event) {
            form.classList.add('tm-validation-attempted');
            var firstInvalid = null;

            fields.forEach(function (field) {
                if (!validateField(field, true) && !firstInvalid) firstInvalid = field;
            });

            if (firstInvalid) {
                event.preventDefault();
                firstInvalid.focus();
            }
        });

        var modal = form.closest('.modal');
        if (modal) {
            modal.addEventListener('hidden.bs.modal', function () {
                form.classList.remove('tm-validation-attempted');
                fields.forEach(removeError);
            });
        }
    }

    document.addEventListener('DOMContentLoaded', function () {
        document.querySelectorAll('.tm-modal form').forEach(initializeForm);
    });
})();
