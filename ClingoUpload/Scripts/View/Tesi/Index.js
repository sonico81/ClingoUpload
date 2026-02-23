function EnableBtn() {

    var checkFile = false;
    var checkCustomer = false;
    var checkTypeOControl = false;
    $('#singleFile').prop('disabled', true);
    $('#allFiles').prop('disabled', true);

    if ($('#FileNameValue').text() != "") {
        checkFile = true;
    }
    else {
        checkFile = false;
    }

    if ($('input:radio[name=options]').is(":checked")) {
        checkCustomer = true;
    }
    else {
        checkCustomer = false;
    }

    if ($('#TypeOfControl').val() != '' && $('#TypeOfControl').val() != null) {
        checkTypeOControl = true;
    }
    else {
        checkTypeOControl = false;
    }

    if ($('#CartellaValue').text() != 'Processati') {
        if (checkCustomer && parseInt($('#spanUpload').text()) > 0) {
            $('#allFiles').prop('disabled', false);
        }
        else {
            $('#allFiles').prop('disabled', true);
        }

        if (checkFile && checkCustomer && checkTypeOControl) {
            $('#singleFile').prop('disabled', false);
        }
        else {
            $('#singleFile').prop('disabled', true);
        }
    }
}

function UrlServer() {
    return "";
}
// ******************************************
// Funzioni relative ai file Excel
// ******************************************
function Load(Destination) {
    $.getJSON({
        url: UrlServer() + "/Excel/Lista/?Destination=" + Destination,
        success: function (result, status, xhr) {
            //Upload
            var LstUpload = $("<table class=\"table table-hover\">");
            var tr;
            for (var i = 0; i < result.ListaUpload.length; i++) {
                tr = $("<tr>");
                tr.append("<td><i class=\"fa fa-search\" onclick=\"" + Destination + "Visualizza('" + result.ListaUpload[i] + "', 'Upload')\"></i></td>");
                tr.append("<td>" + result.ListaUpload[i] + "</td>");
                tr.append("</tr>");
                LstUpload.append(tr);
            }
            LstUpload.append("</table>");
            $("#Upload").html(LstUpload);
            $('#spanUpload').html(result.ListaUpload.length)

            //Log
            var LstErrore = $("<table class=\"table table-hover\">");
            var tr;
            for (var i = 0; i < result.ListaErrore.length; i++) {
                tr = $("<tr>");
                tr.append("<td><i class=\"fa fa-cloud-download\" onclick=\"DownloadLog('" + Destination + "', '" + result.ListaErrore[i] + "')\"></i></td>");
                tr.append("<td>" + result.ListaErrore[i] + "</td>");
                tr.append("</tr>");
                LstErrore.append(tr);
            }
            LstErrore.append("</table>");
            $("#Errore").html(LstErrore);
            $('#spanErrore').html(result.ListaErrore.length)

            //Processati
            var LstProcessati = $("<table class=\"table table-hover\">");
            var tr;
            for (var i = 0; i < result.ListaProcessati.length; i++) {
                tr = $("<tr>");
                tr.append("<td>" + result.ListaProcessati[i] + "</td>");
                tr.append("</tr>");
                LstProcessati.append(tr);
            }
            LstProcessati.append("</table>");
            $("#Processati").html(LstProcessati);
            $('#spanProcessati').html(result.ListaProcessati.length)
        }
    });
};

function Process(Destination) {
    var customer = $("input[name='options']:checked").val();
    var filename = $('#FileNameValue').text();
    var cartella = $('#CartellaValue').text();
    var data = { "Destination": Destination, "customer": customer, "fileName": filename, "folder": cartella };
    xhr = new XMLHttpRequest,
        $("div.spanner").addClass("show");
    $("div.overlay").addClass("show");
    $.ajax({
        url: UrlServer() + "/Excel/Process",
        type: "POST",
        contentType: "application/json",
        data: JSON.stringify(data),
        success: function (data) {
            console.log("==== SUCCESS ====");

            var response = JSON.parse(data);

            if (response.Success > 0) {
                toastr["success"](response.Success + " record[s] sono stati processati", "Record Processato");
            }
            if (response.Warning > 0) {
                toastr["warning"](response.Warning + " record[s] già presente", "Record non Processato");
            }
            if (response.Error > 0) {
                toastr["error"](response.Error + " record[s] non caricato", "Errore");
            }

            Load(Destination);
        },
        complete: function () {
            $("div.spanner").attr("class", "spanner");
            $("div.overlay").attr("class", "overlay");
        },
        error: function (xhr, textStatus, errorThrown) {
            alert(errorThrown);
        }
    });

    Load(Destination);
};

