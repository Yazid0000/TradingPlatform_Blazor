-- À exécuter APRÈS : dotnet ef database update
USE TradingPlatformDB;
GO
CREATE OR ALTER PROCEDURE AfficherOrdresUtilisateur @UserId INT AS
BEGIN
    SET NOCOUNT ON;
    SELECT * FROM Orders WHERE UserId = @UserId ORDER BY CreatedAt DESC;
END;
GO
CREATE OR ALTER FUNCTION dbo.ValeurPortefeuille (@UserId INT)
RETURNS DECIMAL(38,8) AS
BEGIN
    RETURN (SELECT ISNULL(SUM(p.Quantity * m.Price), 0)
            FROM Portfolio p
            CROSS APPLY (SELECT TOP 1 Price FROM MarketPrices WHERE AssetId = p.AssetId ORDER BY CapturedAt DESC) m
            WHERE p.UserId = @UserId);
END;
GO
CREATE OR ALTER TRIGGER trg_VerifierSolde ON Orders AFTER INSERT AS
BEGIN
    SET NOCOUNT ON;
    IF EXISTS (SELECT 1
               FROM (SELECT UserId, SUM(Quantity * Price) AS Total FROM inserted WHERE Type = 'buy' GROUP BY UserId) i
               LEFT JOIN Wallets w ON w.UserId = i.UserId
               WHERE ISNULL(w.Balance, 0) < i.Total)
    BEGIN
        ROLLBACK TRANSACTION;
        THROW 50001, 'Solde insuffisant.', 1;
    END
END;
GO
CREATE OR ALTER PROCEDURE ParcourirOrdres @UserId INT AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @Id INT, @Type NVARCHAR(10);
    DECLARE c CURSOR LOCAL FAST_FORWARD FOR
        SELECT Id, Type FROM Orders WHERE UserId = @UserId;
    OPEN c;
    FETCH NEXT FROM c INTO @Id, @Type;
    WHILE @@FETCH_STATUS = 0
    BEGIN
        PRINT CONCAT('Ordre ', @Id, ' : ', @Type);
        FETCH NEXT FROM c INTO @Id, @Type;
    END
    CLOSE c;
    DEALLOCATE c;
END;
GO
SELECT name FROM sys.tables ORDER BY name;
