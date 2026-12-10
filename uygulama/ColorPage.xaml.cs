namespace uygulama.Views;

public partial class ColorPage : ContentPage
{
    private readonly Random _random = new();

    public ColorPage()
    {
        InitializeComponent();
        RenkGuncelleme();
    }

    // RGB kaydırıcılarından herhangi biri değiştiğinde rengi günceller.
    private void RenkDegisikligi(object sender, ValueChangedEventArgs e)
    {
        RenkGuncelleme();
    }

    // Slider değerlerini okuyup #RRGGBB kodunu üretir ve sayfa arka planını günceller.
    private void RenkGuncelleme()
    {
        int red = (int)Math.Round(RedSlider.Value);
        int green = (int)Math.Round(GreenSlider.Value);
        int blue = (int)Math.Round(BlueSlider.Value);

        Color selectedColor = Color.FromRgb(red, green, blue);
        string renk_kodu = $"#{red:X2}{green:X2}{blue:X2}";

        RedValueLabel.Text = red.ToString();
        GreenValueLabel.Text = green.ToString();
        BlueValueLabel.Text = blue.ToString();
        HexLabel.Text = renk_kodu;

        // Renk kodu alanını ve sayfa arka planını birlikte güncelliyorum.
        HexCodePanel.BackgroundColor = selectedColor;
        this.BackgroundColor = selectedColor;

        double brightness = (red * 0.299) + (green * 0.587) + (blue * 0.114);
        HexLabel.TextColor = brightness > 150
            ? Color.FromArgb("#18181B")
            : Color.FromArgb("#FFFFFF");
    }

    // 0-255 arasında rastgele RGB değerleri atayarak yeni bir renk oluşturur.
    private void RandomRenk(object sender, EventArgs e)
    {
        RedSlider.Value = _random.Next(256);
        GreenSlider.Value = _random.Next(256);
        BlueSlider.Value = _random.Next(256);
        RenkGuncelleme();
    }

    // Üretilen #RRGGBB renk kodunu panoya kopyalar ve kullanıcıya gösterir.
    private async void RenkKoduKopyalama(object sender, EventArgs e)
    {
        string renk_kodu = HexLabel.Text;
        await Clipboard.Default.SetTextAsync(renk_kodu);
        await DisplayAlert("Kopyalandı", $"{renk_kodu}", "OK");
    }
}
