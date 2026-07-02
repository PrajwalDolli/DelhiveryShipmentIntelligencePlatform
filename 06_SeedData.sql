USE DelhiveryDSIP;
GO

IF NOT EXISTS (SELECT 1 FROM Shipments)
BEGIN

INSERT INTO Shipments
(
    AWBNumber,
    SenderName,
    ReceiverName,
    Origin,
    Destination,
    WeightKg,
    Status,
    BookedAt,
    DeliveredAt
)
VALUES

('DEL2025001','Rahul','Priya','Bangalore','Hyderabad',2.50,'Booked',GETDATE(),NULL),

('DEL2025002','Amit','Kiran','Delhi','Mumbai',5.25,'In Transit',GETDATE(),NULL),

('DEL2025003','Ravi','Sneha','Chennai','Pune',3.40,'Out for Delivery',GETDATE(),NULL),

('DEL2025004','Arjun','Megha','Hyderabad','Delhi',6.80,'Delivered',GETDATE(),GETDATE()),

('DEL2025005','Suresh','Pooja','Pune','Nagpur',1.90,'Delivered',GETDATE(),GETDATE()),

('DEL2025006','Vikram','Anita','Jaipur','Ahmedabad',8.75,'RTO',GETDATE(),NULL),

('DEL2025007','Karthik','Neha','Mysore','Bangalore',2.15,'Booked',GETDATE(),NULL),

('DEL2025008','Manoj','Deepa','Lucknow','Kanpur',4.60,'In Transit',GETDATE(),NULL);

END;
GO

SELECT *
FROM vw_ShipmentDashboard;