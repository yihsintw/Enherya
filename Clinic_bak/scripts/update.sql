USE Clinic
GO

if NOT EXISTS(select c.* from sys.tables t
join sys.columns c ON c.object_id = t.object_id 
where t.name = 'prod010'
and c.name = 'pkey_sub_cat')
ALTER TABLE dbo.prod010 ADD
	pkey_sub_cat uniqueidentifier NULL
GO

IF OBJECT_ID('prod_sub_category') IS NULL
CREATE TABLE [dbo].[prod_sub_category](
	[pkey_sub_cat] [uniqueidentifier] NOT NULL,
	[prod_sub_cat] [varchar](20) NOT NULL,
	[deleted] [bit] NOT NULL,
	[update_date] [datetime] NULL,
 CONSTRAINT [PK_prod_sub_category] PRIMARY KEY CLUSTERED 
(
	[pkey_sub_cat] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY]
) ON [PRIMARY]
GO

/*
if not exists(select c.* from sys.tables t
join sys.columns c ON c.object_id = t.object_id 
where t.name = 'therapy_laser'
and c.name = 'therapy_class')
ALTER TABLE dbo.therapy_laser ADD
	therapy_class varchar(20) NULL
GO

if not exists(select c.* from sys.tables t
join sys.columns c ON c.object_id = t.object_id 
where t.name = 'therapy_niddle'
and c.name = 'therapy_class')
ALTER TABLE dbo.therapy_niddle ADD
	therapy_class varchar(20) NULL
GO

if not exists(select c.* from sys.tables t
join sys.columns c ON c.object_id = t.object_id 
where t.name = 'therapy_nursing'
and c.name = 'therapy_class')
ALTER TABLE dbo.therapy_nursing ADD
	therapy_class varchar(20) NULL
GO
*/

IF NOT EXISTS(select c.* from sys.tables t
JOIN sys.columns c ON c.object_id = t.object_id 
WHERE t.name = 'heal_item'
AND c.name = 'therapy_class')
ALTER TABLE dbo.heal_item ADD
	therapy_class varchar(20) NULL
GO

IF NOT EXISTS(select c.* from sys.tables t
JOIN sys.columns c ON c.object_id = t.object_id 
WHERE t.name = 'customer'
AND c.name = 'source_from')
ALTER TABLE dbo.customer ADD
	source_from varchar(20) NULL
GO

IF NOT EXISTS(select c.* from sys.tables t
JOIN sys.columns c ON c.object_id = t.object_id 
WHERE t.name = 'customer'
AND c.name = 'reason_absent')
ALTER TABLE dbo.customer ADD
	reason_absent varchar(30) NULL
GO

IF NOT EXISTS(select c.* from sys.tables t
JOIN sys.columns c ON c.object_id = t.object_id 
WHERE t.name = 'therapy_nursing_items'
AND c.name = 'response')
ALTER TABLE dbo.therapy_nursing_items ADD
	response varchar(50) NULL
GO

IF NOT EXISTS(select c.* from sys.tables t
JOIN sys.columns c ON c.object_id = t.object_id 
WHERE t.name = 'empp010'
AND c.name = 'emp_code')
ALTER TABLE dbo.empp010 ADD
	emp_code varchar(10) NULL
GO

IF OBJECT_ID('rssp_GetProdList') IS NOT NULL
DROP PROC rssp_GetProdList
GO

