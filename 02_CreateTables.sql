USE DelhiveryDSIP;
GO

IF OBJECT_ID('dbo.Shipments', 'U') IS NULL
BEGIN

    CREATE TABLE Shipments
    (
        ShipmentId INT IDENTITY(1,1) PRIMARY KEY,

        AWBNumber NVARCHAR(20) NOT NULL UNIQUE,

        SenderName NVARCHAR(100) NOT NULL,

        ReceiverName NVARCHAR(100) NOT NULL,

        Origin NVARCHAR(100) NOT NULL,

        Destination NVARCHAR(100) NOT NULL,

        WeightKg DECIMAL(8,2) NOT NULL
            CHECK (WeightKg > 0),

        Status NVARCHAR(30)
            NOT NULL
            DEFAULT ('Booked'),

        BookedAt DATETIME
            NOT NULL
            DEFAULT GETDATE(),

        DeliveredAt DATETIME NULL
    );

END
GO