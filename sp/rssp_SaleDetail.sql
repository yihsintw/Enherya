IF Object_ID('rssp_SaleDetail') IS NOT NULL
DROP PROC rssp_SaleDetail
GO

CREATE PROC rssp_SaleDetail
@yr int
,@mn int
AS
BEGIN
SELECT convert(date,o1.create_date) sale_date ,emp.emp_name 
, ISNULL((select sum(amount) from ord010_payment where order_num = o1.order_num and payment_type = 'CREDIT'), 0) paid_credit
, o1.order_num
, itm1.heal_detail_no , h3.detail_name 
, h1.root_name, h2.therapy_class 
,* FROM ord010 o1
LEFT JOIN empp010 emp ON emp.emp_id = o1.create_id 
JOIN ord010_items itm1 ON itm1.ord_pkey = o1.pkey 
JOIN heal_detail h3 ON h3.heal_detail_no = itm1.heal_detail_no 
JOIN heal_item h2 ON h2.heal_item_no = h3.heal_item_no 
JOIN heal_master h1 ON h1.heal_no = h2.heal_no 
WHERE year(o1.create_date) = @yr AND MONTH(o1.create_date) = @mn
END
GO

rssp_SaleDetail 2011,3