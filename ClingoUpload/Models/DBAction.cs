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
    public class DBAction
    {
        public class DBModel
        {
            [Table("LogActivity")]
            public class Log
            {
                public DateTime Data { get; set; }
                public string HostName { get; set; }
                public string IP { get; set; }
                public string Operazione { get; set; }
                public string Doc { get; set; }
                public string Note { get; set; }
            }
        }

        public static class SqlDataAccess
        {
            public static string GetConnectionString(string connectionName)
            {
                return ConfigurationManager.ConnectionStrings[connectionName].ConnectionString;
            }

            public static List<T> LoadData<T>(string sql, string connectionName)
            {
                using (IDbConnection cnn = new SqlConnection(GetConnectionString(connectionName)))
                {
                    return cnn.Query<T>(sql).ToList();
                }
            }

            public static int SaveData<T>(string sql, T remoteHost, string connectionName)
            {
                using (IDbConnection cnn = new SqlConnection(GetConnectionString(connectionName)))
                {
                    return cnn.Execute(sql, remoteHost);
                }
            }

        }

        public class HostProcessor
        {
            public static int InsertLog(DateTime sData, string sHostName, string sIP, string sOperazione, string sDoc, string sNote)
            {
                DBModel.Log RemoteHost = new DBModel.Log
                {
                    Data = sData,
                    HostName = sHostName,
                    IP = sIP,
                    Operazione = sOperazione,
                    Doc = sDoc,
                    Note = sNote,
                };

                string sql = @"INSERT INTO CUSLog (Data, HostName, IP, Operazione, Documento, Note) 
                                VALUES (@Data, @HostName, @IP, @Operazione, @Doc, @Note);";

                return SqlDataAccess.SaveData(sql, RemoteHost, "ClingoUW");
            }

            /* LOGIN DI ACCESSO */
            public static List<Models.User> QueryUser(string sUserName, string sPassword)
            {
                string sql = @"SELECT cus_ID, cus_Username, cus_Password, (cus_FirstName + ' ' + cus_LastName) AS CompleteName, cus_Level 
                                FROM CLGUSer WHERE cus_Username = '" + sUserName + "' AND cus_Password = '" + sPassword + "'";

                using (IDbConnection cnn = new SqlConnection(ConfigurationManager.ConnectionStrings["Clingo"].ConnectionString))
                {
                    return cnn.Query<Models.User>(sql).ToList();
                }
            }

            /* ELENCO CAMPI TABELLA */
            public static List<Models.PrivateSettings.Fields> QueryField(string Table, bool Order)
            {
                string sOrder = " ";
                if(Order)
                {
                    sOrder = " ORDER BY [Indice]";
                }

                string sql = @"SELECT [ID], [Indice], [Name], [Check], [Description] FROM " + Table + sOrder;

                using (IDbConnection cnn = new SqlConnection(ConfigurationManager.ConnectionStrings["ClingoUW"].ConnectionString))
                {
                    return cnn.Query<Models.PrivateSettings.Fields>(sql).ToList();
                }
            }

            /* ELENCO CAMPI FORM */
            public static List<Models.PrivateSettings.Fields> QueryForm(string Table, bool Order)
            {
                string sOrder = " ";
                if (Order)
                {
                    sOrder = " ORDER BY [Indice]";
                }

                string sql = @"SELECT [ID], [Indice], [Name], [Check], [Description] FROM " + Table + sOrder;

                using (IDbConnection cnn = new SqlConnection(ConfigurationManager.ConnectionStrings["ClingoUW"].ConnectionString))
                {
                    return cnn.Query<Models.PrivateSettings.Fields>(sql).ToList();
                }
            }

            /* FORM ABILITATI PER SINGOLO LIVELLO */
            public static List<UserLevelForm> QueryUserLevelForm(string sLevel)
            {
                string connString = Models.DBAction.SqlDataAccess.GetConnectionString("ClingoUW");
                SqlConnection conn = new SqlConnection(connString);
                SqlCommand cmd = new SqlCommand("sp_UserLevelForm", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add(new SqlParameter("@Level", sLevel));
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                List<Models.UserLevelForm> UserLevelList = new List<UserLevelForm>();
                Models.UserLevelForm UserLevel = null;

                while (reader.Read())
                {
                    UserLevel = new Models.UserLevelForm();
                    UserLevel.Name = reader["Name"].ToString();
                    UserLevel.Description = reader["Description"].ToString();
                    UserLevel.StoreProcedure = reader["StoreProcedure"].ToString();
                    UserLevel.Controller = reader["Controller"].ToString();
                    UserLevel.View = reader["View"].ToString();
                    UserLevel.Table = reader["Table"].ToString();
                    UserLevel.Color = reader["Color"].ToString();
                    UserLevel.Excel = Convert.ToBoolean(reader["Excel"].ToString());
                    UserLevelList.Add(UserLevel);
                }
                conn.Close();
                conn.Dispose();

                return UserLevelList;
            }
        }
    }
}