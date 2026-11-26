USE clinic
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
DECLARE @order_num varchar(20)
DECLARE @cash_amount int
DECLARE @sharedCount int
DECLARE @sale_price int
DECLARE @shared_cash int
DECLARE @shared_perc float
DECLARE @ind_shared_cash int
DECLARE @order_date date
DECLARE @month_cash int

DECLARE @T table
(
order_date date
, order_num varchar(20)
, sale_price int
, total_cash int
, month_cash int
, shared_perc float
, shared_cash int
, divided_count int
, ind_shared_cash int
)

DECLARE list_cur CURSOR FOR
SELECT p.order_num, sum(p.amount) amount 
FROM ord010_payment p
JOIN ord010 o ON o.order_num = p.order_num
WHERE 1=1
AND (ISNULL(@yr,0) = 0 OR year(p.create_date) = @yr)
AND (ISNULL(@mon,0) = 0 OR MONTH(p.create_date) = @mon)
AND p.payment_type <> 'CREDIT'
AND o.is_approved = 1
GROUP BY p.order_num

OPEN list_cur
FETCH NEXT FROM list_cur INTO @order_num, @month_cash
WHILE @@FETCH_STATUS = 0
BEGIN
	IF EXISTS(
	SELECT * FROM ord010_commission 
	WHERE bonus_type = 'C' 
	AND order_num = @order_num
	AND emp_id = @emp_id
	)
	BEGIN
		SET @cash_amount = ISNULL((SELECT SUM(amount) cash FROM ord010_payment 
		WHERE order_num = @order_num 
		AND payment_type <> 'CREDIT'),0)
		
		
		SELECT @order_date = create_date, @sale_price = payable_amount 
		FROM ord010 
		WHERE order_num = @order_num
		SET @sharedCount = ISNULL((
		SELECT COUNT(order_num) FROM ord010_commission 
		WHERE bonus_type = 'C' 
		AND order_num = @order_num
		),0)
		--現金獎金比率
		SET @shared_perc = ISNULL((SELECT perc1 FROM comm_config WHERE comm_type = 'C'),0)
		--乖上現金獎金百分比後可得的現金獎金
		SET @shared_cash = ROUND(@month_cash * (@shared_perc/100), 0)
		--分均平配現金獎金的員工
		SET @ind_shared_cash = ROUND(CONVERT(float,@shared_cash) / CONVERT(float,@sharedCount), 0)
		
		INSERT INTO @T 
		(order_date, order_num,sale_price,total_cash,month_cash,shared_perc,shared_cash,divided_count,ind_shared_cash)
		SELECT @order_date, @order_num,@sale_price,@cash_amount,@month_cash,@shared_perc,@shared_cash,@sharedCount , @ind_shared_cash
		
	END
	FETCH NEXT FROM list_cur INTO @order_num, @month_cash
END
CLOSE list_cur
DEALLocATe list_cur

SELECT * FROM @T
ORDER BY order_date 

END
GO

ALTER TABLE dbo.customer ADD
	is_sms bit NULL
GO

ALTER TABLE dbo.inv_closed ADD
	avg_price int NULL,
	qty_used int NULL,
	qty_instock int NULL
GO

ALTER TABLE dbo.comm_sale_config ADD
	pkey_sub_cat uniqueidentifier NULL
GO

ALTER TABLE dbo.comm_sale_bonus_config ADD
	btype varchar(2) NULL
GO

ALTER TABLE dbo.prod_sub_category ADD
	pkey_root uniqueidentifier NULL
GO

ALTER TABLE dbo.prod_sub_category ADD
	comm_tsf_first float NULL,
	comm_tsf_next float NULL
GO

ALTER TABLE dbo.item_root ADD
	create_date datetime NOT NULL CONSTRAINT DF_item_root_create_date DEFAULT getdate()
GO

ALTER TABLE dbo.item_root ADD
	item_type varchar(2) NULL
GO

ALTER TABLE dbo.heal_item ADD
	anesthesia_cost int NULL
GO

