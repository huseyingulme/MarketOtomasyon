using MarketOtomasyon.Data;
using MarketOtomasyon.Models;
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;

namespace MarketOtomasyon.Forms
{
    public partial class ProductEditForm : Form
    {
        private MarketDbContext context;
        private Product product;
        private bool isNewProduct;

        // Form kontrolleri
        private TextBox txtBarcode, txtName, txtDescription, txtUnit;
        private NumericUpDown nudPurchasePrice, nudSalePrice, nudStock;
        private CheckBox chkIsActive;
        private Button btnSave, btnCancel;
        private Label lblStatus;
        private Panel formPanel; // Form panelini referans olarak tutuyoruz

        // Sade renk paleti
        private readonly Color PrimaryColor = Color.FromArgb(59, 130, 246); // #3B82F6 (Mavi)
        private readonly Color SecondaryColor = Color.FromArgb(34, 197, 94); // #22C55E (Yeşil)
        private readonly Color AccentColor = Color.FromArgb(239, 68, 68); // #EF4444 (Kırmızı)
        private readonly Color BackgroundColor = Color.FromArgb(249, 250, 251); // #F9FAFB
        private readonly Color CardBackgroundColor = Color.White;
        private readonly Color TextColor = Color.FromArgb(17, 24, 39); // #111827
        private readonly Color BorderColor = Color.FromArgb(229, 231, 235); // #E5E7EB

        public ProductEditForm(Product? existingProduct = null)
        {
            product = existingProduct ?? new Product();
            isNewProduct = existingProduct == null;
            context = new MarketDbContext();
            InitializeComponent();
            LoadProductData();
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();

            // Form ayarları
            this.Text = isNewProduct ? "Yeni Ürün Ekle" : "Ürün Düzenle";
            this.Size = new Size(600, 700);
            this.MinimumSize = new Size(500, 600);
            this.StartPosition = FormStartPosition.CenterParent;
            this.BackColor = BackgroundColor;
            this.Font = new Font("Segoe UI", 10F);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.KeyPreview = true;
            this.KeyDown += ProductEditForm_KeyDown;

            // Ana panel
            var mainPanel = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(20),
                BackColor = BackgroundColor
            };

            // Başlık
            var titleLabel = new Label
            {
                Text = isNewProduct ? "Yeni Ürün Ekle" : "Ürün Düzenle",
                Font = new Font("Segoe UI", 20F, FontStyle.Bold),
                ForeColor = TextColor,
                AutoSize = true,
                Location = new Point(20, 20)
            };

            // Form paneli
            formPanel = new Panel
            {
                Location = new Point(20, 60),
                Size = new Size(540, 500),
                BackColor = CardBackgroundColor,
                BorderStyle = BorderStyle.FixedSingle
            };

            int y = 30;

            // Barkod
            txtBarcode = CreateTextBoxWithLabel("Barkod:", new Point(30, y), new Size(480, 30));
            y += 60;

            // Ürün Adı
            txtName = CreateTextBoxWithLabel("Ürün Adı:", new Point(30, y), new Size(480, 30));
            y += 60;

            // Açıklama
            txtDescription = CreateTextBoxWithLabel("Açıklama:", new Point(30, y), new Size(480, 30));
            y += 60;

            // Birim
            txtUnit = CreateTextBoxWithLabel("Birim:", new Point(30, y), new Size(480, 30));
            y += 60;

            // Alış Fiyatı
            nudPurchasePrice = CreateNumericWithLabel("Alış Fiyatı (₺):", new Point(30, y), new Size(230, 30));
            y += 60;

            // Satış Fiyatı
            nudSalePrice = CreateNumericWithLabel("Satış Fiyatı (₺):", new Point(280, y - 60), new Size(230, 30));
            y += 60;

            // Stok
            nudStock = CreateNumericWithLabel("Stok Miktarı:", new Point(30, y), new Size(230, 30));
            y += 60;

