using System.Collections.Generic;

namespace DictionaryServer
{
    public class TermEntry
    {
        public string English { get; set; }
        public string Russian { get; set; }
        public List<string> Alternatives { get; set; } = new List<string>();
        public string Context { get; set; }
        public string Category { get; set; }  // новое поле, например "Informatics>Algorithms"
    }
}
