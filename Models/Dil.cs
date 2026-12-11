using System.Text.Json.Serialization;

namespace Translator.Models;

/// <summary>Bir dil: servisin beklediği ISO kodu (ör. "tr") ve ekranda görünen adı.</summary>
public record Dil(string Kod, string Ad)
{
    /// <summary>Kaynak dil olarak seçilirse servis metnin dilini kendisi algılar.</summary>
    public static readonly Dil OtomatikAlgila = new("autodetect", "Otomatik algıla");

    [JsonIgnore]
    public bool Otomatik => Kod == OtomatikAlgila.Kod;

    /// <summary>ComboBox'ta görünen metin.</summary>
    public override string ToString() => Otomatik ? Ad : $"{Ad} ({Kod})";
}

/// <summary>Uygulamada seçilebilen hazır dil listesi.</summary>
public static class Diller
{
    public static readonly IReadOnlyList<Dil> Tumu =
    [
        new("tr", "Türkçe"),
        new("en", "İngilizce"),
        new("de", "Almanca"),
        new("fr", "Fransızca"),
        new("es", "İspanyolca"),
        new("it", "İtalyanca"),
        new("ru", "Rusça"),
        new("ar", "Arapça"),
        new("ja", "Japonca"),
        new("zh-CN", "Çince (basitleştirilmiş)"),
        new("nl", "Felemenkçe"),
        new("pt", "Portekizce"),
        new("ko", "Korece"),
        new("el", "Yunanca"),
    ];

    /// <summary>Kaynak dil kutusu için: başta "Otomatik algıla", sonra diller.</summary>
    public static IReadOnlyList<Dil> KaynakSecenekleri => [Dil.OtomatikAlgila, .. Tumu];

    public static Dil? KoduIleBul(string? kod) =>
        Tumu.FirstOrDefault(d => string.Equals(d.Kod, kod, StringComparison.OrdinalIgnoreCase))
        ?? Tumu.FirstOrDefault(d => kod is not null && kod.StartsWith(d.Kod + "-", StringComparison.OrdinalIgnoreCase));
}
