/* ============================================================================
   VillageMart E-Commerce & Quick-Commerce Database Schema (SQL Server)
   Upgrades existing MasterDB safely (idempotent) with:
   - Tables: Roles, DeliveryHubs, Shopkeepers, DeliveryPartners, Categories,
             CategorySections, Products, ProductVariants, UserAddresses,
             Wishlists, Coupons, Orders, OrderItems, OrderStatusHistory,
             Payments (Razorpay), Notifications, DeviceTokens
   - Indexes: Filtered & covering nonclustered indexes
   - Functions: fn_CalculateDeliveryFee (>149 Free, else 20 Rs),
                fn_CalculateDiscountPercent, fn_GetAdminOverviewStats,
                fn_GetShopkeeperSummary
   - Stored Procedures with CTEs:
       sp_ManageAuth, sp_manageCategory, sp_manageCategorySection,
       sp_manageProduct, sp_manageShopkeeper, sp_manageUserAddress,
       sp_manageCoupon, sp_manageOrder, sp_managePayment,
       sp_manageNotification, sp_manageAdmin
   ============================================================================ */

IF DB_ID(N'MasterDB') IS NULL
BEGIN
    CREATE DATABASE [MasterDB];
END
GO

USE [MasterDB];
GO

SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO

/* ============================================================================
   1. ROLES & USERS ENHANCEMENTS
   ============================================================================ */
