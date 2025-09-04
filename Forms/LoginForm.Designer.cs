namespace MarketOtomasyon.Forms
{
    partial class LoginForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.SuspendLayout();
            
            // Form ayarları
            this.Text = "Market Otomasyon - Giriş";
            this.Size = new Size(450, 600);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(44, 62, 80);
            this.Font = new Font("Segoe UI", 9F);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;

            // Ana panel
            mainPanel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.FromArgb(44, 62, 80)
            };

            // Logo/Başlık alanı
            logoPanel = new Panel
            {
                Dock = DockStyle.Top,
                Height = 180,
                BackColor = Color.FromArgb(52, 152, 219),
                Padding = new Padding(20)
            };

            // Logo ikonu (basit bir label ile)
            
            lblTitle = new Label
            {
                Text = "MARKET OTOMASYON",
                Font = new Font("Segoe UI", 20F, FontStyle.Bold),
                ForeColor = Color.White,
                TextAlign = ContentAlignment.MiddleCenter,
                Dock = DockStyle.Top,
                Height = 50
            };

            var subtitleLabel = new Label
            {
                Text = "Sisteme Güvenli Giriş",
                Font = new Font("Segoe UI", 12F),
                ForeColor = Color.FromArgb(236, 240, 241),
                TextAlign = ContentAlignment.MiddleCenter,
                Dock = DockStyle.Fill
            };

            logoPanel.Controls.Add(subtitleLabel);
            logoPanel.Controls.Add(lblTitle);

            // Giriş formu paneli
            loginPanel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                Padding = new Padding(40, 30, 40, 30)
            };

            // Kullanıcı adı
            lblUsername = new Label
            {
                Text = "👤 Kullanıcı Adı",
                Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                ForeColor = Color.FromArgb(52, 73, 94),
                Location = new Point(20, 20),
                AutoSize = true
            };

            txtUsername = new TextBox
            {
                Location = new Point(20, 50),
                Size = new Size(350, 40),
                Font = new Font("Segoe UI", 12F),
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = Color.White,
                ForeColor = Color.FromArgb(52, 73, 94),
                Padding = new Padding(15, 10, 15, 10),
                TabIndex = 0
            };
            txtUsername.KeyPress += TxtUsername_KeyPress;
            txtUsername.Enter += (s, e) => {
                txtUsername.BackColor = Color.FromArgb(240, 248, 255);
            };
            txtUsername.Leave += (s, e) => {
                txtUsername.BackColor = Color.White;
            };

            // Şifre
            lblPassword = new Label
            {
                Text = "🔒 Şifre",
                Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                ForeColor = Color.FromArgb(52, 73, 94),
                Location = new Point(20, 110),
                AutoSize = true
            };

            txtPassword = new TextBox
            {
                Location = new Point(20, 140),
                Size = new Size(350, 40),
                Font = new Font("Segoe UI", 12F),
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = Color.White,
                ForeColor = Color.FromArgb(52, 73, 94),
                Padding = new Padding(15, 10, 15, 10),
                UseSystemPasswordChar = true,
                TabIndex = 1
            };
            txtPassword.KeyPress += TxtPassword_KeyPress;
            txtPassword.Enter += (s, e) => {
                txtPassword.BackColor = Color.FromArgb(240, 248, 255);
            };
            txtPassword.Leave += (s, e) => {
                txtPassword.BackColor = Color.White;
            };

            // Giriş butonu
            btnLogin = new Button
            {
                Text = "🔐 GİRİŞ YAP",
                Location = new Point(20, 210),
                Size = new Size(350, 50),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(46, 204, 113),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 14F, FontStyle.Bold),
                UseVisualStyleBackColor = false,
                Cursor = Cursors.Hand,
                TabIndex = 2
            };
            btnLogin.Click += BtnLogin_Click;
            btnLogin.FlatAppearance.BorderSize = 0;

            

            // Alt bilgi
            var infoLabel = new Label
            {
                Font = new Font("Segoe UI", 9F),
                ForeColor = Color.FromArgb(127, 140, 141),
                TextAlign = ContentAlignment.MiddleCenter,
                Location = new Point(20, 340),
                Size = new Size(350, 20)
            };

            // Versiyon bilgisi
            var versionLabel = new Label
            {
                Text = "v1.0.0 - Market Otomasyon Sistemi",
                Font = new Font("Segoe UI", 8F),
                ForeColor = Color.FromArgb(189, 195, 199),
                TextAlign = ContentAlignment.MiddleCenter,
                Location = new Point(20, 370),
                Size = new Size(350, 20)
            };

            loginPanel.Controls.AddRange(new Control[] 
            { 
                lblUsername, txtUsername, lblPassword, txtPassword, 
                btnLogin, btnExit, infoLabel, versionLabel
            });

            // Ana panel'e kontrolleri ekle
            mainPanel.Controls.Add(loginPanel);
            mainPanel.Controls.Add(logoPanel);

            this.Controls.Add(mainPanel);
            this.ResumeLayout(false);

            // İlk odak
            txtUsername.Focus();

            // Hover efektleri
            AddHoverEffects();
        }

        private void AddHoverEffects()
        {
            // Giriş butonu hover efekti
            btnLogin.MouseEnter += (s, e) => {
                btnLogin.BackColor = Color.FromArgb(39, 174, 96);
            };
            btnLogin.MouseLeave += (s, e) => {
                btnLogin.BackColor = Color.FromArgb(46, 204, 113);
            };
        }

        #endregion
    }
}
