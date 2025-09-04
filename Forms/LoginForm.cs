using MarketOtomasyon.Data;
using MarketOtomasyon.Models;
using MarketOtomasyon.Services;

namespace MarketOtomasyon.Forms
{
    public partial class LoginForm : Form
    {
        private TextBox txtUsername, txtPassword;
        private Button btnLogin, btnExit;
        private Label lblTitle, lblUsername, lblPassword;
        private Panel mainPanel, loginPanel, logoPanel;
        private int loginAttempts = 0;
        private DateTime? lockoutTime = null;

        public LoginForm()
        {
            InitializeComponent();
        }

        private void TxtUsername_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)13) // Enter
            {
                txtPassword.Focus();
                e.Handled = true;
            }
        }

        private void TxtPassword_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)13) // Enter
            {
                BtnLogin_Click(sender, e);
                e.Handled = true;
            }
        }

        private void BtnLogin_Click(object sender, EventArgs e)
        {
            if (lockoutTime.HasValue && DateTime.Now < lockoutTime.Value)
            {
                var remainingTime = lockoutTime.Value - DateTime.Now;
                MessageBox.Show($"Çok fazla başarısız giriş denemesi! {remainingTime.Minutes} dakika {remainingTime.Seconds} saniye sonra tekrar deneyin.", 
                    "Hesap Kilitli", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var username = txtUsername.Text.Trim();
            var password = txtPassword.Text;

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Kullanıcı adı ve şifre boş olamaz!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (var context = new MarketDbContext())
                {
                    var user = context.Users.FirstOrDefault(u => u.Username == username && u.IsActive);

                    if (user != null && PasswordService.VerifyPassword(password, user.PasswordHash))
                    {
                        // Başarılı giriş
                        loginAttempts = 0;
                        lockoutTime = null;
                        
                        LogService.LogInfo($"Başarılı giriş: {username}", user.Id);
                        
                        // Kullanıcı rolüne göre yönlendir
                        if (user.Role == "Admin")
                        {
                            // Admin için dashboard
                            var dashboardForm = new DashboardForm(user);
                            this.Hide();
                            dashboardForm.FormClosed += (s, args) => this.Close();
                            dashboardForm.Show();
                        }
                        else
                        {
                            // Kasiyer için direkt POS
                            var posForm = new SatisEkraniForm(user);
                            this.Hide();
                            posForm.FormClosed += (s, args) => this.Close();
                            posForm.Show();
                        }
                    }
                    else
                    {
                        // Başarısız giriş
                        loginAttempts++;
                        LogService.LogWarning($"Başarısız giriş denemesi: {username}");

                        if (loginAttempts >= 3)
                        {
                            lockoutTime = DateTime.Now.AddMinutes(5);
                            MessageBox.Show("3 başarısız giriş denemesi! Hesabınız 5 dakika kilitlendi.", 
                                "Hesap Kilitli", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        }
                        else
                        {
                            MessageBox.Show($"Hatalı kullanıcı adı veya şifre! Kalan deneme: {3 - loginAttempts}", 
                                "Giriş Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }

                        txtPassword.Clear();
                        txtPassword.Focus();
                    }
                }
            }
            catch (Exception ex)
            {
                LogService.LogError($"Giriş sırasında hata: {ex.Message}");
                MessageBox.Show("Giriş sırasında bir hata oluştu!", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
