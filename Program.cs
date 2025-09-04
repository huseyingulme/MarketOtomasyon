using MarketOtomasyon.Data;
using MarketOtomasyon.Forms;
using MarketOtomasyon.Models;
using MarketOtomasyon.Services;
using System.Windows.Forms;

namespace MarketOtomasyon
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();
            
            // Veritabanını başlat
            InitializeDatabase();
            
            // LoginForm ile başla
            Application.Run(new LoginForm());
        }

        private static void InitializeDatabase()
        {
            try
            {
                DatabaseSetup.InitializeDatabase();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Veritabanı başlatma hatası: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}