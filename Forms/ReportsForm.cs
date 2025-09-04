using MarketOtomasyon.Data;
using MarketOtomasyon.Models;
using MarketOtomasyon.Services;
using Microsoft.EntityFrameworkCore;
using System.Data;
using System.Text;

namespace MarketOtomasyon.Forms
{
    public partial class ReportsForm : Form
    {
        private DataGridView dgvReport;
        private ComboBox cmbReportType;
        private DateTimePicker dtpStartDate, dtpEndDate;
        private Button btnGenerate, btnExport, btnPrint;
        private Label lblTotal;
        private User currentUser;

        public ReportsForm(User user)
        {
            currentUser = user;
            InitializeComponent();
            LoadReportTypes();
        }

        public ReportsForm()
        {
            currentUser = new User { Username = "Kullanıcı", Id = 1 };
            InitializeComponent();
            LoadReportTypes();
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();
            
            // Form ayarları
            this.Text = "Market Otomasyon Enterprise - Raporlar";
            this.Size = new Size(1400, 800);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(248, 249, 250);
            this.Font = new Font("Segoe UI", 10F);

            // Ana panel
            var mainPanel = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(20)
            };

            // Başlık
            var titleLabel = new Label
            {
                Text = "📈 RAPORLAR",
                Font = new Font("Segoe UI", 20F, FontStyle.Bold),
                ForeColor = Color.FromArgb(52, 58, 64),
                TextAlign = ContentAlignment.MiddleCenter,
                Dock = DockStyle.Top,
                Height = 60
            };

            // Kontrol paneli
            var controlPanel = new Panel
            {
                Dock = DockStyle.Top,
                Height = 100,
                Padding = new Padding(10)
            };

            // Rapor türü
            var lblReportType = new Label
            {
                Text = "Rapor Türü:",
                Location = new Point(10, 15),
                AutoSize = true,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold)
            };

