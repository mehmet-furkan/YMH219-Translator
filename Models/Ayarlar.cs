namespace Translator.Models;

/// <summary>
/// Kullanıcıya özel yerel ayarlar. ayarlar.local.json dosyasında tutulur; bu dosya .gitignore'dadır,
/// repoya girmez (repodaki ayarlar.ornek.json yalnızca örnek biçimdir).
/// </summary>
public sealed class Ayarlar
{
    /// <summary>İsteğe bağlı. MyMemory'ye gönderilirse günlük kota 5.000'den 50.000 karaktere çıkar.</summary>
    public string? Eposta { get; set; }

    /// <summary>Son seçilen kaynak dil kodu (ör. "autodetect", "en").</summary>
    public string? KaynakDil { get; set; }

    /// <summary>Son seçilen hedef dil kodu (ör. "tr").</summary>
    public string? HedefDil { get; set; }
}
