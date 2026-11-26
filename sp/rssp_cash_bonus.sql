IF Object_ID('rssp_cash_bonus') IS NOT NULL
Drop Proc rssp_cash_bonus
GO

CREATE PROC rssp_cash_bonus
@yr int, @mn int
AS
BEGIN
SELECT emp_name, emp_id , ISNULL(create_date,CONVERT(date, convert(varchar,@yr) + '/' + convert(varchar,@mn) + '/1')) create_date , order_num , amount  FROM (
SElECT emp1.emp_name, emp1.emp_id
, A.create_date, A.order_num, ISNULL(A.amount, 0) amount
FROM (
SELECT emp.emp_name , emp.emp_id , ord.create_date, ord.order_num
, ISNULL(sum(p.amount), 0) amount
FROM ord010 ord
JOIN empp010 emp ON emp.emp_id = ord.create_id 
LEFT JOIN ord010_payment p ON p.order_num = ord.order_num AND p.payment_type = 'CASH'
WHERE Year(CONVERT(date,ord.create_date)) = @yr
AND MONTH(ord.create_date) = @mn 
GROUP BY emp.emp_name , emp.emp_id , ord.create_date, ord.order_num
) A
full join empp010 emp1 ON emp1.emp_id = A.emp_id 
UNION
SElECT emp1.emp_name, emp1.emp_id
, A.create_date, A.order_num, ISNULL(A.amount, 0) amount
FROM (
SELECT emp.emp_name , emp_id , ord.create_date, ord.orderP_num order_num
, ord.sale_price amount
FROM ord020 ord
JOIN empp010 emp ON emp.emp_id = ord.create_id 
--LEFT JOIN ord020 ord020_payment p ON p.order_num = ord.order_num AND p.payment_type = 'CASH'
WHERE Year(CONVERT(date,ord.create_date)) = @yr
AND MONTH(ord.create_date) = @mn 
AND ord.is_paidoff = 1 AND ord.payment_type = 'CASH'
) A
full join empp010 emp1 ON emp1.emp_id = A.emp_id 
) F
WHERE EXISTS(
SELECT * FROM sec_EmpInPosition ep
JOIN sec_Position pos ON pos.position_id = ep.position_id 
WHERE ep.emp_id = F.emp_id 
AND pos.position not in ('醫生','經理', '系統管理員')
)
END
GO
rssp_cash_bonus 2011,3