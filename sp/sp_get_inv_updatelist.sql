USE [clinic]
GO

/****** Object:  StoredProcedure [dbo].[sp_get_inv_updatelist]    Script Date: 7/14/2013 3:13:27 PM ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO


If Object_ID('sp_get_inv_updatelist') IS NOT NULL
DROP PROC sp_get_inv_updatelist
GO

CREATE PROCEDURE [dbo].[sp_get_inv_updatelist]
@yr int
, @mon int
AS
DECLARE @pkeyCD uniqueidentifier
DECLARE @dteCloseDate datetime
DECLARE @inv_closed TABLE
(
	[pkey] [uniqueidentifier],
	[pkey_closed_date] [uniqueidentifier],
	[pkey_root] [uniqueidentifier],
	[pkey_cat] [uniqueidentifier],
	[cat_name] [nvarchar](50),
	[root_name] [nvarchar](50),
	[prod_no] [nvarchar](10),
	[prod_name] [nvarchar](50),
	[prod_spec] [nvarchar](50),
	[prod_unit] [nvarchar](10),
	[qty_closed] [int],
	[qty_add] [int],
	[qty_remove] [int],
	[real_stock] [int],
	[avg_price] [int],
	[qty_instock] [int],
	[critical_item] [bit]
)

BEGIN
	SET NOCOUNT ON;

	DECLARE @prev_audit_date date
	DECLARE @prev_yr int
	DECLARE @prev_mon int
	DECLARE @prev_closed_date date

	DECLARE @prev_date date 
	SET @prev_date = DateAdd(m,-1, CONVERT(date, CONVERT(varchar, @yr) + '/' + CONVERT(varchar, @mon) + '/01'))
	SET @prev_yr = YEAR(@prev_date)
	SET @prev_mon = MONTH(@prev_date)
	
	DECLARE @AuditDate date
	DECLARE @closedDate date
	SET @pkeyCD = null
	SET @auditdate = null
	SET @closedDate = null 

	SELECT @prev_audit_date = audit_date, @prev_closed_date = closed_date FROM inv_closed_date 
	WHERE yr = @prev_yr AND mon = @prev_mon

	IF EXISTS(SELECT * FROM inv_closed_date WHERE yr = @yr AND mon = @mon)
	BEGIN
		SELECT @pkeyCD = pkey_closed_date, @closedDate = closed_date, @auditdate = audit_date FROM inv_closed_date 
		WHERE yr = @yr AND mon = @mon	

		IF @ClosedDate IS NOT NULL
		BEGIN
			INSERT INTO @inv_closed 
			(pkey,pkey_closed_date
			, pkey_root, pkey_cat
			,root_name, cat_name
			,prod_no,prod_name,prod_spec,prod_unit,qty_closed,qty_add,qty_remove, real_stock, avg_price, qty_instock
			, critical_item)
			SELECT 	ISNULL(ic.pkey, NewID())
			, ISNULL(ic.pkey_closed_date, @pkeyCD)
			, prod.pkey_root 
			, prod.pkey_sub_cat
			, ir.item_name
			, psc.prod_sub_cat
			, prod.prod_no, prod.prod_name,prod.prod_spec,prod.prod_unit
			,ISNULL(ic.qty_closed, 0)
			,ISNULL(ic.qty_add, 0)
			,ISNULL(ic.qty_remove, 0)
			, CASE WHEN @AuditDate IS NULL THEN ISNULL(aud.qty_temp,0) ELSE ic.real_stock END
			, ic.avg_price
			, ISNULL(ic.qty_instock, 0)
			, ISNULL(prod.critical_item, 0) As critical_item
			FROM prod010 prod
			LEFT JOIN inv_closed ic  ON prod.prod_no = ic.prod_no AND ic.pkey_closed_date = @pkeyCD
			LEFT JOIN prod_sub_category  psc ON psc.pkey_sub_cat = prod.pkey_sub_cat 
			LEFT JOIN item_root ir ON ir.pkey_root = psc.pkey_root
			LEFT JOIN inv_closed_audit aud ON aud.yr = @yr AND aud.mon = @mon AND aud.prod_no = prod.prod_no 
			WHERE ISNULL(prod.is_deleted,0) = 0
		END
		ELSE
		BEGIN
			INSERT INTO @inv_closed 
			(pkey
			, pkey_root, pkey_cat
			,root_name, cat_name
			,prod_no,prod_name,prod_spec,prod_unit
			,qty_closed, real_stock)
			SELECT NewID() pkey
			, prod.pkey_root , prod.pkey_sub_cat
			, ir.item_name
			, psc.prod_sub_cat
			, prod.prod_no, prod.prod_name,prod.prod_spec,prod.prod_unit
			, CASE WHEN @prev_audit_date IS NOT NULL THEN ic.real_stock ELSE ic.qty_instock END
			, ISNULL(aud.qty_temp,0)
			FROM prod010 prod
			LEFT JOIN inv_closed ic  ON prod.prod_no = ic.prod_no AND ic.yr = @prev_yr AND ic.mon = @prev_mon
			LEFT JOIN prod_sub_category  psc ON psc.pkey_sub_cat = prod.pkey_sub_cat 
			LEFT JOIN item_root ir ON ir.pkey_root = psc.pkey_root
			LEFT JOIN inv_closed_audit aud ON aud.yr = @yr AND aud.mon = @mon AND aud.prod_no = prod.prod_no 
			WHERE ISNULL(prod.is_deleted,0) = 0
		
		

			UPdate A 
			SET A.qty_add =  ISNULL((SELECT SUM(qty) FROM inv010 WHERE prod_no = A.prod_no AND CONVERT(date,create_date) > @prev_closed_date AND CONVERT(date, create_date) <= CONVERT(date,GetDate()) AND status = 'A'),0) 
			, A.qty_remove =  ISNULL((SELECT SUM(qty) FROM inv010 WHERE prod_no = A.prod_no AND CONVERT(date,create_date) > @prev_closed_date AND CONVERT(date, create_date) <= CONVERT(date,GetDate()) AND status = 'R'),0) 
			FROM @inv_closed a

			UPDATE @inv_closed
			SET qty_instock = qty_closed + qty_add - qty_remove
		END
		
	END
	ELSE
	BEGIN
		INSERT INTO @inv_closed 
		(pkey
		, pkey_root, pkey_cat
		,root_name, cat_name
		,prod_no,prod_name,prod_spec,prod_unit
		,qty_closed, real_stock)
		SELECT NewID() pkey
		, prod.pkey_root , prod.pkey_sub_cat
		, ir.item_name
		, psc.prod_sub_cat
		, prod.prod_no, prod.prod_name,prod.prod_spec,prod.prod_unit
		, CASE WHEN @prev_audit_date IS NOT NULL THEN ic.real_stock ELSE ic.qty_instock END
		, ISNULL(aud.qty_temp,0)
		FROM prod010 prod
		LEFT JOIN inv_closed ic  ON prod.prod_no = ic.prod_no AND ic.yr = @prev_yr AND ic.mon = @prev_mon
		LEFT JOIN prod_sub_category  psc ON psc.pkey_sub_cat = prod.pkey_sub_cat 
		LEFT JOIN item_root ir ON ir.pkey_root = psc.pkey_root
		LEFT JOIN inv_closed_audit aud ON aud.yr = @yr AND aud.mon = @mon AND aud.prod_no = prod.prod_no 
		WHERE ISNULL(prod.is_deleted,0) = 0
		
		

		UPdate A 
		SET A.qty_add =  ISNULL((SELECT SUM(qty) FROM inv010 WHERE prod_no = A.prod_no AND CONVERT(date,create_date) > @prev_closed_date AND CONVERT(date, create_date) <= CONVERT(date,GetDate()) AND status = 'A'),0) 
		, A.qty_remove =  ISNULL((SELECT SUM(qty) FROM inv010 WHERE prod_no = A.prod_no AND CONVERT(date,create_date) > @prev_closed_date AND CONVERT(date, create_date) <= CONVERT(date,GetDate()) AND status = 'R'),0) 
		FROM @inv_closed a

		UPDATE @inv_closed
		SET qty_instock = qty_closed + qty_add - qty_remove
	END
	
    SELECT A.* FROM @inv_closed A
    ORDER BY A.prod_no
END

GO

sp_get_inv_updatelist 2013,6






