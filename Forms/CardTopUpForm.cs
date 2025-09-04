using MarketOtomasyon.Data;
using MarketOtomasyon.Models;
using MarketOtomasyon.Services;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace MarketOtomasyon.Forms
{
    public class CardTopUpForm : Form
    {
        private readonly Card card;
        private MarketDbContext context;
        private NumericUpDown numAmount = null!;
        private TextBox txtNote = null!;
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

        public CardTopUpForm(Card card)
        {
            this.card = card;
            context = new MarketDbContext();
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();

            // Form ayarları
            this.Text = "Kart Bakiye Yükleme";
            this.Size = new Size(500, 500);
            this.MinimumSize = new Size(400, 400);
            this.StartPosition = FormStartPosition.CenterParent;
            this.BackColor = BackgroundColor;
            this.Font = new Font("Segoe UI", 10F);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.KeyPreview = true;
            this.KeyDown += CardTopUpForm_KeyDown;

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
                Text = "Kart Bakiye Yükleme",
                Font = new Font("Segoe UI", 20F, FontStyle.Bold),
                ForeColor = TextColor,
                AutoSize = true,
                Location = new Point(20, 20)
            };

            // Kart bilgileri
            var lblCardNumber = new Label
            {
                Text = "Kart Numarası:",
                Location = new Point(30, 80),
                AutoSize = true,
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                ForeColor = TextColor
            };

            var txtCardNumber = new TextBox
            {
                Text = card.KartNumarasi,
                Location = new Point(30, 110),
                Size = new Size(420, 30),
                Font = new Font("Segoe UI", 12F),
                BorderStyle = BorderStyle.FixedSingle,
                ReadOnly = true,
                BackColor = Color.FromArgb(243, 244, 246)
            };

            var lblOwnerName = new Label
            {
                Text = "Sahip Adı:",
                Location = new Point(30, 160),
                AutoSize = true,
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                ForeColor = TextColor
            };

            var txtOwnerName = new TextBox
            {
                Text = card.SahipAdi ?? "Belirtilmemiş",
                Location = new Point(30, 190),
                Size = new Size(420, 30),
                Font = new Font("Segoe UI", 12F),
                BorderStyle = BorderStyle.FixedSingle,
                ReadOnly = true,
                BackColor = Color.FromArgb(243, 244, 246)
            };

            var lblCurrentBalance = new Label
            {
                Text = "Mevcut Bakiye:",
                Location = new Point(30, 240),
                AutoSize = true,
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                ForeColor = TextColor
            };

            var txtCurrentBalance = new TextBox
            {
                Text = $"₺{card.Bakiye:F2}",
                Location = new Point(30, 270),
                Size = new Size(420, 30),
                Font = new Font("Segoe UI", 12F),
                BorderStyle = BorderStyle.FixedSingle,
                ReadOnly = true,
                BackColor = Color.FromArgb(243, 244, 246)
            };

            // Yüklenecek miktar
            var lblAmount = new Label
            {
                Text = "Yüklenecek Miktar (₺):",
                Location = new Point(30, 320),
                AutoSize = true,
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                ForeColor = TextColor
            };

            numAmount = new NumericUpDown
            {
                Location = new Point(30, 350),
                Size = new Size(420, 30),
                Font = new Font("Segoe UI", 12F),
                Minimum = 0.01m,
                Maximum = 10000m,
                DecimalPlaces = 2,
                Value = 10.00m
            };

            // Not
            var lblNote = new Label
            {
                Text = "Not (İsteğe bağlı):",
                Location = new Point(30, 390),
                AutoSize = true,
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                ForeColor = TextColor
            };

            txtNote = new TextBox
            {
                Location = new Point(30, 420),
                Size = new Size(420, 30),
                Font = new Font("Segoe UI", 12F),
                BorderStyle = BorderStyle.FixedSingle,
                PlaceholderText = "Yükleme notu..."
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
                Text = "Yükle",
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
                titleLabel, lblCardNumber, txtCardNumber, lblOwnerName, txtOwnerName,
                lblCurrentBalance, txtCurrentBalance, lblAmount, numAmount, lblNote, txtNote, buttonPanel 
            });
            this.Controls.Add(mainPanel);

            this.ResumeLayout(false);
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            if (numAmount.Value <= 0)
            {
                MessageBox.Show("Lütfen geçerli bir miktar giriniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                numAmount.Focus();
                return;
            }

            try
            {
                var amount = numAmount.Value;
                var note = txtNote.Text.Trim();

                // Kart bakiyesini güncelle
                card.Bakiye += amount;

                // Kart hareketi kaydet
                var cardMovement = new CardMovement
                {
                    KartId = card.Id,
                    HareketTipi = "Yukleme",
                    Tutar = amount,
                    Aciklama = note,
                    TarihSaat = DateTime.Now,
                    KullaniciId = 1 // Geçici olarak 1, gerçek kullanıcı ID'si kullanılmalı
                };

                context.CardMovements.Add(cardMovement);
                context.SaveChanges();

                LogService.LogInfo($"Kart bakiyesi yüklendi: {card.KartNumarasi} - ₺{amount:F2}");
                MessageBox.Show($"Kart bakiyesi başarıyla yüklendi!\nYeni bakiye: ₺{card.Bakiye:F2}", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                LogService.LogError($"Kart bakiye yükleme hatası: {ex.Message}");
                MessageBox.Show($"Bakiye yüklenirken hata oluştu: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void CardTopUpForm_KeyDown(object sender, KeyEventArgs e)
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


