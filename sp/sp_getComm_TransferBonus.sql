USE clinic
GO

IF Object_ID('sp_getComm_TransferBonus') IS NOT NULL
DROP PROC sp_getComm_TransferBonus
GO

CREATE PROC sp_getComm_TransferBonus
@emp_id varchar(30)
, @yr int
,@mon int
AS
BEGIN
DECLARE @order_num varchar(20)
DECLARE @cash_amount int
DECLARE @sharedCount int
DECLARE @sale_price int
DECLARE @shared_cash int
DECLARE @shared_perc float
DECLARE @ind_shared_cash int
DECLARE @order_date date
DECLARE @payment_date date
DECLARE @month_cash int

DECLARE @T table
(
order_date date
, order_num varchar(20)
, cust_id varchar(10)
, cust_name varchar(30)
, real_receiving int
, perc float
, ind_shared int
, payment_date date
, btype varchar(2)
, prod_no varchar(30)
, prod_name varchar(30)
, tsf_count int
)

--DECLARE @order_num varchar(20)
DECLARE @cust_id varchar(10)
DECLARE @cust_name varchar(30)
DECLARE @real_receiving int
DECLARE @TsfCount int
DECLARE @pkey_order uniqueidentifier
DECLARE @prod_no varchar(30)
DECLARE @prod_name varchar(30)
DECLARE @amount float
DECLARE @tsf_perc float
DECLARE @item_bonus float
DECLARE @total_item010_bouns int 
DECLARE @total_item020_bouns int 
DECLARE @divided_count int
DECLARE @item_real_receiving int

--取得當月實收訂單
DECLARE list_cur CURSOR FOR
SELECT pay.order_num, ord.cust_id, convert(date,pay.create_date) payment_date, sum(pay.amount) amount
FROM ord010_payment pay
JOIN ord010 ord ON ord.order_num = pay.order_num
WHERE (@yr IS NULL OR Year(pay.create_date) = @yr )
AND (@mon IS NULL OR Month(pay.create_date) = @mon)
AND ord.is_approved = 1
AND pay.order_num in(
SELECT order_num FROM ord010_commission
WHERE emp_id = @emp_id
AND bonus_type = 'T'
)
GROUP BY pay.order_num, ord.cust_id, convert(date,pay.create_date)

OPEN  list_cur
FETCH NEXT FROM list_cur 
INTO @order_num, @cust_id, @payment_date, @real_receiving

