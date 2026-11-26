USE clinic
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('sp_get_inv_claim_detail') IS NOT NULL
DROP PROC sp_get_inv_claim_detail
GO
-- =============================================
-- Author:		<Author,,Name>
-- Create date: <Create Date,,>
-- Description:	<Description,,>
-- =============================================
CREATE PROCEDURE sp_get_inv_claim_detail
@prod_no varchar(10)
AS
DECLARE @pkeyCD uniqueidentifier
DECLARE @dteCloseDate datetime
/*DECLARE @inv_closed TABLE
(
	[pkey] [uniqueidentifier],
	[pkey_closed_date] [uniqueidentifier],
	[pkey_cat] [uniqueidentifier],
	[prod_cat] [varchar](20),
	[prod_no] [varchar](10),
	[prod_name] [varchar](50),
	[prod_spec] [varchar](50),
	[prod_unit] [varchar](10),
	[qty_closed] [int],
	[qty_add] [int],
	[qty_remove] [int],
	[qty_stock] [int],
	[qty_shared] [int]
)
*/
BEGIN
	SET NOCOUNT ON;
	/*
	INSERT INTO @inv_closed 
	(pkey_cat, prod_cat , prod_no,prod_name,prod_spec,prod_unit, qty_closed, qty_add, qty_remove )
	SELECT p.pkey_cat, pc.prod_cat, p.prod_no,p.prod_name,p.prod_spec,p.prod_unit
	, 0,0,0
	FROM prod010 p
	LEFT JOIN prod_category pc ON pc.pkey_cat = p.pkey_cat	
	*/			
	--取得目前結案庫存	
	SELECT top 1 @pkeyCD = pkey_closed_date, @dteCloseDate = closed_date 
	FROM inv_closed_date 
	ORDER BY closed_date DESC
	
	SELECT inv.*
	, emp.emp_name create_name
	, CASE WHEN invS.pkey IS NOT NULL THEN convert(bit,1)  ELSE convert(bit,0) END is_shared
	/*rec.rec_no
	, rec.rec_date 
	, recItem.pos_no 
	, sup.company_name 
	, inv.**/
	FROM inv010 inv
	LEFT JOIN inv_shared_items invS ON invS.pkey_inv = inv.pkey 
	LEFT JOIN empp010 emp ON emp.emp_id = inv.create_id 
	--LEFT JOIN rec010_items recItem ON recItem.pkey = inv.pkey_rec_items 
	--LEFT JOIN rec010 rec ON rec.rec_no = recItem.rec_no 
	--LEFT JOIN sup010 sup ON sup.sup_no = rec.sup_no 
	WHERE status = 'R'
	AND 1 = CASE WHEN @dteCloseDate IS NULL THEN 1
	WHEN inv.create_date >= @dteCloseDate THEN 1 ELSE 0 END
	AND inv.prod_no = @prod_no
END
GO
--exec sp_get_inv_list '5072E735-D2C7-403F-9A5F-9CCB0651C517'
exec sp_get_inv_claim_detail 'M00000003'

