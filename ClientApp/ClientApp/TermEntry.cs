using System.Collections.Generic;

namespace ClientApp
{
    public class TermEntry
    {
        public string English { get; set; }
        public string Russian { get; set; }
        public List<string> Alternatives { get; set; } = new List<string>();
        public string Context { get; set; }
        public string Category { get; set; }

        // Для биндинга в DataGrid и сериализации
        public string AlternativesString
            => Alternatives != null
                ? string.Join("; ", Alternatives)
                : string.Empty;
    }
}
