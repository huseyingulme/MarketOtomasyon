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
    public partial class StockForm : Form
    {
        private MarketDbContext context;

        // Form kontrolleri
        private TextBox txtSearch;
        private FlowLayoutPanel movementsContainer;
        private Panel statsPanel;
        private Label lblTotalMovements, lblTotalValue;

        // Sade renk paleti
        private readonly Color PrimaryColor = Color.FromArgb(59, 130, 246); // #3B82F6 (Mavi)
        private readonly Color SecondaryColor = Color.FromArgb(34, 197, 94); // #22C55E (Yeşil)
        private readonly Color AccentColor = Color.FromArgb(239, 68, 68); // #EF4444 (Kırmızı)
        private readonly Color BackgroundColor = Color.FromArgb(249, 250, 251); // #F9FAFB
        private readonly Color CardBackgroundColor = Color.White;
        private readonly Color TextColor = Color.FromArgb(17, 24, 39); // #111827
        private readonly Color BorderColor = Color.FromArgb(229, 231, 235); // #E5E7EB

        public StockForm()
        {
            context = new MarketDbContext();
            InitializeComponent();
            LoadStockMovements();
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();

            // Form ayarları
            this.Text = "Stok Yönetimi";
            this.Size = new Size(1200, 800);
            this.MinimumSize = new Size(1000, 600);
            this.StartPosition = FormStartPosition.CenterParent;
            this.BackColor = BackgroundColor;
            this.Font = new Font("Segoe UI", 10F);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;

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
                Text = "Stok Yönetimi",
                Font = new Font("Segoe UI", 24F, FontStyle.Bold),
                ForeColor = TextColor,
                AutoSize = true,
                Location = new Point(20, 20)
            };

            // Üst kontrol paneli
            var controlPanel = new Panel
            {
                Location = new Point(20, 80),
                Size = new Size(1140, 60),
                BackColor = CardBackgroundColor,
                BorderStyle = BorderStyle.FixedSingle
            };

            // Arama etiketi
            var searchLabel = new Label
            {
                Text = "Ara:",
                Location = new Point(20, 20),
                AutoSize = true,
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                ForeColor = TextColor
            };

            // Arama kutusu
            txtSearch = new TextBox
            {
                Location = new Point(60, 15),
                Size = new Size(300, 30),
                Font = new Font("Segoe UI", 12F),
                BorderStyle = BorderStyle.FixedSingle,
                PlaceholderText = "Ürün adı veya barkod ile ara..."
            };
            txtSearch.TextChanged += TxtSearch_TextChanged;

           
            controlPanel.Controls.AddRange(new Control[] { searchLabel, txtSearch });

            // İstatistik paneli
            statsPanel = new Panel
            {
                Location = new Point(20, 160),
                Size = new Size(1140, 80),
                BackColor = CardBackgroundColor,
                BorderStyle = BorderStyle.FixedSingle
            };

            lblTotalMovements = new Label
            {
                Text = "Toplam Hareket: 0",
                Location = new Point(20, 20),
                AutoSize = true,
                Font = new Font("Segoe UI", 14F, FontStyle.Bold),
                ForeColor = TextColor
            };

            lblTotalValue = new Label
            {
                Text = "Toplam Değer: ₺0.00",
                Location = new Point(300, 20),
                AutoSize = true,
                Font = new Font("Segoe UI", 14F, FontStyle.Bold),
                ForeColor = TextColor
            };

            statsPanel.Controls.AddRange(new Control[] { lblTotalMovements, lblTotalValue });

            // Hareketler listesi
            movementsContainer = new FlowLayoutPanel
            {
                Location = new Point(20, 260),
                Size = new Size(1140, 400),
                BackColor = BackgroundColor,
                AutoScroll = true,
                Padding = new Padding(10)
            };

            // Form paneli (sağ tarafta) - Artık kullanılmıyor
            // formPanel = new Panel
            // {
            //     Location = new Point(20, 680),
            //     Size = new Size(1140, 80),
            //     BackColor = CardBackgroundColor,
            //     BorderStyle = BorderStyle.FixedSingle,
            //     Visible = false
            // };

            // Form kontrolleri - Artık kullanılmıyor
            // var lblProduct = new Label
            // {
            //     Text = "Ürün:",
            //     Location = new Point(20, 20),
            //     AutoSize = true,
            //     Font = new Font("Segoe UI", 10F, FontStyle.Bold),
            //     ForeColor = TextColor
            // };

            // cmbProduct = new ComboBox
            // {
            //     Location = new Point(80, 15),
            //     Size = new Size(200, 25),
            //     DropDownStyle = ComboBoxStyle.DropDownList,
            //     Font = new Font("Segoe UI", 10F)
            // };

            // Tüm form kontrolleri artık kullanılmıyor, yorum satırına alındı
            // var lblMovementType = new Label
            // {
            //     Text = "Hareket:",
            //     Location = new Point(300, 20),
            //     AutoSize = true,
            //     Font = new Font("Segoe UI", 10F, FontStyle.Bold),
            //     ForeColor = TextColor
            // };
            // 
            // cmbMovementType = new ComboBox
            // {
            //     Location = new Point(370, 15),
            //     Size = new Size(120, 25),
            //     DropDownStyle = ComboBoxStyle.DropDownList,
            //     Font = new Font("Segoe UI", 10F)
            // };
            // cmbMovementType.Items.AddRange(new object[] { "Giriş", "Çıkış", "Düzeltme" });
            // cmbMovementType.SelectedIndex = 0;
            // 
            // var lblQuantity = new Label
            // {
            //     Text = "Miktar:",
            //     Location = new Point(510, 20),
            //     AutoSize = true,
            //     Font = new Font("Segoe UI", 10F, FontStyle.Bold),
            //     ForeColor = TextColor
            // };
            // 
            // txtQuantity = new TextBox
            // {
            //     Location = new Point(570, 15),
            //     Size = new Size(80, 25),
            //     Font = new Font("Segoe UI", 10F),
            //     BorderStyle = BorderStyle.FixedSingle
            // };
            // 
            // var lblNote = new Label
            // {
            //     Text = "Not:",
            //     Location = new Point(670, 20),
            //     AutoSize = true,
            //     Font = new Font("Segoe UI", 10F, FontStyle.Bold),
            //     ForeColor = TextColor
            // };
            // 
            // txtNote = new TextBox
            // {
            //     Location = new Point(710, 15),
            //     Size = new Size(200, 25),
            //     Font = new Font("Segoe UI", 10F),
            //     BorderStyle = BorderStyle.FixedSingle
            // };
            // 
            // btnSave = new Button
            // {
            //     Text = "Kaydet",
            //     Location = new Point(930, 15),
            //     Size = new Size(80, 25),
            //     BackColor = SecondaryColor,
            //     ForeColor = Color.White,
            //     Font = new Font("Segoe UI", 10F, FontStyle.Bold),
            //     FlatStyle = FlatStyle.Flat,
            //     Cursor = Cursors.Hand
            // };
            // btnSave.Click += BtnSave_Click;
            // 
            // btnCancel = new Button
            // {
            //     Text = "İptal",
            //     Location = new Point(1020, 15),
            //     Size = new Size(80, 25),
            //     BackColor = AccentColor,
            //     ForeColor = Color.White,
            //     Font = new Font("Segoe UI", 10F, FontStyle.Bold),
            //     FlatStyle = FlatStyle.Flat,
            //     Cursor = Cursors.Hand
            // };
            // btnCancel.Click += BtnCancel_Click;
            // 
            // lblStatus = new Label
            // {
            //     Text = "",
            //     Location = new Point(20, 50),
            //     AutoSize = true,
            //     Font = new Font("Segoe UI", 9F, FontStyle.Italic),
            //     ForeColor = SecondaryColor
            // };
            // 
            // formPanel.Controls.AddRange(new Control[] { 
            //     lblProduct, cmbProduct, lblMovementType, cmbMovementType,
            //     lblQuantity, txtQuantity, lblNote, txtNote,
            //     btnSave, btnCancel, lblStatus
            // });

            mainPanel.Controls.AddRange(new Control[] { 
                titleLabel, controlPanel, statsPanel, movementsContainer
            });
            this.Controls.Add(mainPanel);

            this.ResumeLayout(false);
        }

        private void LoadStockMovements()
        {
            try
            {
                var movements = context.StockMovements
                    .Include(sm => sm.Product)
                    .OrderByDescending(sm => sm.Date)
                    .ToList();

                movementsContainer.Controls.Clear();

                foreach (var movement in movements)
                {
                    var itemPanel = CreateMovementListItem(movement);
                    movementsContainer.Controls.Add(itemPanel);
                }

                UpdateStats(movements);
            }
            catch (Exception ex)
            {
                LogService.LogError($"Stok hareketleri yükleme hatası: {ex.Message}");
                MessageBox.Show("Stok hareketleri yüklenirken hata oluştu.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private Panel CreateMovementListItem(StockMovement movement)
        {
            var itemPanel = new Panel
            {
                Size = new Size(1100, 60),
                BackColor = CardBackgroundColor,
                BorderStyle = BorderStyle.FixedSingle,
                Margin = new Padding(5)
            };

            // Ürün adı
            var lblProductName = new Label
            {
                Text = movement.Product?.Name ?? "Bilinmeyen Ürün",
                Location = new Point(15, 10),
                Size = new Size(250, 20),
                Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                ForeColor = TextColor
            };

            // Barkod
            var lblBarcode = new Label
            {
                Text = $"Barkod: {movement.Product?.Barcode ?? ""}",
                Location = new Point(15, 35),
                Size = new Size(250, 15),
                Font = new Font("Segoe UI", 9F),
                ForeColor = Color.Gray
            };

            // Hareket tipi
            var movementTypeText = GetMovementTypeText(movement.MovementType);
            var lblMovementType = new Label
            {
                Text = movementTypeText,
                Location = new Point(280, 10),
                Size = new Size(100, 20),
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                ForeColor = GetMovementTypeColor(movement.MovementType)
            };

            // Miktar
            var lblQuantity = new Label
            {
                Text = $"Miktar: {Math.Abs(movement.Quantity)}",
                Location = new Point(280, 35),
                Size = new Size(100, 15),
                Font = new Font("Segoe UI", 9F),
                ForeColor = TextColor
            };

            // Tarih
            var lblDate = new Label
            {
                Text = $"Tarih: {movement.Date:dd.MM.yyyy HH:mm}",
                Location = new Point(400, 10),
                Size = new Size(150, 20),
                Font = new Font("Segoe UI", 10F),
                ForeColor = TextColor
            };

            // Not
            var lblNote = new Label
            {
                Text = $"Not: {movement.Note ?? ""}",
                Location = new Point(400, 35),
                Size = new Size(300, 15),
                Font = new Font("Segoe UI", 9F),
                ForeColor = Color.Gray
            };

            // Stok durumu
            var currentStock = movement.Product?.Stock ?? 0;
            var lblStock = new Label
            {
                Text = $"Mevcut Stok: {currentStock}",
                Location = new Point(720, 10),
                Size = new Size(120, 20),
                Font = new Font("Segoe UI", 10F),
                ForeColor = currentStock > 0 ? SecondaryColor : AccentColor
            };

            // Fiyat bilgisi
            var lblPrice = new Label
            {
                Text = $"Fiyat: ₺{movement.Product?.SalePrice:F2}",
                Location = new Point(720, 35),
                Size = new Size(120, 15),
                Font = new Font("Segoe UI", 9F),
                ForeColor = TextColor
            };

            // Toplam değer
            var totalValue = Math.Abs(movement.Quantity) * (movement.Product?.SalePrice ?? 0);
            var lblTotalValue = new Label
            {
                Text = $"Toplam: ₺{totalValue:F2}",
                Location = new Point(860, 10),
                Size = new Size(120, 20),
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                ForeColor = TextColor
            };

            itemPanel.Controls.AddRange(new Control[] { 
                lblProductName, lblBarcode, lblMovementType, lblQuantity,
                lblDate, lblNote, lblStock, lblPrice, lblTotalValue
            });

            return itemPanel;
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

        private Color GetMovementTypeColor(string movementType)
        {
            return movementType switch
            {
                "Entry" => SecondaryColor,
                "Exit" => AccentColor,
                "Adjustment" => PrimaryColor,
                _ => TextColor
            };
        }

        private void UpdateStats(System.Collections.Generic.List<StockMovement> movements)
        {
            lblTotalMovements.Text = $"Toplam Hareket: {movements.Count}";
            
            var totalValue = movements.Sum(m => Math.Abs(m.Quantity) * (m.Product?.SalePrice ?? 0));
            lblTotalValue.Text = $"Toplam Değer: ₺{totalValue:F2}";
        }

        private void LoadProducts()
        {
            // Bu metod artık kullanılmıyor, ayrı form sayfasında işlem yapılıyor
        }

        private void TxtSearch_TextChanged(object sender, EventArgs e)
        {
            try
            {
                var searchText = txtSearch.Text.ToLower();
                var filteredMovements = context.StockMovements
                    .Include(sm => sm.Product)
                    .Where(sm => 
                        (sm.Product != null && 
                         (sm.Product.Name.ToLower().Contains(searchText) || 
                          sm.Product.Barcode.ToLower().Contains(searchText))) ||
                        sm.Note.ToLower().Contains(searchText))
                    .OrderByDescending(sm => sm.Date)
                    .ToList();

                movementsContainer.Controls.Clear();

                foreach (var movement in filteredMovements)
                {
                    var itemPanel = CreateMovementListItem(movement);
                    movementsContainer.Controls.Add(itemPanel);
                }

                UpdateStats(filteredMovements);
            }
            catch (Exception ex)
            {
                LogService.LogError($"Stok hareketi arama hatası: {ex.Message}");
            }
        }

        private void BtnAddMovement_Click(object sender, EventArgs e)
        {
            var stockMovementForm = new StockMovementForm();
            if (stockMovementForm.ShowDialog() == DialogResult.OK)
            {
                LoadStockMovements();
            }
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            // Bu metod artık kullanılmıyor, ayrı form sayfasında işlem yapılıyor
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

        private bool ValidateForm()
        {
            // Bu metod artık kullanılmıyor, ayrı form sayfasında işlem yapılıyor
            return true;
        }

        private void ClearForm()
        {
            // Bu metod artık kullanılmıyor, ayrı form sayfasında işlem yapılıyor
        }

        private void BtnCancel_Click(object sender, EventArgs e)
        {
            // Bu metod artık kullanılmıyor, ayrı form sayfasında işlem yapılıyor
        }

        private void BtnRefresh_Click(object sender, EventArgs e)
        {
            LoadStockMovements();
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
            // Bu metod artık kullanılmıyor, ayrı form sayfasında işlem yapılıyor
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            context?.Dispose();
            base.OnFormClosing(e);
        }
    }
}
