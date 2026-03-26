using System.Collections.Generic;

namespace ClientApp
{
    public class HistoryManager
    {
        public List<string> SearchHistory { get; private set; } = new List<string>();

        public void AddToHistory(string term)
        {
            if (!string.IsNullOrWhiteSpace(term) && !SearchHistory.Contains(term))
                SearchHistory.Add(term);
        }
    }
}
