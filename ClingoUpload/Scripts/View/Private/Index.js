// **********************************************************
// Funzioni per Area Privata
// **********************************************************
function ViewFieldsTable(Table) {
    $.getJSON({
        url: UrlServer() + "/Private/Tables/?Table=" + Table,
        success: function (result, status, xhr) {
            var table = $("<table class=\"table table-hover table-bordered table-sm\"><tr><th></th><th>Indice</th><th>Nome</th><th>Descrizione</th><th>Obbligatorio</th></tr>");
            var tr;
            for (var i = 0; i < result.length; i++) {
                tr = $("<tr>");
                tr.append("<td><a href=\"#ModalUpdateDatabaseField\" data-toggle=\"modal\" data-target=\"#UpdateDatabaseField\" data-id=\"" + result[i].ID + "\" data-indice=\"" + result[i].Indice + "\" data-nome=\"" + result[i].Name + "\" data-descrizione=\"" + result[i].Description + "\" data-check=\"" + result[i].Check + "\" data-table=\"" + Table + "\" ><i class=\"fa fa-list-alt\"></i></a></td>");
                tr.append("<td>" + result[i].Indice + "</td>");
                tr.append("<td>" + result[i].Name + "</td>");
                tr.append("<td>" + result[i].Description + "</td>");
                tr.append("<td><input type=\"checkbox\" id=\"check\" name=\"check\" value=\"check\" " + fn_Checked(result[i].Check) + " readonly=\"yes\" \"></td>");
                tr.append("</tr>");
                table.append(tr);
            }
            table.append("</table>");
            $("#jsonData").html(table);
        }
    });
};

function fn_Checked(Frm) {
    if (Frm == true) {
        return "checked";
    }
    else {
        return "";
    }
};

function UpdateTableField() {
    var ID = $('#recipient-ID').val();
    var Table = $('#recipient-Table').val();

    var Indice = $('#recipient-Indice').val()
    var Nome = $('#recipient-Nome').val()
    var Descrizione = $('#recipient-Descrizione').val()
    var Check = $('#recipient-check').is(':checked')

    $('#UpdateDatabaseField').modal('hide');

    var data = { "ID": ID, "Indice": Indice, "Name": Nome, "Description": Descrizione, "Check": Check };
    var Information = { "Table": Table, "Data": data };


    xhr = new XMLHttpRequest,
        $.ajax({
            url: UrlServer() + "/Private/UpdateField",
            type: "POST",
            contentType: "application/json",
            data: JSON.stringify(Information),
            success: function (Information) {
                var response = JSON.parse(Information);

                if (response.Success > 0) {
                    toastr["success"](" Il campo è stato aggiornato", "Aggiornamento");
                    ViewFieldsTable(Table)
                }
                if (response.Error > 0) {
                    toastr["error"](" Il campo non è stato aggiornato", "Errore");
                }
            },
            error: function (xhr) {
                console.log("==== ERROR ====");
                console.log(xhr);
            }
        });
    $('.modal-backdrop').remove();

}

function UpdateLevel(ID) {
    var MTR = $('#MTR_' + ID).is(':checked')
    var TESI = $('#TESI_' + ID).is(':checked')
    var Inventario = $('#Inventario_' + ID).is(':checked')
    var Collaudo = $('#Collaudo_' + ID).is(':checked')
    var FuoriUso = $('#FuoriUso_' + ID).is(':checked')

    var Information = { "ID": ID, "MTR": MTR, "TESI": TESI, "Inventario": Inventario, "Collaudo": Collaudo, "FuoriUso": FuoriUso };
    xhr = new XMLHttpRequest,
        $.ajax({
            url: UrlServer() + "/Private/UpdateLevel",
            type: "POST",
            contentType: "application/json",
            data: JSON.stringify(Information),
            success: function (Information) {
                var response = JSON.parse(Information);

                if (response.Success > 0) {
                    toastr["success"](" Il campo è stato aggiornato", "Aggiornamento");
                }
                if (response.Error > 0) {
                    toastr["error"](" Il campo non è stato aggiornato", "Errore");
                }
            },
            error: function (xhr) {
                console.log("==== ERROR ====");
                console.log(xhr);
            }
        });
}

function ViewFieldForm(Table) {
    $.getJSON({
        url: UrlServer() + "/Private/Forms/?View=" + Table,
        success: function (result, status, xhr) {

            //SELECT [ID], [Name], [Description], [StoreProcedure], [Controller], [View], [Table], [Color], 
            [Excel]
            var table = $("<table class=\"table table-hover table-bordered table-sm\"><tr><th></th><th>Nome</th><th>Descrizione</th><th>Descrizione</th><th>Obbligatorio</th></tr>");
            var tr;
            for (var i = 0; i < result.length; i++) {
                tr = $("<tr>");
                tr.append("<td><a href=\"#ModalUpdateDatabaseField\" data-toggle=\"modal\" data-target=\"#UpdateDatabaseField\" data-id=\"" + result[i].ID + "\" data-indice=\"" + result[i].Indice + "\" data-nome=\"" + result[i].Name + "\" data-descrizione=\"" + result[i].Description + "\" data-check=\"" + result[i].Check + "\" data-table=\"" + Table + "\" ><i class=\"fa fa-list-alt\"></i></a></td>");
                tr.append("<td>" + result[i].Indice + "</td>");
                tr.append("<td>" + result[i].Name + "</td>");
                tr.append("<td>" + result[i].Description + "</td>");
                tr.append("<td><input type=\"checkbox\" id=\"check\" name=\"check\" value=\"check\" " + fn_Checked(result[i].Check) + " readonly=\"yes\" \"></td>");
                tr.append("</tr>");
                table.append(tr);
            }
            table.append("</table>");
            $("#jsonData").html(table);
        }
    });
};

