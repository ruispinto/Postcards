$(document).ready(function () {
    dataTable = $('#tblData').DataTable({
        language: {
            url: 'https://cdn.datatables.net/plug-ins/1.11.5/i18n/en-GB.json'
        },
        stateSave: true,
        order: [[3,'asc']],
        "ajax": { url: '/admin/card/datashw' },
        "columns": [
            {
                "data": "frontImage",
                "render": function (data) {
                    return '<img src="' + data + '" width="100%" />';
                }
                , "width": "10%", "style": "vertical-align:middle"
            },
            { "data": "nameEn", "width": "30%", "style": "vertical-align:middle" },
            { "data": "serie.card.cardNumber", "width": "15%", "style": "vertical-align:middle" },
            { "data": "serieNumber", "width": "5%", "style": "vertical-align:middle" },
            { "data": "serieTags", "width": "0%", visible: false },
            {
                "data": "serieId",
                "render": function (data) {
                    return `<div class="w-75 btn-group" role="group">
                        <a href="/admin/serie/upsert?id=${data}" class="btn btn-primary mx-2"><i class="bi bi-pencil m-2"></i>Edit</a>
                        <a href="/admin/serie/delete?id=${data}" class="btn btn-danger mx-2"><i class="bi bi-trash m-2"></i>Delete</a>
                        <a href="/admin/serie/upsert?id=${data}&copyData=true" class="btn btn-secondary mx-2 text-center" style="vertical-align:middle;text-align:center;"><i class="bi bi-copy m-2"></i>Duplicate</a>
                    </div>`
                }
                , "width": "30%"
            }
        ]
    });
})


