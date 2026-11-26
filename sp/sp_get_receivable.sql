use clinic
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
	WHEN payment_type = 'REFUND' THEN '退款'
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

sp_get_receivable @confirmStatus='U', @paidtype=''