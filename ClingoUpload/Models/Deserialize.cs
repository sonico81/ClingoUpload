
using System;
using System.IO;
using System.Xml.Serialization;

namespace ClingoUpload.Models
{
    class ConvertEngine
    {
        public static object Deserialize(string fullFileName, Type type)
        {
            XmlSerializer serializer = null;
            Stream reader = null;
            try
            {
                serializer = new XmlSerializer(type);
                reader = new FileStream(fullFileName, FileMode.Open);
                return serializer.Deserialize(reader);
            }
            catch
            {
                Errore Err = new Errore();
                return Err.Item;
            }
            finally
            {
                if (reader != null)
                {
                    try { reader.Close(); }
                    catch { }
                }
            }
        }
    }
}




