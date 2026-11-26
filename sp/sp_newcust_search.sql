use clinic
GO

IF Object_ID('sp_newcust_search') IS NOT NULL
DROP PROC sp_newcust_search
GO

CREATE PROC sp_newcust_search
@startDate date
, @endDate date
, @st int = 1
AS
BEGIN
SELECT 
cust.cust_id,cust.cust_cat_name,cust.cust_name
, CONVERT(date, cust.create_date) create_date
, SUM(ord.payable_amount) sale_price
--, (SELECT SUM(payable_amount) FROM ord010 WHERE CONVERT(date,create_date ) >= @startDate AND CONVERT(date,create_date) <= @endDate) total_price
FROM customer cust
LEFT JOIN ord010 ord ON ord.cust_id = cust.cust_id 
AND CONVERT(date,ord.create_date ) >= @startDate AND CONVERT(date,ord.create_date) <= @endDate
WHERE CONVERT(date,cust.create_date) >= @startDate 
AND cust.init_treatment_date IS NULL
AND CONVERT(date,cust.create_date) <= @endDate
AND (
@st = -1 
OR (@st = 1 AND EXISTS(SELECT * FROM ord010 WHERE cust_id = cust.cust_id))
OR (@st = 0 AND NOT EXISTS(SELECT * FROM ord010 WHERE cust_id = cust.cust_id))
)
GROUP BY cust.cust_id,cust.cust_cat_name,cust.cust_name,CONVERT(date, cust.create_date)
END
GO

exec sp_newcust_search '1/1/2010', '7/31/2011'