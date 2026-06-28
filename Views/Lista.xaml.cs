#nullable disable
using PM2Examen0042.Models;
using PM2Examen0042.Views;

namespace PM2Examen0042.Views;

public partial class Lista : ContentPage
{
    public Lista()
    {
        InitializeComponent();
    }

    // Cargar sitios cada vez que se muestra la pantalla
    protected override async void OnAppearing()
    {
        base.OnAppearing();
        var sitios = await App.Database.GetSitiosAsync();
        listaSitios.ItemsSource = sitios;
    }

    // Ir al mapa con el sitio seleccionado
    private async void btnMapa_Clicked(object sender, EventArgs e)
    {
        var btn = sender as Button;
        var sitio = btn?.CommandParameter as Sitio;

        if (sitio != null)
        {
            await Navigation.PushAsync(new Mapa(sitio));
        }
    }

    // Eliminar sitio
    private async void btnEliminar_Clicked(object sender, EventArgs e)
    {
        var btn = sender as Button;
        var sitio = btn?.CommandParameter as Sitio;

        if (sitio != null)
        {
            bool confirmar = await DisplayAlert("Eliminar",
                $"¿Deseas eliminar '{sitio.Descripcion}'?", "Sí", "No");

            if (confirmar)
            {
                await App.Database.EliminarSitioAsync(sitio);
                var sitios = await App.Database.GetSitiosAsync();
                listaSitios.ItemsSource = sitios;
            }
        }
    }

    private void listaSitios_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        // Sin acción por ahora
    }
}