WHILE @@FETCH_STATUS = 0
BEGIN
	SELECT @cust_name = cust_name FROM dbo.customer WHERE cust_id = @cust_id
	
	/*SELECT @TsfCount = Count(DISTINCT comm.order_num) 
	FROM (select distinct order_num, bonus_type, create_date 
	from ord010_commission 
	WHERE bonus_type = 'T') comm
	JOIN ord010 ord ON ord.order_num = comm.order_num 
	WHERE ord.cust_id = @cust_id 
	AND convert(date,comm.create_date) <= dateadd(d,-1,dateadd(m,1,convert(date,convert(varchar,@mon) + '/01/' + convert(varchar,@yr) )))
	*/
	--轉介次數
	SET @TsfCount = (SELECT COUNT(DISTINCT order_num)FROM ord010 WHERE cust_id = @cust_id 
	AND is_closed = 1) + 1

	--可分配的人員數目
	SELECT @divided_count = COUNT(DISTINCT emp_id) FROM ord010_commission 
	WHERE bonus_type = 'T'
	AND order_num  = @order_num 

	--取得銷售價格, 訂單日期, 訂單主鍵
	SELECT @sale_price = payable_amount, @pkey_order = pkey , @order_date = create_date 
	FROM ord010
	WHERE order_num = @order_num

	SET @total_item010_bouns = 0
	SET @total_item020_bouns = 0
	
	--取得個別療程代碼及療程金額
	DECLARE item010_cur CURSOR FOR
	SELECT heal_detail_no,(sale_price-discount) sale_price 
	FROM ord010_items 
	WHERE ord_pkey = @pkey_order
	
	--項目金額佔整銷售比率
	DECLARE @item_sale_perc float
	
	OPEN item010_cur 
	FETCH NEXT FROM item010_cur INTO @prod_no, @amount
	WHILE @@FETCH_STATUS = 0
	BEGIN
		/*
		@prod_no 療程代碼
		@amount	 療程金額
		*/
	
		--轉介比率
		SET @tsf_perc = ISNULL((SELECT 
		CASE WHEN @tsfcount = 1 THEN A.comm_tsf_first/100
		WHEN @TsfCount > 1 THEN A.comm_tsf_next /100
		ELSE 0 END perc 
		FROM heal_item A
		JOIN heal_detail B ON B.heal_item_no = A.heal_item_no 
		WHERE B.heal_detail_no = @prod_no 
		), 0)
		
		SET @item_sale_perc = ROUND(convert(float,@amount)/convert(float,@sale_price),2)
		--個別項目實收金額
		SET @item_real_receiving = ROUND(@real_receiving * @item_sale_perc, 0)
		--個別項目分攤後所得金額
		SET @item_bonus =ROUND((@tsf_perc) * @item_real_receiving, 0)
		--累加個別項目分攤後所得金額
		SET @total_item010_bouns = @total_item010_bouns + @item_bonus 

		DECLARE @heal_item_no varchar(20), @heal_no varchar(20)
		DECLARE @item_name varchar(20), @master_name varchar(20), @detail_name varchar(20)
				
		SELECT @heal_item_no = heal_item_no, @detail_name = RTRIM(detail_name) FROM heal_detail WHERE heal_detail_no = @prod_no 
		SELECT @heal_no = heal_no , @item_name = RTRIM(item_name) FROM heal_item WHERE heal_item_no = @heal_item_no 
		SELECT @master_name = RTRIM(item_name) FROM heal_master WHERE heal_no = @heal_no 
		SET @prod_name = @master_name + '/' + @item_name + '/' + @detail_name 
		 
		INSERT INTO @T
		(order_date,order_num ,cust_id, cust_name,  real_receiving,  ind_shared, payment_date , btype, prod_no, perc , prod_name, tsf_count )
		VALUES(@order_date, @order_num, @cust_id,@cust_name, @item_real_receiving, @item_bonus , @payment_date, 'H' , @prod_no, @tsf_perc, @prod_name, @TsfCount)
		
	FETCH NEXT FROM item010_cur INTO @prod_no, @amount
	END
	CLOSE item010_cur 
	DEALLocATE item010_cur 
	
	
	DECLARE item020_cur CURSOR FOR
	SELECT prod_no, (qty * unit_price) sale_price FROM ord020_items 
	WHERE orderP_num = @order_num 

	OPEN item020_cur 
	FETCH NEXT FROM item020_cur INTO @prod_no, @amount
	WHILE @@FETCH_STATUS = 0
	BEGIN

		SET @tsf_perc = ISNULL((
		SELECT CASE WHEN @tsfcount = 1 THEN B.comm_tsf_first /100 
		WHEN @tsfcount > 1 ThEN B.comm_tsf_next / 100
		ELSE 0 END perc
		FROM prod010 A
		JOIN prod_sub_category B ON B.pkey_sub_cat = A.pkey_sub_cat 
		WHERE A.prod_no = @prod_no 
		), 0)
		
		SET @item_sale_perc =	ROUND(convert(float,@amount)/convert(float,@sale_price),2)	
		--個別產品實收金額
		SET @item_real_receiving = ROUND(@real_receiving * @item_sale_perc,0)
		--個別產品實收分攤後所得金額
		SET @item_bonus =ROUND((@tsf_perc) * @item_real_receiving, 0)
		--累加個別產品實收分攤後總金額
		SET @total_item020_bouns = @total_item020_bouns + @item_bonus 
		
		DECLARE @sub_cat varchar(30) ,@pkey_sub_cat uniqueidentifier
		SELECT @pkey_sub_cat = pkey_sub_cat  , @item_name = RTRIM(prod_name) FROM prod010 WHERE prod_no = @prod_no 
		SELECT @sub_cat = RTRIM(prod_sub_cat) FROM prod_sub_category WHERE pkey_sub_cat = @pkey_sub_cat 
		SET @prod_name = @sub_cat + '/' + @item_name
		INSERT INTO @T
		(order_date,order_num ,cust_id, cust_name,  real_receiving,  ind_shared, payment_date , btype, prod_no, perc, prod_name, tsf_count)
		VALUES(@order_date, @order_num, @cust_id,@cust_name, @item_real_receiving, @item_bonus , @payment_date, 'P' , @prod_no, @tsf_perc, @prod_name, @tsfcount)
		
	FETCH NEXT FROM item020_cur INTO @prod_no, @amount
	END
	CLOSE item020_cur 
	DEALLocATE item020_cur 
	--SELECT @cust_name = cust_name FROM customer WHERE cust_id = @cust_id 

	DECLARE @total_shared int
	SET @total_shared = @total_item010_bouns + @total_item020_bouns
FETCH NEXT FROM list_cur 
INTO @order_num, @cust_id, @payment_date, @real_receiving
END

CLose list_cur
DEALLOCATE list_cur


