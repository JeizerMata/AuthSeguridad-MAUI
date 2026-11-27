namespace AuthSeguridad;

public partial class App : Application
{
    public App()
    {
        InitializeComponent();
    }

    protected override Window CreateWindow(IActivationState? activationState)
    {
        var shell = new AppShell();

        shell.Navigated += async (s, e) =>
        {
            if (e.Current?.Location?.OriginalString?.Contains("login") == true)
            {
                var token = await SecureStorage.GetAsync("access_token");
                if (!string.IsNullOrEmpty(token))
                    await shell.GoToAsync("//perfil");
            }
        };

        return new Window(shell);
    }
}
