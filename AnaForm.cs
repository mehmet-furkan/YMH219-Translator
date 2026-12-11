using System.Diagnostics;
using Translator.Models;
using Translator.Services;

namespace Translator;

/// <summary>
/// Ana pencere: kaynak/hedef dil seçimi, metin girişi ve çeviri sonucu.
/// Form çeviriyi kendisi yapmaz; ICeviriServisi'ni çağırır ve sonucu/hatayı kullanıcıya gösterir.
/// </summary>
public partial class AnaForm : Form
{
    private static readonly Color UyariRengi = Color.FromArgb(255, 236, 153);
    private static readonly Color HataRengi = Color.FromArgb(255, 205, 205);

    private readonly ICeviriServisi _servis;
    private readonly AyarServisi _ayarServisi;
    private readonly Ayarlar _ayarlar;
    private readonly string? _baslangicMetni;
    private readonly string? _baslangicKaynak;
    private readonly string? _baslangicHedef;

    /// <summary>Çeviri sürerken dolu; "İptal" butonu bunun Cancel() metodunu çağırır.</summary>
    private CancellationTokenSource? _iptal;

    /// <summary>Son başarılı çeviri (dilleri değiştirirken algılanan dili bulmak için).</summary>
    private CeviriSonucu? _sonSonuc;

    /// <param name="baslangicMetni">Komut satırından gelirse kaynak kutusuna yazılır (deneme kolaylığı).</param>
    /// <param name="kaynakKod">Komut satırından gelen kaynak dil kodu (ör. "en" ya da "autodetect").</param>
    /// <param name="hedefKod">Komut satırından gelen hedef dil kodu (ör. "tr").</param>
    public AnaForm(string? baslangicMetni = null, string? kaynakKod = null, string? hedefKod = null)
    {
        InitializeComponent();
        _ayarServisi = new AyarServisi();
        _ayarlar = _ayarServisi.Yukle();
        // E-posta koda yazılmaz: varsa yerel ayar dosyasından gelir, yoksa null (düşük kota).
        _servis = new MyMemoryCeviriServisi(_ayarlar.Eposta);
        _baslangicMetni = baslangicMetni;
        _baslangicKaynak = kaynakKod;
        _baslangicHedef = hedefKod;
    }

    private void AnaForm_Load(object? sender, EventArgs e)
    {
        cmbKaynak.Items.AddRange(Diller.KaynakSecenekleri.Cast<object>().ToArray());
        cmbHedef.Items.AddRange(Diller.Tumu.Cast<object>().ToArray());

        // Öncelik: komut satırı → son kullanılan diller (ayar dosyası) → varsayılan.
        cmbKaynak.SelectedItem = KaynakDiliBul(_baslangicKaynak) ?? KaynakDiliBul(_ayarlar.KaynakDil) ?? Dil.OtomatikAlgila;
        cmbHedef.SelectedItem = Diller.KoduIleBul(_baslangicHedef) ?? Diller.KoduIleBul(_ayarlar.HedefDil) ?? Diller.KoduIleBul("tr");

        lblServis.Text = "Servis: " + _servis.Ad;
        lblServis.ToolTipText = $"Kota: {_servis.KotaBilgisi}\nAyar dosyası: {_ayarServisi.DosyaYolu}";
        if (!string.IsNullOrEmpty(_baslangicMetni)) txtKaynak.Text = _baslangicMetni;
        SayaciGuncelle();

        if (_ayarServisi.SonUyari is not null) Uyari(_ayarServisi.SonUyari);
        else Bilgi($"Hazır. Metni yazıp Çevir'e basın. (Kota: {_servis.KotaBilgisi})");
    }

    private static Dil? KaynakDiliBul(string? kod) =>
        string.Equals(kod, Dil.OtomatikAlgila.Kod, StringComparison.OrdinalIgnoreCase) ? Dil.OtomatikAlgila : Diller.KoduIleBul(kod);

