#nullable disable
using PM2Examen0042.Models;

namespace PM2Examen0042.Views;

public partial class Mapa : ContentPage
{
    private Sitio _sitio;

    public Mapa()
    {
        InitializeComponent();
    }

    public Mapa(Sitio sitio)
    {
        InitializeComponent();
        _sitio = sitio;
        MostrarEnMapa(sitio);
    }

    private void MostrarEnMapa(Sitio sitio)
    {
        string html = $@"
        <!DOCTYPE html>
        <html>
        <head>
            <meta name='viewport' content='width=device-width, initial-scale=1.0'>
            <link rel='stylesheet' href='https://unpkg.com/leaflet@1.9.4/dist/leaflet.css' />
            <script src='https://unpkg.com/leaflet@1.9.4/dist/leaflet.js'></script>
            <style> html, body, #map {{ height: 100%; margin: 0; }} </style>
        </head>
        <body>
            <div id='map'></div>
            <script>
                var map = L.map('map').setView([{sitio.Latitud}, {sitio.Longitud}], 15);
                L.tileLayer('https://tile.openstreetmap.org/{{z}}/{{x}}/{{y}}.png').addTo(map);
                L.marker([{sitio.Latitud}, {sitio.Longitud}])
                    .addTo(map)
                    .bindPopup('{sitio.Descripcion}')
                    .openPopup();
            </script>
        </body>
        </html>";

        mapaWeb.Source = new HtmlWebViewSource { Html = html };
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        try
        {
            var status = await Permissions.RequestAsync<Permissions.LocationWhenInUse>();
            if (status != PermissionStatus.Granted)
                await DisplayAlert("GPS Inactivo", "Activa el GPS para ver tu ubicación.", "OK");
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error", ex.Message, "OK");
        }
    }

    private async void btnCompartir_Clicked(object sender, EventArgs e)
    {
        if (_sitio == null || string.IsNullOrEmpty(_sitio.ImagenPath))
        {
            await DisplayAlert("Error", "No hay imagen para compartir.", "OK");
            return;
        }

        await Share.RequestAsync(new ShareFileRequest
        {
            Title = _sitio.Descripcion,
            File = new ShareFile(_sitio.ImagenPath)
        });
    }
}