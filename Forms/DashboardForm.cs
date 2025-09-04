using MarketOtomasyon.Data;
using MarketOtomasyon.Models;
using MarketOtomasyon.Services;
using System.Data;
using Microsoft.EntityFrameworkCore;

namespace MarketOtomasyon.Forms
{
    public partial class DashboardForm : Form
    {
        private User currentUser;
        private MarketDbContext context;

        // Dashboard bileşenleri
        private Panel mainPanel;
        private Panel headerPanel;
        private Panel sidebarPanel;
        private Panel contentPanel;
        private Panel statsPanel;
        // private Panel recentSalesPanel; // Kaldırıldı
        // private Panel stockAlertsPanel; // Kaldırıldı
        // private Panel quickActionsPanel; // Kaldırıldı
        // private Panel notificationsPanel; // Kaldırıldı

        // Header bileşenleri
        private Label lblWelcome;
        private Label lblDateTime;
        private Button btnLogout;
        private Button btnSettings;

        // Sidebar bileşenleri
        private Button btnDashboard;
        private Button btnPOS;
        private Button btnProducts;
        private Button btnStock;

        private Button btnReports;
        private Button btnCards;
        private Button btnUsers;
        private Button btnLogs;

        // İstatistik kartları
        private Panel cardTodaySales;
        private Panel cardTotalProducts;
        private Panel cardStockValue;
        private Panel cardStockCost;
        private Panel cardProfitMargin;
        // private Panel cardLowStock; // Kaldırıldı
        // private Panel cardProductVariety; // Kaldırıldı
        // private Panel cardTodayMovements; // Kaldırıldı
        // private Panel cardWeeklyMovements; // Kaldırıldı
        // private Panel cardActiveProducts; // Kaldırıldı
        // private Panel cardMonthlyTrend; // Kaldırıldı
        // private Panel cardCategoryDistribution; // Kaldırıldı
        // private Panel cardPopularCategories; // Kaldırıldı
        // private Panel cardPriceChanges; // Kaldırıldı


        // Hızlı erişim butonları - Kaldırıldı
        // private Button btnQuickPOS;
        // private Button btnQuickProduct;
        // private Button btnQuickStock;
        // private Button btnQuickReport;

        // Timer
        private System.Windows.Forms.Timer timer;

        public DashboardForm(User user)
        {
            currentUser = user;
            context = new MarketDbContext();
            InitializeComponent();
            
            // UI bileşenlerini oluştur
            CreateMainLayout();
            CreateHeader();
            CreateSidebar();
            CreateContent();
            CreateStatsCards();
            // CreateQuickActions(); // Kaldırıldı
            // CreateNotifications(); // Kaldırıldı
            
            // Event handler'ları bağla
            BindEventHandlers();
            
            // Verileri yükle
            LoadDashboardData();
            StartTimer();
        }

        private void InitializeComponent()
        {
            SuspendLayout();
            // 
            // DashboardForm
            // 
            ClientSize = new Size(1384, 861);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Name = "DashboardForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Market Otomasyon - Dashboard";
            WindowState = FormWindowState.Maximized;
            Load += DashboardForm_Load;
            ResumeLayout(false);
        }

        private void CreateMainLayout()
        {
            mainPanel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.FromArgb(240, 240, 240)
            };

            headerPanel = new Panel
            {
                Dock = DockStyle.Top,
                Height = 80,
                BackColor = Color.FromArgb(52, 73, 94),
                Padding = new Padding(20)
            };

            sidebarPanel = new Panel
            {
                Dock = DockStyle.Left,
                Width = 250,
                BackColor = Color.FromArgb(44, 62, 80),
                Padding = new Padding(10)
            };

            contentPanel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.FromArgb(240, 240, 240),
                Padding = new Padding(20),
                AutoScroll = true
            };