            cmbReportType = new ComboBox
            {
                Location = new Point(100, 12),
                Size = new Size(200, 25),
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 10F)
            };

            // Başlangıç tarihi
            var lblStartDate = new Label
            {
                Text = "Başlangıç:",
                Location = new Point(320, 15),
                AutoSize = true,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold)
            };

            dtpStartDate = new DateTimePicker
            {
                Location = new Point(400, 12),
                Size = new Size(150, 25),
                Format = DateTimePickerFormat.Short,
                Font = new Font("Segoe UI", 10F)
            };

            // Bitiş tarihi
            var lblEndDate = new Label
            {
                Text = "Bitiş:",
                Location = new Point(570, 15),
                AutoSize = true,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold)
            };

            dtpEndDate = new DateTimePicker
            {
                Location = new Point(610, 12),
                Size = new Size(150, 25),
                Format = DateTimePickerFormat.Short,
                Font = new Font("Segoe UI", 10F)
            };

            // Butonlar
            btnGenerate = new Button
            {
                Text = "📊 Rapor Oluştur",
                Location = new Point(780, 10),
                Size = new Size(120, 30),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(52, 152, 219),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold)
            };
            btnGenerate.Click += BtnGenerate_Click;

            btnExport = new Button
            {
                Text = "📁 Excel'e Aktar",
                Location = new Point(920, 10),
                Size = new Size(120, 30),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(46, 204, 113),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold)
            };
            btnExport.Click += BtnExport_Click;

            btnPrint = new Button
            {
                Text = "🖨️ Yazdır",
                Location = new Point(1060, 10),
                Size = new Size(100, 30),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(230, 126, 34),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold)
            };
            btnPrint.Click += BtnPrint_Click;

            // Toplam etiketi
            lblTotal = new Label
            {
                Text = "Toplam: 0 kayıt",
                Location = new Point(10, 60),
                AutoSize = true,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                ForeColor = Color.FromArgb(52, 73, 94)
            };

            controlPanel.Controls.AddRange(new Control[] 
            { 
                lblReportType, cmbReportType, lblStartDate, dtpStartDate, lblEndDate, dtpEndDate,
                btnGenerate, btnExport, btnPrint, lblTotal
            });

            // DataGridView
            dgvReport = new DataGridView
            {
                Dock = DockStyle.Fill,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                GridColor = Color.FromArgb(224, 224, 224),
                Font = new Font("Segoe UI", 9F)
            };

            dgvReport.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(52, 73, 94);
            dgvReport.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvReport.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            dgvReport.RowsDefaultCellStyle.BackColor = Color.White;
            dgvReport.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(245, 245, 245);

            // Ana panel'e kontrolleri ekle
            mainPanel.Controls.Add(dgvReport);
            mainPanel.Controls.Add(controlPanel);
            mainPanel.Controls.Add(titleLabel);

            this.Controls.Add(mainPanel);
            this.ResumeLayout(false);
        }

        private void LoadReportTypes()
        {
            cmbReportType.Items.Clear();
            cmbReportType.Items.AddRange(new object[]
            {
                "Günlük Satış Raporu",
                "Aylık Satış Raporu",
                "Düşük Stok Raporu",
                "Stok Hareket Raporu",
                "Müşteri Analizi",
                "Ürün Performans Raporu"
            });

            cmbReportType.SelectedIndex = 0;
            dtpStartDate.Value = DateTime.Today;
            dtpEndDate.Value = DateTime.Today;
        }

        private async void BtnGenerate_Click(object sender, EventArgs e)
        {
            try
            {
                btnGenerate.Enabled = false;
                btnGenerate.Text = "Oluşturuluyor...";

                DataTable? reportData = null;
                string reportTitle = "";

                switch (cmbReportType.SelectedIndex)
                {
                    case 0: // Günlük Satış Raporu
                        reportData = await ReportService.SalesReport.GetDailySalesReport(dtpStartDate.Value);
                        reportTitle = $"Günlük Satış Raporu - {dtpStartDate.Value:dd/MM/yyyy}";
                        break;

                    case 1: // Aylık Satış Raporu
                        reportData = await ReportService.SalesReport.GetMonthlySalesReport(dtpStartDate.Value.Year, dtpStartDate.Value.Month);
                        reportTitle = $"Aylık Satış Raporu - {dtpStartDate.Value:MMMM yyyy}";
                        break;

                    case 2: // Düşük Stok Raporu
                        reportData = await ReportService.StockReport.GetLowStockReport();
                        reportTitle = "Düşük Stok Raporu";
                        break;

                    case 3: // Stok Hareket Raporu
                        reportData = await ReportService.StockReport.GetStockMovementReport(dtpStartDate.Value, dtpEndDate.Value);
                        reportTitle = $"Stok Hareket Raporu - {dtpStartDate.Value:dd/MM/yyyy} - {dtpEndDate.Value:dd/MM/yyyy}";
                        break;

                    case 4: // Müşteri Analizi
        
                        reportTitle = "Müşteri Analizi";
                        break;

                    case 5: // Ürün Performans Raporu
                        reportData = await GenerateProductPerformanceReport();
                        reportTitle = "Ürün Performans Raporu";
                        break;
                }

                if (reportData != null)
                {
                    dgvReport.DataSource = reportData;
                    lblTotal.Text = $"Toplam: {reportData.Rows.Count} kayıt";
                    
                    // Rapor başlığını form başlığına ekle
                    this.Text = $"Raporlar - {reportTitle}";
                }
            }
            catch (Exception ex)
            {
                LogService.LogError($"Rapor oluşturulurken hata: {ex.Message}");
                MessageBox.Show("Rapor oluşturulurken hata oluştu!", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnGenerate.Enabled = true;
                btnGenerate.Text = "📊 Rapor Oluştur";
            }
        }

        private async Task<DataTable> GenerateCustomerAnalysis()
        {
            // Müşteri analizi artık mevcut değil, boş tablo döndür
            var dt = new DataTable();
            dt.Columns.Add("Bilgi", typeof(string));
            dt.Rows.Add("Müşteri analizi özelliği kaldırıldı");
            return dt;
        }

        private async Task<DataTable> GenerateProductPerformanceReport()
        {
            using var context = new MarketDbContext();
            var products = await context.SaleItems
                .Include(si => si.Product)
                .GroupBy(si => si.ProductId)
                .Select(g => new
                {
                    ProductName = g.First().Product.Name,
                    TotalQuantity = g.Sum(si => si.Quantity),
                    TotalRevenue = g.Sum(si => si.TotalPrice),
                    AvgPrice = g.Average(si => si.UnitPrice)
                })
                .OrderByDescending(x => x.TotalRevenue)
                .ToListAsync();

            var dt = new DataTable();
            dt.Columns.Add("Ürün Adı", typeof(string));
            dt.Columns.Add("Marka", typeof(string));
            dt.Columns.Add("Toplam Satış Adedi", typeof(int));
            dt.Columns.Add("Toplam Gelir", typeof(decimal));
            dt.Columns.Add("Ortalama Fiyat", typeof(decimal));

            foreach (var product in products)
            {
                dt.Rows.Add(
                    product.ProductName,
                    product.TotalQuantity,
                    product.TotalRevenue,
                    product.AvgPrice
                );
            }

            return dt;
        }

        private void BtnExport_Click(object sender, EventArgs e)
        {
            if (dgvReport.DataSource == null)
            {
                MessageBox.Show("Önce bir rapor oluşturun!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var saveFileDialog = new SaveFileDialog
                {
                    Filter = "Excel Dosyası (*.xlsx)|*.xlsx|CSV Dosyası (*.csv)|*.csv",
                    FileName = $"Rapor_{DateTime.Now:yyyyMMdd_HHmmss}"
                };

                if (saveFileDialog.ShowDialog() == DialogResult.OK)
                {
                    var data = (DataTable)dgvReport.DataSource;
                    
                    if (saveFileDialog.FilterIndex == 1) // Excel
                    {
                        ExportToExcel(data, saveFileDialog.FileName);
                    }
                    else // CSV
                    {
                        ExportToCsv(data, saveFileDialog.FileName);
                    }

                    LogService.LogInfo($"Rapor dışa aktarıldı: {saveFileDialog.FileName}");
                    MessageBox.Show("Rapor başarıyla dışa aktarıldı!", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                LogService.LogError($"Rapor dışa aktarılırken hata: {ex.Message}");
                MessageBox.Show("Rapor dışa aktarılırken hata oluştu!", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ExportToExcel(DataTable data, string fileName)
        {
            // Basit CSV formatında Excel dosyası oluştur
            var csvContent = new StringBuilder();
            
            // Başlıklar
            for (int i = 0; i < data.Columns.Count; i++)
            {
                csvContent.Append(data.Columns[i].ColumnName);
                if (i < data.Columns.Count - 1) csvContent.Append(",");
            }
            csvContent.AppendLine();

            // Veriler
            foreach (DataRow row in data.Rows)
            {
                for (int i = 0; i < data.Columns.Count; i++)
                {
                    csvContent.Append(row[i]?.ToString() ?? "");
                    if (i < data.Columns.Count - 1) csvContent.Append(",");
                }
                csvContent.AppendLine();
            }

            File.WriteAllText(fileName, csvContent.ToString());
        }

        private void ExportToCsv(DataTable data, string fileName)
        {
            var csvContent = new StringBuilder();
            
            // Başlıklar
            for (int i = 0; i < data.Columns.Count; i++)
            {
                csvContent.Append(data.Columns[i].ColumnName);
                if (i < data.Columns.Count - 1) csvContent.Append(",");
            }
            csvContent.AppendLine();

            // Veriler
            foreach (DataRow row in data.Rows)
            {
                for (int i = 0; i < data.Columns.Count; i++)
                {
                    csvContent.Append(row[i]?.ToString() ?? "");
                    if (i < data.Columns.Count - 1) csvContent.Append(",");
                }
                csvContent.AppendLine();
            }

            File.WriteAllText(fileName, csvContent.ToString());
        }

        private void BtnPrint_Click(object sender, EventArgs e)
        {
            if (dgvReport.DataSource == null)
            {
                MessageBox.Show("Önce bir rapor oluşturun!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var data = (DataTable)dgvReport.DataSource;
                var reportTitle = this.Text.Replace("Raporlar - ", "");
                PrintService.PrintSalesReport(data, reportTitle);
            }
            catch (Exception ex)
            {
                LogService.LogError($"Rapor yazdırılırken hata: {ex.Message}");
                MessageBox.Show("Rapor yazdırılırken hata oluştu!", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
