using MarketOtomasyon.Data;
using MarketOtomasyon.Models;
using Microsoft.EntityFrameworkCore;

namespace MarketOtomasyon.Forms
{
    public partial class LogsForm : Form
    {
        private MarketDbContext context;
        private DataGridView dgvLogs;
        private Button btnRefresh;
        private Button btnClearLogs;
        private DateTimePicker dtpStartDate;
        private DateTimePicker dtpEndDate;
        private ComboBox cmbLogType;
        private Label lblStartDate;
        private Label lblEndDate;
        private Label lblLogType;
        private Button btnFilter;

        public LogsForm()
        {
            context = new MarketDbContext();
            InitializeComponent();
            LoadLogs();
        }

        private void InitializeComponent()
        {
            this.dgvLogs = new DataGridView();
            this.btnRefresh = new Button();
            this.btnClearLogs = new Button();
            this.dtpStartDate = new DateTimePicker();
            this.dtpEndDate = new DateTimePicker();
            this.cmbLogType = new ComboBox();
            this.lblStartDate = new Label();
            this.lblEndDate = new Label();
            this.lblLogType = new Label();
            this.btnFilter = new Button();
            this.dgvLogs.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblStartDate
            // 
            this.lblStartDate.AutoSize = true;
            this.lblStartDate.Location = new Point(25, 25);
            this.lblStartDate.Name = "lblStartDate";
            this.lblStartDate.Size = new Size(80, 20);
            this.lblStartDate.Text = "Başlangıç:";
            this.lblStartDate.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            // 
            // dtpStartDate
            // 
            this.dtpStartDate.Location = new Point(115, 25);
            this.dtpStartDate.Name = "dtpStartDate";
            this.dtpStartDate.Size = new Size(150, 25);
            this.dtpStartDate.TabIndex = 0;
            this.dtpStartDate.Value = DateTime.Today.AddDays(-7);
            this.dtpStartDate.Font = new Font("Segoe UI", 10F);
            // 
            // lblEndDate
            // 
            this.lblEndDate.AutoSize = true;
            this.lblEndDate.Location = new Point(285, 25);
            this.lblEndDate.Name = "lblEndDate";
            this.lblEndDate.Size = new Size(50, 20);
            this.lblEndDate.Text = "Bitiş:";
            this.lblEndDate.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            // 
            // dtpEndDate
            // 
            this.dtpEndDate.Location = new Point(345, 25);
            this.dtpEndDate.Name = "dtpEndDate";
            this.dtpEndDate.Size = new Size(150, 25);
            this.dtpEndDate.TabIndex = 1;
            this.dtpEndDate.Value = DateTime.Today;
            this.dtpEndDate.Font = new Font("Segoe UI", 10F);
            // 
            // lblLogType
            // 
            this.lblLogType.AutoSize = true;
            this.lblLogType.Location = new Point(515, 25);
            this.lblLogType.Name = "lblLogType";
            this.lblLogType.Size = new Size(70, 20);
            this.lblLogType.Text = "Log Tipi:";
            this.lblLogType.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            // 
            // cmbLogType
            // 
            this.cmbLogType.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmbLogType.Location = new Point(595, 25);
            this.cmbLogType.Name = "cmbLogType";
            this.cmbLogType.Size = new Size(120, 25);
            this.cmbLogType.TabIndex = 2;
            this.cmbLogType.Items.AddRange(new object[] { "Tümü", "Info", "Error", "Warning" });
            this.cmbLogType.SelectedIndex = 0;
            this.cmbLogType.Font = new Font("Segoe UI", 10F);
            // 
            // btnFilter
            // 
            this.btnFilter.Location = new Point(735, 25);
            this.btnFilter.Name = "btnFilter";
            this.btnFilter.Size = new Size(100, 30);
            this.btnFilter.TabIndex = 3;
            this.btnFilter.Text = "🔍 Filtrele";
            this.btnFilter.Click += new EventHandler(this.btnFilter_Click);
            this.btnFilter.BackColor = Color.FromArgb(23, 162, 184);
            this.btnFilter.ForeColor = Color.White;
            this.btnFilter.FlatStyle = FlatStyle.Flat;
            this.btnFilter.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            // 
            // dgvLogs
            // 
            this.dgvLogs.AllowUserToAddRows = false;
            this.dgvLogs.AllowUserToDeleteRows = false;
            this.dgvLogs.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvLogs.Location = new Point(25, 70);
            this.dgvLogs.Name = "dgvLogs";
            this.dgvLogs.ReadOnly = true;
            this.dgvLogs.Size = new Size(950, 450);
            this.dgvLogs.TabIndex = 4;
            this.dgvLogs.BackgroundColor = Color.White;
            this.dgvLogs.Font = new Font("Segoe UI", 10F);
            // 
            // btnRefresh
            // 
            this.btnRefresh.Location = new Point(25, 540);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new Size(100, 35);
            this.btnRefresh.TabIndex = 5;
            this.btnRefresh.Text = "🔄 Yenile";
            this.btnRefresh.Click += new EventHandler(this.btnRefresh_Click);
            this.btnRefresh.BackColor = Color.FromArgb(40, 167, 69);
            this.btnRefresh.ForeColor = Color.White;
            this.btnRefresh.FlatStyle = FlatStyle.Flat;
            this.btnRefresh.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            // 
            // btnClearLogs
            // 
            this.btnClearLogs.Location = new Point(140, 540);
            this.btnClearLogs.Name = "btnClearLogs";
            this.btnClearLogs.Size = new Size(120, 35);
            this.btnClearLogs.TabIndex = 6;
            this.btnClearLogs.Text = "🗑️ Logları Temizle";
            this.btnClearLogs.Click += new EventHandler(this.btnClearLogs_Click);
            this.btnClearLogs.BackColor = Color.FromArgb(220, 53, 69);
            this.btnClearLogs.ForeColor = Color.White;
            this.btnClearLogs.FlatStyle = FlatStyle.Flat;
            this.btnClearLogs.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            // 
            // LogsForm
            // 
            this.AutoScaleDimensions = new SizeF(8F, 20F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new Size(1000, 600);
            this.Controls.Add(this.btnClearLogs);
            this.Controls.Add(this.btnRefresh);
            this.Controls.Add(this.dgvLogs);
            this.Controls.Add(this.btnFilter);
            this.Controls.Add(this.cmbLogType);
            this.Controls.Add(this.lblLogType);
            this.Controls.Add(this.dtpEndDate);
            this.Controls.Add(this.lblEndDate);
            this.Controls.Add(this.dtpStartDate);
            this.Controls.Add(this.lblStartDate);
            this.Name = "LogsForm";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Market Otomasyon Enterprise - Sistem Logları";
            this.BackColor = Color.FromArgb(248, 249, 250);
            this.Font = new Font("Segoe UI", 10F);
            this.dgvLogs.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private void LoadLogs()
        {
            try
            {
                var logs = context.Logs
                    .Include(l => l.User)
                    .OrderByDescending(l => l.Date)
                    .Take(1000) // Son 1000 log
                    .ToList();

                dgvLogs.DataSource = logs;
                
                // Kolonları ayarla
                dgvLogs.Columns["Id"].Visible = false;
                dgvLogs.Columns["UserId"].Visible = false;
                dgvLogs.Columns["User"].Visible = false;
                
                dgvLogs.Columns["LogType"].HeaderText = "Log Tipi";
                dgvLogs.Columns["Message"].HeaderText = "Mesaj";
                dgvLogs.Columns["Date"].HeaderText = "Tarih";

                // Kolon genişliklerini ayarla
                dgvLogs.Columns["LogType"].Width = 100;
                dgvLogs.Columns["Message"].Width = 600;
                dgvLogs.Columns["Date"].Width = 200;

                // Başlık stilini ayarla
                dgvLogs.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(52, 58, 64);
                dgvLogs.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
                dgvLogs.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Log listesi yüklenirken hata oluştu: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnFilter_Click(object sender, EventArgs e)
        {
            try
            {
                var startDate = dtpStartDate.Value.Date;
                var endDate = dtpEndDate.Value.Date.AddDays(1).AddSeconds(-1);
                var logType = cmbLogType.Text;

                var query = context.Logs
                    .Include(l => l.User)
                    .Where(l => l.Date >= startDate && l.Date <= endDate);

                if (logType != "Tümü")
                {
                    query = query.Where(l => l.LogType == logType);
                }

                var logs = query
                    .OrderByDescending(l => l.Date)
                    .Take(1000)
                    .ToList();

                dgvLogs.DataSource = logs;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Filtreleme sırasında hata oluştu: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadLogs();
        }

        private void btnClearLogs_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("30 günden eski logları silmek istediğinizden emin misiniz?", "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try
                {
                    var oldLogs = context.Logs
                        .Where(l => l.Date < DateTime.Today.AddDays(-30))
                        .ToList();

                    context.Logs.RemoveRange(oldLogs);
                    context.SaveChanges();

                    MessageBox.Show("30 günden eski loglar silindi.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadLogs();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Loglar silinirken hata oluştu: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}
