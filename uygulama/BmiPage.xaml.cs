using System.Globalization;

namespace uygulama.Views;

public partial class BmiPage : ContentPage
{
    private readonly CultureInfo _culture = CultureInfo.GetCultureInfo("tr-TR");

    public BmiPage()
    {
        InitializeComponent();
        VkiHesaplama();
    }

    // Slider değerleri her değiştiğinde anlık olarak VKİ sonucunu günceller.
    private void VkiDegerGuncelleme(object sender, ValueChangedEventArgs e)
    {
        VkiHesaplama();
    }

    // Kilo (kg) ve boy (cm -> m) değerlerine göre VKİ ve kategori bilgisini hesaplar.
    private void VkiHesaplama()
    {
        double kilo = Math.Round(WeightSlider.Value);
        double boyCm = Math.Round(HeightSlider.Value);

        WeightLabel.Text = $"{kilo:0} kg";
        HeightLabel.Text = $"{boyCm:0} cm";

        // Santimetre cinsinden boyu metreye çevirip VKİ hesaplama
        double boyMetre = boyCm / 100.0;
        double vki = kilo / (boyMetre * boyMetre);

        BmiValueLabel.Text = vki.ToString("N2", _culture);

        // VKİ aralıklarına göre sınıflandırma
        BmiCategoryLabel.Text = vki switch
        {
            < 16.0 => "İleri Düzeyde Zayıf",
            < 17.0 => "Orta Düzeyde Zayıf",
            < 18.5 => "Hafif Düzeyde Zayıf",
            < 25.0 => "Normal Kilolu",
            < 30.0 => "Hafif Şişman / Fazla Kilolu",
            < 35.0 => "1. Derecede Obez",
            < 40.0 => "2. Derecede Obez",
            _ => "3. Derecede Obez / Morbid Obez"
        };
    }
}