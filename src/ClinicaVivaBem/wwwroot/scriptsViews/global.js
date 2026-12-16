// #region Consts

// "/Doctor", "/Doctor/" and "/Doctor/Index" all resolve to "/Doctor", so action URLs
// never end up as "/Doctor/Index/List" (which routing would treat as Index with id=List).
const controllerPath = "/" + (window.location.pathname.split("/").filter(Boolean)[0] || "Home");

const getModal = (ActionName, contentSelector, formData, method, funcAfterLoad) => {

    fetch(`${controllerPath}/${ActionName}`, {
        method: method == null ? "POST" : method,
        body: formData
    }).then(result => result.text())
        .then(result => {
            let section = document.querySelector(contentSelector);
            section.innerHTML = result;

            $(".modal").modal("show");
            var $form = $('form');
            $.validator.unobtrusive.parse($form);
        })
        .finally(result => (funcAfterLoad == null ? () => { } : funcAfterLoad()))

}

const SendFecthRequest = (ActionName, method, data, successFunc, errorFunc, completeFunc) => {

    let url = !ActionName.includes("/") ? `${controllerPath}/${ActionName}` : ActionName
    fetch(url, {
        method: method,
        body: data,
    })
        .then(result => result.json())
        .then(successFunc == null ? () => { } : successFunc)
        .catch(errorFunc == null ? () => { } : errorFunc)
        .finally(completeFunc == null ? () => { } : completeFunc);

}


const DataTable = (selector, ActionName, completeFunc, data) => {
    return $(selector).DataTable({
        ajax: {
            url: `${controllerPath}/${ActionName}`,
            method: "GET",
            async: true,
            "data": data == null ? 
            function ( d ) {} : data,
            complete: completeFunc,
        },
        width: 100,
        "bProcessing": true,
        // Render every cell as plain text (names are user input) except the last one,
        // which holds the action buttons built by the server.
        columnDefs: [
            { targets: -1, render: (data) => data },
            { targets: "_all", render: $.fn.dataTable.render.text() }
        ],
        dom: 'Bfrtip',
        buttons: [  
            {
              extend: 'collection',
              autoClose: 'true',
              text: '',
              tag: 'span',
              className: "fa fa-download",
              buttons: [ 'copy', 'csv', 'print', 'excel', 'pdf' ]
            }
          ]
        // language: {
        //     "decimal": "",
        //     "emptyTable": "No hay información",
        //     "info": "Mostrando _START_ a _END_ de _TOTAL_ Documentos",
        //     "infoEmpty": "Mostrando 0 to 0 of 0 Documentos",
        //     "infoFiltered": "(Filtrado de _MAX_ total entradas)",
        //     "infoPostFix": "",
        //     "thousands": ",",
        //     "lengthMenu": "Mostrar _MENU_ Documentos",
        //     "loadingRecords": "Cargando...",
        //     "processing": "Procesando...",
        //     "search": "Buscar:",
        //     "zeroRecords": "Sin resultados encontrados",
        //     "paginate": {
        //         "first": "Primero",
        //         "last": "Ultimo",
        //         "next": "Siguiente",
        //         "previous": "Anterior"
        //     }
        // },

    });
}

// #endregion