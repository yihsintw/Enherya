use clinic
GO

IF Object_ID('sp_fin_GetAccSearch') IS NOT NULL
DROP PROC sp_fin_GetAccSearch
GO

CREATE PROC sp_fin_GetAccSearch
@Yr int, @Mn int
AS
BEGIN
SELECT CONVERT(date,accounting_date) acc_date
, SUM(CASE WHEN payment_type = 'CASH' THEN amount ELSE 0 END) cash
, SUM(CASE WHEN payment_type = 'CREDIT' THEN amount ELSE 0 END) credit
, SUM(CASE WHEN payment_type = 'CHECK' THEN amount ELSE 0 END) checks
, SUM(CASE WHEN payment_type = 'REMIT' THEN amount ELSE 0 END) remit
, SUM(CASE WHEN payment_type = 'REFUND' THEN amount ELSE 0 END) refund
fROM ord010_payment 
WHERE YEAR(accounting_date ) = @Yr 
AND MONTH(accounting_date) = @Mn 
GROUP BY CONVERT(date,accounting_date)
END
GO

exec sp_fin_GetAccSearch 2012,2