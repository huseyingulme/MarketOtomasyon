using MarketOtomasyon.Data;
using MarketOtomasyon.Models;
using MarketOtomasyon.Services;
using System.Globalization;
using System.Text;

namespace MarketOtomasyon.Forms
{
    public partial class SatisEkraniForm : Form
    {
        private User currentUser;
        private MarketDbContext context;
        private ISalesService salesService;
        private IProductService productService;

        // Header bileşenleri
        private Label lblKasaNo;
        private Label lblKasiyer;
        private Label lblTarihSaat;
        private Label lblSatisNo;

        // Sol sütun bileşenleri
        private TextBox txtBarkod;
        private TextBox txtMiktar;
        private Label lblMiktar;
        private Button btnAra;
        private Button btnFiyatGoster;
        private Button btnYazdir;
        private Button btnOdemeEkle;
        private DataGridView dgvSepet;

        // Sağ sütun bileşenleri
        private TextBox txtOdenen;
        private Label lblTutar;
        private Label lblParaUstu;
        private Button btnNakit;
        private Button btnSirketKarti;
        private Button btnParcali;
        private Panel panelHizliTutar;
        private Panel panelKart;
        private Button btnKartiOkut;
        private Label lblKartSahibi;
        private Label lblKartBakiye;
        private Panel panelParcali;
        private TextBox txtKartTutar;
        private TextBox txtNakitTutar;
        private Button btnKartiOkutParcali;

        // Footer bileşenleri
        private Label lblDurum;
        private Button btnSatisYap;
        private Button btnSatisYapKaydet;
        private Button btnIptal;
        private Button btnSatisBeklet;
        private Button btnBekleyenCagir;

        // Sepet verileri
        private List<SaleItem> sepetItems = new List<SaleItem>();
        private decimal toplamTutar = 0;
        private string odemeTipi = "Nakit";
        private Card? seciliKart;
        private int miktar = 1;
        private int satisNo = 1;

        // Timer
        private System.Windows.Forms.Timer timer;

        public SatisEkraniForm(User user)
        {
            currentUser = user;
            context = new MarketDbContext();
            salesService = new SalesService(context);
            productService = new ProductService(context);

            InitializeComponent();
            
            // Database health check
            CheckDatabaseHealth();
            
            CreateLayout();
            BindEventHandlers();
            StartTimer();
            GenerateTransactionNumber();
            txtBarkod.Focus();
        }

        private void InitializeComponent()
        {
            SuspendLayout();
            
            // SatisEkraniForm
            ClientSize = new Size(1400, 900);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Name = "SatisEkraniForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "POS Satış Ekranı";
            BackColor = ColorTranslator.FromHtml("#F8F9FA");
            Font = new Font("Segoe UI", 12F, FontStyle.Regular);
            
            ResumeLayout(false);
        }

        private void CreateLayout()
        {
            this.SuspendLayout();

            // Ana TableLayoutPanel (3 satır: Header, Body, Footer)
            var mainTable = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 3,
                BackColor = Color.White
            };

            // Row styles: Header %10, Body %80, Footer %10
            mainTable.RowStyles.Add(new RowStyle(SizeType.Percent, 10F));
            mainTable.RowStyles.Add(new RowStyle(SizeType.Percent, 80F));
            mainTable.RowStyles.Add(new RowStyle(SizeType.Percent, 10F));

            // Header Panel
            var headerPanel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = ColorTranslator.FromHtml("#F8F9FA"),
                Padding = new Padding(16, 20, 16, 20)
            };

            lblKasaNo = new Label
            {
                Text = "Kasa: 01",
                Location = new Point(16, 28),
                AutoSize = true,
                Font = new Font("Segoe UI", 14F, FontStyle.Bold),
                ForeColor = ColorTranslator.FromHtml("#0D6EFD")
            };

            lblSatisNo = new Label
            {
                Text = $"Satış No: {satisNo}",
                Location = new Point(120, 28),
                AutoSize = true,
                Font = new Font("Segoe UI", 14F, FontStyle.Bold),
                ForeColor = ColorTranslator.FromHtml("#198754")
            };

            lblKasiyer = new Label
            {
                Text = $"Kasiyer: {currentUser.Username}",
                Location = new Point(250, 28),
                AutoSize = true,
                Font = new Font("Segoe UI", 12F, FontStyle.Regular)
            };

            lblTarihSaat = new Label
            {
                Text = DateTime.Now.ToString("dd.MM.yyyy HH:mm:ss"),
                Location = new Point(500, 28),
                AutoSize = true,
                Font = new Font("Segoe UI", 12F, FontStyle.Regular),
                TextAlign = ContentAlignment.MiddleRight
            };

            headerPanel.Controls.AddRange(new Control[] { lblKasaNo, lblSatisNo, lblKasiyer, lblTarihSaat });

