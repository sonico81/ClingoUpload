using Newtonsoft.Json;
using System;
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
    public class MTRController : Controller
    {
        public ActionResult Index()
        {
            string UserFolder = Models.GlobalVariable.UserFolder;
            string Root = Models.MTRModel.Root(UserFolder);
            string Upload = Models.MTRModel.Upload(UserFolder);
            string Errore = Models.MTRModel.Errore(UserFolder);
            string Processati = Models.MTRModel.Processati(UserFolder);
            string NoInventario = Models.MTRModel.NoInventario(UserFolder);

            if (!Directory.Exists(Server.MapPath(Root)))
            {
                Directory.CreateDirectory(Server.MapPath(Root));
                Directory.CreateDirectory(Server.MapPath(Upload));
                Directory.CreateDirectory(Server.MapPath(Errore));
                Directory.CreateDirectory(Server.MapPath(Processati));
                Directory.CreateDirectory(Server.MapPath(NoInventario));
                Models.DBAction.HostProcessor.InsertLog(DateTime.Now, UserFolder, Models.Tools.GetIPAddress(), "CREATE", null, "Creazione Cartelle MTR");
            }

            return View();
        }

        public string MTRLista()
        {
            string UserFolder = Models.GlobalVariable.UserFolder;
            string Root = Models.MTRModel.Root(UserFolder);
            string Upload = Models.MTRModel.Upload(UserFolder);
            string Errore = Models.MTRModel.Errore(UserFolder);
            string Processati = Models.MTRModel.Processati(UserFolder);
            string NoInventario = Models.MTRModel.NoInventario(UserFolder);

            Models.Directory.Cartelle Cartelle = new Models.Directory.Cartelle
            {
                NumberUpload = (Directory.GetFiles(Server.MapPath(Upload))).Count(),
                ListaUpload = new List<string>(Directory.GetFiles(Server.MapPath(Upload)).Select(Path.GetFileName)),
                NumberErrore = (Directory.GetFiles(Server.MapPath(Errore))).Count(),
                ListaErrore = new List<string>(Directory.GetFiles(Server.MapPath(Errore)).Select(Path.GetFileName)),
                NumberProcessati = (Directory.GetFiles(Server.MapPath(Processati))).Count(),
                ListaProcessati = new List<string>(Directory.GetFiles(Server.MapPath(Processati)).Select(Path.GetFileName)),
                NumberNoInventario = (Directory.GetFiles(Server.MapPath(NoInventario))).Count(),
                ListaNoInventario = new List<string>(Directory.GetFiles(Server.MapPath(NoInventario)).Select(Path.GetFileName))
            };

            return JsonConvert.SerializeObject(Cartelle);
        }

        public string MTRVisualizza(string filename, string folder)
        {
            string UserFolder = Models.GlobalVariable.UserFolder;
            string Root = Models.MTRModel.Root(UserFolder);
            int IDUser = Models.GlobalVariable.UserID;

            Models.MTRFile.METRONFile root = (Models.MTRFile.METRONFile)Models.ConvertEngine.Deserialize(Server.MapPath(Root + folder + "/" + filename), typeof(Models.MTRFile.METRONFile));

            Models.MTRView.Information Prova = new Models.MTRView.Information
            {
                Modello = root.setup.testinstruments.mtidata.Type,
                SerialNumber = root.setup.testinstruments.mtidata.SerialNumber,
                Firmware = root.setup.testinstruments.mtidata.Version,
                Calibrazione = root.setup.testinstruments.mtidata.CalibrationDate,
                Localizzazione = root.setup.dut.Item[4].Text,
                Template = root.Template.Name,
                Inventario = root.setup.dut.Item[1].Text,
                Data = root.Record.TestData.Date.Day + "/" + root.Record.TestData.Date.Month + "/" + root.Record.TestData.Date.Year,
                Ora = root.Record.TestData.Date.Hour + ":" + root.Record.TestData.Date.Min + ":" + root.Record.TestData.Date.Sec,
                User = IDUser,
                Misura = new List<Models.MTRView.RowObject>()
            };

            for (int R_Lev0 = 0; R_Lev0 < root.Record.ResultData.ResultItem.Count; R_Lev0++)
            {
                int[] ResultArray_0 = new int[root.Record.ResultData.ResultItem.Count];
                int[] TemplateArray_0 = new int[root.Template.TemplateData.TestElement.Count];
                for (int RA_0 = 0; RA_0 < root.Record.ResultData.ResultItem.Count; RA_0++)
                {
                    ResultArray_0[RA_0] = root.Record.ResultData.ResultItem[RA_0].ElementID;
                }
                for (int TA_0 = 0; TA_0 < root.Template.TemplateData.TestElement.Count; TA_0++)
                {
                    TemplateArray_0[TA_0] = root.Template.TemplateData.TestElement[TA_0].ID;
                }
                int i_0 = Models.Tools.IndexList(ResultArray_0, TemplateArray_0, R_Lev0);

                Prova.Misura.Add(new Models.MTRView.RowObject
                {
                    Level = "0.A",
                    ResultID = root.Record.ResultData.ResultItem[R_Lev0].ElementID.ToString(),
                    PlugIn = root.Template.TemplateData.TestElement[i_0].PlugInTE.Name,
                    InfoType = root.Template.TemplateData.TestElement[i_0].Info.Type,
                    InfoName = root.Template.TemplateData.TestElement[i_0].Info.Name,
                    InfoParameter = (root.Template.TemplateData.TestElement[i_0].Info.Parameter ?? ""),
                    Description = "",
                    Value = "",
                    Unit = "",
                    Min = "",
                    Max = "",
                    Passed = root.Record.ResultData.ResultItem[R_Lev0].Status,
                });

                //LIVELLO 1 
                if (root.Record.ResultData.ResultItem[R_Lev0].ResultItem.Count > 0)
                {
                    for (int R_Lev1 = 0; R_Lev1 < root.Record.ResultData.ResultItem[R_Lev0].ResultItem.Count; R_Lev1++)
                    {
                        int[] ResultArray_1 = new int[root.Record.ResultData.ResultItem[R_Lev0].ResultItem.Count];
                        int[] TemplateArray_1 = new int[root.Template.TemplateData.TestElement[i_0].TestElement.Count];
                        for (int RA_1 = 0; RA_1 < root.Record.ResultData.ResultItem[R_Lev0].ResultItem.Count; RA_1++)
                        {
                            ResultArray_1[RA_1] = root.Record.ResultData.ResultItem[R_Lev0].ResultItem[RA_1].ElementID;
                        }
                        for (int TA_1 = 0; TA_1 < root.Template.TemplateData.TestElement[i_0].TestElement.Count; TA_1++)
                        {
                            TemplateArray_1[TA_1] = root.Template.TemplateData.TestElement[i_0].TestElement[TA_1].ID;
                        }
                        int i_1 = Models.Tools.IndexList(ResultArray_1, TemplateArray_1, R_Lev1);

                        Prova.Misura.Add(new Models.MTRView.RowObject
                        {
                            Level = "1.A",
                            ResultID = root.Record.ResultData.ResultItem[R_Lev0].ResultItem[R_Lev1].ElementID.ToString(),
                            PlugIn = root.Template.TemplateData.TestElement[i_0].TestElement[i_1].PlugInTE.Name,
                            InfoType = root.Template.TemplateData.TestElement[i_0].TestElement[i_1].Info.Type,
                            InfoName = root.Template.TemplateData.TestElement[i_0].TestElement[i_1].Info.Name,
                            InfoParameter = (root.Template.TemplateData.TestElement[i_0].TestElement[i_1].Info.Parameter ?? ""),
                            Description = "",
                            Value = "",
                            Unit = "",
                            Min = "",
                            Max = "",
                            Passed = root.Record.ResultData.ResultItem[R_Lev0].ResultItem[R_Lev1].Status,
                        });

                        if (root.Record.ResultData.ResultItem[R_Lev0].ResultItem[R_Lev1].Measurement.Count > 0)
                        {
                            for (int Rm_Lev1 = 0; Rm_Lev1 < root.Record.ResultData.ResultItem[R_Lev0].ResultItem[R_Lev1].Measurement.Count; Rm_Lev1++)
                            {

                                List<Models.MTRFile.Value> Limit1 = new List<Models.MTRFile.Value>();
                                Limit1.Add(new Models.MTRFile.Value
                                {
                                    Text = "",
                                    Type = "High",
                                });
                                Limit1.Add(new Models.MTRFile.Value
                                {
                                    Text = "",
                                    Type = "Low",
                                });

                                if (root.Template.TemplateData.TestElement[i_0].TestElement[i_1].ExpectedResult.Standard.Limit.Count > 0)
                                {
                                    string[] aKeyResult_1 = (root.Record.ResultData.ResultItem[R_Lev0].ResultItem[R_Lev1].Measurement[Rm_Lev1].Key).Split(new string[] { "::" }, StringSplitOptions.None);
                                    string sKeyResult_1 = aKeyResult_1[aKeyResult_1.Length - 1];
                                    string[] aKeyTemplate_1 = new string[root.Template.TemplateData.TestElement[i_0].TestElement[i_1].ExpectedResult.Standard.Limit.Count];
                                    for (int aKT_1 = 0; aKT_1 < root.Template.TemplateData.TestElement[i_0].TestElement[i_1].ExpectedResult.Standard.Limit.Count; aKT_1++)
                                    {
                                        string[] StringKey_1 = (root.Template.TemplateData.TestElement[i_0].TestElement[i_1].ExpectedResult.Standard.Limit[aKT_1].Key).Split(new string[] { "::" }, StringSplitOptions.None);
                                        aKeyTemplate_1[aKT_1] = StringKey_1[StringKey_1.Length - 1];
                                    }

                                    int ikey_1 = Array.FindIndex(aKeyTemplate_1, x => x == sKeyResult_1);
                                    if (ikey_1 > -1)
                                    {
                                        for (int t_1 = 0; t_1 < root.Template.TemplateData.TestElement[i_0].TestElement[i_1].ExpectedResult.Standard.Limit[ikey_1].Value.Count; t_1++)
                                        {
                                            string sText = root.Template.TemplateData.TestElement[i_0].TestElement[i_1].ExpectedResult.Standard.Limit[ikey_1].Value[t_1].Text;
                                            string sType = root.Template.TemplateData.TestElement[i_0].TestElement[i_1].ExpectedResult.Standard.Limit[ikey_1].Value[t_1].Type;
                                            Limit1[Limit1.FindIndex(x => x.Type == sType)].Text = sText;
                                        }
                                    }
                                }


                                Prova.Misura.Add(new Models.MTRView.RowObject
                                {
                                    Level = "1.B",
                                    ResultID = root.Record.ResultData.ResultItem[R_Lev0].ResultItem[R_Lev1].ElementID.ToString(),
                                    PlugIn = root.Template.TemplateData.TestElement[i_0].TestElement[i_1].PlugInTE.Name,
                                    InfoType = root.Template.TemplateData.TestElement[i_0].TestElement[i_1].Info.Type,
                                    InfoName = root.Template.TemplateData.TestElement[i_0].TestElement[i_1].Info.Name,
                                    InfoParameter = (root.Template.TemplateData.TestElement[i_0].TestElement[i_1].Info.Parameter ?? ""),
                                    Description = root.Record.ResultData.ResultItem[R_Lev0].ResultItem[R_Lev1].Measurement[Rm_Lev1].Description,
                                    Value = root.Record.ResultData.ResultItem[R_Lev0].ResultItem[R_Lev1].Measurement[Rm_Lev1].Value,
                                    Unit = (root.Record.ResultData.ResultItem[R_Lev0].ResultItem[R_Lev1].Measurement[Rm_Lev1].Unit ?? ""),
                                    Min = "",
                                    Max = "",
                                    Passed = root.Record.ResultData.ResultItem[R_Lev0].ResultItem[R_Lev1].Status,
                                });
                            }
                        }

                        //LIVELLO 2
                        if (root.Record.ResultData.ResultItem[R_Lev0].ResultItem[R_Lev1].ResultItem.Count > 0)
                        {
                            for (int R_Lev2 = 0; R_Lev2 < root.Record.ResultData.ResultItem[R_Lev0].ResultItem[R_Lev1].ResultItem.Count; R_Lev2++)
                            {
                                int[] ResultArray_2 = new int[root.Record.ResultData.ResultItem[R_Lev0].ResultItem[R_Lev1].ResultItem.Count];
                                int[] TemplateArray_2 = new int[root.Template.TemplateData.TestElement[i_0].TestElement[i_1].TestElement.Count];
                                for (int RA_2 = 0; RA_2 < root.Record.ResultData.ResultItem[R_Lev0].ResultItem[R_Lev1].ResultItem.Count; RA_2++)
                                {
                                    ResultArray_2[RA_2] = root.Record.ResultData.ResultItem[R_Lev0].ResultItem[R_Lev1].ResultItem[RA_2].ElementID;
                                }
                                for (int TA_2 = 0; TA_2 < root.Template.TemplateData.TestElement[i_0].TestElement[i_1].TestElement.Count; TA_2++)
                                {
                                    TemplateArray_2[TA_2] = root.Template.TemplateData.TestElement[i_0].TestElement[i_1].TestElement[TA_2].ID;
                                }
                                int i_2 = Models.Tools.IndexList(ResultArray_2, TemplateArray_2, R_Lev2);

                                Prova.Misura.Add(new Models.MTRView.RowObject
                                {
                                    Level = "2.A",
                                    ResultID = root.Record.ResultData.ResultItem[R_Lev0].ResultItem[R_Lev1].ResultItem[R_Lev2].ElementID.ToString(),
                                    PlugIn = root.Template.TemplateData.TestElement[i_0].TestElement[i_1].TestElement[i_2].PlugInTE.Name,
                                    InfoType = root.Template.TemplateData.TestElement[i_0].TestElement[i_1].TestElement[i_2].Info.Type,
                                    InfoName = root.Template.TemplateData.TestElement[i_0].TestElement[i_1].TestElement[i_2].Info.Name,
                                    InfoParameter = (root.Template.TemplateData.TestElement[i_0].TestElement[i_1].TestElement[i_2].Info.Parameter ?? ""),
                                    Description = "",
                                    Value = "",
                                    Unit = "",
                                    Min = "",
                                    Max = "",
                                    Passed = root.Record.ResultData.ResultItem[R_Lev0].ResultItem[R_Lev1].ResultItem[R_Lev2].Status,
                                });

                                if (root.Record.ResultData.ResultItem[R_Lev0].ResultItem[R_Lev1].ResultItem[R_Lev2].Measurement.Count > 0)
                                {
                                    for (int Rm_Lev2 = 0; Rm_Lev2 < root.Record.ResultData.ResultItem[R_Lev0].ResultItem[R_Lev1].ResultItem[R_Lev2].Measurement.Count; Rm_Lev2++)
                                    {

                                        List<Models.MTRFile.Value> Limit2 = new List<Models.MTRFile.Value>();
                                        Limit2.Add(new Models.MTRFile.Value
                                        {
                                            Text = "",
                                            Type = "High",
                                        });
                                        Limit2.Add(new Models.MTRFile.Value
                                        {
                                            Text = "",
                                            Type = "Low",
                                        });

                                        if (root.Template.TemplateData.TestElement[i_0].TestElement[i_1].TestElement[i_2].ExpectedResult.Standard.Limit.Count > 0)
                                        {
                                            string[] aKeyResult_2 = (root.Record.ResultData.ResultItem[R_Lev0].ResultItem[R_Lev1].ResultItem[R_Lev2].Measurement[Rm_Lev2].Key).Split(new string[] { "::" }, StringSplitOptions.None);
                                            string sKeyResult_2 = aKeyResult_2[aKeyResult_2.Length - 1];
                                            string[] aKeyTemplate_2 = new string[root.Template.TemplateData.TestElement[i_0].TestElement[i_1].TestElement[i_2].ExpectedResult.Standard.Limit.Count];
                                            for (int aKT_2 = 0; aKT_2 < root.Template.TemplateData.TestElement[i_0].TestElement[i_1].TestElement[i_2].ExpectedResult.Standard.Limit.Count; aKT_2++)
                                            {
                                                string[] StringKey_2 = (root.Template.TemplateData.TestElement[i_0].TestElement[i_1].TestElement[i_2].ExpectedResult.Standard.Limit[aKT_2].Key).Split(new string[] { "::" }, StringSplitOptions.None);
                                                aKeyTemplate_2[aKT_2] = StringKey_2[StringKey_2.Length - 1];
                                            }

                                            int ikey_2 = Array.FindIndex(aKeyTemplate_2, x => x == sKeyResult_2);
                                            if (ikey_2 > -1)
                                            {
                                                for (int t_2 = 0; t_2 < root.Template.TemplateData.TestElement[i_0].TestElement[i_1].TestElement[i_2].ExpectedResult.Standard.Limit[ikey_2].Value.Count; t_2++)
                                                {
                                                    string sText = root.Template.TemplateData.TestElement[i_0].TestElement[i_1].TestElement[i_2].ExpectedResult.Standard.Limit[ikey_2].Value[t_2].Text;
                                                    string sType = root.Template.TemplateData.TestElement[i_0].TestElement[i_1].TestElement[i_2].ExpectedResult.Standard.Limit[ikey_2].Value[t_2].Type;
                                                    Limit2[Limit2.FindIndex(x => x.Type == sType)].Text = sText;

                                                }
                                            }
                                        }

                                        Prova.Misura.Add(new Models.MTRView.RowObject
                                        {
                                            Level = "2.B",
                                            ResultID = root.Record.ResultData.ResultItem[R_Lev0].ResultItem[R_Lev1].ResultItem[R_Lev2].ElementID.ToString(),
                                            PlugIn = root.Template.TemplateData.TestElement[i_0].TestElement[i_1].TestElement[i_2].PlugInTE.Name,
                                            InfoType = root.Template.TemplateData.TestElement[i_0].TestElement[i_1].TestElement[i_2].Info.Type,
                                            InfoName = root.Template.TemplateData.TestElement[i_0].TestElement[i_1].TestElement[i_2].Info.Name,
                                            InfoParameter = (root.Template.TemplateData.TestElement[i_0].TestElement[i_1].TestElement[i_2].Info.Parameter ?? ""),
                                            Description = root.Record.ResultData.ResultItem[R_Lev0].ResultItem[R_Lev1].ResultItem[R_Lev2].Measurement[Rm_Lev2].Description,
                                            Value = root.Record.ResultData.ResultItem[R_Lev0].ResultItem[R_Lev1].ResultItem[R_Lev2].Measurement[Rm_Lev2].Value,
                                            Unit = (root.Record.ResultData.ResultItem[R_Lev0].ResultItem[R_Lev1].ResultItem[R_Lev2].Measurement[Rm_Lev2].Unit ?? ""),
                                            Min = (Limit2[Limit2.FindIndex(x => x.Type == "Low")].Text ?? ""),
                                            Max = (Limit2[Limit2.FindIndex(x => x.Type == "High")].Text ?? ""),
                                            Passed = root.Record.ResultData.ResultItem[R_Lev0].ResultItem[R_Lev1].ResultItem[R_Lev2].Status,
                                        });
                                    }
                                }

                                // LIVELLO 3
                                if (root.Record.ResultData.ResultItem[R_Lev0].ResultItem[R_Lev1].ResultItem[R_Lev2].ResultItem.Count > 0)
                                {
                                    for (int R_Lev3 = 0; R_Lev3 < root.Record.ResultData.ResultItem[R_Lev0].ResultItem[R_Lev1].ResultItem[R_Lev2].ResultItem.Count; R_Lev3++)
                                    {
                                        #region Corpo 3
                                        int[] ResultArray_3 = new int[root.Record.ResultData.ResultItem[R_Lev0].ResultItem[R_Lev1].ResultItem[R_Lev2].ResultItem.Count];
                                        int[] TemplateArray_3 = new int[root.Template.TemplateData.TestElement[i_0].TestElement[i_1].TestElement[i_2].TestElement.Count];
                                        for (int RA_3 = 0; RA_3 < root.Record.ResultData.ResultItem[R_Lev0].ResultItem[R_Lev1].ResultItem[R_Lev2].ResultItem.Count; RA_3++)
                                        {
                                            ResultArray_3[RA_3] = root.Record.ResultData.ResultItem[R_Lev0].ResultItem[R_Lev1].ResultItem[R_Lev2].ResultItem[RA_3].ElementID;
                                        }
                                        for (int TA_3 = 0; TA_3 < root.Template.TemplateData.TestElement[i_0].TestElement[i_1].TestElement[i_2].TestElement.Count; TA_3++)
                                        {
                                            TemplateArray_3[TA_3] = root.Template.TemplateData.TestElement[i_0].TestElement[i_1].TestElement[i_2].TestElement[TA_3].ID;
                                        }
                                        int i_3 = Models.Tools.IndexList(ResultArray_3, TemplateArray_3, R_Lev3);

                                        Prova.Misura.Add(new Models.MTRView.RowObject
                                        {
                                            Level = "3.A",
                                            ResultID = root.Record.ResultData.ResultItem[R_Lev0].ResultItem[R_Lev1].ResultItem[R_Lev2].ResultItem[R_Lev3].ElementID.ToString(),
                                            PlugIn = root.Template.TemplateData.TestElement[i_0].TestElement[i_1].TestElement[i_2].TestElement[i_3].PlugInTE.Name,
                                            InfoType = root.Template.TemplateData.TestElement[i_0].TestElement[i_1].TestElement[i_2].TestElement[i_3].Info.Type,
                                            InfoName = root.Template.TemplateData.TestElement[i_0].TestElement[i_1].TestElement[i_2].TestElement[i_3].Info.Name,
                                            InfoParameter = (root.Template.TemplateData.TestElement[i_0].TestElement[i_1].TestElement[i_2].TestElement[i_3].Info.Parameter ?? ""),
                                            Description = "",
                                            Value = "",
                                            Unit = "",
                                            Min = "",
                                            Max = "",
                                            Passed = root.Record.ResultData.ResultItem[R_Lev0].ResultItem[R_Lev1].ResultItem[R_Lev2].ResultItem[R_Lev3].Status,
                                        });

                                        if (root.Record.ResultData.ResultItem[R_Lev0].ResultItem[R_Lev1].ResultItem[R_Lev2].ResultItem[R_Lev3].Measurement.Count > 0)
                                        {
                                            for (int Rm_Lev3 = 0; Rm_Lev3 < root.Record.ResultData.ResultItem[R_Lev0].ResultItem[R_Lev1].ResultItem[R_Lev2].ResultItem[R_Lev3].Measurement.Count; Rm_Lev3++)
                                            {
                                                List<Models.MTRFile.Value> Limit3 = new List<Models.MTRFile.Value>();
                                                Limit3.Add(new Models.MTRFile.Value
                                                {
                                                    Text = "",
                                                    Type = "High",
                                                });
                                                Limit3.Add(new Models.MTRFile.Value
                                                {
                                                    Text = "",
                                                    Type = "Low",
                                                });

                                                if (root.Template.TemplateData.TestElement[i_0].TestElement[i_1].TestElement[i_2].TestElement[i_3].ExpectedResult.Standard.Limit.Count > 0)
                                                {
                                                    string[] aKeyResult_3 = (root.Record.ResultData.ResultItem[R_Lev0].ResultItem[R_Lev1].ResultItem[R_Lev2].ResultItem[R_Lev3].Measurement[Rm_Lev3].Key).Split(new string[] { "::" }, StringSplitOptions.None);
                                                    string sKeyResult_3 = aKeyResult_3[aKeyResult_3.Length - 1];
                                                    string[] aKeyTemplate_3 = new string[root.Template.TemplateData.TestElement[i_0].TestElement[i_1].TestElement[i_2].TestElement[i_3].ExpectedResult.Standard.Limit.Count];
                                                    for (int aKT_3 = 0; aKT_3 < root.Template.TemplateData.TestElement[i_0].TestElement[i_1].TestElement[i_2].TestElement[i_3].ExpectedResult.Standard.Limit.Count; aKT_3++)
                                                    {
                                                        string[] StringKey_3 = (root.Template.TemplateData.TestElement[i_0].TestElement[i_1].TestElement[i_2].TestElement[i_3].ExpectedResult.Standard.Limit[aKT_3].Key).Split(new string[] { "::" }, StringSplitOptions.None);
                                                        aKeyTemplate_3[aKT_3] = StringKey_3[StringKey_3.Length - 1];
                                                    }

                                                    int ikey_3 = Array.FindIndex(aKeyTemplate_3, x => x == sKeyResult_3);
                                                    if (ikey_3 > -1)
                                                    {
                                                        for (int t_2 = 0; t_2 < root.Template.TemplateData.TestElement[i_0].TestElement[i_1].TestElement[i_2].TestElement[i_3].ExpectedResult.Standard.Limit[ikey_3].Value.Count; t_2++)
                                                        {
                                                            string sText = root.Template.TemplateData.TestElement[i_0].TestElement[i_1].TestElement[i_2].TestElement[i_3].ExpectedResult.Standard.Limit[ikey_3].Value[t_2].Text;
                                                            string sType = root.Template.TemplateData.TestElement[i_0].TestElement[i_1].TestElement[i_2].TestElement[i_3].ExpectedResult.Standard.Limit[ikey_3].Value[t_2].Type;
                                                            Limit3[Limit3.FindIndex(x => x.Type == sType)].Text = sText;

                                                        }
                                                    }
                                                }

                                                Prova.Misura.Add(new Models.MTRView.RowObject
                                                {
                                                    Level = "3.B",
                                                    ResultID = root.Record.ResultData.ResultItem[R_Lev0].ResultItem[R_Lev1].ResultItem[R_Lev2].ResultItem[R_Lev3].ElementID.ToString(),
                                                    PlugIn = root.Template.TemplateData.TestElement[i_0].TestElement[i_1].TestElement[i_2].TestElement[i_3].PlugInTE.Name,
                                                    InfoType = root.Template.TemplateData.TestElement[i_0].TestElement[i_1].TestElement[i_2].TestElement[i_3].Info.Type,
                                                    InfoName = root.Template.TemplateData.TestElement[i_0].TestElement[i_1].TestElement[i_2].TestElement[i_3].Info.Name,
                                                    InfoParameter = root.Template.TemplateData.TestElement[i_0].TestElement[i_1].TestElement[i_2].TestElement[i_3].Info.Parameter ?? "",
                                                    Description = root.Record.ResultData.ResultItem[R_Lev0].ResultItem[R_Lev1].ResultItem[R_Lev2].ResultItem[R_Lev3].Measurement[Rm_Lev3].Description,
                                                    Value = root.Record.ResultData.ResultItem[R_Lev0].ResultItem[R_Lev1].ResultItem[R_Lev2].ResultItem[R_Lev3].Measurement[Rm_Lev3].Value,
                                                    Unit = root.Record.ResultData.ResultItem[R_Lev0].ResultItem[R_Lev1].ResultItem[R_Lev2].ResultItem[R_Lev3].Measurement[Rm_Lev3].Unit ?? "",
                                                    Min = (Limit3[Limit3.FindIndex(x => x.Type == "Low")].Text ?? ""),
                                                    Max = (Limit3[Limit3.FindIndex(x => x.Type == "High")].Text ?? ""),
                                                    Passed = root.Record.ResultData.ResultItem[R_Lev0].ResultItem[R_Lev1].ResultItem[R_Lev2].ResultItem[R_Lev3].Status,
                                                });
                                            }
                                        }
                                        #endregion

                                        //LIVELLO 4
                                        #region Livello 4
                                        if (root.Record.ResultData.ResultItem[R_Lev0].ResultItem[R_Lev1].ResultItem[R_Lev2].ResultItem[R_Lev3].ResultItem.Count > 0)
                                        {
                                            for (int R_Lev4 = 0; R_Lev4 < root.Record.ResultData.ResultItem[R_Lev0].ResultItem[R_Lev1].ResultItem[R_Lev2].ResultItem[R_Lev3].ResultItem.Count; R_Lev4++)
                                            {
                                                #region Corpo 4
                                                int[] ResultArray_4 = new int[root.Record.ResultData.ResultItem[R_Lev0].ResultItem[R_Lev1].ResultItem[R_Lev2].ResultItem[R_Lev3].ResultItem.Count];
                                                int[] TemplateArray_4 = new int[root.Template.TemplateData.TestElement[i_0].TestElement[i_1].TestElement[i_2].TestElement[i_3].TestElement.Count];
                                                for (int RA_4 = 0; RA_4 < root.Record.ResultData.ResultItem[R_Lev0].ResultItem[R_Lev1].ResultItem[R_Lev2].ResultItem[R_Lev3].ResultItem.Count; RA_4++)
                                                {
                                                    ResultArray_4[RA_4] = root.Record.ResultData.ResultItem[R_Lev0].ResultItem[R_Lev1].ResultItem[R_Lev2].ResultItem[R_Lev3].ResultItem[RA_4].ElementID;
                                                }
                                                for (int TA_4 = 0; TA_4 < root.Template.TemplateData.TestElement[i_0].TestElement[i_1].TestElement[i_2].TestElement[i_3].TestElement.Count; TA_4++)
                                                {
                                                    TemplateArray_4[TA_4] = root.Template.TemplateData.TestElement[i_0].TestElement[i_1].TestElement[i_2].TestElement[i_3].TestElement[TA_4].ID;
                                                }
                                                int i_4 = Models.Tools.IndexList(ResultArray_4, TemplateArray_4, R_Lev4);

                                                Prova.Misura.Add(new Models.MTRView.RowObject
                                                {
                                                    Level = "4.A",
                                                    ResultID = root.Record.ResultData.ResultItem[R_Lev0].ResultItem[R_Lev1].ResultItem[R_Lev2].ResultItem[R_Lev3].ResultItem[R_Lev4].ElementID.ToString(),
                                                    PlugIn = root.Template.TemplateData.TestElement[i_0].TestElement[i_1].TestElement[i_2].TestElement[i_3].TestElement[i_4].PlugInTE.Name,
                                                    InfoType = root.Template.TemplateData.TestElement[i_0].TestElement[i_1].TestElement[i_2].TestElement[i_3].TestElement[i_4].Info.Type,
                                                    InfoName = root.Template.TemplateData.TestElement[i_0].TestElement[i_1].TestElement[i_2].TestElement[i_3].TestElement[i_4].Info.Name,
                                                    InfoParameter = root.Template.TemplateData.TestElement[i_0].TestElement[i_1].TestElement[i_2].TestElement[i_3].TestElement[i_4].Info.Parameter ?? "",
                                                    Description = "",
                                                    Value = "",
                                                    Unit = "",
                                                    Min = "",
                                                    Max = "",
                                                    Passed = root.Record.ResultData.ResultItem[R_Lev0].ResultItem[R_Lev1].ResultItem[R_Lev2].ResultItem[R_Lev3].ResultItem[R_Lev4].Status,
                                                });

                                                if (root.Record.ResultData.ResultItem[R_Lev0].ResultItem[R_Lev1].ResultItem[R_Lev2].ResultItem[R_Lev3].ResultItem[R_Lev4].Measurement.Count > 0)
                                                {
                                                    for (int Rm_Lev4 = 0; Rm_Lev4 < root.Record.ResultData.ResultItem[R_Lev0].ResultItem[R_Lev1].ResultItem[R_Lev2].ResultItem[R_Lev3].ResultItem[R_Lev4].Measurement.Count; Rm_Lev4++)
                                                    {
                                                        List<Models.MTRFile.Value> Limit4 = new List<Models.MTRFile.Value>();
                                                        Limit4.Add(new Models.MTRFile.Value
                                                        {
                                                            Text = "",
                                                            Type = "High",
                                                        });
                                                        Limit4.Add(new Models.MTRFile.Value
                                                        {
                                                            Text = "",
                                                            Type = "Low",
                                                        });

                                                        if (root.Template.TemplateData.TestElement[i_0].TestElement[i_1].TestElement[i_2].TestElement[i_3].TestElement[i_4].ExpectedResult.Standard.Limit.Count > 0)
                                                        {
                                                            string[] aKeyResult_4 = (root.Record.ResultData.ResultItem[R_Lev0].ResultItem[R_Lev1].ResultItem[R_Lev2].ResultItem[R_Lev3].ResultItem[R_Lev4].Measurement[Rm_Lev4].Key).Split(new string[] { "::" }, StringSplitOptions.None);
                                                            string sKeyResult_4 = aKeyResult_4[aKeyResult_4.Length - 1];
                                                            string[] aKeyTemplate_4 = new string[root.Template.TemplateData.TestElement[i_0].TestElement[i_1].TestElement[i_2].TestElement[i_3].TestElement[i_4].ExpectedResult.Standard.Limit.Count];
                                                            for (int aKT_4 = 0; aKT_4 < root.Template.TemplateData.TestElement[i_0].TestElement[i_1].TestElement[i_2].TestElement[i_3].TestElement[i_4].ExpectedResult.Standard.Limit.Count; aKT_4++)
                                                            {
                                                                string[] StringKey_4 = (root.Template.TemplateData.TestElement[i_0].TestElement[i_1].TestElement[i_2].TestElement[i_3].TestElement[i_4].ExpectedResult.Standard.Limit[aKT_4].Key).Split(new string[] { "::" }, StringSplitOptions.None);
                                                                aKeyTemplate_4[aKT_4] = StringKey_4[StringKey_4.Length - 1];
                                                            }

                                                            int ikey_4 = Array.FindIndex(aKeyTemplate_4, x => x == sKeyResult_4);
                                                            if (ikey_4 > -1)
                                                            {
                                                                for (int t_2 = 0; t_2 < root.Template.TemplateData.TestElement[i_0].TestElement[i_1].TestElement[i_2].TestElement[i_3].TestElement[i_4].ExpectedResult.Standard.Limit[ikey_4].Value.Count; t_2++)
                                                                {
                                                                    string sText = root.Template.TemplateData.TestElement[i_0].TestElement[i_1].TestElement[i_2].TestElement[i_3].TestElement[i_4].ExpectedResult.Standard.Limit[ikey_4].Value[t_2].Text;
                                                                    string sType = root.Template.TemplateData.TestElement[i_0].TestElement[i_1].TestElement[i_2].TestElement[i_3].TestElement[i_4].ExpectedResult.Standard.Limit[ikey_4].Value[t_2].Type;
                                                                    Limit4[Limit4.FindIndex(x => x.Type == sType)].Text = sText;

                                                                }
                                                            }
                                                        }

                                                        Prova.Misura.Add(new Models.MTRView.RowObject
                                                        {
                                                            Level = "4.B",
                                                            ResultID = root.Record.ResultData.ResultItem[R_Lev0].ResultItem[R_Lev1].ResultItem[R_Lev2].ResultItem[R_Lev3].ResultItem[R_Lev4].ElementID.ToString(),
                                                            PlugIn = root.Template.TemplateData.TestElement[i_0].TestElement[i_1].TestElement[i_2].TestElement[i_3].TestElement[i_4].PlugInTE.Name,
                                                            InfoType = root.Template.TemplateData.TestElement[i_0].TestElement[i_1].TestElement[i_2].TestElement[i_3].TestElement[i_4].Info.Type,
                                                            InfoName = root.Template.TemplateData.TestElement[i_0].TestElement[i_1].TestElement[i_2].TestElement[i_3].TestElement[i_4].Info.Name,
                                                            InfoParameter = root.Template.TemplateData.TestElement[i_0].TestElement[i_1].TestElement[i_2].TestElement[i_3].TestElement[i_4].Info.Parameter ?? "",
                                                            Description = root.Record.ResultData.ResultItem[R_Lev0].ResultItem[R_Lev1].ResultItem[R_Lev2].ResultItem[R_Lev3].ResultItem[R_Lev4].Measurement[Rm_Lev4].Description,
                                                            Value = root.Record.ResultData.ResultItem[R_Lev0].ResultItem[R_Lev1].ResultItem[R_Lev2].ResultItem[R_Lev3].ResultItem[R_Lev4].Measurement[Rm_Lev4].Value,
                                                            Unit = root.Record.ResultData.ResultItem[R_Lev0].ResultItem[R_Lev1].ResultItem[R_Lev2].ResultItem[R_Lev3].ResultItem[R_Lev4].Measurement[Rm_Lev4].Unit ?? "",
                                                            Min = (Limit4[Limit4.FindIndex(x => x.Type == "Low")].Text ?? ""),
                                                            Max = (Limit4[Limit4.FindIndex(x => x.Type == "High")].Text ?? ""),
                                                            Passed = root.Record.ResultData.ResultItem[R_Lev0].ResultItem[R_Lev1].ResultItem[R_Lev2].ResultItem[R_Lev3].ResultItem[R_Lev4].Status,
                                                        });
                                                    }
                                                }
                                                #endregion
                                            }
                                        }
                                        #endregion
                                    }
                                }
                            }
                        }
                    }
                }
            }
            return JsonConvert.SerializeObject(Prova);
        }

        [HttpPost]
        public string MTRUpload()
        {
            string UserFolder = Models.GlobalVariable.UserFolder;
            string Upload = Models.MTRModel.Upload(UserFolder);
            string path = Server.MapPath(Upload);
            string fName;

            Models.Directory.Upload UploadFile = new Models.Directory.Upload();


            foreach (string filename in Request.Files)
            {
                string prova = filename;
                HttpPostedFileBase file = Request.Files[filename];
                fName = file.FileName;
                if (fName != null)
                {
                    if (Models.Tools.CheckfileName(fName))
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
                else
                {
                    UploadFile.Error++;
                }
            }

            return JsonConvert.SerializeObject(UploadFile);

        }

        [HttpPost]
        public string MTRProcess(int customer, string fileName, string folder, string TypeOfControl)
        {
            string UserFolder = Models.GlobalVariable.UserFolder;
            string Root = Models.MTRModel.Root(UserFolder);
            string Upload = Models.MTRModel.Upload(UserFolder);
            string Errore = Models.MTRModel.Errore(UserFolder);
            string Processati = Models.MTRModel.Processati(UserFolder);
            string NoInventario = Models.MTRModel.NoInventario(UserFolder);

            List<Models.PrivateSettings.Form> Impostazioni = Models.PrivateSettings.QuerySettingForm("MTR");
            var StoreProcedure = Impostazioni[0].StoreProcedure;

            string pathOrigin = Server.MapPath(Root + folder + "/");

            string pathNoInventory = Server.MapPath(NoInventario);
            string pathErrore = Server.MapPath(Errore);
            string pathProcessati = Server.MapPath(Processati);

            string sFileName = Path.GetFileNameWithoutExtension(fileName);

            char[] splitchar = { '-', '_', '.' };
            string[] Group = sFileName.Split(splitchar);
            string Inventario = Group[0];                       // Numero di Inventario

            XmlDocument MTRDocument = new XmlDocument();

            MTRDocument.Load(pathOrigin + fileName);
            foreach (XmlNode node in MTRDocument)
            {
                if (node.NodeType == XmlNodeType.XmlDeclaration)
                {
                    MTRDocument.RemoveChild(node);
                }
            }

            string connString = Models.DBAction.SqlDataAccess.GetConnectionString("Clingo");
            int output;

            SqlConnection conn = new SqlConnection(connString);
            SqlCommand cmd = new SqlCommand(StoreProcedure, conn);
            cmd.CommandType = CommandType.StoredProcedure;
            string jsonfile = MTRVisualizza(fileName, folder);
            cmd.Parameters.Add(new SqlParameter("@jsonfile", Convert.ToString(jsonfile)));
            cmd.Parameters.Add(new SqlParameter("@Inventario", Convert.ToString(Inventario)));
            cmd.Parameters.Add(new SqlParameter("@customer", Convert.ToString(customer)));
            cmd.Parameters.Add(new SqlParameter("@TypeOfControl", Convert.ToString(TypeOfControl)));
            cmd.Parameters.Add(new SqlParameter("@DocumentXML", MTRDocument.InnerXml));
            SqlParameter Result = new SqlParameter("@Result", SqlDbType.Int);
            Result.Direction = ParameterDirection.Output;
            cmd.Parameters.Add(Result);
            conn.Open();
            cmd.ExecuteNonQuery();
            output = Convert.ToInt32(cmd.Parameters["@Result"].Value.ToString());
            conn.Close();
            conn.Dispose();

            Models.Directory.Upload UploadFile = new Models.Directory.Upload();

            switch (output)
            {
                case 0: //PROCESSATO
                    System.IO.File.Move(pathOrigin + fileName, pathProcessati + fileName);
                    Models.DBAction.HostProcessor.InsertLog(DateTime.Now, UserFolder, Models.Tools.GetIPAddress(), "PROCESS", fileName, "(0) - File processato sul db");
                    UploadFile.Success++;
                    break;
                case 1: //ERRORE GENERICO
                    System.IO.File.Move(pathOrigin + fileName, pathErrore + fileName);
                    Models.DBAction.HostProcessor.InsertLog(DateTime.Now, UserFolder, Models.Tools.GetIPAddress(), "PROCESS", fileName, "(1) - File non processato, Errore Gerico");
                    UploadFile.Error++;
                    break;
                case 2: //NO INVENTARIO
                    System.IO.File.Move(pathOrigin + fileName, pathNoInventory + fileName);
                    Models.DBAction.HostProcessor.InsertLog(DateTime.Now, UserFolder, Models.Tools.GetIPAddress(), "PROCESS", fileName, "(2) - File non processato, Nessun Inventario");
                    UploadFile.Warning++;
                    break;
                case 3: //ISPEZIONE GIA' INSERITA
                    string NewFileName = Path.GetFileNameWithoutExtension(fileName) + "_" + (DateTime.Now).ToString().Replace("/", "").Replace(" ", "").Replace(":", "") + ".mtr";
                    System.IO.File.Move(pathOrigin + fileName, pathProcessati + NewFileName);
                    Models.DBAction.HostProcessor.InsertLog(DateTime.Now, UserFolder, Models.Tools.GetIPAddress(), "PROCESS", fileName, "(3) - File non processato, Ispezione già inserita");
                    UploadFile.Warning++;
                    break;
                default: //ERRORE ESTERNO
                    System.IO.File.Move(pathOrigin + fileName, pathErrore + fileName);
                    Models.DBAction.HostProcessor.InsertLog(DateTime.Now, UserFolder, Models.Tools.GetIPAddress(), "PROCESS", fileName, "(*) - Errore geniro del Controller MVC");
                    UploadFile.Error++;
                    break;
            }

            return JsonConvert.SerializeObject(UploadFile);
        }

        [HttpPost]
        public string MTRProcessAll(int customer, string TypeOfControl)
        {
            string UserFolder = Models.GlobalVariable.UserFolder;
            string Upload = Server.MapPath(Models.MTRModel.Upload(UserFolder));
            List<string> ListaUpload = new List<string>(Directory.GetFiles(Upload).Select(Path.GetFileName));
            Models.Directory.Upload UploadsFile = new Models.Directory.Upload();

            foreach (string fileName in ListaUpload)
            {
                string resultProcess = MTRProcess(customer, fileName, "Upload", TypeOfControl);
                var Details = JsonConvert.DeserializeObject<Models.Directory.Upload>(resultProcess);
                UploadsFile.Success = UploadsFile.Success + Details.Success;
                UploadsFile.Error = UploadsFile.Error + Details.Error;
                UploadsFile.Warning = UploadsFile.Warning + Details.Warning;
            }

            return JsonConvert.SerializeObject(UploadsFile);
        }

        [HttpPost]
        public string MTRRename(string OldFile, string NewFile)
        {
            string UserFolder = Models.GlobalVariable.UserFolder;

            Models.Directory.Upload Rename = new Models.Directory.Upload();
            string Hostname = Models.GlobalVariable.UserFolder;
            string pathNoInventory = Server.MapPath(Models.MTRModel.NoInventario(UserFolder));
            try
            {
                System.IO.File.Move(pathNoInventory + OldFile + ".mtr", pathNoInventory + NewFile + ".mtr");
                Models.DBAction.HostProcessor.InsertLog(DateTime.Now, Hostname, Models.Tools.GetIPAddress(), "RENAME", OldFile, "OldFile");
                Models.DBAction.HostProcessor.InsertLog(DateTime.Now, Hostname, Models.Tools.GetIPAddress(), "RENAME", NewFile, "NewFile");
                Rename.Success++;
            }
            catch
            {
                Models.DBAction.HostProcessor.InsertLog(DateTime.Now, Hostname, Models.Tools.GetIPAddress(), "RENAME", OldFile, "Error - OldFile");
                Rename.Error++;
            }
            return JsonConvert.SerializeObject(Rename);
        }
    }
}