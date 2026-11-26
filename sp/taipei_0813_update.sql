use clinic
go

ALTER TABLE dbo.ord010_commission ADD
	pkey_orditem uniqueidentifier NULL,
	position_id int NULL
GO

IF Object_ID('sp_getComm_CashBonus') IS NOT NULL
DROP PROC sp_getComm_CashBonus
GO

CREATE PROC sp_getComm_CashBonus
@emp_id varchar(30)
, @yr int=null
,@mon int=null
AS
BEGIN
/*
SET @yr = 2011
SET @mon = 6
SET @emp_id = 'DR.許'
*/
SELECT A.* 
, emp.emp_name 
, C.emp_id , C.perc_general 
, C.amount bonus
FROM (
SELECT ord.order_num, sum(p.amount) cash_amount FROM ord010_payment p
JOIN ord010 ord ON ord.order_num = p.order_num 
WHERE p.payment_type = 'CASH'
AND (ISNULL(@yr,0) = 0 OR year(p.create_date) = @yr)
AND (ISNULL(@mon,0) = 0 OR MONTH(p.create_date) = @mon)
GROUP BY ord.order_num 
) A
JOIN ord010_commission C ON C.bonus_type = 'C' AND C.order_num = A.order_num 
JOIN empp010 emp ON emp.emp_id = C.emp_id 
WHERE C.emp_id = @emp_id 
END
GO

IF Object_ID('sp_getComm_OperateBonus') IS NOT NULL
DROP PROC sp_getComm_OperateBonus
GO

CREATE PROC sp_getComm_OperateBonus
@emp_id varchar(30)
, @yr int=null
,@mon int=null
AS
DECLARE @pos_id int
DECLARE @position varchar(30)
DECLARE @T Table(
 position varchar(30)
, log_type varchar(10)
, cust_name varchar(30)
, operate_date date
, operate_content varchar(500)
, order_num varchar(30)
, heal_detail_no varchar(30)
, payable_amount float
, item_price float
, emp_id varchar(30)
, treat_count int
, total_receiving float
, comm_cost int
, sharedRec float
, calcBonus float
, perc float
, bonus float
)
DECLARE @log_type varchar(10)
BEGIN

