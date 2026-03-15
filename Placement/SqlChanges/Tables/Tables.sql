
GO
DROP TABLE IF EXISTS Modules
GO
CREATE TABLE Modules (
    Id BIGINT IDENTITY(1,1) PRIMARY KEY,
    Name VARCHAR(255) NOT NULL,
    Description VARCHAR(500),
    Status VARCHAR(50),
    IsDeleted BIT DEFAULT 0,
    CreatedOn DATETIME2(7) DEFAULT GETUTCDATE(),
    CreatedBy BIGINT NULL,
    ModifiedOn DATETIME2(7) NULL,
    ModifiedBy BIGINT NULL,
    CONSTRAINT UK_Modules_Name UNIQUE(Name)
);

GO
DROP TABLE IF EXISTS Roles
GO
CREATE TABLE Roles (
    Id BIGINT IDENTITY(1,1) PRIMARY KEY,
    Name VARCHAR(255) NOT NULL,
    Description VARCHAR(500),
    Permissions VARCHAR(MAX), 
    ModuleId BIGINT, 
    Status VARCHAR(50),
    IsDeleted BIT DEFAULT 0,
    CreatedOn DATETIME2(7) DEFAULT GETUTCDATE(),
    CreatedBy BIGINT NULL,
    ModifiedOn DATETIME2(7) NULL,
    ModifiedBy BIGINT NULL,
    CONSTRAINT UK_Roles_Name UNIQUE(Name),
     CONSTRAINT FK_Modules FOREIGN KEY (ModuleId) REFERENCES Modules(Id),
);

GO
DROP TABLE IF EXISTS UserProfile
GO
CREATE TABLE UserProfile (
    Id BIGINT IDENTITY(1000,1) PRIMARY KEY,
    Email VARCHAR(100) NOT NULL,
    Password VARCHAR(255) NOT NULL, 
    Name VARCHAR(100) NOT NULL,
    Phone VARCHAR(20),
    RoleId BIGINT NULL,
    AddressLine1 VARCHAR(MAX),
    AddressLine2 VARCHAR(MAX),
    City VARCHAR(200),
    State VARCHAR(200),
    Country VARCHAR(200),
    ZipCode VARCHAR(200),
    IsAdmin BIT DEFAULT 0,
    IsActive BIT DEFAULT 1,
    IsLocked BIT DEFAULT 0,
    IsDeleted BIT DEFAULT 0,
    CreatedOn DATETIME2(7) DEFAULT GETUTCDATE(),
    CreatedBy BIGINT NULL,
    ModifiedOn DATETIME2(7) NULL,
    ModifiedBy BIGINT NULL,
    ProfilePic VARCHAR(MAX),
    EmployeeId VARCHAR(200),
    LastLoginDate DATETIME2(7) NULL,
    CONSTRAINT UK_UserProfile_Email UNIQUE(Email),
    CONSTRAINT UK_UserProfile_EmployeeId UNIQUE(EmployeeId),
    CONSTRAINT FK_UserProfile_Role FOREIGN KEY (RoleId) REFERENCES Roles(Id),
);

GO
DROP TABLE IF EXISTS Supplier
GO
CREATE TABLE Supplier (
    Id BIGINT IDENTITY(1,1) PRIMARY KEY,
    CompanyName VARCHAR(255) NOT NULL,
    ContactPerson VARCHAR(255),
    Email VARCHAR(255),
    PhoneNumber VARCHAR(20),
    AddressLine1 VARCHAR(MAX),
    AddressLine2 VARCHAR(MAX),
    City VARCHAR(200),
    State VARCHAR(200),
    Country VARCHAR(200),
    ZipCode VARCHAR(200),
    PaymentType VARCHAR(100),
    Status VARCHAR(50),
    IsDeleted BIT DEFAULT 0,
    CreatedOn DATETIME2(7) DEFAULT GETUTCDATE(),
    CreatedBy BIGINT NULL,
    ModifiedOn DATETIME2(7) NULL,
    ModifiedBy BIGINT NULL,
    CONSTRAINT FK_Supplier_CreatedBy FOREIGN KEY (CreatedBy) REFERENCES UserProfile(Id)
);

