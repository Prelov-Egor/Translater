using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace DictionaryServer
{
    public class DictionaryManager
    {
        private List<TermEntry> entries = new List<TermEntry>();
        private List<string> searchHistory = new List<string>();
        private List<string> favorites = new List<string>();


        public void LoadFromFile(string filePath)
        {
            if (!File.Exists(filePath))
                throw new FileNotFoundException("Файл не найден: " + filePath);

            entries.Clear();
            foreach (var line in File.ReadAllLines(filePath))
            {
                if (string.IsNullOrWhiteSpace(line) || line.StartsWith("#")) continue;

                int lastComma = line.LastIndexOf(',');
                if (lastComma == -1) continue;
                string category = line.Substring(lastComma + 1).Trim();

                string remainder = line.Substring(0, lastComma);
                string[] parts = remainder.Split(new[] { ',' }, 3);
                if (parts.Length < 2) continue;

                string english = parts[0].Trim();
                string russian = parts[1].Trim();
                string altContext = parts.Length >= 3 ? parts[2].Trim() : "";
                string alternatives = "";
                string context = "";

                int semi = altContext.IndexOf(';');
                if (semi != -1)
                {
                    alternatives = altContext.Substring(0, semi).Trim();
                    context = altContext.Substring(semi + 1).Trim();
                }
                else
                {
                    alternatives = altContext;
                }

                var entry = new TermEntry
                {
                    English = english,
                    Russian = russian,
                    Alternatives = !string.IsNullOrWhiteSpace(alternatives)
                                   ? alternatives
                                       .Split(new[] { ';' }, StringSplitOptions.RemoveEmptyEntries)
                                       .Select(a => a.Trim())
                                       .ToList()
                                   : new List<string>(),
                    Context = context,
                    Category = category
                };
                entries.Add(entry);
            }
        }

        public TermEntry SearchTerm(string query, bool englishToRussian)
        {
            searchHistory.Add(query);
            return englishToRussian
                ? entries.FirstOrDefault(e => e.English.Equals(query, StringComparison.OrdinalIgnoreCase))
                : entries.FirstOrDefault(e => e.Russian.Equals(query, StringComparison.OrdinalIgnoreCase));
        }

        public List<string> AutoComplete(string prefix, bool englishToRussian)
        {
            if (englishToRussian)
                return entries.Where(e => e.English.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
                              .Select(e => e.English).Distinct().ToList();
            else
                return entries.Where(e => e.Russian.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
                              .Select(e => e.Russian).Distinct().ToList();
        }

        public List<string> GetTermsByCategory(string category, bool englishToRussian)
        {
            if (string.IsNullOrWhiteSpace(category)) return new List<string>();
            string norm = category.Replace(" ", "");
            var q = entries.Where(e => !string.IsNullOrWhiteSpace(e.Category)
                                     && e.Category.Replace(" ", "")
                                         .Equals(norm, StringComparison.OrdinalIgnoreCase));
            return englishToRussian
                ? q.Select(e => e.English).Distinct().ToList()
                : q.Select(e => e.Russian).Distinct().ToList();
        }

        public List<string> GetSearchHistory() => searchHistory;
        public void AddToFavorites(string term)
        {
            if (!favorites.Contains(term, StringComparer.OrdinalIgnoreCase))
                favorites.Add(term);
        }
        public List<string> GetFavorites() => favorites;
        public int GetCount() => entries.Count;

        // ——— CRUD для терминов ———

        public IEnumerable<TermEntry> GetAllEntries() => entries;

        public void AddTerm(TermEntry e) => entries.Add(e);

        public bool RemoveTerm(string english)
        {
            var e = entries.FirstOrDefault(x => x.English.Equals(english, StringComparison.OrdinalIgnoreCase));
            if (e == null) return false;
            entries.Remove(e);
            return true;
        }

        public bool EditTerm(string oldEnglish, TermEntry newEntry)
        {
            var e = entries.FirstOrDefault(x => x.English.Equals(oldEnglish, StringComparison.OrdinalIgnoreCase));
            if (e == null) return false;
            entries.Remove(e);
            entries.Add(newEntry);
            return true;
        }

        public void SaveToFile(string filePath)
        {
            var lines = entries.Select(e =>
                $"{e.English},{e.Russian},{string.Join(";", e.Alternatives)},{e.Context},{e.Category}");
            File.WriteAllLines(filePath, lines);
        }
    }
}
