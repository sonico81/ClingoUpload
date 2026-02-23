using ExcelDataReader;
using Newtonsoft.Json;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Xml;

namespace ClingoUpload.Controllers
{
    public class ExcelController : Controller
    {
        // GET: Excel
        public ActionResult Index()
        {
            return View();
        }

        public ActionResult Vista(string Destination)
        {
            string UserFolder = Models.GlobalVariable.UserFolder;
            string Root = Models.ExcelModel.Root(UserFolder, Destination);
            string Upload = Models.ExcelModel.Upload(UserFolder, Destination);
            string Log = Models.ExcelModel.Log(UserFolder, Destination);
            string Processati = Models.ExcelModel.Processati(UserFolder, Destination);


            if (!Directory.Exists(Server.MapPath(Root)))
            {
                Directory.CreateDirectory(Server.MapPath(Root));
                Directory.CreateDirectory(Server.MapPath(Upload));
                Directory.CreateDirectory(Server.MapPath(Log));
                Directory.CreateDirectory(Server.MapPath(Processati));
                Models.DBAction.HostProcessor.InsertLog(DateTime.Now, UserFolder, Models.Tools.GetIPAddress(), "CREATE", null, "Creazione Cartelle Excel: " + Destination);
            }

            ViewBag.Destination = Destination;
            return View("~/Views/" + Destination + "/Index.cshtml");
        }

        public string Upload(string Destination)
        {
            string UserFolder = Models.GlobalVariable.UserFolder;
            string Root = Models.ExcelModel.Root(UserFolder, Destination);
            string Upload = Models.ExcelModel.Upload(UserFolder, Destination);
            string Log = Models.ExcelModel.Log(UserFolder, Destination);
            string Processati = Models.ExcelModel.Processati(UserFolder, Destination);

            string path = Server.MapPath(Upload);
            string fName = "";

            Models.Directory.Upload UploadFile = new Models.Directory.Upload();

            foreach (string filename in Request.Files)
            {
                string prova = filename;
                HttpPostedFileBase file = Request.Files[filename];
                fName = file.FileName;
                if (fName != null)
                {
                    string fileName = Path.GetFileName(file.FileName);
                    file.SaveAs(path + fileName);
                    Models.DBAction.HostProcessor.InsertLog(DateTime.Now, UserFolder, Models.Tools.GetIPAddress(), "UPLOAD", fileName, "Upload del File sul server");
                    UploadFile.Success++;
                }
                else
                {
                    UploadFile.Error++;
                }
            }

            return JsonConvert.SerializeObject(UploadFile);
        }

        public string Lista(string Destination)
        {
            string UserFolder = Models.GlobalVariable.UserFolder;
            string Root = Models.ExcelModel.Root(UserFolder, Destination);
            string Upload = Models.ExcelModel.Upload(UserFolder, Destination);
            string Log = Models.ExcelModel.Log(UserFolder, Destination);
            string Processati = Models.ExcelModel.Processati(UserFolder, Destination);

            Models.Directory.Cartelle Cartelle = new Models.Directory.Cartelle
            {
                NumberUpload = (Directory.GetFiles(Server.MapPath(Upload))).Count(),
                ListaUpload = new List<string>(Directory.GetFiles(Server.MapPath(Upload)).Select(Path.GetFileName)),
                NumberErrore = (Directory.GetFiles(Server.MapPath(Log))).Count(),
                ListaErrore = new List<string>(Directory.GetFiles(Server.MapPath(Log)).Select(Path.GetFileName)),
                NumberProcessati = (Directory.GetFiles(Server.MapPath(Processati))).Count(),
                ListaProcessati = new List<string>(Directory.GetFiles(Server.MapPath(Processati)).Select(Path.GetFileName))
            };

            return JsonConvert.SerializeObject(Cartelle);
        }