GO
DROP TABLE IF EXISTS Products
GO
CREATE TABLE Products (
    Id BIGINT IDENTITY(1,1) PRIMARY KEY,
    Name VARCHAR(255) NOT NULL,
    TherapeuticArea VARCHAR(255),
    SKU VARCHAR(255) NOT NULL,
    DosageForm VARCHAR(255),
    Strength VARCHAR(255),
    Status VARCHAR(50),
    PurchaseRate DECIMAL(10,2) NOT NULL,
    RetailPrice DECIMAL(10,2) NOT NULL,
    MRP DECIMAL(10,2) NOT NULL,
    LowStockAlertThreshold INT DEFAULT 10,
    Description VARCHAR(MAX),
    IsDeleted BIT DEFAULT 0,
    CreatedOn DATETIME2(7) DEFAULT GETUTCDATE(),
    CreatedBy BIGINT NULL,
    ModifiedOn DATETIME2(7) NULL,
    ModifiedBy BIGINT NULL,
    CONSTRAINT UK_Products_SKU UNIQUE(SKU),
    CONSTRAINT FK_Products_CreatedBy FOREIGN KEY (CreatedBy) REFERENCES UserProfile(Id)
);


GO
DROP TABLE IF EXISTS UserOTP
GO

CREATE TABLE UserOTP (
    Id BIGINT IDENTITY(1,1) PRIMARY KEY,         
    UserId BIGINT NOT NULL,                    
    Email VARCHAR(100) NOT NULL,                 
    OTP VARCHAR(10) NOT NULL,                  
    ExpiredAt DATETIME2(7) NOT NULL,          
    CreatedOn DATETIME2(7) NOT NULL DEFAULT GETUTCDATE(),  
    CreatedBy VARCHAR(100) NULL,                             
    ModifiedOn DATETIME2(7) NULL,                          
    ModifiedBy VARCHAR(100) NULL                      
);

GO
DROP TABLE IF EXISTS EmailTemplate
GO

CREATE TABLE EmailTemplate (
    Id BIGINT IDENTITY(1,1) PRIMARY KEY,
    Type VARCHAR(20)  NOT NULL,
    Subject VARCHAR(400) NOT NULL,
    Body NVARCHAR(MAX) NOT NULL,
    Fields VARCHAR(500),
    CreatedOn DATETIME DEFAULT GETDATE(),
    CreatedBy BIGINT NULL,
    ModifiedOn DATETIME2(6) NULL,
    ModifiedBy BIGINT NULL,
);

GO
DROP TABLE IF EXISTS Settings
GO

CREATE TABLE Settings (
    Id BIGINT IDENTITY(1,1) PRIMARY KEY,
    CompanyName VARCHAR(255) NOT NULL,
    ContactPersonName VARCHAR(255), 
    ContactEmail VARCHAR(255),
    ContactNo VARCHAR(20),
    SupportEmail VARCHAR(255),
    SupportContactNo VARCHAR(20),
    Logo VARCHAR(MAX),
    AddressLine1 VARCHAR(MAX),
    AddressLine2 VARCHAR(MAX),
    City VARCHAR(200),
    State VARCHAR(200),
    Country VARCHAR(200),
    ZipCode VARCHAR(200),
    IsDeleted BIT DEFAULT 0,
    CreatedOn DATETIME2(7) DEFAULT GETUTCDATE(),
    CreatedBy BIGINT NULL,
    ModifiedOn DATETIME2(7) NULL,
    ModifiedBy BIGINT NULL,
    CONSTRAINT FK_Settings_CreatedBy FOREIGN KEY (CreatedBy) REFERENCES UserProfile(Id)
);

GO
DROP TABLE IF EXISTS Stock
GO

