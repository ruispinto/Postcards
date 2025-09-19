$(document).ready(function () {
    // Clear the DataTable state every time the script is called
    if ($.fn.dataTable.isDataTable('#tblData')) {
        $('#tblData').DataTable().state.clear(); // Clear the state if DataTable is already initialized
    }

    var dataTable = $('#tblData').DataTable({
        language: {
            url: 'https://cdn.datatables.net/plug-ins/1.11.5/i18n/en-GB.json'
        },
        order: [[2, 'asc']],
        stateSave: true,
        "ajax": {
            url: '/admin/card/datashw',
            data: function (d) {
                // Append a timestamp to the request data to prevent caching
                d.timestamp = new Date().getTime();
            }
        },
        "columns": [
            {
                "data": "frontImg",
                "render": function (data, type, row) {
                    return `<a href="/admin/card/upsert?id=${row.cardId}&details=2">
                                <img src="${data}" width="75px" style="vertical-align:middle;text-align:center" onerror="this.onerror=null; this.src='https://postcards.ruipinto.net/images/no-image-23499.png';" />
                            </a>`;
                }
                , "width": "10%"
            },
            {
                "data": "nameEn",
                "render": function (data, type, row) {
                    return `<a href="/admin/card/upsert?id=${row.cardId}&details=2" style="text-decoration: none; color: inherit;">${data}</a>`;
                }
                , "width": "30%", "style": "vertical-align:middle"
            },
            {
                "data": "cardNumber",
                "render": function (data, type, row) {
                    return `<a href="/admin/card/upsert?id=${row.cardId}&details=2" style="text-decoration: none; color: inherit;">${data}</a>`;
                }
                , "width": "15%", "style": "vertical-align:middle"
            },
            {
                "data": "cardTags",
                "render": function (data, type, row) {
                    return `<a href="/admin/card/upsert?id=${row.cardId}&details=2" style="text-decoration: none; color: inherit;">${data}</a>`;
                }
                , "width": "0%", visible: false
            },
            {
                "data": "backText",
                "render": function (data, type, row) {
                    return `<a href="/admin/card/upsert?id=${row.cardId}&details=2" style="text-decoration: none; color: inherit;">${data}</a>`;
                }
                , "width": "0%", visible: false
            },
            {
                "data": "brand.nameEn",
                "render": function (data, type, row) {
                    return `<a href="/admin/card/upsert?id=${row.cardId}&details=2" style="text-decoration: none; color: inherit;">${data}</a>`;
                }
                , "width": "20%", "style": "vertical-align:middle"
            },
            {
                "data": "cardId",
                "render": function (data) {
                    return `<div class="w-75 btn-group" role="group">
                        <a href="/admin/card/upsert?id=${data}" class="btn btn-primary mx-2"><i class="bi bi-pencil m-2"></i>Edit</a>
                        <a href="/admin/card/delete?id=${data}" class="btn btn-danger mx-2"><i class="bi bi-trash m-2"></i>Delete</a>
                        <a href="/admin/card/upsert?id=${data}&copyData=true" class="btn btn-secondary mx-2 text-center" style="vertical-align:middle;text-align:center;"><i class="bi bi-copy m-2">Clone</i></a>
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
