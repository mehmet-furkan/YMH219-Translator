using System.Text.Encodings.Web;
using System.Text.Json;
using Translator.Models;

namespace Translator.Services;

/// <summary>
/// ayarlar.local.json dosyasını okur ve yazar. Dosya yoksa ya da bozuksa varsayılan ayarlarla devam edilir;
/// ayar dosyası olmadan da uygulama çalışır.
/// Arama sırası: 1) exe'nin yanındaki ayarlar.local.json  2) %AppData%\YMH219-Translator\ayarlar.local.json
/// </summary>
public sealed class AyarServisi
{
    public const string DosyaAdi = "ayarlar.local.json";

    private static readonly JsonSerializerOptions Secenekler = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,   // dosyada "eposta", "kaynakDil", "hedefDil"
        PropertyNameCaseInsensitive = true,
        WriteIndented = true,
        // Türkçe karakterler \u00FC gibi kaçışlarla değil, okunur biçimde yazılsın (dosya yereldir, HTML'e gömülmez).
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
    };

    /// <summary>%AppData%\YMH219-Translator: ayarlar ve geçmiş burada tutulur.</summary>
    public static string UygulamaKlasoru =>
        Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "YMH219-Translator");

    public string DosyaYolu { get; }

    /// <summary>Son yükleme sırasında bir sorun olduysa kullanıcıya gösterilecek açıklama; sorun yoksa null.</summary>
    public string? SonUyari { get; private set; }

    public AyarServisi() : this(VarsayilanYol()) { }

    public AyarServisi(string dosyaYolu)
    {
        DosyaYolu = dosyaYolu;
    }

    private static string VarsayilanYol()
    {
        var exeYani = Path.Combine(AppContext.BaseDirectory, DosyaAdi);
        return File.Exists(exeYani) ? exeYani : Path.Combine(UygulamaKlasoru, DosyaAdi);
    }

    public Ayarlar Yukle()
    {
        SonUyari = null;
        if (!File.Exists(DosyaYolu)) return new Ayarlar();
        try
        {
            return JsonSerializer.Deserialize<Ayarlar>(File.ReadAllText(DosyaYolu), Secenekler) ?? new Ayarlar();
        }
        catch (JsonException)
        {
            SonUyari = $"{DosyaAdi} okunamadı (JSON biçimi bozuk), varsayılan ayarlar kullanılıyor.";
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            SonUyari = $"{DosyaAdi} açılamadı, varsayılan ayarlar kullanılıyor.";
        }
        return new Ayarlar();
    }

    /// <summary>Ayarları kaydeder. Yazılamazsa (salt okunur klasör vb.) false döner; uygulama yine çalışır.</summary>
    public bool Kaydet(Ayarlar ayarlar)
    {
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(DosyaYolu)!);
            File.WriteAllText(DosyaYolu, JsonSerializer.Serialize(ayarlar, Secenekler));
            return true;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            return false;
        }
    }
}
