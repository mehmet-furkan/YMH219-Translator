using System.Text.Json.Serialization;

namespace Translator.Models;

/// <summary>Tamamlanmış bir çevirinin bilgileri. Geçmiş listesinde ve dosyaya kaydederken de kullanılır.</summary>
public record CeviriSonucu(
    string KaynakMetin,
    string CeviriMetni,
    Dil KaynakDil,
    Dil HedefDil,
    double Eslesme,           // servisin çeviriye verdiği eşleşme oranı (0–1)
    Dil? AlgilananDil,        // kaynak "Otomatik algıla" ise servisin bulduğu dil
    DateTime Zaman)
{
    /// <summary>Gerçekte hangi dilden çevrildiği: otomatik algılamada bulunan dil.</summary>
    [JsonIgnore]
    public Dil AsilKaynakDil => KaynakDil.Otomatik && AlgilananDil is not null ? AlgilananDil : KaynakDil;

    /// <summary>Geçmiş listesinde görünen kısa satır.</summary>
    public override string ToString()
    {
        var kisa = KaynakMetin.Length > 40 ? KaynakMetin[..40] + "…" : KaynakMetin;
        return $"[{Zaman:HH:mm}] {AsilKaynakDil.Kod} → {HedefDil.Kod}: {kisa.ReplaceLineEndings(" ")}";
    }
}
