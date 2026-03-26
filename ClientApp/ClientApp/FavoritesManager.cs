using System.Collections.Generic;

namespace ClientApp
{
    public class FavoritesManager
    {
        public List<string> Favorites { get; } = new List<string>();

        public string AddFavorite(string term)
        {
            if (string.IsNullOrWhiteSpace(term))
                return "Нельзя добавить пустой термин.";
            if (Favorites.Contains(term))
                return "Термин уже в избранном.";
            Favorites.Add(term);
            return $"Термин «{term}» добавлен в избранное.";
        }
    }
}
