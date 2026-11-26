USE Clinic
GO

IF OBJECT_ID('rssp_Revenue_Stat_Yr') IS NOT NULL
DROP PROC rssp_Revenue_Stat_Yr
GO

CREATE PROC rssp_Revenue_Stat_Yr
@yr int
AS
DECLARE @c TABLE (
root_name varchar(10)
, therapy_class varchar(20)
, item int
)
DECLARE @cal TABLE (
mon int
, chi varchar(10)
)
BEGIN
	INSERT INTO @cal
	SELECT 1,'一月'
	UNION
	SELECT 2,'二月'
	UNION
	SELECT 3,'三月'
	UNION
	SELECT 4,'四月'
	UNION
	SELECT 5,'五月'
	UNION
	SELECT 6,'六月'
	UNION
	SELECT 7,'七月'
	UNION
	SELECT 8,'八月'
	UNION
	SELECT 9,'九月'
	UNION
	SELECT 10,'十月'
	UNION
	SELECT 11,'十一月'
	UNION
	SELECT 12,'十二月'
	
	INSERT INTO @c 
	SELECT r.root_name, rc.therapy_class, r.item FROM report_class rc
	JOIN therapy_root r ON r.root_name = rc.root_name 
	WHERE rc.classid = 2

	DECLARE @tt TABLE
	(
	mon int
	--,monChi varchar(10)
	,item int
	, root_name varchar(10)
	, therapy_class varchar(20)
	, sale_price int
	, cust_count int
	, new_count int
	)
	
	INSERT INTO @tt
	(mon, item, root_name, therapy_class, sale_price, cust_count, new_count )
	SELECT mon, item, root_name, therapy_class
	, SUM(sale_price) sale_price
	, count(distinct cust_id) cust_count
	, count(distinct new_cust) new_count
	FROM(
		SELECT 
		CASE WHEN c.item is null THEN 
		CASE WHEN F.root_name = '未分類' THEN 5
		WHEN f.root_name = '保養品' THEN 4 ELSE null END
		ELSE c.item END item
		, CASE WHEN C.root_name IS NULL THEN F.root_name ELSE C.root_name END root_name
		, CASE WHEN C.therapy_class IS NULL THEN F.therapy_class  ELSE C.therapy_class END therapy_class
		, F.cust_id 
		, ISNULL(F.sale_price, 0) sale_price
		, ISNULL(F.mon,0) mon 
		, F.new_cust 
		FROM @c C
		FULL JOIN (	
		SELECT CASE WHEN rpt.root_name IS NULL THEN '未分類' ELSE rpt.root_name END root_name
		, CASE WHEN hitm.therapy_class IS NULL THEN '未分類' ELSE hitm.therapy_class END therapy_class  
		--, itm.heal_detail_no 
		,(itm.sale_price - itm.discount) sale_price 
		, cust.cust_id  
		, MONTH(ord.create_date) mon
		, CASE WHEN year(cust.create_date) = @yr AND MONTH(cust.create_date) = MONTH(ord.create_date) THEN ord.cust_id ELSE null END new_cust
		FROM ord010 ord
		JOIN ord010_items itm ON itm.ord_pkey = ord.pkey 
		JOIN heal_detail dtl ON dtl.heal_detail_no = itm.heal_detail_no 
		JOIN heal_item hitm ON hitm.heal_item_no = dtl.heal_item_no 
		LEFT JOIN report_class rpt ON rpt.therapy_class = hitm.therapy_class AND rpt.classid = 2
		LEFT JOIN customer cust ON cust.cust_id = ord.cust_id 
		WHERE YEAR(ord.create_date) = @yr 
		UNION
		SELECT '保養品' root_name
		, '所有產品' therapy_class  
		,	ord.sale_price sale_price 
		, cust.cust_id  
		, MONTH(ord.create_date) mon
		, CASE WHEN year(cust.create_date) = @yr AND MONTH(cust.create_date) = MONTH(ord.create_date) THEN ord.create_id ELSE null END new_cust
		FROM ord020 ord
		--JOIN ord020_items itm ON itm.ord_pkey = ord.pkey 
		LEFT JOIN customer cust ON cust.cust_id = ord.cust_id 
		WHERE YEAR(ord.create_date) = @yr 
		) F ON f.root_name = C.root_name AND f.therapy_class = C.therapy_class 
	) A
	GROUP BY mon, item, root_name, therapy_class
	
	SELECT c.chi 
	, CASE WHEN t.mon IS NULL THEN c.mon ELSE t.mon END mon
	, t.item
	, t.root_name 
	, t.therapy_class 
	, t.sale_price 
	, t.cust_count 
	, t.new_count  
	FROM @cal c
	FULL JOIN @tt t ON t.mon = c.mon
	
