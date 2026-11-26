USE clinic
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('sp_get_inv_retrieving') IS NOT NULL
DROP PROC sp_get_inv_retrieving
GO
-- =============================================
-- Author:		<Author,,Name>
-- Create date: <Create Date,,>
-- Description:	<Description,,>
-- =============================================
CREATE PROCEDURE sp_get_inv_retrieving
@prod_no varchar(10)=NULL
AS
DECLARE @pkeyCD uniqueidentifier
DECLARE @dteCloseDate datetime
DECLARE @inv_closed TABLE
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
	[qty_shared] [int],
	[img_id] varchar(10),
	[sale_price] float,
	[price_staff] float,
	[price_non] float,
	[comment] varchar(1000)
)
BEGIN
		SET NOCOUNT ON;
	
	INSERT INTO @inv_closed 
	(pkey_cat, prod_cat , prod_no,prod_name,prod_spec,prod_unit, qty_closed, qty_add, qty_remove, sale_price,img_id , comment, price_staff , price_non  )
	SELECT p.pkey_cat, pc.prod_cat, p.prod_no,p.prod_name,p.prod_spec,p.prod_unit
	, 0,0,0, p.sale_price, p.img_id , p.comment, p.price_staff, p.price_non 
	FROM prod010 p
	LEFT JOIN prod_category pc ON pc.pkey_cat = p.pkey_cat	
				
	--取得目前結案庫存	
	SELECT top 1 @pkeyCD = pkey_closed_date, @dteCloseDate = closed_date 
	FROM inv_closed_date 
	ORDER BY closed_date DESC
	
	IF @pkeyCD IS NOT NULL
	BEGIN 
		UPDATE A
		SET A.qty_closed  = ISNULL(B.real_stock , 0)
		--, A.qty_add = ISNULL(B.qty_add, 0)
		--, A.qty_remove = ISNULL(B.qty_remove, 0)
		--, A.real_stock = ISNULL(B.real_stock,0)
		FROM @inv_closed A
		LEFT JOIN inv_closed B ON A.prod_no = B.prod_no AND B.pkey_closed_date = @pkeyCD 
	END
	
	UPDATE A
	SET pkey = NEWID()
	, A.qty_add = ISNULL(B.qty ,0)
	, A.qty_remove = ISNULL(C.qty,0)
	, A.qty_shared = ISNULL(D.qty_shared,0)
	, A.qty_stock = A.qty_closed + ISNULL(B.qty ,0) - ISNULL(C.qty,0)
	FROM @inv_closed A
	LEFT JOIN (
	SELECT prod_no , SUM(qty) qty FROM Inv010 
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
	SELECT prod_no,SUM(qty) qty_shared FROM inv_shared_items 
	WHERE is_closed = 0
	GROUP BY prod_no
	) D ON D.prod_no = A.prod_no
	
	SELECT A.*
	, D.item_name As Root_Cat, E.prod_sub_cat As Sub_Cat
	, D.pkey_root , E.pkey_sub_cat
	, C.safe_stock    
	FROM @inv_closed A
	LEFT JOIN prod_category B ON B.pkey_cat = A.pkey_cat
	LEFT JOIN prod010 C ON C.prod_no = A.prod_no 
	LEFT JOIN item_root D ON D.pkey_root = C.pkey_root 
	LEFT JOIN prod_sub_category E ON E.pkey_sub_cat = C.pkey_sub_cat 
	WHERE 1 = CASE WHEN ISNULL(@prod_no,'') = '' THEN 1
	WHEN A.prod_no = @prod_no THEN 1 ELSE 0 END
	ORDER BY B.update_date, A.prod_no
		
	--IF ISNULL(@prod_no,'') = ''
	--BEGIN
	--	SELECT A.* FROM @inv_closed A
	--	LEFT JOIN prod_category B ON B.pkey_cat = A.pkey_cat 
	--	ORDER BY B.update_date
 --   END
 --   ELSE
 --   BEGIN
	--	SELECT A.* FROM @inv_closed A
	--	LEFT JOIN prod_category B ON B.pkey_cat = A.pkey_cat 
	--	ORDER BY B.update_date
 --   END
END
GO
--exec sp_get_inv_list '5072E735-D2C7-403F-9A5F-9CCB0651C517'
exec sp_get_inv_retrieving null --'M00000009'
