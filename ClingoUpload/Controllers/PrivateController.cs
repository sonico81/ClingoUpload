using Newtonsoft.Json;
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

        public string UserLista()
        {
            var root = new Models.Directory.UserFolder()
            {
                id = 0,
                text = "Utenti",
                state = new Models.Directory.State(true, false, false)
            };

            //Create a User folder 
            DirectoryInfo Root = new DirectoryInfo(Server.MapPath("~/File/"));
            DirectoryInfo[] Users = Root.GetDirectories();
            var User = new List<Models.Directory.UserFolder>();

            int t = 1;

            for (int i = 0; i < Users.Count(); i++)
            {
                var node = Models.Directory.UserFolder.NewNode(t, Users[i].Name);
                node.state = new Models.Directory.State(false, false, false);

                int h = t;
                t++;

                DirectoryInfo ApplicationRoot = new DirectoryInfo(Server.MapPath("~/File/" + Users[i].Name));
                DirectoryInfo[] Application = ApplicationRoot.GetDirectories();

                for (int l = 0; l < Application.Count(); l++)
                {
                    var subnode = Models.Directory.UserFolder.NewNode(t, Application[l].Name);
                    subnode.state = new Models.Directory.State(true, false, false);

                    int g = t;
                    t++;

                    DirectoryInfo FolderType = new DirectoryInfo(Server.MapPath("~/File/" + Users[i].Name + "/" + Application[l].Name));
                    DirectoryInfo[] ApplicationFolder = FolderType.GetDirectories();

                    for (int k = 0; k < ApplicationFolder.Count(); k++)
                    {
                        //subNode.children.Add(JsTree3Node.NewNode(Convert.ToString(k)));
                        subnode.children.Add(Models.Directory.UserFolder.NewNode(t, ApplicationFolder[k].Name));
                        t++;
                    }
                    node.children.Add(subnode);
                }
                User.Add(node);
            }
            root.children = User;

            return JsonConvert.SerializeObject(root);
        }

        public string TableLista()
        {
            var Table = Models.PrivateSettings.QuerySettingTable();

            return JsonConvert.SerializeObject(Table);
        }

        public string Tables(string Table)
        {
            var Field = Models.DBAction.HostProcessor.QueryField(Table, true);

            return JsonConvert.SerializeObject(Field);
        }

        public string FormLista()
        {
            var Form = Models.PrivateSettings.QuerySettingForm();

            return JsonConvert.SerializeObject(Form);
        }

        public string Forms(string View)
        {
            var Field = Models.PrivateSettings.QuerySettingForm(View);

            return JsonConvert.SerializeObject(Field);
        }

        public string LevelLista()
        {
            var LevelForm = Models.PrivateSettings.QueryLevelForm();

            return JsonConvert.SerializeObject(LevelForm);
        }

        [HttpPost]
        public string UpdateField(string Table, Models.PrivateSettings.Fields Data)
        {
            int result = Models.PrivateSettings.QueryUpdateField(Table, Data);
            Models.Directory.Upload Update = new Models.Directory.Upload();

            if (result==1)
            {
                Update.Success++;
            }
            else
            {
                Update.Error++;
            }
            return JsonConvert.SerializeObject(Update);
        }

        [HttpPost]
        public string UpdateLevel(Models.PrivateSettings.LevelForm Data)
        {         
            int result = Models.PrivateSettings.QueryUpdateLevel(Data);
            Models.Directory.Upload Update = new Models.Directory.Upload();

            if (result == 1)
            {
                Update.Success++;
            }
            else
            {
                Update.Error++;
            }
            return JsonConvert.SerializeObject(Update);
        }

        [HttpPost]
        public string UpdateForm(Models.PrivateSettings.Form Data)
        {
            int result = Models.PrivateSettings.QueryUpdateForm(Data);
            Models.Directory.Upload Update = new Models.Directory.Upload();

            if (result == 1)
            {
                Update.Success++;
            }
            else
            {
                Update.Error++;
            }
            return JsonConvert.SerializeObject(Update);
        }
    }
}