END
GO

IF OBJECT_ID('rssp_Revenue_Stat') IS NOT NULL
DROP PROC rssp_Revenue_Stat
GO

CREATE PROC rssp_Revenue_Stat
@yr int, @mn int
AS
DECLARE @T TABLE(
root_name varchar(10) null
, therapy_class varchar(20) null
, sale_price float null
, cust_count int null
, new_cust int null
, sale_perc int null
, cust_perc int null
, new_perc int null
, item int
)
BEGIN

INSERT INTO @T 
(root_name 
, therapy_class 
, sale_price
, cust_count
, new_cust
, item
)

	SELECT 
	ISNULL(C.root_name,FJ.root_name ) root_name
	, ISNULL(C.therapy_class,FJ.therapy_class) therapy_class
	, ISNULL(FJ.sale_price, 0) sale_price
	, ISNULL(FJ.cust_count, 0) cust_count
	, ISNULL(new_cust, 0) new_cust
	, CASE WHEN FJ.root_name = '未分類' THEN 5 
	WHEN FJ.root_name = '保養品' THEN 4 ELSE C.item END item
	FROM
	(SELECT r.root_name, rc.therapy_class, r.item FROM report_class rc
	JOIN therapy_root r ON r.root_name = rc.root_name 
	WHERE rc.classid = 2
	) C
	FULL JOIN (
	SELECT ISNULL(root_name,'未分類') root_name, ISNULL(therapy_class,'未分類') therapy_class, SUM(sale_price) sale_price 
	, count(distinct cust_id) cust_count
	, count(distinct new_cust) new_cust
	FROM (
	SELECT rpt.root_name ,hitm.therapy_class  , itm.heal_detail_no ,itm.qty,  (itm.sale_price - itm.discount) sale_price 
	, cust.cust_id  
	, CASE WHEN year(cust.create_date) = @yr AND MONTH(cust.create_date) = @mn THEN cust.cust_id ELSE null END new_cust
	FROM ord010 ord
	JOIN  ord010_items itm ON itm.ord_pkey = ord.pkey 
	JOIN heal_detail dtl ON dtl.heal_detail_no = itm.heal_detail_no 
	JOIN heal_item hitm ON hitm.heal_item_no = dtl.heal_item_no 
	LEFT JOIN report_class rpt ON rpt.therapy_class = hitm.therapy_class AND rpt.classid = 2
	LEFT JOIN customer cust ON cust.cust_id = ord.cust_id 
	WHERE year(ord.create_date) = @yr
	AND MONTH(ord.create_date) = @mn
	UNION
	--root_name, therapy_class, heal_no, qry, sale_price
	SELECT '保養品' root_name, '所有產品' therapy_class
	, itm2.prod_no, itm2.qty, ord2.sale_price   
	, ord2.cust_id 
	, CASE WHEN year(cust.create_date) = @yr AND MONTH(cust.create_date) = @mn THEN cust.cust_id ELSE null END new_cust
	--, 4 Item
	FROM ord020 ord2
	JOIN ord020_items itm2 ON itm2.orderP_num = ord2.orderP_num 
	LEFT JOIN customer cust ON cust.cust_id = ord2.cust_id 
	WHERE year(ord2.create_date) = @yr 
	AND MONTH(ord2.create_date) = @mn
	) F
	GROUP BY root_name, therapy_class
	) FJ ON FJ.root_name = C.root_name AND FJ.therapy_class = C.therapy_class 
	ORDER BY root_name , therapy_class

