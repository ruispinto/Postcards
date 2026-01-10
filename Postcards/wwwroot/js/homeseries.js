$(document).ready(function () {
    // Clear the DataTable state every time the script is called
    if ($.fn.dataTable.isDataTable('#tblData')) {
        $('#tblData').DataTable().state.clear(); // Clear the state if DataTable is already initialized
    }

    var dataTable = $('#tblData').DataTable({
        language: {
            url: 'https://cdn.datatables.net/plug-ins/1.11.5/i18n/pt-PT.json'
        },
        order: [[2, 'asc'], [3, 'asc']],
        stateSave: true,
        "ajax": {
            url: '/customer/home/datashwserie',
            data: function (d) {
                // Append a timestamp to the request data to prevent caching
                d.timestamp = new Date().getTime();
            }
        },
        "columns": [
            {
                "data": "frontImg",
                "render": function (data, type, row) {
                    return `<a href="/customer/home/mostrarserie?id=${row.serieCardId}">
                                <img src="${data}" width="75px" style="vertical-align:middle;text-align:center" onerror="this.onerror=null; this.src='https://common.ruipinto.net/images/sem-imagem.webp';" />
                            </a>`;
                }
                , "width": "10%"
            },
            {
                "data": "namePt",
                "render": function (data, type, row) {
                    return `<a href="/customer/home/mostrarserie?id=${row.serieCardId}" style="text-decoration: none; color: inherit;vertical-align:middle;">${data}</a>`;
                }
                , "width": "50%", "style": "vertical-align:middle"
            },
            {
                "data": "card.cardNumber",
                "render": function (data, type, row) {
                    return `<a href="/customer/home/mostrarserie?id=${row.serieCardId}" style="text-decoration: none; color: inherit;vertical-align:middle;">${data}</a>`;
                }
                , "width": "15%", "style": "vertical-align:middle"
            },
            {
                "data": "serieNumber",
                "render": function (data, type, row) {
                    return `<a href="/customer/home/mostrarserie?id=${row.serieCardId}" style="text-decoration: none; color: inherit;vertical-align:middle;">${data}</a>`;
                }
                , "width": "5%", "style": "vertical-align:middle"
            },
            {
                "data": "serieTags",
                "render": function (data, type, row) {
                    return `<a href="/customer/home/mostrarserie?id=${row.serieCardId}" style="text-decoration: none; color: inherit;">${data}</a>`;
                }
                , "width": "0%", visible: false
            },
            {
                "data": "backText",
                "render": function (data, type, row) {
                    return `<a href="/customer/home/mostrarserie?id=${row.serieCardId}&details=2" style="text-decoration: none; color: inherit;">${data}</a>`;
                }
                , "width": "0%", visible: false
            }
        ]
    });

    $('#clearSearch').on('click', function (e) {
        e.preventDefault();

        // Clear any global filter value
        window.details = null;

        // Clear DataTable filters
        dataTable.search('');
        dataTable.columns().search('');

        // Clear saved state so it doesn't come back
        dataTable.state.clear();

        // Reload data
        dataTable.ajax.reload(null, true);
    });


    const cardNumberFilter = window.details;    // receiving filter from the view
    //console.log(window.details);
    //console.log(cardNumberFilter);

    if (cardNumberFilter)
    {
        dataTable
            .column(2)      // card.cardNumber
            .search('^' + cardNumberFilter + '$', true, false)
            .draw();
    }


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
