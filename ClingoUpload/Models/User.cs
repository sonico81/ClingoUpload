using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace ClingoUpload.Models
{
    public class User
    {
        public int cus_ID { get; set; }
        [DisplayName("User Name")]
        [Required(ErrorMessage = "campo obbligaotrio")]
        public string cus_Username { get; set; }
        [DataType(DataType.Password)]
        [Required(ErrorMessage = "campo obbligaotrio")]
        [DisplayName("Password")]
        public string cus_Password { get; set; }
        public string cus_Level { get; set; }
        public string CompleteName { get; set; }
        public string LoginErrorMessage { get; set; }
    }

    public class UserPrivate
    {
        public int ID { get; set; }
        [DisplayName("User Name")]
        [Required(ErrorMessage = "campo obbligaotrio")]
        public string Username { get; set; }
        [DataType(DataType.Password)]
        [Required(ErrorMessage = "campo obbligaotrio")]
        [DisplayName("Password")]
        public string Password { get; set; }
        public string LoginErrorMessage { get; set; }
    }

    public class UserLevelForm
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public string StoreProcedure { get; set; }
        public string Controller { get; set; }
        public string View { get; set; }
        public string Table { get; set; }
        public string Color { get; set; }
        public bool Excel { get; set; }
    }


    public static class GlobalVariable
    {
        public static string UserFolder { get; set; }   //Nome completo dell'utente dove storare i file
        public static int UserID { get; set; }          //cus_ID dell'utente di Clingo
        public static List<UserLevelForm> UserLevel { get; set; }      
    }
}