UPDATE A
SET sale_perc = CASE WHEN B.total_sale > 0 THEN  ROUND(100 * (A.sale_price / B.total_sale),0) ELSE 0 END
,cust_perc =  CASE WHEN B.total_cust > 0 THEN ROUND(100 * (CONVERT(float,A.cust_count) / B.total_cust ),0) ELSE 0 END
,new_perc =  CASE WHEN B.total_new > 0 THEN  ROUND(100 * (CONVERT(float,A.new_cust) / B.total_new ),0) ELSE 0 END
FROM @T A
JOIN (
SELECT root_name, SUM(sale_price) total_sale, SUM(cust_count) total_cust 
, SUM(new_cust) total_new
FROM @T 
GROUP BY root_name 
) B ON A.root_name = B.root_name 
END

DECLARE @P TABLE
(
root_name varchar(10) null
, therapy_class varchar(20) null
, val float null
, val_type varchar(10)
, grp int
, item int
)
INSERT INTO @P 
SELECT root_name, therapy_class, sale_price, '營收', 1, item
FROM @T

INSERT INTO @P 
SELECT a.root_name, a.therapy_class
, CASE WHEN b.total_sale = 0 THEN 0 ELSE ROUND(100 * (CONVERT(float,a.sale_price) / b.total_sale), 0) END val
, '營收百分比', 2, 1
FROM @T a
JOIN (
SELECT root_name , SUM(sale_price) total_sale FROM @T 
GROUP BY root_name
) b ON b.root_name = a.root_name 

INSERT INTO @P 
SELECT root_name, therapy_class, cust_count , '人數', 3, 1
FROM @T

INSERT INTO @P 
SELECT a.root_name, a.therapy_class
, CASE WHEN b.total_cust = 0 THEN 0 ELSE ROUND(100 * CONVERT(float,a.cust_count) / b.total_cust, 0)  END cust_count 
, '人數百分比', 4, 1
FROM @T a
JOIN (
SELECT root_name, SUM(cust_count) total_cust
FROM @T 
GROUP BY root_name 
) b ON b.root_name = a.root_name 



INSERT INTO @P 
SELECT root_name, therapy_class, new_cust , '新客人數', 5, 1
FROM @T

INSERT INTO @P 
SELECT a.root_name, a.therapy_class
, CASE WHEN b.total_new  = 0 THEN 0 ELSE ROUND(100 * CONVERT(float,a.new_cust ) / b.total_new , 0)  END new_count 
, '新客百分比', 6, 1
FROM @T a
JOIN (
SELECT root_name, SUM(new_cust ) total_new
FROM @T 
GROUP BY root_name 
) b ON b.root_name = a.root_name 

SELECT * FROM @P 
--SELECT * FROM @T 
GO

IF OBJECT_ID('rssp_prod_sale_monthly') IS NOT NULL
DROP PROC rssp_prod_sale_monthly
GO

CREATE PROC rssp_prod_sale_monthly
@yr int
, @mon int
, @endyr int
, @endmn int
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
	WHERE CONVERT(date,ord.create_date) >= CONVERT(date,CONVERT(varchar,@yr) +'/' + CONVERT(varchar,@mon) + '/01')
	AND CONVERT(date,ord.create_date) < DateAdd(m,1,CONVERT(date,CONVERT(varchar,@endyr) +'/' + CONVERT(varchar,@endmn) + '/01'))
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
	WHERE CONVERT(date,ord.create_date) >= CONVERT(date,CONVERT(varchar,@yr) +'/' + CONVERT(varchar,@mon) + '/01')
	AND CONVERT(date,ord.create_date) < DateAdd(m,1,CONVERT(date,CONVERT(varchar,@endyr) +'/' + CONVERT(varchar,@endmn) + '/01'))
END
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

IF OBJECT_ID('rssp_getTotalPayment') IS NOT NULL
DROP PROC rssp_getTotalPayment
GO

CREATE PROC rssp_getTotalPayment
@d date
AS
DECLARE @firstD date
BEGIN
	SET @firstD = convert(date,(convert(varchar,month(@d)) + '/01/' + convert(varchar,year(@d))))
	--select ISNULL((
	SELECT * 
	--sum(amount)
	FROM ord010_payment 
	WHERE convert(date,create_date) between @firstD AND @d
	--),0) TotalBalance
END
GO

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

IF OBJECT_ID('rssp_getPayableTotal') IS NOT NULL
DROP PROC rssp_getPayableTotal
GO

