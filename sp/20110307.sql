USE [clinic]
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

IF OBJECT_ID('therapy_class') IS NOT NULL
DROP TABLE therapy_class
GO
CREATE TABLE [dbo].[therapy_class](
	[pkey] [uniqueidentifier] NOT NULL,
	[therapy_root] [varchar](10) NULL,
	[therapy_class] [varchar](20) NULL,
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
	therapy_root,
	therapy_class
	) WITH( STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
GO

INSERT therapy_class(pkey,therapy_root,therapy_class) VALUES('87B22A6F-CFE0-4A45-847F-46E28800CA8F','¹q®g','¥úÅÖ')
INSERT therapy_class(pkey,therapy_root,therapy_class) VALUES('B640C1BE-C1E8-47B1-960A-46E5759B71FC','¹q®g','­¸±ô')
INSERT therapy_class(pkey,therapy_root,therapy_class) VALUES('BB658D76-CA15-4160-AF55-535166563303','¹q®g','²b½§')
INSERT therapy_class(pkey,therapy_root,therapy_class) VALUES('C6D7E813-893F-436D-83BA-E478AB055666','ª`®g','¥~¬ì¤â³N')
INSERT therapy_class(pkey,therapy_root,therapy_class) VALUES('12DF0FC7-83AB-4809-97B0-EF029EA9065B','ª`®g','¥Í¾v')
INSERT therapy_class(pkey,therapy_root,therapy_class) VALUES('3C546BD3-F0AE-48EB-931A-CA7B6F8F7E02','ª`®g','¦×¬r±ìµß')
INSERT therapy_class(pkey,therapy_root,therapy_class) VALUES('AB557156-F8AE-470D-A55B-5654D4791BBA','ª`®g','¬Á§¿»Ä')
INSERT therapy_class(pkey,therapy_root,therapy_class) VALUES('7729B505-56DA-4AD0-BC55-A884BD1093EC','ª`®g','¬ü¶ì')
INSERT therapy_class(pkey,therapy_root,therapy_class) VALUES('FCC90CC1-F5C2-4E7C-9F5B-8E9FD7E37F03','ª`®g','·L´¹²¡')
INSERT therapy_class(pkey,therapy_root,therapy_class) VALUES('94CBF1CE-0D78-4605-BE7A-FB73E415C33B','ª`®g','·»¯×')
INSERT therapy_class(pkey,therapy_root,therapy_class) VALUES('E6E550D4-1CE2-4341-A911-F92F1229DAF9','ª`®g','ÂIºw')
INSERT therapy_class(pkey,therapy_root,therapy_class) VALUES('4EA253EB-EA9A-4776-9CF4-56DE3D549F5B','Àøµ{','¹qªi')
INSERT therapy_class(pkey,therapy_root,therapy_class) VALUES('004061B1-B43B-4253-A8E0-49B6616D43F2','Àøµ{','Å@²z')
GO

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

USE clinic
GO

USE clinic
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

IF Object_ID('therapy_root') IS NOT NULL
DROP Table therapy_root
GO

CREATE TABLE [dbo].[therapy_root](
	[pkey] [uniqueidentifier] NOT NULL,
	[classid] [int] NULL,
	[root_name] [varchar](10) NULL,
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

INSERT INTO therapy_root 
SELECT NEWID(), 1, 'ÂåÀø'
UNION
SELECT NEWID(), 1, '¬ü®e'
UNION
SELECT NEWID(), 2, '¹p®g'
UNION
SELECT NEWID(), 2, 'ª`®g'
UNION
SELECT NEWID(), 2, 'Àøµ{'
GO

ALTER TABLE dbo.therapy_niddle_items ADD
	response varchar(50) NULL
GO

SET ANSI_PADDING OFF
GO