$(document).ready(function () {
    // Clear the DataTable state every time the script is called
    if ($.fn.dataTable.isDataTable('#tblData')) {
        $('#tblData').DataTable().state.clear(); // Clear the state if DataTable is already initialized
    }

    var dataTable = $('#tblData').DataTable({
        language: {
            url: 'https://cdn.datatables.net/plug-ins/1.11.5/i18n/pt-PT.json'
        },
        order: [[1, 'asc']],
        stateSave: true,
        "ajax": {
            url: '/admin/brand/datashw',
            data: function (d) {
                // Append a timestamp to the request data to prevent caching
                d.timestamp = new Date().getTime();
            }
        },
        "columns": [
            {
                "data": "brandImage",
                "render": function (data) {
                    return '<img src="' + data + '" width="75px" onerror="this.onerror=null; this.src=\'https://common.ruipinto.net/images/sem-imagem.webp\';" />';
                }
                , "width": "10%", "style": "vertical-align:middle"
            },
            { "data": "name", "width": "30%", "style": "vertical-align:middle" },
            { "data": "brandAbr", "width": "15%", "style": "vertical-align:middle" },
            { "data": "country.namePt", "width": "15%", "style": "vertical-align:middle" },
            {
                "data": "brandId",
                "render": function (data) {
                    return `<div class="w-75 btn-group" role="group">
                        <a href="/admin/brand/upsert?id=${data}" class="btn btn-primary mx-2"><i class="bi bi-pencil m-2"></i>Editar</a>
                        <a href="/admin/brand/delete?id=${data}" class="btn btn-danger mx-2"><i class="bi bi-trash m-2"></i>Apagar</a>
                    </div>`
                }
                , "width": "25%"
            }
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
