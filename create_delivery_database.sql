IF DB_ID(N'delivery') IS NULL
BEGIN
    CREATE DATABASE delivery;
END
GO

USE delivery;
GO

IF OBJECT_ID(N'dbo.Поставщики', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Поставщики
    (
        КодПоставщика int NOT NULL PRIMARY KEY,
        Адрес nvarchar(200) NULL,
        Примечание nvarchar(200) NULL
    );
END
GO

IF OBJECT_ID(N'dbo.ФизическиеЛица', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.ФизическиеЛица
    (
        КодПоставщика int NOT NULL PRIMARY KEY,
        Фамилия nvarchar(50) NOT NULL,
        Имя nvarchar(50) NOT NULL,
        Отчество nvarchar(50) NULL,
        НомерСвидетельства nvarchar(30) NULL,
        CONSTRAINT FK_ФизическиеЛица_Поставщики FOREIGN KEY (КодПоставщика)
            REFERENCES dbo.Поставщики(КодПоставщика)
    );
END
GO

IF OBJECT_ID(N'dbo.ЮридическиеЛица', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.ЮридическиеЛица
    (
        КодПоставщика int NOT NULL PRIMARY KEY,
        Название nvarchar(100) NOT NULL,
        ИНН nvarchar(20) NULL,
        Телефон nvarchar(30) NULL,
        CONSTRAINT FK_ЮридическиеЛица_Поставщики FOREIGN KEY (КодПоставщика)
            REFERENCES dbo.Поставщики(КодПоставщика)
    );
END
GO

IF OBJECT_ID(N'dbo.Договоры', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Договоры
    (
        НомерДоговора int NOT NULL PRIMARY KEY,
        ДатаДоговора date NOT NULL,
        КодПоставщика int NOT NULL,
        Комментарий nvarchar(200) NULL,
        CONSTRAINT FK_Договоры_Поставщики FOREIGN KEY (КодПоставщика)
            REFERENCES dbo.Поставщики(КодПоставщика)
    );
END
GO

IF OBJECT_ID(N'dbo.Товары', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Товары
    (
        КодТовара int NOT NULL PRIMARY KEY,
        Товар nvarchar(100) NOT NULL,
        ЕдиницаИзмерения nvarchar(20) NULL
    );
END
GO

IF OBJECT_ID(N'dbo.Поставлено', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Поставлено
    (
        КодПоставки int IDENTITY(1,1) NOT NULL PRIMARY KEY,
        НомерДоговора int NOT NULL,
        КодТовара int NOT NULL,
        Количество int NOT NULL,
        Цена money NOT NULL,
        CONSTRAINT FK_Поставлено_Договоры FOREIGN KEY (НомерДоговора)
            REFERENCES dbo.Договоры(НомерДоговора),
        CONSTRAINT FK_Поставлено_Товары FOREIGN KEY (КодТовара)
            REFERENCES dbo.Товары(КодТовара)
    );
END
GO

IF NOT EXISTS (SELECT 1 FROM dbo.Поставщики)
BEGIN
    INSERT INTO dbo.Поставщики (КодПоставщика, Адрес, Примечание)
    VALUES
        (1, N'г. Харьков, пр. Победы, 12', N'тел. 32-18-44'),
        (2, N'г. Киев, пр. Победы, 5', N'тел. 33-33-44'),
        (3, N'г. Харьков, ул. Сумская, 10', N'тел. 45-11-22'),
        (4, N'г. Одесса, ул. Дерибасовская, 8', N'тел. 41-22-10'),
        (5, N'г. Полтава, ул. Соборности, 17', N'тел. 55-15-20');
END
GO

IF NOT EXISTS (SELECT 1 FROM dbo.ФизическиеЛица)
BEGIN
    INSERT INTO dbo.ФизическиеЛица (КодПоставщика, Фамилия, Имя, Отчество, НомерСвидетельства)
    VALUES
        (1, N'Петров', N'Павел', N'Петрович', N'1234567'),
        (2, N'Иванов', N'Иван', N'Иванович', N'2233445'),
        (3, N'Сидоров', N'Илья', N'Ильич', N'3344556');
END
GO

IF NOT EXISTS (SELECT 1 FROM dbo.ЮридическиеЛица)
BEGIN
    INSERT INTO dbo.ЮридическиеЛица (КодПоставщика, Название, ИНН, Телефон)
    VALUES
        (4, N'ООО "Техноснаб"', N'1234567890', N'41-22-10'),
        (5, N'АО "Поставка"', N'0987654321', N'55-15-20');
END
GO

IF NOT EXISTS (SELECT 1 FROM dbo.Товары)
BEGIN
    INSERT INTO dbo.Товары (КодТовара, Товар, ЕдиницаИзмерения)
    VALUES
        (1, N'Магнитофон', N'шт.'),
        (2, N'Монитор', N'шт.'),
        (3, N'Телевизор', N'шт.'),
        (4, N'Принтер', N'шт.'),
        (5, N'Сканер', N'шт.');
END
GO

IF NOT EXISTS (SELECT 1 FROM dbo.Договоры)
BEGIN
    INSERT INTO dbo.Договоры (НомерДоговора, ДатаДоговора, КодПоставщика, Комментарий)
    VALUES
        (1, '1999-03-17', 1, N'Основание - накладная 34 от 20.03.1999'),
        (2, '1999-03-22', 2, N'Основание - счет-фактура 08-73 от 20.03.1999'),
        (3, '1999-03-23', 3, N'Основание - счет-фактура 08-172 от 29.03.1999'),
        (4, '1999-09-23', 1, N'Основание - заказ от 23.09.1999'),
        (5, '1999-09-24', 4, N'Основание - накладная 74 от 11.10.1999'),
        (7, '1999-10-02', 2, N'Основание - счет-фактура 09-12 от 20.10.1999');
END
GO

IF NOT EXISTS (SELECT 1 FROM dbo.Поставлено)
BEGIN
    INSERT INTO dbo.Поставлено (НомерДоговора, КодТовара, Количество, Цена)
    VALUES
        (1, 1, 25, 544.60),
        (1, 2, 42, 545.32),
        (2, 3, 67, 1184.25),
        (3, 1, 46, 1599.90),
        (4, 2, 129, 1052.80),
        (5, 3, 70, 1226.97),
        (7, 4, 82, 875.77),
        (7, 5, 49, 430.45);
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_dgvr_sum
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        d.НомерДоговора,
        d.ДатаДоговора,
        SUM(p.Количество) AS Количество,
        SUM(p.Количество * p.Цена) AS СуммаПоставки
    FROM dbo.Договоры AS d
    LEFT JOIN dbo.Поставлено AS p
        ON d.НомерДоговора = p.НомерДоговора
    GROUP BY d.НомерДоговора, d.ДатаДоговора
    ORDER BY d.НомерДоговора;
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_dgvr_sum1
    @dgvrNumber int
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        d.НомерДоговора,
        d.ДатаДоговора,
        SUM(p.Количество) AS Количество,
        SUM(p.Количество * p.Цена) AS СуммаПоставки
    FROM dbo.Договоры AS d
    LEFT JOIN dbo.Поставлено AS p
        ON d.НомерДоговора = p.НомерДоговора
    WHERE d.НомерДоговора > @dgvrNumber
    GROUP BY d.НомерДоговора, d.ДатаДоговора
    ORDER BY d.НомерДоговора;
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_dgvr_agr
    @date1 date,
    @date2 date
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        d.НомерДоговора,
        d.ДатаДоговора,
        SUM(p.Количество) AS Количество,
        SUM(p.Количество * p.Цена) AS СуммаПоставки
    FROM dbo.Договоры AS d
    LEFT JOIN dbo.Поставлено AS p
        ON d.НомерДоговора = p.НомерДоговора
    WHERE d.ДатаДоговора BETWEEN @date1 AND @date2
    GROUP BY d.НомерДоговора, d.ДатаДоговора
    ORDER BY d.НомерДоговора;
END
GO

CREATE OR ALTER PROCEDURE dbo.sumDgvr
    @dgvrNumber int,
    @Kolvo int OUTPUT,
    @summa money OUTPUT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        @Kolvo = ISNULL(SUM(Количество), 0),
        @summa = ISNULL(SUM(Количество * Цена), 0)
    FROM dbo.Поставлено
    WHERE НомерДоговора = @dgvrNumber;
END
GO