CREATE PROC rssp_getPayableTotal
@d date
AS
DECLARE @firstD date
BEGIN
	SET @firstD = convert(date,(convert(varchar,month(@d)) + '/01/' + convert(varchar,year(@d))))
	--select ISNULL((
	SELECT order_num, cust_id, payable_amount, create_date , is_paidoff   
	--sum(amount)
	FROM ord010 
	WHERE convert(date,create_date) between @firstD AND @d
	--),0) TotalBalance
END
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
--, o2.sale_price 
, ISNULL((
SELECT SUM(amount) amount FROM ord020_payment 
WHERE 1 = CASE WHEN ISNULL(@pt,'') = '' THEN 1 WHEN payment_type = @pt THEN 1 ELSE 0 END 
AND orderP_num = o2.orderP_num
), 0) sale_price 

, '產品' therap_class  
, cust.cust_name 
, emp.emp_name
FROM ord020 o2
JOIN ord020_items i2 ON i2.orderP_num = o2.orderP_num 
LEFT JOIN customer cust ON cust.cust_id = o2.cust_id 
LEFT JOIn empp010 emp ON emp.emp_id = o2.create_id 
WHERE year(o2.create_date) = @yr 
AND month(o2.create_date) = @mon 
--AND 1 = CASE WHEN ISNULL(@pt,'') = '' THEN 1 WHEN o2.payment_type = @pt THEN 1 ELSE 0 END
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

IF Object_ID('rssp_cash_bonus') IS NOT NULL
Drop Proc rssp_cash_bonus
GO

CREATE PROC rssp_cash_bonus
@yr int, @mn int
AS
BEGIN
SELECT emp_name, emp_id , ISNULL(create_date,CONVERT(date, convert(varchar,@yr) + '/' + convert(varchar,@mn) + '/1')) create_date , order_num , amount  FROM (
SElECT emp1.emp_name, emp1.emp_id
, A.create_date, A.order_num, ISNULL(A.amount, 0) amount
FROM (
SELECT emp.emp_name , emp.emp_id , ord.create_date, ord.order_num
, ISNULL(sum(p.amount), 0) amount
FROM ord010 ord
JOIN empp010 emp ON emp.emp_id = ord.create_id 
LEFT JOIN ord010_payment p ON p.order_num = ord.order_num AND p.payment_type = 'CASH'
WHERE Year(CONVERT(date,ord.create_date)) = @yr
AND MONTH(ord.create_date) = @mn 
GROUP BY emp.emp_name , emp.emp_id , ord.create_date, ord.order_num
) A
full join empp010 emp1 ON emp1.emp_id = A.emp_id 
UNION
SElECT emp1.emp_name, emp1.emp_id
, A.create_date, A.order_num, ISNULL(A.amount, 0) amount
FROM (
SELECT emp.emp_name , emp_id , ord.create_date, ord.orderP_num order_num
--, ord.sale_price amount
, ISNULL(sum(p.amount), 0) amount
FROM ord020 ord
JOIN empp010 emp ON emp.emp_id = ord.create_id 
LEFT JOIN ord020_payment p ON p.orderP_num = ord.orderP_num AND p.payment_type = 'CASH'
WHERE Year(CONVERT(date,ord.create_date)) = @yr
AND MONTH(ord.create_date) = @mn 
--AND ord.is_paidoff = 1 AND ord.payment_type = 'CASH'
GROUP BY emp.emp_name , emp.emp_id , ord.create_date, ord.orderP_num
) A
full join empp010 emp1 ON emp1.emp_id = A.emp_id 
) F
WHERE EXISTS(
SELECT * FROM sec_EmpInPosition ep
JOIN sec_Position pos ON pos.position_id = ep.position_id 
WHERE ep.emp_id = F.emp_id 
AND pos.position not in ('醫生','經理', '系統管理員')
)
END
GO

IF OBJECT_ID('rssp_BalanceDailyReport') IS NOT NULL
DROP PROC rssp_BalanceDailyReport
GO

CREATE PROC rssp_BalanceDailyReport
@d date
AS
BEGIN