CREATE TABLE Stock (
    Id BIGINT IDENTITY(1,1) PRIMARY KEY,
    ProductId BIGINT NOT NULL, 
    SupplierId BIGINT NOT NULL, 
    BatchNumber VARCHAR(255) NOT NULL,
    UOM VARCHAR(50), 
    Quantity BIGINT NOT NULL DEFAULT 0,
    ItemQuantity BIGINT DEFAULT 0, 
    WayofSale VARCHAR(50),
    Location VARCHAR(255),
    MFD DATE NOT NULL,
    ExpiredDate DATE NOT NULL,
    IsExpired AS (CASE WHEN ExpiredDate < GETDATE() THEN 1 ELSE 0 END),
    DaysToExpiry AS (DATEDIFF(DAY, GETDATE(), ExpiredDate)),
    Description VARCHAR(MAX),
    IsDeleted BIT DEFAULT 0,
    CreatedOn DATETIME2(7) DEFAULT GETUTCDATE(),
    CreatedBy BIGINT NULL,
    ModifiedOn DATETIME2(7) NULL,
    ModifiedBy BIGINT NULL,
    CONSTRAINT FK_Stock_Product FOREIGN KEY (ProductId) REFERENCES Products(Id),
    CONSTRAINT FK_Stock_Supplier FOREIGN KEY (SupplierId) REFERENCES Supplier(Id),
    CONSTRAINT FK_Stock_CreatedBy FOREIGN KEY (CreatedBy) REFERENCES UserProfile(Id)
);

GO
DROP TABLE IF EXISTS Orders
GO

CREATE TABLE Orders (
    Id BIGINT IDENTITY(1,1) PRIMARY KEY,
    CustomerName VARCHAR(255) NOT NULL, 
    OrderDate DATETIME2(7) DEFAULT GETUTCDATE(),
    PrescriptionStatus VARCHAR(50) ,
    PhoneNumber VARCHAR(20) NOT NULL,
    AddressLine1 VARCHAR(MAX),
    AddressLine2 VARCHAR(MAX),
    City VARCHAR(200),
    State VARCHAR(200),
    Country VARCHAR(200),
    ZipCode VARCHAR(200),
    TotalAmount DECIMAL(15,2) NOT NULL DEFAULT 0, 
    PaymentStatus VARCHAR(50) ,
    PaymentMethod VARCHAR(50),
    PaymentDate DATETIME2(7) NULL,
    DeliveryType VARCHAR(50) ,
    DeliveryStatus VARCHAR(50) ,
    DeliveryPerson VARCHAR(255),
    DeliveryDate DATETIME2(7) NULL,
    DeliveryProof VARCHAR(MAX),
	Items VARCHAR(MAX),
    Prescription VARCHAR(MAX), 
    Notes VARCHAR(MAX),
    IsDeleted BIT DEFAULT 0,
    CreatedOn DATETIME2(7) DEFAULT GETUTCDATE(),
    CreatedBy BIGINT NULL,
    ModifiedOn DATETIME2(7) NULL,
    ModifiedBy BIGINT NULL,
    CONSTRAINT FK_Orders_CreatedBy FOREIGN KEY (CreatedBy) REFERENCES UserProfile(Id)
);

ALTER TABLE Roles
ALTER COLUMN ModuleId VARCHAR(MAX);

ALTER TABLE Roles
DROP CONSTRAINT FK_Modules;

ALTER TABLE Products
DROP COLUMN PurchaseRate, RetailPrice, MRP, Name;

ALTER TABLE Products
ADD 
    BrandName VARCHAR(255) NULL,
    CombinationName VARCHAR(255) NULL;


	ALTER TABLE Stock
ADD 
     PurchaseRate DECIMAL(10,2) ,
    RetailPrice DECIMAL(10,2) ,
    MRP DECIMAL(10,2) 

	
GO
DROP TABLE IF EXISTS Notification
GO

CREATE TABLE Notification (
    Id BIGINT IDENTITY(1,1) PRIMARY KEY,
    UserId BIGINT NULL, 
    Title NVARCHAR(255) NOT NULL,
    Message NVARCHAR(MAX) NOT NULL,
    NotificationType VARCHAR(50) NOT NULL,
    ReferenceId BIGINT NULL,
    EntityType VARCHAR(50) NULL, 
    IsRead BIT  DEFAULT 0,
    IsDeleted BIT DEFAULT 0,
    CreatedOn DATETIME2(7) DEFAULT GETUTCDATE(),
    CreatedBy BIGINT NULL,
    ModifiedOn DATETIME2(7) NULL,
    ModifiedBy BIGINT NULL,
);

	ALTER TABLE Supplier
ADD 
         AlternativePhoneNumber VARCHAR(20)

		 ALTER TABLE Products
ADD 
		     ProductImage VARCHAR(MAX)

			 ALTER TABLE Orders ALTER COLUMN OrderDate DATE NOT NULL ;
ALTER TABLE Orders ALTER COLUMN PaymentDate DATE NULL;
ALTER TABLE Orders ALTER COLUMN DeliveryDate DATE NULL;


