CREATE DATABASE [BicycleShopDb];
GO

USE [BicycleShopDb];
GO

CREATE TABLE [dbo].[Role] (
    [RoleId] INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    [RoleName] NVARCHAR(100) NOT NULL
);

CREATE TABLE [dbo].[User] (
    [UserId] INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    [UserSurname] NVARCHAR(100) NOT NULL,
    [UserName] NVARCHAR(100) NOT NULL,
    [UserPatronymic] NVARCHAR(100) NOT NULL,
    [UserLogin] NVARCHAR(MAX) NOT NULL,
    [UserPassword] NVARCHAR(MAX) NOT NULL,
    [UserRoleId] INT NOT NULL,
    CONSTRAINT [FK_User_Role] FOREIGN KEY ([UserRoleId]) REFERENCES [dbo].[Role]([RoleId]) ON DELETE CASCADE
);

CREATE TABLE [dbo].[Category] (
    [CategoryId] INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    [CategoryName] NVARCHAR(100) NOT NULL
);

CREATE TABLE [dbo].[Supplier] (
    [SupplierId] INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    [SupplierName] NVARCHAR(100) NOT NULL
);

CREATE TABLE [dbo].[Manufacturer] (
    [ManufacturerId] INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    [ManufacturerName] NVARCHAR(100) NOT NULL
);

CREATE TABLE [dbo].[Product] (
    [ProductArticleNumber] NVARCHAR(100) NOT NULL PRIMARY KEY,
    [ProductName] NVARCHAR(MAX) NOT NULL,
    [ProductUnit] NVARCHAR(10) NOT NULL DEFAULT N'шт.',
    [ProductCost] DECIMAL(18, 2) NOT NULL,
    [ProductSupplierId] INT NOT NULL,
    [ProductManufacturerId] INT NOT NULL,
    [ProductCategoryId] INT NOT NULL,
    [ProductDiscountAmount] TINYINT NULL DEFAULT 0,
    [ProductQuantityInStock] INT NOT NULL DEFAULT 0,
    [ProductDescription] NVARCHAR(MAX) NULL,
    [ProductPhoto] NVARCHAR(MAX) NULL,
    CONSTRAINT [FK_Product_Supplier] FOREIGN KEY ([ProductSupplierId]) REFERENCES [dbo].[Supplier]([SupplierId]),
    CONSTRAINT [FK_Product_Manufacturer] FOREIGN KEY ([ProductManufacturerId]) REFERENCES [dbo].[Manufacturer]([ManufacturerId]),
    CONSTRAINT [FK_Product_Category] FOREIGN KEY ([ProductCategoryId]) REFERENCES [dbo].[Category]([CategoryId])
);

CREATE TABLE [dbo].[PickupPoint] (
    [PickupPointId] INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    [PickupPointAddress] NVARCHAR(MAX) NOT NULL
);

CREATE TABLE [dbo].[OrderStatus] (
    [StatusId] INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    [StatusName] NVARCHAR(50) NOT NULL
);

CREATE TABLE [dbo].[Order] (
    [OrderId] INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    [OrderDate] DATETIME NOT NULL,
    [OrderDeliveryDate] DATETIME NOT NULL,
    [OrderPickupPointId] INT NOT NULL,
    [OrderUserId] INT NULL,
    [OrderReceiveCode] INT NOT NULL,
    [OrderStatusId] INT NOT NULL,
    CONSTRAINT [FK_Order_PickupPoint] FOREIGN KEY ([OrderPickupPointId]) REFERENCES [dbo].[PickupPoint]([PickupPointId]),
    CONSTRAINT [FK_Order_User] FOREIGN KEY ([OrderUserId]) REFERENCES [dbo].[User]([UserId]),
    CONSTRAINT [FK_Order_OrderStatus] FOREIGN KEY ([OrderStatusId]) REFERENCES [dbo].[OrderStatus]([StatusId])
);

CREATE TABLE [dbo].[OrderProduct] (
    [OrderId] INT NOT NULL,
    [ProductArticleNumber] NVARCHAR(100) NOT NULL,
    [Quantity] INT NOT NULL DEFAULT 1,
    CONSTRAINT [PK_OrderProduct] PRIMARY KEY ([OrderId], [ProductArticleNumber]),
    CONSTRAINT [FK_OrderProduct_Order] FOREIGN KEY ([OrderId]) REFERENCES [dbo].[Order]([OrderId]) ON DELETE CASCADE,
    CONSTRAINT [FK_OrderProduct_Product] FOREIGN KEY ([ProductArticleNumber]) REFERENCES [dbo].[Product]([ProductArticleNumber])
);
GO

INSERT INTO [dbo].[Role] ([RoleName]) VALUES
(N'Администратор'),
(N'Менеджер'),
(N'Авторизированный клиент');

INSERT INTO [dbo].[User] ([UserSurname], [UserName], [UserPatronymic], [UserLogin], [UserPassword], [UserRoleId]) VALUES
(N'Никифорова', N'Весения', N'Николаевна', N'94d5ous@gmail.com', N'uzWC67', 1),
(N'Сазонов', N'Руслан', N'Германович', N'uth4iz@mail.com', N'2L6KZG', 1),
(N'Одинцов', N'Серафим', N'Артёмович', N'5d4zbu@tutanota.com', N'rwVDh9', 1),
(N'Ситдикова', N'Елена', N'Анатольевна', N'ptec8ym@yahoo.com', N'LdNyos', 2),
(N'Ворсин', N'Петр', N'Евгеньевич', N'1qz4kw@mail.com', N'gynQMT', 2),
(N'Старикова', N'Елена', N'Павловна', N'4np6se@mail.com', N'AtnDjr', 2),
(N'Никифорова', N'Анна', N'Семеновна', N'yzls62@outlook.com', N'JlFRCZ', 3),
(N'Стелина', N'Евгения', N'Петровна', N'1diph5e@tutanota.com', N'8ntwUp', 3),
(N'Михайлюк', N'Анна', N'Вячеславовна', N'tjde7c@yahoo.com', N'YOyhfR', 3),
(N'Степанов', N'Михаил', N'Артёмович', N'wpmrc3do@tutanota.com', N'RSbvHv', 3);

