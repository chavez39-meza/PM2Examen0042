using PM2Examen0042.Models;
#nullable disable

namespace PM2Examen0042.Views;

public partial class Inicial : ContentPage
{
    private string _imagenPath = string.Empty;

    public Inicial()
    {
        InitializeComponent();
    }

    // Tomar foto con la cámara
    private async void btnFoto_Clicked(object sender, EventArgs e)
    {
        try
        {
            var foto = await MediaPicker.CapturePhotoAsync();
            if (foto != null)
            {
                var stream = await foto.OpenReadAsync();
                imgSitio.Source = ImageSource.FromStream(() => stream);
                _imagenPath = foto.FullPath ?? string.Empty;
            }
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error", "No se pudo acceder a la cámara: " + ex.Message, "OK");
        }
    }

    // Obtener coordenadas GPS
    private async void btnGPS_Clicked(object sender, EventArgs e)
    {
        try
        {
            var status = await Permissions.RequestAsync<Permissions.LocationWhenInUse>();
            if (status != PermissionStatus.Granted)
            {
                await DisplayAlert("GPS", "Se necesita permiso de ubicación.", "OK");
                return;
            }

            var location = await Geolocation.GetLocationAsync(new GeolocationRequest
            {
                DesiredAccuracy = GeolocationAccuracy.Medium,
                Timeout = TimeSpan.FromSeconds(10)
            });

            if (location != null)
            {
                txtLatitud.Text = location.Latitude.ToString("F6");
                txtLongitud.Text = location.Longitude.ToString("F6");
            }

            else
            {
                await DisplayAlert("GPS", "No se pudo obtener la ubicación. Verifica que el GPS esté activo.", "OK");
            }
        }
        catch (FeatureNotEnabledException)
        {
            await DisplayAlert("GPS Inactivo", "Por favor activa el GPS en tu dispositivo.", "OK");
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error", ex.Message, "OK");
        }
    }

    // Guardar sitio en SQLite
    private async void btnGuardar_Clicked(object sender, EventArgs e)
    {
        // Validaciones
        if (string.IsNullOrWhiteSpace(txtDescripcion.Text))
        {
            await DisplayAlert("Validación", "Por favor ingresa una descripción.", "OK");
            return;
        }
        if (string.IsNullOrWhiteSpace(txtLatitud.Text) || string.IsNullOrWhiteSpace(txtLongitud.Text))
        {
            await DisplayAlert("Validación", "Por favor obtén la ubicación GPS primero.", "OK");
            return;
        }
        if (string.IsNullOrEmpty(_imagenPath))
        {
            await DisplayAlert("Validación", "Por favor toma una foto del sitio.", "OK");
            return;
        }

        var sitio = new Sitio
        {
            Descripcion = txtDescripcion.Text.Trim(),
            Latitud = double.Parse(txtLatitud.Text),
            Longitud = double.Parse(txtLongitud.Text),
            ImagenPath = _imagenPath
        };

        await App.Database.GuardarSitioAsync(sitio);
        await DisplayAlert("Éxito", "Sitio guardado correctamente.", "OK");

        // Limpiar campos
        txtDescripcion.Text = string.Empty;
        txtLatitud.Text = string.Empty;
        txtLongitud.Text = string.Empty;
        imgSitio.Source = "placeholder.png";
        _imagenPath = string.Empty;
    }
}