/*
select * from empp010 where emp_name = '邱泰豐'

select df.* from therapy_disfat df
join therapy_disfat_doctors dr ON dr.pkey_disfat = df.pkey
WHERE dr.emp_id = '邱醫師'
AND month(convert(date,df.operate_date)) = 12

DECLARE list_cur CURSOR FOR
SELECT pay.order_num, ord.cust_id, pay.amount, pay.create_date 
FROM ord010_payment pay
JOIN ord010 ord ON ord.order_num = pay.order_num
WHERE (@yr IS NULL OR Year(pay.create_date) = @yr )
AND (@mon IS NULL OR Month(pay.create_date) = @mon)
--AND ord.is_approved = 1
AND pay.order_num in(
SELECT order_num FROM ord010_commission
WHERE emp_id = @emp_id
AND bonus_type = 'T'
)
ORDER BY pay.create_date

OPEN  list_cur
FETCH NEXT FROM list_cur 
INTO @order_num, @cust_id,@real_receiving, @payment_date

WHILE @@FETCH_STATUS = 0
BEGIN
	SELECT @cust_name = cust_name FROM dbo.customer WHERE cust_id = @cust_id
	
	SELECT @TsfCount = Count(DISTINCT comm.order_num) 
	FROM (select distinct order_num, bonus_type, create_date from ord010_commission WHERE bonus_type = 'T') comm
	JOIN ord010 ord ON ord.order_num = comm.order_num 
	WHERE ord.cust_id = @cust_id 
	AND convert(date,comm.create_date) <= dateadd(d,-1,dateadd(m,1,convert(date,convert(varchar,@mon) + '/01/' + convert(varchar,@yr) )))

	SELECT @divided_count = COUNT(order_num) FROM ord010_commission 
	WHERE bonus_type = 'T'
	AND order_num  = @order_num 
	
	SELECT @sale_price = payable_amount, @pkey_order = pkey , @order_date = create_date 
	FROM ord010
	WHERE order_num = @order_num

	SET @total_item010_bouns = 0
	SET @total_item020_bouns = 0
	DECLARE item010_cur CURSOR FOR
	SELECT heal_detail_no,(sale_price-discount) sale_price FROM ord010_items 
	WHERE ord_pkey = @pkey_order
	OPEN item010_cur 
	FETCH NEXT FROM item010_cur INTO @prod_no, @amount
	WHILE @@FETCH_STATUS = 0
	BEGIN
		
		SET @tsf_perc = ISNULL((SELECT CASE WHEN @tsfcount = 1 THEN A.comm_tsf_first
		WHEN @TsfCount > 1 THEN A.comm_tsf_next 
		ELSE 0 END perc 
		FROM heal_item A
		JOIN heal_detail B ON B.heal_item_no = A.heal_item_no 
		WHERE B.heal_detail_no = @prod_no 
		), 0)

		SET @item_bonus =ROUND((@tsf_perc/100) * @real_receiving * ROUND(convert(float,@amount)/convert(float,@sale_price),2), 0)
		SET @total_item010_bouns = @total_item010_bouns + @item_bonus 


	FETCH NEXT FROM item010_cur INTO @prod_no, @amount
	END
	CLOSE item010_cur 
	DEALLocATE item010_cur 


	DECLARE item020_cur CURSOR FOR
	SELECT prod_no, (qty * unit_price) sale_price FROM ord020_items 
	WHERE orderP_num = @order_num 

	OPEN item020_cur 
	FETCH NEXT FROM item020_cur INTO @prod_no, @amount
	WHILE @@FETCH_STATUS = 0
	BEGIN

		SET @tsf_perc = ISNULL((
		SELECT CASE WHEN @tsfcount = 1 THEN B.comm_tsf_first  
		WHEN @tsfcount > 1 ThEN B.comm_tsf_next 
		ELSE 0 END perc
		FROM prod010 A
		JOIN prod_sub_category B ON B.pkey_sub_cat = A.pkey_sub_cat 
		WHERE A.prod_no = @prod_no 
		), 0)
		
		--SET @item_bonus = ROUND((convert(float,@amount)/convert(float,@sale_price)* @tsf_perc / 100, 0)
		SET @item_bonus =ROUND((@tsf_perc/100) * @real_receiving * ROUND(convert(float,@amount)/convert(float,@sale_price),2), 0)
		SET @total_item020_bouns = @total_item020_bouns + @item_bonus 


	FETCH NEXT FROM item020_cur INTO @prod_no, @amount
	END
	CLOSE item020_cur 
	DEALLocATE item020_cur 
	--SELECT @cust_name = cust_name FROM customer WHERE cust_id = @cust_id 

	DECLARE @total_shared int
	SET @total_shared = @total_item010_bouns + @total_item020_bouns
	
	INSERT INTO @T
	(order_date,order_num ,cust_id, cust_name, sale_price, real_receiving, divided_count , ind_shared, payment_date )
	VALUES(@order_date, @order_num, @cust_id,@cust_name,@sale_price, @real_receiving, @divided_count,ROUND(CONVERT(float,@total_shared) / @divided_count,0) , @payment_date )


	FETCH NEXT FROM list_cur 
	INTO @order_num, @cust_id,@real_receiving, @payment_date

END
CLose list_cur
DEALLOCATE list_cur
*/

SELECT * FROM @T
ORDER BY order_date 
END
GO

exec sp_getComm_TransferBonus '秋雅',2012,1
--select * from empp010 where emp_name like '%秋%'