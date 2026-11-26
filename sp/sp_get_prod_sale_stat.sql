USE clinic
GO

IF OBJECT_ID('sp_get_prod_sale_stat') IS NOT NULL
DROP PROC sp_get_prod_sale_stat
GO 

CREATE PROC sp_get_prod_sale_stat
@yr int
,@mn int
AS
BEGIN
/*
SELECT ord.order_num , itm.prod_no, ord.create_date, itm.qty FROM ord010 ord 
 JOIN ord020_items itm ON ord.order_num = itm.orderP_num 
 WHERE YEAR(ord.create_date) = @yr AND MONTH(ord.create_date) = @mn
 */

 SELECT ir.item_name
 , prod.pkey_root  
 , sc.prod_sub_cat 
 , prod.pkey_sub_cat 
 , cat.prod_cat 
 , prod.pkey_cat 
 , prod.prod_no 
 , prod.prod_name 
 , prod.prod_spec 
 , prod.prod_unit 
 , SUM(ISNULL(ord1.qty, 0)) qty
 --,prod,* 
 FROM prod010 prod
 LEFT JOIN item_root ir ON ir.pkey_root = prod.pkey_root 
 LEFT JOIN prod_sub_category sc ON sc.pkey_sub_cat = prod.pkey_sub_cat 
 LEFT JOIN prod_category cat ON cat.pkey_cat = prod.pkey_cat 
 --LEFT JOIN ord020_items ordItem ON ordItem.prod_no = prod.prod_no
 LEFT JOIN (
 SELECT ord.order_num , itm.prod_no, ord.create_date, itm.qty  
 FROM ord010 ord 
 JOIN ord020_items itm ON ord.order_num = itm.orderP_num 
 WHERE YEAR(ord.create_date) = @yr AND MONTH(ord.create_date) = @mn) ord1 ON ord1.prod_no = prod.prod_no 
 
 --WHERE YEAR(ord.create_date) = @yr AND MONTH(ord.create_date) = @mn 
 GROUP BY ir.item_name
 , prod.pkey_root  
 , sc.prod_sub_cat 
 , prod.pkey_sub_cat 
 , cat.prod_cat 
 , prod.pkey_cat 
 , prod.prod_no 
 , prod.prod_name 
 , prod.prod_spec 
 , prod.prod_unit 
 ORDER BY SUM(ISNULL(ord1.qty, 0)) DESC, prod.prod_no
END
GO

exec sp_get_prod_sale_stat 2011, 7
/*
select b.create_date,* from ord020_items a
LEFT join ord010 b on b.order_num  = a.orderp_num where a.prod_no = 'A1004'
*/