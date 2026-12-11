# YMH219-Translator — Çok Dilli Sözlük ve Çeviri Uygulaması

Yazılan metni bir çeviri web servisine (**MyMemory API**) göndererek başka bir dile çeviren Windows Forms uygulaması.
İstek `HttpClient` ile **asenkron** gönderilir: çeviri sürerken pencere donmaz, istek iptal edilebilir.
Servisten dönen **JSON** cevabı `System.Text.Json` ile çözümlenir. Ağ ya da servis hatasında kullanıcıya anlaşılır bir mesaj gösterilir, uygulama kapanmaz.

> YMH 219 Nesne Tabanlı Programlama — Ek Uygulama Ödevi (Çok Dilli Sözlük ve Çeviri, API)

## Ekran Görüntüleri

**Çeviri ekranı:** İngilizce → Türkçe çeviri. Durum çubuğunda servis adı, sonuç, eşleşme oranı ve isteğin süresi görünür. Sağda çeviri geçmişi var.

![Çeviri ekranı](docs/ceviri.png)

**Otomatik dil algılama ve geçmiş:** kaynak dil "Otomatik algıla" seçili. Servis metnin Fransızca olduğunu buldu, durum çubuğunda **Algılanan dil: Fransızca** yazıyor. Yeni çeviri geçmiş listesinin en üstüne eklendi.

![Otomatik algılama ve geçmiş](docs/otomatik-algilama.png)

**Çevrimdışı hata mesajı:** internet yokken (bağlantı ölü bir proxy ile kesilerek denendi) "Çeviri servisine ulaşılamadı" mesajı çıkar, durum çubuğu kırmızı olur. Mesaj kapatılınca uygulama kullanılmaya devam eder.

![Çevrimdışı hata mesajı](docs/cevrimdisi-hata.png)

## Kullanılan Teknolojiler

