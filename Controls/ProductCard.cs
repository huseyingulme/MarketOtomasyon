using MarketOtomasyon.Models;
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace MarketOtomasyon.Controls
{
    public partial class ProductCard : UserControl
    {
        public Product Product { get; private set; }
        public event EventHandler<Product> EditClicked;
        public event EventHandler<Product> DeleteClicked;

        private bool isHovered = false;
        private System.Windows.Forms.Timer animationTimer;
        private float scale = 1.0f;
        private float glowIntensity = 0.0f;
        private bool isGlowing = false;

        // Modern renk paleti
        private readonly Color NeonGreen = Color.FromArgb(0, 255, 135); // #00FF87
        private readonly Color NeonTurquoise = Color.FromArgb(0, 212, 255); // #00D4FF
        private readonly Color NeonPurple = Color.FromArgb(123, 44, 191); // #7B2CBF
        private readonly Color NeonOrange = Color.FromArgb(255, 107, 53); // #FF6B35
        private readonly Color DarkBackground = Color.FromArgb(30, 42, 68); // #1E2A44
        private readonly Color GlassBackground = Color.FromArgb(255, 255, 255, 180); // Glassmorphism
        private readonly Color TextPrimary = Color.FromArgb(255, 255, 255);
        private readonly Color TextSecondary = Color.FromArgb(200, 200, 200);

        public ProductCard(Product product)
        {
            Product = product;
            InitializeComponent();
            SetupAnimations();
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();

            // Card panel - ultra modern kart tasarımı
            this.Size = new Size(400, 280);
            this.BackColor = Color.Transparent;
            this.BorderStyle = BorderStyle.None;
            this.Margin = new Padding(20);
            this.Font = new Font("Segoe UI", 9F);

            // Ana panel - glassmorphism kart
            var mainPanel = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(25),
                BackColor = Color.Transparent
            };

            // Üst panel - ürün adı ve durum
            var topPanel = new Panel
            {
                Size = new Size(350, 70),
                Location = new Point(0, 0),
                BackColor = Color.Transparent
            };

            // Ürün adı - neon efektli
            var lblName = new Label
            {
                Text = Product.Name,
                Font = new Font("Segoe UI", 20F, FontStyle.Bold),
                ForeColor = TextPrimary,
                AutoSize = true,
                Location = new Point(0, 0),
                MaximumSize = new Size(280, 0)
            };

            // Durum ikonu - neon renkli
            var lblStatus = new Label
            {
                Text = GetStatusIcon(),
                Font = new Font("Segoe UI", 24F),
                AutoSize = true,
                Location = new Point(300, 0),
                ForeColor = GetStatusColor()
            };

            topPanel.Controls.AddRange(new Control[] { lblName, lblStatus });

            // Orta panel - barkod ve fiyatlar
            var middlePanel = new Panel
            {
                Size = new Size(350, 100),
                Location = new Point(0, 80),
                BackColor = Color.Transparent
            };

            // Barkod - neon turkuaz
            var lblBarcode = new Label
            {
                Text = $"🔍 {Product.Barcode}",
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                ForeColor = NeonTurquoise,
                AutoSize = true,
                Location = new Point(0, 0)
            };

            // Alış fiyatı - neon mor
            var lblPurchasePrice = new Label
            {
                Text = $"💰 Alış: ₺{Product.PurchasePrice:N2}",
                Font = new Font("Segoe UI", 14F, FontStyle.Bold),
                ForeColor = NeonPurple,
                AutoSize = true,
                Location = new Point(0, 30)
            };

            // Satış fiyatı - neon yeşil
            var lblSalePrice = new Label
            {
                Text = $"💎 Satış: ₺{Product.SalePrice:N2}",
                Font = new Font("Segoe UI", 16F, FontStyle.Bold),
                ForeColor = NeonGreen,
                AutoSize = true,
                Location = new Point(0, 60)
            };

            middlePanel.Controls.AddRange(new Control[] { lblBarcode, lblPurchasePrice, lblSalePrice });

            // Alt panel - stok ve butonlar
            var bottomPanel = new Panel
            {
                Size = new Size(350, 70),
                Location = new Point(0, 190),
                BackColor = Color.Transparent
            };

            // Stok bilgisi - neon turuncu
            var lblStock = new Label
            {
                Text = $"📦 {Product.Stock} {Product.Unit ?? "Adet"}",
                Font = new Font("Segoe UI", 14F, FontStyle.Bold),
                ForeColor = NeonOrange,
                AutoSize = true,
                Location = new Point(0, 20)
            };

            // Buton paneli - sağda
            var buttonPanel = new Panel
            {
                Size = new Size(180, 50),
                Location = new Point(170, 0),
                BackColor = Color.Transparent
            };

            // Düzenle butonu - neon yeşil
            var btnEdit = CreateNeonButton("✏️", NeonGreen, new Point(0, 0));
            btnEdit.Click += (s, e) => EditClicked?.Invoke(this, Product);

            // Sil butonu - neon turuncu
            var btnDelete = CreateNeonButton("🗑️", NeonOrange, new Point(90, 0));
            btnDelete.Click += (s, e) => DeleteClicked?.Invoke(this, Product);

            // Butonları panele ekle
            buttonPanel.Controls.AddRange(new Control[] { btnEdit, btnDelete });

            bottomPanel.Controls.AddRange(new Control[] { lblStock, buttonPanel });

            // Ana panele tüm panelleri ekle
            mainPanel.Controls.AddRange(new Control[] 
            { 
                topPanel,
                middlePanel,
                bottomPanel
            });

            this.Controls.Add(mainPanel);

            // Modern kart efekti ekle
            this.Paint += ProductCard_Paint;

            // Hover olayları
            this.MouseEnter += ProductCard_MouseEnter;
            this.MouseLeave += ProductCard_MouseLeave;

            this.ResumeLayout(false);
        }

        private Button CreateNeonButton(string text, Color neonColor, Point location)
        {
            var button = new Button
            {
                Text = text,
                Size = new Size(50, 50),
                Location = location,
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(40, neonColor),
                ForeColor = neonColor,
                Font = new Font("Segoe UI", 16F, FontStyle.Bold),
                Cursor = Cursors.Hand,
                FlatAppearance = { BorderSize = 0 }
            };

            // Hover efekti
            button.MouseEnter += (s, e) => 
            {
                button.BackColor = Color.FromArgb(80, neonColor);
                button.ForeColor = Color.White;
                isGlowing = true;
                animationTimer.Start();
            };
            button.MouseLeave += (s, e) => 
            {
                button.BackColor = Color.FromArgb(40, neonColor);
                button.ForeColor = neonColor;
                isGlowing = false;
                animationTimer.Start();
            };

            return button;
        }

        private void SetupAnimations()
        {
            animationTimer = new System.Windows.Forms.Timer();
            animationTimer.Interval = 16; // 60 FPS
            animationTimer.Tick += AnimationTimer_Tick;
        }

        private void AnimationTimer_Tick(object sender, EventArgs e)
        {
            bool needsUpdate = false;

            // Scale animasyonu
            if (isHovered && scale < 1.08f)
            {
                scale += 0.02f;
                needsUpdate = true;
            }
            else if (!isHovered && scale > 1.0f)
            {
                scale -= 0.02f;
                needsUpdate = true;
            }

            // Glow animasyonu
            if (isGlowing && glowIntensity < 1.0f)
            {
                glowIntensity += 0.05f;
                needsUpdate = true;
            }
            else if (!isGlowing && glowIntensity > 0.0f)
            {
                glowIntensity -= 0.05f;
                needsUpdate = true;
            }

            if (needsUpdate)
            {
                this.Invalidate();
            }
            else
            {
                animationTimer.Stop();
            }
        }

        private void ProductCard_MouseEnter(object sender, EventArgs e)
        {
            isHovered = true;
            animationTimer.Start();
            this.Cursor = Cursors.Hand;
        }

        private void ProductCard_MouseLeave(object sender, EventArgs e)
        {
            isHovered = false;
            animationTimer.Start();
            this.Cursor = Cursors.Default;
        }

        private void ProductCard_Paint(object sender, PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            e.Graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;

            // Transform için matrix
            var matrix = new Matrix();
            matrix.Scale(scale, scale);
            matrix.Translate((this.Width - this.Width * scale) / 2, (this.Height - this.Height * scale) / 2);
            e.Graphics.Transform = matrix;

            // Gölge efekti - neon
            if (isHovered)
            {
                using (var shadowBrush = new SolidBrush(Color.FromArgb(60, NeonTurquoise)))
                {
                    var shadowRect = new Rectangle(8, 8, this.Width - 16, this.Height - 16);
                    using (var path = GetRoundedRectangle(shadowRect, 20))
                    {
                        e.Graphics.FillPath(shadowBrush, path);
                    }
                }
            }

            // Ana kart - glassmorphism
            var cardRect = new Rectangle(0, 0, this.Width - 8, this.Height - 8);
            
            using (var path = GetRoundedRectangle(cardRect, 20))
            {
                // Glassmorphism arka plan
                using (var brush = new LinearGradientBrush(
                    new Point(0, 0), 
                    new Point(0, this.Height), 
                    Color.FromArgb(255, 255, 255, 200), 
                    Color.FromArgb(255, 255, 255, 150)))
                {
                    e.Graphics.FillPath(brush, path);
                }

                // Neon kenarlık
                using (var pen = new Pen(Color.FromArgb(255, NeonTurquoise), 2))
                {
                    e.Graphics.DrawPath(pen, path);
                }

                // Hover efekti - neon glow
                if (isHovered)
                {
                    using (var glowBrush = new SolidBrush(Color.FromArgb((int)(50 * glowIntensity), NeonTurquoise)))
                    {
                        e.Graphics.FillPath(glowBrush, path);
                    }
                }
            }

            // Ürün görseli placeholder - neon çerçeveli
            var imageRect = new Rectangle(25, 25, 80, 80);
            using (var imagePath = GetRoundedRectangle(imageRect, 15))
            {
                using (var imageBrush = new LinearGradientBrush(
                    new Point(imageRect.X, imageRect.Y),
                    new Point(imageRect.Right, imageRect.Bottom),
                    Color.FromArgb(100, NeonPurple),
                    Color.FromArgb(100, NeonTurquoise)))
                {
                    e.Graphics.FillPath(imageBrush, imagePath);
                }

                // Neon kenarlık
                using (var imagePen = new Pen(Color.FromArgb(255, NeonPurple), 2))
                {
                    e.Graphics.DrawPath(imagePen, imagePath);
                }
            }

            // Ürün ikonu
            using (var iconFont = new Font("Segoe UI", 24F, FontStyle.Bold))
            using (var iconBrush = new SolidBrush(Color.White))
            {
                var iconText = "📦";
                var iconSize = e.Graphics.MeasureString(iconText, iconFont);
                var iconX = imageRect.X + (imageRect.Width - iconSize.Width) / 2;
                var iconY = imageRect.Y + (imageRect.Height - iconSize.Height) / 2;
                e.Graphics.DrawString(iconText, iconFont, iconBrush, iconX, iconY);
            }
        }

        private GraphicsPath GetRoundedRectangle(Rectangle rect, int radius)
        {
            var path = new GraphicsPath();
            var diameter = radius * 2;

            path.AddArc(rect.X, rect.Y, diameter, diameter, 180, 90);
            path.AddArc(rect.Right - diameter, rect.Y, diameter, diameter, 270, 90);
            path.AddArc(rect.Right - diameter, rect.Bottom - diameter, diameter, diameter, 0, 90);
            path.AddArc(rect.X, rect.Bottom - diameter, diameter, diameter, 90, 90);
            path.CloseFigure();

            return path;
        }

        private Color GetStatusColor()
        {
            if (Product.Stock <= 0)
                return NeonOrange; // Turuncu
            else if (Product.Stock <= 10)
                return Color.FromArgb(255, 193, 7); // Sarı
            else
                return NeonGreen; // Yeşil
        }

        private string GetStatusIcon()
        {
            if (Product.Stock <= 0)
                return "❌";
            else if (Product.Stock <= 10)
                return "⚠️";
            else
                return "✅";
        }

        public void UpdateProduct(Product updatedProduct)
        {
            Product = updatedProduct;
            this.Controls.Clear();
            InitializeComponent();
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                animationTimer?.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