GO
DROP TABLE IF EXISTS Discount
GO

CREATE TABLE Discount (
    Id BIGINT IDENTITY(1,1) PRIMARY KEY,
    DiscountName VARCHAR(255) NOT NULL,
    DiscountCode VARCHAR(255) NOT NULL,
    DiscountType VARCHAR(100) NOT NULL,
    StartDate DATE NOT NULL,
    EndDate DATE NULL,
    IsActive BIT DEFAULT 1,
    DiscountAmount DECIMAL(10,2) NOT NULL,
    DiscountFor VARCHAR(100) NOT NULL,
    IsDeleted BIT DEFAULT 0,
    CreatedOn DATETIME2(7) DEFAULT GETUTCDATE(),
    CreatedBy BIGINT NULL,
    ModifiedOn DATETIME2(7) NULL,
    ModifiedBy BIGINT NULL,
    CONSTRAINT UK_Discount_DiscountCode UNIQUE (DiscountCode),
);

GO
DROP TABLE IF EXISTS DiscountForProducts
GO

CREATE TABLE DiscountForProducts (
    Id BIGINT IDENTITY(1,1) PRIMARY KEY,
    DiscountId BIGINT NOT NULL,
    ProductId BIGINT NOT NULL,
    ProductName VARCHAR(Max) NOT NULL,
	IsDeleted BIT DEFAULT 0,
    CreatedOn DATETIME2(7) DEFAULT GETUTCDATE(),
    CreatedBy BIGINT NULL,
    ModifiedOn DATETIME2(7) NULL,
    ModifiedBy BIGINT NULL,
    CONSTRAINT FK_DiscountForProducts_Discount FOREIGN KEY (DiscountId) REFERENCES Discount(Id),
    CONSTRAINT FK_DiscountForProducts_Product FOREIGN KEY (ProductId) REFERENCES Products(Id)
);

ALTER TABLE Discount
ADD 
    DosageForm VARCHAR(200)

	ALTER TABLE UserProfile
ADD LoginType VARCHAR(50);

GO
DROP TABLE IF EXISTS Pharmacy
GO

CREATE TABLE Pharmacy (
    Id BIGINT IDENTITY(1,1) PRIMARY KEY,
    PharmacyName VARCHAR(255) NOT NULL,
    OwnerName VARCHAR(255) NOT NULL,
    DrugLicense VARCHAR(MAX) NOT NULL,   
    ContactNumber VARCHAR(20) NOT NULL,
    Email VARCHAR(100) NOT NULL,
    Password VARCHAR(255) NOT NULL, 
    IsActive BIT DEFAULT 1,
    IsDeleted BIT DEFAULT 0,
    CreatedOn DATETIME2(7) DEFAULT GETUTCDATE(),
    CreatedBy BIGINT NULL,
    ModifiedOn DATETIME2(7) NULL,
    ModifiedBy BIGINT NULL,
);

ALTER TABLE UserProfile
DROP COLUMN LoginType;

GO
DROP TABLE IF EXISTS MyOrders
GO

CREATE TABLE MyOrders (
    Id BIGINT IDENTITY(1,1) PRIMARY KEY,
    OrderStatus VARCHAR(255) NOT NULL,
    PaymentStatus VARCHAR(255) NOT NULL,              
    PaymentMethod VARCHAR(255) NOT NULL,                    
    TotalItems INT DEFAULT 0,                 
    TotalAmount DECIMAL(10,2) NULL,
    DiscountAmount DECIMAL(10,2) NULL,            
    ShippingCharge DECIMAL(10,2) NULL,                       
    PharmacyId BIGINT NOT NULL,
	AgencyId BIGINT NOT NULL,
	Address VARCHAR(255) NULL,
	OrderPlacedAt DATETIME2(7) NULL,
	DeliveredAt DATETIME2(7) NULL,
    IsDeleted BIT DEFAULT 0,
    CreatedOn DATETIME2(7) DEFAULT GETUTCDATE(),
    CreatedBy BIGINT NULL,
    ModifiedOn DATETIME2(7) NULL,
    ModifiedBy BIGINT NULL
);

GO
DROP TABLE IF EXISTS MyOrderProducts
GO

