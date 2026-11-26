use clinic
GO
IF OBJECT_ID('sp_track_operate_cust') IS NOT NULL
DROP PROC sp_track_operate_cust
GO

CREATE PROC sp_track_operate_cust
@afterDays int
AS
BEGIN
	--雷射
	SELECT '雷射' op_type ,ord.order_num, ord.cust_id
	, cust.cust_name 
	, hItm.item_name 
	, ordItem.pkey 
	, ordItem.heal_detail_no
	, dtl.detail_name
	, max(litm.create_date) operate_date
	, count(cmt.comment) cmt_count
	FROM therapy_laser l
	JOIN therapy_laser_items litm ON litm.laser_pkey = l.pkey
	JOIN ord010_items ordItem ON ordItem.pkey = l.pkey 
	JOIN ord010 ord ON ord.pkey = ordItem.ord_pkey
	LEFT JOIN customer cust ON cust.cust_id = ord.cust_id 
	LEFT JOIN heal_detail dtl ON dtl.heal_detail_no = ordItem.heal_detail_no 
	LEFT JOIN heal_item hItm ON hItm.heal_item_no = dtl.heal_item_no 
	LEFT JOIN therapy_after_comment cmt ON cmt.pkey_item = ordItem.pkey 
	--JOIN ord010_items itm ON itm.pkey = tt.
	WHERE CONVERT(date,litm.create_date) >= CONVERT(date, DATEADD(d, -@afterDays, GETDATE()))
	GROUP BY ord.order_num, ord.cust_id
	, cust.cust_name 
	, hItm.item_name 
	, ordItem.pkey 
	, ordItem.heal_detail_no
	, dtl.detail_name
	UNION
	--針/理療
	SELECT '針/理療' op_type , ord.order_num, ord.cust_id
	, cust.cust_name 
	, hItm.item_name 
	, ordItem.pkey 
	, ordItem.heal_detail_no
	, dtl.detail_name
	, max(litm.create_date) operate_date
	, count(cmt.comment) cmt_count
	FROM therapy_niddle  l
	JOIN therapy_niddle_items litm ON litm.niddle_pkey = l.pkey
	JOIN ord010_items ordItem ON ordItem.pkey = l.pkey 
	JOIN ord010 ord ON ord.pkey = ordItem.ord_pkey
	LEFT JOIN customer cust ON cust.cust_id = ord.cust_id 
	LEFT JOIN heal_detail dtl ON dtl.heal_detail_no = ordItem.heal_detail_no 
	LEFT JOIN heal_item hItm ON hItm.heal_item_no = dtl.heal_item_no 
	LEFT JOIN therapy_after_comment cmt ON cmt.pkey_item = ordItem.pkey 
	--JOIN ord010_items itm ON itm.pkey = tt.
	WHERE CONVERT(date,litm.create_date) >= CONVERT(date, DATEADD(d, -@afterDays, GETDATE()))
	GROUP BY ord.order_num, ord.cust_id
	, cust.cust_name 
	, hItm.item_name 
	, ordItem.pkey 
	, ordItem.heal_detail_no
	, dtl.detail_name
	UNION
	--微整/溶脂
	SELECT '微整/溶脂' op_type , ord.order_num, ord.cust_id
	, cust.cust_name 
	, hItm.item_name 
	, ordItem.pkey 
	, ordItem.heal_detail_no
	, dtl.detail_name
	, max(litm.measure_date) operate_date
	, count(cmt.comment) cmt_count
	FROM therapy_micro l
	JOIN therapy_micro_log litm ON litm.pkey_micro = l.pkey
	JOIN ord010_items ordItem ON ordItem.pkey = l.pkey 
	JOIN ord010 ord ON ord.pkey = ordItem.ord_pkey
	LEFT JOIN customer cust ON cust.cust_id = ord.cust_id 
	LEFT JOIN heal_detail dtl ON dtl.heal_detail_no = ordItem.heal_detail_no 
	LEFT JOIN heal_item hItm ON hItm.heal_item_no = dtl.heal_item_no 
	LEFT JOIN therapy_after_comment cmt ON cmt.pkey_item = ordItem.pkey 
	--JOIN ord010_items itm ON itm.pkey = tt.
	WHERE CONVERT(date,litm.measure_date) >= CONVERT(date, DATEADD(d, -@afterDays, GETDATE()))
	GROUP BY ord.order_num, ord.cust_id
	, cust.cust_name 
	, hItm.item_name 
	, ordItem.pkey 
	, ordItem.heal_detail_no
	, dtl.detail_name
	UNION
	--手術
	SELECT '手術' op_type , ord.order_num, ord.cust_id
	, cust.cust_name 
	, hItm.item_name 
	, ordItem.pkey 
	, ordItem.heal_detail_no
	, dtl.detail_name
	, max(litm.operate_date) operate_date
	, count(cmt.comment) cmt_count
	FROM therapy_operate   l
	JOIN therapy_operate_log litm ON litm.pkey_operate  = l.pkey
	JOIN ord010_items ordItem ON ordItem.pkey = l.pkey 
	JOIN ord010 ord ON ord.pkey = ordItem.ord_pkey
	LEFT JOIN customer cust ON cust.cust_id = ord.cust_id 
	LEFT JOIN heal_detail dtl ON dtl.heal_detail_no = ordItem.heal_detail_no 
	LEFT JOIN heal_item hItm ON hItm.heal_item_no = dtl.heal_item_no 
	LEFT JOIN therapy_after_comment cmt ON cmt.pkey_item = ordItem.pkey 
	--JOIN ord010_items itm ON itm.pkey = tt.
	WHERE CONVERT(date,litm.operate_date) >= CONVERT(date, DATEADD(d, -@afterDays, GETDATE()))
	GROUP BY ord.order_num, ord.cust_id
	, cust.cust_name 
	, hItm.item_name 
	, ordItem.pkey 
	, ordItem.heal_detail_no
	, dtl.detail_name
	/*
	SELECT * FROM therapy_niddle 
	
	SELECT * FROM therapy_micro 
	
	SELECT * FROM therapy_operate 
	*/
END
GO
exec sp_track_operate_cust 120