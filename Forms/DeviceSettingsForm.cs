using MarketOtomasyon.Services;
using System.Drawing;
using System.IO.Ports;
using System.Windows.Forms;

namespace MarketOtomasyon.Forms
{
    public class DeviceSettingsForm : Form
    {
        private ComboBox cmbPorts = null!;
        private NumericUpDown numBaud = null!;
        private NumericUpDown numTimeout = null!;
        private Button btnTest = null!;
        private Button btnSave = null!;

        public DeviceSettingsForm()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            Text = "Cihaz Ayarları";
            Width = 400; Height = 240; StartPosition = FormStartPosition.CenterParent;

            var lblPort = new Label { Text = "Port:", Left = 20, Top = 20, Width = 120 };
            cmbPorts = new ComboBox { Left = 150, Top = 18, Width = 200, DropDownStyle = ComboBoxStyle.DropDownList };
            cmbPorts.Items.AddRange(SerialPort.GetPortNames());

            var lblBaud = new Label { Text = "BaudRate:", Left = 20, Top = 60, Width = 120 };
            numBaud = new NumericUpDown { Left = 150, Top = 58, Width = 200, Minimum = 1200, Maximum = 115200, Increment = 600, Value = 9600 };

            var lblTimeout = new Label { Text = "Timeout (ms):", Left = 20, Top = 100, Width = 120 };
            numTimeout = new NumericUpDown { Left = 150, Top = 98, Width = 200, Minimum = 1000, Maximum = 20000, Increment = 500, Value = 5000 };

            btnTest = new Button { Text = "Test", Left = 150, Top = 140, Width = 90 };
            btnTest.Click += async (s, e) =>
            {
                var settings = new DeviceSettings
                {
                    PortName = cmbPorts.SelectedItem?.ToString() ?? "COM1",
                    BaudRate = (int)numBaud.Value,
                    ReadTimeoutMs = (int)numTimeout.Value
                };
                DeviceSettingsService.Save(settings);
                var (ok, cardId, error) = await CardReaderService.ReadCardAsync(2000);
                MessageBox.Show(ok ? $"Kart: {cardId}" : (error ?? "Başarısız"));
            };

            btnSave = new Button { Text = "Kaydet", Left = 260, Top = 140, Width = 90 };
            btnSave.Click += (s, e) =>
            {
                var settings = new DeviceSettings
                {
                    PortName = cmbPorts.SelectedItem?.ToString() ?? "COM1",
                    BaudRate = (int)numBaud.Value,
                    ReadTimeoutMs = (int)numTimeout.Value
                };
                DeviceSettingsService.Save(settings);
                MessageBox.Show("Ayarlar kaydedildi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                DialogResult = DialogResult.OK;
                Close();
            };

            var loaded = DeviceSettingsService.Load();
            if (!string.IsNullOrEmpty(loaded.PortName)) cmbPorts.SelectedItem = loaded.PortName;
            numBaud.Value = loaded.BaudRate;
            numTimeout.Value = loaded.ReadTimeoutMs;

            Controls.AddRange(new Control[] { lblPort, cmbPorts, lblBaud, numBaud, lblTimeout, numTimeout, btnTest, btnSave });
        }
    }
}


