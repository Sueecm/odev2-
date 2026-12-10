namespace uygulama;

public partial class App : Application
{
    public App()
    {
        InitializeComponent();
    }

    // Windows üzerinde uygulamayı küçük bir pencerede açar.
    protected override Window CreateWindow(IActivationState? activationState)
    {
        var window = new Window(new AppShell());
        window.Width = 390;
        window.Height = 720;
        window.MinimumWidth = 350;
        window.MinimumHeight = 600;
        return window;
    }
}