CREATE TABLE MyOrderProducts (
    Id BIGINT IDENTITY(1,1) PRIMARY KEY,
    OrderId BIGINT NOT NULL,
    ProductId BIGINT NOT NULL,              
    Quantity INT DEFAULT 0,                    
    ItemQuantity INT DEFAULT 0,                 
    OriginalPrice DECIMAL(10,2) NULL,
    DiscountedPrice DECIMAL(10,2) NULL,            
    DiscountType VARCHAR(100) NOT NULL,
    Rating DECIMAL(3,2) NULL,
    IsDeleted BIT DEFAULT 0,
    CreatedOn DATETIME2(7) DEFAULT GETUTCDATE(),
    CreatedBy BIGINT NULL,
    ModifiedOn DATETIME2(7) NULL,
    ModifiedBy BIGINT NULL,
	CONSTRAINT FK_MyOrderProducts_MyOrders FOREIGN KEY (OrderId) REFERENCES MyOrders(Id),
    CONSTRAINT FK_MyOrderProducts_Product FOREIGN KEY (ProductId) REFERENCES Products(Id)
);

	ALTER TABLE MyOrders
	ADD OrderCartId BIGINT,
		DiscountId BIGINT;

		ALTER TABLE Products
	ADD Rating DECIMAL(3,2),
		WishList BIT DEFAULT 0,
		TotalReviews INT DEFAULT 0;

		ALTER TABLE Products
	ADD DiscountedPrice DECIMAL(3,2),
		DiscountId BIGINT;

		ALTER TABLE Products
	    ALTER COLUMN Rating DECIMAL(10,2);        
		ALTER TABLE Products
		ALTER COLUMN DiscountedPrice DECIMAL(10,2); 
		ALTER TABLE Products
ADD CONSTRAINT FK_Products_Discount
FOREIGN KEY (DiscountId) REFERENCES Discount(Id);

ALTER TABLE Products
ADD SupplierId BIGINT NULL;

GO
DROP TABLE IF EXISTS ProductReviews
GO

CREATE TABLE ProductReviews (
    Id BIGINT IDENTITY(1,1) PRIMARY KEY,
    ProductId BIGINT NOT NULL,             
    PharmacyId BIGINT NOT NULL,            
    Rating DECIMAL(10,2) NOT NULL,           
    Comment VARCHAR(MAX) NULL,  
	ReviewDate DATETIME2(7) NULL,
    IsDeleted BIT DEFAULT 0,
    CreatedOn DATETIME2(7) DEFAULT GETUTCDATE(),
    CreatedBy BIGINT NULL,
    ModifiedOn DATETIME2(7) NULL,
    ModifiedBy BIGINT NULL,
	CONSTRAINT FK_ProductReviews_Pharmacy FOREIGN KEY (PharmacyId) REFERENCES Pharmacy(Id),
    CONSTRAINT FK_ProductReviews_Product FOREIGN KEY (ProductId) REFERENCES Products(Id)
);


ALTER TABLE Stock
ADD IsReadyToSale BIT NOT NULL DEFAULT 0;


GO
DROP TABLE IF EXISTS JoinAgency
GO

CREATE TABLE JoinAgency (
    Id BIGINT IDENTITY(1,1) PRIMARY KEY,
    AgencyId BIGINT NOT NULL,             
    PharmacyId BIGINT NOT NULL,            
    Note VARCHAR(255) NULL,  
    Reason VARCHAR(255) NULL,            
    Status VARCHAR(50) NULL,
	PreviousStatus VARCHAR(50) NULL,
	NewStatus VARCHAR(50) NULL,
	RequestedAt DATETIME2(7) NULL,
	LeftAt DATETIME2(7) NULL,
    IsDeleted BIT DEFAULT 0,
    CreatedOn DATETIME2(7) DEFAULT GETUTCDATE(),
    CreatedBy BIGINT NULL,
    ModifiedOn DATETIME2(7) NULL,
    ModifiedBy BIGINT NULL,
	CONSTRAINT FK_JoinAgency_Pharmacy FOREIGN KEY (PharmacyId) REFERENCES Pharmacy(Id),
    CONSTRAINT FK_JoinAgency_UserProfile FOREIGN KEY (AgencyId) REFERENCES UserProfile(Id)
);

ALTER TABLE MyOrders
ADD Note VARCHAR(255) NULL;

