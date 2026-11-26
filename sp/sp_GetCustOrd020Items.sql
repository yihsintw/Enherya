USE clinic 
GO
IF Object_ID('sp_GetCustOrd020Items') IS NOT NULL
DROP PROC sp_GetCustOrd020Items
GO
CREATE PROC sp_GetCustOrd020Items
@prod_no varchar(20)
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
INSERT INTO @T
SELECT ord.cust_id, cust.cust_name
, cat.prod_sub_cat 
, itm.prod_no , dtl.prod_name 
, COUNT( itm.prod_no) cnt
, SUM(itm.qty ) qty
, SUM(itm.qty * itm.unit_price ) sale 
, COUNT(DISTINCT ord.order_num ) ord_cnt
FROM ord020_items itm
JOIN ord010 ord ON ord.order_num = itm.orderP_num 
LEFT JOIN customer cust ON cust.cust_id = ord.cust_id 
LEFT JOIN prod010 dtl ON dtl.prod_no  = itm.prod_no 
LEFT JOIN prod_sub_category cat ON cat.pkey_sub_cat  = dtl.pkey_sub_cat 
WHERE ISNULL(@prod_no,'') = '' OR itm.prod_no = @prod_no
GROUP BY ord.cust_id, cust.cust_name, cat.prod_sub_cat , itm.prod_no , dtl.prod_name 

SELECT * FROM @T
/*
SELECT ord.cust_id, itm.prod_no , COUNT( itm.prod_no) cnt, SUM(itm.unit_price * itm.qty) sale 
, COUNT(DISTINCT ord.order_num) ord_cnt
FROM ord020_items itm
JOIN ord010 ord ON ord.order_num = itm.orderP_num 
WHERE ISNULL(@prod_no,'') = '' OR itm.prod_no = @prod_no
GROUP BY ord.cust_id, itm.prod_no 

SELECT cust.cust_name, cat.prod_sub_cat as cat_name, prod.prod_name as item_name, T.cust_id, T.heal_heal_no as item_id, T.cnt As item_count, T.sale as sale_price, T.ord_cnt as order_count  FROM @T T
JOIN customer cust ON cust.cust_id = T.cust_id 
JOIN prod010 prod ON prod.prod_no = T.heal_heal_no 
LEFT JOIN prod_sub_category cat ON cat.pkey_sub_cat = prod.pkey_sub_cat 
*/
END
GO 

EXEC sp_GetCustOrd020Items null
/*
select b.order_num  ,a.* from ord010_items a
join ord010 b on b.pkey = a.ord_pkey 
*/