IF OBJECT_ID('') IS NOT NULL
DROP TABLE comm_sale_bonus_config
GO

CREATE TABLE [dbo].[comm_sale_bonus_config](
	[pkey] [uniqueidentifier] NOT NULL,
	[position_id] [int] NULL,
	[floor_amount] [int] NULL,
	[ceil_amount] [int] NULL,
	[perc] [float] NULL,
 CONSTRAINT [PK_comm_sale_bonus_config] PRIMARY KEY CLUSTERED 
(
	[pkey] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
ALTER TABLE [dbo].[comm_sale_bonus_config] ADD  CONSTRAINT [DF_comm_sale_bonus_config_pkey]  DEFAULT (newid()) FOR [pkey]
GO

ALTER TABLE dbo.comm_sale_config ADD
	position_id int NULL
GO

IF OBJECT_ID('customer_nonorder_cat') IS NOT NULL
DROP TABLE customer_nonorder_cat
GO
CREATE TABLE [dbo].[customer_nonorder_cat](
	[pkey_nonorder_cat] [uniqueidentifier] NOT NULL,
	[nonorder_cat] [varchar](30) NULL,
 CONSTRAINT [PK_customer_nonorder_cat] PRIMARY KEY CLUSTERED 
(
	[pkey_nonorder_cat] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
ALTER TABLE [dbo].[customer_nonorder_cat] ADD  CONSTRAINT [DF_customer_nonorder_cat_pkey_nonorder_cat]  DEFAULT (newid()) FOR [pkey_nonorder_cat]
GO

if NOT EXISTS(select c.* from sys.tables t
join sys.columns c ON c.object_id = t.object_id 
where t.name = 'customer'
and c.name = 'pkey_nonorder_cat')
ALTER TABLE customer ADD
	pkey_nonorder_cat uniqueidentifier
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
	[pkey_sub_cat] [uniqueidentifier],
	[prod_sub_cat] [varchar](20),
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
	[sale_amount] [float],
	[qty_public] [int],
	[avg_price] [int]
)

BEGIN
	SET NOCOUNT ON;
	IF @pkeyCD IS NOT NULL
	BEGIN
		INSERT INTO @inv_closed 
		(pkey,pkey_closed_date, pkey_cat, prod_cat, pkey_sub_cat, prod_sub_cat,prod_no,prod_name,prod_spec,prod_unit,qty_closed,qty_add,qty_remove,bias, real_stock, qty_shared, qty_public)
		SELECT
		ic.pkey,ic.pkey_closed_date, ic
		.pkey_cat, pc.prod_cat
		, prod.pkey_sub_cat 
		, psc.prod_sub_cat 
		,ic.prod_no
		,ic.prod_name,ic.prod_spec,ic.prod_unit
		,ic.qty_closed,ic.qty_add,ic.qty_remove,ic.bias
		,ic.real_stock
		, ic.qty_shared
		, ic.qty_public
		FROM inv_closed  ic
		LEFT JOIN prod_category pc ON pc.pkey_cat = ic.pkey_cat
		LEFT JOIN prod010 prod ON prod.prod_no = ic.prod_no 
		LEFT JOIN prod_sub_category  psc ON psc.pkey_sub_cat = prod.pkey_sub_cat 
		WHERE pkey_closed_date = @pkeyCD 
		
	END
	ELSE
	BEGIN
		INSERT INTO @inv_closed 
		(pkey_cat, prod_cat, pkey_sub_cat, prod_sub_cat , prod_no,prod_name,prod_spec,prod_unit, qty_closed, qty_add, qty_remove )
		SELECT p.pkey_cat, pc.prod_cat
		, p.pkey_sub_cat , psc.prod_sub_cat 
		, p.prod_no,p.prod_name,p.prod_spec,p.prod_unit
		, 0,0,0
		FROM prod010 p
		LEFT JOIN prod_category pc ON pc.pkey_cat = p.pkey_cat	
		LEFT JOIN prod_sub_category psc ON psc.pkey_sub_cat = p.pkey_sub_cat 			
		
		--取得目前結案庫存	
		SELECT top 1 @pkeyCD = pkey_closed_date, @dteCloseDate = closed_date 
		FROM inv_closed_date 
		ORDER BY closed_date DESC
		
		IF @pkeyCD IS NOT NULL
		BEGIN
			UPDATE A
			SET A.qty_closed  = ISNULL(B.qty_closed , 0)
			, A.qty_add = ISNULL(B.qty_add, 0)
			, A.qty_remove = ISNULL(B.qty_remove, 0)
			, A.sale_amount = ISNULL(B.sale_amount, 0)
			, A.sale_qty = ISNULL(B.sale_qty, 0)
			, A.qty_public = ISNULL(B.qty_public, 0)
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
		, A.qty_public = ISNULL(E.qty_public,0)
		, A.avg_price = ISNULL(B.avg_price,0)
		FROM @inv_closed A
		LEFT JOIN (
		
		SELECT prod_no , SUM(qty) qty , AVG(DISTINCT unit_price) avg_price
		FROM Inv010 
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
		, SUM(oii.qty) qty_public 
		FROM ord010 o
		JOIN ord020_items oi ON oi.orderP_num = o.order_num 
		LEFT JOIN ord020_items oii ON oii.orderP_num = o.order_num AND oii.sale_type in ('P','F')
		WHERE 1 = CASE WHEN @dteCloseDate IS NULL ThEN 1 
		WHEN o.create_date  >= @dteCloseDate THEN 1
		ELSE 0 END
				GROUP BY oi.prod_no 
		) E ON E.prod_no = A.prod_no
		
	END
	
	DECLARE @prod_no varchar(30), @avg_price int
	DECLARE @rec_date datetime
	DECLARE @unit_price int
	DECLARE cur CURSOR FOR
	SELECT prod_no, avg_price FROM @inv_closed
	OPEN cur
	FETCH NEXT FROM cur INTO @prod_no, @avg_price
	WHILE @@FETCH_STATUS = 0
	BEGIN
		IF @avg_price = 0 
		BEGIN
		SELECT @rec_date = MAX(rec_date) FROM rec010 rec
		JOIN rec010_items itm ON itm.rec_no = rec.rec_no 
		JOIN pos010_items pitm ON pitm.pkey = itm.pkey_pos010_items 
		WHERE itm.prod_no = @prod_no 
		
		IF @rec_date IS NOT NULL
		BEGIN
			SELECT @unit_price = pitm.unit_price FROM rec010_items itm
			JOIN rec010 rec ON rec.rec_no = itm.rec_no 
			JOIN pos010_items pitm ON pitm.pkey = itm.pkey_pos010_items 
			WHERE rec.rec_date = @rec_date
			AND itm.prod_no = @prod_no 
			IF @unit_price IS NOT NULL
			BEGIN
				UPDATE @inv_closed 
				SET avg_price = @unit_price 
				WHERE prod_no = @prod_no 
			END
			ELSE
			BEGIN
				SELECT @unit_price = AVG(sup_price) FROM prod_sup WHERE prod_no = @prod_no AND sup_price <> 0
				UPDATE @inv_closed 
				SET avg_price = @unit_price
				WHERE prod_no = @prod_no 
			END
		END
		ELSE
		BEGIN
			SELECT @unit_price = AVG(sup_price) FROM prod_sup WHERE prod_no = @prod_no AND sup_price <> 0
			UPDATE @inv_closed 
			SET avg_price = @unit_price
			WHERE prod_no = @prod_no 
		END
	END

	FETCH NEXT FROM cur INTO @prod_no, @avg_price
	END
	
	CLOSE cur
	DEALLOCATE cur
	
    SELECT A.* FROM @inv_closed A
    LEFT JOIN prod_category B ON B.pkey_cat = A.pkey_cat 
    ORDER BY B.update_date
    
END
GO
--exec sp_get_inv_list '5072E735-D2C7-403F-9A5F-9CCB0651C517'
exec sp_get_inv_list null

