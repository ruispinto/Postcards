$(document).ready(function () {
    // Clear the DataTable state every time the script is called
    if ($.fn.dataTable.isDataTable('#tblData')) {
        $('#tblData').DataTable().state.clear(); // Clear the state if DataTable is already initialized
    }

    var dataTable = $('#tblData').DataTable({
        language: {
            url: 'https://cdn.datatables.net/plug-ins/1.11.5/i18n/pt-PT.json'
        },
        order: [[2, 'asc']],
        stateSave: true,
        "ajax": {
            url: '/customer/home/datashw',
            data: function (d) {
                // Append a timestamp to the request data to prevent caching
                d.timestamp = new Date().getTime();
            }
        },
        "columns": [
            {
                "data": "frontImg",
                "render": function (data, type, row) {
                    // Assuming row.cardId contains the ID to link to the detail page
                    return `<a href="/customer/home/detalhespostal?id=${row.cardId}&details=2">
                                <img src="${data}" width="75px" style="vertical-align:middle;text-align:center" onerror="this.onerror=null; this.src='https://common.ruipinto.net/images/sem-imagem.webp';" />
                            </a>`;
                },
                "width": "10%"
            },
            {
                "data": "namePt",
                "render": function (data, type, row) {
                    return `<a href="/customer/home/detalhespostal?id=${row.cardId}&details=2" style="text-decoration: none; color: inherit;">${data}</a>`;
                },
                "width": "42%",
                "style": "vertical-align:middle"
            },
            {
                "data": "cardNumber",
                "render": function (data, type, row) {
                    return `<a href="/customer/home/detalhespostal?id=${row.cardId}&details=2" style="text-decoration: none; color: inherit;">${data}</a>`;
                },
                "width": "15%",
                "style": "vertical-align:middle"
            },
            {
                "data": "brand.name",
                "render": function (data, type, row) {
                    return `<a href="/customer/home/detalhespostal?id=${row.cardId}&details=2" style="text-decoration: none; color: inherit;">${data}</a>`;
                },
                "width": "33%",
                "style": "vertical-align:middle"
            },
            {
                "data": "cardTags","width": "0%", visible: false
            },
        ]
    });


    // Function to clear cache and reload DataTable
    function clearCacheAndReload() {
        // Clear the DataTable state
        dataTable.state.clear();

        // Reload the DataTable
        dataTable.ajax.reload();
    }

    // Example usage: Call this function when you want to clear the cache
    $('#clearCacheButton').on('click', function () {
        clearCacheAndReload();
    });
});