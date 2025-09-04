using MarketOtomasyon.Data;
using MarketOtomasyon.Models;
using MarketOtomasyon.Services;
using Microsoft.EntityFrameworkCore;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace MarketOtomasyon.Forms
{
    public class CardManagementForm : Form
    {
        private readonly User currentUser;
        private TextBox txtSearch = null!;
        private ComboBox cmbStatus = null!;
        private Button btnAdd = null!;
        private Button btnEdit = null!;
        private Button btnDelete = null!;
        private Button btnRefresh = null!;
        private Button btnTopUp = null!;
        private Button btnMovements = null!;
        private DataGridView dgvCards = null!;
        private Panel statsPanel = null!;
        private Label lblTotalCards = null!, lblActiveCards = null!, lblTotalBalance = null!;

        // Sade renk paleti
        private readonly Color PrimaryColor = Color.FromArgb(59, 130, 246); // #3B82F6 (Mavi)
        private readonly Color SecondaryColor = Color.FromArgb(34, 197, 94); // #22C55E (Yeşil)
        private readonly Color AccentColor = Color.FromArgb(239, 68, 68); // #EF4444 (Kırmızı)
        private readonly Color BackgroundColor = Color.FromArgb(249, 250, 251); // #F9FAFB
        private readonly Color CardBackgroundColor = Color.White;
        private readonly Color TextColor = Color.FromArgb(17, 24, 39); // #111827
        private readonly Color BorderColor = Color.FromArgb(229, 231, 235); // #E5E7EB

        private MarketDbContext context;
        private List<Card> cards = new List<Card>();
        private Card? selectedCard;

        public CardManagementForm(User currentUser)
        {
            this.currentUser = currentUser;
            context = new MarketDbContext();
            InitializeComponent();
            LoadCards();
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();

            // Form ayarları
            this.Text = "Kart Yönetimi";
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
                Text = "Kart Yönetimi",
                Font = new Font("Segoe UI", 24F, FontStyle.Bold),
                ForeColor = TextColor,
                AutoSize = true,
                Location = new Point(20, 20)
            };

            // Üst kontrol paneli - UsersForm tarzında daha kompakt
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
                Size = new Size(250, 30),
                Font = new Font("Segoe UI", 12F),
                BorderStyle = BorderStyle.FixedSingle,
                PlaceholderText = "Kart numarası veya sahip adı ara..."
            };
            txtSearch.TextChanged += TxtSearch_TextChanged;

            // Durum filtresi etiketi
            var statusLabel = new Label
            {
                Text = "Durum:",
                Location = new Point(330, 20),
                AutoSize = true,
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                ForeColor = TextColor
            };

            // Durum filtresi
            cmbStatus = new ComboBox
            {
                Location = new Point(390, 15),
                Size = new Size(120, 30),
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 12F)
            };
            cmbStatus.Items.AddRange(new object[] { "Tümü", "Aktif", "Pasif" });
            cmbStatus.SelectedIndex = 0;
            cmbStatus.SelectedIndexChanged += CmbStatus_SelectedIndexChanged;

            // Butonlar - UsersForm tarzında daha kompakt
            btnAdd = new Button
            {
                Text = "Ekle",
                Location = new Point(530, 15),
                Size = new Size(100, 30),
                BackColor = SecondaryColor,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnAdd.Click += BtnAdd_Click;

            btnEdit = new Button
            {
                Text = "Düzenle",
                Location = new Point(650, 15),
                Size = new Size(100, 30),
                BackColor = PrimaryColor,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnEdit.Click += BtnEdit_Click;

            btnDelete = new Button
            {
                Text = "Sil",
                Location = new Point(770, 15),
                Size = new Size(100, 30),
                BackColor = AccentColor,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnDelete.Click += BtnDelete_Click;

            btnTopUp = new Button
            {
                Text = "Yükle",
                Location = new Point(890, 15),
                Size = new Size(100, 30),
                BackColor = SecondaryColor,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnTopUp.Click += BtnTopUp_Click;

            controlPanel.Controls.AddRange(new Control[] { 
                searchLabel, txtSearch, statusLabel, cmbStatus, btnAdd, btnEdit, btnDelete, btnTopUp, btnMovements, btnRefresh 
            });

            // İstatistik paneli
            statsPanel = new Panel
            {
                Location = new Point(20, 160),
                Size = new Size(1140, 80),
                BackColor = CardBackgroundColor,
                BorderStyle = BorderStyle.FixedSingle
            };

            lblTotalCards = new Label
            {
                Text = "Toplam Kart: 0",
                Location = new Point(20, 20),
                AutoSize = true,
                Font = new Font("Segoe UI", 14F, FontStyle.Bold),
                ForeColor = TextColor
            };

            lblActiveCards = new Label
            {
                Text = "Aktif Kart: 0",
                Location = new Point(300, 20),
                AutoSize = true,
                Font = new Font("Segoe UI", 14F, FontStyle.Bold),
                ForeColor = SecondaryColor
            };

            lblTotalBalance = new Label
            {
                Text = "Toplam Bakiye: ₺0.00",
                Location = new Point(570, 20),
                AutoSize = true,
                Font = new Font("Segoe UI", 14F, FontStyle.Bold),
                ForeColor = PrimaryColor
            };

            statsPanel.Controls.AddRange(new Control[] { lblTotalCards, lblActiveCards, lblTotalBalance });

            // DataGridView - Kartları liste olarak göstermek için
            dgvCards = new DataGridView
            {
                Location = new Point(20, 260),
                Size = new Size(1140, 500),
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
            dgvCards.DefaultCellStyle.SelectionBackColor = PrimaryColor;
            dgvCards.DefaultCellStyle.SelectionForeColor = Color.White;
            dgvCards.ColumnHeadersDefaultCellStyle.BackColor = PrimaryColor;
            dgvCards.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvCards.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            dgvCards.EnableHeadersVisualStyles = false;

            // Sütunları ayarla
            dgvCards.Columns.Add("KartNumarasi", "Kart Numarası");
            dgvCards.Columns.Add("SahipAdi", "Sahip Adı");
            dgvCards.Columns.Add("Bakiye", "Bakiye");
            dgvCards.Columns.Add("Durum", "Durum");
            dgvCards.Columns.Add("SonIslemTarihi", "Son İşlem Tarihi");

            // Sütun genişliklerini ayarla
            dgvCards.Columns["KartNumarasi"].Width = 200;
            dgvCards.Columns["SahipAdi"].Width = 250;
            dgvCards.Columns["Bakiye"].Width = 150;
            dgvCards.Columns["Durum"].Width = 100;
            dgvCards.Columns["SonIslemTarihi"].Width = 200;

            dgvCards.SelectionChanged += DgvCards_SelectionChanged;
            dgvCards.CellDoubleClick += DgvCards_CellDoubleClick;

            mainPanel.Controls.AddRange(new Control[] { titleLabel, controlPanel, statsPanel, dgvCards });
            this.Controls.Add(mainPanel);

            this.ResumeLayout(false);
        }

        private void LoadCards()
        {
            try
            {
                dgvCards.Rows.Clear();
                cards = context.Cards.Include(c => c.CardMovements).ToList();

                foreach (var card in cards)
                {
                    var lastMovement = card.CardMovements?.OrderByDescending(m => m.TarihSaat).FirstOrDefault();
                    var lastMovementDate = lastMovement?.TarihSaat.ToString("dd/MM/yyyy HH:mm") ?? "İşlem yok";

                    var row = new object[]
                    {
                        card.KartNumarasi,
                        card.SahipAdi ?? "Belirtilmemiş",
                        $"₺{card.Bakiye:F2}",
                        card.AktifMi ? "Aktif" : "Pasif",
                        lastMovementDate
                    };

                    var rowIndex = dgvCards.Rows.Add(row);
                    
                    // Bakiye rengini ayarla
                    if (card.Bakiye > 0)
                    {
                        dgvCards.Rows[rowIndex].Cells["Bakiye"].Style.ForeColor = SecondaryColor;
                    }
                    else
                    {
                        dgvCards.Rows[rowIndex].Cells["Bakiye"].Style.ForeColor = AccentColor;
                    }

                    // Durum rengini ayarla
                    if (card.AktifMi)
                    {
                        dgvCards.Rows[rowIndex].Cells["Durum"].Style.ForeColor = SecondaryColor;
                    }
                    else
                    {
                        dgvCards.Rows[rowIndex].Cells["Durum"].Style.ForeColor = AccentColor;
                    }

                    // Kart nesnesini Tag olarak sakla
                    dgvCards.Rows[rowIndex].Tag = card;
                }

                UpdateStats();
            }
            catch (Exception ex)
            {
                LogService.LogError($"Kartlar yüklenirken hata: {ex.Message}");
                MessageBox.Show($"Kartlar yüklenirken hata oluştu: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DgvCards_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvCards.SelectedRows.Count > 0)
            {
                selectedCard = dgvCards.SelectedRows[0].Tag as Card;
            }
            else
            {
                selectedCard = null;
            }
        }

        private void DgvCards_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && selectedCard != null)
            {
                var cardEditForm = new CardEditForm(selectedCard);
                if (cardEditForm.ShowDialog() == DialogResult.OK)
                {
                    LoadCards();
                }
            }
        }

        private void UpdateStats()
        {
            var totalCards = cards.Count;
            var activeCards = cards.Count(c => c.AktifMi);
            var totalBalance = cards.Sum(c => c.Bakiye);

            lblTotalCards.Text = $"Toplam Kart: {totalCards}";
            lblActiveCards.Text = $"Aktif Kart: {activeCards}";
            lblTotalBalance.Text = $"Toplam Bakiye: ₺{totalBalance:F2}";
        }

        private void TxtSearch_TextChanged(object sender, EventArgs e)
        {
            FilterCards();
        }

        private void CmbStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            FilterCards();
        }

        private void FilterCards()
        {
            var searchText = txtSearch.Text.ToLower();
            var statusFilter = cmbStatus.Text;

            var filteredCards = cards.Where(card =>
                (string.IsNullOrEmpty(searchText) || 
                 card.KartNumarasi.ToLower().Contains(searchText) || 
                 (card.SahipAdi?.ToLower().Contains(searchText) ?? false)) &&
                (statusFilter == "Tümü" || 
                 (statusFilter == "Aktif" && card.AktifMi) || 
                 (statusFilter == "Pasif" && !card.AktifMi))
            ).ToList();

            dgvCards.Rows.Clear();
            foreach (var card in filteredCards)
            {
                var lastMovement = card.CardMovements?.OrderByDescending(m => m.TarihSaat).FirstOrDefault();
                var lastMovementDate = lastMovement?.TarihSaat.ToString("dd/MM/yyyy HH:mm") ?? "İşlem yok";

                var row = new object[]
                {
                    card.KartNumarasi,
                    card.SahipAdi ?? "Belirtilmemiş",
                    $"₺{card.Bakiye:F2}",
                    card.AktifMi ? "Aktif" : "Pasif",
                    lastMovementDate
                };

                var rowIndex = dgvCards.Rows.Add(row);
                
                // Bakiye rengini ayarla
                if (card.Bakiye > 0)
                {
                    dgvCards.Rows[rowIndex].Cells["Bakiye"].Style.ForeColor = SecondaryColor;
                }
                else
                {
                    dgvCards.Rows[rowIndex].Cells["Bakiye"].Style.ForeColor = AccentColor;
                }

                // Durum rengini ayarla
                if (card.AktifMi)
                {
                    dgvCards.Rows[rowIndex].Cells["Durum"].Style.ForeColor = SecondaryColor;
                }
                else
                {
                    dgvCards.Rows[rowIndex].Cells["Durum"].Style.ForeColor = AccentColor;
                }

                // Kart nesnesini Tag olarak sakla
                dgvCards.Rows[rowIndex].Tag = card;
            }
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            var cardRegistrationForm = new CardRegistrationForm(currentUser);
            if (cardRegistrationForm.ShowDialog() == DialogResult.OK)
            {
                LoadCards();
            }
        }

        private void BtnEdit_Click(object sender, EventArgs e)
        {
            if (selectedCard == null)
            {
                MessageBox.Show("Lütfen düzenlenecek kartı seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var cardEditForm = new CardEditForm(selectedCard);
            if (cardEditForm.ShowDialog() == DialogResult.OK)
            {
                LoadCards();
            }
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (selectedCard == null)
            {
                MessageBox.Show("Lütfen silinecek kartı seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var result = MessageBox.Show(
                $"'{selectedCard.KartNumarasi}' kartını silmek istediğinizden emin misiniz?\n\nBu işlem geri alınamaz!",
                "Kart Silme Onayı",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                try
                {
                    // Önce kart hareketlerini sil
                    var movements = context.CardMovements.Where(cm => cm.KartId == selectedCard.Id).ToList();
                    context.CardMovements.RemoveRange(movements);

                    // Sonra kartı sil
                    context.Cards.Remove(selectedCard);
                    context.SaveChanges();

                    LogService.LogInfo($"Kart silindi: {selectedCard.KartNumarasi}");
                    MessageBox.Show("Kart başarıyla silindi.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadCards();
                }
                catch (Exception ex)
                {
                    LogService.LogError($"Kart silme hatası: {ex.Message}");
                    MessageBox.Show($"Kart silinirken hata oluştu: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void BtnTopUp_Click(object sender, EventArgs e)
        {
            if (selectedCard == null)
            {
                MessageBox.Show("Lütfen yüklenecek kartı seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var cardTopUpForm = new CardTopUpForm(selectedCard);
            if (cardTopUpForm.ShowDialog() == DialogResult.OK)
            {
                LoadCards();
            }
        }

        private void BtnMovements_Click(object sender, EventArgs e)
        {
            var cardMovementsForm = new CardMovementsForm(currentUser);
            cardMovementsForm.ShowDialog();
        }

        private void BtnRefresh_Click(object sender, EventArgs e)
        {
            LoadCards();
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            context?.Dispose();
            base.OnFormClosing(e);
        }
    }
}

