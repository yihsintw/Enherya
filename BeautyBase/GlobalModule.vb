Imports System.Runtime.CompilerServices
Imports System.Transactions

Module GlobalModule
    <Extension()> _
    Function ToListWithNoLock(Of T)(qry As IQueryable(Of T)) As List(Of T)
        Using txn As New Transactions.TransactionScope(Transactions.TransactionScopeOption.Required, New TransactionOptions With {.IsolationLevel = IsolationLevel.ReadUncommitted})
            Return qry.ToList
        End Using
    End Function

    <Extension()> _
    Function ToObjectWithNoLock(Of T)(qry As IQueryable(Of T)) As T
        Using txn As New Transactions.TransactionScope(Transactions.TransactionScopeOption.Required, New TransactionOptions With {.IsolationLevel = IsolationLevel.ReadUncommitted})
            Return qry.FirstOrDefault
        End Using
    End Function

    <Extension()> _
    Function AsQueryableWithNoLock(Of T)(qry As IQueryable(Of T)) As IQueryable(Of T)
        Using txn As New Transactions.TransactionScope(Transactions.TransactionScopeOption.Required, New TransactionOptions With {.IsolationLevel = IsolationLevel.ReadUncommitted})
            Return qry.AsQueryable
        End Using
    End Function
End Module
