IF OBJECT_ID('rssp_getPayableTotal') IS NOT NULL
DROP PROC rssp_getPayableTotal
GO

CREATE PROC rssp_getPayableTotal
@d date
AS
DECLARE @firstD date
BEGIN
	SET @firstD = convert(date,(convert(varchar,month(@d)) + '/01/' + convert(varchar,year(@d))))
	--select ISNULL((
	SELECT order_num, cust_id, payable_amount, create_date , is_paidoff   
	--sum(amount)
	FROM ord010 
	WHERE convert(date,create_date) between @firstD AND @d
	--),0) TotalBalance
END
GO

rssp_getPayableTotal '3/28/2011'