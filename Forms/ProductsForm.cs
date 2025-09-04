using MarketOtomasyon.Data;
using MarketOtomasyon.Models;
using MarketOtomasyon.Services;
using MarketOtomasyon.Controls;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;
using System.Threading;

namespace MarketOtomasyon.Forms
{
    public partial class ProductsForm : Form
    {
        private MarketDbContext context;
        private ProductService productService;
        private DataTable productsDataTable;
        private FlowLayoutPanel productsContainer;
        private TextBox txtSearch;
        private Button btnAdd, btnRefresh;
        private Label lblTotalProducts, lblTotalValue;
        private System.Timers.Timer searchTimer;

        // Dashboard güncelleme eventi
        public event EventHandler ProductsChanged;

        // Sade renk paleti
        private readonly Color PrimaryColor = Color.FromArgb(59, 130, 246); // #3B82F6 (Mavi)
        private readonly Color SecondaryColor = Color.FromArgb(34, 197, 94); // #22C55E (Yeşil)
        private readonly Color AccentColor = Color.FromArgb(239, 68, 68); // #EF4444 (Kırmızı)
        private readonly Color BackgroundColor = Color.FromArgb(249, 250, 251); // #F9FAFB
        private readonly Color CardBackgroundColor = Color.White;
        private readonly Color TextColor = Color.FromArgb(17, 24, 39); // #111827
        private readonly Color BorderColor = Color.FromArgb(229, 231, 235); // #E5E7EB

        public ProductsForm()
        {
            InitializeComponent();
            InitializeDatabase();
            InitializeProductService();
            InitializeDataTable();
            SetupSearchTimer();

            // Form yüklendiğinde ürünleri yükle
            this.Load += (s, e) => LoadProducts();
        }

