USE master;
GO

IF DB_ID(N'Pixel') IS NOT NULL
BEGIN
    ALTER DATABASE Pixel SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE Pixel;
END;
GO

CREATE DATABASE Pixel
    COLLATE Cyrillic_General_CI_AS;
GO

USE Pixel;
GO

CREATE SCHEMA import;
GO

CREATE TABLE dbo.Роль
(
    КодРоли int IDENTITY(1, 1) NOT NULL,
    Наименование nvarchar(50) NOT NULL,
    CONSTRAINT PK_Роль PRIMARY KEY (КодРоли),
    CONSTRAINT UQ_Роль_Наименование UNIQUE (Наименование)
);
GO

CREATE TABLE dbo.Пользователь
(
    КодПользователя int IDENTITY(1, 1) NOT NULL,
    ФИО nvarchar(150) NOT NULL,
    Логин nvarchar(50) NOT NULL,
    Пароль nvarchar(100) COLLATE Cyrillic_General_CS_AS NOT NULL,
    КодРоли int NOT NULL,
    CONSTRAINT PK_Пользователь PRIMARY KEY (КодПользователя),
    CONSTRAINT UQ_Пользователь_Логин UNIQUE (Логин),
    CONSTRAINT FK_Пользователь_Роль FOREIGN KEY (КодРоли)
        REFERENCES dbo.Роль (КодРоли)
);
GO

CREATE TABLE dbo.Категория
(
    КодКатегории int IDENTITY(1, 1) NOT NULL,
    Наименование nvarchar(100) NOT NULL,
    CONSTRAINT PK_Категория PRIMARY KEY (КодКатегории),
    CONSTRAINT UQ_Категория_Наименование UNIQUE (Наименование)
);
GO

CREATE TABLE dbo.Производитель
(
    КодПроизводителя int IDENTITY(1, 1) NOT NULL,
    Наименование nvarchar(150) NOT NULL,
    CONSTRAINT PK_Производитель PRIMARY KEY (КодПроизводителя),
    CONSTRAINT UQ_Производитель_Наименование UNIQUE (Наименование)
);
GO

CREATE TABLE dbo.Поставщик
(
    КодПоставщика int IDENTITY(1, 1) NOT NULL,
    Наименование nvarchar(150) NOT NULL,
    CONSTRAINT PK_Поставщик PRIMARY KEY (КодПоставщика),
    CONSTRAINT UQ_Поставщик_Наименование UNIQUE (Наименование)
);
GO

CREATE TABLE dbo.ЕдиницаИзмерения
(
    КодЕдиницы int IDENTITY(1, 1) NOT NULL,
    Наименование nvarchar(30) NOT NULL,
    CONSTRAINT PK_ЕдиницаИзмерения PRIMARY KEY (КодЕдиницы),
    CONSTRAINT UQ_ЕдиницаИзмерения_Наименование UNIQUE (Наименование)
);
GO

CREATE TABLE dbo.Товар
(
    КодТовара int IDENTITY(1, 1) NOT NULL,
    Артикул nvarchar(20) NOT NULL,
    Наименование nvarchar(200) NOT NULL,
    КодКатегории int NOT NULL,
    Описание nvarchar(500) NOT NULL,
    КодПроизводителя int NOT NULL,
    КодПоставщика int NOT NULL,
    Цена decimal(10, 2) NOT NULL,
    КодЕдиницы int NOT NULL,
    КоличествоНаСкладе int NOT NULL,
    Скидка decimal(5, 2) NOT NULL,
    ПутьКФото nvarchar(260) NULL,
    CONSTRAINT PK_Товар PRIMARY KEY (КодТовара),
    CONSTRAINT UQ_Товар_Артикул UNIQUE (Артикул),
    CONSTRAINT FK_Товар_Категория FOREIGN KEY (КодКатегории)
        REFERENCES dbo.Категория (КодКатегории),
    CONSTRAINT FK_Товар_Производитель FOREIGN KEY (КодПроизводителя)
        REFERENCES dbo.Производитель (КодПроизводителя),
    CONSTRAINT FK_Товар_Поставщик FOREIGN KEY (КодПоставщика)
        REFERENCES dbo.Поставщик (КодПоставщика),
    CONSTRAINT FK_Товар_ЕдиницаИзмерения FOREIGN KEY (КодЕдиницы)
        REFERENCES dbo.ЕдиницаИзмерения (КодЕдиницы),
    CONSTRAINT CK_Товар_Цена CHECK (Цена >= 0),
    CONSTRAINT CK_Товар_Количество CHECK (КоличествоНаСкладе >= 0),
    CONSTRAINT CK_Товар_Скидка CHECK (Скидка >= 0 AND Скидка <= 100)
);
GO