IF OBJECT_ID(N'dbo.tbl_Role', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.tbl_Role (
        Id     INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        Name   NVARCHAR(50) NOT NULL,
        Status BIT NOT NULL CONSTRAINT DF_tbl_Role_Status DEFAULT (1),
        CONSTRAINT UQ_tbl_Role_Name UNIQUE (Name)
    );
END
GO

IF NOT EXISTS (SELECT 1 FROM dbo.tbl_Role WHERE Name = N'Admin')
    INSERT INTO dbo.tbl_Role (Name, Status) VALUES (N'Admin', 1);
IF NOT EXISTS (SELECT 1 FROM dbo.tbl_Role WHERE Name = N'User')
    INSERT INTO dbo.tbl_Role (Name, Status) VALUES (N'User', 1);
IF NOT EXISTS (SELECT 1 FROM dbo.tbl_Role WHERE Name = N'Shopkeeper')
    INSERT INTO dbo.tbl_Role (Name, Status) VALUES (N'Shopkeeper', 1);
IF NOT EXISTS (SELECT 1 FROM dbo.tbl_Role WHERE Name = N'DeliveryPartner')
    INSERT INTO dbo.tbl_Role (Name, Status) VALUES (N'DeliveryPartner', 1);
GO

IF COL_LENGTH(N'dbo.tbl_User', N'PublicId') IS NULL
    ALTER TABLE dbo.tbl_User ADD PublicId UNIQUEIDENTIFIER NOT NULL CONSTRAINT DF_tbl_User_PublicId DEFAULT (NEWID());
IF COL_LENGTH(N'dbo.tbl_User', N'PhoneNumber') IS NULL
    ALTER TABLE dbo.tbl_User ADD PhoneNumber NVARCHAR(20) NULL;
GO

/* ============================================================================
   2. DELIVERY HUBS (Blinkit / Zepto Dark Stores)
   ============================================================================ */
IF OBJECT_ID(N'dbo.tbl_DeliveryHub', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.tbl_DeliveryHub (
        Id         INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        PublicId   UNIQUEIDENTIFIER NOT NULL CONSTRAINT DF_tbl_DeliveryHub_PublicId DEFAULT (NEWID()),
        HubName    NVARCHAR(200) NOT NULL,
        Area       NVARCHAR(200) NOT NULL,
        CityId     INT NULL,
        CityName   NVARCHAR(150) NOT NULL,
        Pincode    NVARCHAR(15) NOT NULL,
        EtaMinutes INT NOT NULL CONSTRAINT DF_tbl_DeliveryHub_Eta DEFAULT (10),
        Status     BIT NOT NULL CONSTRAINT DF_tbl_DeliveryHub_Status DEFAULT (1),
        CreatedAt  DATETIME2 NOT NULL CONSTRAINT DF_tbl_DeliveryHub_CreatedAt DEFAULT (SYSUTCDATETIME()),
        UpdatedAt  DATETIME2 NULL,
        CONSTRAINT FK_tbl_DeliveryHub_City FOREIGN KEY (CityId) REFERENCES dbo.tbl_City(Id)
    );
END
GO

IF NOT EXISTS (SELECT 1 FROM dbo.tbl_DeliveryHub)
BEGIN
    INSERT INTO dbo.tbl_DeliveryHub (HubName, Area, CityName, Pincode, EtaMinutes)
    VALUES
        (N'VillageMart Rapid Pod #01', N'Gomti Nagar, Sector 4', N'Lucknow', N'226010', 9),
        (N'VillageMart Dark Store #04', N'Indiranagar 100ft Road', N'Bangalore', N'560038', 10),
        (N'VillageMart Express Hub #07', N'Connaught Place, Block B', N'New Delhi', N'110001', 11),
        (N'VillageMart Fresh Pod #12', N'Kothrud, Karve Road', N'Pune', N'411038', 10);
END
GO

/* ============================================================================
   3. SHOPKEEPERS / VENDORS & DELIVERY PARTNERS
   ============================================================================ */
IF OBJECT_ID(N'dbo.tbl_Shopkeeper', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.tbl_Shopkeeper (
        Id                 INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        PublicId           UNIQUEIDENTIFIER NOT NULL CONSTRAINT DF_tbl_Shopkeeper_PublicId DEFAULT (NEWID()),
        UserId             INT NOT NULL,
        CompanyName        NVARCHAR(250) NOT NULL,
        ShopName           NVARCHAR(250) NOT NULL,
        Slug               NVARCHAR(260) NULL,
        OwnerName          NVARCHAR(200) NOT NULL,
        Email              NVARCHAR(200) NOT NULL,
        Phone              NVARCHAR(20) NOT NULL,
        GstNumber          NVARCHAR(30) NULL,
        PanNumber          NVARCHAR(20) NULL,
        FssaiLicense       NVARCHAR(30) NULL,
        BankAccountName    NVARCHAR(200) NULL,
        BankAccountNumber  NVARCHAR(40) NULL,
        IfscCode           NVARCHAR(20) NULL,
        LogoUrl            NVARCHAR(MAX) NULL,
        BannerUrl          NVARCHAR(MAX) NULL,
        Address            NVARCHAR(500) NOT NULL,
        CityId             INT NULL,
        StateId            INT NULL,
        CountryId          INT NULL,
        Pincode            NVARCHAR(15) NOT NULL,
        ApprovalStatus     NVARCHAR(30) NOT NULL CONSTRAINT DF_tbl_Shopkeeper_Approval DEFAULT (N'Pending'),
        ApprovedBy         INT NULL,
        ApprovedAt         DATETIME2 NULL,
        RejectionReason    NVARCHAR(500) NULL,
        CommissionPercent  DECIMAL(5,2) NOT NULL CONSTRAINT DF_tbl_Shopkeeper_Commission DEFAULT (10.00),
        Rating             DECIMAL(3,2) NOT NULL CONSTRAINT DF_tbl_Shopkeeper_Rating DEFAULT (4.80),
        DeliveryEtaMinutes INT NOT NULL CONSTRAINT DF_tbl_Shopkeeper_Eta DEFAULT (10),
        Status             BIT NOT NULL CONSTRAINT DF_tbl_Shopkeeper_Status DEFAULT (1),
        CreatedAt          DATETIME2 NOT NULL CONSTRAINT DF_tbl_Shopkeeper_CreatedAt DEFAULT (SYSUTCDATETIME()),
        UpdatedAt          DATETIME2 NULL,
        CONSTRAINT FK_tbl_Shopkeeper_User FOREIGN KEY (UserId) REFERENCES dbo.tbl_User(Id),
        CONSTRAINT FK_tbl_Shopkeeper_City FOREIGN KEY (CityId) REFERENCES dbo.tbl_City(Id),
        CONSTRAINT FK_tbl_Shopkeeper_State FOREIGN KEY (StateId) REFERENCES dbo.tbl_State(Id),
        CONSTRAINT FK_tbl_Shopkeeper_Country FOREIGN KEY (CountryId) REFERENCES dbo.tbl_Country(Id)
    );
END
GO

IF OBJECT_ID(N'dbo.tbl_DeliveryPartner', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.tbl_DeliveryPartner (
        Id             INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        PublicId       UNIQUEIDENTIFIER NOT NULL CONSTRAINT DF_tbl_DeliveryPartner_PublicId DEFAULT (NEWID()),
        UserId         INT NULL,
        FullName       NVARCHAR(200) NOT NULL,
        Phone          NVARCHAR(20) NOT NULL,
        Email          NVARCHAR(200) NULL,
        VehicleType    NVARCHAR(50) NOT NULL CONSTRAINT DF_tbl_DeliveryPartner_VehType DEFAULT (N'Two-Wheeler'),
        VehicleNumber  NVARCHAR(30) NULL,
        CityId         INT NULL,
        HubId          INT NULL,
        IsAvailable    BIT NOT NULL CONSTRAINT DF_tbl_DeliveryPartner_Avail DEFAULT (1),
        IsVerified     BIT NOT NULL CONSTRAINT DF_tbl_DeliveryPartner_Ver DEFAULT (1),
        Rating         DECIMAL(3,2) NOT NULL CONSTRAINT DF_tbl_DeliveryPartner_Rating DEFAULT (4.90),
        Status         BIT NOT NULL CONSTRAINT DF_tbl_DeliveryPartner_Status DEFAULT (1),
        CreatedAt      DATETIME2 NOT NULL CONSTRAINT DF_tbl_DeliveryPartner_CreatedAt DEFAULT (SYSUTCDATETIME()),
        UpdatedAt      DATETIME2 NULL,
        CONSTRAINT FK_tbl_DeliveryPartner_User FOREIGN KEY (UserId) REFERENCES dbo.tbl_User(Id),
        CONSTRAINT FK_tbl_DeliveryPartner_City FOREIGN KEY (CityId) REFERENCES dbo.tbl_City(Id),
        CONSTRAINT FK_tbl_DeliveryPartner_Hub FOREIGN KEY (HubId) REFERENCES dbo.tbl_DeliveryHub(Id)
    );
END
GO

IF NOT EXISTS (SELECT 1 FROM dbo.tbl_DeliveryPartner)
BEGIN
    INSERT INTO dbo.tbl_DeliveryPartner (FullName, Phone, Email, VehicleType, VehicleNumber, HubId, IsAvailable, IsVerified)
    VALUES
        (N'Arjun Verma', N'+91 9811022345', N'arjun.rider@villagemart.in', N'EV Scooter', N'UP32EV1024', 1, 1, 1),
        (N'Rohit Sharma', N'+91 9822055412', N'rohit.rider@villagemart.in', N'Two-Wheeler', N'KA01VM4412', 2, 1, 1),
        (N'Vikram Patel', N'+91 9845088901', N'vikram.rider@villagemart.in', N'EV Scooter', N'DL04VM9011', 3, 1, 1);
END
GO

/* ============================================================================
   4. CATALOG ENHANCEMENTS (Category, CategorySection, Product, Variants)
   ============================================================================ */
IF COL_LENGTH(N'dbo.tbl_Category', N'Slug') IS NULL
    ALTER TABLE dbo.tbl_Category ADD Slug NVARCHAR(220) NULL;
IF COL_LENGTH(N'dbo.tbl_Category', N'Description') IS NULL
    ALTER TABLE dbo.tbl_Category ADD Description NVARCHAR(500) NULL;
IF COL_LENGTH(N'dbo.tbl_Category', N'DisplayOrder') IS NULL
    ALTER TABLE dbo.tbl_Category ADD DisplayOrder INT NOT NULL CONSTRAINT DF_tbl_Category_DisplayOrder DEFAULT (0);
GO

IF COL_LENGTH(N'dbo.tbl_CategorySection', N'Slug') IS NULL
    ALTER TABLE dbo.tbl_CategorySection ADD Slug NVARCHAR(320) NULL;
IF COL_LENGTH(N'dbo.tbl_CategorySection', N'DisplayOrder') IS NULL
    ALTER TABLE dbo.tbl_CategorySection ADD DisplayOrder INT NOT NULL CONSTRAINT DF_tbl_CategorySection_DisplayOrder DEFAULT (0);
GO

IF COL_LENGTH(N'dbo.tbl_Product', N'ShopkeeperId') IS NULL
    ALTER TABLE dbo.tbl_Product ADD ShopkeeperId INT NULL;
IF COL_LENGTH(N'dbo.tbl_Product', N'Slug') IS NULL
    ALTER TABLE dbo.tbl_Product ADD Slug NVARCHAR(320) NULL;
IF COL_LENGTH(N'dbo.tbl_Product', N'Brand') IS NULL
    ALTER TABLE dbo.tbl_Product ADD Brand NVARCHAR(150) NULL;
IF COL_LENGTH(N'dbo.tbl_Product', N'Unit') IS NULL
    ALTER TABLE dbo.tbl_Product ADD Unit NVARCHAR(100) NULL;
IF COL_LENGTH(N'dbo.tbl_Product', N'Price') IS NULL
    ALTER TABLE dbo.tbl_Product ADD Price DECIMAL(10,2) NOT NULL CONSTRAINT DF_tbl_Product_Price DEFAULT (0.00);
IF COL_LENGTH(N'dbo.tbl_Product', N'OldPrice') IS NULL
    ALTER TABLE dbo.tbl_Product ADD OldPrice DECIMAL(10,2) NULL;
IF COL_LENGTH(N'dbo.tbl_Product', N'DiscountPercent') IS NULL
    ALTER TABLE dbo.tbl_Product ADD DiscountPercent INT NULL;
IF COL_LENGTH(N'dbo.tbl_Product', N'StockQuantity') IS NULL
    ALTER TABLE dbo.tbl_Product ADD StockQuantity INT NOT NULL CONSTRAINT DF_tbl_Product_Stock DEFAULT (50);
IF COL_LENGTH(N'dbo.tbl_Product', N'MinOrderQty') IS NULL
    ALTER TABLE dbo.tbl_Product ADD MinOrderQty INT NOT NULL CONSTRAINT DF_tbl_Product_MinQty DEFAULT (1);
IF COL_LENGTH(N'dbo.tbl_Product', N'MaxOrderQty') IS NULL
    ALTER TABLE dbo.tbl_Product ADD MaxOrderQty INT NOT NULL CONSTRAINT DF_tbl_Product_MaxQty DEFAULT (20);
IF COL_LENGTH(N'dbo.tbl_Product', N'EtaMinutes') IS NULL
    ALTER TABLE dbo.tbl_Product ADD EtaMinutes INT NOT NULL CONSTRAINT DF_tbl_Product_Eta DEFAULT (10);
IF COL_LENGTH(N'dbo.tbl_Product', N'IsOrganic') IS NULL
    ALTER TABLE dbo.tbl_Product ADD IsOrganic BIT NOT NULL CONSTRAINT DF_tbl_Product_Organic DEFAULT (0);
IF COL_LENGTH(N'dbo.tbl_Product', N'IsBestSeller') IS NULL
    ALTER TABLE dbo.tbl_Product ADD IsBestSeller BIT NOT NULL CONSTRAINT DF_tbl_Product_BestSeller DEFAULT (0);
IF COL_LENGTH(N'dbo.tbl_Product', N'IsTrending') IS NULL
    ALTER TABLE dbo.tbl_Product ADD IsTrending BIT NOT NULL CONSTRAINT DF_tbl_Product_Trending DEFAULT (0);
IF COL_LENGTH(N'dbo.tbl_Product', N'Rating') IS NULL
    ALTER TABLE dbo.tbl_Product ADD Rating DECIMAL(3,2) NOT NULL CONSTRAINT DF_tbl_Product_Rating DEFAULT (4.70);
IF COL_LENGTH(N'dbo.tbl_Product', N'ReviewCount') IS NULL
    ALTER TABLE dbo.tbl_Product ADD ReviewCount INT NOT NULL CONSTRAINT DF_tbl_Product_ReviewCount DEFAULT (0);
IF COL_LENGTH(N'dbo.tbl_Product', N'HighlightsJson') IS NULL
    ALTER TABLE dbo.tbl_Product ADD HighlightsJson NVARCHAR(MAX) NULL;
GO

IF OBJECT_ID(N'FK_tbl_Product_Shopkeeper', N'F') IS NULL
    ALTER TABLE dbo.tbl_Product ADD CONSTRAINT FK_tbl_Product_Shopkeeper FOREIGN KEY (ShopkeeperId) REFERENCES dbo.tbl_Shopkeeper(Id);
GO

IF OBJECT_ID(N'dbo.tbl_ProductVariant', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.tbl_ProductVariant (
        Id            INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        PublicId      UNIQUEIDENTIFIER NOT NULL CONSTRAINT DF_tbl_ProductVariant_PublicId DEFAULT (NEWID()),
        ProductId     INT NOT NULL,
        VariantLabel  NVARCHAR(100) NOT NULL,
        Sku           NVARCHAR(80) NULL,
        Price         DECIMAL(10,2) NOT NULL,
        OldPrice      DECIMAL(10,2) NULL,
        StockQuantity INT NOT NULL CONSTRAINT DF_tbl_ProductVariant_Stock DEFAULT (50),
        Status        BIT NOT NULL CONSTRAINT DF_tbl_ProductVariant_Status DEFAULT (1),
        CreatedAt     DATETIME2 NOT NULL CONSTRAINT DF_tbl_ProductVariant_CreatedAt DEFAULT (SYSUTCDATETIME()),
        UpdatedAt     DATETIME2 NULL,
        CONSTRAINT FK_tbl_ProductVariant_Product FOREIGN KEY (ProductId) REFERENCES dbo.tbl_Product(Id) ON DELETE CASCADE
    );
END
GO

/* ============================================================================
   5. USER ADDRESSES, WISHLIST, COUPONS, ORDERS, PAYMENTS, NOTIFICATIONS
   ============================================================================ */
IF OBJECT_ID(N'dbo.tbl_UserAddress', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.tbl_UserAddress (
        Id            INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        PublicId      UNIQUEIDENTIFIER NOT NULL CONSTRAINT DF_tbl_UserAddress_PublicId DEFAULT (NEWID()),
        UserId        INT NOT NULL,
        Label         NVARCHAR(50) NOT NULL CONSTRAINT DF_tbl_UserAddress_Label DEFAULT (N'Home'),
        RecipientName NVARCHAR(200) NOT NULL,
        Phone         NVARCHAR(20) NOT NULL,
        Street        NVARCHAR(400) NOT NULL,
        Landmark      NVARCHAR(200) NULL,
        City          NVARCHAR(150) NOT NULL,
        State         NVARCHAR(150) NULL,
        Pincode       NVARCHAR(15) NOT NULL,
        IsDefault     BIT NOT NULL CONSTRAINT DF_tbl_UserAddress_Default DEFAULT (0),
        Status        BIT NOT NULL CONSTRAINT DF_tbl_UserAddress_Status DEFAULT (1),
        CreatedAt     DATETIME2 NOT NULL CONSTRAINT DF_tbl_UserAddress_CreatedAt DEFAULT (SYSUTCDATETIME()),
        UpdatedAt     DATETIME2 NULL,
        CONSTRAINT FK_tbl_UserAddress_User FOREIGN KEY (UserId) REFERENCES dbo.tbl_User(Id)
    );
END
GO

IF OBJECT_ID(N'dbo.tbl_Wishlist', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.tbl_Wishlist (
        Id        INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        UserId    INT NOT NULL,
        ProductId INT NOT NULL,
        CreatedAt DATETIME2 NOT NULL CONSTRAINT DF_tbl_Wishlist_CreatedAt DEFAULT (SYSUTCDATETIME()),
        CONSTRAINT FK_tbl_Wishlist_User FOREIGN KEY (UserId) REFERENCES dbo.tbl_User(Id) ON DELETE CASCADE,
        CONSTRAINT FK_tbl_Wishlist_Product FOREIGN KEY (ProductId) REFERENCES dbo.tbl_Product(Id) ON DELETE CASCADE,
        CONSTRAINT UQ_tbl_Wishlist_User_Product UNIQUE (UserId, ProductId)
    );
END
GO

IF OBJECT_ID(N'dbo.tbl_Coupon', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.tbl_Coupon (
        Id                INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        PublicId          UNIQUEIDENTIFIER NOT NULL CONSTRAINT DF_tbl_Coupon_PublicId DEFAULT (NEWID()),
        ShopkeeperId      INT NULL, -- NULL = Platform-wide coupon by Admin
        Code              NVARCHAR(50) NOT NULL,
        Title             NVARCHAR(200) NOT NULL,
        Description       NVARCHAR(500) NULL,
        DiscountType      NVARCHAR(20) NOT NULL, -- 'Percent' or 'Flat'
        DiscountValue     DECIMAL(10,2) NOT NULL,
        MinOrderAmount    DECIMAL(10,2) NOT NULL CONSTRAINT DF_tbl_Coupon_MinOrder DEFAULT (0.00),
        MaxDiscountAmount DECIMAL(10,2) NULL,
        UsageLimit        INT NULL,
        UsedCount         INT NOT NULL CONSTRAINT DF_tbl_Coupon_UsedCount DEFAULT (0),
        ValidFrom         DATETIME2 NOT NULL CONSTRAINT DF_tbl_Coupon_ValidFrom DEFAULT (SYSUTCDATETIME()),
        ValidTo           DATETIME2 NULL,
        IsActive          BIT NOT NULL CONSTRAINT DF_tbl_Coupon_IsActive DEFAULT (1),
        Status            BIT NOT NULL CONSTRAINT DF_tbl_Coupon_Status DEFAULT (1),
        CreatedAt         DATETIME2 NOT NULL CONSTRAINT DF_tbl_Coupon_CreatedAt DEFAULT (SYSUTCDATETIME()),
        UpdatedAt         DATETIME2 NULL,
        CONSTRAINT FK_tbl_Coupon_Shopkeeper FOREIGN KEY (ShopkeeperId) REFERENCES dbo.tbl_Shopkeeper(Id)
    );
END
GO

IF NOT EXISTS (SELECT 1 FROM dbo.tbl_Coupon)
BEGIN
    INSERT INTO dbo.tbl_Coupon (ShopkeeperId, Code, Title, Description, DiscountType, DiscountValue, MinOrderAmount, MaxDiscountAmount, IsActive)
    VALUES
        (NULL, N'VILLAGE20', N'20% OFF on Fresh Groceries', N'Get 20% off up to Rs 80 on orders above Rs 149.', N'Percent', 20.00, 149.00, 80.00, 1),
        (NULL, N'SAVE30', N'Flat Rs 30 Instant Discount', N'Save Rs 30 on VillageMart baskets above Rs 249.', N'Flat', 30.00, 249.00, NULL, 1),
        (NULL, N'FRESH15', N'15% OFF Certified Organic', N'Valid on fruits, dairy and daily staples above Rs 99.', N'Percent', 15.00, 99.00, 60.00, 1);
END
GO

IF OBJECT_ID(N'dbo.tbl_Order', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.tbl_Order (
        Id                INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        PublicId          UNIQUEIDENTIFIER NOT NULL CONSTRAINT DF_tbl_Order_PublicId DEFAULT (NEWID()),
        OrderNumber       NVARCHAR(40) NOT NULL,
        UserId            INT NOT NULL,
        AddressId         INT NULL,
        HubId             INT NULL,
        DeliveryPartnerId INT NULL,
        ShippingName      NVARCHAR(200) NOT NULL,
        ShippingPhone     NVARCHAR(20) NOT NULL,
        ShippingAddress   NVARCHAR(500) NOT NULL,
        ShippingCity      NVARCHAR(150) NOT NULL,
        ShippingPincode   NVARCHAR(15) NOT NULL,
        DeliverySlot      NVARCHAR(30) NOT NULL CONSTRAINT DF_tbl_Order_Slot DEFAULT (N'Express'),
        EtaMinutes        INT NOT NULL CONSTRAINT DF_tbl_Order_Eta DEFAULT (10),
        Subtotal          DECIMAL(10,2) NOT NULL,
        DiscountAmount    DECIMAL(10,2) NOT NULL CONSTRAINT DF_tbl_Order_Discount DEFAULT (0.00),
        DeliveryFee       DECIMAL(10,2) NOT NULL,
        HandlingFee       DECIMAL(10,2) NOT NULL CONSTRAINT DF_tbl_Order_Handling DEFAULT (0.00),
        TotalAmount       DECIMAL(10,2) NOT NULL,
        CouponCode        NVARCHAR(50) NULL,
        OrderStatus       NVARCHAR(40) NOT NULL CONSTRAINT DF_tbl_Order_OrderStatus DEFAULT (N'Placed'),
        PaymentMethod     NVARCHAR(30) NOT NULL CONSTRAINT DF_tbl_Order_PayMethod DEFAULT (N'Razorpay'),
        PaymentStatus     NVARCHAR(30) NOT NULL CONSTRAINT DF_tbl_Order_PayStatus DEFAULT (N'Pending'),
        Notes             NVARCHAR(500) NULL,
        Status            BIT NOT NULL CONSTRAINT DF_tbl_Order_Status DEFAULT (1),
        CreatedAt         DATETIME2 NOT NULL CONSTRAINT DF_tbl_Order_CreatedAt DEFAULT (SYSUTCDATETIME()),
        UpdatedAt         DATETIME2 NULL,
        DeliveredAt       DATETIME2 NULL,
        CONSTRAINT UQ_tbl_Order_OrderNumber UNIQUE (OrderNumber),
        CONSTRAINT FK_tbl_Order_User FOREIGN KEY (UserId) REFERENCES dbo.tbl_User(Id),
        CONSTRAINT FK_tbl_Order_Address FOREIGN KEY (AddressId) REFERENCES dbo.tbl_UserAddress(Id),
        CONSTRAINT FK_tbl_Order_Hub FOREIGN KEY (HubId) REFERENCES dbo.tbl_DeliveryHub(Id),
        CONSTRAINT FK_tbl_Order_DeliveryPartner FOREIGN KEY (DeliveryPartnerId) REFERENCES dbo.tbl_DeliveryPartner(Id)
    );
END
GO

IF COL_LENGTH(N'dbo.tbl_Order', N'AdminCommissionTotal') IS NULL
    ALTER TABLE dbo.tbl_Order ADD AdminCommissionTotal DECIMAL(10,2) NOT NULL CONSTRAINT DF_tbl_Order_AdminComm DEFAULT (0.00);
IF COL_LENGTH(N'dbo.tbl_Order', N'ShopkeeperNetTotal') IS NULL
    ALTER TABLE dbo.tbl_Order ADD ShopkeeperNetTotal DECIMAL(10,2) NOT NULL CONSTRAINT DF_tbl_Order_ShopNet DEFAULT (0.00);
GO

IF OBJECT_ID(N'dbo.tbl_OrderItem', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.tbl_OrderItem (
        Id                    INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        OrderId               INT NOT NULL,
        ProductId             INT NULL,
        VariantId             INT NULL,
        ShopkeeperId          INT NULL,
        ProductTitle          NVARCHAR(300) NOT NULL,
        VariantLabel          NVARCHAR(100) NULL,
        ProductImage          NVARCHAR(MAX) NULL,
        UnitPrice             DECIMAL(10,2) NOT NULL,
        Quantity              INT NOT NULL,
        LineTotal             DECIMAL(10,2) NOT NULL,
        CommissionPercent     DECIMAL(5,2) NOT NULL CONSTRAINT DF_tbl_OrderItem_CommPct DEFAULT (10.00),
        AdminCommissionAmount DECIMAL(10,2) NOT NULL CONSTRAINT DF_tbl_OrderItem_AdminComm DEFAULT (0.00),
        ShopkeeperNetAmount   DECIMAL(10,2) NOT NULL CONSTRAINT DF_tbl_OrderItem_ShopNet DEFAULT (0.00),
        ItemStatus            NVARCHAR(40) NOT NULL CONSTRAINT DF_tbl_OrderItem_Status DEFAULT (N'Placed'),
        CreatedAt             DATETIME2 NOT NULL CONSTRAINT DF_tbl_OrderItem_CreatedAt DEFAULT (SYSUTCDATETIME()),
        CONSTRAINT FK_tbl_OrderItem_Order FOREIGN KEY (OrderId) REFERENCES dbo.tbl_Order(Id) ON DELETE CASCADE,
        CONSTRAINT FK_tbl_OrderItem_Product FOREIGN KEY (ProductId) REFERENCES dbo.tbl_Product(Id),
        CONSTRAINT FK_tbl_OrderItem_Shopkeeper FOREIGN KEY (ShopkeeperId) REFERENCES dbo.tbl_Shopkeeper(Id)
    );
END
GO

IF COL_LENGTH(N'dbo.tbl_OrderItem', N'CommissionPercent') IS NULL
    ALTER TABLE dbo.tbl_OrderItem ADD CommissionPercent DECIMAL(5,2) NOT NULL CONSTRAINT DF_tbl_OrderItem_CommPct DEFAULT (10.00);
IF COL_LENGTH(N'dbo.tbl_OrderItem', N'AdminCommissionAmount') IS NULL
    ALTER TABLE dbo.tbl_OrderItem ADD AdminCommissionAmount DECIMAL(10,2) NOT NULL CONSTRAINT DF_tbl_OrderItem_AdminComm DEFAULT (0.00);
IF COL_LENGTH(N'dbo.tbl_OrderItem', N'ShopkeeperNetAmount') IS NULL
    ALTER TABLE dbo.tbl_OrderItem ADD ShopkeeperNetAmount DECIMAL(10,2) NOT NULL CONSTRAINT DF_tbl_OrderItem_ShopNet DEFAULT (0.00);
GO

IF OBJECT_ID(N'dbo.tbl_OrderStatusHistory', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.tbl_OrderStatusHistory (
        Id              BIGINT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        OrderId         INT NOT NULL,
        OrderStatus     NVARCHAR(40) NOT NULL,
        Remarks         NVARCHAR(500) NULL,
        UpdatedByUserId INT NULL,
        UpdatedByRole   NVARCHAR(50) NULL,
        CreatedAt       DATETIME2 NOT NULL CONSTRAINT DF_tbl_OrderStatusHistory_CreatedAt DEFAULT (SYSUTCDATETIME()),
        CONSTRAINT FK_tbl_OrderStatusHistory_Order FOREIGN KEY (OrderId) REFERENCES dbo.tbl_Order(Id) ON DELETE CASCADE,
        CONSTRAINT FK_tbl_OrderStatusHistory_User FOREIGN KEY (UpdatedByUserId) REFERENCES dbo.tbl_User(Id)
    );
END
GO

IF OBJECT_ID(N'dbo.tbl_Payment', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.tbl_Payment (
        Id                INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        PublicId          UNIQUEIDENTIFIER NOT NULL CONSTRAINT DF_tbl_Payment_PublicId DEFAULT (NEWID()),
        OrderId           INT NOT NULL,
        UserId            INT NOT NULL,
        Amount            DECIMAL(10,2) NOT NULL,
        Currency          VARCHAR(10) NOT NULL CONSTRAINT DF_tbl_Payment_Currency DEFAULT ('INR'),
        PaymentMethod     NVARCHAR(30) NOT NULL, -- 'Razorpay', 'COD'
        RazorpayOrderId   NVARCHAR(120) NULL,
        RazorpayPaymentId NVARCHAR(120) NULL,
        RazorpaySignature NVARCHAR(300) NULL,
        PaymentStatus     NVARCHAR(30) NOT NULL CONSTRAINT DF_tbl_Payment_Status DEFAULT (N'Created'),
        FailureReason     NVARCHAR(500) NULL,
        PayloadJson       NVARCHAR(MAX) NULL,
        CreatedAt         DATETIME2 NOT NULL CONSTRAINT DF_tbl_Payment_CreatedAt DEFAULT (SYSUTCDATETIME()),
        UpdatedAt         DATETIME2 NULL,
        CONSTRAINT FK_tbl_Payment_Order FOREIGN KEY (OrderId) REFERENCES dbo.tbl_Order(Id),
        CONSTRAINT FK_tbl_Payment_User FOREIGN KEY (UserId) REFERENCES dbo.tbl_User(Id)
    );
END
GO

IF COL_LENGTH(N'dbo.tbl_Notification', N'Channel') IS NULL
    ALTER TABLE dbo.tbl_Notification ADD Channel VARCHAR(20) NOT NULL CONSTRAINT DF_tbl_Notification_Channel DEFAULT ('web');
IF COL_LENGTH(N'dbo.tbl_Notification', N'Category') IS NULL
    ALTER TABLE dbo.tbl_Notification ADD Category VARCHAR(30) NOT NULL CONSTRAINT DF_tbl_Notification_Category DEFAULT ('order');
IF COL_LENGTH(N'dbo.tbl_Notification', N'ActionUrl') IS NULL
    ALTER TABLE dbo.tbl_Notification ADD ActionUrl NVARCHAR(300) NULL;
IF COL_LENGTH(N'dbo.tbl_Notification', N'ReferenceId') IS NULL
    ALTER TABLE dbo.tbl_Notification ADD ReferenceId NVARCHAR(100) NULL;
GO

/* ============================================================================
   6. PERFORMANCE INDEXES
   ============================================================================ */
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'UX_tbl_Shopkeeper_UserId' AND object_id = OBJECT_ID(N'dbo.tbl_Shopkeeper'))
    CREATE UNIQUE NONCLUSTERED INDEX UX_tbl_Shopkeeper_UserId ON dbo.tbl_Shopkeeper(UserId) WHERE Status = 1;
GO
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_tbl_Shopkeeper_ApprovalStatus' AND object_id = OBJECT_ID(N'dbo.tbl_Shopkeeper'))
    CREATE NONCLUSTERED INDEX IX_tbl_Shopkeeper_ApprovalStatus ON dbo.tbl_Shopkeeper(ApprovalStatus, Status) INCLUDE (ShopName, CompanyName, Pincode);
GO
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_tbl_CategorySection_CatId' AND object_id = OBJECT_ID(N'dbo.tbl_CategorySection'))
    CREATE NONCLUSTERED INDEX IX_tbl_CategorySection_CatId ON dbo.tbl_CategorySection(CatId, Status) INCLUDE (PublicId, CatSectionTitle, CatSectionName);
GO
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_tbl_Product_Filter' AND object_id = OBJECT_ID(N'dbo.tbl_Product'))
    CREATE NONCLUSTERED INDEX IX_tbl_Product_Filter ON dbo.tbl_Product(ProductCatSec, ShopkeeperId, Status) INCLUDE (PublicId, ProductTitle, ProductName, Price, OldPrice, IsOrganic, IsBestSeller, IsTrending);
GO
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_tbl_Coupon_Code_Active' AND object_id = OBJECT_ID(N'dbo.tbl_Coupon'))
    CREATE UNIQUE NONCLUSTERED INDEX UX_tbl_Coupon_Code ON dbo.tbl_Coupon(Code) WHERE Status = 1;
GO
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_tbl_Order_UserId_CreatedAt' AND object_id = OBJECT_ID(N'dbo.tbl_Order'))
    CREATE NONCLUSTERED INDEX IX_tbl_Order_UserId_CreatedAt ON dbo.tbl_Order(UserId, Status, CreatedAt DESC) INCLUDE (OrderNumber, OrderStatus, PaymentStatus, TotalAmount);
GO
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_tbl_Order_Status_Partner' AND object_id = OBJECT_ID(N'dbo.tbl_Order'))
    CREATE NONCLUSTERED INDEX IX_tbl_Order_Status_Partner ON dbo.tbl_Order(OrderStatus, DeliveryPartnerId, Status) INCLUDE (OrderNumber, EtaMinutes, CreatedAt);
GO
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_tbl_OrderItem_Shopkeeper' AND object_id = OBJECT_ID(N'dbo.tbl_OrderItem'))
    CREATE NONCLUSTERED INDEX IX_tbl_OrderItem_Shopkeeper ON dbo.tbl_OrderItem(ShopkeeperId, OrderId) INCLUDE (ProductTitle, Quantity, LineTotal, ItemStatus);
GO
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_tbl_Payment_Order_Razorpay' AND object_id = OBJECT_ID(N'dbo.tbl_Payment'))
    CREATE NONCLUSTERED INDEX IX_tbl_Payment_Order_Razorpay ON dbo.tbl_Payment(OrderId, RazorpayOrderId, PaymentStatus);
GO
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_tbl_UserAddress_User' AND object_id = OBJECT_ID(N'dbo.tbl_UserAddress'))
    CREATE NONCLUSTERED INDEX IX_tbl_UserAddress_User ON dbo.tbl_UserAddress(UserId, Status, IsDefault);
GO

/* ============================================================================
   7. SCALAR & TABLE-VALUED FUNCTIONS
   ============================================================================ */

-- Free delivery above Rs 149; otherwise Rs 20 delivery charge applies
CREATE OR ALTER FUNCTION dbo.fn_CalculateDeliveryFee (@Subtotal DECIMAL(10,2))
RETURNS DECIMAL(10,2)
AS
BEGIN
    IF @Subtotal IS NULL OR @Subtotal <= 0
        RETURN 0.00;
    IF @Subtotal > 149.00
        RETURN 0.00;
    RETURN 20.00;
END;
GO

CREATE OR ALTER FUNCTION dbo.fn_CalculateDiscountPercent (@OldPrice DECIMAL(10,2), @Price DECIMAL(10,2))
RETURNS INT
AS
BEGIN
    IF @OldPrice IS NULL OR @OldPrice <= 0 OR @Price >= @OldPrice
        RETURN 0;
    RETURN CAST(ROUND(((@OldPrice - @Price) / @OldPrice) * 100.0, 0) AS INT);
END;
GO

CREATE OR ALTER FUNCTION dbo.fn_GetAdminOverviewStats()
RETURNS TABLE
AS
RETURN
(
    SELECT
        (SELECT COUNT(*) FROM dbo.tbl_User WHERE Status = 1) AS TotalUsers,
        (SELECT COUNT(*) FROM dbo.tbl_Shopkeeper WHERE Status = 1) AS TotalShopkeepers,
        (SELECT COUNT(*) FROM dbo.tbl_Shopkeeper WHERE Status = 1 AND ApprovalStatus = N'Pending') AS PendingShopkeepers,
        (SELECT COUNT(*) FROM dbo.tbl_Product WHERE Status = 1) AS TotalProducts,
        (SELECT COUNT(*) FROM dbo.tbl_Order WHERE Status = 1) AS TotalOrders,
        (SELECT COUNT(*) FROM dbo.tbl_Order WHERE Status = 1 AND OrderStatus NOT IN (N'Delivered', N'Cancelled')) AS ActiveOrders,
        (SELECT ISNULL(SUM(TotalAmount), 0.00) FROM dbo.tbl_Order WHERE Status = 1 AND OrderStatus <> N'Cancelled') AS GrossRevenue,
        (SELECT ISNULL(SUM(AdminCommissionTotal), 0.00) FROM dbo.tbl_Order WHERE Status = 1 AND OrderStatus <> N'Cancelled') AS TotalAdminCommission,
        (SELECT ISNULL(SUM(ShopkeeperNetTotal), 0.00) FROM dbo.tbl_Order WHERE Status = 1 AND OrderStatus <> N'Cancelled') AS TotalShopkeeperEarnings,
        (SELECT COUNT(*) FROM dbo.tbl_DeliveryPartner WHERE Status = 1) AS TotalDeliveryPartners
);
GO

CREATE OR ALTER FUNCTION dbo.fn_GetShopkeeperSummary(@ShopkeeperId INT)
RETURNS TABLE
AS
RETURN
(
    SELECT
        (SELECT COUNT(*) FROM dbo.tbl_Product WHERE ShopkeeperId = @ShopkeeperId AND Status = 1) AS TotalProducts,
        (SELECT COUNT(*) FROM dbo.tbl_Product WHERE ShopkeeperId = @ShopkeeperId AND Status = 1 AND StockQuantity <= 5) AS LowStockProducts,
        (SELECT COUNT(DISTINCT OI.OrderId)
         FROM dbo.tbl_OrderItem OI
         INNER JOIN dbo.tbl_Order O ON O.Id = OI.OrderId
         WHERE OI.ShopkeeperId = @ShopkeeperId AND O.Status = 1) AS TotalOrders,
        (SELECT COUNT(DISTINCT OI.OrderId)
         FROM dbo.tbl_OrderItem OI
         INNER JOIN dbo.tbl_Order O ON O.Id = OI.OrderId
         WHERE OI.ShopkeeperId = @ShopkeeperId AND O.Status = 1 AND O.OrderStatus IN (N'Placed', N'Confirmed', N'Packed')) AS PendingOrders,
        (SELECT ISNULL(SUM(OI.LineTotal), 0.00)
         FROM dbo.tbl_OrderItem OI
         INNER JOIN dbo.tbl_Order O ON O.Id = OI.OrderId
         WHERE OI.ShopkeeperId = @ShopkeeperId AND O.Status = 1 AND O.OrderStatus <> N'Cancelled') AS GrossSales,
        (SELECT ISNULL(SUM(OI.AdminCommissionAmount), 0.00)
         FROM dbo.tbl_OrderItem OI
         INNER JOIN dbo.tbl_Order O ON O.Id = OI.OrderId
         WHERE OI.ShopkeeperId = @ShopkeeperId AND O.Status = 1 AND O.OrderStatus <> N'Cancelled') AS AdminCommissionDeducted,
        (SELECT ISNULL(SUM(OI.ShopkeeperNetAmount), 0.00)
         FROM dbo.tbl_OrderItem OI
         INNER JOIN dbo.tbl_Order O ON O.Id = OI.OrderId
         WHERE OI.ShopkeeperId = @ShopkeeperId AND O.Status = 1 AND O.OrderStatus <> N'Cancelled') AS TotalRevenue,
        (SELECT COUNT(*) FROM dbo.tbl_Coupon WHERE ShopkeeperId = @ShopkeeperId AND Status = 1 AND IsActive = 1) AS ActiveCoupons
);
GO

/* ============================================================================
   8. STORED PROCEDURES WITH CTEs
   ============================================================================ */

/* ----------------------------------------------------------------------------
   8.1 sp_ManageAuth (Enhanced with Role support + Device Tokens + Profile)
   ---------------------------------------------------------------------------- */
CREATE OR ALTER PROCEDURE dbo.sp_ManageAuth
(
    @Action       VARCHAR(50),
    @Id           INT = NULL,
    @FullName     NVARCHAR(200) = NULL,
    @Email        NVARCHAR(200) = NULL,
    @PasswordHash NVARCHAR(500) = NULL,
    @UserProfile  NVARCHAR(300) = NULL,
    @PhoneNumber  NVARCHAR(20) = NULL,
    @RoleName     NVARCHAR(50) = NULL,
    @TokenHash    VARCHAR(64) = NULL,
    @NewTokenHash VARCHAR(64) = NULL,
    @DeviceToken  NVARCHAR(1000) = NULL,
    @Platform     VARCHAR(20) = 'Web',
    @ExpiresAt    DATETIME = NULL,
    @CreatedByIp  VARCHAR(50) = NULL
)
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    BEGIN TRY
        IF @Action = 'registerUser'
        BEGIN
            SET @Email = LTRIM(RTRIM(@Email));

            IF @FullName IS NULL OR LTRIM(RTRIM(@FullName)) = ''
            BEGIN
                SELECT CAST(0 AS BIT) AS Success, N'Full name is required.' AS Message, CAST(NULL AS INT) AS Id;
                RETURN;
            END;

            IF @Email IS NULL OR @Email = ''
            BEGIN
                SELECT CAST(0 AS BIT) AS Success, N'Email is required.' AS Message, CAST(NULL AS INT) AS Id;
                RETURN;
            END;

            IF @PasswordHash IS NULL OR @PasswordHash = ''
            BEGIN
                SELECT CAST(0 AS BIT) AS Success, N'Password is required.' AS Message, CAST(NULL AS INT) AS Id;
                RETURN;
            END;

            IF EXISTS (SELECT 1 FROM dbo.tbl_User WHERE Email = @Email)
            BEGIN
                SELECT CAST(0 AS BIT) AS Success, N'An account with this email already exists.' AS Message, CAST(NULL AS INT) AS Id;
                RETURN;
            END;

            DECLARE @TargetRole NVARCHAR(50) = CASE
                WHEN @RoleName IN (N'Shopkeeper', N'DeliveryPartner', N'User') THEN @RoleName
                ELSE N'User'
            END;

            DECLARE @DefaultRoleId INT;
            SELECT @DefaultRoleId = Id FROM dbo.tbl_Role WHERE Name = @TargetRole AND Status = 1;

            IF @DefaultRoleId IS NULL
            BEGIN
                SELECT CAST(0 AS BIT) AS Success, N'Requested role is not configured.' AS Message, CAST(NULL AS INT) AS Id;
                RETURN;
            END;

            BEGIN TRANSACTION;

            INSERT INTO dbo.tbl_User (FullName, Email, PasswordHash, RoleId, UserProfile, PhoneNumber)
            VALUES (LTRIM(RTRIM(@FullName)), @Email, @PasswordHash, @DefaultRoleId, @UserProfile, @PhoneNumber);

            DECLARE @NewUserId INT = CAST(SCOPE_IDENTITY() AS INT);

            IF @DeviceToken IS NOT NULL AND LTRIM(RTRIM(@DeviceToken)) <> ''
            BEGIN
                INSERT INTO dbo.tbl_UserDeviceToken (UserId, FcmToken, Platform, IsActive)
                VALUES (@NewUserId, LTRIM(RTRIM(@DeviceToken)), ISNULL(NULLIF(@Platform, ''), 'Web'), 1);
            END

            COMMIT TRANSACTION;

            SELECT CAST(1 AS BIT) AS Success, N'Registration successful.' AS Message, @NewUserId AS Id;
            RETURN;
        END;

        IF @Action = 'getUserByEmail'
        BEGIN
            SELECT
                u.Id, u.PublicId, u.FullName, u.Email, u.PhoneNumber, u.UserProfile,
                u.PasswordHash, u.RoleId, r.Name AS RoleName,
                u.FailedLoginCount, u.LockoutEnd, u.Status,
                s.Id AS ShopkeeperId, s.PublicId AS ShopkeeperPublicId, s.ApprovalStatus AS ShopkeeperApprovalStatus
            FROM dbo.tbl_User u
            INNER JOIN dbo.tbl_Role r ON r.Id = u.RoleId
            LEFT JOIN dbo.tbl_Shopkeeper s ON s.UserId = u.Id AND s.Status = 1
            WHERE u.Email = LTRIM(RTRIM(@Email)) AND u.Status = 1;
            RETURN;
        END;

        IF @Action = 'getUserById'
        BEGIN
            SELECT
                u.Id, u.PublicId, u.FullName, u.Email, u.PhoneNumber, u.UserProfile,
                u.PasswordHash, u.RoleId, r.Name AS RoleName,
                u.FailedLoginCount, u.LockoutEnd, u.Status,
                s.Id AS ShopkeeperId, s.PublicId AS ShopkeeperPublicId, s.ApprovalStatus AS ShopkeeperApprovalStatus
            FROM dbo.tbl_User u
            INNER JOIN dbo.tbl_Role r ON r.Id = u.RoleId
            LEFT JOIN dbo.tbl_Shopkeeper s ON s.UserId = u.Id AND s.Status = 1
            WHERE u.Id = @Id AND u.Status = 1;
            RETURN;
        END;

        IF @Action = 'updateProfile'
        BEGIN
            UPDATE dbo.tbl_User
            SET FullName    = COALESCE(NULLIF(LTRIM(RTRIM(@FullName)), ''), FullName),
                PhoneNumber = COALESCE(NULLIF(LTRIM(RTRIM(@PhoneNumber)), ''), PhoneNumber),
                UserProfile = COALESCE(NULLIF(LTRIM(RTRIM(@UserProfile)), ''), UserProfile),
                UpdatedAt   = GETUTCDATE()
            WHERE Id = @Id AND Status = 1;

            SELECT CAST(1 AS BIT) AS Success, N'Profile updated successfully.' AS Message, @Id AS Id;
            RETURN;
        END;

        IF @Action = 'recordLoginFailure'
        BEGIN
            DECLARE @CurFails INT, @CurLockEnd DATETIME;
            SELECT @CurFails = FailedLoginCount, @CurLockEnd = LockoutEnd FROM dbo.tbl_User WHERE Id = @Id AND Status = 1;
            IF @CurFails IS NULL
            BEGIN
                SELECT CAST(0 AS BIT) AS Success, N'User not found.' AS Message, CAST(NULL AS INT) AS Id;
                RETURN;
            END;
            IF @CurLockEnd IS NOT NULL AND @CurLockEnd <= GETUTCDATE() SET @CurFails = 0;
            SET @CurFails = @CurFails + 1;
            UPDATE dbo.tbl_User
            SET FailedLoginCount = @CurFails,
                LockoutEnd = CASE WHEN @CurFails >= 5 THEN DATEADD(MINUTE, 15, GETUTCDATE()) ELSE NULL END,
                UpdatedAt = GETUTCDATE()
            WHERE Id = @Id;
            SELECT CAST(1 AS BIT) AS Success, N'Login failure recorded.' AS Message, @Id AS Id;
            RETURN;
        END;

        IF @Action = 'recordLoginSuccess'
        BEGIN
            UPDATE dbo.tbl_User
            SET FailedLoginCount = 0, LockoutEnd = NULL, LastLoginAt = GETUTCDATE(), UpdatedAt = GETUTCDATE()
            WHERE Id = @Id AND Status = 1;
            SELECT CAST(1 AS BIT) AS Success, N'Login recorded.' AS Message, @Id AS Id;
            RETURN;
        END;

        IF @Action = 'saveRefreshToken'
        BEGIN
            DELETE FROM dbo.tbl_RefreshToken WHERE UserId = @Id AND ExpiresAt < DATEADD(DAY, -7, GETUTCDATE());
            INSERT INTO dbo.tbl_RefreshToken (UserId, TokenHash, ExpiresAt, CreatedByIp)
            VALUES (@Id, @TokenHash, @ExpiresAt, @CreatedByIp);
            SELECT CAST(1 AS BIT) AS Success, N'Token saved.' AS Message, CAST(SCOPE_IDENTITY() AS INT) AS Id;
            RETURN;
        END;

        IF @Action = 'getRefreshToken'
        BEGIN
            SELECT t.Id, t.UserId, t.TokenHash, t.ExpiresAt, t.RevokedAt, t.ReplacedByTokenHash,
                   u.FullName, u.Email, r.Name AS RoleName
            FROM dbo.tbl_RefreshToken t
            INNER JOIN dbo.tbl_User u ON u.Id = t.UserId AND u.Status = 1
            INNER JOIN dbo.tbl_Role r ON r.Id = u.RoleId
            WHERE t.TokenHash = @TokenHash;
            RETURN;
        END;

        IF @Action = 'revokeRefreshToken'
        BEGIN
            UPDATE dbo.tbl_RefreshToken
            SET RevokedAt = GETUTCDATE(), ReplacedByTokenHash = @NewTokenHash
            WHERE TokenHash = @TokenHash AND RevokedAt IS NULL;
            SELECT CAST(CASE WHEN @@ROWCOUNT > 0 THEN 1 ELSE 0 END AS BIT) AS Success,
                   CASE WHEN @@ROWCOUNT > 0 THEN N'Token revoked.' ELSE N'Token not found.' END AS Message,
                   CAST(NULL AS INT) AS Id;
            RETURN;
        END;

        IF @Action = 'revokeAllUserTokens'
        BEGIN
            UPDATE dbo.tbl_RefreshToken SET RevokedAt = GETUTCDATE() WHERE UserId = @Id AND RevokedAt IS NULL;
            SELECT CAST(1 AS BIT) AS Success, N'All sessions signed out.' AS Message, @Id AS Id;
            RETURN;
        END;

        IF @Action = 'createPasswordReset'
        BEGIN
            DECLARE @ResetForUserId INT;
            SELECT @ResetForUserId = Id FROM dbo.tbl_User WHERE Email = LTRIM(RTRIM(@Email)) AND Status = 1;
            IF @ResetForUserId IS NULL
            BEGIN
                SELECT CAST(0 AS BIT) AS Success, N'User not found.' AS Message, CAST(NULL AS INT) AS Id;
                RETURN;
            END;
            UPDATE dbo.tbl_PasswordReset SET UsedAt = GETUTCDATE() WHERE UserId = @ResetForUserId AND UsedAt IS NULL;
            INSERT INTO dbo.tbl_PasswordReset (UserId, TokenHash, ExpiresAt) VALUES (@ResetForUserId, @TokenHash, @ExpiresAt);
            SELECT CAST(1 AS BIT) AS Success, N'Reset request created.' AS Message, @ResetForUserId AS Id;
            RETURN;
        END;

        IF @Action = 'resetPassword'
        BEGIN
            DECLARE @ResetRowId INT, @ResetUserId INT;
            SELECT TOP 1 @ResetRowId = Id, @ResetUserId = UserId
            FROM dbo.tbl_PasswordReset
            WHERE TokenHash = @TokenHash AND UsedAt IS NULL AND ExpiresAt > GETUTCDATE();

            IF @ResetRowId IS NULL
            BEGIN
                SELECT CAST(0 AS BIT) AS Success, N'Reset link is invalid or has expired.' AS Message, CAST(NULL AS INT) AS Id;
                RETURN;
            END;

            BEGIN TRANSACTION;
            UPDATE dbo.tbl_User SET PasswordHash = @PasswordHash, FailedLoginCount = 0, LockoutEnd = NULL, UpdatedAt = GETUTCDATE() WHERE Id = @ResetUserId;
            UPDATE dbo.tbl_PasswordReset SET UsedAt = GETUTCDATE() WHERE Id = @ResetRowId;
            UPDATE dbo.tbl_RefreshToken SET RevokedAt = GETUTCDATE() WHERE UserId = @ResetUserId AND RevokedAt IS NULL;
            COMMIT TRANSACTION;
            SELECT CAST(1 AS BIT) AS Success, N'Password reset successfully.' AS Message, @ResetUserId AS Id;
            RETURN;
        END;

        IF @Action = 'updatePassword'
        BEGIN
            BEGIN TRANSACTION;
            UPDATE dbo.tbl_User SET PasswordHash = @PasswordHash, UpdatedAt = GETUTCDATE() WHERE Id = @Id AND Status = 1;
            UPDATE dbo.tbl_RefreshToken SET RevokedAt = GETUTCDATE() WHERE UserId = @Id AND RevokedAt IS NULL;
            COMMIT TRANSACTION;
            SELECT CAST(1 AS BIT) AS Success, N'Password updated successfully.' AS Message, @Id AS Id;
            RETURN;
        END;

        IF @Action = 'saveDeviceToken'
        BEGIN
            IF EXISTS (SELECT 1 FROM dbo.tbl_UserDeviceToken WHERE UserId = @Id AND FcmToken = @DeviceToken)
            BEGIN
                UPDATE dbo.tbl_UserDeviceToken
                SET IsActive = 1, Platform = ISNULL(NULLIF(@Platform, ''), Platform), UpdatedAt = SYSUTCDATETIME(), LastUsedAt = SYSUTCDATETIME()
                WHERE UserId = @Id AND FcmToken = @DeviceToken;
            END
            ELSE
            BEGIN
                INSERT INTO dbo.tbl_UserDeviceToken (UserId, FcmToken, Platform, IsActive)
                VALUES (@Id, @DeviceToken, ISNULL(NULLIF(@Platform, ''), 'Web'), 1);
            END
            SELECT CAST(1 AS BIT) AS Success, N'Device token saved.' AS Message, @Id AS Id;
            RETURN;
        END;

        IF @Action = 'getDeviceTokens'
        BEGIN
            SELECT Id, UserId, FcmToken, Platform, IsActive, CreatedAt, UpdatedAt, LastUsedAt
            FROM dbo.tbl_UserDeviceToken
            WHERE UserId = @Id AND IsActive = 1;
            RETURN;
        END;

        IF @Action = 'deactivateDeviceToken'
        BEGIN
            UPDATE dbo.tbl_UserDeviceToken SET IsActive = 0, UpdatedAt = SYSUTCDATETIME() WHERE FcmToken = @DeviceToken;
            SELECT CAST(1 AS BIT) AS Success, N'Device token deactivated.' AS Message, CAST(NULL AS INT) AS Id;
            RETURN;
        END;

        SELECT CAST(0 AS BIT) AS Success, N'Invalid auth action.' AS Message, CAST(NULL AS INT) AS Id;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END;
GO

/* ----------------------------------------------------------------------------
   8.2 sp_manageCategory (Updated with CTE + Slug + DisplayOrder)
   ---------------------------------------------------------------------------- */
CREATE OR ALTER PROCEDURE dbo.sp_manageCategory
(
    @Action        NVARCHAR(50),
    @Id            INT = NULL,
    @PublicId      NVARCHAR(200) = NULL,
    @CategoryName  NVARCHAR(200) = NULL,
    @CategoryImage NVARCHAR(MAX) = NULL,
    @Slug          NVARCHAR(220) = NULL,
    @Description   NVARCHAR(500) = NULL,
    @DisplayOrder  INT = 0,
    @PageNumber    INT = 1,
    @PageSize      INT = 10,
    @SortOrder     NVARCHAR(4) = 'DESC',
    @SortBy        NVARCHAR(50) = 'CreatedAt',
    @Search        NVARCHAR(200) = NULL
)
AS
BEGIN
    SET NOCOUNT ON;
    SET @Action       = UPPER(LTRIM(RTRIM(ISNULL(@Action, ''))));
    SET @CategoryName = NULLIF(LTRIM(RTRIM(@CategoryName)), '');
    SET @PublicId     = NULLIF(LTRIM(RTRIM(@PublicId)), '');

    IF @Action = 'INSERT'
    BEGIN
        IF @CategoryName IS NULL
        BEGIN
            SELECT (SELECT CAST(0 AS BIT) AS success, 400 AS statusCode, N'CategoryName is required' AS message,
                           CAST(NULL AS NVARCHAR(MAX)) AS data, JSON_QUERY('["CategoryName is required"]') AS errors
                    FOR JSON PATH, WITHOUT_ARRAY_WRAPPER, INCLUDE_NULL_VALUES) AS [Value];
            RETURN;
        END

        DECLARE @NewPublicId UNIQUEIDENTIFIER = NEWID();
        DECLARE @ComputedSlug NVARCHAR(220) = COALESCE(NULLIF(LTRIM(RTRIM(@Slug)), ''), LOWER(REPLACE(REPLACE(@CategoryName, ' ', '-'), '&', 'and')));

        INSERT INTO dbo.tbl_Category (PublicId, CategoryName, CategoryImage, Slug, Description, DisplayOrder)
        VALUES (@NewPublicId, @CategoryName, @CategoryImage, @ComputedSlug, @Description, ISNULL(@DisplayOrder, 0));

        DECLARE @NewCatId INT = CAST(SCOPE_IDENTITY() AS INT);

        SELECT (SELECT CAST(1 AS BIT) AS success, 200 AS statusCode, N'Category Created Successfully' AS message,
                       JSON_QUERY((SELECT @NewCatId AS id, @NewPublicId AS publicId FOR JSON PATH, WITHOUT_ARRAY_WRAPPER)) AS data,
                       CAST(NULL AS NVARCHAR(MAX)) AS errors
                FOR JSON PATH, WITHOUT_ARRAY_WRAPPER, INCLUDE_NULL_VALUES) AS [Value];
    END
    ELSE IF @Action = 'UPDATE'
    BEGIN
        IF @PublicId IS NULL OR TRY_CONVERT(UNIQUEIDENTIFIER, @PublicId) IS NULL
        BEGIN
            SELECT (SELECT CAST(0 AS BIT) AS success, 400 AS statusCode, N'Valid CategoryId is required for Update Operation' AS message,
                           CAST(NULL AS NVARCHAR(MAX)) AS data, JSON_QUERY('["Valid CategoryId is required"]') AS errors
                    FOR JSON PATH, WITHOUT_ARRAY_WRAPPER, INCLUDE_NULL_VALUES) AS [Value];
            RETURN;
        END

        IF NOT EXISTS (SELECT 1 FROM dbo.tbl_Category WHERE PublicId = TRY_CONVERT(UNIQUEIDENTIFIER, @PublicId) AND Status = 1)
        BEGIN
            SELECT (SELECT CAST(0 AS BIT) AS success, 404 AS statusCode, N'Record not found related to given Id' AS message,
                           CAST(NULL AS NVARCHAR(MAX)) AS data, JSON_QUERY('["Record not found"]') AS errors
                    FOR JSON PATH, WITHOUT_ARRAY_WRAPPER, INCLUDE_NULL_VALUES) AS [Value];
            RETURN;
        END

        UPDATE dbo.tbl_Category
        SET CategoryName  = ISNULL(@CategoryName, CategoryName),
            CategoryImage = ISNULL(@CategoryImage, CategoryImage),
            Slug          = ISNULL(NULLIF(LTRIM(RTRIM(@Slug)), ''), Slug),
            Description   = ISNULL(@Description, Description),
            DisplayOrder  = ISNULL(@DisplayOrder, DisplayOrder),
            UpdatedAt     = GETDATE()
        WHERE PublicId = TRY_CONVERT(UNIQUEIDENTIFIER, @PublicId) AND Status = 1;

        DECLARE @UpdatedId INT = (SELECT Id FROM dbo.tbl_Category WHERE PublicId = TRY_CONVERT(UNIQUEIDENTIFIER, @PublicId));

        SELECT (SELECT CAST(1 AS BIT) AS success, 200 AS statusCode, N'Category Updated Successfully' AS message,
                       JSON_QUERY((SELECT @UpdatedId AS id, @PublicId AS publicId FOR JSON PATH, WITHOUT_ARRAY_WRAPPER)) AS data,
                       CAST(NULL AS NVARCHAR(MAX)) AS errors
                FOR JSON PATH, WITHOUT_ARRAY_WRAPPER, INCLUDE_NULL_VALUES) AS [Value];
    END
    ELSE IF @Action = 'GETALL'
    BEGIN
        SET @PageNumber = CASE WHEN @PageNumber IS NULL OR @PageNumber < 1 THEN 1 ELSE @PageNumber END;
        SET @PageSize   = CASE WHEN @PageSize IS NULL OR @PageSize < 1 THEN 10 WHEN @PageSize > 100 THEN 100 ELSE @PageSize END;
        SET @Search     = NULLIF(LTRIM(RTRIM(@Search)), '');
        SET @SortOrder  = CASE WHEN UPPER(ISNULL(@SortOrder, 'DESC')) = 'ASC' THEN 'ASC' ELSE 'DESC' END;
        DECLARE @Offset INT = (@PageNumber - 1) * @PageSize;

        ;WITH FilteredCategories AS
        (
            SELECT
                c.Id AS NumericId,
                c.PublicId AS Id,
                c.CategoryName,
                c.CategoryImage,
                c.Slug,
                c.Description,
                c.DisplayOrder,
                c.Status,
                c.CreatedAt,
                c.UpdatedAt,
                (SELECT COUNT(*) FROM dbo.tbl_CategorySection cs WHERE cs.CatId = c.Id AND cs.Status = 1) AS SectionCount
            FROM dbo.tbl_Category c
            WHERE c.Status = 1
              AND (@Search IS NULL OR c.CategoryName LIKE '%' + @Search + '%')
        ),
        Counted AS
        (
            SELECT *, COUNT(*) OVER() AS TotalRecords FROM FilteredCategories
        )
        SELECT * FROM Counted
        ORDER BY
            CASE WHEN @SortBy = 'CategoryName' AND @SortOrder = 'ASC'  THEN CategoryName END ASC,
            CASE WHEN @SortBy = 'CategoryName' AND @SortOrder = 'DESC' THEN CategoryName END DESC,
            CASE WHEN @SortBy = 'DisplayOrder' AND @SortOrder = 'ASC'  THEN DisplayOrder END ASC,
            CASE WHEN @SortBy = 'CreatedAt'    AND @SortOrder = 'ASC'  THEN CreatedAt    END ASC,
            CASE WHEN @SortBy = 'CreatedAt'    AND @SortOrder = 'DESC' THEN CreatedAt    END DESC,
            NumericId DESC
        OFFSET @Offset ROWS FETCH NEXT @PageSize ROWS ONLY;
    END
    ELSE IF @Action = 'GETBYID'
    BEGIN
        SELECT
            c.Id AS NumericId, c.PublicId AS Id, c.CategoryName, c.CategoryImage, c.Slug,
            c.Description, c.DisplayOrder, c.Status, c.CreatedAt, c.UpdatedAt,
            1 AS TotalRecords
        FROM dbo.tbl_Category c
        WHERE c.PublicId = TRY_CONVERT(UNIQUEIDENTIFIER, @PublicId) AND c.Status = 1;
    END
    ELSE IF @Action = 'DELETE'
    BEGIN
        IF @PublicId IS NULL OR TRY_CONVERT(UNIQUEIDENTIFIER, @PublicId) IS NULL
        BEGIN
            SELECT (SELECT CAST(0 AS BIT) AS success, 400 AS statusCode, N'Valid CategoryId is required for Delete Operation' AS message,
                           CAST(NULL AS NVARCHAR(MAX)) AS data, JSON_QUERY('["Valid CategoryId is required"]') AS errors
                    FOR JSON PATH, WITHOUT_ARRAY_WRAPPER, INCLUDE_NULL_VALUES) AS [Value];
            RETURN;
        END

        IF NOT EXISTS (SELECT 1 FROM dbo.tbl_Category WHERE PublicId = TRY_CONVERT(UNIQUEIDENTIFIER, @PublicId) AND Status = 1)
        BEGIN
            SELECT (SELECT CAST(0 AS BIT) AS success, 404 AS statusCode, N'Category not found' AS message,
                           CAST(NULL AS NVARCHAR(MAX)) AS data, JSON_QUERY('["Category not found"]') AS errors
                    FOR JSON PATH, WITHOUT_ARRAY_WRAPPER, INCLUDE_NULL_VALUES) AS [Value];
            RETURN;
        END

        UPDATE dbo.tbl_Category SET Status = 0, UpdatedAt = GETDATE()
        WHERE PublicId = TRY_CONVERT(UNIQUEIDENTIFIER, @PublicId) AND Status = 1;

        SELECT (SELECT CAST(1 AS BIT) AS success, 200 AS statusCode, N'Category Deleted Successfully' AS message,
                       CAST(NULL AS NVARCHAR(MAX)) AS data, CAST(NULL AS NVARCHAR(MAX)) AS errors
                FOR JSON PATH, WITHOUT_ARRAY_WRAPPER, INCLUDE_NULL_VALUES) AS [Value];
    END
END;
GO

/* ----------------------------------------------------------------------------
   8.3 sp_manageCategorySection (Updated with CTE + CatId Filter)
   ---------------------------------------------------------------------------- */
CREATE OR ALTER PROCEDURE dbo.sp_manageCategorySection
(
    @Action          NVARCHAR(50),
    @Id              INT = NULL,
    @PublicId        NVARCHAR(200) = NULL,
    @CatSectionTitle NVARCHAR(300) = NULL,
    @CatSectionName  NVARCHAR(300) = NULL,
    @CatId           INT = NULL,
    @CategoryPublicId UNIQUEIDENTIFIER = NULL,
    @CatSectionImage NVARCHAR(MAX) = NULL,
    @Slug            NVARCHAR(320) = NULL,
    @DisplayOrder    INT = 0,
    @PageNumber      INT = 1,
    @PageSize        INT = 10,
    @SortOrder       NVARCHAR(4) = 'DESC',
    @SortBy          NVARCHAR(50) = 'CreatedAt',
    @Search          NVARCHAR(200) = NULL
)
AS
BEGIN
    SET NOCOUNT ON;
    SET @Action = UPPER(LTRIM(RTRIM(ISNULL(@Action, ''))));

    IF @CatId IS NULL AND @CategoryPublicId IS NOT NULL
        SELECT @CatId = Id FROM dbo.tbl_Category WHERE PublicId = @CategoryPublicId AND Status = 1;

    IF @Action = 'INSERT'
    BEGIN
        IF NULLIF(LTRIM(RTRIM(@CatSectionTitle)), '') IS NULL
        BEGIN
            SELECT CAST(0 AS BIT) AS Success, N'Category Section Title is required.' AS Message, CAST(NULL AS INT) AS Id, CAST(NULL AS UNIQUEIDENTIFIER) AS PublicId;
            RETURN;
        END

        IF @CatId IS NULL OR NOT EXISTS (SELECT 1 FROM dbo.tbl_Category WHERE Id = @CatId AND Status = 1)
        BEGIN
            SELECT CAST(0 AS BIT) AS Success, N'Valid CategoryId is required.' AS Message, CAST(NULL AS INT) AS Id, CAST(NULL AS UNIQUEIDENTIFIER) AS PublicId;
            RETURN;
        END

        DECLARE @NewPubId UNIQUEIDENTIFIER = NEWID();
        DECLARE @SecSlug NVARCHAR(320) = COALESCE(NULLIF(LTRIM(RTRIM(@Slug)), ''), LOWER(REPLACE(@CatSectionTitle, ' ', '-')));

        INSERT INTO dbo.tbl_CategorySection (PublicId, CatSectionTitle, CatSectionName, CatId, CatSectionImage, Slug, DisplayOrder)
        VALUES (@NewPubId, LTRIM(RTRIM(@CatSectionTitle)), NULLIF(LTRIM(RTRIM(@CatSectionName)), ''), @CatId, @CatSectionImage, @SecSlug, ISNULL(@DisplayOrder, 0));

        SELECT CAST(1 AS BIT) AS Success, N'Category Section Created Successfully.' AS Message, CAST(SCOPE_IDENTITY() AS INT) AS Id, @NewPubId AS PublicId;
        RETURN;
    END

    IF @Action = 'UPDATE'
    BEGIN
        IF NOT EXISTS (SELECT 1 FROM dbo.tbl_CategorySection WHERE PublicId = TRY_CONVERT(UNIQUEIDENTIFIER, @PublicId) AND Status = 1)
        BEGIN
            SELECT CAST(0 AS BIT) AS Success, N'Category Section not found.' AS Message, CAST(NULL AS INT) AS Id, CAST(NULL AS UNIQUEIDENTIFIER) AS PublicId;
            RETURN;
        END

        UPDATE dbo.tbl_CategorySection
        SET CatSectionTitle = ISNULL(NULLIF(LTRIM(RTRIM(@CatSectionTitle)), ''), CatSectionTitle),
            CatSectionName  = ISNULL(NULLIF(LTRIM(RTRIM(@CatSectionName)), ''), CatSectionName),
            CatId           = ISNULL(@CatId, CatId),
            CatSectionImage = ISNULL(@CatSectionImage, CatSectionImage),
            Slug            = ISNULL(NULLIF(LTRIM(RTRIM(@Slug)), ''), Slug),
            DisplayOrder    = ISNULL(@DisplayOrder, DisplayOrder),
            UpdatedAt       = GETDATE()
        WHERE PublicId = TRY_CONVERT(UNIQUEIDENTIFIER, @PublicId) AND Status = 1;

        SELECT CAST(1 AS BIT) AS Success, N'Category Section Updated Successfully.' AS Message, Id, PublicId
        FROM dbo.tbl_CategorySection WHERE PublicId = TRY_CONVERT(UNIQUEIDENTIFIER, @PublicId);
        RETURN;
    END

    IF @Action = 'GETALL'
    BEGIN
        SET @PageNumber = CASE WHEN @PageNumber IS NULL OR @PageNumber < 1 THEN 1 ELSE @PageNumber END;
        SET @PageSize   = CASE WHEN @PageSize IS NULL OR @PageSize < 1 THEN 10 WHEN @PageSize > 100 THEN 100 ELSE @PageSize END;
        SET @Search     = NULLIF(LTRIM(RTRIM(@Search)), '');
        SET @SortOrder  = CASE WHEN UPPER(ISNULL(@SortOrder, 'DESC')) = 'ASC' THEN 'ASC' ELSE 'DESC' END;
        DECLARE @Offset INT = (@PageNumber - 1) * @PageSize;

        ;WITH FilteredSections AS
        (
            SELECT
                CS.Id, CS.PublicId, CS.CatSectionTitle, CS.CatSectionName, CS.CatId,
                C.PublicId AS CategoryPublicId, C.CategoryName, CS.CatSectionImage,
                CS.Slug, CS.DisplayOrder, CS.Status, CS.CreatedAt, CS.UpdatedAt,
                (SELECT COUNT(*) FROM dbo.tbl_Product P WHERE P.ProductCatSec = CS.Id AND P.Status = 1) AS ProductCount
            FROM dbo.tbl_CategorySection CS
            LEFT JOIN dbo.tbl_Category C ON CS.CatId = C.Id
            WHERE CS.Status = 1
              AND (@CatId IS NULL OR CS.CatId = @CatId)
              AND (@Search IS NULL OR CS.CatSectionTitle LIKE '%' + @Search + '%' OR CS.CatSectionName LIKE '%' + @Search + '%' OR C.CategoryName LIKE '%' + @Search + '%')
        ),
        CountedSections AS
        (
            SELECT *, COUNT(*) OVER() AS TotalRecords FROM FilteredSections
        )
        SELECT * FROM CountedSections
        ORDER BY
            CASE WHEN @SortBy = 'CatSectionTitle' AND @SortOrder = 'ASC'  THEN CatSectionTitle END ASC,
            CASE WHEN @SortBy = 'CatSectionTitle' AND @SortOrder = 'DESC' THEN CatSectionTitle END DESC,
            CASE WHEN @SortBy = 'DisplayOrder'    AND @SortOrder = 'ASC'  THEN DisplayOrder    END ASC,
            CASE WHEN @SortBy = 'CreatedAt'       AND @SortOrder = 'ASC'  THEN CreatedAt       END ASC,
            CASE WHEN @SortBy = 'CreatedAt'       AND @SortOrder = 'DESC' THEN CreatedAt       END DESC,
            Id DESC
        OFFSET @Offset ROWS FETCH NEXT @PageSize ROWS ONLY;
        RETURN;
    END

    IF @Action = 'GETBYID'
    BEGIN
        SELECT
            CS.Id, CS.PublicId, CS.CatSectionTitle, CS.CatSectionName, CS.CatId,
            C.PublicId AS CategoryPublicId, C.CategoryName, CS.CatSectionImage,
            CS.Slug, CS.DisplayOrder, CS.Status, CS.CreatedAt, CS.UpdatedAt,
            1 AS TotalRecords
        FROM dbo.tbl_CategorySection CS
        LEFT JOIN dbo.tbl_Category C ON CS.CatId = C.Id
        WHERE CS.PublicId = TRY_CONVERT(UNIQUEIDENTIFIER, @PublicId) AND CS.Status = 1;
        RETURN;
    END

    IF @Action = 'DELETE'
    BEGIN
        IF NOT EXISTS (SELECT 1 FROM dbo.tbl_CategorySection WHERE PublicId = TRY_CONVERT(UNIQUEIDENTIFIER, @PublicId) AND Status = 1)
        BEGIN
            SELECT CAST(0 AS BIT) AS Success, N'Category Section not found.' AS Message, CAST(NULL AS INT) AS Id, CAST(NULL AS UNIQUEIDENTIFIER) AS PublicId;
            RETURN;
        END
        UPDATE dbo.tbl_CategorySection SET Status = 0, UpdatedAt = GETDATE()
        WHERE PublicId = TRY_CONVERT(UNIQUEIDENTIFIER, @PublicId) AND Status = 1;
        SELECT CAST(1 AS BIT) AS Success, N'Category Section Deleted Successfully.' AS Message, CAST(NULL AS INT) AS Id, TRY_CONVERT(UNIQUEIDENTIFIER, @PublicId) AS PublicId;
        RETURN;
    END
END;
GO

/* ----------------------------------------------------------------------------
   8.4 sp_manageProduct (CTE + Category/Section/Product/Shopkeeper Filters)
   ---------------------------------------------------------------------------- */
CREATE OR ALTER PROCEDURE dbo.sp_manageProduct
(
    @Action             NVARCHAR(50),
    @Id                 INT = NULL,
    @PublicId           NVARCHAR(200) = NULL,
    @ShopkeeperId       INT = NULL,
    @ProductTitle       NVARCHAR(100) = NULL,
    @ProductName        NVARCHAR(300) = NULL,
    @ProductCatSec      INT = NULL,
    @CategoryId         INT = NULL,
    @CategoryPublicId   UNIQUEIDENTIFIER = NULL,
    @CatSectionPublicId UNIQUEIDENTIFIER = NULL,
    @ProductDesc        NVARCHAR(MAX) = NULL,
    @ProductImage       NVARCHAR(MAX) = NULL,
    @Brand              NVARCHAR(150) = NULL,
    @Unit               NVARCHAR(100) = NULL,
    @Price              DECIMAL(10,2) = NULL,
    @OldPrice           DECIMAL(10,2) = NULL,
    @StockQuantity      INT = NULL,
    @EtaMinutes         INT = NULL,
    @IsOrganic          BIT = NULL,
    @IsBestSeller       BIT = NULL,
    @IsTrending         BIT = NULL,
    @OnlyDeals          BIT = NULL,
    @HighlightsJson     NVARCHAR(MAX) = NULL,
    @PageNumber         INT = 1,
    @PageSize           INT = 12,
    @SortOrder          NVARCHAR(4) = 'DESC',
    @SortBy             NVARCHAR(50) = 'CreatedAt',
    @Search             NVARCHAR(200) = NULL
)
AS
BEGIN
    SET NOCOUNT ON;
    SET @Action = UPPER(LTRIM(RTRIM(ISNULL(@Action, ''))));

    IF @CategoryId IS NULL AND @CategoryPublicId IS NOT NULL
        SELECT @CategoryId = Id FROM dbo.tbl_Category WHERE PublicId = @CategoryPublicId AND Status = 1;
    IF @ProductCatSec IS NULL AND @CatSectionPublicId IS NOT NULL
        SELECT @ProductCatSec = Id FROM dbo.tbl_CategorySection WHERE PublicId = @CatSectionPublicId AND Status = 1;

    IF @Action = 'INSERT'
    BEGIN
        IF NULLIF(LTRIM(RTRIM(@ProductTitle)), '') IS NULL OR NULLIF(LTRIM(RTRIM(@ProductName)), '') IS NULL
        BEGIN
            SELECT CAST(0 AS BIT) AS Success, N'ProductTitle and ProductName are required.' AS Message, CAST(NULL AS INT) AS Id, CAST(NULL AS UNIQUEIDENTIFIER) AS PublicId;
            RETURN;
        END

        IF @ProductCatSec IS NULL OR NOT EXISTS (SELECT 1 FROM dbo.tbl_CategorySection WHERE Id = @ProductCatSec AND Status = 1)
        BEGIN
            SELECT CAST(0 AS BIT) AS Success, N'Valid ProductCatSec is required.' AS Message, CAST(NULL AS INT) AS Id, CAST(NULL AS UNIQUEIDENTIFIER) AS PublicId;
            RETURN;
        END

        DECLARE @NewProdPubId UNIQUEIDENTIFIER = NEWID();
        DECLARE @DiscPct INT = dbo.fn_CalculateDiscountPercent(@OldPrice, ISNULL(@Price, 0));
        DECLARE @ProdSlug NVARCHAR(320) = LOWER(REPLACE(LTRIM(RTRIM(@ProductTitle)), ' ', '-')) + '-' + LEFT(CAST(@NewProdPubId AS NVARCHAR(36)), 6);

        INSERT INTO dbo.tbl_Product
        (
            PublicId, ShopkeeperId, ProductTitle, ProductName, ProductCatSec, ProductDesc, ProductImage,
            Slug, Brand, Unit, Price, OldPrice, DiscountPercent, StockQuantity, EtaMinutes,
            IsOrganic, IsBestSeller, IsTrending, HighlightsJson
        )
        VALUES
        (
            @NewProdPubId, @ShopkeeperId, LTRIM(RTRIM(@ProductTitle)), LTRIM(RTRIM(@ProductName)), @ProductCatSec,
            @ProductDesc, @ProductImage, @ProdSlug, @Brand, @Unit, ISNULL(@Price, 0), @OldPrice, @DiscPct,
            ISNULL(@StockQuantity, 50), ISNULL(@EtaMinutes, 10), ISNULL(@IsOrganic, 0),
            ISNULL(@IsBestSeller, 0), ISNULL(@IsTrending, 0), @HighlightsJson
        );

        DECLARE @NewProdId INT = CAST(SCOPE_IDENTITY() AS INT);

        -- Seed default variant for quick-commerce pack selector
        INSERT INTO dbo.tbl_ProductVariant (ProductId, VariantLabel, Price, OldPrice, StockQuantity)
        VALUES (@NewProdId, ISNULL(NULLIF(@Unit, ''), N'1 Pack'), ISNULL(@Price, 0), @OldPrice, ISNULL(@StockQuantity, 50));

        SELECT CAST(1 AS BIT) AS Success, N'Product Created Successfully.' AS Message, @NewProdId AS Id, @NewProdPubId AS PublicId;
        RETURN;
    END

    IF @Action = 'UPDATE'
    BEGIN
        DECLARE @ProdGuid UNIQUEIDENTIFIER = TRY_CONVERT(UNIQUEIDENTIFIER, @PublicId);
        IF @ProdGuid IS NULL OR NOT EXISTS (SELECT 1 FROM dbo.tbl_Product WHERE PublicId = @ProdGuid AND Status = 1)
        BEGIN
            SELECT CAST(0 AS BIT) AS Success, N'Product not found.' AS Message, CAST(NULL AS INT) AS Id, CAST(NULL AS UNIQUEIDENTIFIER) AS PublicId;
            RETURN;
        END

        IF @ShopkeeperId IS NOT NULL AND NOT EXISTS (SELECT 1 FROM dbo.tbl_Product WHERE PublicId = @ProdGuid AND ShopkeeperId = @ShopkeeperId)
        BEGIN
            SELECT CAST(0 AS BIT) AS Success, N'You do not have permission to update this product.' AS Message, CAST(NULL AS INT) AS Id, CAST(NULL AS UNIQUEIDENTIFIER) AS PublicId;
            RETURN;
        END

        UPDATE dbo.tbl_Product
        SET ProductTitle    = ISNULL(NULLIF(LTRIM(RTRIM(@ProductTitle)), ''), ProductTitle),
            ProductName     = ISNULL(NULLIF(LTRIM(RTRIM(@ProductName)), ''), ProductName),
            ProductCatSec   = ISNULL(@ProductCatSec, ProductCatSec),
            ProductDesc     = ISNULL(@ProductDesc, ProductDesc),
            ProductImage    = ISNULL(@ProductImage, ProductImage),
            Brand           = ISNULL(@Brand, Brand),
            Unit            = ISNULL(@Unit, Unit),
            Price           = ISNULL(@Price, Price),
            OldPrice        = ISNULL(@OldPrice, OldPrice),
            DiscountPercent = dbo.fn_CalculateDiscountPercent(ISNULL(@OldPrice, OldPrice), ISNULL(@Price, Price)),
            StockQuantity   = ISNULL(@StockQuantity, StockQuantity),
            EtaMinutes      = ISNULL(@EtaMinutes, EtaMinutes),
            IsOrganic       = ISNULL(@IsOrganic, IsOrganic),
            IsBestSeller    = ISNULL(@IsBestSeller, IsBestSeller),
            IsTrending      = ISNULL(@IsTrending, IsTrending),
            HighlightsJson  = ISNULL(@HighlightsJson, HighlightsJson),
            UpdatedAt       = GETDATE()
        WHERE PublicId = @ProdGuid AND Status = 1;

        SELECT CAST(1 AS BIT) AS Success, N'Product Updated Successfully.' AS Message, Id, PublicId
        FROM dbo.tbl_Product WHERE PublicId = @ProdGuid;
        RETURN;
    END

    IF @Action = 'GETALL'
    BEGIN
        SET @PageNumber = CASE WHEN @PageNumber IS NULL OR @PageNumber < 1 THEN 1 ELSE @PageNumber END;
        SET @PageSize   = CASE WHEN @PageSize IS NULL OR @PageSize < 1 THEN 12 WHEN @PageSize > 100 THEN 100 ELSE @PageSize END;
        SET @Search     = NULLIF(LTRIM(RTRIM(@Search)), '');
        SET @SortOrder  = CASE WHEN UPPER(ISNULL(@SortOrder, 'DESC')) = 'ASC' THEN 'ASC' ELSE 'DESC' END;
        DECLARE @Offset INT = (@PageNumber - 1) * @PageSize;

        ;WITH FilteredProducts AS
        (
            SELECT
                P.Id, P.PublicId, P.ShopkeeperId, S.ShopName, S.PublicId AS ShopkeeperPublicId,
                P.ProductTitle, P.ProductName, P.Slug, P.Brand, P.Unit,
                P.Price, P.OldPrice, P.DiscountPercent, P.StockQuantity, P.EtaMinutes,
                P.IsOrganic, P.IsBestSeller, P.IsTrending, P.Rating, P.ReviewCount,
                P.ProductCatSec, CS.PublicId AS CategorySectionPublicId, CS.CatSectionTitle, CS.CatSectionName,
                CS.CatId, C.PublicId AS CategoryPublicId, C.CategoryName,
                P.ProductDesc, P.ProductImage, P.HighlightsJson,
                P.Status, P.CreatedAt, P.UpdatedAt
            FROM dbo.tbl_Product P
            LEFT JOIN dbo.tbl_CategorySection CS ON P.ProductCatSec = CS.Id
            LEFT JOIN dbo.tbl_Category C ON CS.CatId = C.Id
            LEFT JOIN dbo.tbl_Shopkeeper S ON P.ShopkeeperId = S.Id
            WHERE P.Status = 1
              AND (@CategoryId IS NULL OR CS.CatId = @CategoryId)
              AND (@ProductCatSec IS NULL OR P.ProductCatSec = @ProductCatSec)
              AND (@ShopkeeperId IS NULL OR P.ShopkeeperId = @ShopkeeperId)
              AND (@IsOrganic IS NULL OR P.IsOrganic = @IsOrganic)
              AND (@OnlyDeals IS NULL OR @OnlyDeals = 0 OR ISNULL(P.DiscountPercent, 0) > 0)
              AND (
                  @Search IS NULL
                  OR P.ProductTitle LIKE '%' + @Search + '%'
                  OR P.ProductName LIKE '%' + @Search + '%'
                  OR P.Brand LIKE '%' + @Search + '%'
                  OR CS.CatSectionTitle LIKE '%' + @Search + '%'
                  OR C.CategoryName LIKE '%' + @Search + '%'
                  OR S.ShopName LIKE '%' + @Search + '%'
              )
        ),
        CountedProducts AS
        (
            SELECT *, COUNT(*) OVER() AS TotalRecords FROM FilteredProducts
        )
        SELECT * FROM CountedProducts
        ORDER BY
            CASE WHEN @SortBy = 'Price'        AND @SortOrder = 'ASC'  THEN Price        END ASC,
            CASE WHEN @SortBy = 'Price'        AND @SortOrder = 'DESC' THEN Price        END DESC,
            CASE WHEN @SortBy = 'Discount'     AND @SortOrder = 'DESC' THEN DiscountPercent END DESC,
            CASE WHEN @SortBy = 'Rating'       AND @SortOrder = 'DESC' THEN Rating       END DESC,
            CASE WHEN @SortBy = 'ProductTitle' AND @SortOrder = 'ASC'  THEN ProductTitle END ASC,
            CASE WHEN @SortBy = 'ProductTitle' AND @SortOrder = 'DESC' THEN ProductTitle END DESC,
            CASE WHEN @SortBy = 'CreatedAt'    AND @SortOrder = 'ASC'  THEN CreatedAt    END ASC,
            CASE WHEN @SortBy = 'CreatedAt'    AND @SortOrder = 'DESC' THEN CreatedAt    END DESC,
            Id DESC
        OFFSET @Offset ROWS FETCH NEXT @PageSize ROWS ONLY
        OPTION (RECOMPILE);
        RETURN;
    END

    IF @Action = 'GETBYID'
    BEGIN
        SELECT
            P.Id, P.PublicId, P.ShopkeeperId, S.ShopName, S.PublicId AS ShopkeeperPublicId,
            P.ProductTitle, P.ProductName, P.Slug, P.Brand, P.Unit,
            P.Price, P.OldPrice, P.DiscountPercent, P.StockQuantity, P.EtaMinutes,
            P.IsOrganic, P.IsBestSeller, P.IsTrending, P.Rating, P.ReviewCount,
            P.ProductCatSec, CS.PublicId AS CategorySectionPublicId, CS.CatSectionTitle, CS.CatSectionName,
            CS.CatId, C.PublicId AS CategoryPublicId, C.CategoryName,
            P.ProductDesc, P.ProductImage, P.HighlightsJson,
            P.Status, P.CreatedAt, P.UpdatedAt, 1 AS TotalRecords
        FROM dbo.tbl_Product P
        LEFT JOIN dbo.tbl_CategorySection CS ON P.ProductCatSec = CS.Id
        LEFT JOIN dbo.tbl_Category C ON CS.CatId = C.Id
        LEFT JOIN dbo.tbl_Shopkeeper S ON P.ShopkeeperId = S.Id
        WHERE P.PublicId = TRY_CONVERT(UNIQUEIDENTIFIER, @PublicId) AND P.Status = 1;
        RETURN;
    END

    IF @Action = 'DELETE'
    BEGIN
        DECLARE @DelGuid UNIQUEIDENTIFIER = TRY_CONVERT(UNIQUEIDENTIFIER, @PublicId);
        IF @DelGuid IS NULL OR NOT EXISTS (SELECT 1 FROM dbo.tbl_Product WHERE PublicId = @DelGuid AND Status = 1)
        BEGIN
            SELECT CAST(0 AS BIT) AS Success, N'Product not found.' AS Message, CAST(NULL AS INT) AS Id, CAST(NULL AS UNIQUEIDENTIFIER) AS PublicId;
            RETURN;
        END

        IF @ShopkeeperId IS NOT NULL AND NOT EXISTS (SELECT 1 FROM dbo.tbl_Product WHERE PublicId = @DelGuid AND ShopkeeperId = @ShopkeeperId)
        BEGIN
            SELECT CAST(0 AS BIT) AS Success, N'Unauthorized to delete this product.' AS Message, CAST(NULL AS INT) AS Id, CAST(NULL AS UNIQUEIDENTIFIER) AS PublicId;
            RETURN;
        END

        UPDATE dbo.tbl_Product SET Status = 0, UpdatedAt = GETDATE() WHERE PublicId = @DelGuid AND Status = 1;
        SELECT CAST(1 AS BIT) AS Success, N'Product Deleted Successfully.' AS Message, CAST(NULL AS INT) AS Id, @DelGuid AS PublicId;
        RETURN;
    END
END;
GO

/* ----------------------------------------------------------------------------
   8.5 sp_manageShopkeeper (Company Registration, Admin Approval, Customers CTE)
   ---------------------------------------------------------------------------- */
CREATE OR ALTER PROCEDURE dbo.sp_manageShopkeeper
(
    @Action            NVARCHAR(50),
    @Id                INT = NULL,
    @PublicId          UNIQUEIDENTIFIER = NULL,
    @UserId            INT = NULL,
    @CompanyName       NVARCHAR(250) = NULL,
    @ShopName          NVARCHAR(250) = NULL,
    @OwnerName         NVARCHAR(200) = NULL,
    @Email             NVARCHAR(200) = NULL,
    @Phone             NVARCHAR(20) = NULL,
    @GstNumber         NVARCHAR(30) = NULL,
    @PanNumber         NVARCHAR(20) = NULL,
    @FssaiLicense      NVARCHAR(30) = NULL,
    @BankAccountName   NVARCHAR(200) = NULL,
    @BankAccountNumber NVARCHAR(40) = NULL,
    @IfscCode          NVARCHAR(20) = NULL,
    @LogoUrl           NVARCHAR(MAX) = NULL,
    @BannerUrl         NVARCHAR(MAX) = NULL,
    @Address           NVARCHAR(500) = NULL,
    @CityId            INT = NULL,
    @StateId           INT = NULL,
    @CountryId         INT = NULL,
    @Pincode           NVARCHAR(15) = NULL,
    @ApprovalStatus    NVARCHAR(30) = NULL,
    @ApprovedBy        INT = NULL,
    @RejectionReason   NVARCHAR(500) = NULL,
    @CommissionPercent DECIMAL(5,2) = NULL,
    @DeliveryEtaMinutes INT = NULL,
    @PageNumber        INT = 1,
    @PageSize          INT = 10,
    @SortOrder         NVARCHAR(4) = 'DESC',
    @SortBy            NVARCHAR(50) = 'CreatedAt',
    @Search            NVARCHAR(200) = NULL
)
AS
BEGIN
    SET NOCOUNT ON;
    SET @Action = UPPER(LTRIM(RTRIM(ISNULL(@Action, ''))));

    IF @Action = 'UPSERT'
    BEGIN
        IF NULLIF(LTRIM(RTRIM(@CompanyName)), '') IS NULL OR NULLIF(LTRIM(RTRIM(@ShopName)), '') IS NULL
        BEGIN
            SELECT CAST(0 AS BIT) AS Success, N'CompanyName and ShopName are required.' AS Message, CAST(NULL AS INT) AS Id, CAST(NULL AS UNIQUEIDENTIFIER) AS PublicId;
            RETURN;
        END

        IF @PublicId IS NOT NULL AND EXISTS (SELECT 1 FROM dbo.tbl_Shopkeeper WHERE PublicId = @PublicId AND Status = 1)
        BEGIN
            UPDATE dbo.tbl_Shopkeeper
            SET CompanyName        = ISNULL(NULLIF(LTRIM(RTRIM(@CompanyName)), ''), CompanyName),
                ShopName           = ISNULL(NULLIF(LTRIM(RTRIM(@ShopName)), ''), ShopName),
                OwnerName          = ISNULL(NULLIF(LTRIM(RTRIM(@OwnerName)), ''), OwnerName),
                Email              = ISNULL(NULLIF(LTRIM(RTRIM(@Email)), ''), Email),
                Phone              = ISNULL(NULLIF(LTRIM(RTRIM(@Phone)), ''), Phone),
                GstNumber          = ISNULL(@GstNumber, GstNumber),
                PanNumber          = ISNULL(@PanNumber, PanNumber),
                FssaiLicense       = ISNULL(@FssaiLicense, FssaiLicense),
                BankAccountName    = ISNULL(@BankAccountName, BankAccountName),
                BankAccountNumber  = ISNULL(@BankAccountNumber, BankAccountNumber),
                IfscCode           = ISNULL(@IfscCode, IfscCode),
                LogoUrl            = ISNULL(@LogoUrl, LogoUrl),
                BannerUrl          = ISNULL(@BannerUrl, BannerUrl),
                Address            = ISNULL(NULLIF(LTRIM(RTRIM(@Address)), ''), Address),
                CityId             = ISNULL(@CityId, CityId),
                StateId            = ISNULL(@StateId, StateId),
                CountryId          = ISNULL(@CountryId, CountryId),
                Pincode            = ISNULL(NULLIF(LTRIM(RTRIM(@Pincode)), ''), Pincode),
                DeliveryEtaMinutes = ISNULL(@DeliveryEtaMinutes, DeliveryEtaMinutes),
                UpdatedAt          = SYSUTCDATETIME()
            WHERE PublicId = @PublicId AND Status = 1;

            SELECT CAST(1 AS BIT) AS Success, N'Shopkeeper profile updated successfully.' AS Message, Id, PublicId
            FROM dbo.tbl_Shopkeeper WHERE PublicId = @PublicId;
            RETURN;
        END
        ELSE
        BEGIN
            IF @UserId IS NULL OR NOT EXISTS (SELECT 1 FROM dbo.tbl_User WHERE Id = @UserId AND Status = 1)
            BEGIN
                SELECT CAST(0 AS BIT) AS Success, N'Valid UserId is required.' AS Message, CAST(NULL AS INT) AS Id, CAST(NULL AS UNIQUEIDENTIFIER) AS PublicId;
                RETURN;
            END

            IF EXISTS (SELECT 1 FROM dbo.tbl_Shopkeeper WHERE UserId = @UserId AND Status = 1)
            BEGIN
                SELECT CAST(0 AS BIT) AS Success, N'This user already has a registered shop.' AS Message, CAST(NULL AS INT) AS Id, CAST(NULL AS UNIQUEIDENTIFIER) AS PublicId;
                RETURN;
            END

            DECLARE @NewShopGuid UNIQUEIDENTIFIER = NEWID();
            DECLARE @ShopSlug NVARCHAR(260) = LOWER(REPLACE(LTRIM(RTRIM(@ShopName)), ' ', '-')) + '-' + LEFT(CAST(@NewShopGuid AS NVARCHAR(36)), 6);

            BEGIN TRANSACTION;
            INSERT INTO dbo.tbl_Shopkeeper
            (
                PublicId, UserId, CompanyName, ShopName, Slug, OwnerName, Email, Phone,
                GstNumber, PanNumber, FssaiLicense, BankAccountName, BankAccountNumber, IfscCode,
                LogoUrl, BannerUrl, Address, CityId, StateId, CountryId, Pincode,
                DeliveryEtaMinutes, ApprovalStatus
            )
            VALUES
            (
                @NewShopGuid, @UserId, LTRIM(RTRIM(@CompanyName)), LTRIM(RTRIM(@ShopName)), @ShopSlug,
                ISNULL(NULLIF(LTRIM(RTRIM(@OwnerName)), ''), N'Owner'), LTRIM(RTRIM(@Email)), LTRIM(RTRIM(@Phone)),
                @GstNumber, @PanNumber, @FssaiLicense, @BankAccountName, @BankAccountNumber, @IfscCode,
                @LogoUrl, @BannerUrl, @Address, @CityId, @StateId, @CountryId, @Pincode,
                ISNULL(@DeliveryEtaMinutes, 10), N'Pending'
            );

            DECLARE @NewShopId INT = CAST(SCOPE_IDENTITY() AS INT);

            -- Promote user role to Shopkeeper if currently User
            DECLARE @ShopRoleId INT = (SELECT Id FROM dbo.tbl_Role WHERE Name = N'Shopkeeper' AND Status = 1);
            IF @ShopRoleId IS NOT NULL
                UPDATE dbo.tbl_User SET RoleId = @ShopRoleId, UpdatedAt = GETUTCDATE() WHERE Id = @UserId AND RoleId <> 1;

            COMMIT TRANSACTION;

            SELECT CAST(1 AS BIT) AS Success, N'Company registered successfully. Pending Admin approval.' AS Message, @NewShopId AS Id, @NewShopGuid AS PublicId;
            RETURN;
        END
    END

    IF @Action = 'UPDATEAPPROVAL'
    BEGIN
        IF NOT EXISTS (SELECT 1 FROM dbo.tbl_Shopkeeper WHERE PublicId = @PublicId AND Status = 1)
        BEGIN
            SELECT CAST(0 AS BIT) AS Success, N'Shopkeeper not found.' AS Message, CAST(NULL AS INT) AS Id, CAST(NULL AS UNIQUEIDENTIFIER) AS PublicId;
            RETURN;
        END

        UPDATE dbo.tbl_Shopkeeper
        SET ApprovalStatus    = ISNULL(@ApprovalStatus, ApprovalStatus),
            ApprovedBy        = @ApprovedBy,
            ApprovedAt        = SYSUTCDATETIME(),
            RejectionReason   = @RejectionReason,
            CommissionPercent = ISNULL(@CommissionPercent, CommissionPercent),
            UpdatedAt         = SYSUTCDATETIME()
        WHERE PublicId = @PublicId AND Status = 1;

        SELECT CAST(1 AS BIT) AS Success, N'Shopkeeper approval status updated.' AS Message, Id, PublicId
        FROM dbo.tbl_Shopkeeper WHERE PublicId = @PublicId;
        RETURN;
    END

    IF @Action = 'GETALL'
    BEGIN
        SET @PageNumber = CASE WHEN @PageNumber IS NULL OR @PageNumber < 1 THEN 1 ELSE @PageNumber END;
        SET @PageSize   = CASE WHEN @PageSize IS NULL OR @PageSize < 1 THEN 10 WHEN @PageSize > 100 THEN 100 ELSE @PageSize END;
        SET @Search     = NULLIF(LTRIM(RTRIM(@Search)), '');
        DECLARE @Offset INT = (@PageNumber - 1) * @PageSize;

        ;WITH FilteredShops AS
        (
            SELECT
                s.Id, s.PublicId, s.UserId, s.CompanyName, s.ShopName, s.Slug, s.OwnerName,
                s.Email, s.Phone, s.GstNumber, s.PanNumber, s.FssaiLicense,
                s.BankAccountName, s.BankAccountNumber, s.IfscCode, s.LogoUrl, s.BannerUrl,
                s.Address, s.CityId, c.Cit_Name AS CityName, s.StateId, st.St_Name AS StateName,
                s.CountryId, co.Con_Name AS CountryName, s.Pincode,
                s.ApprovalStatus, s.ApprovedAt, s.RejectionReason, s.CommissionPercent,
                s.Rating, s.DeliveryEtaMinutes, s.Status, s.CreatedAt, s.UpdatedAt,
                (SELECT COUNT(*) FROM dbo.tbl_Product p WHERE p.ShopkeeperId = s.Id AND p.Status = 1) AS TotalProducts,
                (SELECT COUNT(DISTINCT oi.OrderId) FROM dbo.tbl_OrderItem oi WHERE oi.ShopkeeperId = s.Id) AS TotalOrders
            FROM dbo.tbl_Shopkeeper s
            LEFT JOIN dbo.tbl_City c ON c.Id = s.CityId
            LEFT JOIN dbo.tbl_State st ON st.Id = s.StateId
            LEFT JOIN dbo.tbl_Country co ON co.Id = s.CountryId
            WHERE s.Status = 1
              AND (@ApprovalStatus IS NULL OR s.ApprovalStatus = @ApprovalStatus)
              AND (@UserId IS NULL OR s.UserId = @UserId)
              AND (@Search IS NULL OR s.CompanyName LIKE '%' + @Search + '%' OR s.ShopName LIKE '%' + @Search + '%' OR s.OwnerName LIKE '%' + @Search + '%' OR s.Pincode LIKE '%' + @Search + '%')
        ),
        CountedShops AS
        (
            SELECT *, COUNT(*) OVER() AS TotalRecords FROM FilteredShops
        )
        SELECT * FROM CountedShops
        ORDER BY CreatedAt DESC
        OFFSET @Offset ROWS FETCH NEXT @PageSize ROWS ONLY;
        RETURN;
    END

    IF @Action = 'GETBYID'
    BEGIN
        SELECT
            s.*, c.Cit_Name AS CityName, st.St_Name AS StateName, co.Con_Name AS CountryName,
            (SELECT COUNT(*) FROM dbo.tbl_Product p WHERE p.ShopkeeperId = s.Id AND p.Status = 1) AS TotalProducts,
            (SELECT COUNT(DISTINCT oi.OrderId) FROM dbo.tbl_OrderItem oi WHERE oi.ShopkeeperId = s.Id) AS TotalOrders,
            1 AS TotalRecords
        FROM dbo.tbl_Shopkeeper s
        LEFT JOIN dbo.tbl_City c ON c.Id = s.CityId
        LEFT JOIN dbo.tbl_State st ON st.Id = s.StateId
        LEFT JOIN dbo.tbl_Country co ON co.Id = s.CountryId
        WHERE ((@PublicId IS NOT NULL AND s.PublicId = @PublicId) OR (@UserId IS NOT NULL AND s.UserId = @UserId) OR (@Id IS NOT NULL AND s.Id = @Id))
          AND s.Status = 1;
        RETURN;
    END

    IF @Action = 'GETCUSTOMERS'
    BEGIN
        SET @PageNumber = CASE WHEN @PageNumber IS NULL OR @PageNumber < 1 THEN 1 ELSE @PageNumber END;
        SET @PageSize   = CASE WHEN @PageSize IS NULL OR @PageSize < 1 THEN 10 WHEN @PageSize > 100 THEN 100 ELSE @PageSize END;
        DECLARE @CustOffset INT = (@PageNumber - 1) * @PageSize;

        ;WITH ShopCustomers AS
        (
            SELECT
                u.Id AS UserId, u.FullName, u.Email, u.PhoneNumber,
                COUNT(DISTINCT o.Id) AS OrderCount,
                ISNULL(SUM(oi.LineTotal), 0.00) AS TotalSpent,
                MAX(o.CreatedAt) AS LastOrderAt
            FROM dbo.tbl_Order o
            INNER JOIN dbo.tbl_OrderItem oi ON oi.OrderId = o.Id
            INNER JOIN dbo.tbl_User u ON u.Id = o.UserId
            WHERE oi.ShopkeeperId = @Id AND o.Status = 1
              AND (@Search IS NULL OR u.FullName LIKE '%' + @Search + '%' OR u.Email LIKE '%' + @Search + '%')
            GROUP BY u.Id, u.FullName, u.Email, u.PhoneNumber
        ),
        CountedCustomers AS
        (
            SELECT *, COUNT(*) OVER() AS TotalRecords FROM ShopCustomers
        )
        SELECT * FROM CountedCustomers
        ORDER BY LastOrderAt DESC
        OFFSET @CustOffset ROWS FETCH NEXT @PageSize ROWS ONLY;
        RETURN;
    END

    IF @Action = 'DELETE'
    BEGIN
        UPDATE dbo.tbl_Shopkeeper SET Status = 0, UpdatedAt = SYSUTCDATETIME()
        WHERE PublicId = @PublicId AND Status = 1;
        SELECT CAST(1 AS BIT) AS Success, N'Shopkeeper deleted successfully.' AS Message, CAST(NULL AS INT) AS Id, @PublicId AS PublicId;
        RETURN;
    END
END;
GO

/* ----------------------------------------------------------------------------
   8.6 sp_manageUserAddress (CTE + CRUD)
   ---------------------------------------------------------------------------- */
CREATE OR ALTER PROCEDURE dbo.sp_manageUserAddress
(
    @Action        NVARCHAR(50),
    @PublicId      UNIQUEIDENTIFIER = NULL,
    @UserId        INT = NULL,
    @Label         NVARCHAR(50) = N'Home',
    @RecipientName NVARCHAR(200) = NULL,
    @Phone         NVARCHAR(20) = NULL,
    @Street        NVARCHAR(400) = NULL,
    @Landmark      NVARCHAR(200) = NULL,
    @City          NVARCHAR(150) = NULL,
    @State         NVARCHAR(150) = NULL,
    @Pincode       NVARCHAR(15) = NULL,
    @IsDefault     BIT = 0
)
AS
BEGIN
    SET NOCOUNT ON;
    SET @Action = UPPER(LTRIM(RTRIM(ISNULL(@Action, ''))));

    IF @Action = 'UPSERT'
    BEGIN
        IF @IsDefault = 1
            UPDATE dbo.tbl_UserAddress SET IsDefault = 0 WHERE UserId = @UserId AND Status = 1;

        IF @PublicId IS NOT NULL AND EXISTS (SELECT 1 FROM dbo.tbl_UserAddress WHERE PublicId = @PublicId AND UserId = @UserId AND Status = 1)
        BEGIN
            UPDATE dbo.tbl_UserAddress
            SET Label = ISNULL(@Label, Label),
                RecipientName = ISNULL(@RecipientName, RecipientName),
                Phone = ISNULL(@Phone, Phone),
                Street = ISNULL(@Street, Street),
                Landmark = ISNULL(@Landmark, Landmark),
                City = ISNULL(@City, City),
                State = ISNULL(@State, State),
                Pincode = ISNULL(@Pincode, Pincode),
                IsDefault = ISNULL(@IsDefault, IsDefault),
                UpdatedAt = SYSUTCDATETIME()
            WHERE PublicId = @PublicId AND UserId = @UserId;

            SELECT CAST(1 AS BIT) AS Success, N'Address updated successfully.' AS Message, Id, PublicId
            FROM dbo.tbl_UserAddress WHERE PublicId = @PublicId;
            RETURN;
        END

        DECLARE @NewAddrGuid UNIQUEIDENTIFIER = NEWID();
        INSERT INTO dbo.tbl_UserAddress (PublicId, UserId, Label, RecipientName, Phone, Street, Landmark, City, State, Pincode, IsDefault)
        VALUES (@NewAddrGuid, @UserId, ISNULL(@Label, N'Home'), @RecipientName, @Phone, @Street, @Landmark, @City, @State, @Pincode, ISNULL(@IsDefault, 0));

        SELECT CAST(1 AS BIT) AS Success, N'Address added successfully.' AS Message, CAST(SCOPE_IDENTITY() AS INT) AS Id, @NewAddrGuid AS PublicId;
        RETURN;
    END

    IF @Action = 'GETALL'
    BEGIN
        ;WITH UserAddresses AS
        (
            SELECT Id AS NumericId, PublicId AS Id, UserId, Label, RecipientName, Phone, Street, Landmark, City, State, Pincode, IsDefault, CreatedAt
            FROM dbo.tbl_UserAddress
            WHERE UserId = @UserId AND Status = 1
        )
        SELECT *, COUNT(*) OVER() AS TotalRecords
        FROM UserAddresses
        ORDER BY IsDefault DESC, CreatedAt DESC;
        RETURN;
    END

    IF @Action = 'GETBYID'
    BEGIN
        SELECT Id AS NumericId, PublicId AS Id, UserId, Label, RecipientName, Phone, Street, Landmark, City, State, Pincode, IsDefault, CreatedAt, 1 AS TotalRecords
        FROM dbo.tbl_UserAddress
        WHERE PublicId = @PublicId AND UserId = @UserId AND Status = 1;
        RETURN;
    END

    IF @Action = 'DELETE'
    BEGIN
        UPDATE dbo.tbl_UserAddress SET Status = 0, UpdatedAt = SYSUTCDATETIME()
        WHERE PublicId = @PublicId AND UserId = @UserId AND Status = 1;
        SELECT CAST(1 AS BIT) AS Success, N'Address deleted successfully.' AS Message, CAST(NULL AS INT) AS Id, @PublicId AS PublicId;
        RETURN;
    END
END;
GO

/* ----------------------------------------------------------------------------
   8.7 sp_manageCoupon (CTE + Validate + CRUD)
   ---------------------------------------------------------------------------- */
CREATE OR ALTER PROCEDURE dbo.sp_manageCoupon
(
    @Action            NVARCHAR(50),
    @PublicId          UNIQUEIDENTIFIER = NULL,
    @ShopkeeperId      INT = NULL,
    @Code              NVARCHAR(50) = NULL,
    @Title             NVARCHAR(200) = NULL,
    @Description       NVARCHAR(500) = NULL,
    @DiscountType      NVARCHAR(20) = NULL,
    @DiscountValue     DECIMAL(10,2) = NULL,
    @MinOrderAmount    DECIMAL(10,2) = 0,
    @MaxDiscountAmount DECIMAL(10,2) = NULL,
    @UsageLimit        INT = NULL,
    @ValidFrom         DATETIME2 = NULL,
    @ValidTo           DATETIME2 = NULL,
    @IsActive          BIT = 1,
    @Subtotal          DECIMAL(10,2) = NULL,
    @PageNumber        INT = 1,
    @PageSize          INT = 10,
    @Search            NVARCHAR(200) = NULL
)
AS
BEGIN
    SET NOCOUNT ON;
    SET @Action = UPPER(LTRIM(RTRIM(ISNULL(@Action, ''))));
    SET @Code   = UPPER(NULLIF(LTRIM(RTRIM(@Code)), ''));

    IF @Action = 'UPSERT'
    BEGIN
        IF @PublicId IS NOT NULL AND EXISTS (SELECT 1 FROM dbo.tbl_Coupon WHERE PublicId = @PublicId AND Status = 1)
        BEGIN
            UPDATE dbo.tbl_Coupon
            SET Code = ISNULL(@Code, Code),
                Title = ISNULL(@Title, Title),
                Description = ISNULL(@Description, Description),
                DiscountType = ISNULL(@DiscountType, DiscountType),
                DiscountValue = ISNULL(@DiscountValue, DiscountValue),
                MinOrderAmount = ISNULL(@MinOrderAmount, MinOrderAmount),
                MaxDiscountAmount = @MaxDiscountAmount,
                UsageLimit = @UsageLimit,
                ValidFrom = ISNULL(@ValidFrom, ValidFrom),
                ValidTo = @ValidTo,
                IsActive = ISNULL(@IsActive, IsActive),
                UpdatedAt = SYSUTCDATETIME()
            WHERE PublicId = @PublicId AND Status = 1;

            SELECT CAST(1 AS BIT) AS Success, N'Coupon updated successfully.' AS Message, Id, PublicId FROM dbo.tbl_Coupon WHERE PublicId = @PublicId;
            RETURN;
        END

        IF EXISTS (SELECT 1 FROM dbo.tbl_Coupon WHERE Code = @Code AND Status = 1)
        BEGIN
            SELECT CAST(0 AS BIT) AS Success, N'Coupon code already exists.' AS Message, CAST(NULL AS INT) AS Id, CAST(NULL AS UNIQUEIDENTIFIER) AS PublicId;
            RETURN;
        END

        DECLARE @NewCpnGuid UNIQUEIDENTIFIER = NEWID();
        INSERT INTO dbo.tbl_Coupon (PublicId, ShopkeeperId, Code, Title, Description, DiscountType, DiscountValue, MinOrderAmount, MaxDiscountAmount, UsageLimit, ValidFrom, ValidTo, IsActive)
        VALUES (@NewCpnGuid, @ShopkeeperId, @Code, @Title, @Description, ISNULL(@DiscountType, N'Percent'), @DiscountValue, ISNULL(@MinOrderAmount, 0), @MaxDiscountAmount, @UsageLimit, ISNULL(@ValidFrom, SYSUTCDATETIME()), @ValidTo, ISNULL(@IsActive, 1));

        SELECT CAST(1 AS BIT) AS Success, N'Coupon created successfully.' AS Message, CAST(SCOPE_IDENTITY() AS INT) AS Id, @NewCpnGuid AS PublicId;
        RETURN;
    END

    IF @Action = 'VALIDATE'
    BEGIN
        SELECT TOP 1
            Id, PublicId, ShopkeeperId, Code, Title, Description, DiscountType, DiscountValue, MinOrderAmount, MaxDiscountAmount
        FROM dbo.tbl_Coupon
        WHERE Code = @Code AND Status = 1 AND IsActive = 1
          AND (ValidTo IS NULL OR ValidTo >= SYSUTCDATETIME())
          AND (UsageLimit IS NULL OR UsedCount < UsageLimit);
        RETURN;
    END

    IF @Action = 'GETALL'
    BEGIN
        SET @PageNumber = CASE WHEN @PageNumber IS NULL OR @PageNumber < 1 THEN 1 ELSE @PageNumber END;
        SET @PageSize   = CASE WHEN @PageSize IS NULL OR @PageSize < 1 THEN 10 WHEN @PageSize > 100 THEN 100 ELSE @PageSize END;
        DECLARE @Offset INT = (@PageNumber - 1) * @PageSize;

        ;WITH FilteredCoupons AS
        (
            SELECT c.Id AS NumericId, c.PublicId AS Id, c.ShopkeeperId, s.ShopName, c.Code, c.Title, c.Description,
                   c.DiscountType, c.DiscountValue, c.MinOrderAmount, c.MaxDiscountAmount, c.UsageLimit, c.UsedCount,
                   c.ValidFrom, c.ValidTo, c.IsActive, c.CreatedAt
            FROM dbo.tbl_Coupon c
            LEFT JOIN dbo.tbl_Shopkeeper s ON s.Id = c.ShopkeeperId
            WHERE c.Status = 1
              AND (@ShopkeeperId IS NULL OR c.ShopkeeperId = @ShopkeeperId)
              AND (@Search IS NULL OR c.Code LIKE '%' + @Search + '%' OR c.Title LIKE '%' + @Search + '%')
        ),
        CountedCoupons AS
        (
            SELECT *, COUNT(*) OVER() AS TotalRecords FROM FilteredCoupons
        )
        SELECT * FROM CountedCoupons
        ORDER BY CreatedAt DESC
        OFFSET @Offset ROWS FETCH NEXT @PageSize ROWS ONLY;
        RETURN;
    END

    IF @Action = 'GETBYID'
    BEGIN
        SELECT c.Id AS NumericId, c.PublicId AS Id, c.ShopkeeperId, s.ShopName, c.Code, c.Title, c.Description,
               c.DiscountType, c.DiscountValue, c.MinOrderAmount, c.MaxDiscountAmount, c.UsageLimit, c.UsedCount,
               c.ValidFrom, c.ValidTo, c.IsActive, c.CreatedAt, 1 AS TotalRecords
        FROM dbo.tbl_Coupon c
        LEFT JOIN dbo.tbl_Shopkeeper s ON s.Id = c.ShopkeeperId
        WHERE c.PublicId = @PublicId AND c.Status = 1;
        RETURN;
    END

    IF @Action = 'DELETE'
    BEGIN
        UPDATE dbo.tbl_Coupon SET Status = 0, UpdatedAt = SYSUTCDATETIME() WHERE PublicId = @PublicId AND Status = 1;
        SELECT CAST(1 AS BIT) AS Success, N'Coupon deleted successfully.' AS Message, CAST(NULL AS INT) AS Id, @PublicId AS PublicId;
        RETURN;
    END
END;
GO

/* ----------------------------------------------------------------------------
   8.8 sp_manageOrder (Place Order with Delivery Rule >149 Free else 20 Rs,
                        Status Tracking, Delivery Assignment, CTE Queries)
   ---------------------------------------------------------------------------- */
CREATE OR ALTER PROCEDURE dbo.sp_manageOrder
(
    @Action            NVARCHAR(50),
    @OrderId           INT = NULL,
    @PublicId          UNIQUEIDENTIFIER = NULL,
    @UserId            INT = NULL,
    @ShopkeeperId      INT = NULL,
    @DeliveryPartnerId INT = NULL,
    @AddressId         INT = NULL,
    @HubId             INT = NULL,
    @ShippingName      NVARCHAR(200) = NULL,
    @ShippingPhone     NVARCHAR(20) = NULL,
    @ShippingAddress   NVARCHAR(500) = NULL,
    @ShippingCity      NVARCHAR(150) = NULL,
    @ShippingPincode   NVARCHAR(15) = NULL,
    @DeliverySlot      NVARCHAR(30) = N'Express',
    @EtaMinutes        INT = 10,
    @CouponCode        NVARCHAR(50) = NULL,
    @PaymentMethod     NVARCHAR(30) = N'Razorpay',
    @Notes             NVARCHAR(500) = NULL,
    @ItemsJson         NVARCHAR(MAX) = NULL,
    @OrderStatus       NVARCHAR(40) = NULL,
    @Remarks           NVARCHAR(500) = NULL,
    @UpdatedByUserId   INT = NULL,
    @UpdatedByRole     NVARCHAR(50) = NULL,
    @PageNumber        INT = 1,
    @PageSize          INT = 10,
    @Search            NVARCHAR(200) = NULL
)
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;
    SET @Action = UPPER(LTRIM(RTRIM(ISNULL(@Action, ''))));

    IF @Action = 'CREATEORDER'
    BEGIN
        IF @UserId IS NULL OR @ItemsJson IS NULL OR ISJSON(@ItemsJson) <> 1
        BEGIN
            SELECT CAST(0 AS BIT) AS Success, N'User and valid order items are required.' AS Message, CAST(NULL AS INT) AS Id, CAST(NULL AS UNIQUEIDENTIFIER) AS PublicId, CAST(NULL AS NVARCHAR(40)) AS OrderNumber;
            RETURN;
        END

        BEGIN TRY
            BEGIN TRANSACTION;

            DECLARE @ParsedItems TABLE (
                ProductId             INT NULL,
                VariantId             INT NULL,
                ShopkeeperId          INT NULL,
                ProductTitle          NVARCHAR(300) NOT NULL,
                VariantLabel          NVARCHAR(100) NULL,
                ProductImage          NVARCHAR(MAX) NULL,
                UnitPrice             DECIMAL(10,2) NOT NULL,
                Quantity              INT NOT NULL,
                LineTotal             DECIMAL(10,2) NOT NULL,
                CommissionPercent     DECIMAL(5,2) NOT NULL,
                AdminCommissionAmount DECIMAL(10,2) NOT NULL,
                ShopkeeperNetAmount   DECIMAL(10,2) NOT NULL
            );

            ;WITH RawItems AS
            (
                SELECT
                    j.ProductId,
                    j.VariantId,
                    COALESCE(j.ShopkeeperId, p.ShopkeeperId) AS ResolvedShopkeeperId,
                    COALESCE(NULLIF(j.ProductTitle, ''), p.ProductTitle, N'VillageMart Item') AS ProductTitle,
                    j.VariantLabel,
                    COALESCE(j.ProductImage, p.ProductImage) AS ProductImage,
                    ISNULL(j.UnitPrice, ISNULL(p.Price, 0)) AS UnitPrice,
                    CASE WHEN j.Quantity < 1 THEN 1 ELSE j.Quantity END AS Quantity
                FROM OPENJSON(@ItemsJson)
                WITH (
                    ProductId    INT           '$.productId',
                    VariantId    INT           '$.variantId',
                    ShopkeeperId INT           '$.shopkeeperId',
                    ProductTitle NVARCHAR(300) '$.productTitle',
                    VariantLabel NVARCHAR(100) '$.variantLabel',
                    ProductImage NVARCHAR(MAX) '$.productImage',
                    UnitPrice    DECIMAL(10,2) '$.unitPrice',
                    Quantity     INT           '$.quantity'
                ) j
                LEFT JOIN dbo.tbl_Product p ON p.Id = j.ProductId
            ),
            ComputedItems AS
            (
                SELECT
                    r.ProductId,
                    r.VariantId,
                    r.ResolvedShopkeeperId,
                    r.ProductTitle,
                    r.VariantLabel,
                    r.ProductImage,
                    r.UnitPrice,
                    r.Quantity,
                    CAST(r.UnitPrice * r.Quantity AS DECIMAL(10,2)) AS LineTotal,
                    ISNULL(s.CommissionPercent, 10.00) AS CommissionPercent
                FROM RawItems r
                LEFT JOIN dbo.tbl_Shopkeeper s ON s.Id = r.ResolvedShopkeeperId
            )
            INSERT INTO @ParsedItems (ProductId, VariantId, ShopkeeperId, ProductTitle, VariantLabel, ProductImage, UnitPrice, Quantity, LineTotal, CommissionPercent, AdminCommissionAmount, ShopkeeperNetAmount)
            SELECT
                ProductId,
                VariantId,
                ResolvedShopkeeperId,
                ProductTitle,
                VariantLabel,
                ProductImage,
                UnitPrice,
                Quantity,
                LineTotal,
                CommissionPercent,
                CAST(ROUND((LineTotal * CommissionPercent) / 100.0, 2) AS DECIMAL(10,2)),
                CAST(LineTotal - ROUND((LineTotal * CommissionPercent) / 100.0, 2) AS DECIMAL(10,2))
            FROM ComputedItems;

            DECLARE @Subtotal DECIMAL(10,2) = (SELECT ISNULL(SUM(LineTotal), 0.00) FROM @ParsedItems);
            DECLARE @AdminCommissionTotal DECIMAL(10,2) = (SELECT ISNULL(SUM(AdminCommissionAmount), 0.00) FROM @ParsedItems);
            DECLARE @ShopkeeperNetTotal DECIMAL(10,2) = (SELECT ISNULL(SUM(ShopkeeperNetAmount), 0.00) FROM @ParsedItems);
            IF @Subtotal <= 0
            BEGIN
                ROLLBACK TRANSACTION;
                SELECT CAST(0 AS BIT) AS Success, N'Order subtotal must be greater than zero.' AS Message, CAST(NULL AS INT) AS Id, CAST(NULL AS UNIQUEIDENTIFIER) AS PublicId, CAST(NULL AS NVARCHAR(40)) AS OrderNumber;
                RETURN;
            END

            -- Coupon calculation
            DECLARE @Discount DECIMAL(10,2) = 0.00;
            IF NULLIF(LTRIM(RTRIM(@CouponCode)), '') IS NOT NULL
            BEGIN
                DECLARE @CpnId INT, @CpnType NVARCHAR(20), @CpnVal DECIMAL(10,2), @CpnMin DECIMAL(10,2), @CpnMax DECIMAL(10,2);
                SELECT TOP 1 @CpnId = Id, @CpnType = DiscountType, @CpnVal = DiscountValue, @CpnMin = MinOrderAmount, @CpnMax = MaxDiscountAmount
                FROM dbo.tbl_Coupon
                WHERE Code = UPPER(LTRIM(RTRIM(@CouponCode))) AND Status = 1 AND IsActive = 1
                  AND (ValidTo IS NULL OR ValidTo >= SYSUTCDATETIME())
                  AND (UsageLimit IS NULL OR UsedCount < UsageLimit);

                IF @CpnId IS NOT NULL AND @Subtotal >= @CpnMin
                BEGIN
                    IF @CpnType = N'Flat'
                        SET @Discount = @CpnVal;
                    ELSE
                    BEGIN
                        SET @Discount = (@Subtotal * @CpnVal) / 100.0;
                        IF @CpnMax IS NOT NULL AND @Discount > @CpnMax SET @Discount = @CpnMax;
                    END
                    IF @Discount > @Subtotal SET @Discount = @Subtotal;
                    UPDATE dbo.tbl_Coupon SET UsedCount = UsedCount + 1 WHERE Id = @CpnId;
                END
            END

            -- Exact VillageMart Rule: Free delivery above 149 Rs, otherwise 20 Rs
            DECLARE @DeliveryFee DECIMAL(10,2) = dbo.fn_CalculateDeliveryFee(@Subtotal);
            DECLARE @HandlingFee DECIMAL(10,2) = 0.00;
            DECLARE @TotalAmount DECIMAL(10,2) = @Subtotal - @Discount + @DeliveryFee + @HandlingFee;
            IF @TotalAmount < 0 SET @TotalAmount = 0.00;

            -- Auto-pick available delivery partner if unassigned
            IF @DeliveryPartnerId IS NULL
                SELECT TOP 1 @DeliveryPartnerId = Id FROM dbo.tbl_DeliveryPartner WHERE Status = 1 AND IsAvailable = 1 ORDER BY Id ASC;

            IF @HubId IS NULL
                SELECT TOP 1 @HubId = Id FROM dbo.tbl_DeliveryHub WHERE Status = 1 AND Pincode = @ShippingPincode;
            IF @HubId IS NULL
                SELECT TOP 1 @HubId = Id FROM dbo.tbl_DeliveryHub WHERE Status = 1 ORDER BY Id ASC;

            DECLARE @NewOrderGuid UNIQUEIDENTIFIER = NEWID();
            DECLARE @OrderNum NVARCHAR(40) = N'VM-' + FORMAT(SYSUTCDATETIME(), 'yyyyMMdd') + N'-' + RIGHT(REPLACE(CAST(@NewOrderGuid AS NVARCHAR(36)), '-', ''), 6);

            INSERT INTO dbo.tbl_Order
            (
                PublicId, OrderNumber, UserId, AddressId, HubId, DeliveryPartnerId,
                ShippingName, ShippingPhone, ShippingAddress, ShippingCity, ShippingPincode,
                DeliverySlot, EtaMinutes, Subtotal, DiscountAmount, DeliveryFee, HandlingFee,
                TotalAmount, AdminCommissionTotal, ShopkeeperNetTotal,
                CouponCode, OrderStatus, PaymentMethod, PaymentStatus, Notes
            )
            VALUES
            (
                @NewOrderGuid, @OrderNum, @UserId, @AddressId, @HubId, @DeliveryPartnerId,
                @ShippingName, @ShippingPhone, @ShippingAddress, @ShippingCity, @ShippingPincode,
                ISNULL(@DeliverySlot, N'Express'), ISNULL(@EtaMinutes, 10), @Subtotal, @Discount, @DeliveryFee, @HandlingFee,
                @TotalAmount, @AdminCommissionTotal, @ShopkeeperNetTotal,
                UPPER(NULLIF(LTRIM(RTRIM(@CouponCode)), '')), N'Placed',
                ISNULL(@PaymentMethod, N'Razorpay'),
                CASE WHEN @PaymentMethod = N'COD' THEN N'Pending' ELSE N'Pending' END,
                @Notes
            );

            DECLARE @NewOrderId INT = CAST(SCOPE_IDENTITY() AS INT);

            INSERT INTO dbo.tbl_OrderItem (OrderId, ProductId, VariantId, ShopkeeperId, ProductTitle, VariantLabel, ProductImage, UnitPrice, Quantity, LineTotal, CommissionPercent, AdminCommissionAmount, ShopkeeperNetAmount, ItemStatus)
            SELECT @NewOrderId, ProductId, VariantId, ShopkeeperId, ProductTitle, VariantLabel, ProductImage, UnitPrice, Quantity, LineTotal, CommissionPercent, AdminCommissionAmount, ShopkeeperNetAmount, N'Placed'
            FROM @ParsedItems;

            -- Deduct stock where ProductId exists
            UPDATE p
            SET p.StockQuantity = CASE WHEN p.StockQuantity >= pi.Quantity THEN p.StockQuantity - pi.Quantity ELSE 0 END
            FROM dbo.tbl_Product p
            INNER JOIN @ParsedItems pi ON p.Id = pi.ProductId;

            INSERT INTO dbo.tbl_OrderStatusHistory (OrderId, OrderStatus, Remarks, UpdatedByUserId, UpdatedByRole)
            VALUES (@NewOrderId, N'Placed', N'Order placed on VillageMart.', @UserId, N'User');

            COMMIT TRANSACTION;

            SELECT CAST(1 AS BIT) AS Success, N'Order placed successfully.' AS Message, @NewOrderId AS Id, @NewOrderGuid AS PublicId, @OrderNum AS OrderNumber;
        END TRY
        BEGIN CATCH
            IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
            THROW;
        END CATCH
        RETURN;
    END

    IF @Action = 'UPDATESTATUS'
    BEGIN
        DECLARE @TargetOrderId INT = @OrderId;
        IF @TargetOrderId IS NULL AND @PublicId IS NOT NULL
            SELECT @TargetOrderId = Id FROM dbo.tbl_Order WHERE PublicId = @PublicId AND Status = 1;

        IF @TargetOrderId IS NULL OR NOT EXISTS (SELECT 1 FROM dbo.tbl_Order WHERE Id = @TargetOrderId AND Status = 1)
        BEGIN
            SELECT CAST(0 AS BIT) AS Success, N'Order not found.' AS Message, CAST(NULL AS INT) AS Id, CAST(NULL AS UNIQUEIDENTIFIER) AS PublicId, CAST(NULL AS NVARCHAR(40)) AS OrderNumber;
            RETURN;
        END

        BEGIN TRANSACTION;
        UPDATE dbo.tbl_Order
        SET OrderStatus       = @OrderStatus,
            DeliveryPartnerId = ISNULL(@DeliveryPartnerId, DeliveryPartnerId),
            EtaMinutes        = CASE WHEN @OrderStatus = N'Delivered' THEN 0 WHEN @OrderStatus = N'OutForDelivery' THEN 4 ELSE EtaMinutes END,
            DeliveredAt       = CASE WHEN @OrderStatus = N'Delivered' THEN SYSUTCDATETIME() ELSE DeliveredAt END,
            PaymentStatus     = CASE WHEN @OrderStatus = N'Delivered' AND PaymentMethod = N'COD' THEN N'Paid' ELSE PaymentStatus END,
            UpdatedAt         = SYSUTCDATETIME()
        WHERE Id = @TargetOrderId;

        UPDATE dbo.tbl_OrderItem SET ItemStatus = @OrderStatus WHERE OrderId = @TargetOrderId;

        INSERT INTO dbo.tbl_OrderStatusHistory (OrderId, OrderStatus, Remarks, UpdatedByUserId, UpdatedByRole)
        VALUES (@TargetOrderId, @OrderStatus, ISNULL(@Remarks, N'Order status updated to ' + @OrderStatus), @UpdatedByUserId, @UpdatedByRole);
        COMMIT TRANSACTION;

        SELECT CAST(1 AS BIT) AS Success, N'Order status updated to ' + @OrderStatus AS Message, Id, PublicId, OrderNumber
        FROM dbo.tbl_Order WHERE Id = @TargetOrderId;
        RETURN;
    END

    IF @Action = 'GETALL'
    BEGIN
        SET @PageNumber = CASE WHEN @PageNumber IS NULL OR @PageNumber < 1 THEN 1 ELSE @PageNumber END;
        SET @PageSize   = CASE WHEN @PageSize IS NULL OR @PageSize < 1 THEN 10 WHEN @PageSize > 100 THEN 100 ELSE @PageSize END;
        SET @Search     = NULLIF(LTRIM(RTRIM(@Search)), '');
        DECLARE @Offset INT = (@PageNumber - 1) * @PageSize;

        ;WITH FilteredOrders AS
        (
            SELECT
                o.Id, o.PublicId, o.OrderNumber, o.UserId, u.FullName AS CustomerName, u.Email AS CustomerEmail,
                o.ShippingName, o.ShippingPhone, o.ShippingAddress, o.ShippingCity, o.ShippingPincode,
                o.DeliverySlot, o.EtaMinutes, o.Subtotal, o.DiscountAmount, o.DeliveryFee, o.HandlingFee,
                o.TotalAmount, o.AdminCommissionTotal, o.ShopkeeperNetTotal,
                o.CouponCode, o.OrderStatus, o.PaymentMethod, o.PaymentStatus,
                o.DeliveryPartnerId, dp.FullName AS DeliveryPartnerName, dp.Phone AS DeliveryPartnerPhone,
                o.HubId, h.HubName, o.CreatedAt, o.UpdatedAt, o.DeliveredAt,
                (SELECT COUNT(*) FROM dbo.tbl_OrderItem oi WHERE oi.OrderId = o.Id) AS ItemCount
            FROM dbo.tbl_Order o
            INNER JOIN dbo.tbl_User u ON u.Id = o.UserId
            LEFT JOIN dbo.tbl_DeliveryPartner dp ON dp.Id = o.DeliveryPartnerId
            LEFT JOIN dbo.tbl_DeliveryHub h ON h.Id = o.HubId
            WHERE o.Status = 1
              AND (@UserId IS NULL OR o.UserId = @UserId)
              AND (@DeliveryPartnerId IS NULL OR o.DeliveryPartnerId = @DeliveryPartnerId)
              AND (@OrderStatus IS NULL OR o.OrderStatus = @OrderStatus)
              AND (@ShopkeeperId IS NULL OR EXISTS (SELECT 1 FROM dbo.tbl_OrderItem oi WHERE oi.OrderId = o.Id AND oi.ShopkeeperId = @ShopkeeperId))
              AND (@Search IS NULL OR o.OrderNumber LIKE '%' + @Search + '%' OR o.ShippingName LIKE '%' + @Search + '%' OR u.Email LIKE '%' + @Search + '%')
        ),
        CountedOrders AS
        (
            SELECT *, COUNT(*) OVER() AS TotalRecords FROM FilteredOrders
        )
        SELECT * FROM CountedOrders
        ORDER BY CreatedAt DESC
        OFFSET @Offset ROWS FETCH NEXT @PageSize ROWS ONLY;
        RETURN;
    END

    IF @Action = 'GETBYID'
    BEGIN
        SELECT
            o.*, u.FullName AS CustomerName, u.Email AS CustomerEmail,
            dp.FullName AS DeliveryPartnerName, dp.Phone AS DeliveryPartnerPhone,
            h.HubName, 1 AS TotalRecords
        FROM dbo.tbl_Order o
        INNER JOIN dbo.tbl_User u ON u.Id = o.UserId
        LEFT JOIN dbo.tbl_DeliveryPartner dp ON dp.Id = o.DeliveryPartnerId
        LEFT JOIN dbo.tbl_DeliveryHub h ON h.Id = o.HubId
        WHERE ((@PublicId IS NOT NULL AND o.PublicId = @PublicId) OR (@OrderId IS NOT NULL AND o.Id = @OrderId))
          AND o.Status = 1;
        RETURN;
    END
END;
GO

/* ----------------------------------------------------------------------------
   8.9 sp_managePayment (Razorpay Order + Verification + Payment History CTE)
   ---------------------------------------------------------------------------- */
CREATE OR ALTER PROCEDURE dbo.sp_managePayment
(
    @Action            NVARCHAR(50),
    @OrderId           INT = NULL,
    @UserId            INT = NULL,
    @Amount            DECIMAL(10,2) = NULL,
    @Currency          VARCHAR(10) = 'INR',
    @PaymentMethod     NVARCHAR(30) = N'Razorpay',
    @RazorpayOrderId   NVARCHAR(120) = NULL,
    @RazorpayPaymentId NVARCHAR(120) = NULL,
    @RazorpaySignature NVARCHAR(300) = NULL,
    @FailureReason     NVARCHAR(500) = NULL,
    @PayloadJson       NVARCHAR(MAX) = NULL,
    @PageNumber        INT = 1,
    @PageSize          INT = 10
)
AS
BEGIN
    SET NOCOUNT ON;
    SET @Action = UPPER(LTRIM(RTRIM(ISNULL(@Action, ''))));

    IF @Action = 'CREATEPAYMENT'
    BEGIN
        DECLARE @NewPayGuid UNIQUEIDENTIFIER = NEWID();
        INSERT INTO dbo.tbl_Payment (PublicId, OrderId, UserId, Amount, Currency, PaymentMethod, RazorpayOrderId, PaymentStatus, PayloadJson)
        VALUES (@NewPayGuid, @OrderId, @UserId, @Amount, ISNULL(@Currency, 'INR'), ISNULL(@PaymentMethod, N'Razorpay'), @RazorpayOrderId, N'Created', @PayloadJson);

        SELECT CAST(1 AS BIT) AS Success, N'Payment initiated.' AS Message, CAST(SCOPE_IDENTITY() AS INT) AS Id, @NewPayGuid AS PublicId;
        RETURN;
    END

    IF @Action = 'VERIFYPAYMENT'
    BEGIN
        BEGIN TRANSACTION;
        UPDATE dbo.tbl_Payment
        SET RazorpayPaymentId = @RazorpayPaymentId,
            RazorpaySignature = @RazorpaySignature,
            PaymentStatus     = N'Paid',
            PayloadJson       = ISNULL(@PayloadJson, PayloadJson),
            UpdatedAt         = SYSUTCDATETIME()
        WHERE RazorpayOrderId = @RazorpayOrderId;

        DECLARE @PayOrderId INT = (SELECT TOP 1 OrderId FROM dbo.tbl_Payment WHERE RazorpayOrderId = @RazorpayOrderId);
        IF @PayOrderId IS NOT NULL
        BEGIN
            UPDATE dbo.tbl_Order SET PaymentStatus = N'Paid', OrderStatus = CASE WHEN OrderStatus = N'Placed' THEN N'Confirmed' ELSE OrderStatus END, UpdatedAt = SYSUTCDATETIME()
            WHERE Id = @PayOrderId;

            INSERT INTO dbo.tbl_OrderStatusHistory (OrderId, OrderStatus, Remarks, UpdatedByUserId, UpdatedByRole)
            VALUES (@PayOrderId, N'Confirmed', N'Razorpay payment verified (' + @RazorpayPaymentId + N').', @UserId, N'System');
        END
        COMMIT TRANSACTION;

        SELECT CAST(1 AS BIT) AS Success, N'Payment verified successfully.' AS Message, @PayOrderId AS Id;
        RETURN;
    END

    IF @Action = 'FAILPAYMENT'
    BEGIN
        UPDATE dbo.tbl_Payment
        SET PaymentStatus = N'Failed', FailureReason = @FailureReason, UpdatedAt = SYSUTCDATETIME()
        WHERE RazorpayOrderId = @RazorpayOrderId;

        UPDATE dbo.tbl_Order
        SET PaymentStatus = N'Failed', UpdatedAt = SYSUTCDATETIME()
        WHERE Id = (SELECT TOP 1 OrderId FROM dbo.tbl_Payment WHERE RazorpayOrderId = @RazorpayOrderId);

        SELECT CAST(1 AS BIT) AS Success, N'Payment failure recorded.' AS Message, CAST(NULL AS INT) AS Id;
        RETURN;
    END

    IF @Action = 'GETALL'
    BEGIN
        SET @PageNumber = CASE WHEN @PageNumber IS NULL OR @PageNumber < 1 THEN 1 ELSE @PageNumber END;
        SET @PageSize   = CASE WHEN @PageSize IS NULL OR @PageSize < 1 THEN 10 WHEN @PageSize > 100 THEN 100 ELSE @PageSize END;
        DECLARE @Offset INT = (@PageNumber - 1) * @PageSize;

        ;WITH PaymentRows AS
        (
            SELECT p.Id AS NumericId, p.PublicId AS Id, p.OrderId, o.OrderNumber, p.UserId, u.FullName AS CustomerName,
                   p.Amount, p.Currency, p.PaymentMethod, p.RazorpayOrderId, p.RazorpayPaymentId,
                   p.PaymentStatus, p.FailureReason, p.CreatedAt
            FROM dbo.tbl_Payment p
            INNER JOIN dbo.tbl_Order o ON o.Id = p.OrderId
            INNER JOIN dbo.tbl_User u ON u.Id = p.UserId
            WHERE (@UserId IS NULL OR p.UserId = @UserId)
              AND (@OrderId IS NULL OR p.OrderId = @OrderId)
        ),
        CountedPayments AS
        (
            SELECT *, COUNT(*) OVER() AS TotalRecords FROM PaymentRows
        )
        SELECT * FROM CountedPayments
        ORDER BY CreatedAt DESC
        OFFSET @Offset ROWS FETCH NEXT @PageSize ROWS ONLY;
        RETURN;
    END
END;
GO

/* ----------------------------------------------------------------------------
   8.10 sp_manageNotification (CTE + Unread Count + Mark Read)
   ---------------------------------------------------------------------------- */
CREATE OR ALTER PROCEDURE dbo.sp_manageNotification
(
    @Action      NVARCHAR(50),
    @Id          BIGINT = NULL,
    @UserId      INT = NULL,
    @Title       NVARCHAR(200) = NULL,
    @Message     NVARCHAR(1000) = NULL,
    @DataJson    NVARCHAR(MAX) = NULL,
    @Channel     VARCHAR(20) = 'web',
    @Category    VARCHAR(30) = 'order',
    @ActionUrl   NVARCHAR(300) = NULL,
    @ReferenceId NVARCHAR(100) = NULL,
    @PageNumber  INT = 1,
    @PageSize    INT = 20
)
AS
BEGIN
    SET NOCOUNT ON;
    SET @Action = UPPER(LTRIM(RTRIM(ISNULL(@Action, ''))));

    IF @Action = 'INSERT'
    BEGIN
        INSERT INTO dbo.tbl_Notification (UserId, Title, Message, DataJson, Channel, Category, ActionUrl, ReferenceId)
        VALUES (@UserId, @Title, @Message, @DataJson, ISNULL(@Channel, 'web'), ISNULL(@Category, 'order'), @ActionUrl, @ReferenceId);
        SELECT CAST(1 AS BIT) AS Success, N'Notification saved.' AS Message, CAST(SCOPE_IDENTITY() AS BIGINT) AS Id;
        RETURN;
    END

    IF @Action = 'GETALL'
    BEGIN
        SET @PageNumber = CASE WHEN @PageNumber IS NULL OR @PageNumber < 1 THEN 1 ELSE @PageNumber END;
        SET @PageSize   = CASE WHEN @PageSize IS NULL OR @PageSize < 1 THEN 20 WHEN @PageSize > 100 THEN 100 ELSE @PageSize END;
        DECLARE @Offset INT = (@PageNumber - 1) * @PageSize;

        ;WITH UserNotifs AS
        (
            SELECT Id, UserId, Title, Message, DataJson, Channel, Category, ActionUrl, ReferenceId, IsRead, CreatedAt, ReadAt
            FROM dbo.tbl_Notification
            WHERE UserId = @UserId
        ),
        CountedNotifs AS
        (
            SELECT *, COUNT(*) OVER() AS TotalRecords FROM UserNotifs
        )
        SELECT * FROM CountedNotifs
        ORDER BY CreatedAt DESC
        OFFSET @Offset ROWS FETCH NEXT @PageSize ROWS ONLY;
        RETURN;
    END

    IF @Action = 'MARKREAD'
    BEGIN
        UPDATE dbo.tbl_Notification
        SET IsRead = 1, ReadAt = SYSUTCDATETIME()
        WHERE UserId = @UserId AND (@Id IS NULL OR Id = @Id) AND IsRead = 0;
        SELECT CAST(1 AS BIT) AS Success, N'Marked as read.' AS Message, CAST(ISNULL(@Id, 0) AS BIGINT) AS Id;
        RETURN;
    END

    IF @Action = 'BROADCASTOFFER'
    BEGIN
        INSERT INTO dbo.tbl_Notification (UserId, Title, Message, DataJson, Channel, Category, ActionUrl, ReferenceId)
        SELECT u.Id, @Title, @Message, @DataJson, ISNULL(@Channel, 'web'), ISNULL(@Category, 'offer'), ISNULL(@ActionUrl, '/shop'), @ReferenceId
        FROM dbo.tbl_User u
        WHERE u.Status = 1;

        SELECT DISTINCT u.Id AS UserId
        FROM dbo.tbl_User u
        INNER JOIN dbo.tbl_UserDeviceToken t ON t.UserId = u.Id AND t.IsActive = 1
        WHERE u.Status = 1;
        RETURN;
    END
END;
GO

/* ----------------------------------------------------------------------------
   8.11 sp_manageAdmin (Admin User Management, Delivery Partners, Dashboard CTE)
   ---------------------------------------------------------------------------- */
CREATE OR ALTER PROCEDURE dbo.sp_manageAdmin
(
    @Action     NVARCHAR(50),
    @UserId     INT = NULL,
    @RoleName   NVARCHAR(50) = NULL,
    @Status     BIT = NULL,
    @PageNumber INT = 1,
    @PageSize   INT = 10,
    @Search     NVARCHAR(200) = NULL
)
AS
BEGIN
    SET NOCOUNT ON;
    SET @Action = UPPER(LTRIM(RTRIM(ISNULL(@Action, ''))));

    IF @Action = 'GETDASHBOARD'
    BEGIN
        SELECT * FROM dbo.fn_GetAdminOverviewStats();
        RETURN;
    END

    IF @Action = 'GETUSERS'
    BEGIN
        SET @PageNumber = CASE WHEN @PageNumber IS NULL OR @PageNumber < 1 THEN 1 ELSE @PageNumber END;
        SET @PageSize   = CASE WHEN @PageSize IS NULL OR @PageSize < 1 THEN 10 WHEN @PageSize > 100 THEN 100 ELSE @PageSize END;
        SET @Search     = NULLIF(LTRIM(RTRIM(@Search)), '');
        DECLARE @Offset INT = (@PageNumber - 1) * @PageSize;

        ;WITH UserRows AS
        (
            SELECT
                u.Id, u.PublicId, u.FullName, u.Email, u.PhoneNumber, u.UserProfile,
                u.RoleId, r.Name AS RoleName, u.Status, u.LastLoginAt, u.CreatedAt,
                s.ShopName, s.ApprovalStatus AS ShopApprovalStatus,
                (SELECT COUNT(*) FROM dbo.tbl_Order o WHERE o.UserId = u.Id AND o.Status = 1) AS TotalOrders
            FROM dbo.tbl_User u
            INNER JOIN dbo.tbl_Role r ON r.Id = u.RoleId
            LEFT JOIN dbo.tbl_Shopkeeper s ON s.UserId = u.Id AND s.Status = 1
            WHERE (@RoleName IS NULL OR r.Name = @RoleName)
              AND (@Status IS NULL OR u.Status = @Status)
              AND (@Search IS NULL OR u.FullName LIKE '%' + @Search + '%' OR u.Email LIKE '%' + @Search + '%')
        ),
        CountedUsers AS
        (
            SELECT *, COUNT(*) OVER() AS TotalRecords FROM UserRows
        )
        SELECT * FROM CountedUsers
        ORDER BY CreatedAt DESC
        OFFSET @Offset ROWS FETCH NEXT @PageSize ROWS ONLY;
        RETURN;
    END

    IF @Action = 'TOGGLEUSERSTATUS'
    BEGIN
        UPDATE dbo.tbl_User
        SET Status = ISNULL(@Status, CASE WHEN Status = 1 THEN 0 ELSE 1 END), UpdatedAt = GETUTCDATE()
        WHERE Id = @UserId;
        SELECT CAST(1 AS BIT) AS Success, N'User status updated.' AS Message, @UserId AS Id;
        RETURN;
    END

    IF @Action = 'UPDATEROLE'
    BEGIN
        DECLARE @TargetRoleId INT = (SELECT Id FROM dbo.tbl_Role WHERE Name = @RoleName AND Status = 1);
        IF @TargetRoleId IS NULL
        BEGIN
            SELECT CAST(0 AS BIT) AS Success, N'Invalid role name.' AS Message, CAST(NULL AS INT) AS Id;
            RETURN;
        END
        UPDATE dbo.tbl_User SET RoleId = @TargetRoleId, UpdatedAt = GETUTCDATE() WHERE Id = @UserId;
        SELECT CAST(1 AS BIT) AS Success, N'User role updated.' AS Message, @UserId AS Id;
        RETURN;
    END

    IF @Action = 'GETDELIVERYPARTNERS'
    BEGIN
        ;WITH PartnerRows AS
        (
            SELECT dp.Id, dp.PublicId, dp.UserId, dp.FullName, dp.Phone, dp.Email, dp.VehicleType, dp.VehicleNumber,
                   dp.HubId, h.HubName, dp.IsAvailable, dp.IsVerified, dp.Rating, dp.Status, dp.CreatedAt,
                   (SELECT COUNT(*) FROM dbo.tbl_Order o WHERE o.DeliveryPartnerId = dp.Id AND o.OrderStatus NOT IN (N'Delivered', N'Cancelled')) AS ActiveDeliveries
            FROM dbo.tbl_DeliveryPartner dp
            LEFT JOIN dbo.tbl_DeliveryHub h ON h.Id = dp.HubId
            WHERE dp.Status = 1
        )
        SELECT *, COUNT(*) OVER() AS TotalRecords FROM PartnerRows ORDER BY Id ASC;
        RETURN;
    END

    IF @Action = 'GETCOMMISSIONS'
    BEGIN
        SET @PageNumber = CASE WHEN @PageNumber IS NULL OR @PageNumber < 1 THEN 1 ELSE @PageNumber END;
        SET @PageSize   = CASE WHEN @PageSize IS NULL OR @PageSize < 1 THEN 20 WHEN @PageSize > 100 THEN 100 ELSE @PageSize END;
        SET @Search     = NULLIF(LTRIM(RTRIM(@Search)), '');
        DECLARE @CommOffset INT = (@PageNumber - 1) * @PageSize;

        ;WITH CommissionRows AS
        (
            SELECT
                oi.Id AS OrderItemId,
                o.Id AS OrderId,
                o.OrderNumber,
                o.OrderStatus,
                o.PaymentStatus,
                oi.ShopkeeperId,
                ISNULL(s.ShopName, N'VillageMart Direct') AS ShopName,
                oi.ProductTitle,
                oi.Quantity,
                oi.UnitPrice,
                oi.LineTotal,
                oi.CommissionPercent,
                oi.AdminCommissionAmount,
                oi.ShopkeeperNetAmount,
                o.CreatedAt
            FROM dbo.tbl_OrderItem oi
            INNER JOIN dbo.tbl_Order o ON o.Id = oi.OrderId
            LEFT JOIN dbo.tbl_Shopkeeper s ON s.Id = oi.ShopkeeperId
            WHERE o.Status = 1
              AND o.OrderStatus <> N'Cancelled'
              AND (@Search IS NULL OR o.OrderNumber LIKE '%' + @Search + '%' OR oi.ProductTitle LIKE '%' + @Search + '%' OR s.ShopName LIKE '%' + @Search + '%')
        ),
        CountedCommissions AS
        (
            SELECT *, COUNT(*) OVER() AS TotalRecords FROM CommissionRows
        )
        SELECT * FROM CountedCommissions
        ORDER BY CreatedAt DESC, OrderItemId DESC
        OFFSET @CommOffset ROWS FETCH NEXT @PageSize ROWS ONLY;
        RETURN;
    END
END;
GO