function DownloadTemplate(Template) {

    window.open(UrlServer() + "/Excel/DownloadTemplate?Template=" + Template, '_blank');
};

function DownloadLog(Destination, fileName) {

    window.open(UrlServer() + "/Excel/DownloadLog?Destination=" + Destination + "&fileName=" + fileName, '_blank');
};

// ******************************************
// Funzioni relative ai file MTR
// ******************************************
function MTRLoad() {
    $.getJSON({
        url: UrlServer() + "/MTR/MTRLista",
        success: function (result, status, xhr) {
            //Upload
            var LstUpload = $("<table class=\"table table-hover\">");
            var tr;
            for (var i = 0; i < result.ListaUpload.length; i++) {
                tr = $("<tr>");
                tr.append("<td><i class=\"fa fa-search\" onclick=\"MTRVisualizza('" + result.ListaUpload[i] + "', 'Upload')\"></i></td>");
                tr.append("<td>" + result.ListaUpload[i] + "</td>");
                tr.append("</tr>");
                LstUpload.append(tr);
            }
            LstUpload.append("</table>");
            $("#Upload").html(LstUpload);
            $('#spanUpload').html(result.ListaUpload.length)

            //NoInventario
            var LstNoInventario = $("<table class=\"table table-hover\">");
            var tr;
            for (var i = 0; i < result.ListaNoInventario.length; i++) {
                tr = $("<tr>");
                tr.append("<td><a href=\"#ModalRename\" data-toggle=\"modal\" data-target=\"#RenameModal\" data-whatever=\"" + result.ListaNoInventario[i] + "\"><i class=\"fa fa-edit\"></i></a></td>");
                tr.append("<td><a href=\"#\"><i class=\"fa fa-search\" onclick=\"MTRVisualizza('" + result.ListaNoInventario[i] + "', 'NoInventory')\"></i></a></td>");
                tr.append("<td>" + result.ListaNoInventario[i] + "</td>");
                tr.append("</tr>");
                LstNoInventario.append(tr);
            }
            LstNoInventario.append("</table>");
            $("#NoInventario").html(LstNoInventario);
            $('#spanNoInventario').html(result.ListaNoInventario.length)

            //Errore
            var LstErrore = $("<table class=\"table table-hover\">");
            var tr;
            for (var i = 0; i < result.ListaErrore.length; i++) {
                tr = $("<tr>");
                tr.append("<td><i class=\"fa fa-search\" onclick=\"MTRVisualizza('" + result.ListaErrore[i] + "', 'Errore')\"></i></td>");
                tr.append("<td>" + result.ListaErrore[i] + "</td>");
                tr.append("</tr>");
                LstErrore.append(tr);
            }
            LstErrore.append("</table>");
            $("#Errore").html(LstErrore);
            $('#spanErrore').html(result.ListaErrore.length)

            //Processati
            var LstProcessati = $("<table class=\"table table-hover\">");
            var tr;
            for (var i = 0; i < result.ListaProcessati.length; i++) {
                tr = $("<tr>");
                tr.append("<td><i class=\"fa fa-search\" onclick=\"MTRVisualizza('" + result.ListaProcessati[i] + "', 'Processati', false)\"></i></td>");
                tr.append("<td>" + result.ListaProcessati[i] + "</td>");
                tr.append("</tr>");
                LstProcessati.append(tr);
            }
            LstProcessati.append("</table>");
            $("#Processati").html(LstProcessati);
            $('#spanProcessati').html(result.ListaProcessati.length)
        }
    });
    $('#Data').remove();
    $('#FileNameValue').text('');
    $('#CartellaValue').text('');

};

