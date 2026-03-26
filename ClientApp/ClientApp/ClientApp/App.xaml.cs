using System.Windows;

namespace ClientApp
{
    public partial class App : Application
    {
        // Текущий авторизованный пользователь (если null – не авторизован)
        public static User CurrentUser { get; set; }
    }
}