            // Body Panel - İki sütunlu TableLayoutPanel
            var bodyTable = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1,
                Padding = new Padding(8)
            };

            // Column styles: Sol %70, Sağ %30
            bodyTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 70F));
            bodyTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 30F));

            // Sol Panel (%70) - Ürün Okuma + Sepet
            var leftPanel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                Padding = new Padding(8),
                MinimumSize = new Size(700, 0)
            };

            CreateLeftPanel(leftPanel);

            // Sağ Panel (%30) - Ödeme Alanı
            var rightPanel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = ColorTranslator.FromHtml("#F8F9FA"),
                Padding = new Padding(8),
                MinimumSize = new Size(250, 0)
            };

            CreateRightPanel(rightPanel);

            // Footer Panel
            var footerPanel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = ColorTranslator.FromHtml("#F8F9FA"),
                Padding = new Padding(16)
            };

            CreateFooterPanel(footerPanel);

            // Panelleri ana table'a ekle
            mainTable.Controls.Add(headerPanel, 0, 0);
            bodyTable.Controls.Add(leftPanel, 0, 0);
            bodyTable.Controls.Add(rightPanel, 1, 0);
            mainTable.Controls.Add(bodyTable, 0, 1);
            mainTable.Controls.Add(footerPanel, 0, 2);

            // Ana form'a ekle
            this.Controls.Add(mainTable);

            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private void CreateLeftPanel(Panel leftPanel)
        {
            // Sol panel için TableLayoutPanel
            var leftTable = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 2,
                Margin = Padding.Empty
            };

            // Row styles: Search %15, Cart %85
            leftTable.RowStyles.Add(new RowStyle(SizeType.Percent, 15F));
            leftTable.RowStyles.Add(new RowStyle(SizeType.Percent, 85F));

            // Üst Arama/Okutma Bloğu
            var searchPanel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                Padding = new Padding(16)
            };

            // Miktar girişi
            lblMiktar = new Label
            {
                Text = "Miktar:",
                Location = new Point(16, 20),
                AutoSize = true,
                Font = new Font("Segoe UI", 12F, FontStyle.Bold)
            };

            txtMiktar = new TextBox
            {
                Location = new Point(80, 16),
                Size = new Size(80, 32),
                Font = new Font("Segoe UI", 14F),
                TextAlign = HorizontalAlignment.Center,
                Text = "1"
            };

            // Barkod Girişi
            txtBarkod = new TextBox
            {
                Location = new Point(180, 16),
                Size = new Size(500, 32),
                Font = new Font("Segoe UI", 16F),
                PlaceholderText = "Ürünü okutunuz...",
                TextAlign = HorizontalAlignment.Center
            };

            // Yan kontrol şeridi
            btnAra = new Button
            {
                Text = "🔍",
                Location = new Point(690, 16),
                Size = new Size(50, 32),
                Font = new Font("Segoe UI", 14F),
                BackColor = ColorTranslator.FromHtml("#E9ECEF"),
                FlatStyle = FlatStyle.Flat
            };

            btnFiyatGoster = new Button
            {
                Text = "F7",
                Location = new Point(750, 16),
                Size = new Size(50, 32),
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                BackColor = ColorTranslator.FromHtml("#E9ECEF"),
                FlatStyle = FlatStyle.Flat
            };

            btnYazdir = new Button
            {
                Text = "🖨",
                Location = new Point(810, 16),
                Size = new Size(50, 32),
                Font = new Font("Segoe UI", 14F),
                BackColor = ColorTranslator.FromHtml("#E9ECEF"),
                FlatStyle = FlatStyle.Flat
            };

            btnOdemeEkle = new Button
            {
                Text = "💳",
                Location = new Point(870, 16),
                Size = new Size(50, 32),
                Font = new Font("Segoe UI", 14F),
                BackColor = ColorTranslator.FromHtml("#E9ECEF"),
                FlatStyle = FlatStyle.Flat
            };

            searchPanel.Controls.AddRange(new Control[] { 
                lblMiktar, txtMiktar, txtBarkod, btnAra, btnFiyatGoster, btnYazdir, btnOdemeEkle
            });

            // Sepet Tablosu
            dgvSepet = new DataGridView
            {
                Dock = DockStyle.Fill,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None,
                BackgroundColor = Color.White,
                GridColor = ColorTranslator.FromHtml("#E9ECEF"),
                Font = new Font("Segoe UI", 11F),
                RowTemplate = { Height = 48 },
                ColumnHeadersHeight = 40,
                EnableHeadersVisualStyles = false,
                ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
                {
                    BackColor = ColorTranslator.FromHtml("#F8F9FA"),
                    Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                    ForeColor = ColorTranslator.FromHtml("#495057")
                },
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    BackColor = Color.White,
                    ForeColor = ColorTranslator.FromHtml("#212529"),
                    SelectionBackColor = ColorTranslator.FromHtml("#E3F2FD"),
                    SelectionForeColor = ColorTranslator.FromHtml("#212529")
                }
            };

            dgvSepet.Columns.AddRange(new DataGridViewColumn[]
            {
                new DataGridViewTextBoxColumn { Name = "Barkod", HeaderText = "Barkod", Width = 120, FillWeight = 120 },
                new DataGridViewTextBoxColumn { Name = "UrunAdi", HeaderText = "Ürün Adı", Width = 300, FillWeight = 300 },
                new DataGridViewTextBoxColumn { Name = "Miktar", HeaderText = "Miktar", Width = 80, FillWeight = 80 },
                new DataGridViewTextBoxColumn { Name = "BirimFiyat", HeaderText = "Birim Fiyat", Width = 100, FillWeight = 100 },
                new DataGridViewTextBoxColumn { Name = "Toplam", HeaderText = "Toplam", Width = 120, FillWeight = 120 },
                new DataGridViewTextBoxColumn { Name = "ProductId", HeaderText = "ProductId", Visible = false, FillWeight = 1 },
                new DataGridViewButtonColumn { Name = "Sil", HeaderText = "Sil", Width = 60, FillWeight = 60 },
                new DataGridViewButtonColumn { Name = "Arttir", HeaderText = "+", Width = 50, FillWeight = 50 },
                new DataGridViewButtonColumn { Name = "Azalt", HeaderText = "-", Width = 50, FillWeight = 50 }
            });

            // Panelleri leftTable'a ekle
            leftTable.Controls.Add(searchPanel, 0, 0);
            leftTable.Controls.Add(dgvSepet, 0, 1);

            leftPanel.Controls.Add(leftTable);
        }

        private void CreateRightPanel(Panel rightPanel)
        {
            // Sağ panel için TableLayoutPanel
            var rightTable = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 5,
                Margin = Padding.Empty
            };

            // Row styles: Payment %20, Buttons %10, Keypad %35, Card %15, Partial %20
            rightTable.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
            rightTable.RowStyles.Add(new RowStyle(SizeType.Percent, 10F));
            rightTable.RowStyles.Add(new RowStyle(SizeType.Percent, 35F));
            rightTable.RowStyles.Add(new RowStyle(SizeType.Percent, 15F));
            rightTable.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));

            // Özet Kutuları
            var paymentPanel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                Padding = new Padding(16)
            };

            var lblOdenen = new Label 
            { 
                Text = "Ödenen:", 
                Location = new Point(16, 20), 
                AutoSize = true,
                Font = new Font("Segoe UI", 12F, FontStyle.Bold)
            };
            
            txtOdenen = new TextBox
            {
                Location = new Point(120, 16),
                Size = new Size(200, 32),
                Font = new Font("Segoe UI", 16F, FontStyle.Bold),
                TextAlign = HorizontalAlignment.Right,
                Text = "0,00"
            };

            var lblToplam = new Label 
            { 
                Text = "Tutar:", 
                Location = new Point(16, 60), 
                AutoSize = true,
                Font = new Font("Segoe UI", 14F, FontStyle.Bold)
            };
            
            lblTutar = new Label
            {
                Text = "0,00 ₺",
                Location = new Point(120, 60),
                AutoSize = true,
                Font = new Font("Segoe UI", 20F, FontStyle.Bold),
                ForeColor = ColorTranslator.FromHtml("#DC3545")
            };

            var lblUstu = new Label 
            { 
                Text = "Para Üstü:", 
                Location = new Point(16, 100), 
                AutoSize = true,
                Font = new Font("Segoe UI", 12F, FontStyle.Bold)
            };
            
            lblParaUstu = new Label
            {
                Text = "0,00 ₺",
                Location = new Point(120, 100),
                AutoSize = true,
                Font = new Font("Segoe UI", 16F, FontStyle.Bold),
                ForeColor = ColorTranslator.FromHtml("#198754")
            };

            paymentPanel.Controls.AddRange(new Control[] { lblOdenen, txtOdenen, lblToplam, lblTutar, lblUstu, lblParaUstu });

            // Ödeme Tipi Seçimi
            var paymentButtonsPanel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                Padding = new Padding(16),
                MinimumSize = new Size(400, 80)
            };

            btnNakit = new Button
            {
                Text = "NAKİT",
                Location = new Point(16, 20),
                Size = new Size(120, 40),
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                BackColor = ColorTranslator.FromHtml("#198754"),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Tag = "Nakit"
            };

            btnSirketKarti = new Button
            {
                Text = "KART",
                Location = new Point(144, 20),
                Size = new Size(120, 40),
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                BackColor = ColorTranslator.FromHtml("#6C757D"),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Tag = "Kart"
            };

            btnParcali = new Button
            {
                Text = "ŞİRKET KARTI",
                Location = new Point(272, 20),
                Size = new Size(120, 40),
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                BackColor = ColorTranslator.FromHtml("#6C757D"),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Tag = "Şirket Kartı"
            };

            paymentButtonsPanel.Controls.AddRange(new Control[] { btnNakit, btnSirketKarti, btnParcali });

            // Tuş Takımı - Sağa kaydırılmış
            panelHizliTutar = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                Padding = new Padding(16)
            };

            CreateKeypad();

            // Kart Paneli (başlangıçta gizli)
            panelKart = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                Padding = new Padding(16),
                Visible = false
            };

            btnKartiOkut = new Button
            {
                Text = "KARTI OKUT",
                Location = new Point(16, 20),
                Size = new Size(150, 40),
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                BackColor = ColorTranslator.FromHtml("#0D6EFD"),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };

            lblKartSahibi = new Label
            {
                Text = "Kart Sahibi: ",
                Location = new Point(180, 30),
                AutoSize = true,
                Font = new Font("Segoe UI", 12F)
            };

            lblKartBakiye = new Label
            {
                Text = "Bakiye: 0,00 ₺",
                Location = new Point(180, 60),
                AutoSize = true,
                Font = new Font("Segoe UI", 14F, FontStyle.Bold),
                ForeColor = ColorTranslator.FromHtml("#198754")
            };

            panelKart.Controls.AddRange(new Control[] { btnKartiOkut, lblKartSahibi, lblKartBakiye });

            // Parçalı Ödeme Paneli (başlangıçta gizli)
            panelParcali = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                Padding = new Padding(16),
                Visible = false
            };

            var lblKartTutar = new Label 
            { 
                Text = "Kart Tutarı:", 
                Location = new Point(16, 25), 
                AutoSize = true,
                Font = new Font("Segoe UI", 12F, FontStyle.Bold)
            };
            
            txtKartTutar = new TextBox
            {
                Location = new Point(120, 20),
                Size = new Size(150, 32),
                Font = new Font("Segoe UI", 14F),
                TextAlign = HorizontalAlignment.Right,
                Text = "0,00"
            };

            var lblNakitTutar = new Label 
            { 
                Text = "Nakit Tutarı:", 
                Location = new Point(16, 65), 
                AutoSize = true,
                Font = new Font("Segoe UI", 12F, FontStyle.Bold)
            };
            
            txtNakitTutar = new TextBox
            {
                Location = new Point(120, 60),
                Size = new Size(150, 32),
                Font = new Font("Segoe UI", 14F),
                TextAlign = HorizontalAlignment.Right,
                Text = "0,00"
            };

            btnKartiOkutParcali = new Button
            {
                Text = "KARTI OKUT",
                Location = new Point(280, 20),
                Size = new Size(120, 40),
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                BackColor = ColorTranslator.FromHtml("#0D6EFD"),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };

            panelParcali.Controls.AddRange(new Control[] { lblKartTutar, txtKartTutar, lblNakitTutar, txtNakitTutar, btnKartiOkutParcali });

            // Panelleri rightTable'a ekle
            rightTable.Controls.Add(paymentPanel, 0, 0);
            rightTable.Controls.Add(paymentButtonsPanel, 0, 1);
            rightTable.Controls.Add(panelHizliTutar, 0, 2);
            rightTable.Controls.Add(panelKart, 0, 3);
            rightTable.Controls.Add(panelParcali, 0, 4);

            rightPanel.Controls.Add(rightTable);
        }

        private void CreateFooterPanel(Panel footerPanel)
        {
            // Footer için TableLayoutPanel kullanarak yatay düzenleme
            var footerTable = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 6,
                RowCount = 1,
                Margin = Padding.Empty
            };

            // Column styles: Status %15, Satış Yap %15, Satış Yap ve Yazdır %20, İptal %15, Beklet %15, Bekleyen %20
            footerTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 15F));
            footerTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 15F));
            footerTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
            footerTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 15F));
            footerTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 15F));
            footerTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));

            // Durum Label
            var statusPanel = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(8)
            };

            lblDurum = new Label
            {
                Text = "Hazır",
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 12F),
                ForeColor = ColorTranslator.FromHtml("#198754"),
                TextAlign = ContentAlignment.MiddleLeft
            };

            statusPanel.Controls.Add(lblDurum);

            // Satış Yap Butonu
            var satisYapPanel = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(4)
            };

            btnSatisYap = new Button
            {
                Text = "SATIŞ YAP",
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 14F, FontStyle.Bold),
                BackColor = ColorTranslator.FromHtml("#198754"),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                TextAlign = ContentAlignment.MiddleCenter,
                Padding = new Padding(10, 8, 10, 22),
                Margin = new Padding(5)
            };

            satisYapPanel.Controls.Add(btnSatisYap);

            // Satış Yap ve Yazdır Butonu (Yatay düzenlenmiş)
            var satisYapYazdirPanel = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(4)
            };

            btnSatisYapKaydet = new Button
            {
                Text = "SATIŞ YAP VE YAZDIR",
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                BackColor = ColorTranslator.FromHtml("#0D6EFD"),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                TextAlign = ContentAlignment.MiddleCenter,
                Padding = new Padding(8, 6, 8, 18),
                Margin = new Padding(5)
            };

            satisYapYazdirPanel.Controls.Add(btnSatisYapKaydet);

            // İptal Butonu
            var iptalPanel = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(4)
            };

            btnIptal = new Button
            {
                Text = "İPTAL",
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                BackColor = ColorTranslator.FromHtml("#DC3545"),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                TextAlign = ContentAlignment.MiddleCenter,
                Padding = new Padding(10, 8, 10, 22),
                Margin = new Padding(5)
            };

            iptalPanel.Controls.Add(btnIptal);

            // Beklet Butonu
            var bekletPanel = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(4)
            };

            btnSatisBeklet = new Button
            {
                Text = "BEKLET",
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                BackColor = ColorTranslator.FromHtml("#0D6EFD"),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                TextAlign = ContentAlignment.MiddleCenter,
                Padding = new Padding(10, 8, 10, 22),
                Margin = new Padding(5)
            };

            bekletPanel.Controls.Add(btnSatisBeklet);

            // Bekleyen Çağır Butonu
            var bekleyenPanel = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(4)
            };

            btnBekleyenCagir = new Button
            {
                Text = "BEKLEYEN ÇAĞIR",
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                BackColor = ColorTranslator.FromHtml("#6C757D"),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                TextAlign = ContentAlignment.MiddleCenter,
                Padding = new Padding(6, 5, 6, 15),
                Margin = new Padding(5)
            };

            bekleyenPanel.Controls.Add(btnBekleyenCagir);

            // Panelleri footerTable'a ekle
            footerTable.Controls.Add(statusPanel, 0, 0);
            footerTable.Controls.Add(satisYapPanel, 1, 0);
            footerTable.Controls.Add(satisYapYazdirPanel, 2, 0);
            footerTable.Controls.Add(iptalPanel, 3, 0);
            footerTable.Controls.Add(bekletPanel, 4, 0);
            footerTable.Controls.Add(bekleyenPanel, 5, 0);

            footerPanel.Controls.Add(footerTable);
        }

        private void CreateKeypad()
        {
            panelHizliTutar.Controls.Clear();
            
            // 3 sütun × 4 satır grid (12 buton) - Sağa kaydırılmış
            var amounts = new object[] { 
                1, 2, 3, 
                4, 5, 6, 
                7, 8, 9, 
                0, "C", "⌫" 
            };
            
            int buttonWidth = 80;
            int buttonHeight = 40;
            int margin = 8;
            int startX = 50; // Sağa kaydırıldı
            int startY = 16;

            for (int i = 0; i < amounts.Length; i++)
            {
                int row = i / 3;
                int col = i % 3;
                int x = startX + col * (buttonWidth + margin);
                int y = startY + row * (buttonHeight + margin);

                var btn = new Button
                {
                    Text = amounts[i].ToString(),
                    Location = new Point(x, y),
                    Size = new Size(buttonWidth, buttonHeight),
                    Font = new Font("Segoe UI", 14F, FontStyle.Bold),
                    FlatStyle = FlatStyle.Flat,
                    Tag = amounts[i]
                };

                // Özel butonlar için renk ayarları
                if (amounts[i] is string strAmount)
                {
                    if (strAmount == "C")
                    {
                        btn.BackColor = ColorTranslator.FromHtml("#DC3545");
                        btn.ForeColor = Color.White;
                    }
                    else if (strAmount == "⌫")
                    {
                        btn.BackColor = ColorTranslator.FromHtml("#FFC107");
                        btn.ForeColor = Color.Black;
                    }
                }
                else
                {
                    btn.BackColor = ColorTranslator.FromHtml("#E9ECEF");
                    btn.ForeColor = Color.Black;
                }

                btn.Click += KeypadButton_Click;
                panelHizliTutar.Controls.Add(btn);
            }
        }

        private void KeypadButton_Click(object sender, EventArgs e)
        {
            if (sender is Button btn && btn.Tag != null)
            {
                var tag = btn.Tag.ToString();
                
                if (tag == "C")
                {
                    txtOdenen.Text = "0,00";
                }
                else if (tag == "⌫")
                {
                    if (txtOdenen.Text.Length > 1)
                    {
                        txtOdenen.Text = txtOdenen.Text.Substring(0, txtOdenen.Text.Length - 1);
                    }
                    else
                    {
                        txtOdenen.Text = "0,00";
                    }
                }
                else
                {
                    if (decimal.TryParse(txtOdenen.Text.Replace(",", "."), out decimal currentAmount))
                    {
                        if (currentAmount == 0)
                        {
                            txtOdenen.Text = tag;
                        }
                        else
                        {
                            txtOdenen.Text = txtOdenen.Text + tag;
                        }
                    }
                    else
                    {
                        txtOdenen.Text = tag;
                    }
                }
                
                CalculateChange();
            }
        }

        private void BindEventHandlers()
        {
            // Barkod ve arama
            txtBarkod.KeyPress += TxtBarkod_KeyPress;
            txtMiktar.TextChanged += TxtMiktar_TextChanged;
            btnAra.Click += BtnAra_Click;
            btnFiyatGoster.Click += BtnFiyatGoster_Click;
            btnYazdir.Click += BtnYazdir_Click;
            btnOdemeEkle.Click += BtnOdemeEkle_Click;

            // Sepet grid
            dgvSepet.CellClick += DgvSepet_CellClick;

            // Ödeme
            txtOdenen.TextChanged += TxtOdenen_TextChanged;
            txtKartTutar.TextChanged += TxtKartTutar_TextChanged;
            txtNakitTutar.TextChanged += TxtNakitTutar_TextChanged;
            btnNakit.Click += BtnNakit_Click;
            btnSirketKarti.Click += BtnSirketKarti_Click;
            btnParcali.Click += BtnParcali_Click;
            btnKartiOkut.Click += BtnKartiOkut_Click;
            btnKartiOkutParcali.Click += BtnKartiOkutParcali_Click;

            // Ana butonlar
            btnSatisYap.Click += BtnSatisYap_Click;
            btnSatisYapKaydet.Click += BtnSatisYapKaydet_Click;
            btnIptal.Click += BtnIptal_Click;
            btnSatisBeklet.Click += BtnSatisBeklet_Click;
            btnBekleyenCagir.Click += BtnBekleyenCagir_Click;

            // Klavye kısayolları
            KeyPreview = true;
            KeyDown += SatisEkraniForm_KeyDown;
        }

        private void TxtMiktar_TextChanged(object sender, EventArgs e)
        {
            if (int.TryParse(txtMiktar.Text, out int newMiktar) && newMiktar > 0)
            {
                miktar = newMiktar;
            }
            else
            {
                txtMiktar.Text = "1";
                miktar = 1;
            }
        }

        private void StartTimer()
        {
            timer = new System.Windows.Forms.Timer();
            timer.Interval = 1000;
            timer.Tick += Timer_Tick;
            timer.Start();
        }

        private void Timer_Tick(object sender, EventArgs e)
        {
            lblTarihSaat.Text = DateTime.Now.ToString("dd.MM.yyyy HH:mm:ss");
        }

        private void GenerateTransactionNumber()
        {
            lblSatisNo.Text = $"Satış No: {satisNo}";
        }

        private void TxtBarkod_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
            {
                e.Handled = true;
                ProcessBarcode();
            }
        }

        private void ProcessBarcode()
        {
            var barcode = txtBarkod.Text.Trim();
            if (string.IsNullOrEmpty(barcode)) return;

            var product = productService.GetAllActiveProducts()
                .FirstOrDefault(p => p.Barcode == barcode);

            if (product == null)
            {
                ShowStatus("Ürün bulunamadı.", true);
                txtBarkod.Clear();
                txtBarkod.Focus();
                return;
            }

            if (product.Stock < miktar)
            {
                ShowStatus($"Stok yetersiz. (Kalan: {product.Stock})", true);
                txtBarkod.Clear();
                txtBarkod.Focus();
                return;
            }

            AddProductToCart(product, miktar);
            txtBarkod.Clear();
            txtBarkod.Focus();
        }

        private void BtnAra_Click(object sender, EventArgs e)
        {
            ShowProductSearchDialog();
        }

        private void BtnFiyatGoster_Click(object sender, EventArgs e)
        {
            if (dgvSepet.SelectedRows.Count > 0)
            {
                var selectedRow = dgvSepet.SelectedRows[0];
                var productId = Convert.ToInt32(selectedRow.Cells["ProductId"].Value);
                var product = productService.GetProductById(productId);
                if (product != null)
                {
                    ShowProductDetailDialog(product);
                }
            }
            else
            {
                ShowStatus("Önce bir ürün seçin.", true);
            }
        }

        private void BtnYazdir_Click(object sender, EventArgs e)
        {
            // Test fişi yazdırma
            ShowStatus("Test fişi yazdırılıyor...", false);
        }

        private void BtnOdemeEkle_Click(object sender, EventArgs e)
        {
            // Parçalı ödeme paneline geçiş
            BtnParcali_Click(sender, e);
        }

        private void ShowProductSearchDialog()
        {
            var form = new Form
            {
                Text = "Ürün Arama",
                Size = new Size(500, 400),
                StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false,
                MinimizeBox = false
            };

            var searchBox = new TextBox
            {
                Location = new Point(10, 10),
                Size = new Size(300, 25),
                Font = new Font("Segoe UI", 12F),
                PlaceholderText = "Ürün adı veya barkod girin..."
            };

            var listBox = new ListBox
            {
                Location = new Point(10, 45),
                Size = new Size(460, 300),
                Font = new Font("Segoe UI", 11F)
            };

            searchBox.TextChanged += (s, e) =>
            {
                listBox.Items.Clear();
                var searchTerm = searchBox.Text.Trim();
                if (!string.IsNullOrEmpty(searchTerm))
                {
                    var products = productService.SearchProducts(searchTerm);
                    foreach (var product in products.Take(20))
                    {
                        listBox.Items.Add($"{product.Name} - {product.SalePrice:N2} ₺ (Stok: {product.Stock})");
                    }
                }
            };

            listBox.DoubleClick += (s, e) =>
            {
                if (listBox.SelectedIndex >= 0)
                {
                    var selectedText = listBox.SelectedItem.ToString();
                    var productName = selectedText.Split(" - ")[0];
                    var products = productService.SearchProducts(productName);
                    if (products.Count > 0)
                    {
                        AddProductToCart(products.First(), miktar);
                        form.Close();
                    }
                }
            };

            form.Controls.AddRange(new Control[] { searchBox, listBox });
            form.ShowDialog();
        }

        private void ShowProductDetailDialog(Product product)
        {
            var form = new Form
            {
                Text = "Ürün Detayı",
                Size = new Size(400, 300),
                StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false,
                MinimizeBox = false
            };

            var richTextBox = new RichTextBox
            {
                Location = new Point(10, 10),
                Size = new Size(360, 240),
                Font = new Font("Segoe UI", 11F),
                ReadOnly = true
            };

            richTextBox.Text = $@"Ürün Adı: {product.Name}
Barkod: {product.Barcode}
Birim Fiyat: {product.SalePrice:N2} ₺
Stok: {product.Stock}
Açıklama: {product.Description ?? "Açıklama yok"}";

            form.Controls.Add(richTextBox);
            form.ShowDialog();
        }

        private void SavePendingSale()
        {
            // Bekleyen satış kaydetme işlemi
            // TODO: Implement pending sale storage
        }

        private void ShowPendingSalesDialog()
        {
            // Bekleyen satışları listeleme
            ShowStatus("Bekleyen satışlar yükleniyor...", false);
            // TODO: Implement pending sales listing
        }

        private void AddProductToCart(Product product, int quantity)
        {
            if (product.Stock < quantity)
            {
                ShowStatus($"Stok yetersiz. (Kalan: {product.Stock})", true);
                return;
            }

            var existingItem = sepetItems.FirstOrDefault(item => item.ProductId == product.Id);
            if (existingItem != null)
            {
                existingItem.Quantity += quantity;
            }
            else
            {
                sepetItems.Add(new SaleItem
                {
                    ProductId = product.Id,
                    ProductName = product.Name,
                    Quantity = (decimal)quantity,
                    UnitPrice = product.SalePrice,
                    TotalPrice = product.SalePrice * quantity
                });
            }

            RefreshCart();
            ShowStatus($"{product.Name} sepete eklendi.", false);
        }

        private void RefreshCart()
        {
            dgvSepet.Rows.Clear();
            toplamTutar = 0;

            foreach (var item in sepetItems)
            {
                item.TotalPrice = item.UnitPrice * item.Quantity;
                toplamTutar += item.TotalPrice;

                dgvSepet.Rows.Add(
                    GetProductBarcode(item.ProductId),
                    item.ProductName,
                    item.Quantity,
                    item.UnitPrice.ToString("N2"),
                    item.TotalPrice.ToString("N2"),
                    item.ProductId,
                    "Sil",
                    "+",
                    "-"
                );
            }

            lblTutar.Text = toplamTutar.ToString("N2") + " ₺";
            
            CalculateChange();
            UpdateSatisYapButton();
        }

        private string GetProductBarcode(int productId)
        {
            var product = productService.GetProductById(productId);
            return product?.Barcode ?? "";
        }

        private void DgvSepet_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            if (e.ColumnIndex == dgvSepet.Columns["Sil"].Index)
            {
                RemoveItemFromCart(e.RowIndex);
            }
            else if (e.ColumnIndex == dgvSepet.Columns["Arttir"].Index)
            {
                IncreaseItemQuantity(e.RowIndex);
            }
            else if (e.ColumnIndex == dgvSepet.Columns["Azalt"].Index)
            {
                DecreaseItemQuantity(e.RowIndex);
            }
        }

        private void RemoveItemFromCart(int rowIndex)
        {
            if (rowIndex >= 0 && rowIndex < sepetItems.Count)
            {
                sepetItems.RemoveAt(rowIndex);
                RefreshCart();
            }
        }

        private void IncreaseItemQuantity(int rowIndex)
        {
            if (rowIndex >= 0 && rowIndex < sepetItems.Count)
            {
                var item = sepetItems[rowIndex];
                var product = productService.GetProductById(item.ProductId);
                if (product != null && product.Stock > (int)item.Quantity)
                {
                    item.Quantity += 1;
                    RefreshCart();
                }
                else
                {
                    ShowStatus("Stok yetersiz.", true);
                }
            }
        }

        private void DecreaseItemQuantity(int rowIndex)
        {
            if (rowIndex >= 0 && rowIndex < sepetItems.Count)
            {
                var item = sepetItems[rowIndex];
                if (item.Quantity > 1)
                {
                    item.Quantity -= 1;
                    RefreshCart();
                }
                else
                {
                    RemoveItemFromCart(rowIndex);
                }
            }
        }

        private void TxtOdenen_TextChanged(object sender, EventArgs e)
        {
            CalculateChange();
        }

        private void TxtKartTutar_TextChanged(object sender, EventArgs e)
        {
            ValidatePartialPayment();
        }

        private void TxtNakitTutar_TextChanged(object sender, EventArgs e)
        {
            ValidatePartialPayment();
        }

        private void ValidatePartialPayment()
        {
            if (odemeTipi == "Parçalı")
            {
                if (decimal.TryParse(txtKartTutar.Text.Replace(",", "."), out decimal kartTutar) &&
                    decimal.TryParse(txtNakitTutar.Text.Replace(",", "."), out decimal nakitTutar))
                {
                    var total = kartTutar + nakitTutar;
                    if (total != toplamTutar)
                    {
                        ShowStatus("Eksik/Taşan ödeme", true);
                    }
                    else
                    {
                        ShowStatus("Parçalı ödeme hazır", false);
                    }
                }
                UpdateSatisYapButton();
            }
        }

        private void UpdateSatisYapButton()
        {
            bool canSell = sepetItems.Count > 0;

            if (odemeTipi == "Nakit")
            {
                if (decimal.TryParse(txtOdenen.Text.Replace(",", "."), out decimal odenen))
                {
                    canSell = canSell && odenen >= toplamTutar;
                }
                else
                {
                    canSell = false;
                }
            }
            else if (odemeTipi == "Kart")
            {
                // Kredi kartı ödemesi - her zaman mümkün
                canSell = canSell;
            }
            else if (odemeTipi == "Şirket Kartı")
            {
                canSell = canSell && seciliKart != null && seciliKart.Bakiye >= toplamTutar;
            }

            btnSatisYap.Enabled = canSell;
            btnSatisYap.BackColor = canSell ? ColorTranslator.FromHtml("#198754") : ColorTranslator.FromHtml("#6C757D");
            
            btnSatisYapKaydet.Enabled = canSell;
            btnSatisYapKaydet.BackColor = canSell ? ColorTranslator.FromHtml("#0D6EFD") : ColorTranslator.FromHtml("#6C757D");
        }

        private void CalculateChange()
        {
            if (decimal.TryParse(txtOdenen.Text.Replace(",", "."), out decimal odenen))
            {
                var paraUstu = Math.Max(0, odenen - toplamTutar);
                lblParaUstu.Text = paraUstu.ToString("N2") + " ₺";
                lblParaUstu.ForeColor = paraUstu > 0 ? ColorTranslator.FromHtml("#198754") : Color.Black;
            }
            else
            {
                lblParaUstu.Text = "0,00 ₺";
            }
            
            UpdateSatisYapButton();
        }

        private void BtnNakit_Click(object sender, EventArgs e)
        {
            odemeTipi = "Nakit";
            UpdatePaymentButtonStates(btnNakit);
            panelKart.Visible = false;
            panelParcali.Visible = false;
            ShowStatus("Nakit ödeme seçildi.", false);
        }

        private void BtnSirketKarti_Click(object sender, EventArgs e)
        {
            odemeTipi = "Kart";
            UpdatePaymentButtonStates(btnSirketKarti);
            panelKart.Visible = false;
            panelParcali.Visible = false;
            ShowStatus("Kredi kartı ödeme seçildi.", false);
        }

        private void BtnParcali_Click(object sender, EventArgs e)
        {
            odemeTipi = "Şirket Kartı";
            UpdatePaymentButtonStates(btnParcali);
            panelKart.Visible = true;
            panelParcali.Visible = false;
            seciliKart = null;
            lblKartSahibi.Text = "Kart Sahibi: ";
            lblKartBakiye.Text = "Bakiye: 0,00 ₺";
            ShowStatus("Şirket kartı ödeme seçildi. Kartı okutun.", false);
        }

        private void UpdatePaymentButtonStates(Button selectedButton)
        {
            // Tüm ödeme butonlarını gri yap
            btnNakit.BackColor = ColorTranslator.FromHtml("#6C757D");
            btnSirketKarti.BackColor = ColorTranslator.FromHtml("#6C757D");
            btnParcali.BackColor = ColorTranslator.FromHtml("#6C757D");

            // Seçili butonu yeşil yap
            selectedButton.BackColor = ColorTranslator.FromHtml("#198754");
        }

        private async void BtnKartiOkut_Click(object sender, EventArgs e)
        {
            var (success, card, error) = await CardService.ReadCardOrErrorAsync();
            if (!success)
            {
                ShowStatus(error ?? "Kart okunamadı. Lütfen tekrar okutun.", true);
                return;
            }

            if (!card.AktifMi)
            {
                ShowStatus("Kart pasif durumda.", true);
                return;
            }

            if (card.Bakiye < toplamTutar)
            {
                ShowStatus("Yetersiz bakiye.", true);
                return;
            }

            seciliKart = card;
            lblKartSahibi.Text = $"Kart Sahibi: {card.SahipAdi ?? "Bilinmiyor"}";
            lblKartBakiye.Text = $"Bakiye: {card.Bakiye:N2} ₺";
            ShowStatus("Kart okutuldu. Satış yapabilirsiniz.", false);
        }

        private async void BtnKartiOkutParcali_Click(object sender, EventArgs e)
        {
            var (success, card, error) = await CardService.ReadCardOrErrorAsync();
            if (!success)
            {
                ShowStatus(error ?? "Kart okunamadı. Lütfen tekrar okutun.", true);
                return;
            }

            if (!card.AktifMi)
            {
                ShowStatus("Kart pasif durumda.", true);
                return;
            }

            seciliKart = card;
            ShowStatus("Kart okutuldu. Tutarları girin.", false);
        }

        private async void BtnSatisYap_Click(object sender, EventArgs e)
        {
            if (sepetItems.Count == 0)
            {
                ShowStatus("Sepet boş.", true);
                return;
            }

            // Nakit seçiliyse otomatik olarak toplam tutarı ödenen olarak ayarla
            if (odemeTipi == "Nakit")
            {
                txtOdenen.Text = toplamTutar.ToString("N2");
            }

            if (odemeTipi == "Nakit")
            {
                if (!decimal.TryParse(txtOdenen.Text, out decimal odenen) || odenen < toplamTutar)
                {
                    ShowStatus("Ödeme tutarı, toplamdan küçük olamaz.", true);
                    return;
                }
            }
            else if (odemeTipi == "Kart")
            {
                // Kredi kartı ödemesi - doğrudan tamamla
            }
            else if (odemeTipi == "Şirket Kartı")
            {
                if (seciliKart == null)
                {
                    ShowStatus("Önce kartı okutun.", true);
                    return;
                }
                if (seciliKart.Bakiye < toplamTutar)
                {
                    ShowStatus("Yetersiz bakiye.", true);
                    return;
                }
            }

            await CompleteSale();
        }

        private async void BtnSatisYapKaydet_Click(object sender, EventArgs e)
        {
            if (sepetItems.Count == 0)
            {
                ShowStatus("Sepet boş.", true);
                return;
            }

            // Nakit seçiliyse otomatik olarak toplam tutarı ödenen olarak ayarla
            if (odemeTipi == "Nakit")
            {
                txtOdenen.Text = toplamTutar.ToString("N2");
            }

            if (odemeTipi == "Nakit")
            {
                if (!decimal.TryParse(txtOdenen.Text, out decimal odenen) || odenen < toplamTutar)
                {
                    ShowStatus("Ödeme tutarı, toplamdan küçük olamaz.", true);
                    return;
                }
            }
            else if (odemeTipi == "Kart")
            {
                // Kredi kartı ödemesi - doğrudan tamamla
            }
            else if (odemeTipi == "Şirket Kartı")
            {
                if (seciliKart == null)
                {
                    ShowStatus("Önce kartı okutun.", true);
                    return;
                }
                if (seciliKart.Bakiye < toplamTutar)
                {
                    ShowStatus("Yetersiz bakiye.", true);
                    return;
                }
            }

            await CompleteSaleAndPrint();
        }

        private async Task CompleteSale(bool saveToFile = false)
        {
            try
            {
                ShowStatus("Satış işlemi başlatılıyor...", false);
                
                // Validation
                if (sepetItems == null || !sepetItems.Any())
                {
                    ShowStatus("Sepet boş. Satış yapılamaz.", true);
                    return;
                }

                var receiptNumber = await salesService.GenerateReceiptNumberAsync();
                if (string.IsNullOrEmpty(receiptNumber))
                {
                    ShowStatus("Fiş numarası oluşturulamadı.", true);
                    return;
                }

                var sale = new Sale
                {
                    ReceiptNumber = receiptNumber,
                    UserId = currentUser.Id,
                    TotalAmount = toplamTutar,
                    NetAmount = toplamTutar,
                    PaymentType = odemeTipi,
                    SaleDate = DateTime.Now,
                    Status = "Completed",
                    IsActive = true
                };

                if (odemeTipi == "Şirket Kartı" && seciliKart != null)
                {
                    sale.CardId = seciliKart.Id;
                    sale.CardAmount = toplamTutar;
                    sale.PaidAmount = toplamTutar;
                }
                else if (odemeTipi == "Nakit")
                {
                    if (!decimal.TryParse(txtOdenen.Text, out var odenenTutar))
                    {
                        ShowStatus("Ödenen tutar geçerli değil.", true);
                        return;
                    }
                    sale.PaidAmount = odenenTutar;
                    sale.ChangeAmount = odenenTutar - toplamTutar;
                }
                else if (odemeTipi == "Kart")
                {
                    sale.PaidAmount = toplamTutar;
                    sale.ChangeAmount = 0;
                }

                ShowStatus("Satış veritabanına kaydediliyor...", false);
                
                var (success, saleId, error) = await salesService.CreateSaleAsync(sale, sepetItems);
                if (success)
                {
                    ShowStatus($"Satış tamamlandı. Fiş No: {receiptNumber}", false);
                    
                    // Eğer kaydet seçeneği seçildiyse dosyaya kaydet
                    if (saveToFile)
                    {
                        ShowStatus("Satış dosyaya kaydediliyor...", false);
                        await SaveSaleToFile(sale, sepetItems);
                    }
                    
                    ClearCart();
                    GenerateTransactionNumber();
                    satisNo++; // Satış numarasını artır
                }
                else
                {
                    ShowStatus($"Veritabanı hatası: {error ?? "Bilinmeyen hata"}", true);
                }
            }
            catch (Exception ex)
            {
                ShowStatus($"Satış hatası: {ex.Message}", true);
                // Log the full exception for debugging
                System.Diagnostics.Debug.WriteLine($"Sales Error: {ex}");
            }
        }

        private async Task CompleteSaleAndPrint()
        {
            try
            {
                ShowStatus("Satış işlemi başlatılıyor...", false);
                
                // Validation
                if (sepetItems == null || !sepetItems.Any())
                {
                    ShowStatus("Sepet boş. Satış yapılamaz.", true);
                    return;
                }

                var receiptNumber = await salesService.GenerateReceiptNumberAsync();
                if (string.IsNullOrEmpty(receiptNumber))
                {
                    ShowStatus("Fiş numarası oluşturulamadı.", true);
                    return;
                }

                var sale = new Sale
                {
                    ReceiptNumber = receiptNumber,
                    UserId = currentUser.Id,
                    TotalAmount = toplamTutar,
                    NetAmount = toplamTutar,
                    PaymentType = odemeTipi,
                    SaleDate = DateTime.Now,
                    Status = "Completed",
                    IsActive = true
                };

                if (odemeTipi == "Şirket Kartı" && seciliKart != null)
                {
                    sale.CardId = seciliKart.Id;
                    sale.CardAmount = toplamTutar;
                    sale.PaidAmount = toplamTutar;
                }
                else if (odemeTipi == "Nakit")
                {
                    if (!decimal.TryParse(txtOdenen.Text, out var odenenTutar))
                    {
                        ShowStatus("Ödenen tutar geçerli değil.", true);
                        return;
                    }
                    sale.PaidAmount = odenenTutar;
                    sale.ChangeAmount = odenenTutar - toplamTutar;
                }
                else if (odemeTipi == "Kart")
                {
                    sale.PaidAmount = toplamTutar;
                    sale.ChangeAmount = 0;
                }

                ShowStatus("Satış veritabanına kaydediliyor...", false);
                
                var (success, saleId, error) = await salesService.CreateSaleAsync(sale, sepetItems);
                if (success)
                {
                    ShowStatus($"Satış tamamlandı. Fiş No: {receiptNumber}", false);
                    
                    // Fişi yazdır
                    ShowStatus("Fiş yazdırılıyor...", false);
                    await PrintReceipt(sale, sepetItems);
                    
                    ClearCart();
                    GenerateTransactionNumber();
                    satisNo++; // Satış numarasını artır
                }
                else
                {
                    ShowStatus($"Veritabanı hatası: {error ?? "Bilinmeyen hata"}", true);
                }
            }
            catch (Exception ex)
            {
                ShowStatus($"Satış hatası: {ex.Message}", true);
                // Log the full exception for debugging
                System.Diagnostics.Debug.WriteLine($"Sales Error: {ex}");
            }
        }

        private async Task PrintReceipt(Sale sale, List<SaleItem> items)
        {
            try
            {
                // PrintService kullanarak fişi yazdır
                var receiptData = new
                {
                    ReceiptNumber = sale.ReceiptNumber,
                    SaleDate = sale.SaleDate,
                    Cashier = currentUser.Username,
                    PaymentType = sale.PaymentType,
                    Items = items,
                    TotalAmount = sale.TotalAmount,
                    PaidAmount = sale.PaidAmount,
                    ChangeAmount = sale.ChangeAmount
                };

                var printResult = await PrintService.PrintReceiptAsync(receiptData);
                if (printResult)
                {
                    ShowStatus("Fiş başarıyla yazdırıldı.", false);
                }
                else
                {
                    ShowStatus("Fiş yazdırma başarısız. Dosyaya kaydedildi.", true);
                    // Yazdırma başarısızsa dosyaya kaydet
                    await SaveSaleToFile(sale, items);
                }
            }
            catch (Exception ex)
            {
                ShowStatus($"Yazdırma hatası: {ex.Message}", true);
                // Hata durumunda dosyaya kaydet
                await SaveSaleToFile(sale, items);
            }
        }

        private async Task SaveSaleToFile(Sale sale, List<SaleItem> items)
        {
            try
            {
                var fileName = $"Satis_{DateTime.Now:yyyyMMdd_HHmmss}.txt";
                var filePath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Desktop), fileName);
                
                using (var writer = new StreamWriter(filePath, false, Encoding.UTF8))
                {
                    await writer.WriteLineAsync("=== SATIŞ FİŞİ ===");
                    await writer.WriteLineAsync($"Fiş No: {sale.ReceiptNumber}");
                    await writer.WriteLineAsync($"Tarih: {sale.SaleDate:dd.MM.yyyy HH:mm:ss}");
                    await writer.WriteLineAsync($"Kasiyer: {currentUser.Username}");
                    await writer.WriteLineAsync($"Ödeme Tipi: {sale.PaymentType}");
                    await writer.WriteLineAsync("==================");
                    await writer.WriteLineAsync();
                    
                    foreach (var item in items)
                    {
                        await writer.WriteLineAsync($"{item.ProductName} x{item.Quantity} = {item.TotalPrice:N2} ₺");
                    }
                    
                    await writer.WriteLineAsync("==================");
                    await writer.WriteLineAsync($"TOPLAM: {sale.TotalAmount:N2} ₺");
                    await writer.WriteLineAsync($"ÖDENEN: {sale.PaidAmount:N2} ₺");
                    if (sale.ChangeAmount > 0)
                    {
                        await writer.WriteLineAsync($"PARA ÜSTÜ: {sale.ChangeAmount:N2} ₺");
                    }
                    await writer.WriteLineAsync("==================");
                }
                
                ShowStatus($"Satış dosyaya kaydedildi: {fileName}", false);
            }
            catch (Exception ex)
            {
                ShowStatus($"Dosya kaydetme hatası: {ex.Message}", true);
            }
        }

        private void BtnIptal_Click(object sender, EventArgs e)
        {
            if (sepetItems.Count > 0)
            {
                var result = MessageBox.Show("Sepeti temizlemek istediğinizden emin misiniz?", "İptal", 
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (result == DialogResult.Yes)
                {
                    ClearCart();
                }
            }
        }

        private void BtnSatisBeklet_Click(object sender, EventArgs e)
        {
            if (sepetItems.Count == 0)
            {
                ShowStatus("Sepet boş.", true);
                return;
            }

            // Bekleyen satış kaydetme işlemi
            ShowStatus("İşlem beklemeye alındı.", false);
            // TODO: Bekleyen satışları kaydetme implementasyonu
        }

        private void BtnBekleyenCagir_Click(object sender, EventArgs e)
        {
            // Bekleyen satışları listeleme
            ShowStatus("Bekleyen satışlar yükleniyor...", false);
            // TODO: Bekleyen satışları listeleme implementasyonu
        }

        private void SatisEkraniForm_KeyDown(object sender, KeyEventArgs e)
        {
            switch (e.KeyCode)
            {
                case Keys.Enter:
                    if (txtBarkod.Focused)
                        ProcessBarcode();
                    else if (btnSatisYap.Enabled)
                        btnSatisYap.PerformClick();
                    break;
                case Keys.F1:
                    btnNakit.PerformClick();
                    break;
                case Keys.F2:
                    btnSirketKarti.PerformClick();
                    break;
                case Keys.F3:
                    btnParcali.PerformClick();
                    break;
                case Keys.Delete:
                    if (dgvSepet.SelectedRows.Count > 0)
                        RemoveItemFromCart(dgvSepet.SelectedRows[0].Index);
                    break;
                case Keys.Escape:
                    btnIptal.PerformClick();
                    break;
            }

            if (e.Control)
            {
                switch (e.KeyCode)
                {
                    case Keys.B:
                        btnSatisBeklet.PerformClick();
                        break;
                    case Keys.R:
                        btnBekleyenCagir.PerformClick();
                        break;
                }
            }
        }

        private void ShowStatus(string message, bool isError)
        {
            lblDurum.Text = message;
            lblDurum.ForeColor = isError ? ColorTranslator.FromHtml("#DC3545") : ColorTranslator.FromHtml("#198754");
        }

        private void ClearCart()
        {
            sepetItems.Clear();
            miktar = 1;
            txtMiktar.Text = "1";
            RefreshCart();
            txtOdenen.Text = "0,00";
            panelKart.Visible = false;
            panelParcali.Visible = false;
            seciliKart = null;
            odemeTipi = "Nakit";
            UpdatePaymentButtonStates(btnNakit);
            ShowStatus("Hazır", false);
            txtBarkod.Focus();
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            timer?.Stop();
            base.OnFormClosing(e);
        }

        private void CheckDatabaseHealth()
        {
            try
            {
                // Test database connection
                var testProduct = context.Products.FirstOrDefault();
                if (testProduct == null)
                {
                    // If no products exist, try to initialize database
                    DatabaseSetup.InitializeDatabase();
                }
                
                // Test sales service
                var testReceipt = salesService.GenerateReceiptNumberAsync().Result;
                if (string.IsNullOrEmpty(testReceipt))
                {
                    MessageBox.Show("Veritabanı bağlantısında sorun var. Lütfen uygulamayı yeniden başlatın.", 
                        "Veritabanı Hatası", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }

                // Test database connection
                var connectionTest = salesService.TestDatabaseConnectionAsync().Result;
                if (!connectionTest)
                {
                    MessageBox.Show("Veritabanı bağlantısı başarısız. Lütfen uygulamayı yeniden başlatın.", 
                        "Veritabanı Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Veritabanı bağlantı hatası: {ex.Message}\n\nLütfen uygulamayı yeniden başlatın.", 
                    "Veritabanı Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}