- C# / .NET 10 (`net10.0-windows`)
- Windows Forms
- `System.Net.Http.HttpClient`: web API çağrısı (.NET'in içinde gelir)
- `System.Text.Json`: JSON cevabını çözümleme, geçmişi ve ayarları dosyaya yazma (.NET'in içinde gelir)
- `async` / `await` ve `CancellationTokenSource`: arayüzü bloklamadan istek atma ve iptal
- NuGet: **System.Speech** 11.0.0 → `SpeechSynthesizer` ile çeviriyi sesli okuma

## Seçilen API: MyMemory

| | |
|---|---|
| Adres | `https://api.mymemory.translated.net/get?q=METİN&langpair=en\|tr` |
| Anahtar | **Gerekmez.** Kayıt olmadan, ücretsiz kullanılır |
| Bir istekte en fazla | **500 karakter** (uygulama bunu istek göndermeden önce denetler) |
| Günlük kota | Anonim: **5.000 karakter/gün**. İsteğe `de=e-posta` eklenirse **50.000 karakter/gün** |
| Otomatik algılama | `langpair=autodetect\|tr` ile kaynak dili servis bulur, cevapta `detectedLanguage` döner |

**Neden MyMemory?** Ödevin odağı `HttpClient`, `async/await` ve JSON çözümleme. MyMemory anahtar istemediği için repoyu klonlayan herkes uygulamayı hiçbir kayıt yapmadan hemen çalıştırabilir. Kota ve 500 karakter sınırı bir sözlük/çeviri uygulaması için yeterlidir.

**E-posta neden koda yazılmadı?** Kotayı artıran e-posta kişisel bir bilgidir ve anahtar gibi davranır. Föydeki güvenlik notuna uygun olarak kaynak koda gömülmez, repoya yüklenmez:

- E-posta yalnızca **`ayarlar.local.json`** dosyasından okunur. Bu dosya `.gitignore`'dadır.
- Repoda sadece biçimi gösteren **`ayarlar.ornek.json`** var (e-posta alanı boş).
- Dosya yoksa uygulama yine çalışır, yalnızca kota düşük kalır (durum çubuğunda kota yazar).

Servis `ICeviriServisi` arayüzünün arkasındadır. Başka bir API (DeepL, Google vb.) kullanılmak istenirse yalnızca bu arayüzü uygulayan yeni bir sınıf yazılır, form değişmez.

## Kurulum ve Çalıştırma

Gereksinim: Windows, [.NET 10 SDK](https://dotnet.microsoft.com/download), internet bağlantısı.

**Visual Studio ile:** `YMH219-Translator.slnx` dosyasını açın ve **F5** ile çalıştırın.

**Komut satırı ile:**

```bash
git clone https://github.com/mehmet-furkan/YMH219-Translator.git
cd YMH219-Translator
dotnet run
```

**İsteğe bağlı: yüksek kota (50.000 karakter/gün).** `ayarlar.ornek.json` dosyasını kopyalayıp adını `ayarlar.local.json` yapın, `eposta` alanına kendi e-postanızı yazın. Dosyayı şu iki yerden birine koyun:

1. Programın (exe) bulunduğu klasör: `bin\Debug\net10.0-windows\`
2. `%AppData%\YMH219-Translator\`

```json
{
  "eposta": "",
  "kaynakDil": "autodetect",
  "hedefDil": "tr"
}
```

**Deneme kolaylığı:** program komut satırından metin ve dil kodu alabilir. Örnek: `dotnet run -- "Good morning" en tr`

## Temel Özellikler

**Çeviri**
- Hazır dil listesinden **kaynak ve hedef dil** seçimi (14 dil). Kaynakta **Otomatik algıla** seçeneği var
- **⇄ Dilleri değiştir:** diller ve metinler yer değiştirir. Kaynak "Otomatik algıla" ise son çeviride algılanan dil kullanılır
- **Asenkron çeviri:** istek sürerken pencere donmaz, *Çevir* butonu **İptal**'e döner, ilerleme çubuğu döner
- **Karakter sayacı** `123 / 500`. Sınır aşılınca kırmızı olur
- **Kopyala:** çeviriyi panoya alır
- **🔊 Oku:** çeviriyi hedef dile uygun sesle okur. O dilde kurulu ses yoksa varsayılan sesle okur ve durum çubuğunda belirtir

**Çeviri geçmişi**
- Her çeviri sağdaki listeye eklenir: `[20:46] fr → tr: Bonjour ! Je voudrais…`
- Geçmiş `%AppData%\YMH219-Translator\gecmis.json` dosyasına kaydedilir, program yeniden açılınca geri gelir (en fazla 200 kayıt)
- Listeden bir kayda tıklayınca diller ve metinler geri yüklenir
- **Geçmişi dosyaya kaydet…:** `.txt` (okunur liste) ya da `.csv` (Excel'de açılır, `;` ayraçlı). İkisi de UTF-8 BOM'lu, Türkçe karakterler bozulmaz
- **Geçmişi temizle:** onay ister

**Kullanıcı geri bildirimi.** Durum çubuğunda servis adı, işlem durumu (*Çevriliyor…*), algılanan dil, eşleşme oranı ve istek süresi görünür. Renkler: normal bilgi gri, kullanıcı hatası **sarı uyarı**, ağ/servis hatası **kırmızı** (yanında mesaj kutusu).

**Klavye kısayolları:** `Ctrl+Enter` çevir, `Esc` süren çeviriyi iptal et.

**Hatırlama:** son seçilen kaynak ve hedef dil kapanışta `ayarlar.local.json`'a yazılır, bir sonraki açılışta hazır gelir.

## Nasıl Çalışır?

```
[Çevir] tıklandı
   │
   ├─ MesgulModu(true): buton "İptal" olur, çubuk döner, diller kilitlenir
   │
   ├─ await _servis.CevirAsync(metin, kaynak, hedef, iptal.Token)
   │      │
   │      ├─ GirdiyiDogrula: boş / 500'den uzun / aynı dil → GecersizGirdiException (istek gönderilmez)
   │      ├─ await HttpClient.GetAsync(adres, token)   ← arayüz iş parçacığı burada serbest; pencere donmaz
   │      └─ JsonDocument.Parse → responseStatus, translatedText, match, detectedLanguage
   │
   ├─ Başarılı → sonucu göster, durum çubuğu, geçmişe ekle (gecmis.json)
   ├─ GecersizGirdiException          → sarı uyarı
   ├─ OperationCanceledException      → "Çeviri iptal edildi."
   ├─ BaglantiException / ServisHatasiException → kırmızı durum + mesaj kutusu
   │
   └─ finally: MesgulModu(false) → buton yeniden "Çevir"
```

`await` satırında metot "bekler" ama iş parçacığını bloklamaz. Pencere çizilmeye ve tıklamalara cevap vermeye devam eder. Cevap gelince kod aynı satırdan, yine arayüz iş parçacığında devam eder. Bu yüzden `Invoke` gerekmeden kutulara yazılabilir.

**Servisin JSON cevabı** (`Good morning`, `en|tr`; kısaltılmış):

```json
{
  "responseData": {
    "translatedText": "Günaydın",
    "match": 1,
    "detectedLanguage": "en"
  },
  "quotaFinished": false,
  "responseDetails": "",
  "responseStatus": 200
}
```

`detectedLanguage` yalnızca otomatik algılamada gelir. Hata durumunda `responseStatus` sayı değil metin (`"403"`) olarak da gelebildiği için iki biçim de okunur. Çeviride gelebilen HTML kaçışları (`&#39;` gibi) `WebUtility.HtmlDecode` ile düzeltilir.

## Proje Yapısı

```
Models/
  Dil.cs                     → record Dil(Kod, Ad), "Otomatik algıla", hazır dil listesi (Diller)
  CeviriSonucu.cs            → record: kaynak/çeviri metni, diller, eşleşme, algılanan dil, zaman
  Ayarlar.cs                 → yerel ayarlar: e-posta, son kaynak/hedef dil
Services/
  ICeviriServisi.cs          → çeviri servisi sözleşmesi (Ad, EnUzunMetin, KotaBilgisi, CevirAsync)
  MyMemoryCeviriServisi.cs   → HttpClient ile istek, girdi denetimi, JSON çözümleme, hata dönüştürme
  CeviriException.cs         → CeviriException ← BaglantiException, ServisHatasiException, GecersizGirdiException
  AyarServisi.cs             → ayarlar.local.json okuma/yazma (exe yanı ya da %AppData%)
  GecmisServisi.cs           → geçmiş listesi, gecmis.json kaydet/yükle, .txt/.csv dışa aktarma
  SesliOkumaServisi.cs       → SpeechSynthesizer; dile uygun ses seçimi, oku/durdur
AnaForm.cs                   → arayüz olayları: servisleri çağırır, sonucu ve hataları gösterir
AnaForm.Designer.cs          → form tasarımı
Program.cs                   → giriş noktası, yakalanmamış hata yakalayıcı, komut satırı argümanları
ayarlar.ornek.json           → yerel ayar dosyasının örneği (e-posta boş)
```

Form çeviriyi kendisi yapmaz, `HttpClient` ya da JSON görmez. Yalnızca servisleri çağırır. `HttpClient` her istekte yeniden oluşturulmaz, uygulama boyunca **tek nesne** (`static readonly`) kullanılır. Her istekte yeni nesne açmak bağlantıları (soketleri) gereksiz yere tüketir.

## Hata Yönetimi

| Durum | Nerede yakalanır | Kullanıcının gördüğü |
|---|---|---|
| Metin boş | `GirdiyiDogrula` → `GecersizGirdiException` | Sarı uyarı: "Çevrilecek bir metin yazın." (istek gönderilmez) |
| Metin 500 karakterden uzun | `GirdiyiDogrula` | Sayaç kırmızı + sarı uyarı: "Metin çok uzun (501 karakter)…" |
| Kaynak ve hedef dil aynı | `GirdiyiDogrula` | Sarı uyarı: "Kaynak ve hedef dil aynı…" |
| İnternet yok / sunucuya ulaşılamıyor | `HttpRequestException` → `BaglantiException` | Kırmızı durum + mesaj: "Çeviri servisine ulaşılamadı. İnternet bağlantınızı kontrol edin." |
| Servis 15 saniyede cevap vermedi | `TaskCanceledException` (kullanıcı iptal etmediyse) → `BaglantiException` | "Çeviri servisi 15 saniye içinde cevap vermedi…" |
| Kullanıcı İptal'e bastı / `Esc` | `OperationCanceledException` | "Çeviri iptal edildi." |
| Geçersiz dil, günlük kota doldu | `responseStatus ≠ 200` / `quotaFinished` → `ServisHatasiException` | Türkçe açıklama: "Servis seçilen dili desteklemiyor." / "Günlük ücretsiz çeviri kotası doldu…" |
| Beklenmeyen JSON biçimi | `JsonException` → `ServisHatasiException` | "Servisten beklenmeyen biçimde bir cevap geldi." |
| Ayar / geçmiş dosyası bozuk | `JsonException` | Sarı uyarı, varsayılanlarla devam |
| Dışa aktarılan dosya yazılamıyor | `IOException`, `UnauthorizedAccessException` | Mesaj kutusu |
| Kurulu ses / ses aygıtı yok | `InvalidOperationException` | Kırmızı durum: "Sesli okuma yapılamadı…" |
| Öngörülmeyen herhangi bir hata | `catch (Exception)` + `Application.ThreadException` | Mesaj kutusu; **uygulama kapanmaz** |

## Test Edilenler

- en → tr, tr → en, en → es, otomatik algılama (Fransızca ve Almanca doğru bulundu)
- Boş metin, 501 karakter, aynı dil, geçersiz dil → anlaşılır mesaj
- Çevrimdışı benzetimi (`HTTPS_PROXY=http://127.0.0.1:9` ile): `BaglantiException`, mesaj kutusu; ardından uygulama çalışmaya devam ediyor
- İptal: istek sürerken ikinci tıklama → "Çeviri iptal edildi."
- Geçmiş: gecmis.json'a yazılıp yeniden açılışta okunuyor; listeden geri yükleme; .txt/.csv dışa aktarma (BOM, `;` ve tırnak kaçışı); temizlemede Hayır/Evet
- Ayarlar: son diller kapanışta kaydedilip açılışta geliyor; bozuk ayar dosyasında sarı uyarı
- Sesli okuma: Türkçe için Microsoft Tolga seçildi; Almanca için ses olmadığından Zira ile okundu ve durum çubuğunda belirtildi

## Bilinen Sınırlamalar

- **İnternet gerekir.** Çevrimdışı çeviri yoktur, yalnızca hata mesajı gösterilir.
- MyMemory tek istekte **en fazla 500 karakter** çevirir. Uzun metinler parçalara bölünmez, kullanıcı uyarılır.
- Anonim kullanımda **günlük 5.000 karakter** kotası vardır (e-postayla 50.000). Kota dolunca ertesi güne kadar çeviri yapılamaz.
- MyMemory bir **çeviri belleği**dir: bazı cümlelerde insan çevirisi kullanır (eşleşme %100), bazılarında makine çevirisine düşer (eşleşme düşük). Çeviri kalitesi cümleye göre değişir.
- Otomatik algılama kısa metinlerde (tek kelime) yanlış dil bulabilir.
- Sesli okuma Windows'ta kurulu seslere bağlıdır. Bu bilgisayarda İngilizce (Zira, David) ve Türkçe (Tolga) ses var. Diğer diller varsayılan İngilizce sesle, İngilizce aksanıyla okunur.
- `System.Speech` ve Windows Forms yalnızca **Windows**'ta çalışır.

## Öğrenci

**Mehmet Furkan Akyar** — 240541056
