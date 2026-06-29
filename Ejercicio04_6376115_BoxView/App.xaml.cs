using Microsoft.Extensions.DependencyInjection;

namespace Ejercicio04_6376115_BoxView
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();

            MainPage = new NavigationPage(new PaginaUno());
        }

    }
}