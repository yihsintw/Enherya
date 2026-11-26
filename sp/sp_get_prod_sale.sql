use clinic 
GO

IF OBJECT_ID('sp_get_prod_sale') IS NOT NULL
DROP PROC sp_get_prod_sale
GO
CREATE PROC sp_get_prod_sale
AS
BEGIN
SELECT 1
END
GO
exec sp_get_prod_sale