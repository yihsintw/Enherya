IF OBJECT_ID('rssp_GetProdList') IS NOT NULL
DROP PROC rssp_GetProdList
GO
CREATE PROC rssp_GetProdList
@order_no varchar(20)
, @order_status varchar(10)
, @balance_status varchar(10)
, @cust_name varchar(10)
AS
BEGIN
	SELECT ord.update_date
	, ord.cust_id , cust.cust_name 
	, itm.prod_no , itm.prod_name  
	, itm.prod_spec 
	, itm.prod_name + ' ' + itm.prod_spec AS prodName
	, itm.qty , itm.unit_price 
	, emp.emp_code, emp.emp_name 
	, ord.is_paidoff
	, ord.is_closed
	FROM ord020 ord
	JOIN ord020_items itm ON itm.orderP_num = ord.orderP_num 
	LEFT JOIN customer cust ON cust.cust_id = ord.cust_id 
	LEFT JOIN empp010 emp ON emp.emp_id  = ord.update_id
	WHERE 1 = CASE WHEN ISNULL(@order_no,'')= '' THEN 1
	WHEN ord.orderP_num = @order_no THEN 1 ELSE 0 END
	AND 1 = CASE WHEN ISNULL(@cust_name,'') = '' THEN 1
	WHEN ord.cust_name LIKE '%' + @cust_name +'%' THEN 1 ELSE 0 END
	AND 1 = CASE WHEN @order_status = 'A' THEN 1
	WHEN @order_status = 'U' AND ISNULL(ord.is_closed ,0) = 0 THEN 1
	WHEN @order_status = 'C' AND ISNULL(ord.is_closed, 0) = 1 THEN 1
	WHEN ISNULL(@order_status,'') = '' AND ISNULL(ord.is_closed, 0) = 0 THEN 1 
	ELSE 0 END
	AND 1 = CASE WHEN @balance_status = 'A' THEN 1
	WHEN @balance_status = 'U' AND ISNULL(ord.is_paidoff ,0) = 0 THEN 1
	WHEN @balance_status = 'P' AND ISNULL(ord.is_paidoff, 0) = 1 THEN 1
	WHEN ISNULL(@balance_status,'') = '' AND ISNULL(ord.is_paidoff, 0) = 0 THEN 1 
	ELSE 0 END
END
GO

rssp_GetProdList '','U','A',null