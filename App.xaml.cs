using MauiApp1.View;

namespace MauiApp1
{
    public partial class App : Application
    {
        public static string DatabasePath { get; private set; }
        public App(string databasePath)
        {
            InitializeComponent();
            DatabasePath = databasePath;
            MainPage = new NavigationPage(new BookListPage());
        }
    }
}
