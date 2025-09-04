using MarketOtomasyon.Data;
using MarketOtomasyon.Models;
using MarketOtomasyon.Services;
using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace MarketOtomasyon.Forms
{
    public partial class UsersForm : Form
    {
        private MarketDbContext context;
        private User? selectedUser;

        // Form kontrolleri
        private TextBox txtSearch;
        private Button btnAdd, btnEdit, btnDelete, btnRefresh;
        private FlowLayoutPanel usersContainer;
        private Panel statsPanel;
        private Label lblTotalUsers, lblActiveUsers;

        // Sade renk paleti
        private readonly Color PrimaryColor = Color.FromArgb(59, 130, 246); // #3B82F6 (Mavi)
        private readonly Color SecondaryColor = Color.FromArgb(34, 197, 94); // #22C55E (Yeşil)
        private readonly Color AccentColor = Color.FromArgb(239, 68, 68); // #EF4444 (Kırmızı)
        private readonly Color BackgroundColor = Color.FromArgb(249, 250, 251); // #F9FAFB
        private readonly Color CardBackgroundColor = Color.White;
        private readonly Color TextColor = Color.FromArgb(17, 24, 39); // #111827
        private readonly Color BorderColor = Color.FromArgb(229, 231, 235); // #E5E7EB

        public UsersForm()
        {
            context = new MarketDbContext();
            InitializeComponent();
            LoadUsers();
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();

            // Form ayarları
            this.Text = "Kullanıcı Yönetimi";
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
                Text = "Kullanıcı Yönetimi",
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
                PlaceholderText = "Kullanıcı adı ile ara..."
            };
            txtSearch.TextChanged += TxtSearch_TextChanged;

            // Butonlar
            btnAdd = new Button
            {
                Text = "Ekle",
                Location = new Point(380, 15),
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
                Location = new Point(500, 15),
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
                Location = new Point(620, 15),
                Size = new Size(100, 30),
                BackColor = AccentColor,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnDelete.Click += BtnDelete_Click;

            btnRefresh = new Button
            {
                Text = "Yenile",
                Location = new Point(740, 15),
                Size = new Size(100, 30),
                BackColor = Color.FromArgb(107, 114, 128), // Gray
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnRefresh.Click += BtnRefresh_Click;

            controlPanel.Controls.AddRange(new Control[] { searchLabel, txtSearch, btnAdd, btnEdit, btnDelete, btnRefresh });

            // İstatistik paneli
            statsPanel = new Panel
            {
                Location = new Point(20, 160),
                Size = new Size(1140, 80),
                BackColor = CardBackgroundColor,
                BorderStyle = BorderStyle.FixedSingle
            };

            lblTotalUsers = new Label
            {
                Text = "Toplam Kullanıcı: 0",
                Location = new Point(20, 20),
                AutoSize = true,
                Font = new Font("Segoe UI", 14F, FontStyle.Bold),
                ForeColor = TextColor
            };

            lblActiveUsers = new Label
            {
                Text = "Aktif Kullanıcı: 0",
                Location = new Point(300, 20),
                AutoSize = true,
                Font = new Font("Segoe UI", 14F, FontStyle.Bold),
                ForeColor = TextColor
            };

            statsPanel.Controls.AddRange(new Control[] { lblTotalUsers, lblActiveUsers });

            // Kullanıcılar listesi
            usersContainer = new FlowLayoutPanel
            {
                Location = new Point(20, 260),
                Size = new Size(1140, 400),
                BackColor = BackgroundColor,
                AutoScroll = true,
                Padding = new Padding(10)
            };

            // Form paneli (alt tarafta) - Artık kullanılmıyor
            // formPanel = new Panel
            // {
            //     Location = new Point(20, 680),
            //     Size = new Size(1140, 80),
            //     BackColor = CardBackgroundColor,
            //     BorderStyle = BorderStyle.FixedSingle,
            //     Visible = false
            // };

            // Form kontrolleri - Artık kullanılmıyor
            // var lblUsername = new Label
            // {
            //     Text = "Kullanıcı Adı:",
            //     Location = new Point(20, 20),
            //     AutoSize = true,
            //     Font = new Font("Segoe UI", 10F, FontStyle.Bold),
            //     ForeColor = TextColor
            // };
            // 
            // txtUsername = new TextBox
            // {
            //     Location = new Point(120, 15),
            //     Size = new Size(150, 25),
            //     Font = new Font("Segoe UI", 10F),
            //     BorderStyle = BorderStyle.FixedSingle
            // };
            // 
            // var lblPassword = new Label
            // {
            //     Text = "Şifre:",
            //     Location = new Point(290, 20),
            //     AutoSize = true,
            //     Font = new Font("Segoe UI", 10F, FontStyle.Bold),
            //     ForeColor = TextColor
            // };
            // 
            // txtPassword = new TextBox
            // {
            //     Location = new Point(340, 15),
            //     Size = new Size(120, 25),
            //     Font = new Font("Segoe UI", 10F),
            //     BorderStyle = BorderStyle.FixedSingle,
            //     PasswordChar = '*'
            // };
            // 
            // var lblConfirmPassword = new Label
            // {
            //     Text = "Şifre Tekrar:",
            //     Location = new Point(480, 20),
            //     AutoSize = true,
            //     Font = new Font("Segoe UI", 10F, FontStyle.Bold),
            //     ForeColor = TextColor
            // };
            // 
            // txtConfirmPassword = new TextBox
            // {
            //     Location = new Point(570, 15),
            //     Size = new Size(120, 25),
            //     Font = new Font("Segoe UI", 10F),
            //     BorderStyle = BorderStyle.FixedSingle,
            //     PasswordChar = '*'
            // };
            // 
            // var lblRole = new Label
            // {
            //     Text = "Rol:",
            //     Location = new Point(710, 20),
            //     AutoSize = true,
            //     Font = new Font("Segoe UI", 10F, FontStyle.Bold),
            //     ForeColor = TextColor
            // };
            // 
            // cmbRole = new ComboBox
            // {
            //     Location = new Point(740, 15),
            //     Size = new Size(100, 25),
            //     DropDownStyle = ComboBoxStyle.DropDownList,
            //     Font = new Font("Segoe UI", 10F)
            // };
            // cmbRole.Items.AddRange(new object[] { "Admin", "Kasiyer" });
            // cmbRole.SelectedIndex = 1;
            // 
            // chkIsActive = new CheckBox
            // {
            //     Text = "Aktif",
            //     Location = new Point(860, 15),
            //     Size = new Size(80, 25),
            //     Font = new Font("Segoe UI", 10F),
            //     ForeColor = TextColor,
            //     Checked = true
            // };
            // 
            // btnSave = new Button
            // {
            //     Text = "Kaydet",
            //     Location = new Point(960, 15),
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
            //     Location = new Point(1050, 15),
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
            //     lblUsername, txtUsername, lblPassword, txtPassword,
            //     lblConfirmPassword, txtConfirmPassword, lblRole, cmbRole,
            //     chkIsActive, btnSave, btnCancel, lblStatus
            // });

            mainPanel.Controls.AddRange(new Control[] { 
                titleLabel, controlPanel, statsPanel, usersContainer
            });
            this.Controls.Add(mainPanel);

            this.ResumeLayout(false);
        }

        private void LoadUsers()
        {
            try
            {
                var users = context.Users.ToList();
                usersContainer.Controls.Clear();

                foreach (var user in users)
                {
                    var itemPanel = CreateUserListItem(user);
                    usersContainer.Controls.Add(itemPanel);
                }

                UpdateStats(users);
            }
            catch (Exception ex)
            {
                LogService.LogError($"Kullanıcı listesi yükleme hatası: {ex.Message}");
                MessageBox.Show("Kullanıcı listesi yüklenirken hata oluştu.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private Panel CreateUserListItem(User user)
        {
            var itemPanel = new Panel
            {
                Size = new Size(1100, 60),
                BackColor = CardBackgroundColor,
                BorderStyle = BorderStyle.FixedSingle,
                Margin = new Padding(5)
            };

            // Kullanıcı adı
            var lblUsername = new Label
            {
                Text = user.Username,
                Location = new Point(15, 10),
                Size = new Size(200, 20),
                Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                ForeColor = TextColor
            };

            // Rol
            var lblRole = new Label
            {
                Text = $"Rol: {user.Role}",
                Location = new Point(15, 35),
                Size = new Size(200, 15),
                Font = new Font("Segoe UI", 9F),
                ForeColor = user.Role == "Admin" ? AccentColor : PrimaryColor
            };

            // Durum
            var statusText = user.IsActive ? "Aktif" : "Pasif";
            var lblStatus = new Label
            {
                Text = $"Durum: {statusText}",
                Location = new Point(230, 10),
                Size = new Size(100, 20),
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                ForeColor = user.IsActive ? SecondaryColor : AccentColor
            };

            // Oluşturma tarihi
            var lblCreatedAt = new Label
            {
                Text = $"Oluşturulma: {user.CreatedAt:dd.MM.yyyy}",
                Location = new Point(230, 35),
                Size = new Size(150, 15),
                Font = new Font("Segoe UI", 9F),
                ForeColor = Color.Gray
            };

            // Güncelleme tarihi
            var lblUpdatedAt = new Label
            {
                Text = user.UpdatedAt.HasValue ? $"Güncelleme: {user.UpdatedAt:dd.MM.yyyy}" : "Güncelleme: Yok",
                Location = new Point(400, 10),
                Size = new Size(150, 20),
                Font = new Font("Segoe UI", 9F),
                ForeColor = Color.Gray
            };

            // Satış sayısı
            var lblSalesCount = new Label
            {
                Text = $"Toplam Satış: {user.Sales?.Count ?? 0}",
                Location = new Point(400, 35),
                Size = new Size(150, 15),
                Font = new Font("Segoe UI", 9F),
                ForeColor = TextColor
            };

            // Düzenle butonu
            var btnEdit = new Button
            {
                Text = "Düzenle",
                Location = new Point(900, 15),
                Size = new Size(80, 25),
                BackColor = PrimaryColor,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand,
                Tag = user
            };
            btnEdit.Click += (s, e) => {
                selectedUser = user;
                var userEditForm = new UserEditForm(user);
                if (userEditForm.ShowDialog() == DialogResult.OK)
                {
                    LoadUsers();
                }
            };

            // Sil butonu
            var btnDelete = new Button
            {
                Text = "Sil",
                Location = new Point(1000, 15),
                Size = new Size(80, 25),
                BackColor = AccentColor,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand,
                Tag = user
            };
            btnDelete.Click += (s, e) => {
                selectedUser = user;
                BtnDelete_Click(s, e);
            };

            itemPanel.Controls.AddRange(new Control[] { 
                lblUsername, lblRole, lblStatus, lblCreatedAt, lblUpdatedAt, lblSalesCount,
                btnEdit, btnDelete
            });

            return itemPanel;
        }

        private void UpdateStats(System.Collections.Generic.List<User> users)
        {
            lblTotalUsers.Text = $"Toplam Kullanıcı: {users.Count}";
            var activeUsers = users.Count(u => u.IsActive);
            lblActiveUsers.Text = $"Aktif Kullanıcı: {activeUsers}";
        }

        private void TxtSearch_TextChanged(object sender, EventArgs e)
        {
            try
            {
                var searchText = txtSearch.Text.ToLower();
                var filteredUsers = context.Users
                    .Where(u => u.Username.ToLower().Contains(searchText))
                    .ToList();

                usersContainer.Controls.Clear();

                foreach (var user in filteredUsers)
                {
                    var itemPanel = CreateUserListItem(user);
                    usersContainer.Controls.Add(itemPanel);
                }

                UpdateStats(filteredUsers);
            }
            catch (Exception ex)
            {
                LogService.LogError($"Kullanıcı arama hatası: {ex.Message}");
            }
        }

        private void LoadUserDetails()
        {
            // Bu metod artık kullanılmıyor, ayrı form sayfasında işlem yapılıyor
        }

        private void ClearForm()
        {
            // Bu metod artık kullanılmıyor, ayrı form sayfasında işlem yapılıyor
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            var userEditForm = new UserEditForm();
            if (userEditForm.ShowDialog() == DialogResult.OK)
            {
                LoadUsers();
            }
        }

        private void BtnEdit_Click(object sender, EventArgs e)
        {
            if (selectedUser == null)
            {
                MessageBox.Show("Düzenlenecek kullanıcı seçiniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            
            var userEditForm = new UserEditForm(selectedUser);
            if (userEditForm.ShowDialog() == DialogResult.OK)
            {
                LoadUsers();
            }
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (selectedUser == null)
            {
                MessageBox.Show("Silinecek kullanıcı seçiniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show($"{selectedUser.Username} kullanıcısını silmek istediğinizden emin misiniz?", "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try
                {
                    selectedUser.IsActive = false;
                    selectedUser.UpdatedAt = DateTime.Now;
                    context.SaveChanges();
                    
                    LogService.LogInfo($"Kullanıcı silindi: {selectedUser.Username}");
                    LoadUsers();
                    selectedUser = null;
                    MessageBox.Show("Kullanıcı başarıyla silindi.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    LogService.LogError($"Kullanıcı silme hatası: {ex.Message}");
                    MessageBox.Show("Kullanıcı silinirken hata oluştu.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            // Bu metod artık kullanılmıyor, ayrı form sayfasında işlem yapılıyor
        }

        private bool ValidateForm()
        {
            // Bu metod artık kullanılmıyor, ayrı form sayfasında işlem yapılıyor
            return true;
        }

        private void BtnCancel_Click(object sender, EventArgs e)
        {
            // Bu metod artık kullanılmıyor, ayrı form sayfasında işlem yapılıyor
        }

        private void BtnRefresh_Click(object sender, EventArgs e)
        {
            LoadUsers();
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
