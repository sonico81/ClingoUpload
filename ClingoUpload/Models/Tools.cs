using System;
using System.Net;

namespace ClingoUpload.Models
{

    public class Tools
    {
        public static int IndexList(int[] ResultArray, int[] TemplateArray, int ResultCount)
        {
            int ID = ResultArray[ResultCount];
            int TemplateID = Array.FindIndex(TemplateArray, x => x == ID);
            return TemplateID;
        }

        public static string GetIPAddress()
        {
            string IPAddress = null;
            string Hostname = System.Environment.MachineName;
            IPHostEntry Host = Dns.GetHostEntry(Hostname);
            foreach (IPAddress IP in Host.AddressList)
            {
                if (IP.AddressFamily == System.Net.Sockets.AddressFamily.InterNetwork)
                {
                    IPAddress = Convert.ToString(IP);
                }
            }
            return IPAddress;
        }

        public static bool CheckfileName(string filename)
        {
            string[] s = filename.Split('-', '_', ' ', '.');
            if (s[0].Length == 9 && s[1].Length == 2 && s[2].Length == 2 && s[3].Length == 4 && s[4].Length == 2 && s[5].Length == 2)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
    }
}