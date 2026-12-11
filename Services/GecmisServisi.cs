using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using Translator.Models;

namespace Translator.Services;

/// <summary>
/// Çeviri geçmişi: bellekte List&lt;CeviriSonucu&gt; olarak tutulur, her değişiklikte
/// %AppData%\YMH219-Translator\gecmis.json dosyasına System.Text.Json ile yazılır, açılışta okunur.
/// Geçmiş ayrıca .txt ya da .csv olarak dışa aktarılabilir.
/// </summary>
public sealed class GecmisServisi
{
    /// <summary>Dosya şişmesin diye en fazla bu kadar kayıt tutulur (en eskiler silinir).</summary>
    public const int EnFazlaKayit = 200;

    private static readonly JsonSerializerOptions Secenekler = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        PropertyNameCaseInsensitive = true,
        WriteIndented = true,
        // Türkçe karakterler \u00FC gibi kaçışlarla değil, okunur biçimde yazılsın (dosya yereldir, HTML'e gömülmez).
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
    };

    // Excel'in Türkçe karakterleri doğru göstermesi için dosyanın başına BOM yazılır.
    private static readonly Encoding Utf8Bom = new UTF8Encoding(encoderShouldEmitUTF8Identifier: true);

    private readonly List<CeviriSonucu> _kayitlar = [];

    public GecmisServisi() : this(Path.Combine(AyarServisi.UygulamaKlasoru, "gecmis.json")) { }

    public GecmisServisi(string dosyaYolu)
    {
        DosyaYolu = dosyaYolu;
    }

    public string DosyaYolu { get; }

    /// <summary>En yeni kayıt başta.</summary>
    public IReadOnlyList<CeviriSonucu> Kayitlar => _kayitlar;

    /// <summary>Son yükleme/kaydetme sırasında bir sorun olduysa açıklaması; yoksa null.</summary>
    public string? SonUyari { get; private set; }

    public void Yukle()
    {
        SonUyari = null;
        _kayitlar.Clear();
        if (!File.Exists(DosyaYolu)) return;
        try
        {
            var okunan = JsonSerializer.Deserialize<List<CeviriSonucu>>(File.ReadAllText(DosyaYolu), Secenekler);
            if (okunan is not null) _kayitlar.AddRange(okunan.Take(EnFazlaKayit));
        }
        catch (JsonException)
        {
            SonUyari = "Geçmiş dosyası bozuk olduğu için okunamadı; yeni geçmiş başlatıldı.";
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            SonUyari = "Geçmiş dosyası açılamadı.";
        }
    }

    public void Ekle(CeviriSonucu sonuc)
    {
        _kayitlar.Insert(0, sonuc);
        if (_kayitlar.Count > EnFazlaKayit)
            _kayitlar.RemoveRange(EnFazlaKayit, _kayitlar.Count - EnFazlaKayit);
        Kaydet();
    }

    public void Temizle()
    {
        _kayitlar.Clear();
        Kaydet();
    }

    /// <summary>gecmis.json'a yazar. Yazılamazsa false döner (uygulama çalışmaya devam eder).</summary>
    public bool Kaydet()
    {
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(DosyaYolu)!);
            File.WriteAllText(DosyaYolu, JsonSerializer.Serialize(_kayitlar, Secenekler));
            SonUyari = null;
            return true;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            SonUyari = "Geçmiş dosyaya yazılamadı.";
            return false;
        }
    }

    /// <summary>
    /// Geçmişi dışa aktarır. Uzantı .csv ise noktalı virgülle ayrılmış tablo (Türkçe Excel'in beklediği ayraç),
    /// değilse okunabilir düz metin yazılır. İkisi de UTF-8 BOM'ludur.
    /// IOException / UnauthorizedAccessException çağırana bırakılır (form mesaj gösterir).
    /// </summary>
    public void DisaAktar(string yol)
    {
        var icerik = string.Equals(Path.GetExtension(yol), ".csv", StringComparison.OrdinalIgnoreCase)
            ? CsvOlustur()
            : MetinOlustur();
        File.WriteAllText(yol, icerik, Utf8Bom);
    }

    private string CsvOlustur()
    {
        var sb = new StringBuilder();
        sb.AppendLine("Zaman;Kaynak dil;Hedef dil;Kaynak metin;Çeviri;Eşleşme");
        foreach (var k in _kayitlar)
        {
            sb.AppendLine(string.Join(';',
                k.Zaman.ToString("yyyy-MM-dd HH:mm:ss"),
                CsvAlani(k.AsilKaynakDil.Ad),
                CsvAlani(k.HedefDil.Ad),
                CsvAlani(k.KaynakMetin),
                CsvAlani(k.CeviriMetni),
                $"%{k.Eslesme * 100:0}"));
        }
        return sb.ToString();
    }

    /// <summary>Alanı tırnak içine alır, içindeki tırnakları ikiler ("" kuralı); ; ve satır sonu bozmaz.</summary>
    private static string CsvAlani(string deger) => "\"" + deger.Replace("\"", "\"\"") + "\"";

    private string MetinOlustur()
    {
        var sb = new StringBuilder();
        sb.AppendLine($"Çeviri geçmişi — {_kayitlar.Count} kayıt — {DateTime.Now:dd.MM.yyyy HH:mm}");
        sb.AppendLine(new string('=', 60));
        foreach (var k in _kayitlar)
        {
            sb.AppendLine();
            sb.AppendLine($"[{k.Zaman:dd.MM.yyyy HH:mm}] {k.AsilKaynakDil.Ad} → {k.HedefDil.Ad} (eşleşme %{k.Eslesme * 100:0})");
            sb.AppendLine("  " + k.KaynakMetin.ReplaceLineEndings(Environment.NewLine + "  "));
            sb.AppendLine("  → " + k.CeviriMetni.ReplaceLineEndings(Environment.NewLine + "    "));
        }
        return sb.ToString();
    }
}