--醫生
IF EXISTS(
SELECT * FROM sec_EmpInPosition ep
JOIN sec_Position pos ON pos.position_id  = ep.position_id 
WHERE ep.emp_id = @emp_id 
AND pos.position = '醫生'
)
BEGIN

	SELECT @position = pos.position,  @pos_id = pos.position_id FROM sec_EmpInPosition ep
	JOIN sec_Position pos ON pos.position_id  = ep.position_id 
	WHERE ep.emp_id = @emp_id 
	AND pos.position = '醫生'

	--Laser
	SET @log_type = 'L'
	INSERT INTO @T
	(position,log_type,cust_name, operate_content, operate_date,order_num,heal_detail_no,total_receiving,comm_cost, sharedRec , perc,bonus)
	SELECT @position position
	, @log_type log_type
	, B.cust_name
	, B.operate_content 
	, B.operate_date 
	, B.order_num 
	, B.heal_detail_no
	, B.SharedRec 
	, B.comm_cost 
	, B.SharedRec - B.comm_cost sharedRec
	, comm.perc 
	, Round((B.SharedRec - B.comm_cost ) * comm.perc / 100,0) as bonus
	FROM (
	SELECT A.* 
	, hItm.comm_cost 
	,  FLOOR(A.receiving * (CONVERT(float,A.sale_price)/A.payable_amount)) SharedRec
	FROM (	
	SELECT cust.cust_name
	, itm.energy operate_content
	, itm.create_date operate_date
	,ord.order_num, oItm.heal_detail_no
	, ord.payable_amount
	, oItm.sale_price 
	, oItm.pkey pkey_item
	, itm.doctor
	--, count(itm.doctor) treat_count 
	, (SELECT SUM(amount) FROM ord010_payment WHERE order_num = ord.order_num) receiving
	FROM therapy_laser_items itm
	JOIN ord010_items oItm ON oItm.pkey = itm.laser_pkey
	JOIN ord010 ord ON ord.pkey = oItm.ord_pkey 
	LEFT JOIN customer cust ON cust.cust_id = ord.cust_id 
	WHERE YEAR(itm.create_date) = @yr AND MONTH(itm.create_date) = @mon
	AND itm.doctor = @emp_id 
	) A
	JOIN heal_detail dItm ON dItm.heal_detail_no = A.heal_detail_no 
	JOIN heal_item hItm ON hItm.heal_item_no = dItm.heal_item_no 
	) B
	LEFT JOIN (
	SELECT emp_id ,perc 
	FROM comm_operate_config 
	WHERE log_type = @log_type
	AND position_id = @pos_id 
	) comm ON comm.emp_id = @emp_id 

	--Niddle
	SET @log_type = 'N'
	INSERT INTO @T
	(position,log_type,cust_name, operate_content, operate_date,order_num,heal_detail_no,total_receiving,comm_cost, sharedRec , perc,bonus)
	SELECT @position position
	, @log_type log_type
	, B.cust_name
	, B.operate_content 
	, B.operate_date 
	, B.order_num 
	, B.heal_detail_no
	, B.SharedRec 
	, B.comm_cost 
	, B.SharedRec - B.comm_cost sharedRec
	, comm.perc 
	, Round((B.SharedRec - B.comm_cost ) * comm.perc / 100,0) as bonus
	FROM (
	SELECT A.* 
	, hItm.comm_cost 
	,  FLOOR(A.receiving * (CONVERT(float,A.sale_price)/A.payable_amount)) SharedRec
	FROM (	
	SELECT ord.order_num, oItm.heal_detail_no
	, cust.cust_name 
	, ord.payable_amount
	, oItm.sale_price 
	, itm.doctor
	, itm.prescription operate_content
	, itm.create_date operate_date
	--, count(itm.doctor) treat_count 
	, (SELECT SUM(amount) FROM ord010_payment WHERE order_num = ord.order_num) receiving
	FROM therapy_niddle_items itm
	JOIN ord010_items oItm ON oItm.pkey = itm.niddle_pkey
	JOIN ord010 ord ON ord.pkey = oItm.ord_pkey 
	LEFT JOIN customer cust ON cust.cust_id = ord.cust_id
	WHERE YEAR(itm.create_date) = @yr AND MONTH(itm.create_date) = @mon
	AND itm.doctor = @emp_id 
	/*GROUP BY ord.order_num, oItm.heal_detail_no
	, ord.payable_amount
	, oItm.sale_price 
	, itm.doctor
	*/
	) A
	JOIN heal_detail dItm ON dItm.heal_detail_no = A.heal_detail_no 
	JOIN heal_item hItm ON hItm.heal_item_no = dItm.heal_item_no 
	) B
	LEFT JOIN (
	SELECT emp_id ,perc 
	FROM comm_operate_config 
	WHERE log_type = @log_type 
	AND position_id = @pos_id 
	) comm ON comm.emp_id = @emp_id  
	
	--DissolvedFat
	SET @log_type = 'D'
	INSERT INTO @T
	(position,log_type,cust_name, operate_content, operate_date,order_num,heal_detail_no,total_receiving,comm_cost, sharedRec , perc,bonus)
	SELECT @position position
	, @log_type log_type
	, B.cust_name
	, B.operate_content 
	, B.operate_date 
	, B.order_num 
	, B.heal_detail_no
	, B.SharedRec 
	, B.comm_cost 
	, B.SharedRec - B.comm_cost sharedRec
	, comm.perc 
	, Round((B.SharedRec - B.comm_cost ) * comm.perc / 100,0) as bonus
	FROM (
	SELECT A.* 
	, hItm.comm_cost 
	,  FLOOR(A.receiving * (CONVERT(float,A.sale_price)/A.payable_amount)) SharedRec
	FROM (	
	SELECT ord.order_num, oItm.heal_detail_no
	, cust.cust_name 
	, ord.payable_amount
	, oItm.sale_price 
	, df.remarks operate_content 
	, df.operate_date operate_date
	, doc.emp_id as doctor
	--, 1 treat_count 
	, (SELECT SUM(amount) FROM ord010_payment WHERE order_num = ord.order_num) receiving
	FROM therapy_disfat df
	JOIN therapy_disfat_doctors doc ON doc.pkey_disfat = df.pkey 
	JOIN ord010_items oItm ON oItm.pkey = df.pkey 
	JOIN ord010 ord ON ord.pkey = oItm.ord_pkey 
	LEFT JOIN customer cust ON cust.cust_id = ord.cust_id 
	WHERE 1=1
	AND YEAR(df.operate_date) = @yr AND MONTH(df.operate_date) = @mon
	AND doc.emp_id = @emp_id 
	/*GROUP BY ord.order_num, oItm.heal_detail_no
	, ord.payable_amount
	, oItm.sale_price 
	, doc.emp_id */
	) A
	JOIN heal_detail dItm ON dItm.heal_detail_no = A.heal_detail_no 
	JOIN heal_item hItm ON hItm.heal_item_no = dItm.heal_item_no 
	) B
	LEFT JOIN (
	SELECT emp_id ,perc 
	FROM comm_operate_config 
	WHERE log_type = @log_type 
	AND position_id = @pos_id 
	) comm ON comm.emp_id = @emp_id  
	
	--微整型
	SET @log_type = 'M'
	INSERT INTO @T
	(position,log_type,cust_name, operate_content, operate_date,order_num,heal_detail_no,total_receiving,comm_cost, sharedRec , perc,bonus)
	SELECT @position position
	, @log_type log_type
	, B.cust_name
	, B.operate_content 
	, B.operate_date 
	, B.order_num 
	, B.heal_detail_no
	, B.SharedRec 
	, B.comm_cost 
	, B.SharedRec - B.comm_cost sharedRec
	, comm.perc 
	, Round((B.SharedRec - B.comm_cost ) * comm.perc / 100,0) as bonus
	FROM (
	SELECT A.* 
	, hItm.comm_cost 
	,  FLOOR(A.receiving * (CONVERT(float,A.sale_price)/A.payable_amount)) SharedRec
	FROM (	
	SELECT ord.order_num, oItm.heal_detail_no
	, cust.cust_name
	, ord.payable_amount
	, oItm.sale_price 
	, df.remarks operate_content
	, df.operate_date operate_date
	, doc.emp_id as doctor
	, 1 treat_count 
	, ISNULL((SELECT SUM(amount) FROM ord010_payment WHERE order_num = ord.order_num),0) receiving
	FROM therapy_micro df
	JOIN therapy_micro_doctors doc ON doc.pkey_micro = df.pkey 
	JOIN ord010_items oItm ON oItm.pkey = df.pkey 
	JOIN ord010 ord ON ord.pkey = oItm.ord_pkey 
	LEFT JOIN customer cust ON cust.cust_id = ord.cust_id 
	WHERE 1=1
	AND YEAR(df.operate_date) = @yr AND MONTH(df.operate_date) = @mon
	AND doc.emp_id = @emp_id 
	/*GROUP BY ord.order_num, oItm.heal_detail_no
	, ord.payable_amount
	, oItm.sale_price 
	, doc.emp_id */
	) A
	JOIN heal_detail dItm ON dItm.heal_detail_no = A.heal_detail_no 
	JOIN heal_item hItm ON hItm.heal_item_no = dItm.heal_item_no 
	) B
	LEFT JOIN (
	SELECT emp_id ,perc 
	FROM comm_operate_config 
	WHERE log_type = @log_type 
	AND position_id = @pos_id 
	) comm ON comm.emp_id = @emp_id  
	
	--手術
	SET @log_type = 'O'
	INSERT INTO @T
	(position,log_type,cust_name, operate_content, operate_date,order_num,heal_detail_no,total_receiving,comm_cost, sharedRec , perc,bonus)
	SELECT @position position
	, @log_type log_type
	, B.cust_name
	, B.operate_content 
	, B.operate_date 
	, B.order_num 
	, B.heal_detail_no
	, B.SharedRec 
	, B.comm_cost 
	, B.SharedRec - B.comm_cost sharedRec
	, comm.perc 
	, Round((B.SharedRec - B.comm_cost ) * comm.perc / 100,0) as bonus
	FROM (
	SELECT A.* 
	, hItm.comm_cost 
	,  FLOOR(A.receiving * (CONVERT(float,A.sale_price)/A.payable_amount)) SharedRec
	FROM (	
	SELECT ord.order_num, oItm.heal_detail_no
	, cust.cust_name 
	, ord.payable_amount
	, oItm.sale_price 
	, itm.doctor 
	, itm.operate_description operate_content
	, itm.operate_date 
	--, count(itm.doctor) treat_count 
	, (SELECT SUM(amount) FROM ord010_payment WHERE order_num = ord.order_num) receiving
	FROM therapy_operate_log itm
	JOIN ord010_items oItm ON oItm.pkey = itm.pkey_operate 
	JOIN ord010 ord ON ord.pkey = oItm.ord_pkey 
	LEFT JOIN customer cust ON cust.cust_id = ord.cust_id 
	WHERE 1=1
	AND YEAR(itm.operate_date) = @yr AND MONTH(itm.operate_date) = @mon
	AND itm.doctor = @emp_id 
	/*GROUP BY ord.order_num, oItm.heal_detail_no
	, ord.payable_amount
	, oItm.sale_price 
	, itm.doctor*/ 
	) A
	JOIN heal_detail dItm ON dItm.heal_detail_no = A.heal_detail_no 
	JOIN heal_item hItm ON hItm.heal_item_no = dItm.heal_item_no 
	) B
	LEFT JOIN (
	SELECT emp_id ,perc 
	FROM comm_operate_config 
	WHERE log_type = @log_type 
	AND position_id = @pos_id 
	) comm ON comm.emp_id = @emp_id  
	
