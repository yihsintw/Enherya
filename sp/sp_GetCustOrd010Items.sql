USE clinic 
GO
IF Object_ID('sp_GetCustOrd010Items') IS NOT NULL
DROP PROC sp_GetCustOrd010Items
GO
CREATE PROC sp_GetCustOrd010Items
@pkey_root uniqueidentifier
, @master_no as varchar(20)
, @item_no as varchar(20)
, @detail_no as varchar(20)
AS
DECLARE @T TABLE (
cust_id varchar(20)
, cust_name varchar(30)
, cat_name varchar(50)
, item_id varchar(20)
, item_name varchar(50)
, item_count int
, item_qty int
, sale_price int
, order_count int
)

BEGIN
IF ISNULL(@detail_no, '') <> ''
BEGIN
	INSERT INTO @T
	SELECT ord.cust_id, cust.cust_name
	, hitm.item_name
	, itm.heal_detail_no, dtl.detail_name
	, COUNT( itm.heal_detail_no) cnt
	, COUNT( itm.qty) qty
	, SUM(itm.sale_price - itm.discount) sale 
	, COUNT(DISTINCT ord.order_num) ord_cnt
	FROM ord010_items itm
	JOIN ord010 ord ON ord.pkey = itm.ord_pkey 
	LEFT JOIN customer cust ON cust.cust_id = ord.cust_id 
	LEFT JOIN heal_detail dtl ON dtl.heal_detail_no = itm.heal_detail_no 
	LEFT JOIN heal_item hItm ON hItm.heal_item_no = dtl.heal_item_no 
	WHERE itm.heal_detail_no = @detail_no 
	GROUP BY ord.cust_id, cust.cust_name, hItm.item_name , itm.heal_detail_no, dtl.detail_name 
END
ELSE IF ISNULL(@item_no, '') <> ''
BEGIN
	INSERT INTO @T
	SELECT ord.cust_id, cust.cust_name
	, hitm.item_name
	, itm.heal_detail_no, dtl.detail_name
	, COUNT( itm.heal_detail_no) cnt
	, COUNT( itm.qty) qty
	, SUM(itm.sale_price - itm.discount) sale 
	, COUNT(DISTINCT ord.order_num) ord_cnt
	FROM ord010_items itm
	JOIN ord010 ord ON ord.pkey = itm.ord_pkey 
	LEFT JOIN customer cust ON cust.cust_id = ord.cust_id 
	LEFT JOIN heal_detail dtl ON dtl.heal_detail_no = itm.heal_detail_no 
	LEFT JOIN heal_item hItm ON hItm.heal_item_no = dtl.heal_item_no 
	WHERE dtl.heal_item_no = @item_no 
	GROUP BY ord.cust_id, cust.cust_name, hItm.item_name , itm.heal_detail_no, dtl.detail_name 
END
ELSE IF ISNULL(@master_no, '') <> ''
BEGIN
	INSERT INTO @T
	SELECT ord.cust_id, cust.cust_name
	, hitm.item_name
	, itm.heal_detail_no, dtl.detail_name
	, COUNT( itm.heal_detail_no) cnt
	, COUNT( itm.qty) qty
	, SUM(itm.sale_price - itm.discount) sale 
	, COUNT(DISTINCT ord.order_num) ord_cnt
	FROM ord010_items itm
	JOIN ord010 ord ON ord.pkey = itm.ord_pkey 
	LEFT JOIN customer cust ON cust.cust_id = ord.cust_id 
	LEFT JOIN heal_detail dtl ON dtl.heal_detail_no = itm.heal_detail_no 
	LEFT JOIN heal_item hItm ON hItm.heal_item_no = dtl.heal_item_no 
	WHERE hItm.heal_no = @master_no 
	GROUP BY ord.cust_id, cust.cust_name, hItm.item_name , itm.heal_detail_no, dtl.detail_name 
END
ELSE IF @pkey_root IS NOT NULL
BEGIN
	INSERT INTO @T
	SELECT ord.cust_id, cust.cust_name
	, hitm.item_name
	, itm.heal_detail_no, dtl.detail_name
	, COUNT( itm.heal_detail_no) cnt
	, COUNT( itm.qty) qty
	, SUM(itm.sale_price - itm.discount) sale 
	, COUNT(DISTINCT ord.order_num) ord_cnt
	FROM ord010_items itm
	JOIN ord010 ord ON ord.pkey = itm.ord_pkey 
	LEFT JOIN customer cust ON cust.cust_id = ord.cust_id 
	LEFT JOIN heal_detail dtl ON dtl.heal_detail_no = itm.heal_detail_no 
	LEFT JOIN heal_item hItm ON hItm.heal_item_no = dtl.heal_item_no 
	LEFT JOIN heal_master mst ON mst.heal_no = hItm.heal_no 
	WHERE mst.pkey_root = @pkey_root 
	GROUP BY ord.cust_id, cust.cust_name, hItm.item_name , itm.heal_detail_no, dtl.detail_name 
END
ELSE
BEGIN
	INSERT INTO @T
	SELECT ord.cust_id, cust.cust_name
	, hitm.item_name
	, itm.heal_detail_no, dtl.detail_name
	, COUNT( itm.heal_detail_no) cnt
	, COUNT( itm.qty) qty
	, SUM(itm.sale_price - itm.discount) sale 
	, COUNT(DISTINCT ord.order_num) ord_cnt
	FROM ord010_items itm
	JOIN ord010 ord ON ord.pkey = itm.ord_pkey 
	LEFT JOIN customer cust ON cust.cust_id = ord.cust_id 
	LEFT JOIN heal_detail dtl ON dtl.heal_detail_no = itm.heal_detail_no 
	LEFT JOIN heal_item hItm ON hItm.heal_item_no = dtl.heal_item_no 
	LEFT JOIN heal_master mst ON mst.heal_no = hItm.heal_no 
	--WHERE mst.pkey_root = @pkey_root 
	GROUP BY ord.cust_id, cust.cust_name, hItm.item_name , itm.heal_detail_no, dtl.detail_name 
END
SELECT * FROM @T
/*
SELECT cust.cust_name, itm.item_name as cat_name, dtl.detail_name As item_name ,T.cust_id , T.heal_detail_no AS item_id, T.cnt AS item_count, T.sale As sale_price, T.ord_cnt as order_count  FROM @T T
JOIN customer cust ON cust.cust_id = T.cust_id 
LEFT JOIN heal_detail dtl ON dtl.heal_detail_no = T.heal_detail_no 
LEFT JOIN heal_item itm ON itm.heal_item_no = dtl.heal_item_no 
*/
END
GO 

EXEC sp_GetCustOrd010Items null,null,null,null
/*
select b.order_num  ,a.* from ord010_items a
join ord010 b on b.pkey = a.ord_pkey 
*/