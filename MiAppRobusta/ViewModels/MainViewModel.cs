using System.ComponentModel;
using System.Runtime.CompilerServices;
using CommunityToolkit.Maui.Alerts;
using CommunityToolkit.Maui.Core;
using MiAppRobusta.Servicios;

namespace MiAppRobusta.ViewModels;
    public class MainViewModel : INotifyPropertyChanged
    {
        private readonly ServicioApi _servicio;

        public MainViewModel(ServicioApi servicio)
        {
            _servicio = servicio;
            Connectivity.Current.ConnectivityChanged += OnConnectivityChanged;
            SinConexion = Connectivity.Current.NetworkAccess != NetworkAccess.Internet;
        }

        private bool _sinConexion;
        public bool SinConexion
        {
            get => _sinConexion;
            set { _sinConexion = value; OnPropertyChanged(); }
        }

        private bool _cargando;
        public bool Cargando
        {
            get => _cargando;
            set { _cargando = value; OnPropertyChanged(); }
        }

        private string _resultado = "";
        public string Resultado
        {
            get => _resultado;
            set { _resultado = value; OnPropertyChanged(); }
        }

        private string _mensajeError = "";
        public string MensajeError
        {
            get => _mensajeError;
            set { _mensajeError = value; OnPropertyChanged(); }
        }

        private bool _hayError;
        public bool HayError
        {
            get => _hayError;
            set { _hayError = value; OnPropertyChanged(); }
        }

        public Command CargarCommand => new(async () => await CargarAsync());

    private async Task CargarAsync()
    {
        HayError = false;
        MensajeError = "";
        Cargando = true;

        var resultado = await _servicio.ObtenerAsync("posts/1");

        Cargando = false;

        if (resultado.Exito && resultado.Datos != null)
        {
            Resultado = $"ID: {resultado.Datos.Id}\n" +
                        $"Usuario: {resultado.Datos.UserId}\n\n" +
                        $"Título:\n{resultado.Datos.Title}\n\n" +
                        $"Cuerpo:\n{resultado.Datos.Body}";

            await Toast.Make("Operación completada correctamente",
                             ToastDuration.Short).Show();
        }
        else
        {
            HayError = true;
            MensajeError = resultado.MensajeError ?? "Error desconocido.";

            if (Connectivity.Current.NetworkAccess != NetworkAccess.Internet)
                await Shell.Current.DisplayAlertAsync("Sin conexión",
                    "Verifique su conexión a internet e intente de nuevo.", "OK");
        }
    }

    private void OnConnectivityChanged(object? sender,
                                           ConnectivityChangedEventArgs e)
        {
            MainThread.BeginInvokeOnMainThread(() =>
            {
                SinConexion = e.NetworkAccess != NetworkAccess.Internet;
            });
        }

        public void Desuscribir()
        {
            Connectivity.Current.ConnectivityChanged -= OnConnectivityChanged;
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string? nombre = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nombre));
    }