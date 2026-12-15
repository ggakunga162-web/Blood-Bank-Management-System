Imports BloodBankManagementSystem.Database
Imports System.Net.Http

Namespace Services
    ' Allocation must run in a single PostgreSQL transaction to prevent double-issuing.
    ' The SQL function allocate_blood_request() performs the locked FEFO allocation.
    Public Class RequestAllocationService
        Private ReadOnly _db As SupabaseRestClient
        Public Sub New(db As SupabaseRestClient)
            _db = db
        End Sub
        Public Async Function AllocateAsync(requestId As Integer) As Task(Of String)
            Return Await _db.SendAsync(HttpMethod.Post, "/rest/v1/rpc/allocate_blood_request",
                                       New With {.p_request_id = requestId})
        End Function
    End Class
End Namespace
