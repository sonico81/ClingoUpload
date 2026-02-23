using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web.Mvc;

namespace ClingoUpload.Controllers
{
    public class PrivateController : Controller
    {           
        // GET: Private
        public ActionResult Index()
        {
            return View();
        }

        public ActionResult Setting(string Page)
        {
            return View("~/Views/Private/" + Page + ".cshtml");
        }

        public JsonResult UserLista()
        {
            try
            {
                var root = new Models.Directory.UserFolder()
                {
                    id = 0,
                    text = "Utenti",
                    state = new Models.Directory.State(true, false, false)
                };

                var usersList = new List<Models.Directory.UserFolder>();

                string rootPath = Server.MapPath("~/File/");
                if (!Directory.Exists(rootPath))
                {
                    root.children = usersList;
                    return Json(root, JsonRequestBehavior.AllowGet);
                }

                DirectoryInfo rootDir = new DirectoryInfo(rootPath);
                DirectoryInfo[] users = rootDir.GetDirectories();

                int t = 1;

                for (int i = 0; i < users.Length; i++)
                {
                    var node = Models.Directory.UserFolder.NewNode(t, users[i].Name);
                    node.state = new Models.Directory.State(false, false, false);

                    t++;

                    string applicationRootPath = Path.Combine(rootPath, users[i].Name);
                    if (!Directory.Exists(applicationRootPath))
                    {
                        usersList.Add(node);
                        continue;
                    }

                    DirectoryInfo applicationRoot = new DirectoryInfo(applicationRootPath);
                    DirectoryInfo[] applications = applicationRoot.GetDirectories();

                    for (int l = 0; l < applications.Length; l++)
                    {
                        var subnode = Models.Directory.UserFolder.NewNode(t, applications[l].Name);
                        subnode.state = new Models.Directory.State(true, false, false);

                        t++;

                        string folderTypePath = Path.Combine(applicationRootPath, applications[l].Name);
                        if (!Directory.Exists(folderTypePath))
                        {
                            node.children.Add(subnode);
                            continue;
                        }

                        DirectoryInfo folderType = new DirectoryInfo(folderTypePath);
                        DirectoryInfo[] applicationFolders = folderType.GetDirectories();

                        for (int k = 0; k < applicationFolders.Length; k++)
                        {
                            subnode.children.Add(Models.Directory.UserFolder.NewNode(t, applicationFolders[k].Name));
                            t++;
                        }
                        node.children.Add(subnode);
                    }
                    usersList.Add(node);
                }

                root.children = usersList;
                return Json(root, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                // Ritornare un oggetto minimo di errore per il client
                return Json(new { error = "Errore nella lettura delle cartelle utenti.", detail = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        public JsonResult TableLista()
        {
            try
            {
                var table = Models.PrivateSettings.QuerySettingTable();
                return Json(table, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { error = "Errore QuerySettingTable", detail = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        public JsonResult Tables(string Table)
        {
            try
            {
                var field = Models.DBAction.HostProcessor.QueryField(Table, true);
                return Json(field, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { error = "Errore QueryField", detail = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        public JsonResult FormLista()
        {
            try
            {
                var form = Models.PrivateSettings.QuerySettingForm();
                return Json(form, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { error = "Errore QuerySettingForm", detail = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        public JsonResult Forms(string View)
        {
            try
            {
                var field = Models.PrivateSettings.QuerySettingForm(View);
                return Json(field, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { error = "Errore QuerySettingForm(View)", detail = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        public JsonResult Levels()
        {
            try
            {
                var forms = Models.PrivateSettings.QueryLevelForm();
                return Json(forms, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { error = "Errore QueryLevelForm", detail = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpPost]
        public JsonResult UpdateField(string Table, Models.PrivateSettings.Fields Data)
        {
            try
            {
                int result = Models.PrivateSettings.QueryUpdateField(Table, Data);
                Models.Directory.Upload update = new Models.Directory.Upload();

                if (result == 1)
                {
                    update.Success++;
                }
                else
                {
                    update.Error++;
                }
                return Json(update);
            }
            catch (Exception ex)
            {
                return Json(new { error = "Errore UpdateField", detail = ex.Message });
            }
        }

        [HttpPost]
        public JsonResult UpdateLevel(Models.PrivateSettings.LevelForm Data)
        {
            try
            {
                int result = Models.PrivateSettings.QueryUpdateLevel(Data);
                Models.Directory.Upload update = new Models.Directory.Upload();

                if (result == 1)
                {
                    update.Success++;
                }
                else
                {
                    update.Error++;
                }
                return Json(update);
            }
            catch (Exception ex)
            {
                return Json(new { error = "Errore UpdateLevel", detail = ex.Message });
            }
        }

        [HttpPost]
        public JsonResult UpdateForm(Models.PrivateSettings.Form Data)
        {
            try
            {
                int result = Models.PrivateSettings.QueryUpdateForm(Data);
                Models.Directory.Upload update = new Models.Directory.Upload();

                if (result == 1)
                {
                    update.Success++;
                }
                else
                {
                    update.Error++;
                }
                return Json(update);
            }
            catch (Exception ex)
            {
                return Json(new { error = "Errore UpdateForm", detail = ex.Message });
            }
        }
    }
}