USE clinic
GO

IF Object_ID('sp_slimmer') IS NOT NULL
DROP PROC sp_slimmer
GO

CREATE PROCEDURE sp_slimmer
AS
BEGIN
	SET NOCOUNT ON;

	SELECT 1
END
GO

exec sp_slimmer
GO

DROP PROC sp_slimmer
GO

