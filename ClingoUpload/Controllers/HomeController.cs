using System;
using System.Collections.Generic;
using System.IO;
using System.Web.Mvc;

namespace ClingoUpload.Controllers
{
    public class HomeController : Controller
    {
        // GET: Home
        public ActionResult Index()
        {
            string UserFolder = Models.GlobalVariable.UserFolder;
            Models.DBAction.HostProcessor.InsertLog(DateTime.Now, UserFolder, Models.Tools.GetIPAddress(), "LOGIN", null, "Login");

            if (!Directory.Exists(Server.MapPath("~/File/" + UserFolder)))
            {
                Directory.CreateDirectory(Server.MapPath("~/File/" + UserFolder));
                Models.DBAction.HostProcessor.InsertLog(DateTime.Now, UserFolder, Models.Tools.GetIPAddress(), "CREATE", null, "Creazione Cartella Utente");
            }

            return View();
        }
    }
}