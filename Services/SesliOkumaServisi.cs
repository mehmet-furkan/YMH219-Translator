using System.Speech.Synthesis;

namespace Translator.Services;

/// <summary>Okumanın hangi sesle yapıldığı ve sesin metnin diline uyup uymadığı.</summary>
public record SesSecimi(string SesAdi, bool DileUygun);

/// <summary>
/// Çevrilen metni Windows'un kurulu sesleriyle (System.Speech, SpeechSynthesizer) okur.
/// Hedef dile uygun bir ses kuruluysa onu seçer; yoksa varsayılan sesle okur ve bunu bildirir.
/// </summary>
public sealed class SesliOkumaServisi : IDisposable
{
    private readonly SpeechSynthesizer _sentezleyici = new();
    private readonly string _varsayilanSes;

    /// <summary>Okuma bittiğinde ya da durdurulduğunda tetiklenir (form butonu eski haline getirir).</summary>
    public event EventHandler? OkumaBitti;

    /// <exception cref="InvalidOperationException">Ses aygıtı ya da kurulu ses yoksa.</exception>
    public SesliOkumaServisi()
    {
        if (!_sentezleyici.GetInstalledVoices().Any(s => s.Enabled))
            throw new InvalidOperationException("Bu bilgisayarda kurulu bir okuma sesi (TTS) yok.");
        _sentezleyici.SetOutputToDefaultAudioDevice();
        _varsayilanSes = _sentezleyici.Voice?.Name ?? "";
        _sentezleyici.SpeakCompleted += (_, _) => OkumaBitti?.Invoke(this, EventArgs.Empty);
    }

    public bool Okuyor => _sentezleyici.State != SynthesizerState.Ready;

    /// <summary>Dil koduna ("tr", "en", "zh-CN"…) uygun kurulu sesi bulur; yoksa varsayılan ses.</summary>
    public SesSecimi SesSec(string dilKodu)
    {
        var dil = dilKodu.Split('-')[0];
        var uygun = _sentezleyici.GetInstalledVoices()
            .Where(s => s.Enabled)
            .Select(s => s.VoiceInfo)
            .FirstOrDefault(v => string.Equals(v?.Culture?.TwoLetterISOLanguageName, dil, StringComparison.OrdinalIgnoreCase));
        return uygun?.Name is { } ad ? new SesSecimi(ad, true) : new SesSecimi(_varsayilanSes, false);
    }

    /// <summary>Metni arka planda okumaya başlar (SpeakAsync arayüzü bekletmez).</summary>
    public SesSecimi Oku(string metin, string dilKodu)
    {
        Durdur();
        var secim = SesSec(dilKodu);
        if (secim.SesAdi.Length > 0) _sentezleyici.SelectVoice(secim.SesAdi);
        _sentezleyici.SpeakAsync(metin);
        return secim;
    }

    public void Durdur() => _sentezleyici.SpeakAsyncCancelAll();

    public void Dispose() => _sentezleyici.Dispose();
}