END

IF EXISTS(
SELECT * FROM sec_EmpInPosition ep
JOIN sec_Position pos ON pos.position_id  = ep.position_id 
WHERE ep.emp_id = @emp_id 
AND pos.position = '醫美師'
)
BEGIN
	SELECT @position = pos.position, @pos_id = pos.position_id FROM sec_EmpInPosition ep
	JOIN sec_Position pos ON pos.position_id  = ep.position_id 
	WHERE ep.emp_id = @emp_id 
	AND pos.position = '醫美師'
	
	--Laser
	SET @log_type = 'L'
	INSERT INTO @T
	(position,log_type,cust_name,operate_content, operate_date,order_num,heal_detail_no,bonus)
	SELECT @position position
	, @log_type log_type
	, B.cust_name
	, B.operate_content
	, B.operate_date 
	, B.order_num
	, B.heal_detail_no 
	, comm.amount bonus
	FROM (
	SELECT A.* 
	FROM (	
	SELECT ord.order_num, oItm.heal_detail_no
	, cust_name 
	, ord.payable_amount
	, oItm.sale_price 
	, itm.energy operate_content
	, itm.create_date operate_date
	, itm.operator
	FROM therapy_laser_items itm
	JOIN ord010_items oItm ON oItm.pkey = itm.laser_pkey
	JOIN ord010 ord ON ord.pkey = oItm.ord_pkey 
	LEFT JOIN customer cust ON cust.cust_id = ord.cust_id 
	WHERE YEAR(itm.create_date) = @yr AND MONTH(itm.create_date) = @mon
	AND itm.operator = @emp_id 
	) A
	) B
	LEFT JOIN (
	SELECT top 1 emp_id , amount
	FROM comm_operate_config 
	WHERE log_type = @log_type
	AND position_id = @pos_id 
	) comm ON 1=1
	
	--Niddle
	SET @log_type = 'N'
	
	INSERT INTO @T
	(position,log_type,cust_name,operate_content, operate_date,order_num,heal_detail_no,bonus)
	SELECT @position position
	, @log_type log_type
	, B.cust_name
	, B.operate_content
	, B.operate_date 
	, B.order_num
	, B.heal_detail_no 
	, comm.amount bonus
	FROM (
	SELECT A.* 
	FROM (	
	SELECT ord.order_num, oItm.heal_detail_no
	, cust.cust_name 
	, ord.payable_amount
	, oItm.sale_price 
	, itm.prescription operate_content
	, itm.create_date operate_date
	, itm.operator 
	FROM therapy_niddle_items itm
	JOIN ord010_items oItm ON oItm.pkey = itm.niddle_pkey
	JOIN ord010 ord ON ord.pkey = oItm.ord_pkey 
	LEFT JOIN customer cust ON cust.cust_id = ord.cust_id 
	WHERE YEAR(itm.create_date) = @yr AND MONTH(itm.create_date) = @mon
	AND itm.operator  = @emp_id 
	) A
	) B
	LEFT JOIN (
	SELECT top 1 emp_id ,amount  
	FROM comm_operate_config 
	WHERE log_type = @log_type 
	AND position_id = @pos_id 
	) comm ON 1=1
	