    private Dil SeciliKaynak => (Dil)cmbKaynak.SelectedItem!;
    private Dil SeciliHedef => (Dil)cmbHedef.SelectedItem!;

    // ---------------------------------------------------------------- Çeviri

    private async void btnCevir_Click(object? sender, EventArgs e)
    {
        // Çeviri sürüyorsa aynı buton "İptal" görevi görür.
        if (_iptal is not null)
        {
            _iptal.Cancel();
            return;
        }
        await CevirAsync();
    }

    /// <summary>
    /// İsteği await ile bekler: istek ağda yol alırken arayüz iş parçacığı serbesttir,
    /// pencere donmaz, İptal butonuna basılabilir. Cevap gelince kod kaldığı yerden devam eder.
    /// </summary>
    private async Task CevirAsync()
    {
        var kaynak = SeciliKaynak;
        var hedef = SeciliHedef;
        _iptal = new CancellationTokenSource();
        MesgulModu(true);
        var kronometre = Stopwatch.StartNew();

        try
        {
            var sonuc = await _servis.CevirAsync(txtKaynak.Text, kaynak, hedef, _iptal.Token);
            kronometre.Stop();
            SonucuGoster(sonuc, kronometre.Elapsed);
        }
        catch (GecersizGirdiException ex)
        {
            // Kullanıcının düzeltebileceği durum: sarı uyarı, pencere açılmaz.
            Uyari(ex.Message);
            txtKaynak.Focus();
        }
        catch (OperationCanceledException)
        {
            Bilgi("Çeviri iptal edildi.");
        }
        catch (CeviriException ex)
        {
            // BaglantiException ve ServisHatasiException: kırmızı durum + açıklayıcı mesaj kutusu.
            Hata(ex.Message);
            MessageBox.Show(this, ex.Message, "Çeviri yapılamadı", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        catch (Exception ex)
        {
            // Beklenmeyen bir hata bile uygulamayı kapatmaz.
            Hata("Beklenmeyen hata: " + ex.Message);
            MessageBox.Show(this, ex.Message, "Beklenmeyen hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            _iptal.Dispose();
            _iptal = null;
            MesgulModu(false);
        }
    }

    private void SonucuGoster(CeviriSonucu sonuc, TimeSpan sure)
    {
        _sonSonuc = sonuc;
        txtSonuc.Text = sonuc.CeviriMetni;
        lblSure.Text = $"{sure.TotalSeconds:0.00} sn";
        lblEslesme.Text = $"Eşleşme: %{sonuc.Eslesme * 100:0}";
        lblAlgilanan.Text = sonuc.KaynakDil.Otomatik && sonuc.AlgilananDil is not null
            ? $"Algılanan dil: {sonuc.AlgilananDil.Ad}"
            : "";
        Bilgi($"Çeviri tamamlandı: {sonuc.AsilKaynakDil.Ad} → {sonuc.HedefDil.Ad}");
    }

    /// <summary>İstek sürerken: buton İptal'e döner, çubuk döner, diller ve metin kilitlenir.</summary>
    private void MesgulModu(bool mesgul)
    {
        btnCevir.Text = mesgul ? "■  İptal" : "Çevir";
        prgIstek.Visible = mesgul;
        cmbKaynak.Enabled = cmbHedef.Enabled = btnDegistir.Enabled = !mesgul;
        txtKaynak.ReadOnly = mesgul;
        if (mesgul)
        {
            lblSure.Text = lblEslesme.Text = lblAlgilanan.Text = "";
            Bilgi("Çevriliyor…");
        }
    }

    // ---------------------------------------------------------------- Diğer butonlar

    private void btnDegistir_Click(object? sender, EventArgs e)
    {
        var kaynak = SeciliKaynak;
        var hedef = SeciliHedef;
        Dil yeniHedef;

        if (kaynak.Otomatik)
        {
            // Kaynak "Otomatik algıla" ise yeni hedef dil, son çeviride algılanan dildir.
            var algilanan = _sonSonuc?.AlgilananDil;
            var listede = Diller.KoduIleBul(algilanan?.Kod);
            if (listede is null)
            {
                Uyari(algilanan is null
                    ? "Kaynak dil \"Otomatik algıla\": önce bir çeviri yapın ya da kaynak dili seçin."
                    : $"Algılanan dil ({algilanan.Kod}) listede yok, hedef dil olarak seçilemiyor.");
                return;
            }
            yeniHedef = listede;
        }
        else
        {
            yeniHedef = kaynak;
        }

        cmbKaynak.SelectedItem = hedef;
        cmbHedef.SelectedItem = yeniHedef;

        // Çeviri varsa yer değiştirsin: çeviri kaynağa geçer, sonuç kutusu boşalır.
        if (txtSonuc.TextLength > 0)
        {
            txtKaynak.Text = txtSonuc.Text;
            txtSonuc.Clear();
            lblSure.Text = lblEslesme.Text = lblAlgilanan.Text = "";
        }
        Bilgi($"Diller değiştirildi: {hedef.Ad} → {yeniHedef.Ad}");
    }

    private void btnKopyala_Click(object? sender, EventArgs e)
    {
        if (txtSonuc.TextLength == 0)
        {
            Uyari("Kopyalanacak bir çeviri yok.");
            return;
        }
        try
        {
            Clipboard.SetText(txtSonuc.Text);
            Bilgi("Çeviri panoya kopyalandı.");
        }
        catch (System.Runtime.InteropServices.ExternalException)
        {
            Hata("Pano şu an başka bir program tarafından kullanılıyor, tekrar deneyin.");
        }
    }

    private void txtKaynak_TextChanged(object? sender, EventArgs e) => SayaciGuncelle();

    /// <summary>"123 / 500" sayacı; sınır aşılınca kırmızı olur.</summary>
    private void SayaciGuncelle()
    {
        int uzunluk = txtKaynak.TextLength;
        bool asildi = uzunluk > _servis.EnUzunMetin;
        lblSayac.Text = $"{uzunluk} / {_servis.EnUzunMetin}";
        lblSayac.ForeColor = asildi ? Color.Red : Color.DimGray;
        if (lblSayac.Font.Bold != asildi)
            lblSayac.Font = new Font(lblSayac.Font, asildi ? FontStyle.Bold : FontStyle.Regular);
    }

    /// <summary>Klavye kısayolları: Ctrl+Enter çevirir, Esc süren çeviriyi iptal eder.</summary>
    protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
    {
        if (keyData == (Keys.Control | Keys.Enter))
        {
            if (_iptal is null) btnCevir.PerformClick();
            return true;
        }
        if (keyData == Keys.Escape && _iptal is not null)
        {
            _iptal.Cancel();
            return true;
        }
        return base.ProcessCmdKey(ref msg, keyData);
    }

    private void AnaForm_FormClosing(object? sender, FormClosingEventArgs e)
    {
        _iptal?.Cancel();

        // Son seçilen diller bir dahaki açılışta hazır gelsin.
        _ayarlar.KaynakDil = SeciliKaynak.Kod;
        _ayarlar.HedefDil = SeciliHedef.Kod;
        _ayarServisi.Kaydet(_ayarlar);
    }

    // ---------------------------------------------------------------- Durum çubuğu

    private void Bilgi(string mesaj) => DurumYaz(mesaj, SystemColors.Control, SystemColors.ControlText);
    private void Uyari(string mesaj) => DurumYaz("⚠  " + mesaj, UyariRengi, Color.FromArgb(102, 77, 0));
    private void Hata(string mesaj) => DurumYaz("✖  " + mesaj, HataRengi, Color.DarkRed);

    private void DurumYaz(string mesaj, Color arkaPlan, Color yazi)
    {
        lblDurum.Text = mesaj;
        lblDurum.BackColor = arkaPlan;
        lblDurum.ForeColor = yazi;
    }
}
