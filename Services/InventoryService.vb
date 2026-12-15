Imports BloodBankManagementSystem.Database
Imports BloodBankManagementSystem.Utilities

Namespace Services
    Public Class InventoryService
        Private ReadOnly _db As SupabaseRestClient
        Public Sub New(db As SupabaseRestClient)
            _db = db
        End Sub
        Public Async Function GetUnitsAsync() As Task(Of String)
            Return Await _db.GetRowsAsync("blood_units", "select=*&order=expiry_date.asc")
        End Function
        Public Async Function GetExpiryReportAsync() As Task(Of String)
            Return Await _db.GetRowsAsync("blood_units", "select=*&status=neq.Issued&order=expiry_date.asc")
        End Function
        Public Shared Function ClassifyExpiry(expiryDate As Date) As String
            Return ExpiryClassifier.GetStatus(expiryDate)
        End Function
    End Class
End Namespace
