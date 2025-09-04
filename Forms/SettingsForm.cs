using MarketOtomasyon.Services;
using Newtonsoft.Json;
using System.Text;

namespace MarketOtomasyon.Forms
{
    public partial class SettingsForm : Form
    {
        private TextBox txtCompanyName, txtCompanyAddress, txtCompanyPhone;
        private NumericUpDown nudReceiptWidth, nudReceiptFontSize;
        private CheckBox chkAutoBackup, chkPrintReceipt, chkShowStockWarnings;
        private ComboBox cmbBackupFrequency;
        private Button btnSave, btnCancel, btnReset;
        private AppSettings settings;

        public SettingsForm()
        {
            LoadSettings();
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();
            
            // Form ayarları
            this.Text = "Market Otomasyon Enterprise - Sistem Ayarları";
            this.Size = new Size(700, 600);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(248, 249, 250);
            this.Font = new Font("Segoe UI", 10F);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;

            // Ana panel
            var mainPanel = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(20)
            };

            // Başlık
            var titleLabel = new Label
            {
                Text = "⚙️ SİSTEM AYARLARI",
                Font = new Font("Segoe UI", 18F, FontStyle.Bold),
                ForeColor = Color.FromArgb(52, 58, 64),
                TextAlign = ContentAlignment.MiddleCenter,
                Dock = DockStyle.Top,
                Height = 50
            };

            // Form paneli
            var formPanel = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(10),
                AutoScroll = true
            };

            var yPosition = 10;

            // Şirket Bilgileri Grubu
            var companyGroup = CreateGroupBox("Şirket Bilgileri", yPosition);
            yPosition += 120;

            var lblCompanyName = new Label { Text = "Şirket Adı:", Location = new Point(20, 25), AutoSize = true };
            txtCompanyName = new TextBox { Location = new Point(150, 22), Size = new Size(300, 25), Text = settings.CompanyName };

            var lblCompanyAddress = new Label { Text = "Adres:", Location = new Point(20, 55), AutoSize = true };
            txtCompanyAddress = new TextBox { Location = new Point(150, 52), Size = new Size(300, 25), Text = settings.CompanyAddress };

            var lblCompanyPhone = new Label { Text = "Telefon:", Location = new Point(20, 85), AutoSize = true };
            txtCompanyPhone = new TextBox { Location = new Point(150, 82), Size = new Size(300, 25), Text = settings.CompanyPhone };

            companyGroup.Controls.AddRange(new Control[] { lblCompanyName, txtCompanyName, lblCompanyAddress, txtCompanyAddress, lblCompanyPhone, txtCompanyPhone });

            // Fiş Ayarları Grubu
            var receiptGroup = CreateGroupBox("Fiş Ayarları", yPosition);
            yPosition += 120;

            var lblReceiptWidth = new Label { Text = "Fiş Genişliği:", Location = new Point(20, 25), AutoSize = true };
            nudReceiptWidth = new NumericUpDown { Location = new Point(150, 22), Size = new Size(100, 25), Minimum = 40, Maximum = 80, Value = settings.ReceiptWidth };

            var lblReceiptFontSize = new Label { Text = "Font Boyutu:", Location = new Point(20, 55), AutoSize = true };
            nudReceiptFontSize = new NumericUpDown { Location = new Point(150, 52), Size = new Size(100, 25), Minimum = 8, Maximum = 16, Value = settings.ReceiptFontSize };

            chkPrintReceipt = new CheckBox { Text = "Satış sonrası otomatik yazdır", Location = new Point(20, 85), AutoSize = true, Checked = settings.AutoPrintReceipt };

            receiptGroup.Controls.AddRange(new Control[] { lblReceiptWidth, nudReceiptWidth, lblReceiptFontSize, nudReceiptFontSize, chkPrintReceipt });

            // Sistem Ayarları Grubu
            var systemGroup = CreateGroupBox("Sistem Ayarları", yPosition);
            yPosition += 120;

            chkShowStockWarnings = new CheckBox { Text = "Düşük stok uyarıları göster", Location = new Point(20, 25), AutoSize = true, Checked = settings.ShowStockWarnings };

            chkAutoBackup = new CheckBox { Text = "Otomatik yedekleme", Location = new Point(20, 55), AutoSize = true, Checked = settings.AutoBackup };

            var lblBackupFrequency = new Label { Text = "Yedekleme Sıklığı:", Location = new Point(40, 85), AutoSize = true };
            cmbBackupFrequency = new ComboBox { Location = new Point(150, 82), Size = new Size(150, 25), DropDownStyle = ComboBoxStyle.DropDownList };
            cmbBackupFrequency.Items.AddRange(new object[] { "Günlük", "Haftalık", "Aylık" });
            cmbBackupFrequency.SelectedIndex = settings.BackupFrequency switch
            {
                "Daily" => 0,
                "Weekly" => 1,
                "Monthly" => 2,
                _ => 0
            };

            systemGroup.Controls.AddRange(new Control[] { chkShowStockWarnings, chkAutoBackup, lblBackupFrequency, cmbBackupFrequency });