GO
DROP TABLE IF EXISTS WishList
GO

CREATE TABLE WishList (
    Id BIGINT IDENTITY(1,1) PRIMARY KEY,
    AgencyId BIGINT NULL,             
    PharmacyId BIGINT NOT NULL,
	ProductId BIGINT NOT NULL,            
	AddedAt DATETIME2(7) NULL,
    IsDeleted BIT DEFAULT 0,
    CreatedOn DATETIME2(7) DEFAULT GETUTCDATE(),
    CreatedBy BIGINT NULL,
    ModifiedOn DATETIME2(7) NULL,
    ModifiedBy BIGINT NULL,
	CONSTRAINT FK_WishList_Pharmacy FOREIGN KEY (PharmacyId) REFERENCES Pharmacy(Id),
    CONSTRAINT FK_WishList_UserProfile FOREIGN KEY (AgencyId) REFERENCES UserProfile(Id),
    CONSTRAINT FK_WishList_Product FOREIGN KEY (ProductId) REFERENCES Products(Id)
);
ALTER TABLE Settings
ADD  Rating DECIMAL(3,2)  NULL;
ALTER TABLE Settings
ADD  IsJoined INT DEFAULT 0;
ALTER TABLE Settings
ADD    LicenseImage VARCHAR(MAX)  NULL;
ALTER TABLE Settings
ADD   LicenseNumber VARCHAR(100)  NULL;


GO
DROP TABLE IF EXISTS Address
GO

CREATE TABLE Address (
    Id BIGINT IDENTITY(1,1) PRIMARY KEY,           
    PharmacyId BIGINT NOT NULL,
	AddressType VARCHAR(50) NULL,            
	AddressLine1 VARCHAR(MAX),
    AddressLine2 VARCHAR(MAX),
    City VARCHAR(200),
    State VARCHAR(200),
    Country VARCHAR(200),
    ZipCode VARCHAR(200),
	IsDefault BIT DEFAULT 0,
    IsDeleted BIT DEFAULT 0,
    CreatedOn DATETIME2(7) DEFAULT GETUTCDATE(),
    CreatedBy BIGINT NULL,
    ModifiedOn DATETIME2(7) NULL,
    ModifiedBy BIGINT NULL,
	CONSTRAINT FK_Address_Pharmacy FOREIGN KEY (PharmacyId) REFERENCES Pharmacy(Id)
);

ALTER TABLE Settings
ADD       UserId BIGINT NULL ;

ALTER TABLE Settings
ADD   GSTNumber VARCHAR(15)  NULL;
ALTER TABLE Settings
ADD CurrencyType VARCHAR(50)  NULL;
GO
DROP TABLE IF EXISTS Cart
GO

CREATE TABLE Cart (
    Id              BIGINT IDENTITY(1,1) PRIMARY KEY,
    PharmacyId      BIGINT NOT NULL,
    DiscountId      BIGINT NULL,  
    SubTotal        DECIMAL(18,2) NULL,
    Tax             DECIMAL(18,2) NULL,
    DeliveryCharge  DECIMAL(18,2) NULL,
    GrandTotal      DECIMAL(18,2) NULL,
    Discount        DECIMAL(18,2) NULL,
    Currency        VARCHAR(10) NULL DEFAULT 'INR',
    Status          VARCHAR(20) NOT NULL DEFAULT 'Active',
    IsDeleted       BIT DEFAULT 0,
    CreatedOn       DATETIME2(7) DEFAULT GETUTCDATE(),
    CreatedBy       BIGINT NULL,
    ModifiedOn      DATETIME2(7) NULL,
    ModifiedBy      BIGINT NULL,
    CONSTRAINT FK_Cart_Discount FOREIGN KEY (DiscountId) REFERENCES Discount(Id),
    CONSTRAINT FK_Cart_Pharmacy FOREIGN KEY (PharmacyId) REFERENCES Pharmacy(Id)
);


GO
DROP TABLE IF EXISTS CartItems
GO

