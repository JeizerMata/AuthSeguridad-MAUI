using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using AuthSeguridad.Services;

namespace AuthSeguridad.ViewModels;

public partial class LoginViewModel : ObservableObject
{
    private readonly AuthService _authService;

    public LoginViewModel(AuthService authService)
    {
        _authService = authService;
    }

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(LoginCommand))]
    private string _username = string.Empty;

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(LoginCommand))]
    private string _password = string.Empty;

    [ObservableProperty]
    private bool _estaCargando;

    private bool PuedeLogin() =>
        !string.IsNullOrWhiteSpace(Username) && !string.IsNullOrWhiteSpace(Password);

    [RelayCommand(CanExecute = nameof(PuedeLogin))]
    private async Task Login()
    {
        EstaCargando = true;
        try
        {
            var result = await _authService.LoginAsync(Username, Password);

            await SecureStorage.SetAsync("access_token", result.AccessToken);
            Preferences.Set("user_name", result.FirstName);

            await Shell.Current.GoToAsync("//perfil");
        }
        catch (InvalidOperationException ex)
        {
            await Shell.Current.DisplayAlert("Error", ex.Message, "OK");
        }
        catch (HttpRequestException)
        {
            await Shell.Current.DisplayAlert("Error", "No se pudo conectar al servidor. Verifique su conexión.", "OK");
        }
        catch (Exception)
        {
            await Shell.Current.DisplayAlert("Error", "Ocurrió un error inesperado.", "OK");
        }
        finally
        {
            EstaCargando = false;
        }
    }
}
