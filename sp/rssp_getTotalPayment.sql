IF OBJECT_ID('rssp_getTotalPayment') IS NOT NULL
DROP PROC rssp_getTotalPayment
GO

CREATE PROC rssp_getTotalPayment
@d date
AS
DECLARE @firstD date
BEGIN
	SET @firstD = convert(date,(convert(varchar,month(@d)) + '/01/' + convert(varchar,year(@d))))
	--select ISNULL((
	SELECT * 
	--sum(amount)
	FROM ord010_payment 
	WHERE convert(date,create_date) between @firstD AND @d
	--),0) TotalBalance
END
GO

rssp_getTotalPayment '2/28/2011'