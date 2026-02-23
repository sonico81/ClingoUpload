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

    
        checkCustomer = true;
        checkTypeOControl = true;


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
    var data = { "Destination": Destination, "customer": 0, "fileName": filename, "folder": cartella };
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

