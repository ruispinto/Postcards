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
            url: '/admin/cardpuzzle/datashw',
            data: function (d) {
                // Append a timestamp to the request data to prevent caching
                d.timestamp = new Date().getTime();
            }
        },
        "columns": [
            {
                "data": "frontImg",
                "render": function (data, type, row) {
                    return `<a href="/admin/cardpuzzle/upsert?id=${row.puzzleId}&details=2">
                                <img src="${data}" width="75px" style="vertical-align:middle;text-align:center;" onerror="this.onerror=null; this.src='https://common.ruipinto.net/images/sem-imagem.webp';" />
                            </a>`;
                }
                , "width": "10%"
            },
            {
                "data": "card.cardNumber",
                "render": function (data, type, row) {
                    return `<a href="/admin/cardpuzzle/upsert?id=${row.puzzleId}&details=2" style="text-decoration:none;color:inherit;text-align:center;">${data}</a>`;
                }
                , "width": "15%", "style": "vertical-align:middle"
            },
            {
                "data": "puzzleNumber",
                "render": function (data, type, row) {
                    return `<a href="/admin/cardpuzzle/upsert?id=${row.puzzleId}&details=2" style="text-decoration:none;color:inherit;text-align:center;">${data}</a>`;
                }
                , "width": "5%", "style": "vertical-align:middle"
            },
            {
                "data": "namePt",
                "render": function (data, type, row) {
                    return `<a href="/admin/cardpuzzle/upsert?id=${row.puzzleId}&details=2" style="text-decoration:none;color:inherit;text-align:center;">${data}</a>`;
                }
                , "width": "44%", "style": "vertical-align:middle"
            },
            {
                "data": "puzzleId",
                "render": function (data) {
                    return `<div class="w-75 btn-group" role="group">
                        <a href="/admin/cardpuzzle/upsert?id=${data}&details=1" class="btn btn-primary mx-1"><i class="bi bi-pencil m-2"></i>Editar</a>
                        <a href="/admin/cardpuzzle/delete?id=${data}&details=1" class="btn btn-danger mx-1"><i class="bi bi-trash m-2"></i>Apagar</a>
                    </div>`
                },
                "width": "26%"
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

