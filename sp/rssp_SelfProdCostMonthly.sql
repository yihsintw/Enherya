IF OBJECT_ID('rssp_SelfProdCostMonthly') IS NOT NULL
DROP PROC rssp_SelfProdCostMonthly
GO
CREATE PROC rssp_SelfProdCostMonthly
 @yr int
, @mn int
AS
DECLARE @closed_date datetime
DECLARE @t TABLE
(
prod_no varchar(20)
, avg_price float
)
BEGIN
	IF EXISTS(SELECT  * FROM inv_closed_date)
	BEGIN
		SELECT @closed_date = max(closed_date) FROM inv_closed_date --ORDER BY closed_date DESC
	END
	INSERT INTO @t
	SELECT prod_no, ISNULL(SUM( unit_price)/count(unit_price),0) average__price FROM Inv010 inv
	WHERE status = 'A'
	AND 1 = CASE WHEN @closed_date IS NULL THEN 1 WHEN create_date >= @closed_date THEN 1 ELSE 0 END
	GROUP BY prod_no
		
	SELECT inv.*, prod.avg_price unit_cost 
	, emp.emp_name 
	FROM Inv010 inv
	LEFT JOIN @t prod ON prod.prod_no = inv.prod_no 
	LEFT JOIN empp010 emp ON emp.emp_id = inv.create_id 
	WHERE year(inv.create_date) = @yr
	AND MONTH(inv.create_date) = @mn
	AND inv.claim_type = '¦Û¥Î'
END
GO

rssp_SelfProdCostMonthly 2011,5