use clinic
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

rssp_Revenue_Stat 2011,3