function ViewFieldLevel(Level) {
    $.getJSON({
        url: UrlServer() + "/Private/Levels/?Level=" + Level,
        success: function (result, status, xhr) {
            var table = $("<table class=\"table table-hover table-bordered table-sm\"><tr><th></th><th>Livello</th><th>Form</th></tr>");
            var tr;
            for (var i = 0; i < result.length; i++) {
                tr = $("<tr>");
                tr.append(
                    "<td>" +
                    "<a href=\"#\" data-toggle=\"modal\" data-target=\"#UpdateDatabaseField\" " +
                    "data-id=\"" + result[i].ID + "\" " +
                    "data-userlevel=\"" + result[i].UserLevel + "\" " +
                    "data-formactive=\"" + result[i].FormActive + "\">" +
                    "<i class=\"fa fa-list-alt\"></i></a></td>"
                ); tr.append("<td>" + result[i].UserLevel + "</td>");
                tr.append("<td>" + result[i].FormActive + "</td>");
                tr.append("</tr>");
                table.append(tr);
            }
            table.append("</table>");
            $("#jsonData").html(table);
        }
    });
};

function UpdateForm(ID) {
    var ID = $('#recipient-ID').val()
    var Nome = $('#recipient-Nome').val()
    var Descrizione = $('#recipient-Descrizione').val()
    var StoreP = $('#recipient-storep').val()
    var Controller = $('#recipient-controller').val()
    var View = $('#recipient-view').val()
    var Table = $('#recipient-table').val()
    var Color = $('#recipient-color').val()
    var Excel = $('#recipient-excel').is(':checked')

    $('#UpdateFormField').modal('hide');

    var Information = { "ID": ID, "Name": Nome, "Description": Descrizione, "StoreProcedure": StoreP, "Controller": Controller, "View": View, "Table": Table, "Color": Color, "Excel": Excel };
    xhr = new XMLHttpRequest,
        $.ajax({
            url: UrlServer() + "/Private/UpdateForm",
            type: "POST",
            contentType: "application/json",
            data: JSON.stringify(Information),
            success: function (Information) {
                var response = JSON.parse(Information);

                if (response.Success > 0) {
                    toastr["success"](" Il campo è stato aggiornato", "Aggiornamento");
                }
                if (response.Error > 0) {
                    toastr["error"](" Il campo non è stato aggiornato", "Errore");
                }
            },
            error: function (xhr) {
                console.log("==== ERROR ====");
                console.log(xhr);
            }
        });
    $('.modal-backdrop').remove();
    location.reload();
}

// Inizializza il comportamento dei radio "Customers" (chiamare da DOMContentLoaded / $(document).ready)
function initCustomerRadios() {
    var customers = document.getElementById('Customers');
    if (!customers) return;

    // Abilita il pulsante Process quando viene selezionato un cliente
    customers.addEventListener('change', function (e) {
        if (e.target && e.target.name === 'customer') {
            document.getElementById('singleFile').disabled = false;

            // Aggiorna attributi di stato per le label (aria-checked / aria-pressed)
            var inputs = customers.querySelectorAll('input[name="customer"]');
            inputs.forEach(function (inp) {
                var lbl = customers.querySelector('label[for="' + inp.id + '"]');
                if (!lbl) return;
                if (inp.checked) {
                    lbl.classList.add('active');
                    lbl.setAttribute('aria-checked', 'true');
                    lbl.setAttribute('aria-pressed', 'true');
                } else {
                    lbl.classList.remove('active');
                    lbl.setAttribute('aria-checked', 'false');
                    lbl.setAttribute('aria-pressed', 'false');
                }
            });
        }
    });

    // Supporto per selezione via click sulle label (non sempre necessario, ma coerente)
    customers.addEventListener('click', function (e) {
        var lbl = e.target.closest('label');
        if (!lbl) return;
        var forId = lbl.getAttribute('for');
        if (!forId) return;
        var inp = document.getElementById(forId);
        if (!inp) return;
        inp.checked = true;
        // triggera change manuale per aggiornare stato
        var ev = new Event('change', { bubbles: true });
        inp.dispatchEvent(ev);
    });
}

// Assicurati di chiamarla quando il DOM è pronto
if (document.readyState === 'loading') {
    document.addEventListener('DOMContentLoaded', initCustomerRadios);
} else {
    initCustomerRadios();
}