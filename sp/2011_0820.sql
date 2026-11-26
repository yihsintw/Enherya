use clinic 
go 

INSERT INTO sys_payment_type
(payment_type, description)
SELECT payment_type, description FROM (
SELECT 'CHECK' As payment_type,'支票' As description
UNION
SELECT 'REMIT' As payment_type,'匯款' As escription
) T WHERE NOT EXISTS(SELECT * FROM sys_payment_type WHERE payment_type = T.payment_type)
GO

UPDATE sec_app
SET app_name = '入帳作業'
WHERE app_code = 'FinRec'
GO

ALTER TABLE dbo.ord010_payment ADD
	approved_date date NULL,
	approved_emp_id varchar(30) NULL,
	accounting_date date NULL,
	unapproved_date date NULL,
	unapproved_emp_id varchar(30) NULL
GO

IF OBJECT_ID('customer_images') IS NOT NULL
DROP TABLE customer_images
GO

CREATE TABLE [dbo].[customer_images](
	[pkey] [uniqueidentifier] NOT NULL DEFAULT NewID(),
	[img_id] [varchar](10) NOT NULL,
	[cust_id] [varchar](30) NOT NULL,
	[time_stamp] [varchar](10) NULL,
	[order_num] [varchar](10) NULL,
	[remarks] [varchar](250) NULL,
	[pkey_item] uniqueidentifier NULL,
	[heal_detail_no] varchar(20) NULL,
	[is_model] bit NULL DEFAULT 0,
 CONSTRAINT [PK_customer_images] PRIMARY KEY CLUSTERED 
(
	[pkey] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY]
) ON [PRIMARY]

GO

ALTER TABLE dbo.customer_images ADD
	pkey_item uniqueidentifier NULL,
	heal_detail_no varchar(20) NULL
GO

SET ANSI_PADDING OFF
GO

ALTER TABLE [dbo].[customer_images] ADD  CONSTRAINT [DF_customer_images_cust_id]  DEFAULT ('newid()') FOR [cust_id]
GO

ALTER TABLE dbo.ord010 ADD
	is_force_closed bit NULL,
	force_closed_emp_id varchar(30) NULL,
	force_closed_date date NULL,
	force_unclosed_emp_id varchar(30) NULL,
	force_unclosed_date date NULL
GO

IF OBJECT_ID('sp_get_receivable') IS NOT NULL
DROP PROC sp_get_receivable
GO

CREATE PROC sp_get_receivable
@order_num varchar(20)=null
, @cust_id varchar(20) = null
, @confirmStatus varchar(10) = null
, @paidType varchar(10) = null
AS
BEGIN
	SELECT p.pkey, ord.order_num, ord.cust_id, cust.cust_name, ord.payable_amount
	, CASE WHEN p.payment_type ='CREDIT' THEN '信用卡'
	WHEN payment_type = 'CASH' THEN '現金'
	WHEN payment_type = 'CHECK' THEN '支票'
	WHEN payment_type = 'REMIT' THEN '匯款'
	ELSE '' END payment_type
	, p.amount as payment_amount
	, emp.emp_name as handle_emp, CONVERT(date,p.create_date) as handle_date
	, case when ISNULL(p.invoice_type,0) = 2 THEN '二聯單'
	WHEN ISNULL(p.invoice_type,0) = 3 THEN '三聯單'
	ELSE '' END as invoice_type
	, p.invoice_no 
	, p.is_approved 
	, CONVERT(date,ord.create_date) as order_date
	, p.accounting_date 
	, p.approved_date 
	, p.approved_emp_id 
	, p.unapproved_date
	, p.unapproved_emp_id 
	FROM ord010_payment p
	JOIN ord010 ord ON ord.order_num = p.order_num 
	LEFT JOIN customer cust ON cust.cust_id = ord.cust_id 
	LEFT JOIN empp010 emp ON emp.emp_id = p.create_id 
	WHERE (ISNULL(@order_num,'') = '' OR ord.order_num= @order_num)
	AND (ISNULL(@cust_id, '') = '' OR ord.cust_id = @cust_id )
	AND (ISNULL(@confirmStatus,'') = '' OR @confirmStatus = 'A' OR (@confirmStatus='C' AND p.is_approved=1) OR (@confirmStatus='U' AND p.is_approved=0) )
	AND (ISNULL(@paidType,'')='' OR @paidType = 'ALL' OR (p.payment_type = @paidType))
END
GO

IF OBJECT_ID('therapy_operate_assistant') IS NOT NULL
DROP TABLE therapy_operate_assistant
GO

CREATE TABLE [dbo].[therapy_operate_assistant](
	[pkey] [uniqueidentifier] NOT NULL,
	[pkey_log] [uniqueidentifier] NOT NULL,
	[emp_id] [varchar](30) NULL,
	[emp_name] [varchar](30) NULL,
 CONSTRAINT [PK_therapy_operate_assistant] PRIMARY KEY CLUSTERED 
(
	[pkey] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY]
) ON [PRIMARY]

GO

ALTER TABLE [dbo].[therapy_operate_assistant] ADD  CONSTRAINT [DF_therapy_operate_assistant_pkey]  DEFAULT (newid()) FOR [pkey]
GO