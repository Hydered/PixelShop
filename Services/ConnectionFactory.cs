using System.Configuration;

namespace PixelShop.Services
{
    public static class ConnectionFactory
    {
        public static string ConnectionString
        {
            get
            {
                string? configured = ConfigurationManager.ConnectionStrings["Pixel"]?.ConnectionString;
                if (!string.IsNullOrWhiteSpace(configured))
                {
                    return configured;
                }

                return "Server=localhost\\SQLEXPRESS;Database=Pixel;Trusted_Connection=True;TrustServerCertificate=True;Encrypt=False;";
            }
        }
    }
}
