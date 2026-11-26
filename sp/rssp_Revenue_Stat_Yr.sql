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

exec rssp_Revenue_Stat_Yr 2011