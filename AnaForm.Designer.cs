#nullable disable

namespace Translator;

partial class AnaForm
{
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    private void InitializeComponent()
    {
        tablo = new TableLayoutPanel();
        grpCeviri = new GroupBox();
        tabloCeviri = new TableLayoutPanel();
        pnlDiller = new Panel();
        lblKaynak = new Label();
        cmbKaynak = new ComboBox();
        btnDegistir = new Button();
        lblHedef = new Label();
        cmbHedef = new ComboBox();
        txtKaynak = new TextBox();
        pnlCevir = new Panel();
        btnCevir = new Button();
        prgIstek = new ProgressBar();
        lblIpucu = new Label();
        lblSayac = new Label();
        txtSonuc = new TextBox();
        pnlSonuc = new Panel();
        btnKopyala = new Button();
        btnOku = new Button();
        grpGecmis = new GroupBox();
        lstGecmis = new ListBox();
        lblGecmisBilgi = new Label();
        pnlGecmisAlt = new Panel();
        btnGecmisKaydet = new Button();
        btnGecmisTemizle = new Button();
        durumCubugu = new StatusStrip();
        lblServis = new ToolStripStatusLabel();
        lblDurum = new ToolStripStatusLabel();
        lblAlgilanan = new ToolStripStatusLabel();
        lblEslesme = new ToolStripStatusLabel();
        lblSure = new ToolStripStatusLabel();
        tablo.SuspendLayout();
        grpCeviri.SuspendLayout();
        tabloCeviri.SuspendLayout();
        pnlDiller.SuspendLayout();
        pnlCevir.SuspendLayout();
        pnlSonuc.SuspendLayout();
        grpGecmis.SuspendLayout();
        pnlGecmisAlt.SuspendLayout();
        durumCubugu.SuspendLayout();
        SuspendLayout();
        //
        // tablo
        //
        tablo.ColumnCount = 2;
        tablo.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 67F));
        tablo.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33F));
        tablo.Controls.Add(grpCeviri, 0, 0);
        tablo.Controls.Add(grpGecmis, 1, 0);
        tablo.Dock = DockStyle.Fill;
        tablo.Location = new Point(0, 0);
        tablo.Name = "tablo";
        tablo.Padding = new Padding(6);
        tablo.RowCount = 1;
        tablo.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        tablo.Size = new Size(1180, 676);
        tablo.TabIndex = 0;
        //
        // grpCeviri
        //
        grpCeviri.Controls.Add(tabloCeviri);
        grpCeviri.Dock = DockStyle.Fill;
        grpCeviri.Font = new Font("Segoe UI", 9F);
        grpCeviri.Location = new Point(9, 9);
        grpCeviri.Name = "grpCeviri";
        grpCeviri.Padding = new Padding(8);
        grpCeviri.Size = new Size(776, 658);
        grpCeviri.TabIndex = 0;
        grpCeviri.TabStop = false;
        grpCeviri.Text = "Çeviri";
        //
        // tabloCeviri
        //
        tabloCeviri.ColumnCount = 1;
        tabloCeviri.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        tabloCeviri.Controls.Add(pnlDiller, 0, 0);
        tabloCeviri.Controls.Add(txtKaynak, 0, 1);
        tabloCeviri.Controls.Add(pnlCevir, 0, 2);
        tabloCeviri.Controls.Add(txtSonuc, 0, 3);
        tabloCeviri.Controls.Add(pnlSonuc, 0, 4);
        tabloCeviri.Dock = DockStyle.Fill;
        tabloCeviri.Location = new Point(8, 24);
        tabloCeviri.Name = "tabloCeviri";
        tabloCeviri.RowCount = 5;
        tabloCeviri.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
        tabloCeviri.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
        tabloCeviri.RowStyles.Add(new RowStyle(SizeType.Absolute, 46F));
        tabloCeviri.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
        tabloCeviri.RowStyles.Add(new RowStyle(SizeType.Absolute, 46F));
        tabloCeviri.Size = new Size(760, 626);
        tabloCeviri.TabIndex = 0;
        //
        // pnlDiller
        //
        pnlDiller.Dock = DockStyle.Fill;
        pnlDiller.Name = "pnlDiller";
        pnlDiller.Size = new Size(754, 36);
        pnlDiller.Controls.Add(lblKaynak);
        pnlDiller.Controls.Add(cmbKaynak);
        pnlDiller.Controls.Add(btnDegistir);
        pnlDiller.Controls.Add(lblHedef);
        pnlDiller.Controls.Add(cmbHedef);
        pnlDiller.TabIndex = 0;
        //
        // lblKaynak
        //
        lblKaynak.AutoSize = true;
        lblKaynak.Location = new Point(0, 10);
        lblKaynak.Name = "lblKaynak";
        lblKaynak.Text = "Kaynak dil:";
        //
        // cmbKaynak
        //
        cmbKaynak.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbKaynak.Location = new Point(70, 6);
        cmbKaynak.MaxDropDownItems = 16;
        cmbKaynak.Name = "cmbKaynak";
        cmbKaynak.Size = new Size(200, 23);
        cmbKaynak.TabIndex = 0;
        //
        // btnDegistir
        //
        btnDegistir.Location = new Point(282, 3);
        btnDegistir.Name = "btnDegistir";
        btnDegistir.Size = new Size(150, 29);
        btnDegistir.TabIndex = 1;
        btnDegistir.Text = "⇄  Dilleri değiştir";
        btnDegistir.Click += btnDegistir_Click;
        //
        // lblHedef
        //
        lblHedef.AutoSize = true;
        lblHedef.Location = new Point(446, 10);
        lblHedef.Name = "lblHedef";
        lblHedef.Text = "Hedef dil:";
        //
        // cmbHedef
        //
        cmbHedef.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbHedef.Location = new Point(510, 6);
        cmbHedef.MaxDropDownItems = 16;
        cmbHedef.Name = "cmbHedef";
        cmbHedef.Size = new Size(200, 23);
        cmbHedef.TabIndex = 2;
        //
        // txtKaynak
        //
        txtKaynak.Dock = DockStyle.Fill;
        txtKaynak.Font = new Font("Segoe UI", 11F);
        txtKaynak.Multiline = true;
        txtKaynak.Name = "txtKaynak";
        txtKaynak.PlaceholderText = "Çevrilecek metni yazın…";
        txtKaynak.ScrollBars = ScrollBars.Vertical;
        txtKaynak.TabIndex = 1;
        txtKaynak.TextChanged += txtKaynak_TextChanged;
        //
        // pnlCevir
        //
        pnlCevir.Dock = DockStyle.Fill;
        pnlCevir.Name = "pnlCevir";
        pnlCevir.Size = new Size(754, 40);
        pnlCevir.Controls.Add(btnCevir);
        pnlCevir.Controls.Add(prgIstek);
        pnlCevir.Controls.Add(lblIpucu);
        pnlCevir.Controls.Add(lblSayac);
        pnlCevir.TabIndex = 2;
        //
        // btnCevir
        //
        btnCevir.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
        btnCevir.Location = new Point(0, 4);
        btnCevir.Name = "btnCevir";
        btnCevir.Size = new Size(130, 34);
        btnCevir.TabIndex = 0;
        btnCevir.Text = "Çevir";
        btnCevir.Click += btnCevir_Click;
        //
        // prgIstek
        //
        prgIstek.Location = new Point(142, 12);
        prgIstek.MarqueeAnimationSpeed = 30;
        prgIstek.Name = "prgIstek";
        prgIstek.Size = new Size(160, 18);
        prgIstek.Style = ProgressBarStyle.Marquee;
        prgIstek.TabIndex = 1;
        prgIstek.Visible = false;
        //
        // lblIpucu
        //
        lblIpucu.AutoSize = true;
        lblIpucu.ForeColor = Color.DimGray;
        lblIpucu.Location = new Point(314, 13);
        lblIpucu.Name = "lblIpucu";
        lblIpucu.Text = "Ctrl+Enter: çevir   ·   Esc: iptal";
        //
        // lblSayac
        //
        lblSayac.Dock = DockStyle.Right;
        lblSayac.ForeColor = Color.DimGray;
        lblSayac.Name = "lblSayac";
        lblSayac.Size = new Size(120, 40);
        lblSayac.Text = "0 / 500";
        lblSayac.TextAlign = ContentAlignment.MiddleRight;
        //
        // txtSonuc
        //
        txtSonuc.BackColor = Color.FromArgb(245, 248, 252);
        txtSonuc.Dock = DockStyle.Fill;
        txtSonuc.Font = new Font("Segoe UI", 11F);
        txtSonuc.Multiline = true;
        txtSonuc.Name = "txtSonuc";
        txtSonuc.PlaceholderText = "Çeviri burada görünecek.";
        txtSonuc.ReadOnly = true;
        txtSonuc.ScrollBars = ScrollBars.Vertical;
        txtSonuc.TabIndex = 3;
        //
        // pnlSonuc
        //
        pnlSonuc.Dock = DockStyle.Fill;
        pnlSonuc.Name = "pnlSonuc";
        pnlSonuc.Size = new Size(754, 40);
        pnlSonuc.Controls.Add(btnKopyala);
        pnlSonuc.Controls.Add(btnOku);
        pnlSonuc.TabIndex = 4;
        //
        // btnKopyala
        //
        btnKopyala.Location = new Point(0, 4);
        btnKopyala.Name = "btnKopyala";
        btnKopyala.Size = new Size(120, 32);
        btnKopyala.TabIndex = 0;
        btnKopyala.Text = "📋  Kopyala";
        btnKopyala.Click += btnKopyala_Click;
        //
        // btnOku
        //
        btnOku.Location = new Point(126, 4);
        btnOku.Name = "btnOku";
        btnOku.Size = new Size(120, 32);
        btnOku.TabIndex = 1;
        btnOku.Text = "🔊  Oku";
        btnOku.Click += btnOku_Click;
        //
        // grpGecmis
        //
        grpGecmis.Controls.Add(lstGecmis);
        grpGecmis.Controls.Add(lblGecmisBilgi);
        grpGecmis.Controls.Add(pnlGecmisAlt);
        grpGecmis.Dock = DockStyle.Fill;
        grpGecmis.Font = new Font("Segoe UI", 9F);
        grpGecmis.Location = new Point(791, 9);
        grpGecmis.Name = "grpGecmis";
        grpGecmis.Padding = new Padding(8);
        grpGecmis.Size = new Size(380, 658);
        grpGecmis.TabIndex = 1;
        grpGecmis.TabStop = false;
        grpGecmis.Text = "Çeviri geçmişi";
        //
        // lstGecmis
        //
        lstGecmis.Dock = DockStyle.Fill;
        lstGecmis.HorizontalScrollbar = true;
        lstGecmis.IntegralHeight = false;
        lstGecmis.ItemHeight = 15;
        lstGecmis.Name = "lstGecmis";
        lstGecmis.TabIndex = 0;
        lstGecmis.SelectedIndexChanged += lstGecmis_SelectedIndexChanged;
        //
        // lblGecmisBilgi
        //
        lblGecmisBilgi.Dock = DockStyle.Top;
        lblGecmisBilgi.ForeColor = Color.DimGray;
        lblGecmisBilgi.Name = "lblGecmisBilgi";
        lblGecmisBilgi.Size = new Size(364, 24);
        lblGecmisBilgi.Text = "Bir kayda tıklayınca metinler geri yüklenir.";
        lblGecmisBilgi.TextAlign = ContentAlignment.MiddleLeft;
        //
        // pnlGecmisAlt
        //
        pnlGecmisAlt.Dock = DockStyle.Bottom;
        pnlGecmisAlt.Name = "pnlGecmisAlt";
        pnlGecmisAlt.Size = new Size(364, 44);
        pnlGecmisAlt.Controls.Add(btnGecmisKaydet);
        pnlGecmisAlt.Controls.Add(btnGecmisTemizle);
        pnlGecmisAlt.TabIndex = 1;
        //
        // btnGecmisKaydet
        //
        btnGecmisKaydet.Location = new Point(0, 8);
        btnGecmisKaydet.Name = "btnGecmisKaydet";
        btnGecmisKaydet.Size = new Size(190, 32);
        btnGecmisKaydet.TabIndex = 0;
        btnGecmisKaydet.Text = "💾  Geçmişi dosyaya kaydet…";
        btnGecmisKaydet.Click += btnGecmisKaydet_Click;
        //
        // btnGecmisTemizle
        //
        btnGecmisTemizle.Location = new Point(196, 8);
        btnGecmisTemizle.Name = "btnGecmisTemizle";
        btnGecmisTemizle.Size = new Size(150, 32);
        btnGecmisTemizle.TabIndex = 1;
        btnGecmisTemizle.Text = "🗑  Geçmişi temizle";
        btnGecmisTemizle.Click += btnGecmisTemizle_Click;
        //
        // durumCubugu
        //
        durumCubugu.Items.AddRange(new ToolStripItem[] { lblServis, lblDurum, lblAlgilanan, lblEslesme, lblSure });
        durumCubugu.Name = "durumCubugu";
        durumCubugu.ShowItemToolTips = true;
        durumCubugu.Size = new Size(1180, 24);
        durumCubugu.TabIndex = 1;
        //
        // lblServis
        //
        lblServis.ForeColor = Color.DimGray;
        lblServis.Name = "lblServis";
        lblServis.Text = "Servis:";
        //
        // lblDurum
        //
        lblDurum.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblDurum.Margin = new Padding(12, 3, 0, 2);
        lblDurum.Name = "lblDurum";
        lblDurum.Spring = true;
        lblDurum.Text = "Hazır.";
        lblDurum.TextAlign = ContentAlignment.MiddleLeft;
        //
        // lblAlgilanan
        //
        lblAlgilanan.Margin = new Padding(12, 3, 0, 2);
        lblAlgilanan.Name = "lblAlgilanan";
        lblAlgilanan.Text = "";
        //
        // lblEslesme
        //
        lblEslesme.Margin = new Padding(12, 3, 0, 2);
        lblEslesme.Name = "lblEslesme";
        lblEslesme.Text = "";
        lblEslesme.ToolTipText = "Servisin bu çeviriye verdiği eşleşme oranı";
        //
        // lblSure
        //
        lblSure.Margin = new Padding(12, 3, 0, 2);
        lblSure.Name = "lblSure";
        lblSure.Text = "";
        lblSure.ToolTipText = "İsteğin gidip cevabın gelmesine kadar geçen süre";
        //
        // AnaForm
        //
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(1180, 700);
        Controls.Add(tablo);
        Controls.Add(durumCubugu);
        MinimumSize = new Size(1000, 600);
        Name = "AnaForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Çok Dilli Sözlük ve Çeviri — YMH219";
        Load += AnaForm_Load;
        FormClosing += AnaForm_FormClosing;
        pnlDiller.ResumeLayout(false);
        pnlDiller.PerformLayout();
        pnlCevir.ResumeLayout(false);
        pnlCevir.PerformLayout();
        pnlSonuc.ResumeLayout(false);
        tabloCeviri.ResumeLayout(false);
        tabloCeviri.PerformLayout();
        grpCeviri.ResumeLayout(false);
        pnlGecmisAlt.ResumeLayout(false);
        grpGecmis.ResumeLayout(false);
        tablo.ResumeLayout(false);
        durumCubugu.ResumeLayout(false);
        durumCubugu.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private TableLayoutPanel tablo;
    private GroupBox grpCeviri;
    private TableLayoutPanel tabloCeviri;
    private Panel pnlDiller;
    private Label lblKaynak;
    private ComboBox cmbKaynak;
    private Button btnDegistir;
    private Label lblHedef;
    private ComboBox cmbHedef;
    private TextBox txtKaynak;
    private Panel pnlCevir;
    private Button btnCevir;
    private ProgressBar prgIstek;
    private Label lblIpucu;
    private Label lblSayac;
    private TextBox txtSonuc;
    private Panel pnlSonuc;
    private Button btnKopyala;
    private Button btnOku;
    private GroupBox grpGecmis;
    private ListBox lstGecmis;
    private Label lblGecmisBilgi;
    private Panel pnlGecmisAlt;
    private Button btnGecmisKaydet;
    private Button btnGecmisTemizle;
    private StatusStrip durumCubugu;
    private ToolStripStatusLabel lblServis;
    private ToolStripStatusLabel lblDurum;
    private ToolStripStatusLabel lblAlgilanan;
    private ToolStripStatusLabel lblEslesme;
    private ToolStripStatusLabel lblSure;
}
