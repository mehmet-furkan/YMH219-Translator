namespace Translator.Services;

/// <summary>Çeviri sırasında oluşan, kullanıcıya gösterilebilecek hataların ortak üst sınıfı.</summary>
public class CeviriException : Exception
{
    public CeviriException(string mesaj, Exception? ic = null) : base(mesaj, ic) { }
}

/// <summary>İnternet yok, servis adresine ulaşılamıyor ya da istek zaman aşımına uğradı.</summary>
public class BaglantiException : CeviriException
{
    public BaglantiException(string mesaj, Exception? ic = null) : base(mesaj, ic) { }
}

/// <summary>Servis cevap verdi ama isteği reddetti (geçersiz dil, günlük kota doldu vb.).</summary>
public class ServisHatasiException : CeviriException
{
    public int DurumKodu { get; }

    public ServisHatasiException(int durumKodu, string mesaj) : base(mesaj)
    {
        DurumKodu = durumKodu;
    }
}

/// <summary>Kullanıcının girdisi geçersiz: boş metin, çok uzun metin, aynı kaynak/hedef dil.</summary>
public class GecersizGirdiException : CeviriException
{
    public GecersizGirdiException(string mesaj) : base(mesaj) { }
}