            // Buton paneli
            var buttonPanel = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 60,
                Padding = new Padding(10)
            };

            btnSave = new Button
            {
                Text = "💾 Kaydet",
                Location = new Point(300, 15),
                Size = new Size(100, 30),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(46, 204, 113),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold)
            };
            btnSave.Click += BtnSave_Click;

            btnReset = new Button
            {
                Text = "🔄 Sıfırla",
                Location = new Point(410, 15),
                Size = new Size(100, 30),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(230, 126, 34),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold)
            };
            btnReset.Click += BtnReset_Click;

            btnCancel = new Button
            {
                Text = "❌ İptal",
                Location = new Point(520, 15),
                Size = new Size(100, 30),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(231, 76, 60),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold)
            };
            btnCancel.Click += BtnCancel_Click;

            buttonPanel.Controls.AddRange(new Control[] { btnSave, btnReset, btnCancel });

            // Ana panel'e kontrolleri ekle
            formPanel.Controls.AddRange(new Control[] { companyGroup, receiptGroup, systemGroup });
            mainPanel.Controls.Add(buttonPanel);
            mainPanel.Controls.Add(formPanel);
            mainPanel.Controls.Add(titleLabel);

            this.Controls.Add(mainPanel);
            this.ResumeLayout(false);
        }

        private GroupBox CreateGroupBox(string text, int yPosition)
        {
            return new GroupBox
            {
                Text = text,
                Location = new Point(10, yPosition),
                Size = new Size(560, 110),
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                ForeColor = Color.FromArgb(52, 73, 94)
            };
        }

        private void LoadSettings()
        {
            try
            {
                var settingsFile = Path.Combine(Application.StartupPath, "settings.json");
                if (File.Exists(settingsFile))
                {
                    var json = File.ReadAllText(settingsFile);
                    settings = JsonConvert.DeserializeObject<AppSettings>(json) ?? new AppSettings();
                }
                else
                {
                    settings = new AppSettings();
                }
            }
            catch (Exception ex)
            {
                LogService.LogError($"Ayarlar yüklenirken hata: {ex.Message}");
                settings = new AppSettings();
            }
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            try
            {
                // Ayarları güncelle
                settings.CompanyName = txtCompanyName.Text.Trim();
                settings.CompanyAddress = txtCompanyAddress.Text.Trim();
                settings.CompanyPhone = txtCompanyPhone.Text.Trim();
                settings.ReceiptWidth = (int)nudReceiptWidth.Value;
                settings.ReceiptFontSize = (int)nudReceiptFontSize.Value;
                settings.AutoPrintReceipt = chkPrintReceipt.Checked;
                settings.ShowStockWarnings = chkShowStockWarnings.Checked;
                settings.AutoBackup = chkAutoBackup.Checked;
                settings.BackupFrequency = cmbBackupFrequency.SelectedIndex switch
                {
                    0 => "Daily",
                    1 => "Weekly",
                    2 => "Monthly",
                    _ => "Daily"
                };

                // Ayarları kaydet
                var settingsFile = Path.Combine(Application.StartupPath, "settings.json");
                var json = JsonConvert.SerializeObject(settings, Formatting.Indented);
                File.WriteAllText(settingsFile, json, Encoding.UTF8);

                LogService.LogInfo("Sistem ayarları güncellendi");
                MessageBox.Show("Ayarlar başarıyla kaydedildi!", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                LogService.LogError($"Ayarlar kaydedilirken hata: {ex.Message}");
                MessageBox.Show("Ayarlar kaydedilirken hata oluştu!", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnReset_Click(object sender, EventArgs e)
        {
            var result = MessageBox.Show("Tüm ayarları varsayılan değerlere sıfırlamak istediğinizden emin misiniz?", 
                "Ayarları Sıfırla", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                settings = new AppSettings();
                LoadSettingsToForm();
                LogService.LogInfo("Sistem ayarları sıfırlandı");
            }
        }

        private void LoadSettingsToForm()
        {
            txtCompanyName.Text = settings.CompanyName;
            txtCompanyAddress.Text = settings.CompanyAddress;
            txtCompanyPhone.Text = settings.CompanyPhone;
            nudReceiptWidth.Value = settings.ReceiptWidth;
            nudReceiptFontSize.Value = settings.ReceiptFontSize;
            chkPrintReceipt.Checked = settings.AutoPrintReceipt;
            chkShowStockWarnings.Checked = settings.ShowStockWarnings;
            chkAutoBackup.Checked = settings.AutoBackup;
            cmbBackupFrequency.SelectedIndex = settings.BackupFrequency switch
            {
                "Daily" => 0,
                "Weekly" => 1,
                "Monthly" => 2,
                _ => 0
            };
        }

        private void BtnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }

    public class AppSettings
    {
        public string CompanyName { get; set; } = "Market Otomasyon";
        public string CompanyAddress { get; set; } = "";
        public string CompanyPhone { get; set; } = "";
        public int ReceiptWidth { get; set; } = 60;
        public int ReceiptFontSize { get; set; } = 10;
        public bool AutoPrintReceipt { get; set; } = true;
        public bool ShowStockWarnings { get; set; } = true;
        public bool AutoBackup { get; set; } = true;
        public string BackupFrequency { get; set; } = "Daily";
    }
}