SELECT  
cust_id, cust_name , create_date
, SUM(payable_amount) payable_amount
, sum(balance) balance
, sum(cash_paidoff) cash_paidoff
, SUM(credit_paidoff) credit_paidoff
, SUM(cash_payable) cash_payable
, SUM(credit_payable) credit_payable
, SUM(other_cash) other_cash
, SUM(other_credit) other_credit
, CASE WHEN EXISTS(SELECT * FROM customer WHERE CONVERT(date,create_date) = CONVERT(date,@d) 
AND cust_name = cust_name ) THEN 'Y' ELSE 'N' END IsNewCust
FROM (
SELECT ord.cust_id, ord.cust_name, convert(date,create_date) create_date
, payable_amount
, CASE WHEN ISNULL(ord.balance,0) = 0 THEN ISNULL((SELECT SUM(ISNULL(amount,0)) FROM ord010_payment WHERE order_num = ord.order_num AND payment_type='CASH'),0) ELSE 0 END cash_paidoff
, CASE WHEN ISNULL(ord.balance,0) = 0 THEN ISNULL((SELECT SUM(ISNULL(amount,0)) FROM ord010_payment WHERE order_num = ord.order_num AND payment_type='CREDIT'),0) ELSE 0 END credit_paidoff
, CASE WHEN ISNULL(ord.balance,0) = 1 THEN ISNULL((SELECT SUM(ISNULL(amount,0)) FROM ord010_payment WHERE order_num = ord.order_num AND payment_type='CASH'),0) ELSE 0 END cash_payable
, CASE WHEN ISNULL(ord.balance,0) = 1 THEN ISNULL((SELECT SUM(ISNULL(amount,0)) FROM ord010_payment WHERE order_num = ord.order_num AND payment_type='CREDIT'),0) ELSE 0 END credit_payable
, ord.balance
, 0 other_cash
, 0 other_credit
FROM (
SELECT o1.order_num, c.cust_id, c.cust_name, o1.payable_amount
,  o1.payable_amount - ISNULL((SELECT SUM(ISNULL(amount,0)) FROM ord010_payment WHERE order_num = o1.order_num),0) balance
, convert(varchar,o1.create_date,111) create_date 
FROM ord010 o1
JOIN customer c ON c.cust_id = o1.cust_id 
) ord
WHERE CONVERT(date,create_date)  = @d 
UNION
SELECT A.cust_id, C.cust_name, convert(date,B.create_date) create_date
, 0 payable_amount
, 0 cash_paidoff
, 0 credit_paidoff
, 0 cash_payable
, 0 credit_payable
, 0 balance
, CASE WHEN B.payment_type = 'CASH' THEN B.amount ELSE 0 END other_cash
, CASE WHEN B.payment_type = 'CREDIT' THEN B.amount ELSE 0 END other_credit
FROM ord010 A
JOIN ord010_payment B ON B.order_num = A.order_num 
JOIN customer C ON C.cust_id = A.cust_id
WHERE CONVERT(date,B.create_date) = CONVERT(date,@d ) 
AND CONVERT(date,A.create_date) < CONVERT(date,@d)
UNION
SELECT A.cust_name , A.cust_name --, C.cust_id, C.cust_name
, CONVERT(date,CONVERT(varchar,A.create_date,111)) create_date   
, A.sale_price payable_amount
, ISNULL((SELECT sum(amount) FROM ord020_payment WHERE orderP_num = A.orderP_num AND payment_type = 'CASH'),0) cash_paidoff
, ISNULL((SELECT sum(amount) FROM ord020_payment WHERE orderP_num = A.orderP_num AND payment_type = 'CREDIT'),0) credit_paidoff
--, CASE WHEN A.is_paidoff = 1 AND A.payment_type = 'CASH' THEN A.sale_price ELSE 0 END cash_paidoff
--, CASE WHEN A.is_paidoff = 1 AND A.payment_type = 'CREDIT' THEN A.sale_price ELSE 0 END credit_paidoff
, 0 cash_payable
, 0 credit_payable
--, CASE WHEN A.is_paidoff = 0 THEN A.sale_price ELSE 0 END balance
, A.sale_price - ISNULL((SELECT sum(amount) FROM ord020_payment WHERE orderP_num = A.orderP_num),0) balance
, 0 other_cash
, 0 other_credit
FROM ord020 A
--JOIN ord020_items B ON B.orderP_num = A.orderP_num 
--JOIN customer C ON C.cust_id = A.cust_id 
WHERE CONVERT(date,CONVERT(varchar,A.create_date,111)) = @d 
) ord1
GROUP BY cust_id, cust_name , create_date

