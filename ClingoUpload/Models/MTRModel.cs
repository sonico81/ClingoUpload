using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ClingoUpload.Models
{
    public class MTRModel
    {
        public static string Root(string UserFolder)
        {
            return "~/File/" + UserFolder + "/MTR/";
        }
        public static string Upload(string UserFolder)
        {
            return "~/File/" + UserFolder + "/MTR/Upload/";
        }
        public static string Errore(string UserFolder)
        {
            return "~/File/" + UserFolder + "/MTR/Errore/";
        }
        public static string Processati(string UserFolder)
        {
            return "~/File/" + UserFolder + "/MTR/Processati/";
        }
        public static string NoInventario(string UserFolder)
        {
            return "~/File/" + UserFolder + "/MTR/NoInventory/";
        }
    }
}