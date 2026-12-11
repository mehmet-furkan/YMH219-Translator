using Translator.Models;

namespace Translator.Services;

/// <summary>
/// Çeviri servisi sözleşmesi. Form yalnızca bu arayüzü bilir; MyMemory yerine başka bir API
/// (DeepL, Google vb.) kullanılmak istenirse sadece yeni bir sınıf yazılır, form değişmez.
/// </summary>
public interface ICeviriServisi
{
    /// <summary>Servisin adı (README ve durum çubuğu için).</summary>
    string Ad { get; }

    /// <summary>Tek istekte gönderilebilecek en uzun metin (karakter).</summary>
    int EnUzunMetin { get; }

    /// <summary>Kullanım sınırı hakkında kısa bilgi (durum çubuğunda gösterilir).</summary>
    string KotaBilgisi { get; }

    Task<CeviriSonucu> CevirAsync(string metin, Dil kaynak, Dil hedef, CancellationToken iptal = default);
}
