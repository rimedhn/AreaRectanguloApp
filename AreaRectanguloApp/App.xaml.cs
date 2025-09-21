using AreaRectanguloApp.Views; // Importa el namespace de tus vistas

namespace AreaRectanguloApp
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();

            // Establece la página principal en tu vista personalizada
            MainPage = new AreaRectanguloPage();
        }
    }
}