function MTRVisualizza(filename, cartella, state) {
    $.getJSON({
        url: UrlServer() + "/MTR/MTRVisualizza/?filename=" + filename + "&folder=" + cartella,
        success: function (result, status, xhr) {
            var table = $("<table id=\"Data\" class=\"table table-hover table-bordered table-sm\"><tr><th>PlugIn</th><th>InfoType</th><th>InfoName</th><th>InfoParameter</th><th>Description</th><th>Value</th><th>Unit</th><th>Min</th><th>Max</th><th>Passed</th></tr>");
            var tr;
            for (var i = 0; i < result.Misura.length; i++) {
                tr = $("<tr>");
                tr.append("<td>" + result.Misura[i].PlugIn + "</td>");
                tr.append("<td>" + result.Misura[i].InfoType + "</td>");
                tr.append("<td>" + result.Misura[i].InfoName + "</td>");
                tr.append("<td>" + result.Misura[i].InfoParameter + "</td>");
                tr.append("<td>" + result.Misura[i].Description + "</td>");
                tr.append("<td>" + result.Misura[i].Value + "</td>");
                tr.append("<td>" + result.Misura[i].Unit + "</td>");
                tr.append("<td>" + result.Misura[i].Min + "</td>");
                tr.append("<td>" + result.Misura[i].Max + "</td>");
                tr.append("<td>" + result.Misura[i].Passed + "</td>");
                tr.append("</tr>");
                table.append(tr);
            }
            table.append("</table>");
            $("#jsonData").html(table);
            $('#FileNameValue').text(filename);
            $('#CartellaValue').text(cartella);

            EnableBtn()
        }
    });
};

function MTRProcess() {
    var customer = $("input[name='options']:checked").val();
    var filename = $('#FileNameValue').text();
    var cartella = $('#CartellaValue').text();
    var data = { "customer": customer, "fileName": filename, "folder": cartella };
    xhr = new XMLHttpRequest,

        $.ajax({
            url: UrlServer() + "/MTR/MTRProcess",
            type: "POST",
            contentType: "application/json",
            data: JSON.stringify(data),
            success: function (data) {
                console.log("==== SUCCESS ====");

                var response = JSON.parse(data);

                if (response.Success > 0) {
                    toastr["success"](" Il File è stato processato", "File Processato");
                }
                if (response.Warning > 0) {
                    toastr["warning"](" Inventario non presente o verifca già inserita", "File non Processato");
                }
                if (response.Error > 0) {
                    toastr["error"](" Il file non è stato caricato", "Errore");
                }
            },
            error: function (xhr) {
                console.log("==== ERROR ====");
                console.log(xhr);
            }
        });

    MTRLoad();

};

function MTRProcessAll() {
    var customer = $("input[name='options']:checked").val();
    var data = { "customer": customer };
    xhr = new XMLHttpRequest,
        $("div.spanner").addClass("show");
    $("div.overlay").addClass("show");
    $.ajax({
        url: UrlServer() + "/MTR/MTRProcessAll",
        type: "POST",
        contentType: "application/json",
        data: JSON.stringify(data),
        success: function (data) {
            console.log("==== SUCCESS ====");

            var response = JSON.parse(data);

            if (response.Success > 0) {
                toastr["success"](response.Success + "  file[s] sono stati processati", "File[s] Processati");
            }
            if (response.Warning > 0) {
                toastr["warning"](response.Warning + "  Inventari non presenti o verifca già inserita", "File[s] Non Processati");
            }
            if (response.Error > 0) {
                toastr["error"](response.Error + "  file[s] non sono stati caricati", "Errore di Processo");
            }

            MTRLoad();
        },
        complete: function () {
            $("div.spanner").attr("class", "spanner");
            $("div.overlay").attr("class", "overlay");
        },
        error: function (xhr, textStatus, errorThrown) {
            alert(errorThrown);
        }
    });

    MTRLoad();

};

function Rename() {
    var OldFile = $('#recipient-name-old').val();
    var NewFile = $('#recipient-name-new').val();

    $('#RenameModal').modal('hide');

    var data = { "OldFile": OldFile, "NewFile": NewFile };
    xhr = new XMLHttpRequest,
        $.ajax({
            url: UrlServer() + "/MTR/MTRRename",
            type: "POST",
            contentType: "application/json",
            data: JSON.stringify(data),
            success: function (data) {
                var response = JSON.parse(data);

                if (response.Success > 0) {
                    toastr["success"](" Il File è stato rinominato", "File Rinominato");
                }
                if (response.Error > 0) {
                    toastr["error"](" Il file non è stato rinominato", "Errore");
                }
            },
            error: function (xhr) {
                console.log("==== ERROR ====");
                console.log(xhr);
            }
        });

    $('.modal-backdrop').remove();
    MTRLoad();
}


