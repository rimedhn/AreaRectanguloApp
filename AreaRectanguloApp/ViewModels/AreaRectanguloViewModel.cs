using AreaRectanguloApp.Models;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace AreaRectanguloApp.ViewModels
{
    public partial class AreaRectanguloViewModel : ObservableObject
    {
        [ObservableProperty]
        private double _baseRectangulo;

        [ObservableProperty]
        private double _alturaRectangulo;

        [ObservableProperty]
        private double _area;

        [RelayCommand]
        private void CalcularArea()
        {
            var rectangulo = new Rectangulo
            {
                Base = BaseRectangulo,
                Altura = AlturaRectangulo
            };

            Area = rectangulo.Base * rectangulo.Altura;
        }
    }
}