END
GO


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

IF OBJECT_ID('rssp_invoice_list') IS NOT NULL
DROP PROC rssp_invoice_list
GO

CREATE PROC rssp_invoice_list
@yr int, @mn int
, @endyr int, @endmn int
AS
BEGIN
SELECT CONVERT(date,p.create_date) invoice_date, c.cust_name, p.amount
, ISNULL(p.invoice_no, '') AS invoice_no, CASE WHEN p.invoice_type = '2' THEN '二聯式'
WHEN p.invoice_type = '3' THEN '三聯式' ELSE '' END invoice_type    
, o.order_num 
FROM ord010_payment p
JOIN ord010 o ON o.order_num = p.order_num 
JOIN customer c ON c.cust_id = o.cust_id 
WHERE CONVERT(date,p.create_date) >= CONVERT(date,CONVERT(varchar,@yr) +'/' + CONVERT(varchar,@mn) + '/01')
AND CONVERT(date,p.create_date) < DateAdd(m,1,CONVERT(date,CONVERT(varchar,@endyr) +'/' + CONVERT(varchar,@endmn) + '/01'))
UNION
SELECT CONVERT(date,p.create_date) invoice_date, c.cust_name, p.amount
, ISNULL(p.invoice_no, '') AS invoice_no, CASE WHEN p.invoice_type = '2' THEN '二聯式'
WHEN p.invoice_type = '3' THEN '三聯式' ELSE '' END invoice_type    
, o.orderP_num 
FROM ord020_payment p
JOIN ord020 o ON o.orderP_num  = p.orderP_num 
JOIN customer c ON c.cust_id = o.cust_id 
WHERE CONVERT(date,p.create_date) >= CONVERT(date,CONVERT(varchar,@yr) +'/' + CONVERT(varchar,@mn) + '/01')
AND CONVERT(date,p.create_date) < DateAdd(m,1,CONVERT(date,CONVERT(varchar,@endyr) +'/' + CONVERT(varchar,@endmn) + '/01'))

END
GO

IF OBJECT_ID('rssp_SelfProdCostMonthly') IS NOT NULL
DROP PROC rssp_SelfProdCostMonthly
GO
CREATE PROC rssp_SelfProdCostMonthly
 @yr int
, @mn int
, @endyr int
, @endmn int
AS
DECLARE @closed_date datetime
DECLARE @t TABLE
(
prod_no varchar(20)
, avg_price float
)
BEGIN
	IF EXISTS(SELECT  * FROM inv_closed_date)
	BEGIN
		SELECT @closed_date = max(closed_date) FROM inv_closed_date --ORDER BY closed_date DESC
	END
	INSERT INTO @t
	SELECT prod_no, ISNULL(SUM( unit_price)/count(unit_price),0) average__price FROM Inv010 inv
	WHERE status = 'A'
	AND 1 = CASE WHEN @closed_date IS NULL THEN 1 WHEN create_date >= @closed_date THEN 1 ELSE 0 END
	GROUP BY prod_no
		
	SELECT inv.*, prod.avg_price unit_cost 
	, emp.emp_name 
	FROM Inv010 inv
	LEFT JOIN @t prod ON prod.prod_no = inv.prod_no 
	LEFT JOIN empp010 emp ON emp.emp_id = inv.create_id 
	WHERE CONVERT(date,inv.create_date) >= CONVERT(date,CONVERT(varchar,@yr) +'/' + CONVERT(varchar,@mn) + '/01')
	AND CONVERT(date,inv.create_date) < DateAdd(m,1,CONVERT(date,CONVERT(varchar,@endyr) +'/' + CONVERT(varchar,@endmn) + '/01'))
	AND inv.claim_type = '自用'
END
GO

IF OBJECT_ID('rssp_ConsumeItemCostMonthly') IS NOT NULL
DROP PROC rssp_ConsumeItemCostMonthly
GO
CREATE PROC rssp_ConsumeItemCostMonthly
 @yr int
, @mn int
, @endyr int
, @endmn int
AS
DECLARE @closed_date datetime
DECLARE @Beg TABLE
(
prod_no varchar(20)
, qty int 
)
DECLARE @pkey_closed_date uniqueidentifier
DECLARE @Cur TABLE
(
create_date date
, emp_name varchar(10)
, prod_no varchar(30)
, prod_name varchar(50)
, prod_spec varchar(50)
, qty int
, unit_cost float
)

