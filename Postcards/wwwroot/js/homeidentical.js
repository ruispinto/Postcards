$(document).ready(function () {
    // Clear the DataTable state every time the script is called
    // debugger;
    if ($.fn.dataTable.isDataTable('#tblData')) {
        $('#tblData').DataTable().state.clear(); // Clear the state if DataTable is already initialized
    }

    var dataTable = $('#tblData').DataTable({
        language: {
            url: 'https://cdn.datatables.net/plug-ins/1.11.5/i18n/en-GB.json'
        },
        order: [[0, 'asc']],
        stateSave: true,
        "ajax": {
            url: '/customer/home/datashwidentical',
            data: function (d) {
                // Append a timestamp to the request data to prevent caching
                d.timestamp = new Date().getTime();
            }
        },
        "columns": [
            {
                "data": "identId",
                "render": function (data, type, row) {
                    return `<a href="/customer/home/viewidentical?id=${row.identId}" class="text-center" style="text-decoration: none;color:inherit;vertical-align:middle;text-align:center">${data}</a>`;
                }
                , "witdh": "0%", visible: false
            },
            {
                "data": "card1.frontImg",
                "render": function (data, type, row) {
                    return `<a href="/customer/home/viewidentical?id=${row.identId}" >
                    <img src="${data}" width="200px" style="vertical-align:middle;display:block;margin-left:auto;margin-right:auto;" onerror="this.onerror=null; this.src='https://postcards.ruipinto.net/images/no-image-23499.png';" />
                    </a>`;
                }
                , "width": "27%"
            },
            {
                "data": "card1.cardNumber",
                "render": function (data, type, row) {
                    return `<a href="/customer/home/viewidentical?id=${row.identId}" class="text-center" style="text-decoration: none;color:inherit;vertical-align:middle;text-align:center">${data}</a>`;
                }
                , "width": "20%", "style": "vertical-align:middle"
            },
            {
                "data": "card2.frontImg",
                "render": function (data, type, row) {
                    return `<a href="/customer/home/viewidentical?id=${row.identId}" >
                    <img src="${data}" width="200px" style="vertical-align:middle;display:block;margin-left:auto;margin-right:auto;" onerror="this.onerror=null; this.src='https://postcards.ruipinto.net/images/no-image-23499.png';" />
                    </a>`;
                }
                , "width": "27%"
            },
            {
                "data": "card2.cardNumber",
                "render": function (data, type, row) {
                    return `<a href="/customer/home/viewidentical?id=${row.identId}" class="text-center" style="text-decoration: none; color: inherit;vertical-align:middle;text-align:center">${data}</a>`;
                }
                , "width": "20%", "style": "vertical-align:middle"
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

