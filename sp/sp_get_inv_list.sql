USE [clinic]
GO

/****** Object:  StoredProcedure [dbo].[sp_get_inv_list]    Script Date: 7/15/2013 8:45:55 AM ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

If Object_ID('sp_get_inv_list') IS NOT null
Drop Proc sp_get_inv_list
GO

-- =============================================
-- Author:		<Author,,Name>
-- Create date: <Create Date,,>
-- Description:	<Description,,>
-- =============================================
CREATE PROCEDURE [dbo].[sp_get_inv_list]
@pkeyCD uniqueidentifier = null
AS
DECLARE @dteCloseDate datetime
DECLARE @inv_closed TABLE
(
	[pkey] [uniqueidentifier],
	[pkey_closed_date] [uniqueidentifier],
	[pkey_cat] [uniqueidentifier],
	[prod_cat] [nvarchar](20),
	[pkey_sub_cat] [uniqueidentifier],
	[prod_sub_cat] [nvarchar](20),
	[prod_no] [nvarchar](10),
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
	[critical_item] [bit], 
	root_name nvarchar(20)
)

BEGIN
	DECLARE @yr int, @mon int
	DECLARE @audit_date date
	SET @yr = YEAR(GetDate())
	SET @mon = MONTH(GetDate())

	SET NOCOUNT ON;
	IF @pkeyCD IS NOT NULL
	BEGIN
		INSERT INTO @inv_closed 
		(pkey,pkey_closed_date, pkey_cat, prod_cat, pkey_sub_cat, prod_sub_cat,prod_no,prod_name,prod_spec,prod_unit,qty_closed,qty_add,qty_remove,bias, real_stock, qty_shared, qty_public, avg_price, qty_used, qty_instock, critical_item, root_name)
		SELECT
		ic.pkey,ic.pkey_closed_date, ic
		.pkey_cat, pc.prod_cat
		, prod.pkey_sub_cat 
		, psc.prod_sub_cat 
		,ic.prod_no
		,ic.prod_name,ic.prod_spec,ic.prod_unit
		,ic.qty_closed,ic.qty_add,ic.qty_remove,ic.bias
		,ic.real_stock
		, ic.qty_shared
		, ic.qty_public
		, ic.avg_price
		, ic.qty_used
		, ic.qty_instock
		, ISNULL(prod.critical_item, 0) As critical_item
		, r.item_name as root_name
		FROM inv_closed  ic
		LEFT JOIN prod_category pc ON pc.pkey_cat = ic.pkey_cat
		LEFT JOIN prod010 prod ON prod.prod_no = ic.prod_no 
		LEFT JOIN prod_sub_category  psc ON psc.pkey_sub_cat = prod.pkey_sub_cat 
		LEFT JOIN item_root r ON r.pkey_root = psc.pkey_root
		WHERE pkey_closed_date = @pkeyCD 
		
	END
	ELSE
	BEGIN
		SELECT @audit_date = audit_date FROM inv_closed_date WHERE yr = @yr AND mon = @mon

		INSERT INTO @inv_closed 
		(pkey_cat, prod_cat, pkey_sub_cat, prod_sub_cat , prod_no,prod_name,prod_spec,prod_unit, qty_closed, qty_add, qty_remove , critical_item, root_name)
		SELECT p.pkey_cat, pc.prod_cat
		, p.pkey_sub_cat , psc.prod_sub_cat 
		, p.prod_no,p.prod_name,p.prod_spec,p.prod_unit
		, 0,0,0
		, ISNULL(p.critical_item, 0) As critical_item
		, r.item_name as root_name
		FROM prod010 p
		LEFT JOIN prod_category pc ON pc.pkey_cat = p.pkey_cat	
		LEFT JOIN prod_sub_category psc ON psc.pkey_sub_cat = p.pkey_sub_cat 			
		LEFT JOIN item_root r ON r.pkey_root = psc.pkey_root
		WHERE ISNULL(p.is_deleted,0) = 0
		
		--取得目前結案庫存	
		SELECT top 1 @pkeyCD = pkey_closed_date, @dteCloseDate = closed_date 
		FROM inv_closed_date 
		WHERE closed_date IS NOT NULL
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
		, A.sale_amount = ISNULL(E.sale_amount ,0)
		, A.sale_qty = ISNULL(E.sale_qty ,0)
		, A.qty_public = ISNULL(E.qty_public,0)
		, A.avg_price = ISNULL(B.avg_price,0)
		, A.qty_used = ISNULL(C.qty,0)
		,  A.qty_instock = ISNULL(CASE WHEN @audit_date IS NOT NULL THEN F.qty_audit ELSE A.qty_closed + ISNULL(B.qty ,0) - ISNULL(C.qty,0) END, 0)
		, A.real_stock = F.qty_audit
		FROM @inv_closed A
		LEFT JOIN (
			SELECT prod_no , SUM(qty) qty , AVG(DISTINCT unit_price) avg_price
			FROM Inv010 
			WHERE 1 = CASE WHEN @dteCloseDate IS NULL ThEN 1 
			WHEN create_date >= @dteCloseDate THEN 1
			ELSE 0 END
			AND status = 'A' --收取的貨物
			GROUP BY prod_no ) B ON B.prod_no = A.prod_no 
		LEFT JOIN (
			SELECT prod_no , SUM(qty) qty FROM Inv010 
			WHERE 1 = CASE WHEN @dteCloseDate IS NULL ThEN 1 
			WHEN create_date >= @dteCloseDate THEN 1
			ELSE 0 END
			AND status = 'R' --取出的貨物
			GROUP BY prod_no ) C ON C.prod_no = A.prod_no 
		LEFT JOIN (
			SELECT prod_no, sum(qty) qty_shared FROM inv_shared_items
			WHERE is_closed = 0
			GROUP BY prod_no
			) D ON D.prod_no = A.prod_no 
		
		LEFT JOIN (
			SELECT oi.prod_no,SUM(oi.qty) sale_qty, sum(oi.qty * oi.unit_price ) sale_amount 
			, SUM(oii.qty) qty_public 
			FROM ord010 o
			JOIN ord020_items oi ON oi.orderP_num = o.order_num 
			LEFT JOIN ord020_items oii ON oii.orderP_num = o.order_num AND oii.sale_type in ('P','F')
			WHERE 1 = CASE WHEN @dteCloseDate IS NULL ThEN 1 
			WHEN o.create_date  >= @dteCloseDate THEN 1
			ELSE 0 END
					GROUP BY oi.prod_no 
			) E ON E.prod_no = A.prod_no
		LEFT JOIN inv_closed_audit F ON F.yr = @yr AND F.mon = @mon AND F.prod_no = A.prod_no 
	END
	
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
	
    SELECT A.* FROM @inv_closed A
	--WHERE prod_no = 'AM013'
    ORDER BY A.prod_no
   END

GO


