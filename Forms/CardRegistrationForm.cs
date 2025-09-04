using MarketOtomasyon.Data;
using MarketOtomasyon.Models;
using MarketOtomasyon.Services;
using System.Drawing;
using System.Windows.Forms;

namespace MarketOtomasyon.Forms
{
    public class CardRegistrationForm : Form
    {
        private readonly User currentUser;
        private TextBox txtCardNumber = null!;
        private TextBox txtOwnerName = null!;
        private NumericUpDown numInitialBalance = null!;
        private CheckBox chkActive = null!;
        private Button btnReadCard = null!;
        private Button btnSave = null!;
        private Button btnCancel = null!;

        // Sade renk paleti
        private readonly Color PrimaryColor = Color.FromArgb(59, 130, 246); // #3B82F6 (Mavi)
        private readonly Color SecondaryColor = Color.FromArgb(34, 197, 94); // #22C55E (Yeşil)
        private readonly Color AccentColor = Color.FromArgb(239, 68, 68); // #EF4444 (Kırmızı)
        private readonly Color BackgroundColor = Color.FromArgb(249, 250, 251); // #F9FAFB
        private readonly Color CardBackgroundColor = Color.White;
        private readonly Color TextColor = Color.FromArgb(17, 24, 39); // #111827
        private readonly Color BorderColor = Color.FromArgb(229, 231, 235); // #E5E7EB

        public CardRegistrationForm(User currentUser)
        {
            this.currentUser = currentUser;
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();

            // Form ayarları
            this.Text = "Yeni Kart Kaydı";
            this.Size = new Size(500, 600);
            this.MinimumSize = new Size(400, 500);
            this.StartPosition = FormStartPosition.CenterParent;
            this.BackColor = BackgroundColor;
            this.Font = new Font("Segoe UI", 10F);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.KeyPreview = true;
            this.KeyDown += CardRegistrationForm_KeyDown;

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
                Text = "Yeni Kart Kaydı",
                Font = new Font("Segoe UI", 20F, FontStyle.Bold),
                ForeColor = TextColor,
                AutoSize = true,
                Location = new Point(20, 20)
            };

            // Kart numarası
            var lblCardNumber = new Label
            {
                Text = "Kart Numarası:",
                Location = new Point(30, 80),
                AutoSize = true,
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                ForeColor = TextColor
            };

            txtCardNumber = new TextBox
            {
                Location = new Point(30, 110),
                Size = new Size(300, 30),
                Font = new Font("Segoe UI", 12F),
                BorderStyle = BorderStyle.FixedSingle,
                PlaceholderText = "Kart numarasını giriniz..."
            };

            btnReadCard = new Button
            {
                Text = "Kart Oku",
                Location = new Point(350, 110),
                Size = new Size(100, 30),
                BackColor = PrimaryColor,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnReadCard.Click += BtnReadCard_Click;

            // Sahip adı
            var lblOwnerName = new Label
            {
                Text = "Sahip Adı:",
                Location = new Point(30, 160),
                AutoSize = true,
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                ForeColor = TextColor
            };

            txtOwnerName = new TextBox
            {
                Location = new Point(30, 190),
                Size = new Size(420, 30),
                Font = new Font("Segoe UI", 12F),
                BorderStyle = BorderStyle.FixedSingle,
                PlaceholderText = "Kart sahibinin adını giriniz..."
            };

            // Başlangıç bakiyesi
            var lblInitialBalance = new Label
            {
                Text = "Başlangıç Bakiyesi (₺):",
                Location = new Point(30, 240),
                AutoSize = true,
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                ForeColor = TextColor
            };

            numInitialBalance = new NumericUpDown
            {
                Location = new Point(30, 270),
                Size = new Size(420, 30),
                Font = new Font("Segoe UI", 12F),
                Minimum = 0m,
                Maximum = 10000m,
                DecimalPlaces = 2,
                Value = 0.00m
            };

            // Aktif durumu
            chkActive = new CheckBox
            {
                Text = "Kart Aktif",
                Location = new Point(30, 320),
                Size = new Size(200, 30),
                Font = new Font("Segoe UI", 12F),
                ForeColor = TextColor,
                Checked = true
            };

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
                Location = new Point(150, 20),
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
                Location = new Point(290, 20),
                Size = new Size(120, 40),
                BackColor = AccentColor,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnCancel.Click += BtnCancel_Click;

            buttonPanel.Controls.AddRange(new Control[] { btnSave, btnCancel });
            mainPanel.Controls.AddRange(new Control[] { 
                titleLabel, lblCardNumber, txtCardNumber, btnReadCard, lblOwnerName, txtOwnerName,
                lblInitialBalance, numInitialBalance, chkActive, buttonPanel 
            });
            this.Controls.Add(mainPanel);

            this.ResumeLayout(false);
        }

        private void BtnReadCard_Click(object sender, EventArgs e)
        {
            try
            {
                // Kart okuyucu servisi ile kart numarasını oku
                var cardNumber = CardReaderService.ReadCardNumber();
                if (!string.IsNullOrEmpty(cardNumber))
                {
                    txtCardNumber.Text = cardNumber;
                    MessageBox.Show($"Kart başarıyla okundu: {cardNumber}", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("Kart okunamadı. Lütfen kartı tekrar deneyin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                LogService.LogError($"Kart okuma hatası: {ex.Message}");
                MessageBox.Show($"Kart okunurken hata oluştu: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtCardNumber.Text))
            {
                MessageBox.Show("Kart numarası gereklidir.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtCardNumber.Focus();
                return;
            }

            try
            {
                using var context = new MarketDbContext();
                
                // Kart numarasının benzersiz olup olmadığını kontrol et
                if (context.Cards.Any(c => c.KartNumarasi == txtCardNumber.Text.Trim()))
                {
                    MessageBox.Show("Bu kart numarası zaten kullanılmaktadır.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtCardNumber.Focus();
                    return;
                }

                // Yeni kart oluştur
                var card = new Card
                {
                    KartNumarasi = txtCardNumber.Text.Trim(),
                    SahipAdi = txtOwnerName.Text.Trim(),
                    Bakiye = numInitialBalance.Value,
                    AktifMi = chkActive.Checked,
                    OlusturmaTarihi = DateTime.Now
                };

                context.Cards.Add(card);
                context.SaveChanges();

                LogService.LogInfo($"Yeni kart kaydedildi: {card.KartNumarasi}");
                MessageBox.Show("Kart başarıyla kaydedildi!", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                LogService.LogError($"Kart kaydetme hatası: {ex.Message}");
                MessageBox.Show($"Kart kaydedilirken hata oluştu: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void CardRegistrationForm_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Control && e.KeyCode == Keys.S)
            {
                e.Handled = true;
                BtnSave_Click(sender, e);
            }
            if (e.KeyCode == Keys.Escape)
            {
                e.Handled = true;
                BtnCancel_Click(sender, e);
            }
        }
    }
}


