use clinic
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('rssp_new_customer_source') IS NOT NULL
DROP PROC rssp_new_customer_source
GO

CREATE PROCEDURE rssp_new_customer_source
	@dateFrom datetime,
	@dateEnd datetime
AS
BEGIN
	SET NOCOUNT ON;

	SELECT itm.create_date,cust.cust_name, dtl.detail_name, heal_itm.item_name, mst.item_name   
	, mst.item_name + '-' + heal_itm.item_name + '-' + dtl.detail_name item_fullname
	, (itm.sale_price - itm.discount) sale_price FROM customer cust
	LEFT JOIN ord010 ord ON ord.cust_id = cust.cust_id 
	JOIN ord010_items itm ON itm.ord_pkey = ord.pkey
	JOIN heal_detail dtl ON dtl.heal_detail_no = itm.heal_detail_no 
	JOIN heal_item heal_itm ON heal_itm.heal_item_no = dtl.heal_item_no 
	JOIN heal_master mst ON mst.heal_no = heal_itm.heal_no 
	WHERE CONVERT(datetime,CONVERT(varchar,init_treatment_date)) BETWEEN @dateFrom AND @dateEnd 
END
GO

rssp_new_customer_source '1/1/2011','3/30/2011'
GO