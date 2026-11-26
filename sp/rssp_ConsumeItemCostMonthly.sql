IF OBJECT_ID('rssp_ConsumeItemCostMonthly') IS NOT NULL
DROP PROC rssp_ConsumeItemCostMonthly
GO
CREATE PROC rssp_ConsumeItemCostMonthly
 @yr int
, @mn int
AS
DECLARE @closed_date datetime
DECLARE @Beg TABLE
(
prod_no varchar(20)
, qty int 
)
DECLARE @pkey_closed_date uniqueidentifier
DECLARE @Cur TABLE
(
create_date date
, emp_name varchar(10)
, prod_no varchar(30)
, prod_name varchar(50)
, prod_spec varchar(50)
, qty int
)
BEGIN
	IF EXISTS(SELECT  * FROM inv_closed_date)
	BEGIN
		SELECT @closed_date = max(closed_date) FROM inv_closed_date --ORDER BY closed_date DESC
		SELECT @pkey_closed_date = pkey_closed_date FROM inv_closed_date WHERE closed_date = @closed_date 
	END
	
	IF @pkey_closed_date IS NULL
	BEGIN
	INSERT INTO @Beg
	SELECT prod_no, real_stock FROM inv_closed 
	WHERE pkey_closed_date = @pkey_closed_date 
	END

	INSERT INTO @Cur 
	SELECT CONVERT(date,inv.create_date) create_date  
	, emp.emp_name
	, inv.prod_no 
	, inv.prod_name 
	, inv.prod_spec 
	, inv.qty 
	FROM inv010 inv
	LEFT JOIN prod010 prod ON prod.prod_no = inv.prod_no 
	JOIN prod_category cat ON cat.pkey_cat = prod.pkey_cat 
	LEFT JOIN empp010 emp ON emp.emp_id = inv.create_id
	WHERE year(inv.create_date) = @yr 
	AND MONTH(inv.create_date) = @mn
	AND cat.prod_cat like '%耗用類%'
	AND inv.status = 'R'
	
	
	SELECT * FROM @cur
	UNION ALL
	SELECT DateAdd(d,-1,CONVERT(date, convert(varchar,@yr) + '/' + convert(varchar,@mn) + '/01')) CDate
	, '系統' emp_name
	, A.prod_no
	, A.prod_name 
	, A.prod_spec 
	, ISNULL(B.qty,0) qty
	FROM @cur A
	LEFT JOIN @Beg B ON b.prod_no = A.prod_no 	
END
GO

rssp_ConsumeItemCostMonthly 2011,5