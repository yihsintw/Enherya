use clinic
go

if object_id('sp_cust_saleitems') is not null
drop proc sp_cust_saleitems
go 

create proc sp_cust_saleitems
@cust_id varchar(20)
, @startDate date
, @endDate date
as
begin
select ord.cust_id, itm.heal_detail_no
, rtrim(mst.item_name) + '/' + rtrim(hitm.item_name) + '/' + rtrim(dtl.detail_name) prod_name
, SUM(itm.qty)qty
, SUM(sale_price) sale_price
, SUM(discount) discount
from ord010 ord
join ord010_items itm on itm.ord_pkey = ord.pkey 
left join heal_detail dtl on dtl.heal_detail_no = itm.heal_detail_no 
left join heal_item hitm on hitm.heal_item_no = dtl.heal_item_no
left join heal_master mst on mst.heal_no = hitm.heal_no 
where CONVERT(date, ord.create_date) between @startDate and @endDate 
and ord.cust_id = @cust_id 
group by ord.cust_id, itm.heal_detail_no
, rtrim(mst.item_name) + '/' + rtrim(hitm.item_name) + '/' + rtrim(dtl.detail_name)
UNION
select ord.cust_id, itm.prod_no 
, prod.prod_name 
, SUM(itm.qty)qty
, SUM(sale_price) sale_price
, 0 discount
from ord010 ord
join ord020_items itm on itm.orderP_num  = ord.order_num
left join prod010 prod on prod.prod_no = itm.prod_no 
where CONVERT(date, ord.create_date) between @startDate and @endDate 
and ord.cust_id = @cust_id 
group by ord.cust_id, itm.prod_no 
, prod.prod_name 



end
go 
sp_cust_saleitems '00001','2011/01/01','2011/07/31'