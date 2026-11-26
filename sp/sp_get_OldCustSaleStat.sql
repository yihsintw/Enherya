use clinic
go

IF OBJECT_ID('sp_get_OldCustSaleStat') IS NOT NULL
DROP PROC sp_get_OldCustSaleStat
GO

CREATE PROC sp_get_OldCustSaleStat
@yr int
, @mn int
AS
DECLARE @totalReceiving int
BEGIN

SET @totalReceiving = ISNULL( (SELECT sum(amount) FROM ord010_Payment
WHERE year(create_date ) = @yr 
AND MONTH(create_date) = @mn 
), 0)

--select @totalReceiving 
SELECT ord.*, ord1.cust_name, ord1.payment 
FROM ord010 ord
JOIN (
SELECT cust.cust_id, cust.cust_name, ord.order_num, SUM(p.amount) payment
FROM ord010 ord
JOIN ord010_payment p ON p.order_num = ord.order_num 
JOIN customer cust ON cust.cust_id = ord.cust_id 
WHERE year(p.create_date ) = @yr 
AND month(p.create_date) = @mn
AND cust.init_treatment_date IS NOT NULL
GROUP BY cust.cust_id, cust_name, ord.order_num
) ord1 ON ord1.order_num = ord.order_num 
END
GO

exec sp_get_OldCustSaleStat 2012, 2