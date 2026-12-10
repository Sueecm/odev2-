
using System.Globalization;

namespace uygulama.Views;

public partial class CreditPage : ContentPage
{
    // Sayısal değerleri Türkçe sayı biçiminde göstermek için kullanılır.
    private readonly CultureInfo _culture = CultureInfo.GetCultureInfo("tr-TR");

    // Sayfa ilk açıldığında çalışan yapıcı metot.
    public CreditPage()
    {
        InitializeComponent();

        // Vade bilgisinin başlangıç değerini ekrana yazar.
        KrediGuncelleme();
    }

    // Vade kaydırıcısı değiştikçe ay etiketini günceller.
    private void AyGuncelleme(object sender, ValueChangedEventArgs e)
    {
        KrediGuncelleme();
    }

    // Slider üzerinden seçilen vade süresini ekranda gösterir.
    private void KrediGuncelleme()
    {
        TermLabel.Text = $"{Math.Round(TermSlider.Value):0} Ay";
    }

    // Hesapla butonuna basıldığında çalışan metot.
    // Girilen bilgileri kontrol eder ve kredi taksitini hesaplar.
    private async void KrediHesaplama(object sender, EventArgs e)
    {
        // Kredi tutarı virgül ile bitiyorsa eksik giriş uyarısı verir.
        if (!string.IsNullOrEmpty(AmountEntry.Text) && AmountEntry.Text.EndsWith(','))
        {
            await DisplayAlert("Eksik Ondalık Girişi", "Kredi tutarı virgül (,) ile bitemez.", "Tamam");
            return;
        }

        // Faiz oranı virgül ile bitiyorsa eksik giriş uyarısı verir.
        if (!string.IsNullOrEmpty(RateEntry.Text) && RateEntry.Text.EndsWith(','))
        {
            await DisplayAlert("Eksik Ondalık Girişi", "Faiz oranı virgül (,) ile bitemez.", "Tamam");
            return;
        }

        // Kullanıcı herhangi bir kredi türü seçmemişse işlem durdurulur.
        if (CreditTypePicker.SelectedIndex < 0)
        {
            await DisplayAlert("Eksik Bilgi", "Lütfen bir kredi türü seçiniz.", "Tamam");
            return;
        }

        // Kredi tutarının boş bırakılıp bırakılmadığı kontrol edilir.
        if (string.IsNullOrWhiteSpace(AmountEntry.Text))
        {
            await DisplayAlert("Eksik Kredi Tutarı", "Kredi tutarı boş bırakılamaz. Lütfen bir tutar giriniz.", "Tamam");
            return;
        }

        // Girilen kredi tutarının geçerli bir sayı olup olmadığı kontrol edilir.
        if (!OndalıkDuzenleme(AmountEntry.Text, out var tutar))
        {
            await DisplayAlert("Geçersiz Tutar", "Lütfen geçerli bir sayısal kredi tutarı giriniz.", "Tamam");
            return;
        }

        // Kredi tutarının sıfırdan büyük olması gerekir.
        if (tutar == 0)
        {
            await DisplayAlert("Sıfır Engeli", "Kredi tutarı 0 TL olamaz. Lütfen 0'dan büyük bir tutar giriniz.", "Tamam");
            return;
        }

        // Faiz oranının boş bırakılıp bırakılmadığı kontrol edilir.
        if (string.IsNullOrWhiteSpace(RateEntry.Text))
        {
            await DisplayAlert("Eksik Faiz Oranı", "Faiz oranı boş bırakılamaz. Lütfen bir oran giriniz.", "Tamam");
            return;
        }

        // Faiz oranının sayısal olması ve %0 ile %100 arasında bulunması gerekir.
        if (!OndalıkDuzenleme(RateEntry.Text, out var yillikOran) ||
            yillikOran < 0 || yillikOran > 100)
        {
            await DisplayAlert("Geçersiz Faiz Oranı", "Lütfen %0 ile %100 arasında geçerli bir oran giriniz.", "Tamam");
            return;
        }

        //Seçilen kredi türüne göre KKDF ve BSMV oranları belirlenir.
        var krediTuru = CreditTypePicker.SelectedItem?.ToString() ?? string.Empty;

        // Vergi oranları başlangıçta sıfır olarak tanımlanır.
        double kkdf = 0;
        double bsmv = 0;

        // Seçilen kredi türüne göre ilgili vergi oranları atanır.
        switch (krediTuru)
        {
            case "İhtiyaç Kredisi":
                kkdf = 0.15;
                bsmv = 0.10; 
                break;

            case "Konut Kredisi":
                kkdf = 0.0;  
                bsmv = 0.0; 
                break;

            case "Taşıt Kredisi":
                kkdf = 0.15; 
                bsmv = 0.05;
                break;

            case "Ticari Kredi":
                kkdf = 0.0;  
                bsmv = 0.05; 
                break;
        }

        // Kredi faiz ve taksit hesaplamaları

        // Slider üzerinden seçilen vade ay cinsinden alınır.
        var vade = (int)Math.Round(TermSlider.Value);

        // Yıllık faiz oranı 12'ye bölünerek aylık faiz oranı bulunur.
        var oran = yillikOran / 12.0;

        // Aylık faiz oranına KKDF ve BSMV eklenerek brüt faiz hesaplanır.
        var brutFaiz = ((oran + (oran * bsmv) + (oran * kkdf)) / 100.0);

        // Faiz sıfırsa kredi tutarı doğrudan vade sayısına bölünür.
        // Faiz varsa standart eşit taksit formülü uygulanır.
        var taksit = brutFaiz == 0
            ? tutar / vade
            : ((Math.Pow(1 + brutFaiz, vade) * brutFaiz) / (Math.Pow(1 + brutFaiz, vade) - 1)) * tutar;

        // Toplam geri ödeme tutarı hesaplanır.
        var toplam = taksit * vade;

        // Hesaplama sonuçları ekrana yazdırılır.
        ResultTitle.Text = krediTuru;
        TaxInfoLabel.Text = $"KKDF: %{kkdf * 100:0} | BSMV: %{bsmv * 100:0}";
        MonthlyPaymentLabel.Text = taksit.ToString("N2", _culture) + " ₺";
        TotalPaymentLabel.Text = toplam.ToString("N2", _culture) + " ₺";

        // Toplam faiz tutarı hesaplanır.
        TotalInterestLabel.Text = Math.Max(0, toplam - tutar).ToString("N2", _culture) + " ₺";

        // Sonuç kartı görünür yapılır.
        ResultCard.IsVisible = true;
    }


    // Girilen sayıyı kontrol ederek double türüne dönüştürür.
    private static bool OndalıkDuzenleme(string? input, out double value)
    {
        value = 0;

        // Boş veya eksik girişleri kontrol eder.
        if (string.IsNullOrWhiteSpace(input) || input.EndsWith(','))
            return false;

        // Türkçe sayı biçimini düzenler.
        var normalized = input.Trim().Replace(".", "").Replace(',', '.');

        // Sayının geçerli olup olmadığını kontrol eder.
        return double.TryParse(normalized, NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out value) &&
               double.IsFinite(value);
    }
}