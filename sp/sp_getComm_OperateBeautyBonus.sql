USE clinic
GO

IF Object_ID('sp_getComm_OperateBeautyBonus') IS NOT NULL
DROP PROC sp_getComm_OperateBeautyBonus
GO

CREATE PROC sp_getComm_OperateBeautyBonus
@emp_id varchar(30)
, @yr int=null
,@mon int=null
AS
DECLARE @position_id int
DECLARE @position varchar(30)
DECLARE @hour_bonus int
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
	SET @position_id = (SELECT position_id 
	FROM sec_position 
	WHERE position = 'Å@¤h')
	
	/*
	IF EXISTS(
	SELECT * FROM sec_EmpInPosition ep
	JOIN sec_Position pos ON pos.position_id  = ep.position_id 
	WHERE ep.emp_id = @emp_id 
	AND pos.position = 'Å@¤h'
	)
	BEGIN
		
	END
	*/
	SET @hour_bonus = ISNULL((SELECT amount FROM comm_operate_config 
	WHERE log_type = 'F'
	AND position_id = @position_id), 0)
	
	SELECT df.operate_date, cust.cust_name
	,rtrim(mst.item_name) + '/' + rtrim(hitm.item_name) item_name 
	, df.operate_hours  
	, @hour_bonus hour_bonus
	, ROUND(df.operate_hours * CONVERT(float,@hour_bonus), 0) AS bonus
	FROM therapy_disfat df
	JOIN therapy_disfat_assistant ast ON ast.pkey_disfat = df.pkey
	JOIN ord010_items itm ON itm.pkey = df.pkey 
	JOIN ord010 ord ON ord.pkey = itm.ord_pkey
	LEFT JOIN customer cust ON cust.cust_id = ord.cust_id 
	LEFT JOIN heal_detail dtl ON dtl.heal_detail_no = itm.heal_detail_no 
	LEFT JOIN heal_item hitm ON hitm.heal_item_no = dtl.heal_item_no 
	LEFT JOIN heal_master mst ON mst.heal_no = hitm.heal_no 
	WHERE ast.emp_id = @emp_id
	AND year(df.operate_date) = @yr
	AND month(df.operate_date) = @mon
	
	
	
	--¹p®g/°w²zÀø-No Nurse
END
GO

--exec sp_getComm_OperateBonus '¬î¶®',2011,8
exec sp_getComm_OperateNurseBonus '§°§®',2011,10
/*
§°§®
¬î¶®
®aµØ
*/