DECLARE @t TABLE
(
prod_no varchar(20)
, avg_price float
)

BEGIN
	IF EXISTS(SELECT  * FROM inv_closed_date)
	BEGIN
		SELECT @closed_date = max(closed_date) FROM inv_closed_date --ORDER BY closed_date DESC
		SELECT @pkey_closed_date = pkey_closed_date FROM inv_closed_date WHERE closed_date = @closed_date 
	END
	
	INSERT INTO @t
	--SELECT prod_no, ISNULL(SUM( unit_price)/count(unit_price),0) average__price FROM Inv010 inv
	SELECT prod_no, ISNULL(avg(unit_price),0) average__price FROM Inv010 inv
	WHERE status = 'A'
	AND 1 = CASE WHEN @closed_date IS NULL THEN 1 WHEN create_date >= @closed_date THEN 1 ELSE 0 END
	GROUP BY prod_no
	
	IF @pkey_closed_date IS NOT NULL
	BEGIN
	INSERT INTO @Beg
	SELECT prod_no, real_stock FROM inv_closed 
	WHERE pkey_closed_date = @pkey_closed_date 
	END

	INSERT INTO @Cur 
	SELECT CONVERT(date,inv.create_date) create_date  
	, emp.emp_name
	, inv.prod_no 
	, inv.prod_name 
	, inv.prod_spec 
	, inv.qty 
	, CASE WHEN avgT.avg_price IS NOT NULL THEN avgT.avg_price 
	ELSE ISNULL((SELECT avg(sup_price) FROM prod_sup WHERE prod_no = inv.prod_no),0)
	END unit_cost
	FROM inv010 inv
	LEFT JOIN prod010 prod ON prod.prod_no = inv.prod_no 
	JOIN prod_category cat ON cat.pkey_cat = prod.pkey_cat 
	LEFT JOIN empp010 emp ON emp.emp_id = inv.create_id
	LEFT JOIN @t avgT ON avgT.prod_no = inv.prod_no 
	WHERE CONVERT(date,inv.create_date) >= CONVERT(date,CONVERT(varchar,@yr) +'/' + CONVERT(varchar,@mn) + '/01')
	AND CONVERT(date,inv.create_date) < DateAdd(m,1,CONVERT(date,CONVERT(varchar,@endyr) +'/' + CONVERT(varchar,@endmn) + '/01'))
	AND cat.prod_cat like '%耗用類%'
	AND inv.status = 'R'
	
	
	SELECT * FROM @cur
	UNION ALL
	SELECT DateAdd(d,-1,CONVERT(date, convert(varchar,@yr) + '/' + convert(varchar,@mn) + '/01')) CDate
	, '系統' emp_name
	, A.prod_no
	, A.prod_name 
	, A.prod_spec 
	, ISNULL(B.qty,0) qty
	, A.unit_cost 
	FROM @cur A
	LEFT JOIN @Beg B ON b.prod_no = A.prod_no 	
END
GO

