USE clinic
GO

IF Object_ID('sp_CalcComm_SaleBonus') IS NOT NULL
DROP PROC sp_CalcComm_SaleBonus
GO

CREATE PROC sp_CalcComm_SaleBonus
@payment_date date
, @order_num varchar(20)
, @emp_id varchar(30)
, @position_id int
, @btype varchar(2)
, @bonus int out
, @real_receiving int out
, @divided_count int out
, @btype_real_receiving int out
AS
--DECLARE @divided_count int
--DECLARE @real_receiving int
DECLARE @sale_price int
DECLARE @pkey_order uniqueidentifier
DECLARE @ord_total_bonus int
DECLARE @prod_no varchar(30)
DECLARE @amount int
DECLARE @parent_no varchar(30)
DECLARE @b int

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
	
	SET @btype_real_receiving = 0
	
	DECLARE @ind_real_receiving int
	DECLARE @bonus_perc float
	DECLARE @final_bonus int
	SET @bonus = 0
	IF @btype = 'H'
	BEGIN
		DECLARE ord010_cur CURSOR FOR
		SELECT heal_detail_no, (sale_price - discount) amount
		FROM ord010_items
		WHERE ord_pkey = @pkey_order 
		IF ISNULL(@divided_count,0) > 0
		BEGIN
			SET @ind_real_receiving = ROUND(convert(float,@real_receiving) / @divided_count,0)
			SET @btype_real_receiving = @btype_real_receiving + @ind_real_receiving 
		END
		OPEN ord010_cur
		FETCH NEXT FROM ord010_cur INTO @prod_no, @amount
		SET @ord_total_bonus = 0
		WHILE @@FETCH_STATUS = 0
		BEGIN
			SELECT @parent_no = heal_item_no  
			FROM heal_detail 
			WHERE heal_detail_no = @prod_no
			
			--分攤後的項目實收金額
			DECLARE @shared_real_receiving int
			--獎金百分比
			DECLARE @perc float
			--每個項目的實收金額
			IF @real_receiving >0
			BEGIN
				SET @shared_real_receiving = ROUND(@ind_real_receiving * (convert(float,@amount) / convert(float,@real_receiving)), 0)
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
			
			--select @parent_no, @shared_real_receiving, @position_id , @perc
			SET @b = ROUND(@shared_real_receiving * @perc, 0)
			SET @ord_total_bonus = @ord_total_bonus + @b
			
			--select @ord_total_bonus
			
			FETCH NEXT FROM ord010_cur INTO @prod_no, @amount
		END
		CLOSE ord010_cur
		DEALLOCATE ord010_cur
	END
	ELSE IF @btype = 'P'
	BEGIN
		SET @bonus = 0
		SET @ord_total_bonus = 0
		
		DECLARE ord020_cur CURSOR FOR
		SELECT prod_no,  (qty * unit_price) amount
		FROM ord020_items
		WHERE orderP_num = @order_num 
		IF @divided_count > 0
		BEGIN
			SET @ind_real_receiving = ROUND(convert(float,@real_receiving) / @divided_count,0)
			SET @btype_real_receiving = @btype_real_receiving + @ind_real_receiving 
		END
		
		OPEN ord020_cur
		FETCH NEXT FROM ord020_cur INTO @prod_no, @amount
		
		--SET @ord_total_bonus = 0
		WHILE @@FETCH_STATUS = 0
		BEGIN
			DECLARE @pkey_sub_cat uniqueidentifier
			
			SELECT @pkey_sub_cat = pkey_sub_cat   
			FROM prod010 
			WHERE prod_no = @prod_no
			--每個項目的實收金額
			IF @real_receiving >0
			BEGIN
				SET @shared_real_receiving = ROUND(@ind_real_receiving * (convert(float,@amount) / convert(float,@real_receiving)), 0)
			END
			
			--SELECT @ind_real_receiving 
			 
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
			
			--SELECT @perc , @position_id, @parent_no, @ind_real_receiving,@shared_real_receiving
			
			SET @b = ROUND(@shared_real_receiving * @perc, 0)
			SET @ord_total_bonus = @ord_total_bonus + @b
		FETCH NEXT FROM ord020_cur INTO @prod_no, @amount
		END
		CLOSE ord020_cur
		DEALLOCATE ord020_cur
	END
	SET @bonus = @ord_total_bonus		
END
GO
DECLARE @bonus int, @real_receiving int, @divided_count int
DECLARE @btype_real_receiving int
exec sp_CalcComm_SaleBonus '2011/10/1','E00000047', '淑娟',3,'P', @bonus out, @real_receiving out, @divided_count out, @btype_real_receiving out