        public string Visualizza(string Destination, string filename, string location)
        {
            List<Models.PrivateSettings.Form> Impostazioni = Models.PrivateSettings.QuerySettingForm(Destination);
            string UserFolder = Models.GlobalVariable.UserFolder;
            string Root = Models.ExcelModel.Root(UserFolder, Destination);
            string Upload = Models.ExcelModel.Upload(UserFolder, Destination);
            string Log = Models.ExcelModel.Log(UserFolder, Destination);
            string Processati = Models.ExcelModel.Processati(UserFolder, Destination);

            DataSet result;
            var Fields = Models.DBAction.HostProcessor.QueryField(Impostazioni[0].Table, false);
            List<int> Colonne = new List<int>();
            List<int> Controllo = new List<int>();

            using (var stream = new FileStream(Server.MapPath(Root + location + "/" + filename), FileMode.Open, FileAccess.Read))
            {
                foreach (Models.PrivateSettings.Fields ExcelField in Fields)
                {
                    Colonne.Add(ExcelField.Indice);
                };
                foreach (Models.PrivateSettings.Fields Check in Fields)
                {
                    if (Check.Check)
                    {
                        Controllo.Add(Check.Indice);
                    }
                };

                using (var reader = ExcelReaderFactory.CreateReader(stream))
                {
                    result = reader.AsDataSet(new ExcelDataSetConfiguration()
                    {
                        ConfigureDataTable = (tableReader) => new ExcelDataTableConfiguration()
                        {
                            FilterColumn = (rowReader, columnIndex) =>
                            {
                                return Colonne.Contains(columnIndex);
                            }
                        }
                    });
                }
            }

            ArrayList Tabella = new ArrayList();
            List<Dictionary<string, object>> table;
            Dictionary<string, object> data;

            DataTable dt = result.Tables[0];

            string value = "";
            table = new List<Dictionary<string, object>>();
            foreach (DataRow dr in dt.Rows)
            {
                data = new Dictionary<string, object>();
                foreach (DataColumn col in dt.Columns)
                {
                    value = Fields.Find(item => "Column" + item.Indice.ToString() == col.ColumnName).Name;
                    data.Add(Fields.Find(item => "Column" + item.Indice.ToString() == col.ColumnName).Name, dr[col].ToString());
                }

                bool Ok = true;
                for (int i = 0; i < Controllo.Count; i++)
                {
                    int k = Controllo[i];
                    if (dr[k].ToString() == "")
                    {
                        Ok = Ok && false;
                    }
                }
                if (!Ok)
                {
                    data.Add("Status", 1);
                }
                else
                {
                    data.Add("Status", 0);
                }
                table.Add(data);
            }
            Tabella.Add(table);

            string Json = JsonConvert.SerializeObject(new { Misura = Tabella }).Replace("[[", "[").Replace("]]", "]");
            dynamic deserialized = JsonConvert.DeserializeObject(Json);
            string test = JsonConvert.SerializeObject(deserialized.Misura[3]);
            int lunghezza = deserialized.Misura.Count;
            return Json;
        }

