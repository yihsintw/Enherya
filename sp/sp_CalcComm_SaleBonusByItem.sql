USE clinic
GO

IF Object_ID('sp_CalcComm_SaleBonusByItem') IS NOT NULL
DROP PROC sp_CalcComm_SaleBonusByItem
GO

CREATE PROC sp_CalcComm_SaleBonusByItem
@payment_date date
, @order_num varchar(20)
, @emp_id varchar(30)
, @position_id int
, @btype varchar(2)
, @prod_no varchar(30)
--分攤後的項目實收金額
, @real_receiving int out
, @shared_real_receiving int out
--獎金百分比
, @perc float out
, @bonus int out
, @divided_count int out
AS
--DECLARE @divided_count int
--DECLARE @real_receiving int
DECLARE @sale_price int
DECLARE @pkey_order uniqueidentifier
DECLARE @ord_total_bonus int
--實收金額
DECLARE @amount int
DECLARE @parent_no varchar(30)
--DECLARE @divided_count int
--DECLARE @real_receiving int
BEGIN
	SET @divided_count = ISNULL(
	(SELECT COUNT(*) FROM ord010_commission 
	WHERE order_num = @order_num
	--AND position_id = @position_id 
	AND bonus_type = 'S')
	,0)
	
	SELECT @pkey_order = pkey, @sale_price = payable_amount 
	FROM ord010 
	WHERE order_num = @order_num 
	
	SET @real_receiving = ISNULL((SELECT SUM(amount) 
	FROM ord010_payment 
	WHERE order_num = @order_num 
	AND Convert(date,create_date) = @payment_date
	)
	, 0)
	

	--每個人可分攤的實收金額
	SET @ord_total_bonus = 0
	
	DECLARE @ind_real_receiving int
	DECLARE @bonus_perc float
	DECLARE @final_bonus int
	SET @bonus = 0
	IF @btype = 'H'
	BEGIN
		SET @amount = ISNULL((SELECT (sale_price - discount)
		FROM ord010_items
		WHERE ord_pkey = @pkey_order 
		AND heal_detail_no = @prod_no
		),0)
				
		IF ISNULL(@divided_count,0) > 0
		BEGIN
			--個人實收金額
			SET @ind_real_receiving = ROUND(convert(float,@real_receiving) / @divided_count,0)
		END
		SELECT @parent_no = heal_item_no  
		FROM heal_detail 
		WHERE heal_detail_no = @prod_no
		--每個項目的實收金額
		IF @real_receiving >0
		BEGIN
			SET @shared_real_receiving = ROUND(@ind_real_receiving * (convert(float,@amount) / convert(float,@sale_price )), 0)
			select @amount
		END
			
		--SELECT @ind_real_receiving 
		 
		SET @perc = ISNULL(
		(
		SELECT perc/100 FROM 
		(
		SELECT top 1 perc, ceil_amount FROM comm_sale_config 
		WHERE position_id = @position_id
		AND heal_item_no = @parent_no
		AND floor_amount <= @shared_real_receiving
		AND @shared_real_receiving < = ceil_amount
		ORDER BY ceil_amount DESC
		) A
		), 0)
		
		 
		SET @bonus = ROUND(@shared_real_receiving * @perc, 0)
		
	END
	ELSE IF @btype = 'P'
	BEGIN
		SET @bonus = 0
		SET @ord_total_bonus = 0
		
		SELECT @amount = (qty * unit_price)
		FROM ord020_items
		WHERE orderP_num = @order_num 
		AND prod_no = @prod_no
		
		IF @divided_count > 0
		BEGIN
			SET @ind_real_receiving = ROUND(convert(float,@real_receiving) / @divided_count,0)
		END
		
		DECLARE @pkey_sub_cat uniqueidentifier
		SELECT @pkey_sub_cat = pkey_sub_cat   
		FROM prod010 
		WHERE prod_no = @prod_no
		--每個項目的實收金額
		IF @real_receiving >0
		BEGIN
			SET @shared_real_receiving = ROUND(@ind_real_receiving * (convert(float,@amount) / convert(float,@sale_price)), 0)
		END
		
		SET @perc = ISNULL(
		(
			SELECT perc/100 FROM 
			(
			SELECT top 1 perc, ceil_amount 
			FROM comm_sale_config 
			WHERE position_id = @position_id
			AND pkey_sub_cat = @pkey_sub_cat 
			AND floor_amount <= @shared_real_receiving
			AND @shared_real_receiving < = ceil_amount
			ORDER BY ceil_amount DESC
			) A
		), 0)
		
		SET @bonus = ROUND(@shared_real_receiving * @perc, 0)
	END
	--SET @bonus = @ord_total_bonus	
END
GO
DECLARE @bonus int, @real_receiving int, @divided_count int
DECLARE @btype_real_receiving int
DECLARE @perc float

--exec sp_CalcComm_SaleBonusByItem '2011/10/23','E00000055', '瑛偵',4,'H','A000001-1-1', @real_receiving out, @perc out, @bonus out
--select @real_receiving 
--exec sp_CalcComm_SaleBonusByItem '2011/10/23','E00000055', '瑛偵',4,'H','A000001-5-1', @real_receiving out, @perc out, @bonus out
--select @real_receiving 