CREATE PROC rssp_GetProdList
@order_no varchar(20)
, @order_status varchar(10)
, @balance_status varchar(10)
, @cust_name varchar(10)
AS
BEGIN
	SELECT ord.update_date
	, ord.cust_id , cust.cust_name 
	, itm.prod_no , itm.prod_name  
	, itm.prod_spec 
	, itm.prod_name + ' ' + itm.prod_spec AS prodName
	, itm.qty , itm.unit_price 
	, emp.emp_code, emp.emp_name 
	, ord.is_paidoff
	, ord.is_closed
	FROM ord020 ord
	JOIN ord020_items itm ON itm.orderP_num = ord.orderP_num 
	LEFT JOIN customer cust ON cust.cust_id = ord.cust_id 
	LEFT JOIN empp010 emp ON emp.emp_id  = ord.update_id
	WHERE 1 = CASE WHEN ISNULL(@order_no,'')= '' THEN 1
	WHEN ord.orderP_num = @order_no THEN 1 ELSE 0 END
	AND 1 = CASE WHEN ISNULL(@cust_name,'') = '' THEN 1
	WHEN ord.cust_name LIKE '%' + @cust_name +'%' THEN 1 ELSE 0 END
	AND 1 = CASE WHEN @order_status = 'A' THEN 1
	WHEN @order_status = 'U' AND ISNULL(ord.is_closed ,0) = 0 THEN 1
	WHEN @order_status = 'C' AND ISNULL(ord.is_closed, 0) = 1 THEN 1
	WHEN ISNULL(@order_status,'') = '' AND ISNULL(ord.is_closed, 0) = 0 THEN 1 
	ELSE 0 END
	AND 1 = CASE WHEN @balance_status = 'A' THEN 1
	WHEN @balance_status = 'U' AND ISNULL(ord.is_paidoff ,0) = 0 THEN 1
	WHEN @balance_status = 'P' AND ISNULL(ord.is_paidoff, 0) = 1 THEN 1
	WHEN ISNULL(@balance_status,'') = '' AND ISNULL(ord.is_paidoff, 0) = 0 THEN 1 
	ELSE 0 END
END
GO

IF OBJECT_ID('rssp_GetNewCustomerStat') IS NOT NULL
DROP PROC rssp_GetNewCustomerStat
GO

CREATE PROC rssp_GetNewCustomerStat
@dateFrom date,
@dateEnd date
AS
BEGIN
	SELECT cust.create_date  
	, cust.cust_name 
	, healMst.item_name + '-' + healItm.item_name + '-' + dtl.detail_name AS OrderName
	, ISNULL(((itm.sale_price * itm.qty) - itm.discount),0) AS SalePrice
	, cust.source_from , cust.reason_absent 
	FROM customer cust
	LEFT JOIN ord010 ord ON ord.cust_id = cust.cust_id  
	JOIN ord010_items itm ON itm.ord_pkey = ord.pkey 
	JOIN heal_detail dtl ON dtl.heal_detail_no = itm.heal_detail_no 
	JOIN heal_item healItm ON healItm.heal_item_no = dtl.heal_item_no 
	JOIN heal_master healMst ON healMst.heal_no = healItm.heal_no 
	WHERE CONVERT(date,CONVERT(varchar,cust.create_date ,111)) BETWEEN @dateFrom AND @dateEnd 
	UNION
	SELECT cust.create_date 
	, cust.cust_name 
	, itm.prod_name AS OrderName
	, ISNULL(itm.unit_price  * itm.qty ,0) AS SalePrice
	, cust.source_from, cust.reason_absent
	FROM customer cust
	LEFT JOIN ord020 ord ON ord.cust_id = cust.cust_id 
	JOIN ord020_items itm ON itm.orderP_num  = ord.orderP_num 
	WHERE CONVERT(date,CONVERT(varchar,cust.create_date ,111)) BETWEEN @dateFrom AND @dateEnd 
END
GO

IF OBJECT_ID('rssp_BalanceDailyReport') IS NOT NULL
DROP PROC rssp_BalanceDailyReport
GO

CREATE PROC rssp_BalanceDailyReport
@d date
AS
BEGIN

