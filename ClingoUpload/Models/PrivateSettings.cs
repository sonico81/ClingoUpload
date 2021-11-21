using Dapper;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web.UI.WebControls;

namespace ClingoUpload.Models
{
    public class PrivateSettings
    {
        public class Fields
        {
            public int ID { get; set; }
            public int Indice { get; set; }
            public string Name { get; set; }
            public bool Check { get; set; }
            public string Description { get; set; }
        }

        public class Tables
        {
            public string TableName { get; set; }
        }

        public class Form
        {
            public int ID { get; set; }
            public string Name { get; set; }
            public string Description { get; set; }
            public string StoreProcedure { get; set; }
            public string Controller { get; set; }
            public string View { get; set; }
            public string Table { get; set; }
            public string Color { get; set; }
            public bool Excel { get; set; }
        }

        public class LevelForm
        {
            public int ID { get; set; }
            public string UserLevel { get; set; }
            public bool MTR { get; set; }
            public bool TESI { get; set; }
            public bool Inventario { get; set; }
            public bool Collaudo { get; set; }
            public bool FuoriUso { get; set; }

        }

        /* LOGIN AREA PRIVATA */
        public static List<UserPrivate> QueryUserPrivate(string sUserName, string sPassword)
        {
            string sql = @"SELECT ID, Username, Password FROM CUSUserService WHERE Username = '" + sUserName + "' AND Password = '" + sPassword + "'";

            using (IDbConnection cnn = new SqlConnection(ConfigurationManager.ConnectionStrings["ClingoUW"].ConnectionString))
            {
                return cnn.Query<UserPrivate>(sql).ToList();
            }
        }

        /* ELENCO TABELLE DI IMPORT */
        public static List<Tables> QuerySettingTable()
        {
            string sql = @"SELECT TABLE_NAME AS TableName FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME LIKE 'CUW%'";

            using (IDbConnection cnn = new SqlConnection(ConfigurationManager.ConnectionStrings["ClingoUW"].ConnectionString))
            {
                return cnn.Query<Models.PrivateSettings.Tables>(sql).ToList();
            }
        }

        /* ELENCO IMPOSTAZIONI PER TUTTE LE AREE */
        public static List<Form> QuerySettingForm()
        {
            string sql = @"SELECT [ID], [Name], [Description], [StoreProcedure], [Controller], [View], ISNULL([Table],'') AS [Table], [Color], [Excel] FROM CUSForm";

            using (IDbConnection cnn = new SqlConnection(ConfigurationManager.ConnectionStrings["ClingoUW"].ConnectionString))
            {
                return cnn.Query<Models.PrivateSettings.Form>(sql).ToList();
            }
        }

        /* ELENCO IMPOSTAZIONI PER LA SINGOLA AREA */
        public static List<Form> QuerySettingForm(string SingleView)
        {
            string sql = @"SELECT [ID], [Name], [Description], [StoreProcedure], [Controller], [View], ISNULL([Table],'') AS [Table], [Color], 
                            [Excel] FROM CUSForm WHERE [View] = '" + SingleView + "'";

            using (IDbConnection cnn = new SqlConnection(ConfigurationManager.ConnectionStrings["ClingoUW"].ConnectionString))
            {
                return cnn.Query<Models.PrivateSettings.Form>(sql).ToList();
            }
        }

        /* ELENCO LIVELLI E E ABILITAZIONI PER FORM*/
        public static List<LevelForm> QueryLevelForm()
        {
            string sql = @"EXEC	[dbo].[sp_LevelForm]";

            using (IDbConnection cnn = new SqlConnection(ConfigurationManager.ConnectionStrings["ClingoUW"].ConnectionString))
            {
                return cnn.Query<Models.PrivateSettings.LevelForm>(sql).ToList();
            }
        }

        public static int QueryUpdateField(string Table, Models.PrivateSettings.Fields Data)
        {
            string sql = "UPDATE [" + Table + "] SET [Indice] = @Indice, [Name] = @Name, [Description] = @Description, [Check] = @Check WHERE [ID] = @ID";

            int result = Models.DBAction.SqlDataAccess.SaveData(sql, Data, "ClingoUW");

            return result;
        }

        public static int QueryUpdateLevel(Models.PrivateSettings.LevelForm Data)
        {
            string sql = "UPDATE [CUSUserLevelForm] SET [MTR] = @MTR, [TESI] = @TESI, [Inventario] = @Inventario, [Collaudo] = @Collaudo, [FuoriUso] = @FuoriUso WHERE [ID] = @ID";

            int result = Models.DBAction.SqlDataAccess.SaveData(sql, Data, "ClingoUW");

            return result;
        }

        public static int QueryUpdateForm(Models.PrivateSettings.Form Data)
        {
            string sql = "UPDATE [CUSForm] SET [Name] = @Name, [Description] = @Description, [StoreProcedure] = @StoreProcedure, " +
                "[Controller] = @Controller, [View] = @View, [Table] = @Table, [Color] = @Color, [Excel] = @Excel WHERE [ID] = @ID";

            int result = Models.DBAction.SqlDataAccess.SaveData(sql, Data, "ClingoUW");

            return result;
        }
    }
}