CREATE TABLE dbo.СтатусЗаказа
(
    КодСтатуса int IDENTITY(1, 1) NOT NULL,
    Наименование nvarchar(50) NOT NULL,
    CONSTRAINT PK_СтатусЗаказа PRIMARY KEY (КодСтатуса),
    CONSTRAINT UQ_СтатусЗаказа_Наименование UNIQUE (Наименование)
);
GO

CREATE TABLE dbo.ПунктВыдачи
(
    КодПункта int IDENTITY(1, 1) NOT NULL,
    Адрес nvarchar(300) NOT NULL,
    CONSTRAINT PK_ПунктВыдачи PRIMARY KEY (КодПункта),
    CONSTRAINT UQ_ПунктВыдачи_Адрес UNIQUE (Адрес)
);
GO

CREATE TABLE dbo.Заказ
(
    КодЗаказа int IDENTITY(1, 1) NOT NULL,
    Артикул nvarchar(20) NOT NULL,
    КодСтатуса int NOT NULL,
    КодПункта int NOT NULL,
    ДатаЗаказа date NOT NULL,
    ДатаВыдачи date NOT NULL,
    CONSTRAINT PK_Заказ PRIMARY KEY (КодЗаказа),
    CONSTRAINT UQ_Заказ_Артикул UNIQUE (Артикул),
    CONSTRAINT FK_Заказ_СтатусЗаказа FOREIGN KEY (КодСтатуса)
        REFERENCES dbo.СтатусЗаказа (КодСтатуса),
    CONSTRAINT FK_Заказ_ПунктВыдачи FOREIGN KEY (КодПункта)
        REFERENCES dbo.ПунктВыдачи (КодПункта),
    CONSTRAINT CK_Заказ_Даты CHECK (ДатаВыдачи >= ДатаЗаказа)
);
GO

CREATE TABLE dbo.ПозицияЗаказа
(
    КодЗаказа int NOT NULL,
    КодТовара int NOT NULL,
    Количество int NOT NULL,
    CONSTRAINT PK_ПозицияЗаказа PRIMARY KEY (КодЗаказа, КодТовара),
    CONSTRAINT FK_ПозицияЗаказа_Заказ FOREIGN KEY (КодЗаказа)
        REFERENCES dbo.Заказ (КодЗаказа) ON DELETE CASCADE,
    CONSTRAINT FK_ПозицияЗаказа_Товар FOREIGN KEY (КодТовара)
        REFERENCES dbo.Товар (КодТовара),
    CONSTRAINT CK_ПозицияЗаказа_Количество CHECK (Количество > 0)
);
GO

CREATE INDEX IX_ПозицияЗаказа_КодТовара
    ON dbo.ПозицияЗаказа (КодТовара);
GO

CREATE TABLE import.ProductRaw
(
    Article nvarchar(50) NULL,
    ProductName nvarchar(200) NULL,
    CategoryName nvarchar(100) NULL,
    Description nvarchar(500) NULL,
    ManufacturerName nvarchar(150) NULL,
    SupplierName nvarchar(150) NULL,
    PriceText nvarchar(50) NULL,
    UnitName nvarchar(50) NULL,
    StockText nvarchar(50) NULL,
    DiscountText nvarchar(50) NULL,
    PhotoPath nvarchar(260) NULL
);
GO

CREATE TABLE import.UserRaw
(
    FullName nvarchar(150) NULL,
    RoleName nvarchar(50) NULL,
    Login nvarchar(50) NULL,
    Password nvarchar(100) NULL
);
GO

CREATE TABLE import.OrderRaw
(
    Article nvarchar(20) NULL,
    StatusName nvarchar(50) NULL,
    Address nvarchar(300) NULL,
    OrderDate nvarchar(20) NULL,
    IssueDate nvarchar(20) NULL
);
GO

CREATE TABLE import.OrderItemRaw
(
    OrderArticle nvarchar(20) NULL,
    ProductArticle nvarchar(20) NULL,
    QuantityText nvarchar(20) NULL
);
GO

SET NOCOUNT ON;
SET XACT_ABORT ON;

DECLARE @ImportPath nvarchar(4000) = N'c:\Users\malko\Downloads\DE_2026_variant_3\Database\import';
DECLARE @Sql nvarchar(max);

