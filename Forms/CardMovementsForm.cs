using MarketOtomasyon.Data;
using MarketOtomasyon.Models;
using MarketOtomasyon.Services;
using Microsoft.EntityFrameworkCore;
using System;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace MarketOtomasyon.Forms
{
    public class CardMovementsForm : Form
    {
        private readonly User currentUser;
        private TextBox txtCardNumber = null!;
        private Button btnReadCard = null!;
        private DateTimePicker dtStart = null!;
        private DateTimePicker dtEnd = null!;
        private ComboBox cmbType = null!;
        private ComboBox cmbUser = null!;
        private DataGridView dgvMovements = null!;
        private Panel statsPanel = null!;
        private Label lblTotalMovements = null!, lblTotalAmount = null!;
        private MarketDbContext context = null!;

        // Sade renk paleti
        private readonly Color PrimaryColor = Color.FromArgb(59, 130, 246); // #3B82F6 (Mavi)
        private readonly Color SecondaryColor = Color.FromArgb(34, 197, 94); // #22C55E (Yeşil)
        private readonly Color AccentColor = Color.FromArgb(239, 68, 68); // #EF4444 (Kırmızı)
        private readonly Color BackgroundColor = Color.FromArgb(249, 250, 251); // #F9FAFB
        private readonly Color CardBackgroundColor = Color.White;
        private readonly Color TextColor = Color.FromArgb(17, 24, 39); // #111827
        private readonly Color BorderColor = Color.FromArgb(229, 231, 235); // #E5E7EB

        public CardMovementsForm(User user)
        {
            currentUser = user;
            context = new MarketDbContext();
            InitializeComponent();
            LoadUsers();
            LoadMovements(); // Sayfa açıldığında direkt yükle
        }

        public void SetCardNumber(string cardNumber)
        {
            txtCardNumber.Text = cardNumber;
            LoadMovements(); // Kart numarası set edildiğinde direkt yükle
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();

            // Form ayarları
            this.Text = "Kart Hareketleri";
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
                Text = "Kart Hareketleri",
                Font = new Font("Segoe UI", 24F, FontStyle.Bold),
                ForeColor = TextColor,
                AutoSize = true,
                Location = new Point(20, 20)
            };

            // Üst kontrol paneli
            var controlPanel = new Panel
            {
                Location = new Point(20, 80),
                Size = new Size(1140, 120),
                BackColor = CardBackgroundColor,
                BorderStyle = BorderStyle.FixedSingle
            };

            // Kart numarası
            var lblCard = new Label
            {
                Text = "Kart:",
                Location = new Point(20, 20),
                AutoSize = true,
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                ForeColor = TextColor
            };

            txtCardNumber = new TextBox
            {
                Location = new Point(80, 15),
                Size = new Size(200, 30),
                Font = new Font("Segoe UI", 12F),
                BorderStyle = BorderStyle.FixedSingle,
                PlaceholderText = "Kart numarası girin..."
            };
            txtCardNumber.TextChanged += (s, e) => LoadMovements(); // Kart numarası değiştiğinde direkt yükle

            btnReadCard = new Button
            {
                Text = "Kartı Okut",
                Location = new Point(300, 15),
                Size = new Size(100, 30),
                BackColor = PrimaryColor,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnReadCard.Click += async (s, e) =>
            {
                var (ok, cardId, error) = await CardReaderService.ReadCardAsync();
                if (ok && !string.IsNullOrWhiteSpace(cardId)) 
                {
                    txtCardNumber.Text = cardId;
                    LoadMovements(); // Kart okunduktan sonra direkt yükle
                }
                else 
                {
                    MessageBox.Show(error ?? "Kart okunamadı. Lütfen tekrar deneyin.");
                }
            };

            // Tarih aralığı
            var lblStart = new Label
            {
                Text = "Başlangıç:",
                Location = new Point(420, 20),
                AutoSize = true,
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                ForeColor = TextColor
            };

            dtStart = new DateTimePicker
            {
                Location = new Point(500, 15),
                Size = new Size(150, 30),
                Format = DateTimePickerFormat.Short,
                Value = DateTime.Today.AddDays(-7),
                Font = new Font("Segoe UI", 12F)
            };
            dtStart.ValueChanged += (s, e) => LoadMovements(); // Tarih değiştiğinde direkt yükle

            var lblEnd = new Label
            {
                Text = "Bitiş:",
                Location = new Point(670, 20),
                AutoSize = true,
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                ForeColor = TextColor
            };

            dtEnd = new DateTimePicker
            {
                Location = new Point(720, 15),
                Size = new Size(150, 30),
                Format = DateTimePickerFormat.Short,
                Value = DateTime.Today,
                Font = new Font("Segoe UI", 12F)
            };
            dtEnd.ValueChanged += (s, e) => LoadMovements(); // Tarih değiştiğinde direkt yükle

            // Hareket tipi
            var lblType = new Label
            {
                Text = "Tip:",
                Location = new Point(20, 70),
                AutoSize = true,
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                ForeColor = TextColor
            };

            cmbType = new ComboBox
            {
                Location = new Point(80, 65),
                Size = new Size(120, 30),
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 12F)
            };
            cmbType.Items.AddRange(new object[] { "Tümü", "Yukleme", "Harcama" });
            cmbType.SelectedIndex = 0;
            cmbType.SelectedIndexChanged += (s, e) => LoadMovements(); // Tip değiştiğinde direkt yükle

            // Kullanıcı
            var lblUser = new Label
            {
                Text = "Kullanıcı:",
                Location = new Point(220, 70),
                AutoSize = true,
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                ForeColor = TextColor
            };

            cmbUser = new ComboBox
            {
                Location = new Point(300, 65),
                Size = new Size(180, 30),
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 12F)
            };
            cmbUser.SelectedIndexChanged += (s, e) => LoadMovements(); // Kullanıcı değiştiğinde direkt yükle

            var btnFilter = new Button
            {
                Text = "Filtrele",
                Location = new Point(500, 65),
                Size = new Size(100, 30),
                BackColor = SecondaryColor,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnFilter.Click += (s, e) => LoadMovements();

            controlPanel.Controls.AddRange(new Control[] { 
                lblCard, txtCardNumber, btnReadCard, lblStart, dtStart, lblEnd, dtEnd,
                lblType, cmbType, lblUser, cmbUser, btnFilter
            });

            // İstatistik paneli
            statsPanel = new Panel
            {
                Location = new Point(20, 220),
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

            lblTotalAmount = new Label
            {
                Text = "Toplam Tutar: ₺0.00",
                Location = new Point(300, 20),
                AutoSize = true,
                Font = new Font("Segoe UI", 14F, FontStyle.Bold),
                ForeColor = TextColor
            };

            statsPanel.Controls.AddRange(new Control[] { lblTotalMovements, lblTotalAmount });

            // DataGridView - Hareketleri liste olarak göstermek için
            dgvMovements = new DataGridView
            {
                Location = new Point(20, 320),
                Size = new Size(1140, 440),
                BackColor = CardBackgroundColor,
                BorderStyle = BorderStyle.FixedSingle,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                RowHeadersVisible = false,
                Font = new Font("Segoe UI", 11F),
                GridColor = BorderColor,
                AlternatingRowsDefaultCellStyle = new DataGridViewCellStyle
                {
                    BackColor = Color.FromArgb(248, 250, 252)
                }
            };

            // DataGridView stil ayarları
            dgvMovements.DefaultCellStyle.SelectionBackColor = PrimaryColor;
            dgvMovements.DefaultCellStyle.SelectionForeColor = Color.White;
            dgvMovements.ColumnHeadersDefaultCellStyle.BackColor = PrimaryColor;
            dgvMovements.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvMovements.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            dgvMovements.EnableHeadersVisualStyles = false;

            // Sütunları ayarla
            dgvMovements.Columns.Add("TarihSaat", "Tarih/Saat");
            dgvMovements.Columns.Add("HareketTipi", "Hareket Tipi");
            dgvMovements.Columns.Add("Tutar", "Tutar");
            dgvMovements.Columns.Add("Kullanici", "Kullanıcı");
            dgvMovements.Columns.Add("Aciklama", "Açıklama");
            dgvMovements.Columns.Add("IlgiliSatisId", "Satış ID");

            // Sütun genişliklerini ayarla
            dgvMovements.Columns["TarihSaat"].Width = 150;
            dgvMovements.Columns["HareketTipi"].Width = 100;
            dgvMovements.Columns["Tutar"].Width = 120;
            dgvMovements.Columns["Kullanici"].Width = 150;
            dgvMovements.Columns["Aciklama"].Width = 300;
            dgvMovements.Columns["IlgiliSatisId"].Width = 100;

            dgvMovements.CellDoubleClick += DgvMovements_CellDoubleClick;

            mainPanel.Controls.AddRange(new Control[] { 
                titleLabel, controlPanel, statsPanel, dgvMovements 
            });
            this.Controls.Add(mainPanel);

            this.ResumeLayout(false);
        }

        private void LoadUsers()
        {
            try
            {
                var users = context.Users.Where(u => u.IsActive).OrderBy(u => u.Username).ToList();
                var items = new List<object> { new { Id = 0, Name = "Tümü" } };
                items.AddRange(users.Select(u => new { Id = u.Id, Name = u.Username }));
                cmbUser.DataSource = items;
                cmbUser.DisplayMember = "Name";
                cmbUser.ValueMember = "Id";
                cmbUser.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                LogService.LogError($"Kullanıcılar yüklenirken hata: {ex.Message}");
            }
        }

        private void LoadMovements()
        {
            try
            {
                var query = context.CardMovements
                    .Include(c => c.Kullanici)
                    .Where(cm => cm.TarihSaat >= dtStart.Value.Date && cm.TarihSaat < dtEnd.Value.Date.AddDays(1));

                // Kart numarası filtresi
                if (!string.IsNullOrWhiteSpace(txtCardNumber.Text))
                {
                    var cardNumber = txtCardNumber.Text.Trim();
                    var card = context.Cards.FirstOrDefault(c => c.KartNumarasi == cardNumber);
                    if (card != null)
                    {
                        query = query.Where(cm => cm.KartId == card.Id);
                    }
                    else
                    {
                        // Kart bulunamadıysa boş liste göster
                        dgvMovements.Rows.Clear();
                        UpdateStats(new List<CardMovement>());
                        return;
                    }
                }

                // Hareket tipi filtresi
                if (cmbType.SelectedIndex > 0)
                {
                    var type = cmbType.SelectedItem?.ToString();
                    query = query.Where(cm => cm.HareketTipi == type);
                }

                // Kullanıcı filtresi
                var userId = (int)(cmbUser.SelectedValue ?? 0);
                if (userId > 0)
                {
                    query = query.Where(cm => cm.KullaniciId == userId);
                }

                var list = query.OrderByDescending(cm => cm.TarihSaat).ToList();

                dgvMovements.Rows.Clear();

                foreach (var movement in list)
                {
                    var row = new object[]
                    {
                        movement.TarihSaat.ToString("dd.MM.yyyy HH:mm"),
                        movement.HareketTipi,
                        $"₺{movement.Tutar:F2}",
                        movement.Kullanici?.Username ?? "-",
                        movement.Aciklama ?? "",
                        movement.IlgiliSatisId?.ToString() ?? "-"
                    };

                    var rowIndex = dgvMovements.Rows.Add(row);
                    
                    // Hareket tipi rengini ayarla
                    if (movement.HareketTipi == "Yukleme")
                    {
                        dgvMovements.Rows[rowIndex].Cells["HareketTipi"].Style.ForeColor = SecondaryColor;
                    }
                    else
                    {
                        dgvMovements.Rows[rowIndex].Cells["HareketTipi"].Style.ForeColor = AccentColor;
                    }

                    // Tutar rengini ayarla
                    if (movement.Tutar > 0)
                    {
                        dgvMovements.Rows[rowIndex].Cells["Tutar"].Style.ForeColor = SecondaryColor;
                    }
                    else
                    {
                        dgvMovements.Rows[rowIndex].Cells["Tutar"].Style.ForeColor = AccentColor;
                    }

                    // Kart hareketi nesnesini Tag olarak sakla
                    dgvMovements.Rows[rowIndex].Tag = movement;
                }

                UpdateStats(list);
            }
            catch (Exception ex)
            {
                LogService.LogError($"Kart hareketleri yükleme hatası: {ex.Message}");
                MessageBox.Show("Kart hareketleri yüklenirken hata oluştu.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DgvMovements_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dgvMovements.Rows[e.RowIndex].Tag is CardMovement movement)
            {
                if (movement.IlgiliSatisId.HasValue)
                {
                    MessageBox.Show($"İlgili satış detayı açılacak: {movement.IlgiliSatisId}", "Satış Detayı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("Bu hareket için ilgili satış bulunmuyor.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        private void UpdateStats(System.Collections.Generic.List<CardMovement> movements)
        {
            lblTotalMovements.Text = $"Toplam Hareket: {movements.Count}";
            var totalAmount = movements.Sum(m => m.Tutar);
            lblTotalAmount.Text = $"Toplam Tutar: ₺{totalAmount:F2}";
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            context?.Dispose();
            base.OnFormClosing(e);
        }
    }
}