INSERT INTO [dbo].[Category] ([CategoryName]) VALUES
(N'Велосипед взрослый горный'),
(N'Велосипед городской подростковый'),
(N'Велосипед городской взрослый'),
(N'Велосипед детский горный'),
(N'Велосипед детский городской');

INSERT INTO [dbo].[Supplier] ([SupplierName]) VALUES
(N'ВелоСтрана'),
(N'ЯндексМаркет'),
(N'Скилс'),
(N'ПерспективаГрупп'),
(N'kari');

INSERT INTO [dbo].[Manufacturer] ([ManufacturerName]) VALUES
(N'Slash'),
(N'Shimano'),
(N'Skill bike'),
(N'NEXT'),
(N'Aero'),
(N'Fizard'),
(N'kari');

INSERT INTO [dbo].[Product]
([ProductArticleNumber], [ProductName], [ProductUnit], [ProductCost], [ProductSupplierId], [ProductManufacturerId], [ProductCategoryId], [ProductDiscountAmount], [ProductQuantityInStock], [ProductDescription], [ProductPhoto]) VALUES
(N'А112Т4', N'Велосипед взрослый горный Slash Stream 27.5 колеса (2025) 17" Черный', N'шт.', 19775.00, 1, 1, 1, 30, 15, N'Горный велосипед Slash Stream 27.5 (2025)...', N'1.jpg'),
(N'G843H5', N'Велосипед взрослый горный Slash Stream 27.5 колеса (2025) 19" Синий', N'шт.', 19791.00, 1, 1, 1, 30, 9, N'Горный велосипед Slash Stream 27.5 с дисковыми тормозами...', N'2.jpg'),
(N'D325D4', N'Велосипед городской подростковый серый', N'шт.', 9919.00, 2, 2, 2, 5, 12, N'Городской подростковый велосипед...', N'3.jpg'),
(N'S432T5', N'Велосипед Skill Bike 3051, городской, 21 скорость', N'шт.', 16442.00, 3, 3, 3, 15, 15, N'SKILL BIKE модель 3051 - горный велосипед на спицах...', N'4.jpg'),
(N'F325D4', N'Велосипед Skillbike 3052, горный, складной', N'шт.', 17985.00, 3, 3, 1, 18, 50, N'SKILL BIKE модель 3052 - складной велосипед...', N'5.jpg'),
(N'G432G6', N'Велосипед Skill Bike 3053, двухподвесный', N'шт.', 17621.00, 3, 3, 1, 20, 0, N'SKILL BIKE модель 3053 - двухподвесный велосипед...', N'6.jpg'),
(N'H542F5', N'Велосипед MILANO M300, горный, 26"', N'шт.', 13509.00, 4, 4, 1, 4, 5, N'Горный велосипед MILANO M300...', N'7.jpg'),
(N'C346F5', N'Горный велосипед скоростной, колёса 24"', N'шт.', 15212.00, 4, 5, 4, 5, 4, N'Удобное седло из искусственной кожи...', N'8.jpg'),
(N'F256G6', N'26" Велосипед Fizard, 15" алюминий', N'шт.', 15126.00, 4, 6, 4, 25, 3, N'Горный велосипед Fizard — универсальный...', N'9.jpg'),
(N'J532V5', N'Велосипед двухколесный детский 14"', N'шт.', 6417.00, 5, 7, 5, 8, 6, N'Велосипед детский 14 дюймов от Kari...', N'10.jpg');

INSERT INTO [dbo].[PickupPoint] ([PickupPointAddress]) VALUES
(N'420151, г. Лесной, ул. Вишневая, 32'),
(N'125061, г. Лесной, ул. Подгорная, 8'),
(N'630370, г. Лесной, ул. Шоссейная, 24'),
(N'400562, г. Лесной, ул. Зеленая, 32'),
(N'614510, г. Лесной, ул. Маяковского, 47');

INSERT INTO [dbo].[OrderStatus] ([StatusName]) VALUES
(N'Новый'),
(N'Завершен');

INSERT INTO [dbo].[Order] ([OrderDate], [OrderDeliveryDate], [OrderPickupPointId], [OrderUserId], [OrderReceiveCode], [OrderStatusId]) VALUES
('2023-02-27', '2023-04-20', 1, 10, 901, 1),
('2022-09-28', '2023-04-21', 2, 2, 903, 1),
('2023-03-21', '2023-04-22', 2, 10, 905, 1),
('2023-02-20', '2023-04-23', 3, 2, 907, 2),
('2023-03-17', '2023-04-24', 5, 10, 909, 2);

INSERT INTO [dbo].[OrderProduct] ([OrderId], [ProductArticleNumber], [Quantity]) VALUES
(1, N'А112Т4', 2),
(1, N'G843H5', 2),
(2, N'G843H5', 1),
(2, N'А112Т4', 1),
(3, N'D325D4', 10),
(3, N'S432T5', 10);
GO