// **********************************************************
// Funzioni relative ai controlli Excel fatti da Polygon
// **********************************************************

function POLYGONVisualizza(filename, cartella) {
    $.getJSON({
        url: UrlServer() + "/Excel/Visualizza/?Destination=POLYGON&filename=" + filename + "&location=" + cartella,
        success: function (result, status, xhr) {
            var table = $("<table class=\"table table-hover table-bordered table-sm\"><tr><th>Inventario</th><th>Classe</th><th>Produttore</th><th>Modello</th><th>Matricola</th><th>Data</th><th>Stato</th></tr>");
            var tr;
            for (var i = 1; i < result.Misura.length; i++) {
                if (result.Misura[i].Status == 1) {
                    tr = $("<tr class= \"CheckError\">");
                }
                else {
                    tr = $("<tr>");
                }
                tr.append("<td>" + result.Misura[i].Inventario + "</td>");
                tr.append("<td>" + result.Misura[i].Classe + "</td>");
                tr.append("<td>" + result.Misura[i].Produttore + "</td>");
                tr.append("<td>" + result.Misura[i].Modello + "</td>");
                tr.append("<td>" + result.Misura[i].Matricola + "</td>");
                tr.append("<td>" + result.Misura[i].Data + "</td>");
                tr.append("<td>" + result.Misura[i].Stato + "</td>");
                tr.append("</tr>");
                table.append(tr);
            }
            table.append("</table>");
            $("#jsonData").html(table);
            $('#FileNameValue').text(filename);
            $('#CartellaValue').text(cartella);
            EnableBtn()
        }
    });
};



// **********************************************************
// Funzioni relative ai controlli Excel fatti da Tesi
// **********************************************************

function TESIVisualizza(filename, cartella) {
    $.getJSON({
        url: UrlServer() + "/Excel/Visualizza/?Destination=TESI&filename=" + filename + "&location=" + cartella,
        success: function (result, status, xhr) {
            var table = $("<table class=\"table table-hover table-bordered table-sm\"><tr><th>Inventario</th><th>Classe</th><th>Produttore</th><th>Modello</th><th>Matricola</th><th>Data</th><th>Stato</th></tr>");
            var tr;
            for (var i = 1; i < result.Misura.length; i++) {
                if (result.Misura[i].Status == 1) {
                    tr = $("<tr class= \"CheckError\">");
                }
                else {
                    tr = $("<tr>");
                }
                tr.append("<td>" + result.Misura[i].Inventario + "</td>");
                tr.append("<td>" + result.Misura[i].Classe + "</td>");
                tr.append("<td>" + result.Misura[i].Produttore + "</td>");
                tr.append("<td>" + result.Misura[i].Modello + "</td>");
                tr.append("<td>" + result.Misura[i].Matricola + "</td>");
                tr.append("<td>" + result.Misura[i].Data + "</td>");
                tr.append("<td>" + result.Misura[i].Stato + "</td>");
                tr.append("</tr>");
                table.append(tr);
            }
            table.append("</table>");
            $("#jsonData").html(table);
            $('#FileNameValue').text(filename);
            $('#CartellaValue').text(cartella);
            EnableBtn()
        }
    });
};

// **********************************************************
// Inserimenti massivi di Inventari da Excel
// **********************************************************
function InventarioVisualizza(filename, cartella) {
    $.getJSON({
        url: UrlServer() + "/Excel/Visualizza/?Destination=Inventario&filename=" + filename + "&location=" + cartella,
        success: function (result, status, xhr) {
            var table = $("<table class=\"table table-hover table-bordered table-sm\"><tr><th>Inventario</th><th>Sistema/Modulo</th><th>Status</th></tr>");
            var tr;
            for (var i = 1; i < result.Misura.length; i++) {
                if (result.Misura[i].Status == 1) {
                    tr = $("<tr class= \"CheckError\">");
                }
                else {
                    tr = $("<tr>");
                }
                tr.append("<td>" + result.Misura[i].Inventario + "</td>");
                tr.append("<td>" + result.Misura[i].SistemaModulo + "</td>");
                tr.append("<td>" + result.Misura[i].Status + "</td>");
                tr.append("</tr>");
                table.append(tr);
            }
            table.append("</table>");
            $("#jsonData").html(table);
            $('#FileNameValue').text(filename);
            $('#CartellaValue').text(cartella);
            EnableBtn()
        }
    });
};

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