 // Auto-submit on date change
    document.querySelectorAll('input[type="date"]').forEach(input => {
        input.addEventListener('change', () => document.getElementById('filterForm').submit());
    });

    // Update export link dynamically
    document.getElementById('filterForm').addEventListener('input', updateExportLink);
    document.getElementById('filterForm').addEventListener('change', updateExportLink);

    function updateExportLink() {
        const form = document.getElementById('filterForm');
        const params = new URLSearchParams(new FormData(form)).toString();
        document.getElementById('exportBtn').href = '/MoldData/Export?' + params;
    }