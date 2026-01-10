//$(document).ready(function () {
//    dataTable = $('#tblData').DataTable({
//        order: [[0, 'asc']],
//        stateSave: true,
//        "ajax": { url: '/admin/user/datashw' },
//        "columns": [
//            { "data": "name", "width": "30%", "style": "vertical-align:middle" },
//            { "data": "email", "width": "30%" },
//            { "data": "role", "width": "25%" },
//            {
//                data: 'id',
//                "render": function (data) {
//                    return `<div class="w-75 btn-group" role="group">
//                        <a href="/admin/user/upsert?id=${data}" class="btn btn-primary mx-2"><i class="bi bi-pencil m-2"></i>Editar</a>
//                        </div>`
//                }
//                , "width": "15%"
//            }
//        ]
//    });
//})




$(document).ready(function () {
    // Clear the DataTable state every time the script is called
    if ($.fn.dataTable.isDataTable('#tblData')) {
        $('#tblData').DataTable().state.clear(); // Clear the state if DataTable is already initialized
    }

    var dataTable = $('#tblData').DataTable({
        language: {
            url: 'https://cdn.datatables.net/plug-ins/1.11.5/i18n/pt-PT.json'
        },
        order: [[0, 'asc']],
        stateSave: true,
        "ajax": {
            url: '/admin/user/datashw',
            data: function (d) {
                // Append a timestamp to the request data to prevent caching
                d.timestamp = new Date().getTime();
            }
        },
        "columns": [
            { "data": "name", "width": "30%", "style": "vertical-align:middle" },
            { "data": "email", "width": "30%" },
            { "data": "role", "width": "25%" },
            {
                data: 'id',
                "render": function (data) {
                    return `<div class="w-75 btn-group" role="group">
                        <a href="/admin/user/upsert?id=${data}" class="btn btn-primary mx-2"><i class="bi bi-pencil m-2"></i>Editar</a>
                        </div>`
                }
                , "width": "15%"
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