            // Aktif
            chkIsActive = new CheckBox
            {
                Text = "Ürün Aktif",
                Location = new Point(280, y - 30),
                Size = new Size(200, 30),
                Checked = true,
                Font = new Font("Segoe UI", 12F),
                ForeColor = TextColor
            };

            // Durum etiketi
            lblStatus = new Label
            {
                Text = "",
                Location = new Point(30, y + 20),
                AutoSize = true,
                Font = new Font("Segoe UI", 10F, FontStyle.Italic),
                ForeColor = TextColor
            };

            formPanel.Controls.AddRange(new Control[] { 
                txtBarcode, txtName, txtDescription, txtUnit, 
                nudPurchasePrice, nudSalePrice, nudStock, chkIsActive, lblStatus 
            });

            // Buton paneli
            var buttonPanel = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 80,
                BackColor = CardBackgroundColor,
                Padding = new Padding(20)
            };

            // Butonlar
            btnSave = new Button
            {
                Text = "Kaydet",
                Location = new Point(200, 20),
                Size = new Size(120, 40),
                BackColor = SecondaryColor,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnSave.Click += BtnSave_Click;

            btnCancel = new Button
            {
                Text = "İptal",
                Location = new Point(340, 20),
                Size = new Size(120, 40),
                BackColor = AccentColor,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnCancel.Click += BtnCancel_Click;

            buttonPanel.Controls.AddRange(new Control[] { btnSave, btnCancel });
            mainPanel.Controls.AddRange(new Control[] { titleLabel, formPanel, buttonPanel });
            this.Controls.Add(mainPanel);

            this.ResumeLayout(false);
        }

        private TextBox CreateTextBoxWithLabel(string labelText, Point location, Size size)
        {
            var label = new Label
            {
                Text = labelText,
                Location = new Point(location.X, location.Y - 25),
                AutoSize = true,
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                ForeColor = TextColor
            };

            var textBox = new TextBox
            {
                Location = location,
                Size = size,
                Font = new Font("Segoe UI", 12F),
                BorderStyle = BorderStyle.FixedSingle
            };

            // Label'ı form paneline ekle
            formPanel.Controls.Add(label);

            return textBox;
        }

        private NumericUpDown CreateNumericWithLabel(string labelText, Point location, Size size)
        {
            var label = new Label
            {
                Text = labelText,
                Location = new Point(location.X, location.Y - 25),
                AutoSize = true,
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                ForeColor = TextColor
            };

            var numeric = new NumericUpDown
            {
                Location = location,
                Size = size,
                DecimalPlaces = 2,
                Maximum = 999999,
                Font = new Font("Segoe UI", 12F),
                TextAlign = HorizontalAlignment.Right,
                BorderStyle = BorderStyle.FixedSingle
            };

            // Label'ı form paneline ekle
            formPanel.Controls.Add(label);

            return numeric;
        }

        private void LoadProductData()
        {
            if (!isNewProduct)
            {
                txtBarcode.Text = product.Barcode;
                txtName.Text = product.Name;
                txtDescription.Text = product.Description ?? "";
                txtUnit.Text = product.Unit ?? "Adet";
                nudPurchasePrice.Value = product.PurchasePrice;
                nudSalePrice.Value = product.SalePrice;
                nudStock.Value = product.Stock;
                chkIsActive.Checked = product.IsActive;
            }
            else
            {
                txtBarcode.Text = "";
                txtName.Text = "";
                txtDescription.Text = "";
                txtUnit.Text = "Adet";
                nudPurchasePrice.Value = 0;
                nudSalePrice.Value = 0;
                nudStock.Value = 0;
                chkIsActive.Checked = true;
            }
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            try
            {
                btnSave.Enabled = false;
                btnSave.Text = "Kaydediliyor...";
                lblStatus.Text = "Veriler kaydediliyor...";
                lblStatus.ForeColor = SecondaryColor;

                // Validasyon
                if (string.IsNullOrWhiteSpace(txtBarcode.Text))
                {
                    ShowError("Barkod alanı zorunludur!", txtBarcode);
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtName.Text))
                {
                    ShowError("Ürün adı alanı zorunludur!", txtName);
                    return;
                }

                if (nudSalePrice.Value <= 0)
                {
                    ShowError("Satış fiyatı 0'dan büyük olmalıdır!", nudSalePrice);
                    return;
                }

                var existingProduct = context.Products.FirstOrDefault(p => p.Barcode == txtBarcode.Text.Trim() && p.Id != product.Id);
                if (existingProduct != null)
                {
                    ShowError("Bu barkod zaten kullanılıyor!", txtBarcode);
                    return;
                }

                // Ürün bilgilerini güncelle
                product.Barcode = txtBarcode.Text.Trim();
                product.Name = txtName.Text.Trim();
                product.Description = string.IsNullOrWhiteSpace(txtDescription.Text) ? null : txtDescription.Text.Trim();
                product.Unit = txtUnit.Text.Trim();
                product.PurchasePrice = nudPurchasePrice.Value;
                product.SalePrice = nudSalePrice.Value;
                product.Stock = (int)nudStock.Value;
                product.IsActive = chkIsActive.Checked;

                if (isNewProduct)
                {
                    product.CreatedAt = DateTime.Now;
                    context.Products.Add(product);
                }
                else
                {
                    product.UpdatedAt = DateTime.Now;
                    context.Products.Update(product);
                }

                context.SaveChanges();

                lblStatus.Text = isNewProduct ? "Yeni ürün eklendi!" : "Ürün güncellendi!";
                lblStatus.ForeColor = SecondaryColor;

                var message = isNewProduct ? "Yeni ürün başarıyla eklendi!" : "Ürün başarıyla güncellendi!";
                ShowSuccess(message);

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                lblStatus.Text = "Hata oluştu!";
                lblStatus.ForeColor = AccentColor;
                ShowError($"Ürün kaydedilirken hata oluştu: {ex.Message}");
                ResetSaveButton();
            }
        }

