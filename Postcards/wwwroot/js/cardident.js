$(document).ready(function () {
    // Clear the DataTable state every time the script is called
    if ($.fn.dataTable.isDataTable('#tblData')) {
        $('#tblData').DataTable().state.clear(); // Clear the state if DataTable is already initialized
    }

    var dataTable = $('#tblData').DataTable({
        language: {
            url: 'https://cdn.datatables.net/plug-ins/1.11.5/i18n/en-GB.json'
        },
        order: [[4, 'asc']],
        stateSave: true,
        "ajax": {
            url: '/admin/cardident/datashw',
            data: function (d) {
                // Append a timestamp to the request data to prevent caching
                d.timestamp = new Date().getTime();
            }
        },
        "columns": [
            {
                "data": "card1.frontImg",
                "render": function (data, type, row) {
                    return `<a href="/admin/cardident/upsert?id=${row.identId}&details=2">
                                <img src="${data}" width="75px" style="vertical-align:middle;text-align:center" onerror="this.onerror=null; this.src='https://postcards.ruipinto.net/images/no-image-23499.png';" />
                            </a>`;
                }
                , "width": "10%"
            },
            {
                "data": "card1.cardNumber",
                "render": function (data, type, row) {
                    return `<a href="/admin/cardident/upsert?id=${row.identId}&details=2" style="text-decoration: none; color: inherit;">${data}</a>`;
                }
                ,"width": "27%", "style": "vertical-align:middle"
            },
            {
                "data": "card2.frontImg",
                "render": function (data, type, row) {
                    return `<a href="/admin/cardident/upsert?id=${row.identId}&details=2">
                                <img src="${data}" width="75px" style="vertical-align:middle;text-align:center" onerror="this.onerror=null; this.src='https://postcards.ruipinto.net/images/no-image-23499.png';" />
                            </a>`;
                }
                ,"width": "10%"
            },
            {
                "data": "card2.cardNumber",
                "render": function (data, type, row) {
                    return `<a href="/admin/cardident/upsert?id=${row.identId}&details=2" style="text-decoration: none; color: inherit;">${data}</a>`;
                }
                ,"width": "27%", "style": "vertical-align:middle"
            },
            {
                "data": "identId",
                "render": function (data) {
                    return `<div class="w-75 btn-group" role="group">
                        <a href="/admin/cardident/upsert?id=${data}&details=1" class="btn btn-primary mx-1"><i class="bi bi-pencil m-2"></i>Edit</a>
                        <a href="/admin/cardident/delete?id=${data}&details=1" class="btn btn-danger mx-1"><i class="bi bi-trash m-2"></i>Delete</a>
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