            this.Controls.Add(mainPanel);
            mainPanel.Controls.Add(headerPanel);
            mainPanel.Controls.Add(sidebarPanel);
            mainPanel.Controls.Add(contentPanel);
        }

        private void CreateHeader()
        {
            lblWelcome = new Label
            {
                Text = $"Hoş Geldiniz, {currentUser.Username}",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                Location = new Point(20, 20),
                AutoSize = true
            };

            lblDateTime = new Label
            {
                Text = DateTime.Now.ToString("dddd, dd MMMM yyyy HH:mm"),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10),
                Location = new Point(20, 50),
                AutoSize = true
            };

            btnSettings = new Button
            {
                Text = "⚙️ Ayarlar",
                Size = new Size(100, 35),
                Location = new Point(headerPanel.Width - 220, 20),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(52, 152, 219),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                Cursor = Cursors.Hand
            };

            btnLogout = new Button
            {
                Text = "🚪 Çıkış",
                Size = new Size(100, 35),
                Location = new Point(headerPanel.Width - 110, 20),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(231, 76, 60),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                Cursor = Cursors.Hand
            };

            headerPanel.Controls.Add(lblWelcome);
            headerPanel.Controls.Add(lblDateTime);
            headerPanel.Controls.Add(btnSettings);
            headerPanel.Controls.Add(btnLogout);
        }

        private void CreateSidebar()
        {
            int buttonHeight = 45;
            int spacing = 10;
            int startY = 20;

            btnDashboard = CreateSidebarButton("📊 Dashboard", startY);
            startY += buttonHeight + spacing;

            btnPOS = CreateSidebarButton("🛒 POS", startY);
            startY += buttonHeight + spacing;

            btnProducts = CreateSidebarButton("📦 Ürünler", startY);
            startY += buttonHeight + spacing;

            btnStock = CreateSidebarButton("📋 Stok", startY);
            startY += buttonHeight + spacing;

            btnReports = CreateSidebarButton("📈 Raporlar", startY);
            startY += buttonHeight + spacing;

            btnCards = CreateSidebarButton("💳 Kartlar", startY);
            startY += buttonHeight + spacing;

            if (currentUser.Role == "Admin")
            {
                btnUsers = CreateSidebarButton("👤 Kullanıcılar", startY);
                startY += buttonHeight + spacing;

                btnLogs = CreateSidebarButton("📝 Loglar", startY);
            }

            sidebarPanel.Controls.Add(btnDashboard);
            sidebarPanel.Controls.Add(btnPOS);
            sidebarPanel.Controls.Add(btnProducts);
            sidebarPanel.Controls.Add(btnStock);

            sidebarPanel.Controls.Add(btnReports);
            sidebarPanel.Controls.Add(btnCards);

            if (currentUser.Role == "Admin")
            {
                sidebarPanel.Controls.Add(btnUsers);
                sidebarPanel.Controls.Add(btnLogs);
            }

            // Dashboard butonunu aktif yap
            btnDashboard.BackColor = Color.FromArgb(52, 152, 219);
        }

        private Button CreateSidebarButton(string text, int y)
        {
            return new Button
            {
                Text = text,
                Size = new Size(230, 45),
                Location = new Point(10, y),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(44, 62, 80),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(15, 0, 0, 0),
                Cursor = Cursors.Hand,
                Tag = text
            };
        }

        private void CreateContent()
        {
            // Ana container panel
            var mainContentPanel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.Transparent,
                Padding = new Padding(20),
                AutoScroll = true
            };

            // İstatistik kartları paneli - Ortalanmış
            statsPanel = new Panel
            {
                Location = new Point(20, 100),
                Size = new Size(1200, 200),
                BackColor = Color.Transparent
            };

            mainContentPanel.Controls.Add(statsPanel);
            contentPanel.Controls.Add(mainContentPanel);

            // Panel boyutlarını güncelle
            mainContentPanel.Resize += (sender, e) => UpdatePanelSizes(mainContentPanel);

            // İlk boyut güncellemesi
            UpdatePanelSizes(mainContentPanel);
        }

        private void UpdatePanelSizes(Panel mainPanel)
        {
            int panelWidth = mainPanel.Width - 80; // Daha fazla margin

            if (statsPanel != null)
            {
                statsPanel.Size = new Size(panelWidth, 200);
                // Kartları ortala
                int centerX = (panelWidth - 1200) / 2;
                if (centerX < 0) centerX = 40; // Minimum margin
                statsPanel.Location = new Point(centerX, 100);
                ArrangeStatCards();
            }
        }

        private void CreateStatsCards()
        {
            // Sadece istenen kartlar
            cardTodaySales = CreateStatCard("Bugünkü Satışlar", "₺0", "📈", Color.FromArgb(46, 204, 113), 0);
            cardTotalProducts = CreateStatCard("Toplam Ürün", "0", "📦", Color.FromArgb(52, 152, 219), 0);
            cardStockValue = CreateStatCard("Stok Değeri", "₺0", "💰", Color.FromArgb(155, 89, 182), 0);
            cardStockCost = CreateStatCard("Stok Maliyeti", "₺0", "💸", Color.FromArgb(230, 126, 34), 0);
            cardProfitMargin = CreateStatCard("Kar Marjı Analizi", "₺0", "💎", Color.FromArgb(52, 152, 219), 0);

            // Kartları statsPanel'e ekle
            statsPanel.Controls.Add(cardTodaySales);
            statsPanel.Controls.Add(cardTotalProducts);
            statsPanel.Controls.Add(cardStockValue);
            statsPanel.Controls.Add(cardStockCost);
            statsPanel.Controls.Add(cardProfitMargin);

            // Kartları yeniden konumlandır
            ArrangeStatCards();
        }

        private void ArrangeStatCards()
        {
            if (statsPanel == null) return;

            int panelWidth = statsPanel.Width;
            int cardWidth = 220; // Kart genişliğini azalt
            int cardHeight = 120;
            int spacing = 15; // Aralığı azalt
            int cardsPerRow = 5; // Her satırda 5 kart

            // Tek satır - Tüm kartlar
            int startX = 20;
            int startY = 20;

            if (cardTodaySales != null)
                cardTodaySales.Location = new Point(startX, startY);
            if (cardTotalProducts != null)
                cardTotalProducts.Location = new Point(startX + cardWidth + spacing, startY);
            if (cardStockValue != null)
                cardStockValue.Location = new Point(startX + (cardWidth + spacing) * 2, startY);
            if (cardStockCost != null)
                cardStockCost.Location = new Point(startX + (cardWidth + spacing) * 3, startY);
            if (cardProfitMargin != null)
                cardProfitMargin.Location = new Point(startX + (cardWidth + spacing) * 4, startY);

            // Panel boyutunu güncelle
            int totalWidth = (cardWidth * cardsPerRow) + (spacing * (cardsPerRow - 1)) + 40;
            statsPanel.Size = new Size(Math.Max(panelWidth, totalWidth), cardHeight + 40);
        }

        private Panel CreateStatCard(string title, string value, string icon, Color color, int x)
        {
            var card = new Panel
            {
                Size = new Size(220, 120), // Boyutu küçült
                Location = new Point(x, 0),
                BackColor = Color.White,
                BorderStyle = BorderStyle.None
            };

            var lblIcon = new Label
            {
                Text = icon,
                Font = new Font("Segoe UI", 20), // Font boyutunu küçült
                Location = new Point(15, 15), // Konumu ayarla
                AutoSize = true,
                ForeColor = Color.FromArgb(200, 200, 200) // Hafif gri ton
            };

            var lblValue = new Label
            {
                Text = value,
                Font = new Font("Segoe UI", 16, FontStyle.Bold), // Font boyutunu küçült
                ForeColor = color,
                Location = new Point(15, 45), // Konumu ayarla
                AutoSize = true
            };

            var lblTitle = new Label
            {
                Text = title,
                Font = new Font("Segoe UI", 8, FontStyle.Bold), // Font boyutunu küçült
                ForeColor = Color.FromArgb(100, 100, 100), // Daha koyu gri
                Location = new Point(15, 95), // Konumu ayarla
                AutoSize = true
            };

            card.Controls.Add(lblIcon);
            card.Controls.Add(lblValue);
            card.Controls.Add(lblTitle);

            // Gölge efekti
            card.Paint += (sender, e) =>
            {
                ControlPaint.DrawBorder(e.Graphics, card.ClientRectangle,
                    Color.LightGray, 1, ButtonBorderStyle.Solid,
                    Color.LightGray, 1, ButtonBorderStyle.Solid,
                    Color.LightGray, 1, ButtonBorderStyle.Solid,
                    Color.LightGray, 1, ButtonBorderStyle.Solid);
            };

            return card;
        }

        // private void CreateQuickActions() // Kaldırıldı
        // {
        //     var lblTitle = new Label
        //     {
        //         Text = "Hızlı Erişim",
        //         Font = new Font("Segoe UI", 14, FontStyle.Bold),
        //         ForeColor = Color.FromArgb(52, 73, 94),
        //         Location = new Point(0, 0),
        //         AutoSize = true
        //     };

        //     int buttonWidth = 230;
        //     int buttonHeight = 40;
        //     int spacing = 10;
        //     int startX = 0;
        //     int startY = 40;

        //     var btnQuickPOS = CreateQuickActionButton("🛒 POS Aç", Color.FromArgb(46, 204, 113), startX, startY);
        //     startY += buttonHeight + spacing;

        //     var btnQuickProduct = CreateQuickActionButton("📦 Ürün Ekle", Color.FromArgb(52, 152, 219), startX, startY);
        //     startY += buttonHeight + spacing;

        //     var btnQuickStock = CreateQuickActionButton("📋 Stok Kontrol", Color.FromArgb(230, 126, 34), startX, startY);
        //     startY += buttonHeight + spacing;

        //     var btnQuickReport = CreateQuickActionButton("📈 Rapor Görüntüle", Color.FromArgb(155, 89, 182), startX, startY);

        //     quickActionsPanel.Controls.Add(lblTitle);
        //     quickActionsPanel.Controls.Add(btnQuickPOS);
        //     quickActionsPanel.Controls.Add(btnQuickProduct);
        //     quickActionsPanel.Controls.Add(btnQuickStock);
        //     quickActionsPanel.Controls.Add(btnQuickReport);

        //     // Event handlers
        //     btnQuickPOS.Click += (s, e) => BtnPOS_Click(s, e);
        //     btnQuickProduct.Click += (s, e) => BtnProducts_Click(s, e);
        //     btnQuickStock.Click += (s, e) => BtnStock_Click(s, e);
        //     btnQuickReport.Click += (s, e) => BtnReports_Click(s, e);
        // }

        // private void CreateNotifications() // Kaldırıldı
        // {
        //     var lblTitle = new Label
        //     {
        //         Text = "Bildirimler",
        //         Font = new Font("Segoe UI", 14, FontStyle.Bold),
        //         ForeColor = Color.FromArgb(52, 73, 94),
        //         Location = new Point(0, 0),
        //         AutoSize = true
        //     };

        //     var listBox = new ListBox
        //     {
        //         Location = new Point(0, 40),
        //         Size = new Size(250, 150),
        //         Font = new Font("Segoe UI", 9),
        //         BorderStyle = BorderStyle.FixedSingle,
        //         BackColor = Color.White
        //     };

        //     // Örnek bildirimler
        //     listBox.Items.Add("✅ Sistem güncel");
        //     listBox.Items.Add("📦 5 ürün stokta az");
        //     listBox.Items.Add("💰 Bugün ₺1,250 satış");
        //     listBox.Items.Add("👤 Yeni kullanıcı girişi");
        //     listBox.Items.Add("📊 Rapor hazır");

        //     notificationsPanel.Controls.Add(lblTitle);
        //     notificationsPanel.Controls.Add(listBox);
        // }

        // private Button CreateQuickActionButton(string text, Color color, int x, int y) // Kaldırıldı
        // {
        //     return new Button
        //     {
        //         Text = text,
        //         Size = new Size(230, 40),
        //         Location = new Point(x, y),
        //         FlatStyle = FlatStyle.Flat,
        //         BackColor = color,
        //         ForeColor = Color.White,
        //         Font = new Font("Segoe UI", 10, FontStyle.Bold),
        //         Cursor = Cursors.Hand
        //     };
        // }
        // {
        //     var lblTitle = new Label
        //     {
        //         Text = "Hızlı Erişim",
        //         Font = new Font("Segoe UI", 14, FontStyle.Bold),
        //         ForeColor = Color.FromArgb(52, 73, 94),
        //         Location = new Point(0, 0),
        //         AutoSize = true
        //     };

        //     int buttonWidth = 200;
        //     int buttonHeight = 50;
        //     int spacing = 20;
        //     int startX = 0;
        //     int startY = 40;

        //     btnQuickPOS = CreateQuickActionButton("🛒 POS Aç", Color.FromArgb(46, 204, 113), startX, startY);
        //     startX += buttonWidth + spacing;

        //     btnQuickProduct = CreateQuickActionButton("📦 Ürün Ekle", Color.FromArgb(52, 152, 219), startX, startY);
        //     startX += buttonWidth + spacing;

        //     btnQuickProduct = CreateQuickActionButton("📋 Stok Kontrol", Color.FromArgb(230, 126, 34), startX, startY);
        //     startX += buttonWidth + spacing;

        //     btnQuickReport = CreateQuickActionButton("📈 Rapor Görüntüle", Color.FromArgb(155, 89, 182), startX, startY);

        //     quickActionsPanel.Controls.Add(lblTitle);
        //     quickActionsPanel.Controls.Add(btnQuickPOS);
        //     quickActionsPanel.Controls.Add(btnQuickProduct);
        //     quickActionsPanel.Controls.Add(btnQuickStock);
        //     quickActionsPanel.Controls.Add(btnQuickReport);

        //     // Butonları ortala
        //     ArrangeQuickActionButtons();
        // }

        // private void ArrangeQuickActionButtons() // Kaldırıldı
        // {
        //     if (quickActionsPanel == null) return;

        //     int panelWidth = quickActionsPanel.Width;
        //     int buttonWidth = 200;
        //     int buttonHeight = 50;
        //     int spacing = 20;
        //     int totalButtonsWidth = (buttonWidth * 4) + (spacing * 3);

        //     // Butonları ortala
        //     int startX = (panelWidth - totalButtonsWidth) / 2;
        //     if (startX < 0) startX = 20; // Minimum margin

        //     if (btnQuickPOS != null)
        //         btnQuickPOS.Location = new Point(startX, 40);

        //     if (btnQuickProduct != null)
        //         btnQuickProduct.Location = new Point(startX + buttonWidth + spacing, 40);

        //     if (btnQuickStock != null)
        //         btnQuickStock.Location = new Point(startX + (buttonWidth + spacing) * 2, 40);

        //     if (btnQuickReport != null)
        //         btnQuickReport.Location = new Point(startX + (buttonWidth + spacing) * 3, 40);

        //     // Panel boyutunu güncelle
        //     quickActionsPanel.Size = new Size(Math.Max(panelWidth, totalButtonsWidth + 40), 120);
        // }

        // private Button CreateQuickActionButton(string text, Color color, int x, int y) // Kaldırıldı
        // {
        //     return new Button
        //     {
        //         Text = text,
        //         Size = new Size(200, 50),
        //         Location = new Point(x, y),
        //         FlatStyle = FlatStyle.Flat,
        //         BackColor = color,
        //         ForeColor = Color.White,
        //         Font = new Font("Segoe UI", 11, FontStyle.Bold),
        //         Cursor = Cursors.Hand
        //     };
        // }



        private void LoadDashboardData()
        {
            try
            {
                // Panel'ların oluşturulduğundan emin ol
                if (cardTodaySales == null || cardTotalProducts == null || cardStockValue == null)
                {
                    Console.WriteLine("Stat kartları henüz oluşturulmamış");
                    return;
                }

                // Bugünkü satışlar
                var todaySales = 0m;
                try
                {
                    var today = DateTime.Today;
                    todaySales = context.Sales
                        .Where(s => s.SaleDate.Date == today && s.Status == "Completed")
                        .Sum(s => s.NetAmount);
                }
                catch
                {
                    // Sales tablosu henüz oluşturulmamış olabilir
                }
                UpdateStatCard(cardTodaySales, "₺" + todaySales.ToString("N2"));

                // Toplam ürün sayısı
                var totalProducts = 0;
                try
                {
                    totalProducts = context.Products.Count(p => p.IsActive);
                }
                catch
                {
                    // Products tablosu henüz oluşturulmamış olabilir
                }
                UpdateStatCard(cardTotalProducts, totalProducts.ToString());

                // Stok Değeri
                var stockValue = 0m;
                try
                {
                    stockValue = context.Products
                        .Where(p => p.IsActive)
                        .Sum(p => p.Stock * p.SalePrice);
                }
                catch
                {
                    // Products tablosu henüz oluşturulmamış olabilir
                }
                UpdateStatCard(cardStockValue, "₺" + stockValue.ToString("N2"));

                // Stok Maliyeti
                var stockCost = 0m;
                try
                {
                    stockCost = context.Products
                        .Where(p => p.IsActive)
                        .Sum(p => p.Stock * p.PurchasePrice);
                }
                catch
                {
                    // Products tablosu henüz oluşturulmamış olabilir
                }
                UpdateStatCard(cardStockCost, "₺" + stockCost.ToString("N2"));

                // Kar Marjı Analizi
                var profitMargin = 0m;
                try
                {
                    profitMargin = context.Products
                        .Where(p => p.IsActive)
                        .Sum(p => p.Stock * (p.SalePrice - p.PurchasePrice));
                }
                catch
                {
                    // Products tablosu henüz oluşturulmamış olabilir
                }
                UpdateStatCard(cardProfitMargin, "₺" + profitMargin.ToString("N2"));
            }
            catch (Exception ex)
            {
                // Genel hata durumunda sessizce devam et
                Console.WriteLine($"Dashboard verileri yüklenirken hata: {ex.Message}");
            }
        }

        private void UpdateStatCard(Panel card, string value)
        {
            try
            {
                if (card != null && card.Controls != null && card.Controls.Count >= 2)
                {
                    var lblValue = card.Controls[1] as Label;
                    if (lblValue != null && !lblValue.IsDisposed)
                    {
                        lblValue.Text = value;
                    }
                }
            }
            catch (Exception ex)
            {
                // Hata durumunda sessizce devam et
                Console.WriteLine($"UpdateStatCard hatası: {ex.Message}");
            }
        }

        // private void LoadRecentSales() // Kaldırıldı
        // {
        //     try
        //     {
        //         var recentSales = context.Sales
        //             .Where(s => s.Status == "Completed")
        //             .OrderByDescending(s => s.SaleDate)
        //             .Take(10)
        //             .Select(s => new
        //             {
        //                 s.ReceiptNumber,
        //                 CustomerName = "Müşteri Yok",
        //                 Amount = s.NetAmount,
        //                 s.PaymentType,
        //                 Date = s.SaleDate
        //             })
        //             .ToList();

        //         // DataGridView oluştur
        //         var dataGridView = new DataGridView
        //         {
        //             Location = new Point(0, 40),
        //             Size = new Size(900, 300),
        //             AllowUserToAddRows = false,
        //             AllowUserToDeleteRows = false,
        //             ReadOnly = true,
        //             AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
        //             BackgroundColor = Color.White,
        //             BorderStyle = BorderStyle.None,
        //             GridColor = Color.LightGray,
        //             Font = new Font("Segoe UI", 9)
        //         };

        //         dataGridView.Columns.Add("ReceiptNumber", "Fiş No");
        //         dataGridView.Columns.Add("CustomerName", "Müşteri");
        //         dataGridView.Columns.Add("Amount", "Tutar");
        //         dataGridView.Columns.Add("PaymentType", "Ödeme");
        //         dataGridView.Columns.Add("Date", "Tarih");

        //         // Başlık ekle
        //         var lblTitle = new Label
        //         {
        //             Text = "Son Satışlar",
        //             Font = new Font("Segoe UI", 14, FontStyle.Bold),
        //             ForeColor = Color.FromArgb(52, 73, 94),
        //             Location = new Point(0, 0),
        //             AutoSize = true
        //         };

        //         recentSalesPanel.Controls.Clear();
        //         recentSalesPanel.Controls.Add(lblTitle);
        //         recentSalesPanel.Controls.Add(dataGridView);

        //         foreach (var sale in recentSales)
        //         {
        //             dataGridView.Rows.Add(
        //                 sale.ReceiptNumber,
        //                 sale.CustomerName,
        //                 "₺" + sale.Amount.ToString("N2"),
        //                 sale.PaymentType,
        //                 sale.Date.ToString("dd.MM.yyyy HH:mm")
        //             );
        //         }
        //     }
        //     catch (Exception ex)
        //     {
        //         // Hata durumunda sessizce devam et
        //     }
        // }

        // private void LoadStockAlerts() // Kaldırıldı
        // {
        //     try
        //     {
        //         var lowStockProducts = context.Products
        //             .Where(p => p.IsActive && p.Stock <= 0)
        //             .OrderBy(p => p.Stock)
        //             .Take(10)
        //             .ToList();

        //         // ListBox oluştur
        //         var listBox = new ListBox
        //         {
        //             Location = new Point(0, 40),
        //             Size = new Size(900, 200),
        //             Font = new Font("Segoe UI", 9),
        //             BorderStyle = BorderStyle.FixedSingle,
        //             BackColor = Color.White
        //         };

        //         // Başlık ekle
        //         var lblTitle = new Label
        //         {
        //             Text = "Stok Uyarıları",
        //             Font = new Font("Segoe UI", 14, FontStyle.Bold),
        //             ForeColor = Color.FromArgb(52, 73, 94),
        //             Location = new Point(0, 0),
        //             AutoSize = true
        //         };

        //         stockAlertsPanel.Controls.Clear();
        //         stockAlertsPanel.Controls.Add(lblTitle);
        //         stockAlertsPanel.Controls.Add(listBox);

        //         foreach (var product in lowStockProducts)
        //         {
        //             listBox.Items.Add($"⚠️ {product.Name} - Stok: {product.Stock} {product.Unit}");
        //         }

        //         if (lowStockProducts.Count == 0)
        //         {
        //             listBox.Items.Add("✅ Tüm ürünlerde yeterli stok bulunmaktadır.");
        //         }
        //     }
        //     catch (Exception ex)
        //     {
        //         // Hata durumunda sessizce devam et
        //     }
        // }

        private void StartTimer()
        {
            try
            {
                if (timer != null)
                {
                    timer.Stop();
                    timer.Dispose();
                }
                
                timer = new System.Windows.Forms.Timer();
                timer.Interval = 5000; // 5 saniye - Dashboard verilerini daha sık güncelle
                timer.Tick += Timer_Tick;
                timer.Start();
            }
            catch (Exception ex)
            {
                // Timer başlatılamazsa sessizce devam et
                Console.WriteLine($"Timer başlatılamadı: {ex.Message}");
            }
        }

        private void Timer_Tick(object sender, EventArgs e)
        {
            try
            {
                if (lblDateTime != null && !IsDisposed)
                {
                    lblDateTime.Text = DateTime.Now.ToString("dddd, dd MMMM yyyy HH:mm:ss");
                }
                
                // Dashboard verilerini her 5 saniyede bir güncelle
                LoadDashboardData();
            }
            catch (ObjectDisposedException)
            {
                // Form dispose edilmiş, timer'ı durdur
                if (timer != null)
                {
                    timer.Stop();
                    timer.Dispose();
                    timer = null;
                }
            }
            catch (Exception)
            {
                // Diğer hataları sessizce yoksay
            }
        }

        // Event handlers
        private void BtnLogout_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Çıkış yapmak istediğinizden emin misiniz?", "Çıkış",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                LogService.LogInfo($"Kullanıcı çıkış yaptı: {currentUser.Username}", currentUser.Id);
                this.Close();
            }
        }

        private void BtnSettings_Click(object sender, EventArgs e)
        {
            var settingsForm = new SettingsForm();
            settingsForm.ShowDialog();
        }

        private void BtnPOS_Click(object sender, EventArgs e)
        {
            var satisEkraniForm = new SatisEkraniForm(currentUser);
            satisEkraniForm.FormClosed += (s, args) => this.BringToFront();
            satisEkraniForm.Show();
            // Dashboard'u gizlemiyoruz, arka planda kalıyor
        }

        private void BtnProducts_Click(object sender, EventArgs e)
        {
            var productsForm = new ProductsForm();
            productsForm.FormClosed += (s, args) => this.BringToFront();
            productsForm.ProductsChanged += (s, args) => LoadDashboardData(); // Dashboard'u güncelle
            productsForm.Show();
            // Dashboard'u gizlemiyoruz, arka planda kalıyor
        }

        private void BtnStock_Click(object sender, EventArgs e)
        {
            var stockForm = new StockForm();
            stockForm.FormClosed += (s, args) => this.BringToFront();
            stockForm.Show();
            // Dashboard'u gizlemiyoruz, arka planda kalıyor
        }



        private void BtnReports_Click(object sender, EventArgs e)
        {
            var reportsForm = new ReportsForm();
            reportsForm.FormClosed += (s, args) => this.BringToFront();
            reportsForm.Show();
            // Dashboard'u gizlemiyoruz, arka planda kalıyor
        }

        private void BtnCards_Click(object sender, EventArgs e)
        {
            var cardManagementForm = new CardManagementForm(currentUser);
            cardManagementForm.FormClosed += (s, args) => this.BringToFront();
            cardManagementForm.Show();
            // Dashboard'u gizlemiyoruz, arka planda kalıyor
        }

        private void BtnUsers_Click(object sender, EventArgs e)
        {
            if (currentUser.Role == "Admin")
            {
                var usersForm = new UsersForm();
                usersForm.FormClosed += (s, args) => this.BringToFront();
                usersForm.Show();
                // Dashboard'u gizlemiyoruz, arka planda kalıyor
            }
        }

        private void BtnLogs_Click(object sender, EventArgs e)
        {
            if (currentUser.Role == "Admin")
            {
                var logsForm = new LogsForm();
                logsForm.FormClosed += (s, args) => this.BringToFront();
                logsForm.Show();
                // Dashboard'u gizlemiyoruz, arka planda kalıyor
            }
        }

        // Hızlı erişim butonları - Kaldırıldı
        // private void BtnQuickPOS_Click(object sender, EventArgs e)
        // {
        //     BtnPOS_Click(sender, e);
        // }

        // private void BtnQuickProduct_Click(object sender, EventArgs e)
        // {
        //     BtnProducts_Click(sender, e);
        // }

        // private void BtnQuickStock_Click(object sender, EventArgs e)
        // {
        //     BtnStock_Click(sender, e);
        // }

        // private void BtnQuickReport_Click(object sender, EventArgs e)
        // {
        //     BtnReports_Click(sender, e);
        // }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (timer != null)
            {
                timer.Stop();
                timer.Dispose();
                timer = null;
            }
            context?.Dispose();
            base.OnFormClosing(e);
        }

        private void BindEventHandlers()
        {
            // Header butonları
            if (btnLogout != null)
                btnLogout.Click += BtnLogout_Click;
            if (btnSettings != null)
                btnSettings.Click += BtnSettings_Click;
            
            // Sidebar butonları
            if (btnPOS != null)
                btnPOS.Click += BtnPOS_Click;
            if (btnProducts != null)
                btnProducts.Click += BtnProducts_Click;
            if (btnStock != null)
                btnStock.Click += BtnStock_Click;
            if (btnReports != null)
                btnReports.Click += BtnReports_Click;
            if (btnCards != null)
                btnCards.Click += BtnCards_Click;
            if (btnUsers != null)
                btnUsers.Click += BtnUsers_Click;
            if (btnLogs != null)
                btnLogs.Click += BtnLogs_Click;
            
            // Hızlı erişim butonları - Kaldırıldı
            // if (btnQuickPOS != null)
            //     btnQuickPOS.Click += BtnQuickPOS_Click;
            // if (btnQuickProduct != null)
            //     btnQuickProduct.Click += BtnQuickProduct_Click;
            // if (btnQuickStock != null)
            //     btnQuickStock.Click += BtnQuickStock_Click;
            // if (btnQuickReport != null)
            //     btnQuickReport.Click += BtnQuickReport_Click;
        }

        private void DashboardForm_Load(object sender, EventArgs e)
        {

        }
    }
}
