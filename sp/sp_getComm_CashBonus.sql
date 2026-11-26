USE clinic
GO

IF Object_ID('sp_getComm_CashBonus') IS NOT NULL
DROP PROC sp_getComm_CashBonus
GO

CREATE PROC sp_getComm_CashBonus
@emp_id varchar(30)
, @yr int=null
,@mon int=null
AS
BEGIN
DECLARE @order_num varchar(20)
DECLARE @cash_amount int
DECLARE @sharedCount int
DECLARE @sale_price int
DECLARE @shared_cash int
DECLARE @shared_perc float
DECLARE @ind_shared_cash int
DECLARE @order_date date
DECLARE @month_cash int
DECLARE @payment_date date
DECLARE @cust_id varchar(20)
DECLARE @cust_name varchar(20)

DECLARE @T table
(
order_date date
, order_num varchar(20)
, cust_name varchar(20)
, sale_price int
, total_cash int
, payment_date date
, month_cash int
, shared_perc float
, shared_cash int
, divided_count int
, ind_shared_cash int
)

DECLARE list_cur CURSOR FOR
SELECT p.order_num, convert(date,p.create_date), sum(p.amount) amount 
FROM ord010_payment p
JOIN ord010 o ON o.order_num = p.order_num
WHERE 1=1
AND (ISNULL(@yr,0) = 0 OR year(p.create_date) = @yr)
AND (ISNULL(@mon,0) = 0 OR MONTH(p.create_date) = @mon)
AND p.payment_type <> 'CREDIT'
AND o.is_approved = 1
GROUP BY p.order_num, convert(date,p.create_date)
HAVING sum(p.amount) > 0

OPEN list_cur
FETCH NEXT FROM list_cur INTO @order_num, @payment_date, @month_cash
WHILE @@FETCH_STATUS = 0
BEGIN
	IF EXISTS(
	SELECT * FROM ord010_commission 
	WHERE bonus_type = 'C' 
	AND order_num = @order_num
	AND emp_id = @emp_id
	)
	BEGIN
		SET @cash_amount = ISNULL((SELECT SUM(amount) cash FROM ord010_payment 
		WHERE order_num = @order_num 
		AND payment_type <> 'CREDIT'),0)
		
		
		SELECT @order_date = create_date, @sale_price = payable_amount , @cust_id = cust_id
		FROM ord010 
		WHERE order_num = @order_num
		
		IF ISNULL(@cust_id,'') <> ''
		BEGIN
			SELECT @cust_name = ISNULL(cust_name,'') FROM customer WHERE cust_id = @cust_id
		END
		
		SET @sharedCount = ISNULL((
		SELECT COUNT(order_num) FROM ord010_commission 
		WHERE bonus_type = 'C' 
		AND order_num = @order_num
		),0)
		--現金獎金比率
		SET @shared_perc = ISNULL((SELECT perc1 /100 FROM comm_config WHERE comm_type = 'C'),0)
		--乖上現金獎金百分比後可得的現金獎金
		SET @shared_cash = ROUND(@month_cash * @shared_perc, 0)
		--分均平配現金獎金的員工
		SET @ind_shared_cash = ROUND(CONVERT(float,@shared_cash) / CONVERT(float,@sharedCount), 0)
		
		INSERT INTO @T 
		(order_date, order_num, cust_name,sale_price,total_cash,month_cash,shared_perc,shared_cash,divided_count,ind_shared_cash, payment_date)
		SELECT @order_date, @order_num, @cust_name,@sale_price,@cash_amount,@month_cash,@shared_perc,@shared_cash,@sharedCount , @ind_shared_cash, @payment_date
		
	END
	FETCH NEXT FROM list_cur INTO @order_num, @payment_date, @month_cash
END
CLOSE list_cur
DEALLocATe list_cur

SELECT * FROM @T
ORDER BY order_date 
/*
SET @yr = 2011
SET @mon = 6
SET @emp_id = 'DR.許'

SELECT A.* 
, emp.emp_name 
, C.emp_id , C.perc_general 
, C.amount bonus
FROM (
SELECT ord.order_num, sum(p.amount) cash_amount 
FROM ord010_payment p
JOIN ord010 ord ON ord.order_num = p.order_num 
WHERE p.payment_type = 'CASH'
AND (ISNULL(@yr,0) = 0 OR year(p.create_date) = @yr)
AND (ISNULL(@mon,0) = 0 OR MONTH(p.create_date) = @mon)
GROUP BY ord.order_num 
) A
JOIN ord010_commission C ON C.bonus_type = 'C' AND C.order_num = A.order_num 
JOIN empp010 emp ON emp.emp_id = C.emp_id 
WHERE C.emp_id = @emp_id 
*/
END
GO

exec sp_getComm_CashBonus '秋雅',2011,12