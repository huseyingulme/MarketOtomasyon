using MarketOtomasyon.Data;
using MarketOtomasyon.Models;
using MarketOtomasyon.Services;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace MarketOtomasyon.Forms
{
    public class CardEditForm : Form
    {
        private readonly Card card;
        private MarketDbContext context;
        private TextBox txtOwnerName = null!;
        private CheckBox chkActive = null!;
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

        public CardEditForm(Card card)
        {
            this.card = card;
            context = new MarketDbContext();
            InitializeComponent();
            LoadCardData();
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();

            // Form ayarları
            this.Text = "Kart Düzenle";
            this.Size = new Size(600, 500);
            this.MinimumSize = new Size(500, 400);
            this.StartPosition = FormStartPosition.CenterParent;
            this.BackColor = BackgroundColor;
            this.Font = new Font("Segoe UI", 10F);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.KeyPreview = true;
            this.KeyDown += CardEditForm_KeyDown;

            // Ana panel
            var mainPanel = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(30),
                BackColor = BackgroundColor
            };

            // Başlık
            var titleLabel = new Label
            {
                Text = "Kart Düzenle",
                Font = new Font("Segoe UI", 24F, FontStyle.Bold),
                ForeColor = TextColor,
                AutoSize = true,
                Location = new Point(30, 30)
            };

            // Ana içerik paneli
            var contentPanel = new Panel
            {
                Location = new Point(30, 80),
                Size = new Size(520, 300),
                BackColor = CardBackgroundColor,
                BorderStyle = BorderStyle.FixedSingle
            };

            // Kart numarası (salt okunur)
            var lblCardNumber = new Label
            {
                Text = "Kart Numarası:",
                Location = new Point(30, 30),
                AutoSize = true,
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                ForeColor = TextColor
            };

            var txtCardNumber = new TextBox
            {
                Text = card.KartNumarasi,
                Location = new Point(30, 60),
                Size = new Size(460, 35),
                Font = new Font("Segoe UI", 12F),
                BorderStyle = BorderStyle.FixedSingle,
                ReadOnly = true,
                BackColor = Color.FromArgb(243, 244, 246),
                ForeColor = Color.FromArgb(107, 114, 128)
            };

            // Mevcut bakiye (salt okunur)
            var lblCurrentBalance = new Label
            {
                Text = "Mevcut Bakiye:",
                Location = new Point(30, 110),
                AutoSize = true,
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                ForeColor = TextColor
            };

            var txtCurrentBalance = new TextBox
            {
                Text = $"₺{card.Bakiye:F2}",
                Location = new Point(30, 140),
                Size = new Size(460, 35),
                Font = new Font("Segoe UI", 12F),
                BorderStyle = BorderStyle.FixedSingle,
                ReadOnly = true,
                BackColor = Color.FromArgb(243, 244, 246),
                ForeColor = card.Bakiye > 0 ? SecondaryColor : AccentColor
            };

            // Sahip adı
            var lblOwnerName = new Label
            {
                Text = "Sahip Adı:",
                Location = new Point(30, 190),
                AutoSize = true,
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                ForeColor = TextColor
            };

            txtOwnerName = new TextBox
            {
                Location = new Point(30, 220),
                Size = new Size(460, 35),
                Font = new Font("Segoe UI", 12F),
                BorderStyle = BorderStyle.FixedSingle,
                MaxLength = 100
            };

            // Aktif durumu
            chkActive = new CheckBox
            {
                Text = "Kart Aktif",
                Location = new Point(30, 270),
                Size = new Size(200, 25),
                Font = new Font("Segoe UI", 12F),
                ForeColor = TextColor,
                Checked = true
            };

            contentPanel.Controls.AddRange(new Control[] { 
                lblCardNumber, txtCardNumber, lblCurrentBalance, txtCurrentBalance,
                lblOwnerName, txtOwnerName, chkActive 
            });

            // Buton paneli
            var buttonPanel = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 80,
                BackColor = CardBackgroundColor,
                Padding = new Padding(30)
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
            mainPanel.Controls.AddRange(new Control[] { titleLabel, contentPanel, buttonPanel });
            this.Controls.Add(mainPanel);

            this.ResumeLayout(false);
        }

        private void LoadCardData()
        {
            txtOwnerName.Text = card.SahipAdi ?? "";
            chkActive.Checked = card.AktifMi;
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtOwnerName.Text.Trim()))
            {
                MessageBox.Show("Sahip adı boş olamaz!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtOwnerName.Focus();
                return;
            }

            try
            {
                card.SahipAdi = txtOwnerName.Text.Trim();
                card.AktifMi = chkActive.Checked;

                context.SaveChanges();

                LogService.LogInfo($"Kart güncellendi: {card.KartNumarasi}");
                MessageBox.Show("Kart başarıyla güncellendi!", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                LogService.LogError($"Kart güncelleme hatası: {ex.Message}");
                MessageBox.Show($"Kart güncellenirken hata oluştu: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void CardEditForm_KeyDown(object sender, KeyEventArgs e)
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

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            context?.Dispose();
            base.OnFormClosing(e);
        }
    }
}
