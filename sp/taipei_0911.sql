--台北更新部份
USE clinic
GO
ALTER TABLE dbo.ord010_payment ADD
	route_num varchar(30) NULL
GO

IF OBJECT_ID('sp_update_ord010_payment') IS NOT NULL
DROP PROC sp_update_ord010_payment
GO

CREATE PROC sp_update_ord010_payment
@update_type varchar(2)
,@pkey uniqueidentifier
,@order_num varchar(20) = null
,@payment_type varchar(10) = null
,@amount int = 0
,@create_id varchar(30) = null
,@create_date datetime = null
,@invoice_type varchar(10)=null
,@invoice_no varchar(30) = null
,@is_approved bit = 0
,@approved_date datetime = null
,@approved_emp_id varchar(30)= null
,@accounting_date datetime = null
,@unapproved_date datetime = null
,@unapproved_emp_id varchar(30) = null
,@is_reviewed bit =0
,@route_num varchar(30) = null
AS
BEGIN
	IF @update_type = 'S'
	BEGIN
		SELECT * FROM ord010_payment WHERE pkey = @pkey
	END
	ELSE IF @update_type = 'I'
	BEGIN
		INSERT INTO ord010_payment 
		(pkey,order_num,payment_type,amount,create_id,create_date,invoice_type,invoice_no,is_approved,approved_date,approved_emp_id,accounting_date,unapproved_date,unapproved_emp_id, is_reviewed, route_num)
		VALUES(@pkey,@order_num,@payment_type,@amount,@create_id,@create_date,@invoice_type,@invoice_no,@is_approved,@approved_date,@approved_emp_id,@accounting_date,@unapproved_date,@unapproved_emp_id, @is_reviewed, @route_num)
	END
	ELSE IF @update_type = 'U'
	BEGIN
		UPDATE ord010_payment 
		SET order_num = @order_num
		,payment_type = @payment_type
		,amount = @amount
		,create_id = @create_id
		,create_date = @create_date
		,invoice_type = @invoice_type
		,invoice_no = @invoice_no
		,is_approved = @is_approved
		,approved_date = @approved_date
		,approved_emp_id = @approved_emp_id
		,accounting_date = @accounting_date
		,unapproved_date = @unapproved_date
		,unapproved_emp_id = @unapproved_emp_id
		,is_reviewed = @is_reviewed 
		,route_num = @route_num
		WHERE pkey = @pkey 
	END
	ELSE IF @update_type = 'D'
	BEGIN
		DELETE FROM ord010_payment WHERE pkey = @pkey
	END
END
GO
sp_update_ord010_payment @update_type='S', @pkey=null