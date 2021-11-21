namespace ClingoUpload.Models
{
    public class ExcelModel
    {
        public static string Root(string UserFolder, string Destination)
        {
            return "~/File/" + UserFolder + "/" + Destination + "/";
        }
        public static string Upload(string UserFolder, string Destination)
        {
            return "~/File/" + UserFolder + "/" + Destination + "/Upload/";
        }
        public static string Log(string UserFolder, string Destination)
        {
            return "~/File/" + UserFolder + "/" + Destination + "/Log/";
        }
        public static string Processati(string UserFolder, string Destination)
        {
            return "~/File/" + UserFolder + "/" + Destination + "/Processati/";
        }

        public class Record
        {
            public int Riga { get; set; }
            public string Inventario { get; set; }
            public string Classe { get; set; }
            public int Customer { get; set; }
        }
    }
}