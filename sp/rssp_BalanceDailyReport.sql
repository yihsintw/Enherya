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

exec rssp_BalanceDailyReport '3/17/2011'