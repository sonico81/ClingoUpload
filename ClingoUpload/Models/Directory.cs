using System.Collections.Generic;

namespace ClingoUpload.Models
{
    public class Directory
    {
        public class UserFolder
        {
            public int id;
            public string text;
            public string icon;
            public State state;
            public List<UserFolder> children;

            public static UserFolder NewNode(int id, string text)
            {
                return new UserFolder()
                {
                    id = id,
                    text = string.Format(text),
                    children = new List<UserFolder>()
                };
            }
        }
        public class State
        {
            public bool opened = false;
            public bool disabled = false;
            public bool selected = false;

            public State(bool Opened, bool Disabled, bool Selected)
            {
                opened = Opened;
                disabled = Disabled;
                selected = Selected;
            }
        }
        public class Cartelle
        {
            public int NumberUpload { get; set; }
            public List<string> ListaUpload { get; set; }
            public int NumberErrore { get; set; }
            public List<string> ListaErrore { get; set; }
            public int NumberProcessati { get; set; }
            public List<string> ListaProcessati { get; set; }
            public int NumberNoInventario { get; set; }
            public List<string> ListaNoInventario { get; set; }
        }

        public class Upload
        {
            public int Success { get; set; }
            public int Error { get; set; }
            public int Warning { get; set; }
        }
    }
}