SELECT  
cust_id, cust_name , create_date
, SUM(payable_amount) payable_amount
, sum(balance) balance
, sum(cash_paidoff) cash_paidoff
, SUM(credit_paidoff) credit_paidoff
, SUM(cash_payable) cash_payable
, SUM(credit_payable) credit_payable
, SUM(other_cash) other_cash
, SUM(other_credit) other_credit
, CASE WHEN EXISTS(SELECT * FROM customer WHERE CONVERT(date,create_date) = CONVERT(date,@d) 
AND cust_name = cust_name ) THEN 'Y' ELSE 'N' END IsNewCust
FROM (
SELECT ord.cust_id, ord.cust_name, convert(date,create_date) create_date
, payable_amount
, CASE WHEN ISNULL(ord.balance,0) = 0 THEN ISNULL((SELECT SUM(ISNULL(amount,0)) FROM ord010_payment WHERE order_num = ord.order_num AND payment_type='CASH'),0) ELSE 0 END cash_paidoff
, CASE WHEN ISNULL(ord.balance,0) = 0 THEN ISNULL((SELECT SUM(ISNULL(amount,0)) FROM ord010_payment WHERE order_num = ord.order_num AND payment_type='CREDIT'),0) ELSE 0 END credit_paidoff
, CASE WHEN ISNULL(ord.balance,0) = 1 THEN ISNULL((SELECT SUM(ISNULL(amount,0)) FROM ord010_payment WHERE order_num = ord.order_num AND payment_type='CASH'),0) ELSE 0 END cash_payable
, CASE WHEN ISNULL(ord.balance,0) = 1 THEN ISNULL((SELECT SUM(ISNULL(amount,0)) FROM ord010_payment WHERE order_num = ord.order_num AND payment_type='CREDIT'),0) ELSE 0 END credit_payable
, ord.balance
, 0 other_cash
, 0 other_credit
FROM (
SELECT o1.order_num, c.cust_id, c.cust_name, o1.payable_amount
,  o1.payable_amount - ISNULL((SELECT SUM(ISNULL(amount,0)) FROM ord010_payment WHERE order_num = o1.order_num),0) balance
, convert(varchar,o1.create_date,111) create_date 
FROM ord010 o1
JOIN customer c ON c.cust_id = o1.cust_id 
) ord
WHERE CONVERT(date,create_date)  = @d 
UNION
SELECT A.cust_id, C.cust_name, convert(date,B.create_date) create_date
, 0 payable_amount
, 0 cash_paidoff
, 0 credit_paidoff
, 0 cash_payable
, 0 credit_payable
, 0 balance
, CASE WHEN B.payment_type = 'CASH' THEN B.amount ELSE 0 END other_cash
, CASE WHEN B.payment_type = 'CREDIT' THEN B.amount ELSE 0 END other_credit
FROM ord010 A
JOIN ord010_payment B ON B.order_num = A.order_num 
JOIN customer C ON C.cust_id = A.cust_id
WHERE CONVERT(date,B.create_date) = CONVERT(date,@d ) 
AND CONVERT(date,A.create_date) < CONVERT(date,@d)
UNION
SELECT A.cust_name , A.cust_name --, C.cust_id, C.cust_name
, CONVERT(date,CONVERT(varchar,A.create_date,111)) create_date   
, A.sale_price payable_amount
, CASE WHEN A.is_paidoff = 1 AND A.payment_type = 'CASH' THEN A.sale_price ELSE 0 END cash_paidoff
, CASE WHEN A.is_paidoff = 1 AND A.payment_type = 'CREDIT' THEN A.sale_price ELSE 0 END credit_paidoff
, 0 cash_payable
, 0 credit_payable
, CASE WHEN A.is_paidoff = 0 THEN A.sale_price ELSE 0 END balance
, 0 other_cash
, 0 other_credit
FROM ord020 A
JOIN ord020_items B ON B.orderP_num = A.orderP_num 
--JOIN customer C ON C.cust_id = A.cust_id 
WHERE CONVERT(date,CONVERT(varchar,A.create_date,111)) = @d 
) ord1
GROUP BY cust_id, cust_name , create_date

END
GO

IF NOT EXISTS(select c.* from sys.tables t
JOIN sys.columns c ON c.object_id = t.object_id 
WHERE t.name = 'heal_master'
AND c.name = 'root_name')
ALTER TABLE dbo.heal_master ADD
	root_name varchar(10) NULL
