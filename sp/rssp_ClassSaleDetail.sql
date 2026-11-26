USE clinic 
GO

IF Object_ID('rssp_ClassSaleDetail') IS NOT NULL
DROP PROC rssp_ClassSaleDetail
GO

CREATE PROC rssp_ClassSaleDetail
@yr int
, @mon int
, @pt varchar(10)=''
AS
DECLARE @c TABLE
(
item int
, root_name varchar(10)
, therapy_class varchar(20)
)
BEGIN

INSERT INTO @c 
SELECT tr.item , rc.root_name , rc.therapy_class  FROM report_class  rc
JOIN therapy_root tr ON tr.root_name = rc.root_name 
WHERE rc.classid = 1
UNION
SELECT 4, '產品','產品'
END

SELECT 
CASE WHEN root_name = '未分類' THEN 5 ELSE item END item
, root_name
, CASE WHEN '淨膚/光纖' Like '%' + LEFT(therapy_class, 2) + '%' THEN '淨膚/光纖'
WHEN '肉毒/玻尿' Like '%' + LEFT(therapy_class, 2) + '%' THEN '肉毒/玻尿'
ELSE therapy_class END therapy_class
, create_date , order_num
, sale_price
, cust_name 
, emp_name 
FROM (
SELECT 
cc.item 
, case when cc.root_name IS NULL THEN '未分類' ELSE cc.root_name END root_name
, CASE WHEN cc.therapy_class IS NOT NULL THEN cc.therapy_class ELSE '所有產品' END therapy_class
, fj.create_date 
, fj.order_num 
, fj.sale_price  
, fj.cust_name
, fj.emp_name 
FROM @c cc
FULL JOIN (
SELECT o1.create_date
,  o1.order_num
, ISNULL((
SELECT SUM(amount) amount FROM ord010_payment 
WHERE 1 = CASE WHEN ISNULL(@pt,'') = '' THEN 1 WHEN payment_type = @pt THEN 1 ELSE 0 END 
AND order_num = o1.order_num
), 0) sale_price 
, itm.therapy_class 
, cust.cust_name 
, emp.emp_name
FROM ord010 o1
JOIN ord010_items i1 ON i1.ord_pkey = o1.pkey 
LEFT JOIN heal_detail dtl ON dtl.heal_detail_no = i1.heal_detail_no 
JOIN heal_item itm ON itm.heal_item_no = dtl.heal_item_no 
LEFT JOIN customer cust ON cust.cust_id = o1.cust_id 
LEFT JOIN empp010 emp ON emp.emp_id = o1.create_id 
WHERE year(o1.create_date) = @yr 
AND month(o1.create_date) = @mon 
UNION
SELECT o2.create_date
, o2.orderP_num 
, o2.sale_price 
, '產品' therap_class  
, cust.cust_name 
, emp.emp_name
FROM ord020 o2
JOIN ord020_items i2 ON i2.orderP_num = o2.orderP_num 
LEFT JOIN customer cust ON cust.cust_id = o2.cust_id 
LEFT JOIn empp010 emp ON emp.emp_id = o2.create_id 
WHERE year(o2.create_date) = @yr 
AND month(o2.create_date) = @mon 
AND 1 = CASE WHEN ISNULL(@pt,'') = '' THEN 1 WHEN o2.payment_type = @pt THEN 1 ELSE 0 END
) fj ON fj.therapy_class = cc.therapy_class 
) FF
/*
GROUP BY root_name
, CASE WHEN '淨膚/光纖' Like '%' + LEFT(therapy_class, 2) + '%' THEN '淨膚/光纖'
WHEN '肉毒/玻尿' Like '%' + LEFT(therapy_class, 2) + '%' THEN '肉毒/玻尿'
ELSE therapy_class END
, create_date , order_num 
*/
GO

rssp_ClassSaleDetail 2011,3, 'CREDIT'


