using System.Collections.Generic;
using System.Web.Mvc;

namespace ClingoUpload.Controllers
{
    public class LoginController : Controller
    {
        // GET: Login
        public ActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public ActionResult Autorizzato(Models.User UtenteModel)
        {
            string UserName = Request.Form["cus_Username"];
            string Password = Request.Form["cus_Password"];
            var Utente = Models.DBAction.HostProcessor.QueryUser(UserName, Password);

            if (Utente.Count == 0)
            {
                UtenteModel.LoginErrorMessage = "Utente non trovato";
                return View("Index", UtenteModel);

            }
            else
            {
                Session["cus_ID"] = Utente[0].cus_ID;
                Session["Level"] = Utente[0].cus_Level.ToString();
                Session["CompleteName"] = Utente[0].CompleteName;
                Models.GlobalVariable.UserFolder = Utente[0].CompleteName;
                Models.GlobalVariable.UserID = Utente[0].cus_ID;
                Models.GlobalVariable.UserLevel = Models.DBAction.HostProcessor.QueryUserLevelForm(Utente[0].cus_Level.ToString());
                return RedirectToAction("Index", "Home");
            }
        }

        public ActionResult LogOut()
        {
            Session.Abandon();
            return RedirectToAction("Index", "Login");
        }
    }
}