GO

IF OBJECT_ID('rssp_getTotalPayment') IS NOT NULL
DROP PROC rssp_getTotalPayment
GO

CREATE PROC rssp_getTotalPayment
@d date
AS
DECLARE @firstD date
BEGIN
	SET @firstD = convert(date,(convert(varchar,month(@d)) + '/01/' + convert(varchar,year(@d))))
	--select ISNULL((
	SELECT * 
	--sum(amount)
	FROM ord010_payment 
	WHERE convert(date,create_date) between @firstD AND @d
	--),0) TotalBalance
END
GO

if NOT EXISTS(select c.* from sys.tables t
join sys.columns c ON c.object_id = t.object_id 
where t.name = 'therapy_niddle_items'
and c.name = 'response')
ALTER TABLE dbo.therapy_niddle_items ADD
	response varchar(50) NULL
GO

--分類主目錄
IF Object_ID('therapy_root') IS NOT NULL
DROP Table therapy_root
GO

CREATE TABLE [dbo].[therapy_root](
	[pkey] [uniqueidentifier] NOT NULL,
	[classid] [int] NOT NULL,
	[root_name] [varchar](10) NOT NULL,
	[item] [int]
 CONSTRAINT [PK_therapy_root] PRIMARY KEY CLUSTERED 
(
	[pkey] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [dbo].[therapy_root] ADD  CONSTRAINT [DF_therapy_root_pkey]  DEFAULT (newid()) FOR [pkey]
GO

CREATE UNIQUE NONCLUSTERED INDEX IX_therapy_root ON dbo.therapy_root
	(
	classid,
	root_name
	) WITH( STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX IX_therapy_root_1 ON dbo.therapy_root
	(
	classid,
	item,
	root_name
	) WITH( STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
GO

INSERT INTO therapy_root 
SELECT NEWID(), 1, '醫療', 1
UNION
SELECT NEWID(), 1, '美容', 2
UNION
SELECT NEWID(), 2, '雷射', 1
UNION
SELECT NEWID(), 2, '注射', 2
UNION
SELECT NEWID(), 2, '療程', 3
GO

--分類子目錄
IF OBJECT_ID('therapy_class') IS NOT NULL
DROP TABLE therapy_class
GO

CREATE TABLE [dbo].[therapy_class](
	[pkey] [uniqueidentifier] NOT NULL,
	[therapy_class] [varchar](20) NOT NULL,
 CONSTRAINT [PK_therapy_class] PRIMARY KEY CLUSTERED 
(
	[pkey] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [dbo].[therapy_class] ADD  CONSTRAINT [DF_therapy_class_pkey]  DEFAULT (newid()) FOR [pkey]
GO

IF NOT EXISTS(select * from sys.indexes where name='IX_therapy_class')
CREATE UNIQUE NONCLUSTERED INDEX IX_therapy_class ON dbo.therapy_class
	(
	therapy_class
	) WITH( STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
GO

INSERT therapy_class(pkey,therapy_class) VALUES(NewID(),'光纖')
INSERT therapy_class(pkey,therapy_class) VALUES(NewID(),'飛梭')
INSERT therapy_class(pkey,therapy_class) VALUES(NewID(),'淨膚')
INSERT therapy_class(pkey,therapy_class) VALUES(NewID(),'外科手術')
INSERT therapy_class(pkey,therapy_class) VALUES(NewID(),'生髮')
INSERT therapy_class(pkey,therapy_class) VALUES(NewID(),'肉毒桿菌')
INSERT therapy_class(pkey,therapy_class) VALUES(NewID(),'玻尿酸')
INSERT therapy_class(pkey,therapy_class) VALUES(NewID(),'美塑')
INSERT therapy_class(pkey,therapy_class) VALUES(NewID(),'微晶瓷')
INSERT therapy_class(pkey,therapy_class) VALUES(NewID(),'溶脂')
INSERT therapy_class(pkey,therapy_class) VALUES(NewID(),'點滴')
INSERT therapy_class(pkey,therapy_class) VALUES(NewID(),'電波')
INSERT therapy_class(pkey,therapy_class) VALUES(NewID(),'護理')
GO

--報表目錄
iF OBJECT_ID('report_class') IS NOT NULL
DROP TABLE report_class
GO

CREATE TABLE [dbo].[report_class](
	[pkey] [uniqueidentifier] NOT NULL,
	[classid] [int] NOT NULL,
	[root_name] [varchar](10) NOT NULL,
	[therapy_class] [varchar](20) NOT NULL,
 CONSTRAINT [PK_report_class] PRIMARY KEY CLUSTERED 
(
	[pkey] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [dbo].[report_class] ADD  CONSTRAINT [DF_report_class_pkey]  DEFAULT (newid()) FOR [pkey]
GO

CREATE NONCLUSTERED INDEX IX_report_class ON dbo.report_class
	(
	classid,
	therapy_class
	) WITH( STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
GO

INSERT INTO report_class 
(pkey,classid,root_name,therapy_class)
SELECT NEWID(),1,'醫療','外科手術'
UNION
SELECT NEWID(),1,'醫療','生髮'
UNION
SELECT NEWID(),1,'醫療','肉毒桿菌'
UNION
SELECT NEWID(),1,'醫療','玻尿酸'
UNION
SELECT NEWID(),1,'醫療','美塑'
UNION
SELECT NEWID(),1,'醫療','微晶瓷'
UNION
SELECT NEWID(),1,'醫療','溶脂'
UNION
SELECT NEWID(),1,'醫療','點滴'
UNION
SELECT NEWID(),1,'醫療','光纖'
UNION
SELECT NEWID(),1,'醫療','飛梭'
UNION
SELECT NEWID(),1,'醫療','淨膚'
UNION
SELECT NEWID(),1,'醫療','護理'
UNION
SELECT NEWID(),1,'美容','電波'
UNION
SELECT NEWID(),2,'注射','外科手術'
UNION
SELECT NEWID(),2,'注射','生髮'
UNION
SELECT NEWID(),2,'注射','肉毒桿菌'
UNION
SELECT NEWID(),2,'注射','玻尿酸'
UNION
SELECT NEWID(),2,'注射','美塑'
UNION
SELECT NEWID(),2,'注射','微晶瓷'
UNION
SELECT NEWID(),2,'注射','溶脂'
UNION
SELECT NEWID(),2,'注射','點滴'
UNION
SELECT NEWID(),2,'雷射','光纖'
UNION
SELECT NEWID(),2,'雷射','飛梭'
UNION
SELECT NEWID(),2,'雷射','淨膚'
UNION
SELECT NEWID(),2,'療程','電波'
UNION
SELECT NEWID(),2,'療程','護理'
GO

IF Object_ID('customer_consult') IS NOT  NULL
DROP TABLE customer_consult
GO
CREATE TABLE [dbo].[customer_consult](
	[pkey] [uniqueidentifier] NOT NULL,
	[cust_id] [varchar](10) NULL,
	[subject] [varchar](50) NULL,
	[comment] [varchar](8000) NULL,
	[create_date] [datetime] NOT NULL,
 CONSTRAINT [PK_customer_consult] PRIMARY KEY CLUSTERED 
(
	[pkey] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
ALTER TABLE [dbo].[customer_consult] ADD  CONSTRAINT [DF_customer_consult_pkey]  DEFAULT (newid()) FOR [pkey]
GO
ALTER TABLE [dbo].[customer_consult] ADD  CONSTRAINT [DF_customer_consult_create_date]  DEFAULT (getdate()) FOR [create_date]
GO

IF NOT EXISTS(SELECT * FROM sec_app WHERE app_code = 'RPT')
BEGIN
INSERT INTO sec_app 
(app_code,app_name,app_group,item)
VALUES('RPT','報表清單','集團企業',0)
END
ELSE
BEGIN
UPDATE sec_app 
SET app_name = '報表清單'
, app_group = '集團企業'
, item = 0	
WHERE app_code = 'RPT'
END

DECLARE @pos_id int
IF EXISTS(SELECT * FROM sec_Position WHERE position = '系統管理員')
BEGIN
	SELECT @pos_id = position_id  FROM sec_Position WHERE position = '系統管理員'
END
ELSE
BEGIN
	INSERT INTO sec_Position
	(position)
	VALUES('系統管理員')
	
	SELECT @pos_id = position_id  FROM sec_Position WHERE position = '系統管理員'
END

IF NOT EXISTS(SELECT * FROM sec_positions_app WHERE app_code = 'RPT'
AND position_id = @pos_id)
BEGIN
	INSERT INTO sec_positions_app
	(pkey,app_code,position_id,enable_access,enable_modify,enable_delete,enable_insert)
	VALUES(NewID(), 'RPT',@pos_id,1,1,1,1)
END
GO

--2011/05/01
IF OBJECT_ID('customer_source') IS NOT NULL
DROP TABLE customer_source
GO

CREATE TABLE [dbo].[customer_source](
	[pkey] [uniqueidentifier] NOT NULL DEFAULT NEWID(),
	[source] [varchar](50) NULL,
 CONSTRAINT [PK_customer_source] PRIMARY KEY CLUSTERED 
(
	[pkey] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY]
) ON [PRIMARY]

GO

IF OBJECT_ID('customer_reason') IS NOT NULL
DROP TABLE customer_reason
GO

CREATE TABLE [dbo].[customer_reason](
	[pkey] [uniqueidentifier] NOT NULL DEFAULT NEWID(),
	[reason] [varchar](50) NULL,
 CONSTRAINT [PK_customer_reason] PRIMARY KEY CLUSTERED 
(
	[pkey] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY]
) ON [PRIMARY]

GO

if NOT EXISTS(select c.* from sys.tables t
join sys.columns c ON c.object_id = t.object_id 
where t.name = 'ord010_payment'
and c.name = 'invoice_type')
ALTER TABLE dbo.ord010_payment ADD
	invoice_type varchar(10) NULL
GO

if NOT EXISTS(select c.* from sys.tables t
join sys.columns c ON c.object_id = t.object_id 
where t.name = 'ord010_payment'
and c.name = 'invoice_no')
ALTER TABLE dbo.ord010_payment ADD
	invoice_no varchar(30) NULL
GO

IF Object_ID('ord020_payment') IS NOT NULL
DROP TABLE ord020_payment
GO

CREATE TABLE [dbo].[ord020_payment](
	[pkey] [uniqueidentifier] NOT NULL DEFAULT NewID(),
	[orderP_num] [varchar](10) NULL,
	[payment_type] [varchar](10) NULL,
	[amount] [int] NULL,
	[create_id] [varchar](30) NULL,
	[create_date] [datetime] NULL,
	[invoice_type] [varchar](2) NULL,
	[invoice_no] [varchar](30) NULL,
 CONSTRAINT [PK_ord020_payment] PRIMARY KEY CLUSTERED 
(
	[pkey] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
ALTER TABLE [dbo].[ord020_payment]  WITH CHECK ADD  CONSTRAINT [FK_ord020_payment_ord020] FOREIGN KEY([orderP_num])
REFERENCES [dbo].[ord020] ([orderP_num])
ON DELETE CASCADE
GO
ALTER TABLE [dbo].[ord020_payment] CHECK CONSTRAINT [FK_ord020_payment_ord020]
GO

if NOT EXISTS(select c.* from sys.tables t
join sys.columns c ON c.object_id = t.object_id 
where t.name = 'ord020_items'
and c.name = 'is_claimed')
ALTER TABLE dbo.ord020_items ADD
	is_claimed bit NULL DEFAULT 0
GO

if NOT EXISTS(select c.* from sys.tables t
join sys.columns c ON c.object_id = t.object_id 
where t.name = 'Inv010'
and c.name = 'claim_type')

ALTER TABLE dbo.Inv010 ADD
	claim_type varchar(10) NULL
GO

if NOT EXISTS(select c.* from sys.tables t
join sys.columns c ON c.object_id = t.object_id 
where t.name = 'Inv010'
and c.name = 'order_type')

ALTER TABLE dbo.Inv010 ADD
	order_type varchar(2) NULL
GO

if NOT EXISTS(select c.* from sys.tables t
join sys.columns c ON c.object_id = t.object_id 
where t.name = 'Inv010'
and c.name = 'order_num')

ALTER TABLE dbo.Inv010 ADD
	order_num varchar(10) NULL
GO

if NOT EXISTS(select c.* from sys.tables t
join sys.columns c ON c.object_id = t.object_id 
where t.name = 'Inv010'
and c.name = 'unit_price')

ALTER TABLE dbo.Inv010 ADD
	unit_price float(53) NULL
GO


IF OBJECT_ID('comm_calc') IS NOT NULL
DROP TABLE [dbo].[comm_calc]
GO
CREATE TABLE [dbo].[comm_calc](
	[pkey] [uniqueidentifier] NOT NULL DEFAULT newid(),
	[position_id] [int] NULL,
	[ctype] [int] NULL,
	[min_sale] [int] NULL,
	[pct] [int] NULL,
 CONSTRAINT [PK_comm_calc] PRIMARY KEY CLUSTERED 
(
	[pkey] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY]
) ON [PRIMARY]
GO

if NOT EXISTS(select c.* from sys.tables t
join sys.columns c ON c.object_id = t.object_id 
where t.name = 'sec_app'
and c.name = 'subItem')
ALTER TABLE dbo.sec_app ADD
	subItem int NULL
GO

IF NOT EXISTS(SELECT * FROM sec_app WHERE app_code = 'BonusCalc')
INSERT INTO sec_app 
SELECT 'BonusCalc','績效試算','獎金',0,6
GO

DECLARE @app_code varchar(20)
DECLARE @position_id int
SET @app_code = 'BonusCalc'
SET @position_id = (SELECT position_id FROM sec_Position WHERE position = '系統管理員')
IF NOT EXISTS(SELECT * FROM sec_positions_app WHERE app_code = @app_code 
AND position_id = @position_id 
)
BEGIN
	INSERT INTO sec_positions_app 
	(pkey,app_code,position_id,enable_access,enable_modify,enable_delete,enable_insert)
	SELECT NEWID(), @app_code , @position_id , 1,1,1,1
END
GO

if NOT EXISTS(select c.* from sys.tables t
join sys.columns c ON c.object_id = t.object_id 
where t.name = 'customer'
and c.name = 'source_from_other')
ALTER TABLE dbo.customer ADD
	source_from_other varchar(500) NULL,
	sleep_hour int NULL,
	sleep_status varchar(20) NULL,
	mc_days int NULL,
	mc_last_date date NULL,
	bowel_movement varchar(20) NULL,
	urinate varchar(20) NULL,
	skin_disease1 bit NULL,
	skin_disease2 bit NULL,
	skin_disease3 bit NULL,
	skin_disease4 bit NULL,
	skin_disease5 bit NULL,
	health_disease1 bit NULL,
	health_disease2 bit NULL,
	health_disease3 bit NULL,
	health_disease4 bit NULL,
	health_disease5 bit NULL,
	health_disease6 bit NULL,
	health_status_other varchar(50) NULL,
	improve_dehydrate bit NULL,
	improve_wrinkle bit NULL,
	improve_allergy bit NULL,
	improve_pore bit NULL,
	improve_acne bit NULL,
	improve_pock bit NULL,
	improve_nevus bit NULL,
	improve_spot bit NULL,
	improve_darkskin bit NULL,
	improve_others varchar(100) NULL
GO
SET ANSI_PADDING OFF
GO