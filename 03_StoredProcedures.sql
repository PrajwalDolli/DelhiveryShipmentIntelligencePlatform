USE DelhiveryDSIP;
GO

/* ==========================================
   Get All Shipments
========================================== */

CREATE OR ALTER PROCEDURE usp_GetAllShipments
AS
BEGIN
    SELECT *
    FROM Shipments
    ORDER BY BookedAt DESC;
END;
GO


/* ==========================================
   Get Shipment By AWB
========================================== */

CREATE OR ALTER PROCEDURE usp_GetShipmentByAWB
    @AWBNumber NVARCHAR(20)
AS
BEGIN
    SELECT *
    FROM Shipments
    WHERE AWBNumber = @AWBNumber;
END;
GO


/* ==========================================
   Update Shipment Status
========================================== */

CREATE OR ALTER PROCEDURE usp_UpdateShipmentStatus
(
    @AWBNumber NVARCHAR(20),
    @NewStatus NVARCHAR(30)
)
AS
BEGIN
    UPDATE Shipments
    SET
        Status = @NewStatus,
        DeliveredAt =
            CASE
                WHEN @NewStatus = 'Delivered'
                THEN GETDATE()
                ELSE DeliveredAt
            END
    WHERE AWBNumber = @AWBNumber;
END;
GO