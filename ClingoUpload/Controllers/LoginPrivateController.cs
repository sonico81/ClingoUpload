using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace ClingoUpload.Controllers
{
    public class LoginPrivateController : Controller
    {
        // GET: LoginPrivate
        public ActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public ActionResult Autorizzato(Models.UserPrivate UtentePrivato)
        {
            string UserName = Request.Form["Username"];
            string Password = Request.Form["Password"];
            var UtenteP = Models.PrivateSettings.QueryUserPrivate(UserName, Password);

            if (UtenteP.Count == 0)
            {
                UtentePrivato.LoginErrorMessage = "Utente non trovato";
                return View("Index", UtentePrivato);

            }
            else
            {
                Session["ID"] = UtenteP[0].ID;
                return RedirectToAction("Index", "Private");
            }
        }

        public ActionResult LogOut()
        {
            Session.Abandon();
            return RedirectToAction("Index", "Private");
        }
    }
}