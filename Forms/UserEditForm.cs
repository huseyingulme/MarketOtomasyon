using MarketOtomasyon.Data;
using MarketOtomasyon.Models;
using MarketOtomasyon.Services;
using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace MarketOtomasyon.Forms
{
    public partial class UserEditForm : Form
    {
        private MarketDbContext context;
        private User? existingUser;

        // Form kontrolleri
        private TextBox txtUsername, txtPassword, txtConfirmPassword;
        private ComboBox cmbRole;
        private CheckBox chkIsActive;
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

        public UserEditForm(User? existingUser = null)
        {
            this.existingUser = existingUser;
            context = new MarketDbContext();
            InitializeComponent();
            LoadUserData();
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();

            // Form ayarları
            this.Text = existingUser == null ? "Yeni Kullanıcı" : "Kullanıcı Düzenle";
            this.Size = new Size(600, 700);
            this.MinimumSize = new Size(500, 600);
            this.StartPosition = FormStartPosition.CenterParent;
            this.BackColor = BackgroundColor;
            this.Font = new Font("Segoe UI", 10F);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.KeyPreview = true;
            this.KeyDown += UserEditForm_KeyDown;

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
                Text = existingUser == null ? "Yeni Kullanıcı" : "Kullanıcı Düzenle",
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

            // Kullanıcı adı
            var lblUsername = new Label
            {
                Text = "Kullanıcı Adı:",
                Location = new Point(30, y),
                AutoSize = true,
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                ForeColor = TextColor
            };

            txtUsername = new TextBox
            {
                Location = new Point(30, y + 30),
                Size = new Size(480, 30),
                Font = new Font("Segoe UI", 12F),
                BorderStyle = BorderStyle.FixedSingle
            };

            y += 80;

            // Şifre
            var lblPassword = new Label
            {
                Text = "Şifre:",
                Location = new Point(30, y),
                AutoSize = true,
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                ForeColor = TextColor
            };

            txtPassword = new TextBox
            {
                Location = new Point(30, y + 30),
                Size = new Size(480, 30),
                Font = new Font("Segoe UI", 12F),
                BorderStyle = BorderStyle.FixedSingle,
                PasswordChar = '*'
            };

            y += 80;

            // Şifre tekrar
            var lblConfirmPassword = new Label
            {
                Text = "Şifre Tekrar:",
                Location = new Point(30, y),
                AutoSize = true,
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                ForeColor = TextColor
            };

            txtConfirmPassword = new TextBox
            {
                Location = new Point(30, y + 30),
                Size = new Size(480, 30),
                Font = new Font("Segoe UI", 12F),
                BorderStyle = BorderStyle.FixedSingle,
                PasswordChar = '*'
            };

            y += 80;

            // Rol
            var lblRole = new Label
            {
                Text = "Rol:",
                Location = new Point(30, y),
                AutoSize = true,
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                ForeColor = TextColor
            };

            cmbRole = new ComboBox
            {
                Location = new Point(30, y + 30),
                Size = new Size(480, 30),
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 12F)
            };
            cmbRole.Items.AddRange(new object[] { "Admin", "Kasiyer" });
            cmbRole.SelectedIndex = 1; // Kasiyer varsayılan

            y += 80;

            // Aktif durumu
            chkIsActive = new CheckBox
            {
                Text = "Kullanıcı Aktif",
                Location = new Point(30, y),
                Size = new Size(200, 30),
                Font = new Font("Segoe UI", 12F),
                ForeColor = TextColor,
                Checked = true
            };

            y += 60;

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
                lblUsername, txtUsername, lblPassword, txtPassword,
                lblConfirmPassword, txtConfirmPassword, lblRole, cmbRole,
                chkIsActive, lblStatus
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

        private void LoadUserData()
        {
            if (existingUser != null)
            {
                txtUsername.Text = existingUser.Username;
                txtPassword.Clear();
                txtConfirmPassword.Clear();
                cmbRole.Text = existingUser.Role;
                chkIsActive.Checked = existingUser.IsActive;
            }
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

                    if (existingUser == null)
                    {
                        // Yeni kullanıcı ekle
                        var user = new User
                        {
                            Username = txtUsername.Text.Trim(),
                            PasswordHash = PasswordService.HashPassword(txtPassword.Text),
                            Role = cmbRole.Text,
                            IsActive = chkIsActive.Checked,
                            CreatedAt = DateTime.Now
                        };

                        context.Users.Add(user);
                        LogService.LogInfo($"Yeni kullanıcı eklendi: {user.Username}");
                    }
                    else
                    {
                        // Mevcut kullanıcıyı güncelle
                        existingUser.Username = txtUsername.Text.Trim();
                        if (!string.IsNullOrEmpty(txtPassword.Text))
                        {
                            existingUser.PasswordHash = PasswordService.HashPassword(txtPassword.Text);
                        }
                        existingUser.Role = cmbRole.Text;
                        existingUser.IsActive = chkIsActive.Checked;
                        existingUser.UpdatedAt = DateTime.Now;

                        LogService.LogInfo($"Kullanıcı güncellendi: {existingUser.Username}");
                    }

                    context.SaveChanges();

                    lblStatus.Text = existingUser == null ? "Kullanıcı eklendi!" : "Kullanıcı güncellendi!";
                    lblStatus.ForeColor = SecondaryColor;

                    var message = existingUser == null ? "Kullanıcı başarıyla eklendi!" : "Kullanıcı başarıyla güncellendi!";
                    ShowSuccess(message);

                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                catch (Exception ex)
                {
                    LogService.LogError($"Kullanıcı kaydetme hatası: {ex.Message}");
                    ShowError($"Kullanıcı kaydedilirken hata oluştu: {ex.Message}");
                    ResetSaveButton();
                }
            }
        }

        private bool ValidateForm()
        {
            if (string.IsNullOrWhiteSpace(txtUsername.Text))
            {
                ShowError("Kullanıcı adı gereklidir.", txtUsername);
                return false;
            }

            if (existingUser == null && string.IsNullOrEmpty(txtPassword.Text))
            {
                ShowError("Şifre gereklidir.", txtPassword);
                return false;
            }

            if (!string.IsNullOrEmpty(txtPassword.Text) && txtPassword.Text != txtConfirmPassword.Text)
            {
                ShowError("Şifreler eşleşmiyor.", txtConfirmPassword);
                return false;
            }

            if (string.IsNullOrEmpty(cmbRole.Text))
            {
                ShowError("Rol seçiniz.", cmbRole);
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
            lblStatus.Text = existingUser == null ? "Yeni kullanıcı ekleniyor..." : "Kullanıcı düzenleniyor...";
            lblStatus.ForeColor = SecondaryColor;
        }

        private void UserEditForm_KeyDown(object sender, KeyEventArgs e)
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
