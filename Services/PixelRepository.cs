using System.Data;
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
    product.КодТовара AS ProductId,
    product.Артикул AS Article,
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
                int productIdOrdinal = reader.GetOrdinal("ProductId");
                int articleOrdinal = reader.GetOrdinal("Article");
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
                        reader.GetInt32(productIdOrdinal),
                        reader.GetString(articleOrdinal),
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

        public static ProductEditorOptions LoadProductEditorOptions()
        {
            const string sql = @"
SELECT Наименование FROM dbo.Категория ORDER BY Наименование;
SELECT Наименование FROM dbo.Производитель ORDER BY Наименование;
SELECT Наименование FROM dbo.Поставщик ORDER BY Наименование;
SELECT Наименование FROM dbo.ЕдиницаИзмерения ORDER BY Наименование;";

            try
            {
                using SqlConnection connection = new SqlConnection(ConnectionFactory.ConnectionString);
                using SqlCommand command = new SqlCommand(sql, connection);
                connection.Open();
                using SqlDataReader reader = command.ExecuteReader();
                List<string> categories = ReadNames(reader);
                reader.NextResult();
                List<string> manufacturers = ReadNames(reader);
                reader.NextResult();
                List<string> suppliers = ReadNames(reader);
                reader.NextResult();
                List<string> units = ReadNames(reader);
                return new ProductEditorOptions(categories, manufacturers, suppliers, units);
            }
            catch (SqlException exception)
            {
                throw new InvalidOperationException(
                    "Не удалось загрузить справочники товаров из базы данных Pixel.",
                    exception);
            }
        }

        public static ProductDetails? LoadProductDetails(int productId)
        {
            const string sql = @"
SELECT
    product.КодТовара AS ProductId,
    product.Артикул AS Article,
    product.Наименование AS ProductName,
    category.Наименование AS CategoryName,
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
WHERE product.КодТовара = @productId;";

            try
            {
                using SqlConnection connection = new SqlConnection(ConnectionFactory.ConnectionString);
                using SqlCommand command = new SqlCommand(sql, connection);
                command.Parameters.Add("@productId", SqlDbType.Int).Value = productId;
                connection.Open();
                using SqlDataReader reader = command.ExecuteReader();
                if (!reader.Read())
                {
                    return null;
                }

                int photoOrdinal = reader.GetOrdinal("PhotoPath");
                return new ProductDetails
                {
                    ProductId = reader.GetInt32(reader.GetOrdinal("ProductId")),
                    Article = reader.GetString(reader.GetOrdinal("Article")),
                    ProductName = reader.GetString(reader.GetOrdinal("ProductName")),
                    CategoryName = reader.GetString(reader.GetOrdinal("CategoryName")),
                    Description = reader.GetString(reader.GetOrdinal("Description")),
                    ManufacturerName = reader.GetString(reader.GetOrdinal("ManufacturerName")),
                    SupplierName = reader.GetString(reader.GetOrdinal("SupplierName")),
                    Price = reader.GetDecimal(reader.GetOrdinal("Price")),
                    UnitName = reader.GetString(reader.GetOrdinal("UnitName")),
                    StockQuantity = reader.GetInt32(reader.GetOrdinal("StockQuantity")),
                    DiscountPercent = reader.GetDecimal(reader.GetOrdinal("DiscountPercent")),
                    PhotoPath = reader.IsDBNull(photoOrdinal) ? null : reader.GetString(photoOrdinal),
                };
            }
            catch (SqlException exception)
            {
                throw new InvalidOperationException(
                    "Не удалось загрузить товар из базы данных Pixel.",
                    exception);
            }
        }

        public static int AddProduct(ProductDetails product)
        {
            const string nextIdSql = @"
SELECT ISNULL(MAX(КодТовара), 0) + 1
FROM dbo.Товар WITH (TABLOCKX, HOLDLOCK);";
            const string insertSql = @"
INSERT INTO dbo.Товар
(
    КодТовара,
    Артикул,
    Наименование,
    КодКатегории,
    Описание,
    КодПроизводителя,
    КодПоставщика,
    Цена,
    КодЕдиницы,
    КоличествоНаСкладе,
    Скидка,
    ПутьКФото
)
VALUES
(
    @productId,
    @article,
    @productName,
    (SELECT КодКатегории FROM dbo.Категория WHERE Наименование = @categoryName),
    @description,
    (SELECT КодПроизводителя FROM dbo.Производитель WHERE Наименование = @manufacturerName),
    (SELECT КодПоставщика FROM dbo.Поставщик WHERE Наименование = @supplierName),
    @price,
    (SELECT КодЕдиницы FROM dbo.ЕдиницаИзмерения WHERE Наименование = @unitName),
    @stockQuantity,
    @discountPercent,
    @photoPath
);";

            try
            {
                using SqlConnection connection = new SqlConnection(ConnectionFactory.ConnectionString);
                connection.Open();
                using SqlTransaction transaction = connection.BeginTransaction(IsolationLevel.Serializable);
                try
                {
                    int productId;
                    using (SqlCommand command = new SqlCommand(nextIdSql, connection, transaction))
                    {
                        productId = (int)command.ExecuteScalar()!;
                    }

                    using (SqlCommand command = new SqlCommand(
                        "SET IDENTITY_INSERT dbo.Товар ON;",
                        connection,
                        transaction))
                    {
                        command.ExecuteNonQuery();
                    }

                    try
                    {
                        using SqlCommand command = new SqlCommand(insertSql, connection, transaction);
                        command.Parameters.Add("@productId", SqlDbType.Int).Value = productId;
                        AddProductParameters(command, product, includeArticle: true);
                        command.ExecuteNonQuery();
                    }
                    finally
                    {
                        using SqlCommand command = new SqlCommand(
                            "SET IDENTITY_INSERT dbo.Товар OFF;",
                            connection,
                            transaction);
                        command.ExecuteNonQuery();
                    }

                    transaction.Commit();
                    return productId;
                }
                catch
                {
                    if (transaction.Connection != null)
                    {
                        transaction.Rollback();
                    }

                    throw;
                }
            }
            catch (SqlException exception)
            {
                throw new InvalidOperationException(
                    "Не удалось добавить товар. Проверьте уникальность артикула и значения полей.",
                    exception);
            }
        }

        public static void UpdateProduct(ProductDetails product)
        {
            const string sql = @"
UPDATE dbo.Товар
SET
    Наименование = @productName,
    КодКатегории = (SELECT КодКатегории FROM dbo.Категория WHERE Наименование = @categoryName),
    Описание = @description,
    КодПроизводителя = (SELECT КодПроизводителя FROM dbo.Производитель WHERE Наименование = @manufacturerName),
    КодПоставщика = (SELECT КодПоставщика FROM dbo.Поставщик WHERE Наименование = @supplierName),
    Цена = @price,
    КодЕдиницы = (SELECT КодЕдиницы FROM dbo.ЕдиницаИзмерения WHERE Наименование = @unitName),
    КоличествоНаСкладе = @stockQuantity,
    Скидка = @discountPercent,
    ПутьКФото = @photoPath
WHERE КодТовара = @productId;";

            try
            {
                using SqlConnection connection = new SqlConnection(ConnectionFactory.ConnectionString);
                using SqlCommand command = new SqlCommand(sql, connection);
                command.Parameters.Add("@productId", SqlDbType.Int).Value = product.ProductId;
                AddProductParameters(command, product);
                connection.Open();
                if (command.ExecuteNonQuery() != 1)
                {
                    throw new InvalidOperationException("Товар не найден. Обновите список товаров.");
                }
            }
            catch (SqlException exception)
            {
                throw new InvalidOperationException(
                    "Не удалось сохранить изменения товара. Проверьте уникальность артикула и значения полей.",
                    exception);
            }
        }

        public static ProductDeletionResult DeleteProduct(int productId)
        {
            const string checkSql = @"
SELECT
    CASE WHEN EXISTS (SELECT 1 FROM dbo.Товар WHERE КодТовара = @productId) THEN 1 ELSE 0 END,
    CASE WHEN EXISTS (SELECT 1 FROM dbo.ПозицияЗаказа WHERE КодТовара = @productId) THEN 1 ELSE 0 END;";
            const string deleteSql = "DELETE FROM dbo.Товар WHERE КодТовара = @productId;";

            try
            {
                using SqlConnection connection = new SqlConnection(ConnectionFactory.ConnectionString);
                connection.Open();
                using SqlTransaction transaction = connection.BeginTransaction(IsolationLevel.Serializable);
                try
                {
                    int exists;
                    int isInOrder;
                    using (SqlCommand command = new SqlCommand(checkSql, connection, transaction))
                    {
                        command.Parameters.Add("@productId", SqlDbType.Int).Value = productId;
                        using SqlDataReader reader = command.ExecuteReader();
                        reader.Read();
                        exists = reader.GetInt32(0);
                        isInOrder = reader.GetInt32(1);
                    }

                    if (exists == 0)
                    {
                        transaction.Rollback();
                        return ProductDeletionResult.NotFound;
                    }

                    if (isInOrder != 0)
                    {
                        transaction.Rollback();
                        return ProductDeletionResult.InUseByOrder;
                    }

                    using (SqlCommand command = new SqlCommand(deleteSql, connection, transaction))
                    {
                        command.Parameters.Add("@productId", SqlDbType.Int).Value = productId;
                        command.ExecuteNonQuery();
                    }

                    transaction.Commit();
                    return ProductDeletionResult.Deleted;
                }
                catch
                {
                    if (transaction.Connection != null)
                    {
                        transaction.Rollback();
                    }

                    throw;
                }
            }
            catch (SqlException exception)
            {
                throw new InvalidOperationException(
                    "Не удалось удалить товар из базы данных Pixel.",
                    exception);
            }
        }

        public static bool IsProductPhotoUsed(string photoPath)
        {
            const string sql = @"
SELECT COUNT(*)
FROM dbo.Товар
WHERE ПутьКФото = @photoPath;";

            try
            {
                using SqlConnection connection = new SqlConnection(ConnectionFactory.ConnectionString);
                using SqlCommand command = new SqlCommand(sql, connection);
                command.Parameters.Add("@photoPath", SqlDbType.NVarChar, 260).Value = photoPath;
                connection.Open();
                return (int)command.ExecuteScalar()! > 0;
            }
            catch (SqlException exception)
            {
                throw new InvalidOperationException(
                    "Не удалось проверить использование фотографии товара.",
                    exception);
            }
        }

        private static List<string> ReadNames(SqlDataReader reader)
        {
            List<string> names = new List<string>();
            while (reader.Read())
            {
                names.Add(reader.GetString(0));
            }

            return names;
        }

        private static void AddProductParameters(
            SqlCommand command,
            ProductDetails product,
            bool includeArticle = false)
        {
            if (includeArticle)
            {
                command.Parameters.Add("@article", SqlDbType.NVarChar, 20).Value = product.Article;
            }

            command.Parameters.Add("@productName", SqlDbType.NVarChar, 200).Value = product.ProductName;
            command.Parameters.Add("@categoryName", SqlDbType.NVarChar, 100).Value = product.CategoryName;
            command.Parameters.Add("@description", SqlDbType.NVarChar, 500).Value = product.Description;
            command.Parameters.Add("@manufacturerName", SqlDbType.NVarChar, 150).Value = product.ManufacturerName;
            command.Parameters.Add("@supplierName", SqlDbType.NVarChar, 150).Value = product.SupplierName;
            SqlParameter price = command.Parameters.Add("@price", SqlDbType.Decimal);
            price.Precision = 10;
            price.Scale = 2;
            price.Value = product.Price;
            command.Parameters.Add("@unitName", SqlDbType.NVarChar, 30).Value = product.UnitName;
            command.Parameters.Add("@stockQuantity", SqlDbType.Int).Value = product.StockQuantity;
            SqlParameter discount = command.Parameters.Add("@discountPercent", SqlDbType.Decimal);
            discount.Precision = 5;
            discount.Scale = 2;
            discount.Value = product.DiscountPercent;
            command.Parameters.Add("@photoPath", SqlDbType.NVarChar, 260).Value =
                (object?)product.PhotoPath ?? DBNull.Value;
        }
    }
}
