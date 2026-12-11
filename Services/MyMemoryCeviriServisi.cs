using System.Net;
using System.Text.Json;
using Translator.Models;

namespace Translator.Services;

/// <summary>
/// MyMemory (mymemory.translated.net) çeviri API'si. Ücretsizdir ve anahtar gerektirmez.
/// İstek: GET https://api.mymemory.translated.net/get?q=METİN&amp;langpair=en|tr
/// Cevap (JSON): { "responseData": { "translatedText": "...", "match": 0.99, "detectedLanguage": "tr" },
///                "responseStatus": 200, "responseDetails": "" }
/// </summary>
public sealed class MyMemoryCeviriServisi : ICeviriServisi
{
    private const string Adres = "https://api.mymemory.translated.net/get";

    // HttpClient her istekte yeniden oluşturulmaz; tek nesne tüm uygulama boyunca kullanılır.
    private static readonly HttpClient Istemci = new() { Timeout = TimeSpan.FromSeconds(15) };

    private readonly string? _eposta;

    /// <param name="eposta">
    /// İsteğe bağlı. MyMemory, e-posta verilen isteklerde günlük kotayı 5.000'den 50.000 karaktere çıkarır.
    /// Koda yazılmaz; yerel ayar dosyasından (repoya girmeyen ayarlar.local.json) okunur.
    /// </param>
    public MyMemoryCeviriServisi(string? eposta = null)
    {
        _eposta = string.IsNullOrWhiteSpace(eposta) ? null : eposta.Trim();
    }

    public string Ad => "MyMemory (anahtarsız, ücretsiz)";
    public int EnUzunMetin => 500;
    public string KotaBilgisi => _eposta is null ? "günlük 5.000 karakter" : "günlük 50.000 karakter (e-posta ile)";

    public async Task<CeviriSonucu> CevirAsync(string metin, Dil kaynak, Dil hedef, CancellationToken iptal = default)
    {
        metin = (metin ?? "").Trim();
        GirdiyiDogrula(metin, kaynak, hedef);

        var adres = $"{Adres}?q={Uri.EscapeDataString(metin)}&langpair={kaynak.Kod}|{hedef.Kod}";
        if (_eposta is not null) adres += "&de=" + Uri.EscapeDataString(_eposta);

        string json;
        try
        {
            using var cevap = await Istemci.GetAsync(adres, iptal);
            json = await cevap.Content.ReadAsStringAsync(iptal);
            if (!cevap.IsSuccessStatusCode && !json.TrimStart().StartsWith('{'))
                throw new ServisHatasiException((int)cevap.StatusCode,
                    $"Çeviri servisi hata döndürdü (HTTP {(int)cevap.StatusCode}). Biraz sonra tekrar deneyin.");
        }
        catch (TaskCanceledException ex) when (!iptal.IsCancellationRequested)
        {
            // Kullanıcı iptal etmediyse TaskCanceledException zaman aşımı demektir.
            throw new BaglantiException("Çeviri servisi 15 saniye içinde cevap vermedi. Bağlantınızı kontrol edin.", ex);
        }
        catch (HttpRequestException ex)
        {
            throw new BaglantiException("Çeviri servisine ulaşılamadı. İnternet bağlantınızı kontrol edin.", ex);
        }

        return CevabiCozumle(json, metin, kaynak, hedef);
    }

    /// <summary>İstek göndermeden önce girdiyi denetler; boşuna ağ isteği yapılmaz.</summary>
    private void GirdiyiDogrula(string metin, Dil kaynak, Dil hedef)
    {
        if (metin.Length == 0)
            throw new GecersizGirdiException("Çevrilecek bir metin yazın.");
        if (metin.Length > EnUzunMetin)
            throw new GecersizGirdiException(
                $"Metin çok uzun ({metin.Length} karakter). Bu servis tek seferde en fazla {EnUzunMetin} karakter çevirir.");
        if (hedef.Otomatik)
            throw new GecersizGirdiException("Hedef dil \"Otomatik algıla\" olamaz.");
        if (kaynak.Kod == hedef.Kod)
            throw new GecersizGirdiException("Kaynak ve hedef dil aynı. Farklı bir hedef dil seçin.");
    }

    /// <summary>Servisin JSON cevabını okur. Hata cevabında ServisHatasiException fırlatır.</summary>
    private static CeviriSonucu CevabiCozumle(string json, string metin, Dil kaynak, Dil hedef)
    {
        try
        {
            using var belge = JsonDocument.Parse(json);
            var kok = belge.RootElement;

            // responseStatus başarıda sayı (200), hatada metin ("403") olarak gelebiliyor.
            int durum = DurumKodunuOku(kok);
            var veri = kok.GetProperty("responseData");

            if (durum != 200)
            {
                var ayrinti = kok.TryGetProperty("responseDetails", out var d) && d.ValueKind == JsonValueKind.String
                    ? d.GetString() : null;
                throw new ServisHatasiException(durum, HataMesajiniCevir(durum, ayrinti));
            }

            if (kok.TryGetProperty("quotaFinished", out var kota) && kota.ValueKind == JsonValueKind.True)
                throw new ServisHatasiException(429, "Günlük ücretsiz çeviri kotası doldu. Yarın tekrar deneyin.");

            var ceviri = WebUtility.HtmlDecode(veri.GetProperty("translatedText").GetString() ?? "");
            double eslesme = veri.TryGetProperty("match", out var m) && m.ValueKind == JsonValueKind.Number ? m.GetDouble() : 0;
            Dil? algilanan = veri.TryGetProperty("detectedLanguage", out var a) && a.ValueKind == JsonValueKind.String
                ? Diller.KoduIleBul(a.GetString()) ?? new Dil(a.GetString()!, a.GetString()!)
                : null;

            if (string.IsNullOrWhiteSpace(ceviri))
                throw new ServisHatasiException(200, "Servis boş bir çeviri döndürdü.");

            return new CeviriSonucu(metin, ceviri, kaynak, hedef, eslesme, algilanan, DateTime.Now);
        }
        catch (Exception ex) when (ex is JsonException or KeyNotFoundException or InvalidOperationException)
        {
            throw new ServisHatasiException(0, "Servisten beklenmeyen biçimde bir cevap geldi.");
        }
    }

    private static int DurumKodunuOku(JsonElement kok)
    {
        if (!kok.TryGetProperty("responseStatus", out var s)) return 0;
        return s.ValueKind switch
        {
            JsonValueKind.Number => s.GetInt32(),
            JsonValueKind.String when int.TryParse(s.GetString(), out var n) => n,
            _ => 0
        };
    }

    /// <summary>Servisin İngilizce, büyük harfli hata metinlerini kullanıcıya anlaşılır Türkçe mesaja çevirir.</summary>
    private static string HataMesajiniCevir(int durum, string? ayrinti)
    {
        var a = ayrinti?.ToUpperInvariant() ?? "";
        if (a.Contains("INVALID") && a.Contains("LANGUAGE")) return "Servis seçilen dili desteklemiyor.";
        if (a.Contains("LENGTH LIMIT")) return "Metin servisin izin verdiği uzunluğu aşıyor (en fazla 500 karakter).";
        if (a.Contains("QUOTA") || durum == 429) return "Günlük ücretsiz çeviri kotası doldu. Yarın tekrar deneyin.";
        return $"Çeviri servisi isteği reddetti (kod {durum}). {ayrinti}".Trim();
    }
}
