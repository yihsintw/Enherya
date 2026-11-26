USE clinic
GO
IF OBJECT_ID('rssp_prod_sale_monthly') IS NOT NULL
DROP PROC rssp_prod_sale_monthly
GO

CREATE PROC rssp_prod_sale_monthly
@yr int
, @mon int
AS 
BEGIN
	SELECT 
	'銷售產品' root_name
	, '所有類別' therapy_class
	, CONVERT(date,ord.create_date) create_date 
	, ord.orderP_num
	, cust.cust_name 
	, itm.prod_name 
	, ISNULL(itm.qty, 0) qty
	, ord.sale_price  
	, (ISNULL(pos.unit_price, 0) * ISNULL(itm.qty,0)) cost_price
	, emp.emp_name 
	FROM ord020 ord
	JOIN ord020_items itm ON itm.orderP_num = ord.orderP_num 
	LEFT JOIN customer cust ON cust.cust_id = ord.cust_id 
	LEFT JOIN prod010 prod ON prod.prod_no = itm.prod_no 
	LEFT JOIN (
	SELECT a.prod_no ,unit_price FROM pos010_items a 
	JOIN (
	select prod_no, MAX(create_date) create_date from pos010_items 
	group by prod_no) b ON b.prod_no = a.prod_no AND b.create_date = a.create_date 
	) pos ON pos.prod_no = prod.prod_no 
	LEFT JOIN empp010 emp ON emp.emp_id = ord.create_id 
	WHERE YEAR(ord.create_date) = @yr
	AND MONTH(ord.create_date) = @mon 
	UNION
	SELECT 
	rpt.root_name 
	, rpt.therapy_class 
	,CONVERT(date,ord.create_date) create_date
	, ord.order_num
	, cust.cust_name 
	, RTRIM(mst.item_name) +'/'+ RTRIM(hitm.item_name) +'/'+ RTRIM(dtl.detail_name) prod_name
	, itm.qty
	, ord.payable_amount sale_price
	, 0 cost_price
	, emp.emp_name 
	FROM ord010 ord 
	JOIN ord010_items itm ON itm.ord_pkey = ord.pkey 
	LEFT JOIN customer cust ON cust.cust_id = ord.cust_id 
	LEFT JOIN heal_detail dtl ON dtl.heal_detail_no = itm.heal_detail_no 
	JOIN heal_item hitm ON hitm.heal_item_no = dtl.heal_item_no 
	JOIN heal_master mst ON mst.heal_no = hitm.heal_no 
	JOIN (
	SELECT root_name, therapy_class from report_class WHERE classid= 1
	AND root_name = '美容'
	) rpt ON rpt.therapy_class = hitm.therapy_class 
	LEFT JOIN empp010 emp ON emp.emp_id = ord.create_id
	WHERE YEAR(ord.create_date) = @yr
	AND MONTH(ord.create_date) = @mon 
END
GO
exec rssp_prod_sale_monthly 2011,3


