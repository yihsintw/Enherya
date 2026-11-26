USE [clinic]
GO

IF Object_ID('sp_get_inv_updatelist') IS NOT NULL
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
	DECLARE @AuditDate date
	SELECT @pkeyCD = pkey_closed_date, @auditdate = audit_date FROM inv_closed_date 
	WHERE yr = @yr AND mon = @mon
	
	IF @pkeyCD is null
	BEGIN
		exec sp_inv_monthly_close @yr, @mon
		SELECT @pkeyCD = pkey_closed_date, @auditdate = audit_date FROM inv_closed_date 
		WHERE yr = @yr AND mon = @mon
	END
	
	INSERT INTO @inv_closed 
	(pkey,pkey_closed_date
	, pkey_root, pkey_cat
	,root_name, cat_name
	,prod_no,prod_name,prod_spec,prod_unit,qty_closed,qty_add,qty_remove, real_stock, avg_price, qty_instock, critical_item)

	SELECT 	ic.pkey, ic.pkey_closed_date
	, ic.pkey_root , ic.pkey_cat
	, ic.root_name
	, ic.cat_name
	,ic.prod_no
	,ic.prod_name,ic.prod_spec,ic.prod_unit
	,ic.qty_closed,ic.qty_add,ic.qty_remove
	, CASE WHEN @AuditDate IS NULL THEN ISNULL(qty_temp,0) ELSE ic.real_stock END
	, ic.avg_price
	, ic.qty_instock
	, ISNULL(prod.critical_item, 0) As critical_item
	FROM inv_closed  ic
	LEFT JOIN prod_category pc ON pc.pkey_cat = ic.pkey_cat
	LEFT JOIN prod010 prod ON prod.prod_no = ic.prod_no 
	LEFT JOIN prod_sub_category  psc ON psc.pkey_sub_cat = prod.pkey_sub_cat 
	WHERE pkey_closed_date = @pkeyCD 
		
	
	
    SELECT A.* FROM @inv_closed A
    ORDER BY A.prod_no
END
GO

sp_get_inv_updatelist 2013, 5

