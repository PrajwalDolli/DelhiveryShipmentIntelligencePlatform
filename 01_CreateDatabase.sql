IF NOT EXISTS
(
    SELECT *
    FROM sys.databases
    WHERE name = 'DelhiveryDSIP'
)
BEGIN
    CREATE DATABASE DelhiveryDSIP;
END
GO

USE DelhiveryDSIP;
GO