IF OBJECT_ID('sp_get_inv_list') IS NOT NULL
DROP PROC sp_get_inv_list
GO
-- =============================================
-- Author:		<Author,,Name>
-- Create date: <Create Date,,>
-- Description:	<Description,,>
-- =============================================
CREATE PROCEDURE sp_get_inv_list
@pkeyCD uniqueidentifier
AS
DECLARE @dteCloseDate datetime
DECLARE @inv_closed TABLE
(
	[pkey] [uniqueidentifier],
	[pkey_closed_date] [uniqueidentifier],
	[pkey_cat] [uniqueidentifier],
	[prod_cat] [varchar](20),
	[prod_no] [varchar](10),
	[prod_name] [varchar](50),
	[prod_spec] [varchar](50),
	[prod_unit] [varchar](10),
	[qty_closed] [int],
	[qty_add] [int],
	[qty_remove] [int],
	[bias] [int],
	[real_stock] [int],
	[qty_shared] [int],
	[sale_qty] [int],
	[sale_amount] [float]
)
BEGIN
	SET NOCOUNT ON;
	
	IF @pkeyCD IS NOT NULL
	BEGIN
		INSERT INTO @inv_closed 
		(pkey,pkey_closed_date, pkey_cat, prod_cat  ,prod_no,prod_name,prod_spec,prod_unit,qty_closed,qty_add,qty_remove,bias, real_stock, qty_shared)
		SELECT
		ic.pkey,ic.pkey_closed_date, ic.pkey_cat, pc.prod_cat,ic.prod_no
		,ic.prod_name,ic.prod_spec,ic.prod_unit
		,ic.qty_closed,ic.qty_add,ic.qty_remove,ic.bias
		,ic.real_stock
		, ic.qty_shared
		FROM inv_closed  ic
		LEFT JOIN prod_category pc ON pc.pkey_cat = ic.pkey_cat
		WHERE pkey_closed_date = @pkeyCD 
		
	END
	ELSE
	BEGIN
		INSERT INTO @inv_closed 
		(pkey_cat, prod_cat , prod_no,prod_name,prod_spec,prod_unit, qty_closed, qty_add, qty_remove )
		SELECT p.pkey_cat, pc.prod_cat, p.prod_no,p.prod_name,p.prod_spec,p.prod_unit
		, 0,0,0
		FROM prod010 p
		LEFT JOIN prod_category pc ON pc.pkey_cat = p.pkey_cat	
					
		--取得目前結案庫存	
		SELECT top 1 @pkeyCD = pkey_closed_date, @dteCloseDate = closed_date 
		FROM inv_closed_date 
		ORDER BY closed_date DESC

		IF @pkeyCD IS NOT NULL
		BEGIN
			UPDATE A
			SET A.qty_closed  = ISNULL(B.real_stock , 0)
			, A.qty_add = ISNULL(B.qty_add, 0)
			, A.qty_remove = ISNULL(B.qty_remove, 0)
			, A.sale_amount = ISNULL(B.sale_amount, 0)
			, A.sale_qty = ISNULL(B.sale_qty, 0)
			FROM @inv_closed A
			LEFT JOIN inv_closed B ON A.prod_no = B.prod_no AND B.pkey_closed_date = @pkeyCD 
		END
		
		UPDATE A
		SET pkey = NEWID()
		, A.qty_add = ISNULL(B.qty ,0)
		, A.qty_remove = ISNULL(C.qty,0)
		, A.qty_shared = ISNULL(D.qty_shared,0)
		, A.sale_amount = ISNULL(E.sale_amount ,0)
		, A.sale_qty = ISNULL(E.sale_qty ,0)
		FROM @inv_closed A
		LEFT JOIN (
		SELECT prod_no , SUM(qty) qty FROM Inv010 
		WHERE 1 = CASE WHEN @dteCloseDate IS NULL ThEN 1 
		WHEN create_date >= @dteCloseDate THEN 1
		ELSE 0 END
		AND status = 'A' --收取的貨物
		GROUP BY prod_no ) B ON B.prod_no = A.prod_no 
		LEFT JOIN (
		SELECT prod_no , SUM(qty) qty FROM Inv010 
		WHERE 1 = CASE WHEN @dteCloseDate IS NULL ThEN 1 
		WHEN create_date >= @dteCloseDate THEN 1
		ELSE 0 END
		AND status = 'R' --取出的貨物
		GROUP BY prod_no ) C ON C.prod_no = A.prod_no 
		LEFT JOIN (
		SELECT prod_no, sum(qty) qty_shared FROM inv_shared_items
		WHERE is_closed = 0
		GROUP BY prod_no
		) D ON D.prod_no = A.prod_no 
		LEFT JOIN (
		SELECT oi.prod_no,SUM(oi.qty) sale_qty, sum(oi.qty * oi.unit_price ) sale_amount 
		FROM ord020 o
		JOIN ord020_items oi ON oi.orderP_num = o.orderP_num 
		WHERE 1 = CASE WHEN @dteCloseDate IS NULL ThEN 1 
		WHEN o.update_date >= @dteCloseDate THEN 1
		ELSE 0 END
		AND o.is_claimed = 1
		GROUP BY oi.prod_no 
		) E ON E.prod_no = A.prod_no
		
	END
	
    SELECT A.* FROM @inv_closed A
    LEFT JOIN prod_category B ON B.pkey_cat = A.pkey_cat 
    ORDER BY B.update_date
    
END
GO