BEGIN TRY
    BEGIN TRANSACTION;

    SET @Sql = N'BULK INSERT import.ProductRaw FROM ''' + @ImportPath + N'\products.csv'' '
        + N'WITH (CODEPAGE = ''65001'', FIELDTERMINATOR = '';'', ROWTERMINATOR = ''0x0a'', FIRSTROW = 2, TABLOCK);';
    EXEC sys.sp_executesql @Sql;

    SET @Sql = N'BULK INSERT import.UserRaw FROM ''' + @ImportPath + N'\users.csv'' '
        + N'WITH (CODEPAGE = ''65001'', FIELDTERMINATOR = '';'', ROWTERMINATOR = ''0x0a'', FIRSTROW = 2, TABLOCK);';
    EXEC sys.sp_executesql @Sql;

    SET @Sql = N'BULK INSERT import.OrderRaw FROM ''' + @ImportPath + N'\orders.csv'' '
        + N'WITH (CODEPAGE = ''65001'', FIELDTERMINATOR = '';'', ROWTERMINATOR = ''0x0a'', FIRSTROW = 2, TABLOCK);';
    EXEC sys.sp_executesql @Sql;

    SET @Sql = N'BULK INSERT import.OrderItemRaw FROM ''' + @ImportPath + N'\order_items.csv'' '
        + N'WITH (CODEPAGE = ''65001'', FIELDTERMINATOR = '';'', ROWTERMINATOR = ''0x0a'', FIRSTROW = 2, TABLOCK);';
    EXEC sys.sp_executesql @Sql;

    INSERT INTO dbo.Роль (Наименование)
    SELECT DISTINCT LTRIM(RTRIM(RoleName))
    FROM import.UserRaw
    WHERE NULLIF(LTRIM(RTRIM(RoleName)), N'') IS NOT NULL
    ORDER BY LTRIM(RTRIM(RoleName));

    INSERT INTO dbo.Пользователь (ФИО, Логин, Пароль, КодРоли)
    SELECT
        LTRIM(RTRIM(raw.FullName)),
        LTRIM(RTRIM(raw.Login)),
        raw.Password,
        role.КодРоли
    FROM import.UserRaw AS raw
    INNER JOIN dbo.Роль AS role
        ON role.Наименование = LTRIM(RTRIM(raw.RoleName))
    WHERE NULLIF(LTRIM(RTRIM(raw.Login)), N'') IS NOT NULL
    ORDER BY LTRIM(RTRIM(raw.Login));

    INSERT INTO dbo.Категория (Наименование)
    SELECT DISTINCT LTRIM(RTRIM(CategoryName))
    FROM import.ProductRaw
    WHERE NULLIF(LTRIM(RTRIM(CategoryName)), N'') IS NOT NULL
    ORDER BY LTRIM(RTRIM(CategoryName));

    INSERT INTO dbo.Производитель (Наименование)
    SELECT DISTINCT LTRIM(RTRIM(ManufacturerName))
    FROM import.ProductRaw
    WHERE NULLIF(LTRIM(RTRIM(ManufacturerName)), N'') IS NOT NULL
    ORDER BY LTRIM(RTRIM(ManufacturerName));

    INSERT INTO dbo.Поставщик (Наименование)
    SELECT DISTINCT LTRIM(RTRIM(SupplierName))
    FROM import.ProductRaw
    WHERE NULLIF(LTRIM(RTRIM(SupplierName)), N'') IS NOT NULL
    ORDER BY LTRIM(RTRIM(SupplierName));

    INSERT INTO dbo.ЕдиницаИзмерения (Наименование)
    SELECT DISTINCT LTRIM(RTRIM(UnitName))
    FROM import.ProductRaw
    WHERE NULLIF(LTRIM(RTRIM(UnitName)), N'') IS NOT NULL
    ORDER BY LTRIM(RTRIM(UnitName));

    INSERT INTO dbo.Товар
    (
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
    SELECT
        LTRIM(RTRIM(raw.Article)),
        LTRIM(RTRIM(raw.ProductName)),
        category.КодКатегории,
        LTRIM(RTRIM(raw.Description)),
        manufacturer.КодПроизводителя,
        supplier.КодПоставщика,
        CONVERT(decimal(10, 2), raw.PriceText),
        unit.КодЕдиницы,
        CONVERT(int, raw.StockText),
        CONVERT(decimal(5, 2), raw.DiscountText),
        NULLIF(LTRIM(RTRIM(raw.PhotoPath)), N'')
    FROM import.ProductRaw AS raw
    INNER JOIN dbo.Категория AS category
        ON category.Наименование = LTRIM(RTRIM(raw.CategoryName))
    INNER JOIN dbo.Производитель AS manufacturer
        ON manufacturer.Наименование = LTRIM(RTRIM(raw.ManufacturerName))
    INNER JOIN dbo.Поставщик AS supplier
        ON supplier.Наименование = LTRIM(RTRIM(raw.SupplierName))
    INNER JOIN dbo.ЕдиницаИзмерения AS unit
        ON unit.Наименование = LTRIM(RTRIM(raw.UnitName))
    WHERE NULLIF(LTRIM(RTRIM(raw.Article)), N'') IS NOT NULL
    ORDER BY LTRIM(RTRIM(raw.Article));

    INSERT INTO dbo.СтатусЗаказа (Наименование)
    SELECT DISTINCT LTRIM(RTRIM(StatusName))
    FROM import.OrderRaw
    WHERE NULLIF(LTRIM(RTRIM(StatusName)), N'') IS NOT NULL
    ORDER BY LTRIM(RTRIM(StatusName));

    INSERT INTO dbo.ПунктВыдачи (Адрес)
    SELECT DISTINCT LTRIM(RTRIM(Address))
    FROM import.OrderRaw
    WHERE NULLIF(LTRIM(RTRIM(Address)), N'') IS NOT NULL
    ORDER BY LTRIM(RTRIM(Address));

    INSERT INTO dbo.Заказ (Артикул, КодСтатуса, КодПункта, ДатаЗаказа, ДатаВыдачи)
    SELECT
        LTRIM(RTRIM(raw.Article)),
        status.КодСтатуса,
        point.КодПункта,
        CONVERT(date, raw.OrderDate, 23),
        CONVERT(date, raw.IssueDate, 23)
    FROM import.OrderRaw AS raw
    INNER JOIN dbo.СтатусЗаказа AS status
        ON status.Наименование = LTRIM(RTRIM(raw.StatusName))
    INNER JOIN dbo.ПунктВыдачи AS point
        ON point.Адрес = LTRIM(RTRIM(raw.Address))
    WHERE NULLIF(LTRIM(RTRIM(raw.Article)), N'') IS NOT NULL
    ORDER BY LTRIM(RTRIM(raw.Article));

    INSERT INTO dbo.ПозицияЗаказа (КодЗаказа, КодТовара, Количество)
    SELECT
        customerOrder.КодЗаказа,
        product.КодТовара,
        CONVERT(int, raw.QuantityText)
    FROM import.OrderItemRaw AS raw
    INNER JOIN dbo.Заказ AS customerOrder
        ON customerOrder.Артикул = LTRIM(RTRIM(raw.OrderArticle))
    INNER JOIN dbo.Товар AS product
        ON product.Артикул = LTRIM(RTRIM(raw.ProductArticle))
    WHERE NULLIF(LTRIM(RTRIM(raw.OrderArticle)), N'') IS NOT NULL;

    IF (SELECT COUNT(*) FROM dbo.Товар) <> 30
        THROW 50001, N'Ожидалось 30 товаров после загрузки.', 1;

    IF (SELECT COUNT(*) FROM dbo.Пользователь) <> 10
        THROW 50002, N'Ожидалось 10 пользователей после загрузки.', 1;

    IF (SELECT COUNT(*) FROM dbo.Заказ) <> 12
        THROW 50003, N'Ожидалось 12 заказов после загрузки.', 1;

    IF (SELECT COUNT(*) FROM dbo.ПозицияЗаказа) <> 28
        THROW 50004, N'Ожидалось 28 позиций заказов после загрузки.', 1;

    COMMIT TRANSACTION;
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0
        ROLLBACK TRANSACTION;
    THROW;
END CATCH;
GO

DROP TABLE import.OrderItemRaw;
DROP TABLE import.OrderRaw;
DROP TABLE import.UserRaw;
DROP TABLE import.ProductRaw;
DROP SCHEMA import;
GO

SELECT N'Роль' AS Таблица, COUNT(*) AS Количество FROM dbo.Роль
UNION ALL
SELECT N'Пользователь', COUNT(*) FROM dbo.Пользователь
UNION ALL
SELECT N'Категория', COUNT(*) FROM dbo.Категория
UNION ALL
SELECT N'Производитель', COUNT(*) FROM dbo.Производитель
UNION ALL
SELECT N'Поставщик', COUNT(*) FROM dbo.Поставщик
UNION ALL
SELECT N'ЕдиницаИзмерения', COUNT(*) FROM dbo.ЕдиницаИзмерения
UNION ALL
SELECT N'Товар', COUNT(*) FROM dbo.Товар
UNION ALL
SELECT N'СтатусЗаказа', COUNT(*) FROM dbo.СтатусЗаказа
UNION ALL
SELECT N'ПунктВыдачи', COUNT(*) FROM dbo.ПунктВыдачи
UNION ALL
SELECT N'Заказ', COUNT(*) FROM dbo.Заказ
UNION ALL
SELECT N'ПозицияЗаказа', COUNT(*) FROM dbo.ПозицияЗаказа;
GO


USE Pixel;
GO

IF NOT EXISTS
(
    SELECT 1
    FROM sys.indexes
    WHERE name = N'IX_ПозицияЗаказа_КодТовара'
      AND object_id = OBJECT_ID(N'dbo.ПозицияЗаказа')
)
BEGIN
    CREATE INDEX IX_ПозицияЗаказа_КодТовара
        ON dbo.ПозицияЗаказа (КодТовара);
END;
GO