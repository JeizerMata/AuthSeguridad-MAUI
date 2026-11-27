using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using AuthSeguridad.Models;
using AuthSeguridad.Services;

namespace AuthSeguridad.ViewModels;

public partial class PerfilViewModel : ObservableObject
{
    private readonly AuthService _authService;

    public PerfilViewModel(AuthService authService)
    {
        _authService = authService;
    }

    [ObservableProperty]
    private UserProfile? _usuario;

    [ObservableProperty]
    private bool _estaCargando;

    [RelayCommand]
    private async Task CargarPerfil()
    {
        EstaCargando = true;
        try
        {
            var token = await SecureStorage.GetAsync("access_token");
            if (string.IsNullOrEmpty(token))
            {
                await Shell.Current.GoToAsync("//login");
                return;
            }

            Usuario = await _authService.GetProfileAsync(token);
        }
        catch (HttpRequestException)
        {
            await Shell.Current.DisplayAlert("Error", "No se pudo cargar el perfil. Verifique su conexión.", "OK");
        }
        catch (Exception)
        {
            SecureStorage.Remove("access_token");
            await Shell.Current.GoToAsync("//login");
        }
        finally
        {
            EstaCargando = false;
        }
    }

    [RelayCommand]
    private async Task CerrarSesion()
    {
        SecureStorage.Remove("access_token");
        Preferences.Remove("user_name");
        await Shell.Current.GoToAsync("//login");
    }
}
