USE clinic_taipei
GO

IF Object_ID('sp_getComm_OperateDoctorBonus') IS NOT NULL
DROP PROC sp_getComm_OperateDoctorBonus
GO

CREATE PROC sp_getComm_OperateDoctorBonus
@emp_id varchar(30)
, @yr int=null
,@mon int=null
AS
DECLARE @position_id int
DECLARE @position varchar(30)
DECLARE @hour_bonus int

DECLARE @ITM Table(
operate_date date
, order_num varchar(30)
, cust_id varchar(20)
, cust_name varchar(30)
, pkey_item uniqueidentifier
, heal_detail_no varchar(30)
, sale_count int
, comm_cost_unit int
, anesthesia_cost_unit int
, used_count int
, perc float
, real_receiving int
, real_receiving_cal int
, comm_cost int
, anesthesia_cost int

)
DECLARE @log_type varchar(10)
BEGIN
	SET @position_id = (SELECT position_id 
	FROM sec_position 
	WHERE position = '醫生')
	
	--雷射
	INSERT INTO @ITM
	(operate_date, order_num, pkey_item, heal_detail_no, sale_count, used_count)
	SELECT convert(date,itm.create_date) ,ord.order_num, oitm.pkey , oitm.heal_detail_no, oitm.sale_count 
	--,hitm.comm_cost, hitm.anesthesia_cost
	, count(itm.doctor) op_count
	FROM therapy_laser_items itm
	JOIN therapy_laser l ON l.pkey = itm.laser_pkey 
	JOIN ord010_items oitm ON oitm.pkey = l.pkey 
	JOIN ord010 ord ON ord.pkey = oitm.ord_pkey 
	WHERE doctor = @emp_id
	AND YEAR(itm.create_date) = @yr
	AND MONTH(itm.create_date) = @mon 
	GROUP BY convert(date,itm.create_date), ord.order_num, oitm.pkey, oitm.heal_detail_no, oitm.sale_count 
	
	--針理療	
	INSERT INTO @ITM
	(operate_date, order_num, pkey_item, heal_detail_no, sale_count, used_count)
	SELECT convert(date,itm.create_date), ord.order_num, oitm.pkey, oitm.heal_detail_no, oitm.sale_count, count(itm.doctor) op_count 
	FROM therapy_niddle_items itm
	JOIN therapy_niddle n ON n.pkey = itm.niddle_pkey 
	JOIN ord010_items oitm ON oitm.pkey = n.pkey 
	JOIN ord010 ord ON ord.pkey = oitm.ord_pkey 
	WHERE doctor = @emp_id
	AND YEAR(itm.create_date) = @yr
	AND MONTH(itm.create_date) = @mon 
	GROUP BY convert(date,itm.create_date), ord.order_num, oitm.pkey, oitm.heal_detail_no, oitm.sale_count 
	
	--微整型
	INSERT INTO @ITM
	(operate_date, order_num, pkey_item, heal_detail_no, sale_count, used_count)
	SELECT convert(date, itm.create_date),ord.order_num, oitm.pkey, oitm.heal_detail_no, oitm.sale_count, count(itm.doctor) op_count 
	FROM therapy_micro_items itm
	JOIN therapy_micro m ON m.pkey = itm.micro_pkey 
	JOIN ord010_items oitm ON oitm.pkey = m.pkey 
	JOIN ord010 ord ON ord.pkey = oitm.ord_pkey 
	WHERE doctor = @emp_id
	AND YEAR(itm.create_date) = @yr
	AND MONTH(itm.create_date) = @mon 
	GROUP BY convert(date, itm.create_date), ord.order_num, oitm.pkey, oitm.heal_detail_no, oitm.sale_count 
	
	--溶脂/手術
	INSERT INTO @ITM
	(operate_date, order_num, pkey_item, heal_detail_no, sale_count, used_count)
	SELECT df.operate_date, ord.order_num, oitm.pkey, oitm.heal_detail_no, oitm.sale_count, 1 op_count 
	FROM therapy_disfat df
	JOIN therapy_disfat_doctors dr ON dr.pkey_disfat = df.pkey 
	JOIN ord010_items oitm ON oitm.pkey = df.pkey 
	JOIN ord010 ord ON ord.pkey = oitm.ord_pkey 
	WHERE dr.emp_id = @emp_id
	AND YEAR(df.operate_date) = @yr
	AND MONTH(df.operate_date) = @mon 

	--SELECT itm.*, hitm.comm_cost, hitm.anesthesia_cost 
	UPDATE itm
	SET itm.comm_cost_unit = hitm.comm_cost 
	, itm.anesthesia_cost_unit = hitm.anesthesia_cost 
	, itm.comm_cost = ROUND(hitm.comm_cost * used_count, 0)
	, itm.anesthesia_cost = ROUND(hitm.anesthesia_cost * used_count , 0)
	, perc = CONVERT(float,used_count) / sale_count 
	, itm.cust_id = ord.cust_id
	, itm.cust_name = cust.cust_name
	, itm.real_receiving = pay.amount
	FROM @ITM itm
	LEFT JOIN heal_detail dtl ON dtl.heal_detail_no = itm.heal_detail_no
	LEFT JOIN heal_item hitm ON hitm.heal_item_no = dtl.heal_item_no 
	LEFT JOIN ord010 ord ON ord.order_num = itm.order_num
	LEFT JOIN customer cust ON cust.cust_id = ord.cust_id
	LEFT JOIN (SELECT order_num, sum(amount) amount 
	FROM ord010_payment 
	WHERE YEAR(create_date) = @yr AND MONTH(create_date) = @mon
	GROUP BY order_num 
	) pay ON pay.order_num = ord.order_num 
	--ORDER BY order_num 
	
	SELECT * FROM @itm
END
GO

--exec sp_getComm_OperateBonus '秋雅',2011,8
exec sp_getComm_OperateDoctorBonus '郭醫師',2011,11