        private void InitializeDatabase()
        {
            try
            {
                context = new MarketDbContext();
                context.Database.EnsureCreated();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Veritabanı hatası: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void InitializeProductService()
        {
            try
            {
                productService = new ProductService(context);
                productService.AddTestProducts();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Servis hatası: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void InitializeDataTable()
        {
            productsDataTable = new DataTable("Products");
            productsDataTable.Columns.Add("Id", typeof(int));
            productsDataTable.Columns.Add("Barcode", typeof(string));
            productsDataTable.Columns.Add("Name", typeof(string));
            productsDataTable.Columns.Add("Description", typeof(string));
            productsDataTable.Columns.Add("PurchasePrice", typeof(decimal));
            productsDataTable.Columns.Add("SalePrice", typeof(decimal));
            productsDataTable.Columns.Add("Stock", typeof(int));
            productsDataTable.Columns.Add("Unit", typeof(string));
            productsDataTable.Columns.Add("IsActive", typeof(bool));
            productsDataTable.Columns.Add("CreatedAt", typeof(DateTime));
        }

        private void SetupSearchTimer()
        {
            searchTimer = new System.Timers.Timer();
            searchTimer.Interval = 300;
            searchTimer.Elapsed += (s, e) =>
            {
                if (this.InvokeRequired)
                {
                    this.Invoke(new Action(PerformSearch));
                }
                else
                {
                    PerformSearch();
                }
            };
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();

            // Form ayarları
            this.Text = "Ürün Yönetimi";
            this.Size = new Size(1200, 800);
            this.MinimumSize = new Size(1000, 600);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = BackgroundColor;
            this.Font = new Font("Segoe UI", 9F);

            // Ana panel
            var mainPanel = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(20),
                BackColor = BackgroundColor
            };

            // Üst panel (Arama ve butonlar)
            var topPanel = new Panel
            {
                Dock = DockStyle.Top,
                Height = 80,
                BackColor = CardBackgroundColor,
                Padding = new Padding(20)
            };

            // Arama çubuğu
            var searchLabel = new Label
            {
                Text = "Arama:",
                Location = new Point(20, 25),
                AutoSize = true,
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                ForeColor = TextColor
            };

            txtSearch = new TextBox
            {
                Location = new Point(100, 22),
                Size = new Size(300, 30),
                Font = new Font("Segoe UI", 12F),
                PlaceholderText = "Ürün adı veya barkod ara...",
                BorderStyle = BorderStyle.FixedSingle
            };
            txtSearch.TextChanged += TxtSearch_TextChanged;

            // Butonlar
            btnAdd = new Button
            {
                Text = "Ekle",
                Location = new Point(420, 22),
                Size = new Size(100, 30),
                BackColor = SecondaryColor,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnAdd.Click += BtnAdd_Click;

            btnRefresh = new Button
            {
                Text = "Yenile",
                Location = new Point(540, 22),
                Size = new Size(100, 30),
                BackColor = PrimaryColor,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnRefresh.Click += BtnRefresh_Click;

            topPanel.Controls.AddRange(new Control[] { searchLabel, txtSearch, btnAdd, btnRefresh });

            // İstatistik paneli
            var statsPanel = new Panel
            {
                Dock = DockStyle.Top,
                Height = 50,
                BackColor = CardBackgroundColor,
                Padding = new Padding(20),
                Margin = new Padding(0, 10, 0, 10)
            };

            lblTotalProducts = new Label
            {
                Text = "Toplam Ürün: 0",
                Location = new Point(20, 15),
                AutoSize = true,
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                ForeColor = TextColor
            };

            lblTotalValue = new Label
            {
                Text = "Toplam Değer: ₺0.00",
                Location = new Point(200, 15),
                AutoSize = true,
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                ForeColor = SecondaryColor
            };

            statsPanel.Controls.AddRange(new Control[] { lblTotalProducts, lblTotalValue });

            // Ürünler konteyneri
            var scrollPanel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = BackgroundColor,
                AutoScroll = true
            };

            productsContainer = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                BackColor = BackgroundColor,
                AutoScroll = true,
                Padding = new Padding(10),
                WrapContents = false,
                FlowDirection = FlowDirection.TopDown
            };

            scrollPanel.Controls.Add(productsContainer);

            // Ana panele ekle
            mainPanel.Controls.AddRange(new Control[] { scrollPanel, statsPanel, topPanel });
            this.Controls.Add(mainPanel);
            this.ResumeLayout(false);
        }

        private void LoadProducts()
        {
            try
            {
                if (productService == null)
                {
                    MessageBox.Show("Ürün servisi bulunamadı!", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                var products = productService.GetAllActiveProducts();
                LoadProductsToDataTable(products);
                RefreshProductList(products);
                UpdateStats(products);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ürünler yüklenirken hata: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadProductsToDataTable(List<Product> products)
        {
            try
            {
                productsDataTable.Clear();

                foreach (var product in products)
                {
                    var row = productsDataTable.NewRow();
                    row["Id"] = product.Id;
                    row["Barcode"] = product.Barcode;
                    row["Name"] = product.Name;
                    row["Description"] = product.Description ?? "";
                    row["PurchasePrice"] = product.PurchasePrice;
                    row["SalePrice"] = product.SalePrice;
                    row["Stock"] = product.Stock;
                    row["Unit"] = product.Unit ?? "Adet";
                    row["IsActive"] = product.IsActive;
                    row["CreatedAt"] = product.CreatedAt;
                    productsDataTable.Rows.Add(row);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"DataTable yükleme hatası: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void RefreshProductList(List<Product> products)
        {
            try
            {
                productsContainer.Controls.Clear();

                foreach (var product in products)
                {
                    var productItem = CreateProductListItem(product);
                    productsContainer.Controls.Add(productItem);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ürün listesi yükleme hatası: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private Panel CreateProductListItem(Product product)
        {
            var itemPanel = new Panel
            {
                Size = new Size(productsContainer.Width - 40, 80),
                BackColor = CardBackgroundColor,
                Margin = new Padding(0, 5, 0, 5),
                BorderStyle = BorderStyle.FixedSingle
            };

            // Ürün adı
            var lblName = new Label
            {
                Text = product.Name,
                Font = new Font("Segoe UI", 14F, FontStyle.Bold),
                ForeColor = TextColor,
                Location = new Point(15, 10),
                Size = new Size(400, 25),
                AutoEllipsis = true
            };

            // Barkod
            var lblBarcode = new Label
            {
                Text = $"Barkod: {product.Barcode}",
                Font = new Font("Segoe UI", 10F),
                ForeColor = Color.FromArgb(107, 114, 128),
                Location = new Point(15, 35),
                Size = new Size(200, 20)
            };

            // Fiyat bilgileri
            var lblPrices = new Label
            {
                Text = $"Alış: ₺{product.PurchasePrice:N2} | Satış: ₺{product.SalePrice:N2}",
                Font = new Font("Segoe UI", 11F),
                ForeColor = SecondaryColor,
                Location = new Point(15, 55),
                Size = new Size(250, 20)
            };

            // Stok durumu
            var stockColor = product.Stock <= 0 ? AccentColor : 
                           product.Stock <= 10 ? Color.FromArgb(245, 158, 11) : SecondaryColor;
            
            var lblStock = new Label
            {
                Text = $"{product.Stock} {product.Unit ?? "Adet"}",
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                ForeColor = stockColor,
                Location = new Point(280, 35),
                Size = new Size(100, 20),
                TextAlign = ContentAlignment.MiddleRight
            };

            // Düzenle butonu
            var btnEdit = new Button
            {
                Text = "Düzenle",
                Size = new Size(80, 30),
                Location = new Point(itemPanel.Width - 180, 25),
                BackColor = PrimaryColor,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnEdit.Click += (s, e) => ProductCard_EditClicked(this, product);

            // Sil butonu
            var btnDelete = new Button
            {
                Text = "Sil",
                Size = new Size(80, 30),
                Location = new Point(itemPanel.Width - 90, 25),
                BackColor = AccentColor,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnDelete.Click += (s, e) => ProductCard_DeleteClicked(this, product);

            itemPanel.Controls.AddRange(new Control[] { lblName, lblBarcode, lblPrices, lblStock, btnEdit, btnDelete });

            return itemPanel;
        }

        private void UpdateStats(List<Product> products)
        {
            try
            {
                lblTotalProducts.Text = $"Toplam Ürün: {products.Count}";
                var totalValue = products.Sum(p => p.Stock * p.SalePrice);
                lblTotalValue.Text = $"Toplam Değer: ₺{totalValue:N2}";
            }
            catch (Exception ex)
            {
                Console.WriteLine($"İstatistik hatası: {ex.Message}");
            }
        }

        private void TxtSearch_TextChanged(object sender, EventArgs e)
        {
            searchTimer.Stop();
            searchTimer.Start();
        }

        private void PerformSearch()
        {
            try
            {
                if (productService == null) return;

                var searchTerm = txtSearch.Text.Trim();
                var products = productService.SearchProducts(searchTerm);
                
                LoadProductsToDataTable(products);
                RefreshProductList(products);
                UpdateStats(products);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Arama hatası: {ex.Message}");
            }
        }

        private void ProductCard_EditClicked(object sender, Product product)
        {
            try
            {
                using (var editForm = new ProductEditForm(product))
                {
                    if (editForm.ShowDialog() == DialogResult.OK)
                    {
                        LoadProducts();
                        ProductsChanged?.Invoke(this, EventArgs.Empty);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Düzenleme hatası: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ProductCard_DeleteClicked(object sender, Product product)
        {
            try
            {
                var result = MessageBox.Show(
                    $"'{product.Name}' ürününü silmek istediğinizden emin misiniz?",
                    "Silme Onayı",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

                if (result == DialogResult.Yes)
                {
                    if (productService.DeleteProduct(product.Id))
                    {
                        LoadProducts();
                        ProductsChanged?.Invoke(this, EventArgs.Empty);
                    }
                    else
                    {
                        MessageBox.Show("Ürün silinirken hata oluştu!", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Silme hatası: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnRefresh_Click(object sender, EventArgs e)
        {
            LoadProducts();
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                using (var addForm = new ProductEditForm())
                {
                    if (addForm.ShowDialog() == DialogResult.OK)
                    {
                        LoadProducts();
                        ProductsChanged?.Invoke(this, EventArgs.Empty);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ürün ekleme hatası: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                searchTimer?.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}