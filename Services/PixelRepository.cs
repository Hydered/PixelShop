using Microsoft.Data.SqlClient;
using PixelShop.Models;

namespace PixelShop.Services
{
    public static class PixelRepository
    {
        public static UserAccount? FindUser(string login, string password)
        {
            const string sql = @"
SELECT
    userAccount.ФИО AS FullName,
    role.Наименование AS RoleName
FROM dbo.Пользователь AS userAccount
INNER JOIN dbo.Роль AS role
    ON role.КодРоли = userAccount.КодРоли
WHERE userAccount.Логин = @login
  AND userAccount.Пароль = @password COLLATE Cyrillic_General_CS_AS;";

            try
            {
                using SqlConnection connection = new SqlConnection(ConnectionFactory.ConnectionString);
                using SqlCommand command = new SqlCommand(sql, connection);
                command.Parameters.Add("@login", System.Data.SqlDbType.NVarChar, 50).Value = login;
                command.Parameters.Add("@password", System.Data.SqlDbType.NVarChar, 100).Value = password;
                connection.Open();
                using SqlDataReader reader = command.ExecuteReader();
                if (!reader.Read())
                {
                    return null;
                }

                string fullName = reader.GetString(reader.GetOrdinal("FullName"));
                string roleName = reader.GetString(reader.GetOrdinal("RoleName"));
                return new UserAccount(fullName, roleName);
            }
            catch (SqlException exception)
            {
                throw new InvalidOperationException(
                    "Не удалось обратиться к базе данных Pixel. Проверьте, что SQL Server запущен и скрипт базы выполнен.",
                    exception);
            }
        }

        public static IReadOnlyList<ProductCard> LoadProducts()
        {
            const string sql = @"
SELECT
    category.Наименование AS CategoryName,
    product.Наименование AS ProductName,
    product.Описание AS Description,
    manufacturer.Наименование AS ManufacturerName,
    supplier.Наименование AS SupplierName,
    product.Цена AS Price,
    unit.Наименование AS UnitName,
    product.КоличествоНаСкладе AS StockQuantity,
    product.Скидка AS DiscountPercent,
    product.ПутьКФото AS PhotoPath
FROM dbo.Товар AS product
INNER JOIN dbo.Категория AS category
    ON category.КодКатегории = product.КодКатегории
INNER JOIN dbo.Производитель AS manufacturer
    ON manufacturer.КодПроизводителя = product.КодПроизводителя
INNER JOIN dbo.Поставщик AS supplier
    ON supplier.КодПоставщика = product.КодПоставщика
INNER JOIN dbo.ЕдиницаИзмерения AS unit
    ON unit.КодЕдиницы = product.КодЕдиницы
ORDER BY product.КодТовара;";

            List<ProductCard> products = new List<ProductCard>();
            try
            {
                using SqlConnection connection = new SqlConnection(ConnectionFactory.ConnectionString);
                using SqlCommand command = new SqlCommand(sql, connection);
                connection.Open();
                using SqlDataReader reader = command.ExecuteReader();
                int categoryOrdinal = reader.GetOrdinal("CategoryName");
                int nameOrdinal = reader.GetOrdinal("ProductName");
                int descriptionOrdinal = reader.GetOrdinal("Description");
                int manufacturerOrdinal = reader.GetOrdinal("ManufacturerName");
                int supplierOrdinal = reader.GetOrdinal("SupplierName");
                int priceOrdinal = reader.GetOrdinal("Price");
                int unitOrdinal = reader.GetOrdinal("UnitName");
                int stockOrdinal = reader.GetOrdinal("StockQuantity");
                int discountOrdinal = reader.GetOrdinal("DiscountPercent");
                int photoOrdinal = reader.GetOrdinal("PhotoPath");
                while (reader.Read())
                {
                    string? photoPath = reader.IsDBNull(photoOrdinal)
                        ? null
                        : reader.GetString(photoOrdinal);
                    ProductCard card = ProductCardFactory.Create(
                        reader.GetString(categoryOrdinal),
                        reader.GetString(nameOrdinal),
                        reader.GetString(descriptionOrdinal),
                        reader.GetString(manufacturerOrdinal),
                        reader.GetString(supplierOrdinal),
                        reader.GetDecimal(priceOrdinal),
                        reader.GetString(unitOrdinal),
                        reader.GetInt32(stockOrdinal),
                        reader.GetDecimal(discountOrdinal),
                        photoPath);
                    products.Add(card);
                }
            }
            catch (SqlException exception)
            {
                throw new InvalidOperationException(
                    "Не удалось загрузить товары из базы данных Pixel. Проверьте подключение к SQL Server.",
                    exception);
            }

            return products;
        }
    }
}
