USE [clinic]
GO

IF Object_ID('sp_inv_monthly_close') IS NOT NULL
DROP PROC sp_inv_monthly_close
GO
--電腦庫存月結
CREATE PROCEDURE [dbo].[sp_inv_monthly_close]
@yr int, 
@mon int
AS
DECLARE @pkeyCD uniqueidentifier
DECLARE @dteCloseDate datetime
DECLARE @FirstDate date, @LastDate date
DECLARE @inv_closed TABLE
(
	[pkey] [uniqueidentifier],
	[pkey_closed_date] [uniqueidentifier],
	[root_name] nvarchar(50),
	[cat_name] nvarchar(50),
	[prod_no] [nvarchar](10),
	pkey_root uniqueidentifier,
	pkey_cat uniqueidentifier,
	[prod_name] [nvarchar](50),
	[prod_spec] [nvarchar](50),
	[prod_unit] [nvarchar](10),
	[qty_closed] [int],
	[qty_add] [int],
	[qty_remove] [int],
	[bias] [int],
	[real_stock] [int],
	[qty_shared] [int],
	[sale_qty] [int],
	[sale_amount] [float],
	[qty_public] [int],
	[avg_price] [int],
	[qty_used] [int],
	[qty_instock] [int],
	[critical_item] [bit]
)