        private void ShowError(string message, Control focusControl = null)
        {
            var toast = new Label
            {
                Text = message,
                BackColor = AccentColor,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                AutoSize = true,
                Padding = new Padding(10),
                Location = new Point(this.Width - 300, 40)
            };

            this.Controls.Add(toast);
            toast.BringToFront();

            var timer = new System.Windows.Forms.Timer { Interval = 3000 };
            timer.Tick += (s, e) =>
            {
                toast.Dispose();
                timer.Stop();
                timer.Dispose();
            };
            timer.Start();

            focusControl?.Focus();
            ResetSaveButton();
        }

        private void ShowSuccess(string message)
        {
            var toast = new Label
            {
                Text = message,
                BackColor = SecondaryColor,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                AutoSize = true,
                Padding = new Padding(10),
                Location = new Point(this.Width - 300, 40)
            };

            this.Controls.Add(toast);
            toast.BringToFront();

            var timer = new System.Windows.Forms.Timer { Interval = 2000 };
            timer.Tick += (s, e) =>
            {
                toast.Dispose();
                timer.Stop();
                timer.Dispose();
            };
            timer.Start();
        }

        private void BtnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void ResetSaveButton()
        {
            btnSave.Enabled = true;
            btnSave.Text = "Kaydet";
            lblStatus.ForeColor = SecondaryColor;
        }

        private void ProductEditForm_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Control && e.KeyCode == Keys.S)
            {
                e.Handled = true;
                if (btnSave.Enabled)
                {
                    BtnSave_Click(sender, e);
                }
            }
            if (e.KeyCode == Keys.Escape)
            {
                e.Handled = true;
                BtnCancel_Click(sender, e);
            }
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            context?.Dispose();
            base.OnFormClosing(e);
        }
    }
}