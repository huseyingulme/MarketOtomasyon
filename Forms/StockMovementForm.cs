using MarketOtomasyon.Data;
using MarketOtomasyon.Models;
using MarketOtomasyon.Services;
using Microsoft.EntityFrameworkCore;
using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace MarketOtomasyon.Forms
{
    public partial class StockMovementForm : Form
    {
        private MarketDbContext context;
        private StockMovement? existingMovement;

        // Form kontrolleri
        private ComboBox cmbProduct, cmbMovementType;
        private TextBox txtQuantity, txtNote;
        private Button btnSave, btnCancel;
        private Label lblStatus;

        // Sade renk paleti
        private readonly Color PrimaryColor = Color.FromArgb(59, 130, 246); // #3B82F6 (Mavi)
        private readonly Color SecondaryColor = Color.FromArgb(34, 197, 94); // #22C55E (Yeşil)
        private readonly Color AccentColor = Color.FromArgb(239, 68, 68); // #EF4444 (Kırmızı)
        private readonly Color BackgroundColor = Color.FromArgb(249, 250, 251); // #F9FAFB
        private readonly Color CardBackgroundColor = Color.White;
        private readonly Color TextColor = Color.FromArgb(17, 24, 39); // #111827
        private readonly Color BorderColor = Color.FromArgb(229, 231, 235); // #E5E7EB

        public StockMovementForm(StockMovement? existingMovement = null)
        {
            this.existingMovement = existingMovement;
            context = new MarketDbContext();
            InitializeComponent();
            LoadProducts();
            LoadMovementData();
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();

            // Form ayarları
            this.Text = existingMovement == null ? "Yeni Stok Hareketi" : "Stok Hareketi Düzenle";
            this.Size = new Size(600, 700);
            this.MinimumSize = new Size(500, 600);
            this.StartPosition = FormStartPosition.CenterParent;
            this.BackColor = BackgroundColor;
            this.Font = new Font("Segoe UI", 10F);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.KeyPreview = true;
            this.KeyDown += StockMovementForm_KeyDown;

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
                Text = existingMovement == null ? "Yeni Stok Hareketi" : "Stok Hareketi Düzenle",
                Font = new Font("Segoe UI", 20F, FontStyle.Bold),
                ForeColor = TextColor,
                AutoSize = true,
                Location = new Point(20, 20)
            };

            // Form paneli
            var formPanel = new Panel
            {
                Location = new Point(20, 60),
                Size = new Size(540, 500),
                BackColor = CardBackgroundColor,
                BorderStyle = BorderStyle.FixedSingle
            };

            int y = 30;

            // Ürün seçimi
            var lblProduct = new Label
            {
                Text = "Ürün:",
                Location = new Point(30, y),
                AutoSize = true,
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                ForeColor = TextColor
            };

            cmbProduct = new ComboBox
            {
                Location = new Point(30, y + 30),
                Size = new Size(480, 30),
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 12F)
            };

            y += 80;

            // Hareket tipi
            var lblMovementType = new Label
            {
                Text = "Hareket Tipi:",
                Location = new Point(30, y),
                AutoSize = true,
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                ForeColor = TextColor
            };

            cmbMovementType = new ComboBox
            {
                Location = new Point(30, y + 30),
                Size = new Size(480, 30),
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 12F)
            };
            cmbMovementType.Items.AddRange(new object[] { "Giriş", "Çıkış", "Düzeltme" });
            cmbMovementType.SelectedIndex = 0;

            y += 80;

            // Miktar
            var lblQuantity = new Label
            {
                Text = "Miktar:",
                Location = new Point(30, y),
                AutoSize = true,
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                ForeColor = TextColor
            };

            txtQuantity = new TextBox
            {
                Location = new Point(30, y + 30),
                Size = new Size(480, 30),
                Font = new Font("Segoe UI", 12F),
                BorderStyle = BorderStyle.FixedSingle
            };

            y += 80;

            // Not
            var lblNote = new Label
            {
                Text = "Not:",
                Location = new Point(30, y),
                AutoSize = true,
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                ForeColor = TextColor
            };

            txtNote = new TextBox
            {
                Location = new Point(30, y + 30),
                Size = new Size(480, 100),
                Font = new Font("Segoe UI", 12F),
                BorderStyle = BorderStyle.FixedSingle,
                Multiline = true
            };

            y += 140;

            // Durum etiketi
            lblStatus = new Label
            {
                Text = "",
                Location = new Point(30, y),
                AutoSize = true,
                Font = new Font("Segoe UI", 10F, FontStyle.Italic),
                ForeColor = TextColor
            };

            formPanel.Controls.AddRange(new Control[] { 
                lblProduct, cmbProduct, lblMovementType, cmbMovementType,
                lblQuantity, txtQuantity, lblNote, txtNote, lblStatus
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

        private void LoadProducts()
        {
            try
            {
                var products = context.Products.Where(p => p.IsActive).ToList();
                cmbProduct.DataSource = products;
                cmbProduct.DisplayMember = "Name";
                cmbProduct.ValueMember = "Id";
            }
            catch (Exception ex)
            {
                LogService.LogError($"Ürün listesi yükleme hatası: {ex.Message}");
            }
        }

        private void LoadMovementData()
        {
            if (existingMovement != null)
            {
                cmbProduct.SelectedValue = existingMovement.ProductId;
                cmbMovementType.Text = GetMovementTypeText(existingMovement.MovementType);
                txtQuantity.Text = Math.Abs(existingMovement.Quantity).ToString();
                txtNote.Text = existingMovement.Note ?? "";
            }
        }

        private string GetMovementTypeText(string movementType)
        {
            return movementType switch
            {
                "Entry" => "Giriş",
                "Exit" => "Çıkış",
                "Adjustment" => "Düzeltme",
                _ => movementType
            };
        }

        private string GetMovementTypeEnglish(string turkishType)
        {
            return turkishType switch
            {
                "Giriş" => "Entry",
                "Çıkış" => "Exit",
                "Düzeltme" => "Adjustment",
                _ => turkishType
            };
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            if (ValidateForm())
            {
                try
                {
                    btnSave.Enabled = false;
                    btnSave.Text = "Kaydediliyor...";
                    lblStatus.Text = "Veriler kaydediliyor...";
                    lblStatus.ForeColor = SecondaryColor;

                    var productId = cmbProduct.SelectedValue != null ? (int)cmbProduct.SelectedValue : 0;
                    var movementType = GetMovementTypeEnglish(cmbMovementType.Text);
                    var quantity = int.Parse(txtQuantity.Text);
                    var note = txtNote.Text.Trim();

                    // Stok kontrolü
                    var product = context.Products.Find(productId);
                    if (product == null)
                    {
                        ShowError("Ürün bulunamadı.");
                        return;
                    }

                    // Çıkış işleminde stok kontrolü
                    if (movementType == "Exit" && product.Stock < quantity)
                    {
                        ShowError($"Yeterli stok yok. Mevcut stok: {product.Stock}");
                        return;
                    }

                    if (existingMovement == null)
                    {
                        // Yeni stok hareketi kaydet
                        var stockMovement = new StockMovement
                        {
                            ProductId = productId,
                            MovementType = movementType,
                            Quantity = movementType == "Exit" ? -quantity : quantity,
                            Date = DateTime.Now,
                            Note = note
                        };

                        context.StockMovements.Add(stockMovement);

                        // Stok güncelle
                        if (movementType == "Entry")
                            product.Stock += quantity;
                        else if (movementType == "Exit")
                            product.Stock -= quantity;
                        else if (movementType == "Adjustment")
                            product.Stock = quantity; // Düzeltme için direkt miktar

                        LogService.LogInfo($"Stok hareketi eklendi: {product.Name} - {movementType} - {quantity}");
                    }
                    else
                    {
                        // Mevcut hareketi güncelle
                        existingMovement.ProductId = productId;
                        existingMovement.MovementType = movementType;
                        existingMovement.Quantity = movementType == "Exit" ? -quantity : quantity;
                        existingMovement.Note = note;

                        LogService.LogInfo($"Stok hareketi güncellendi: {product.Name} - {movementType} - {quantity}");
                    }

                    context.SaveChanges();

                    lblStatus.Text = existingMovement == null ? "Hareket eklendi!" : "Hareket güncellendi!";
                    lblStatus.ForeColor = SecondaryColor;

                    var message = existingMovement == null ? "Stok hareketi başarıyla eklendi!" : "Stok hareketi başarıyla güncellendi!";
                    ShowSuccess(message);

                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                catch (Exception ex)
                {
                    LogService.LogError($"Stok hareketi kaydetme hatası: {ex.Message}");
                    ShowError($"Stok hareketi kaydedilirken hata oluştu: {ex.Message}");
                    ResetSaveButton();
                }
            }
        }

        private bool ValidateForm()
        {
            if (cmbProduct.SelectedItem == null)
            {
                ShowError("Ürün seçiniz.", cmbProduct);
                return false;
            }

            if (string.IsNullOrEmpty(cmbMovementType.Text))
            {
                ShowError("Hareket tipi seçiniz.", cmbMovementType);
                return false;
            }

            if (!int.TryParse(txtQuantity.Text, out var quantity) || quantity <= 0)
            {
                ShowError("Geçerli bir miktar giriniz.", txtQuantity);
                return false;
            }

            return true;
        }

        private void BtnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void ShowError(string message, Control focusControl = null)
        {
            MessageBox.Show(message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            focusControl?.Focus();
            ResetSaveButton();
        }

        private void ShowSuccess(string message)
        {
            MessageBox.Show(message, "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void ResetSaveButton()
        {
            btnSave.Enabled = true;
            btnSave.Text = "Kaydet";
            lblStatus.Text = existingMovement == null ? "Yeni hareket ekleniyor..." : "Hareket düzenleniyor...";
            lblStatus.ForeColor = SecondaryColor;
        }

        private void StockMovementForm_KeyDown(object sender, KeyEventArgs e)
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