END

IF EXISTS(
SELECT * FROM sec_EmpInPosition ep
JOIN sec_Position pos ON pos.position_id  = ep.position_id 
WHERE ep.emp_id = @emp_id 
AND pos.position = '護士'
)
BEGIN
	SELECT @position = pos.position ,  @pos_id = pos.position_id FROM sec_EmpInPosition ep
	JOIN sec_Position pos ON pos.position_id  = ep.position_id 
	WHERE ep.emp_id = @emp_id 
	AND pos.position = '護士'
	
	--DissolvedFat
	SET @log_type = 'D'
	INSERT INTO @T
	(position,log_type,cust_name,operate_content, operate_date,order_num,heal_detail_no, perc,bonus)
	SELECT @position position
	, @log_type log_type
	, B.cust_name
	, B.operate_content
	, B.operate_date 
	, B.order_num
	, B.heal_detail_no 
	, B.operate_hours 
	, comm.amount * B.operate_hours bonus
	FROM (
	SELECT A.* 
	--, hItm.comm_cost 
	--,  FLOOR(A.receiving * (CONVERT(float,A.sale_price)/A.payable_amount)) SharedRec
	FROM (	
	SELECT ord.order_num, oItm.heal_detail_no
	, cust.cust_name 
	, ord.payable_amount
	, oItm.sale_price 
	, df.remarks operate_content 
	, df.operate_date operate_date
	, df.operate_hours 
	, ast.emp_id as emp_id
	, 1 treat_count 
	--, (SELECT SUM(amount) FROM ord010_payment WHERE order_num = ord.order_num) receiving
	FROM therapy_disfat df
	JOIN therapy_disfat_assistant ast ON ast.pkey_disfat = df.pkey 
	JOIN ord010_items oItm ON oItm.pkey = df.pkey 
	JOIN ord010 ord ON ord.pkey = oItm.ord_pkey 
	LEFT JOIN customer cust ON cust.cust_id = ord.cust_id 
	WHERE 1=1
	AND YEAR(df.operate_date) = @yr AND MONTH(df.operate_date) = @mon
	AND ast.emp_id = @emp_id 
	) A
	) B
	LEFT JOIN (
	SELECT top 1 emp_id ,amount  
	FROM comm_operate_config 
	WHERE log_type = 'F' 
	AND position_id = @pos_id 
	) comm ON 1=1
	
	
	--微整
	SET @log_type = 'M'
	INSERT INTO @T
	(position,log_type,cust_name,operate_content, operate_date,order_num,heal_detail_no, perc,bonus)
	SELECT @position position
	, @log_type log_type
	, B.cust_name
	, B.operate_content
	, B.operate_date 
	, B.order_num
	, B.heal_detail_no 
	, B.operate_hours 
	, comm.amount * B.operate_hours bonus
	FROM (
	SELECT A.* 
	FROM (	
	SELECT ord.order_num, oItm.heal_detail_no
	, cust.cust_name 
	, ord.payable_amount
	, oItm.sale_price 
	, df.remarks operate_content
	, df.operate_date 
	, df.operate_hours 
	, ast.emp_id as emp_id
	FROM therapy_micro df
	JOIN therapy_micro_assistant ast ON ast.pkey_micro = df.pkey 
	JOIN ord010_items oItm ON oItm.pkey = df.pkey 
	JOIN ord010 ord ON ord.pkey = oItm.ord_pkey 
	LEFT JOIN customer cust ON cust.cust_id = ord.cust_id 
	WHERE 1=1
	AND YEAR(df.operate_date) = @yr AND MONTH(df.operate_date) = @mon
	AND ast.emp_id = @emp_id 
	) A
	) B
	LEFT JOIN (
	SELECT top 1 emp_id ,amount  
	FROM comm_operate_config 
	WHERE log_type = 'F' 
	AND position_id = @pos_id 
	) comm ON 1=1
	
	--手術
	SET @log_type = 'O'
	INSERT INTO @T
	(position,log_type,cust_name,operate_content, operate_date,order_num,heal_detail_no, perc,bonus)
	SELECT @position position
	, @log_type log_type
	, B.cust_name
	, B.operate_content
	, B.operate_date 
	, B.order_num
	, B.heal_detail_no 
	, B.operate_hours 
	, comm.amount * B.operate_hours bonus
	FROM (
	SELECT A.* 
	--, hItm.comm_cost 
	--,  FLOOR(A.receiving * (CONVERT(float,A.sale_price)/A.payable_amount)) SharedRec
	FROM (	
	SELECT ord.order_num, oItm.heal_detail_no
	, cust.cust_name
	, ord.payable_amount
	, oItm.sale_price 
	, itm.operate_description operate_content
	, itm.operate_date 
	,ROUND( 
	CONVERT(float,
	DATEDIFF(MINUTE, convert(time,convert(varchar,itm.operate_start_hour)+':'+ convert(varchar,itm.operate_start_minute))
	,convert(time,convert(varchar,itm.operate_end_hour)+':'+ convert(varchar,itm.operate_end_minute)))
	)/60,1)
	operate_hours
	, itm.nurse  
	FROM therapy_operate_log itm
	JOIN ord010_items oItm ON oItm.pkey = itm.pkey_operate 
	JOIN ord010 ord ON ord.pkey = oItm.ord_pkey 
	LEFT JOIN customer cust ON cust.cust_id = ord.cust_id 
	WHERE 1=1
	AND YEAR(itm.operate_date) = @yr AND MONTH(itm.operate_date) = @mon
	AND itm.nurse = @emp_id 
	) A
	) B
	LEFT JOIN (
	SELECT emp_id ,amount 
	FROM comm_operate_config 
	WHERE log_type = 'F'
	AND position_id = @pos_id 
	) comm ON 1=1
END

SELECT
convert(date,operate_date) operate_date
,position,cust_name,order_num,operate_content,heal_detail_no
,perc
,sum(total_receiving) total_receiving
,sum(comm_cost) comm_cost
,sum(sharedRec) sharedRec
,sum(bonus) bonus
FROM @T
WHERE position = '醫生'
GROUP BY convert(date,operate_date)
,position,cust_name,order_num,operate_content,heal_detail_no
,perc
UNION
SELECT
convert(date,operate_date) operate_date
,position,cust_name,order_num,operate_content,heal_detail_no
,sum(perc) perc
,sum(total_receiving) total_receiving
,sum(comm_cost) comm_cost
,sum(sharedRec) sharedRec
,sum(bonus) bonus
FROM @T
WHERE position <> '醫生'
GROUP BY convert(date,operate_date)
,position,cust_name,order_num,operate_content,heal_detail_no
ORDER BY convert(date,operate_date) 

END
GO