CREATE TABLE CartItems (
    Id              BIGINT IDENTITY(1,1) PRIMARY KEY,
    CartId          BIGINT NOT NULL,
    AgencyId        BIGINT NOT NULL,
    ProductId       BIGINT NOT NULL,
    PharmacyId      BIGINT NOT NULL,
    DiscountId      BIGINT NULL,
    StockId         BIGINT NULL,
    Quantity        INT NOT NULL DEFAULT 1,
    Price           DECIMAL(18,2) NULL,
    TaxPercent      DECIMAL(18,2) NULL,
    TaxAmount       DECIMAL(18,2) NULL,
    Total           DECIMAL(18,2) NULL,
    TotalWithTax    DECIMAL(18,2) NULL,
    Status          BIT NOT NULL DEFAULT 1,
    IsDeleted       BIT DEFAULT 0,
    CreatedOn       DATETIME2(7) DEFAULT GETUTCDATE(),
    CreatedBy       BIGINT NULL,
    ModifiedOn      DATETIME2(7) NULL,
    ModifiedBy      BIGINT NULL,
    CONSTRAINT FK_CartItems_Cart FOREIGN KEY (CartId) REFERENCES Cart(Id),
    CONSTRAINT FK_CartItems_Product FOREIGN KEY (ProductId) REFERENCES Products(Id),
    CONSTRAINT FK_CartItems_Discount FOREIGN KEY (DiscountId) REFERENCES Discount(Id),
    CONSTRAINT FK_CartItems_Pharmacy FOREIGN KEY (PharmacyId) REFERENCES Pharmacy(Id),
    CONSTRAINT FK_CartItems_Agency FOREIGN KEY (AgencyId) REFERENCES UserProfile(Id),
    CONSTRAINT FK_CartItems_Stock FOREIGN KEY (StockId) REFERENCES Stock(Id)
);


ALTER TABLE Stock
ADD       TaxPercent DECIMAL(18,2) NULL ;

ALTER TABLE Stock
ADD TotalQuantity BIGINT DEFAULT 0;

	ALTER TABLE Notification
ADD UserType VARCHAR(50);


ALTER TABLE Discount
	    ALTER COLUMN DiscountFor VARCHAR(100) NULL;   
		
ALTER TABLE Discount
DROP CONSTRAINT UK_Discount_DiscountCode;

ALTER TABLE Orders
ADD IsConfirm INT ;

GO
DROP TABLE IF EXISTS DiscountForPharmacy
GO

CREATE TABLE DiscountForPharmacy (
    Id BIGINT IDENTITY(1,1) PRIMARY KEY,
    DiscountId BIGINT NOT NULL,
    PharmacyId BIGINT NOT NULL,
    PharmacyName VARCHAR(Max) NOT NULL,
	IsDeleted BIT DEFAULT 0,
    CreatedOn DATETIME2(7) DEFAULT GETUTCDATE(),
    CreatedBy BIGINT NULL,
    ModifiedOn DATETIME2(7) NULL,
    ModifiedBy BIGINT NULL,
    CONSTRAINT FK_DiscountForPharmacy_Discount FOREIGN KEY (DiscountId) REFERENCES Discount(Id),
    CONSTRAINT FK_DiscountForPharmacy_Pharmacy FOREIGN KEY (PharmacyId) REFERENCES Pharmacy(Id)
);

DROP INDEX UX_Roles_Name_NotDeleted ON Roles;

CREATE UNIQUE INDEX UX_Roles_Name_User_NotDeleted
ON Roles(Name, CreatedBy)
WHERE IsDeleted = 0;

ALTER TABLE UserProfile
ALTER COLUMN Password VARCHAR(255) NULL;

ALTER TABLE UserProfile
ALTER COLUMN RoleId BIGINT NULL;

ALTER TABLE UserProfile
DROP CONSTRAINT UK_UserProfile_EmployeeId;

CREATE UNIQUE INDEX UX_UserProfile_EmployeeId
ON UserProfile(EmployeeId)
WHERE EmployeeId IS NOT NULL;

DROP INDEX UX_UserProfile_EmployeeId ON UserProfile;

CREATE UNIQUE INDEX UX_UserProfile_EmployeeId_CreatedBy
ON UserProfile (EmployeeId, CreatedBy)
WHERE IsDeleted = 0;

ALTER TABLE Pharmacy
ADD GSTNumber VARCHAR(15) NULL;

ALTER TABLE Pharmacy
ADD ProfileImage VARCHAR(MAX) NULL;

ALTER TABLE Pharmacy
ADD Logo VARCHAR(MAX) NULL;


