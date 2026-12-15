Imports BloodBankManagementSystem.Database
Imports BloodBankManagementSystem.Events
Imports BloodBankManagementSystem.Models

Namespace Services
    Public Class RequestService
        Private ReadOnly _db As SupabaseRestClient
        Public Sub New(db As SupabaseRestClient)
            _db = db
        End Sub
        Public Async Function GetAllAsync() As Task(Of String)
            Return Await _db.GetRowsAsync("blood_requests", "select=*&order=request_date.desc")
        End Function
        Public Async Function SubmitAsync(request As BloodRequest) As Task(Of String)
            If request.UnitsRequested <= 0 Then Throw New ArgumentException("Requested units must be greater than zero.")
            Dim result = Await _db.InsertAsync("blood_requests", New With {
                .hospital_id = request.HospitalID, .blood_group = request.BloodGroup,
                .component = request.Component, .units_requested = request.UnitsRequested,
                .request_date = DateTimeOffset.UtcNow, .status = "Pending", .notes = request.Notes
            })
            EventBus.Publish(New DomainEvent(EventNames.RequestSubmitted, result))
            Return result
        End Function
    End Class
End Namespace