BEGIN
	SET NOCOUNT ON;
	
	SET @FirstDate = CONVERT(date,CONVERT(varchar,@yr) + '/' + CONVERT(varchar,@mon) + '/01')
	SET @LastDate = DATEADD(d,-1, DATEADD(m,1,@FirstDate))

	INSERT INTO @inv_closed 
	(pkey_root, pkey_cat, root_name,cat_name , prod_no,prod_name,prod_spec,prod_unit, qty_closed, qty_add, qty_remove , critical_item)
	SELECT r.pkey_root, psc.pkey_sub_cat, r.item_name, psc.prod_sub_cat 
	, p.prod_no,p.prod_name,p.prod_spec,p.prod_unit
	, 0,0,0
	, ISNULL(p.critical_item, 0) As critical_item
	FROM prod010 p
	LEFT JOIN prod_category pc ON pc.pkey_cat = p.pkey_cat	
	LEFT JOIN prod_sub_category psc ON psc.pkey_sub_cat = p.pkey_sub_cat 			
	LEFT JOIN item_root r ON r.pkey_root = psc.pkey_root
	
	--取得目前結案庫存	
	SELECT top 1 @pkeyCD = pkey_closed_date, @dteCloseDate = closed_date 
	FROM inv_closed_date 
	WHERE closed_date < @FirstDate
	ORDER BY closed_date DESC

	IF @pkeyCD IS NOT NULL
	BEGIN
		UPDATE A
		SET A.qty_closed  = ISNULL(B.real_stock , 0)
		, A.qty_add = ISNULL(B.qty_add, 0)
		, A.qty_remove = ISNULL(B.qty_remove, 0)
		, A.sale_amount = ISNULL(B.sale_amount, 0)
		, A.sale_qty = ISNULL(B.sale_qty, 0)
		, A.qty_public = ISNULL(B.qty_public, 0)
		FROM @inv_closed A
		LEFT JOIN inv_closed B ON A.prod_no = B.prod_no AND B.pkey_closed_date = @pkeyCD 
			
	END
		
	UPDATE A
	SET pkey = NEWID()
	, A.qty_add = ISNULL(B.qty ,0)
	, A.qty_remove = ISNULL(C.qty,0)
	, A.qty_shared = ISNULL(D.qty_shared,0)
	, A.avg_price = ISNULL(B.avg_price,0)
	, A.qty_used = ISNULL(C.qty,0)
	, A.qty_instock = A.qty_closed + ISNULL(B.qty ,0) - ISNULL(C.qty,0)
	FROM @inv_closed A
	LEFT JOIN (
	SELECT prod_no , SUM(qty) qty , AVG(DISTINCT unit_price) avg_price
	FROM Inv010 
	WHERE 1 = CASE WHEN @dteCloseDate IS NULL ThEN 1 
	WHEN CONVERT(date,create_date) > @dteCloseDate AND CONVERT(date, create_date) <= @LastDate THEN 1
	ELSE 0 END
	AND status = 'A' --收取的貨物
	GROUP BY prod_no ) B ON B.prod_no = A.prod_no 

	LEFT JOIN (
	SELECT prod_no , SUM(qty) qty FROM Inv010 
	WHERE 1 = CASE WHEN @dteCloseDate IS NULL ThEN 1 
	WHEN CONVERT(date,create_date) > @dteCloseDate AND CONVERT(date, create_date) <= @LastDate THEN 1
	ELSE 0 END
	AND status = 'R' --取出的貨物
	GROUP BY prod_no ) C ON C.prod_no = A.prod_no 

	LEFT JOIN (
	SELECT prod_no, sum(qty) qty_shared FROM inv_shared_items
	WHERE is_closed = 0
	GROUP BY prod_no
	) D ON D.prod_no = A.prod_no 
		
	DECLARE @prod_no nvarchar(30), @avg_price int
	DECLARE @rec_date datetime
	DECLARE @unit_price int
	DECLARE cur CURSOR FOR
	SELECT prod_no, avg_price FROM @inv_closed
	OPEN cur
	FETCH NEXT FROM cur INTO @prod_no, @avg_price
	WHILE @@FETCH_STATUS = 0
	BEGIN
		IF @avg_price = 0 
		BEGIN
		SELECT @rec_date = MAX(rec_date) FROM rec010 rec
		JOIN rec010_items itm ON itm.rec_no = rec.rec_no 
		JOIN pos010_items pitm ON pitm.pkey = itm.pkey_pos010_items 
		WHERE itm.prod_no = @prod_no 
		
		IF @rec_date IS NOT NULL
		BEGIN
			SELECT @unit_price = pitm.unit_price FROM rec010_items itm
			JOIN rec010 rec ON rec.rec_no = itm.rec_no 
			JOIN pos010_items pitm ON pitm.pkey = itm.pkey_pos010_items 
			WHERE rec.rec_date = @rec_date
			AND itm.prod_no = @prod_no 
			IF @unit_price IS NOT NULL
			BEGIN
				UPDATE @inv_closed 
				SET avg_price = @unit_price 
				WHERE prod_no = @prod_no 
			END
			ELSE
			BEGIN
				SELECT @unit_price = AVG(sup_price) FROM prod_sup WHERE prod_no = @prod_no AND sup_price <> 0
				UPDATE @inv_closed 
				SET avg_price = @unit_price
				WHERE prod_no = @prod_no 
			END
		END
		ELSE
		BEGIN
			SELECT @unit_price = AVG(sup_price) FROM prod_sup WHERE prod_no = @prod_no AND sup_price <> 0
			UPDATE @inv_closed 
			SET avg_price = @unit_price
			WHERE prod_no = @prod_no 
		END
	END

	FETCH NEXT FROM cur INTO @prod_no, @avg_price
	END
	
	CLOSE cur
	DEALLOCATE cur
	

	IF EXISTS(
	SELECT * FROM inv_closed_date
	WHERE YEAR(closed_date) = @yr AND MONTH(closed_date) = @mon
	)
	BEGIN
		DELETE FROM inv_closed
		WHERE pkey_closed_date in (
		SELECT pkey_closed_date FROM inv_closed_date
		WHERE YEAR(closed_date) = @yr AND MONTH(closed_date) = @mon
		)

		DELETE FROM inv_closed_date
		WHERE YEAR(closed_date) = @yr AND MONTH(closed_date) = @mon
	END

	SET @pkeyCD = NewID()
	
	IF YEAR(GetDate()) = @yr AND MONTH(GetDate()) = @mon
	BEGIN
		SET @LastDate = GetDate()
	END

	INSERT INTO inv_closed_date
	(pkey_closed_date,closed_date,yr,mon,update_date)
	VALUES(@pkeyCD, @LastDate, @yr, @mon, GetDate())

	/*select * from inv_closed_date
	where yr = @yr and mon = @mon*/

    DELETE inv_closed 
	WHERE yr = @yr AND mon = @mon 

	INSERT INTO inv_closed
	(pkey,pkey_closed_date,yr,mon, pkey_cat, pkey_root, root_name, cat_name
	,prod_no,prod_name,prod_spec,prod_unit
	,qty_closed,qty_add,qty_remove,avg_price,qty_instock)
	SELECT A.pkey, @pkeyCD as pkey_closed_date, @yr yr, @mon mon, pkey_cat, pkey_root, root_name, cat_name
	, prod_no, prod_name, prod_spec, prod_unit
	, qty_closed, qty_add, qty_remove, avg_price, qty_instock 
	FROM @inv_closed A

   END
GO

--exec sp_inv_monthly_close 2013, 5

