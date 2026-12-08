USE PGHostelLocatorDB;
GO

-- 1. PropertyImages Table 
IF OBJECT_ID('dbo.PropertyImages', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.PropertyImages (
        ImageId INT IDENTITY(1,1) PRIMARY KEY,
        PropertyId INT NOT NULL,
        ImagePath NVARCHAR(500) NOT NULL,
        FileExtension NVARCHAR(20) NULL,
        IsPrimary BIT NOT NULL DEFAULT 0,
        UploadedAt DATETIME NOT NULL DEFAULT GETDATE(),
        CONSTRAINT FK_PropertyImages_Properties FOREIGN KEY (PropertyId)
            REFERENCES dbo.Properties(PropertyId)
            ON DELETE CASCADE
    );
END
GO

IF NOT EXISTS (
    SELECT 1 FROM sys.indexes
    WHERE name = 'IX_PropertyImages_PropertyId'
      AND object_id = OBJECT_ID('dbo.PropertyImages')
)
BEGIN
    CREATE INDEX IX_PropertyImages_PropertyId ON dbo.PropertyImages(PropertyId);
END
GO

-- 2. Fresh data 
DELETE FROM dbo.BookingRequests;
DELETE FROM dbo.PropertyFacilities;
DELETE FROM dbo.PropertyImages;
DELETE FROM dbo.Rooms;
DELETE FROM dbo.Properties;
DELETE FROM dbo.Users;

DBCC CHECKIDENT ('dbo.BookingRequests', RESEED, 0);
DBCC CHECKIDENT ('dbo.PropertyImages', RESEED, 0);
DBCC CHECKIDENT ('dbo.Rooms', RESEED, 0);
DBCC CHECKIDENT ('dbo.Properties', RESEED, 0);
DBCC CHECKIDENT ('dbo.Users', RESEED, 0);
GO

-- 3. Facilities
INSERT INTO dbo.Facilities (FacilityName)
SELECT f.FacilityName
FROM (VALUES
    (N'Wi-Fi'),
    (N'Meals'),
    (N'Laundry'),
    (N'RO Water'),
    (N'Power Backup'),
    (N'Parking'),
    (N'CCTV')
) AS f(FacilityName)
WHERE NOT EXISTS (
    SELECT 1 FROM dbo.Facilities e WHERE e.FacilityName = f.FacilityName
);
GO

-- 4. Users (Owners & Student)
INSERT INTO dbo.Users (FullName, Email, Phone, PasswordHash, UserType)
VALUES
    (N'Rajesh Sharma', N'rajesh.owner@example.com', N'9839045120', N'hashed_pass_1', N'Owner'),
    (N'Suresh Pandey', N'suresh.owner@example.com', N'9415288901', N'hashed_pass_2', N'Owner'),
    (N'Meena Tiwari',  N'meena.owner@example.com',  N'9935077412', N'hashed_pass_3', N'Owner'),
    (N'Ananya Verma',  N'ananya.stu@example.com',   N'9123456789', N'hashed_pass_4', N'Student');
GO

-- 5. Properties (Boys PG, Girls PG, Co-ed Hostel, Girls Hostel) + Rooms + Facilities + Images
DECLARE @Owner1 INT = (SELECT TOP 1 UserId FROM dbo.Users WHERE Email = N'rajesh.owner@example.com');
DECLARE @Owner2 INT = (SELECT TOP 1 UserId FROM dbo.Users WHERE Email = N'suresh.owner@example.com');
DECLARE @Owner3 INT = (SELECT TOP 1 UserId FROM dbo.Users WHERE Email = N'meena.owner@example.com');

-- Property 1: Boys PG
INSERT INTO dbo.Properties (OwnerId, PropertyName, PropertyType, GenderCategory, Location, Address, StartingRent, IsAvailable)
VALUES (@Owner1, N'Kashi Residency Boys PG', N'PG', N'Boys', N'Lanka, Varanasi', N'B-24, Saket Nagar Colony, Near BHU Gate, Lanka', 6500.00, 1);
DECLARE @P1 INT = SCOPE_IDENTITY();

INSERT INTO dbo.Rooms (PropertyId, RoomType, AcType, Rent, TotalRooms, AvailableRooms, IsAvailable)
VALUES
    (@P1, N'Double Sharing', N'Non-AC', 6500.00, 8, 2, 1),
    (@P1, N'Double Sharing', N'AC',     8000.00, 4, 2, 1);

INSERT INTO dbo.PropertyFacilities (PropertyId, FacilityId)
SELECT @P1, FacilityId FROM dbo.Facilities WHERE FacilityName IN (N'Wi-Fi', N'Meals', N'Power Backup', N'CCTV');

INSERT INTO dbo.PropertyImages (PropertyId, ImagePath, FileExtension, IsPrimary)
VALUES (@P1, N'Images\property_1_main.jpg', N'.jpg', 1);

-- Property 2: Girls PG
INSERT INTO dbo.Properties (OwnerId, PropertyName, PropertyType, GenderCategory, Location, Address, StartingRent, IsAvailable)
VALUES (@Owner1, N'Ganga View Girls PG', N'PG', N'Girls', N'Durgakund, Varanasi', N'Plot 18, Kabir Nagar, Durgakund Road', 8200.00, 1);
DECLARE @P2 INT = SCOPE_IDENTITY();

INSERT INTO dbo.Rooms (PropertyId, RoomType, AcType, Rent, TotalRooms, AvailableRooms, IsAvailable)
VALUES (@P2, N'Single Occupancy', N'AC', 8200.00, 8, 2, 1);

INSERT INTO dbo.PropertyFacilities (PropertyId, FacilityId)
SELECT @P2, FacilityId FROM dbo.Facilities WHERE FacilityName IN (N'Wi-Fi', N'Meals', N'Laundry', N'Power Backup', N'CCTV');

INSERT INTO dbo.PropertyImages (PropertyId, ImagePath, FileExtension, IsPrimary)
VALUES (@P2, N'Images\property_2_main.jpg', N'.jpg', 1);

-- Property 3: Co-ed Hostel
INSERT INTO dbo.Properties (OwnerId, PropertyName, PropertyType, GenderCategory, Location, Address, StartingRent, IsAvailable)
VALUES (@Owner2, N'Scholar''s Hub Student Hostel', N'Hostel', N'Co-ed', N'Sigra, Varanasi', N'42-A, Shastri Nagar, Sigra', 4800.00, 1);
DECLARE @P3 INT = SCOPE_IDENTITY();

INSERT INTO dbo.Rooms (PropertyId, RoomType, AcType, Rent, TotalRooms, AvailableRooms, IsAvailable)
VALUES (@P3, N'Triple Sharing', N'Non-AC', 4800.00, 15, 3, 1);

INSERT INTO dbo.PropertyFacilities (PropertyId, FacilityId)
SELECT @P3, FacilityId FROM dbo.Facilities WHERE FacilityName IN (N'Wi-Fi', N'Parking', N'Power Backup');

INSERT INTO dbo.PropertyImages (PropertyId, ImagePath, FileExtension, IsPrimary)
VALUES (@P3, N'Images\property_3_main.jpg', N'.jpg', 1);

-- Property 4: Girls Hostel
INSERT INTO dbo.Properties (OwnerId, PropertyName, PropertyType, GenderCategory, Location, Address, StartingRent, IsAvailable)
VALUES (@Owner3, N'Saraswati Girls Hostel', N'Hostel', N'Girls', N'Bhelupur, Varanasi', N'14, Gurudham Colony, Bhelupur', 5500.00, 1);
DECLARE @P4 INT = SCOPE_IDENTITY();

INSERT INTO dbo.Rooms (PropertyId, RoomType, AcType, Rent, TotalRooms, AvailableRooms, IsAvailable)
VALUES (@P4, N'Double Sharing', N'Non-AC', 5500.00, 10, 5, 1);

INSERT INTO dbo.PropertyFacilities (PropertyId, FacilityId)
SELECT @P4, FacilityId FROM dbo.Facilities WHERE FacilityName IN (N'Wi-Fi', N'Meals', N'Power Backup', N'CCTV');

INSERT INTO dbo.PropertyImages (PropertyId, ImagePath, FileExtension, IsPrimary)
VALUES (@P4, N'Images\property_4_main.jpg', N'.jpg', 1);
GO

-- 6. Ascending Order में पूरा डेटा वेरीफाई करना
SELECT
    p.PropertyId,
    p.PropertyName,
    p.PropertyType,
    p.GenderCategory,
    p.Location,
    r.RoomType,
    r.AcType,
    r.Rent,
    r.AvailableRooms,
    pi.ImagePath,
    pi.IsPrimary
FROM dbo.Properties p
LEFT JOIN dbo.Rooms r ON p.PropertyId = r.PropertyId
LEFT JOIN dbo.PropertyImages pi ON p.PropertyId = pi.PropertyId
ORDER BY p.PropertyId ASC, r.RoomId ASC, pi.ImageId ASC;
GO