        [HttpPost]
        public string Process(string Destination, int customer, string fileName, string folder)
        {
            string UserFolder = Models.GlobalVariable.UserFolder;
            string Root = Models.ExcelModel.Root(UserFolder, Destination);
            string Upload = Models.ExcelModel.Upload(UserFolder, Destination);
            string Log = Models.ExcelModel.Log(UserFolder, Destination);
            string Processati = Models.ExcelModel.Processati(UserFolder, Destination);

            List<Models.PrivateSettings.Form> Impostazioni = Models.PrivateSettings.QuerySettingForm(Destination);
            var StoreProcedure = Impostazioni[0].StoreProcedure;

            int CountRecordImportato = 0;
            List<Models.ExcelModel.Record> ListRecordImportato = new List<Models.ExcelModel.Record>();

            int CountRecordGiaImportato = 0;
            List<Models.ExcelModel.Record> ListRecordGiaImportato = new List<Models.ExcelModel.Record>();

            int CountRecordNoInventario = 0;
            List<Models.ExcelModel.Record> ListRecordNoInventario = new List<Models.ExcelModel.Record>();

            int CountRecordErrore = 0;
            List<Models.ExcelModel.Record> ListRecordErrore = new List<Models.ExcelModel.Record>();

            int IDUser = Models.GlobalVariable.UserID;
            string pathOrigin = Server.MapPath(Root + folder + "/");
            string sFileName = Path.GetFileNameWithoutExtension(fileName);

            dynamic jsonfile = JsonConvert.DeserializeObject(Visualizza(Destination, fileName, folder));
            string jsonfield;

            string connString = Models.DBAction.SqlDataAccess.GetConnectionString("Clingo");
            int output;
            Models.Directory.Upload UploadFile = new Models.Directory.Upload();

            for (int i = 1; i < jsonfile.Misura.Count; i++)
            {
                try
                {
                    jsonfield = JsonConvert.SerializeObject(jsonfile.Misura[i]);
                    XmlDocument DocumentXML = JsonConvert.DeserializeXmlNode(jsonfield, "root");
                    //System.Diagnostics.Debug.WriteLine(jsonfield);
                    SqlConnection conn = new SqlConnection(connString);
                    SqlCommand cmd = new SqlCommand(StoreProcedure, conn);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add(new SqlParameter("@jsonfile", Convert.ToString(jsonfield)));
                    cmd.Parameters.Add(new SqlParameter("@customer", Convert.ToString(customer)));
                    cmd.Parameters.Add(new SqlParameter("@UserID", Convert.ToInt32(IDUser)));
                    cmd.Parameters.Add(new SqlParameter("@DocumentXML", DocumentXML.InnerXml));
                    SqlParameter Result = new SqlParameter("@Result", SqlDbType.Int);
                    Result.Direction = ParameterDirection.Output;
                    cmd.Parameters.Add(Result);
                    conn.Open();
                    cmd.ExecuteNonQuery();
                    output = Convert.ToInt32(cmd.Parameters["@Result"].Value.ToString());
                    conn.Close();
                    conn.Dispose();

                    switch (output)
                    {
                        case 0: //PROCESSATO
                            Models.DBAction.HostProcessor.InsertLog(DateTime.Now, UserFolder, Models.Tools.GetIPAddress(), "PROCESS", fileName, "(0) - Record processato sul db");
                            CountRecordImportato++;
                            ListRecordImportato.Add(new Models.ExcelModel.Record() { Inventario = JsonConvert.SerializeObject(jsonfile.Misura[i].Inventario), Riga = i });
                            UploadFile.Success++;
                            break;
                        case 1: //ERRORE GENERICO
                            Models.DBAction.HostProcessor.InsertLog(DateTime.Now, UserFolder, Models.Tools.GetIPAddress(), "PROCESS", fileName, "(1) - Record non processato, Errore Gerico");
                            CountRecordErrore++;
                            ListRecordErrore.Add(new Models.ExcelModel.Record() { Riga = i });
                            UploadFile.Error++;
                            break;
                        case 2: //ISPEZIONE GIA' INSERITA
                            Models.DBAction.HostProcessor.InsertLog(DateTime.Now, UserFolder, Models.Tools.GetIPAddress(), "PROCESS", fileName, "(3) - Record non processato, Ispezione già inserita");
                            CountRecordGiaImportato++;
                            ListRecordGiaImportato.Add(new Models.ExcelModel.Record() { Inventario = JsonConvert.SerializeObject(jsonfile.Misura[i].Inventario), Riga = i });
                            UploadFile.Warning++;
                            break;
                        case 3: //NO INVENTARIO
                            Models.DBAction.HostProcessor.InsertLog(DateTime.Now, UserFolder, Models.Tools.GetIPAddress(), "PROCESS", fileName, "(2) - Record non processato, Nessun Inventario");
                            CountRecordNoInventario++;
                            ListRecordNoInventario.Add(new Models.ExcelModel.Record() { Inventario = JsonConvert.SerializeObject(jsonfile.Misura[i].Inventario), Classe = JsonConvert.SerializeObject(jsonfile.Misura[i].Device), Riga = i });
                            UploadFile.Warning++;
                            break;
                        case 41: //ALTRO CUSTOMER
                            Models.DBAction.HostProcessor.InsertLog(DateTime.Now, UserFolder, Models.Tools.GetIPAddress(), "PROCESS", fileName, "(4) - Record non processato, Altro customer");
                            CountRecordImportato++;
                            ListRecordImportato.Add(new Models.ExcelModel.Record() { Inventario = JsonConvert.SerializeObject(jsonfile.Misura[i].Inventario), Riga = i });
                            UploadFile.Warning++;
                            break;
                        case 42: //ALTRO CUSTOMER
                            Models.DBAction.HostProcessor.InsertLog(DateTime.Now, UserFolder, Models.Tools.GetIPAddress(), "PROCESS", fileName, "(4) - Record non processato, Altro customer");
                            CountRecordImportato++;
                            ListRecordImportato.Add(new Models.ExcelModel.Record() { Inventario = JsonConvert.SerializeObject(jsonfile.Misura[i].Inventario), Riga = i });
                            UploadFile.Warning++;
                            break;
                        case 43: //ALTRO CUSTOMER
                            Models.DBAction.HostProcessor.InsertLog(DateTime.Now, UserFolder, Models.Tools.GetIPAddress(), "PROCESS", fileName, "(4) - Record non processato, Altro customer");
                            CountRecordImportato++;
                            ListRecordImportato.Add(new Models.ExcelModel.Record() { Inventario = JsonConvert.SerializeObject(jsonfile.Misura[i].Inventario), Riga = i });
                            UploadFile.Warning++;
                            break;
                        default: //ERRORE ESTERNO
                            Models.DBAction.HostProcessor.InsertLog(DateTime.Now, UserFolder, Models.Tools.GetIPAddress(), "PROCESS", fileName, "(*) - Errore generico del Controller MVC");
                            CountRecordErrore++;
                            ListRecordErrore.Add(new Models.ExcelModel.Record() { Riga = i });
                            UploadFile.Error++;
                            break;
                    }
                }
                catch
                {
                    CountRecordErrore++;
                    ListRecordErrore.Add(new Models.ExcelModel.Record() { Riga = i });
                    UploadFile.Error++;
                }
            }

            System.IO.File.Move(pathOrigin + fileName, Processati + fileName);

            using (StreamWriter sw = new StreamWriter(Log + "Log_" + (DateTime.Now).ToString().Replace("/", "").Replace(" ", "").Replace(":", "") + ".txt"))
            {
                sw.WriteLine("----------------------------------------------------------------------------------");
                sw.WriteLine("Log del file:             " + sFileName);
                sw.WriteLine("----------------------------------------------------------------------------------");
                sw.WriteLine("Righe processate:         " + jsonfile.Misura.Count);
                sw.WriteLine("Righe con errori:         " + CountRecordErrore);
                sw.WriteLine("Controlli già presenti:   " + CountRecordGiaImportato);
                sw.WriteLine("Controlli Importati:      " + CountRecordImportato);
                sw.WriteLine("Controlli No Inventario:  " + CountRecordNoInventario);

                // Con Errori
                sw.WriteLine();
                sw.WriteLine("Elenco record con errori non importati:");
                foreach (Models.ExcelModel.Record elementErrore in ListRecordErrore)
                {
                    sw.WriteLine("  Riga: " + elementErrore.Riga);
                }

                // Già importati
                sw.WriteLine();
                sw.WriteLine("Elenco record Già Importati:");
                foreach (Models.ExcelModel.Record elementGiaImportati in ListRecordGiaImportato)
                {
                    sw.WriteLine("  Riga: " + elementGiaImportati.Riga + " - Inventario: " + elementGiaImportati.Inventario);
                }

                // Record Importati
                sw.WriteLine();
                sw.WriteLine("Elenco record Importati:");
                foreach (Models.ExcelModel.Record elementImportati in ListRecordImportato)
                {
                    sw.WriteLine("  Riga: " + elementImportati.Riga + " - Inventario: " + elementImportati.Inventario);
                }

                // No inventario 
                sw.WriteLine();
                sw.WriteLine("Elenco record non importati:");
                foreach (Models.ExcelModel.Record elementNoInventario in ListRecordNoInventario)
                {
                    sw.WriteLine("  Riga: " + elementNoInventario.Riga + " - Inventario: " + elementNoInventario.Inventario + " - Classe Apparecchiatura:" + elementNoInventario.Classe);
                }
            }

            return JsonConvert.SerializeObject(UploadFile);
        }

        public FileResult DownloadTemplate(string Template)
        {
            if (!string.IsNullOrEmpty(Template))
            {
                string FolderTemplate = "~/File/_Template/";
                string path = Server.MapPath(FolderTemplate + Template);

                //Read the File data into Byte Array.
                byte[] bytes = System.IO.File.ReadAllBytes(path);

                //Send the File to Download.
                return File(bytes, "application/octet-stream", Template);
            }
            return null;
        }

        public FileResult DownloadLog(string Destination, string fileName)
        {
            string UserFolder = Models.GlobalVariable.UserFolder;
            string Log = Models.ExcelModel.Log(UserFolder, Destination);

            if (!string.IsNullOrEmpty(fileName))
            {
                string path = Server.MapPath(Log + fileName);

                //Read the File data into Byte Array.
                byte[] bytes = System.IO.File.ReadAllBytes(path);

                //Send the File to Download.
                return File(bytes, "application/octet-stream", fileName);
            }
            return null;
        }
    }
}