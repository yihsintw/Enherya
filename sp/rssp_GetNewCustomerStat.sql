use clinic 
GO

IF OBJECT_ID('rssp_GetNewCustomerStat') IS NOT NULL
DROP PROC rssp_GetNewCustomerStat
GO

CREATE PROC rssp_GetNewCustomerStat
@dateFrom date,
@dateEnd date
AS
BEGIN
	SELECT cust.create_date  
	, cust.cust_name 
	, healMst.item_name + '-' + healItm.item_name + '-' + dtl.detail_name AS OrderName
	, ISNULL(((itm.sale_price * itm.qty) - itm.discount),0) AS SalePrice
	, cust.source_from , cust.reason_absent 
	FROM customer cust
	LEFT JOIN ord010 ord ON ord.cust_id = cust.cust_id  
	JOIN ord010_items itm ON itm.ord_pkey = ord.pkey 
	JOIN heal_detail dtl ON dtl.heal_detail_no = itm.heal_detail_no 
	JOIN heal_item healItm ON healItm.heal_item_no = dtl.heal_item_no 
	JOIN heal_master healMst ON healMst.heal_no = healItm.heal_no 
	WHERE CONVERT(date,CONVERT(varchar,cust.create_date ,111)) BETWEEN @dateFrom AND @dateEnd 
	UNION
	SELECT cust.create_date 
	, cust.cust_name 
	, itm.prod_name AS OrderName
	, ISNULL(itm.unit_price  * itm.qty ,0) AS SalePrice
	, cust.source_from, cust.reason_absent
	FROM customer cust
	LEFT JOIN ord020 ord ON ord.cust_id = cust.cust_id 
	JOIN ord020_items itm ON itm.orderP_num  = ord.orderP_num 
	WHERE CONVERT(date,CONVERT(varchar,cust.create_date ,111)) BETWEEN @dateFrom AND @dateEnd 
	
END
GO

exec rssp_GetNewCustomerStat '2011/1/1', '2011/3/31'