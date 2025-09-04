using System.IO.Ports;
using System.Text;

namespace MarketOtomasyon.Services
{
    public static class CardReaderService
    {
        private static string? _lastCardId;
        private static DateTime _lastReadTime = DateTime.MinValue;

        public static string? ReadCardNumber()
        {
            try
            {
                // Basit bir simülasyon - gerçek uygulamada kart okuyucu cihazından okuma yapılır
                // Burada rastgele bir kart numarası üretiyoruz
                var random = new Random();
                var cardNumber = $"CARD{random.Next(100000, 999999)}";
                
                // Debounce: same card within 1 second ignored
                var now = DateTime.UtcNow;
                if (_lastCardId == cardNumber && (now - _lastReadTime).TotalMilliseconds < 1000)
                {
                    return null;
                }

                _lastCardId = cardNumber;
                _lastReadTime = now;
                return cardNumber;
            }
            catch (Exception ex)
            {
                LogService.LogError($"Kart okuma hatası: {ex.Message}");
                return null;
            }
        }

        public static async Task<(bool success, string? cardId, string? error)> ReadCardAsync(int? timeoutMs = null)
        {
            var settings = DeviceSettingsService.Load();
            var portName = settings.PortName;
            var baudRate = settings.BaudRate;
            var readTimeout = timeoutMs ?? settings.ReadTimeoutMs;

            try
            {
                using var serialPort = new SerialPort(portName, baudRate, Parity.None, 8, StopBits.One)
                {
                    ReadTimeout = readTimeout,
                    NewLine = "\n"
                };

                serialPort.Open();

                var cts = new CancellationTokenSource(readTimeout);
                var buffer = new StringBuilder();

                return await Task.Run<(bool, string?, string?)>(() =>
                {
                    try
                    {
                        var start = DateTime.UtcNow;
                        while (!cts.IsCancellationRequested)
                        {
                            var line = serialPort.ReadLine();
                            if (!string.IsNullOrWhiteSpace(line))
                            {
                                var normalized = Normalize(line);

                                if (!IsValidCardId(normalized))
                                {
                                    return (false, null, "Kart okunamadı. Lütfen tekrar deneyin.");
                                }

                                // Debounce: same card within 1 second ignored
                                var now = DateTime.UtcNow;
                                if (_lastCardId == normalized && (now - _lastReadTime).TotalMilliseconds < 1000)
                                {
                                    continue;
                                }

                                _lastCardId = normalized;
                                _lastReadTime = now;
                                return (true, normalized, null);
                            }
                        }
                        return (false, null, "Süre doldu, kart algılanmadı.");
                    }
                    catch (TimeoutException)
                    {
                        return (false, null, "Süre doldu, kart algılanmadı.");
                    }
                    catch (Exception ex)
                    {
                        return (false, null, $"Cihaz hatası: {ex.Message}");
                    }
                }, cts.Token);
            }
            catch (Exception ex)
            {
                // COM port bulunamadığında daha kullanıcı dostu mesaj
                if (ex.Message.Contains("Could not find file") || ex.Message.Contains("COM"))
                {
                    return (false, null, "Kart okuyucu cihazı bulunamadı. Lütfen cihazı kontrol edin.");
                }
                return (false, null, $"Port açılamadı: {ex.Message}");
            }
        }

        private static string Normalize(string raw)
        {
            var s = raw.Trim().ToUpperInvariant();
            // Remove non-hex/alpha-numeric
            var filtered = new string(s.Where(ch => char.IsLetterOrDigit(ch)).ToArray());
            return filtered;
        }

        private static bool IsValidCardId(string s)
        {
            if (string.IsNullOrWhiteSpace(s)) return false;
            // Accept 4-64 alphanum/hex
            return s.Length >= 4 && s.Length <= 64 && s.All(ch => char.IsLetterOrDigit(ch));
        }
    }
}


