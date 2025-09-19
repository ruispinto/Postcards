$(document).ready(function () {
    dataTable = $('#tblData').DataTable({
        language: {
            url: 'https://cdn.datatables.net/plug-ins/1.11.5/i18n/en-GB.json'
        },
        order: [[0, 'asc']],
        stateSave: true,
        "ajax": { url: '/admin/user/datashw' },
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
})
