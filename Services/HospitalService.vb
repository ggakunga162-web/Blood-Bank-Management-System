Imports BloodBankManagementSystem.Database
Imports BloodBankManagementSystem.Models

Namespace Services
    Public Class HospitalService
        Private ReadOnly _db As SupabaseRestClient
        Public Sub New(db As SupabaseRestClient)
            _db = db
        End Sub
        Public Async Function GetAllAsync() As Task(Of String)
            Return Await _db.GetRowsAsync("hospitals", "select=*&order=hospital_name.asc")
        End Function
        Public Async Function AddAsync(hospital As Hospital) As Task(Of String)
            If String.IsNullOrWhiteSpace(hospital.HospitalName) Then Throw New ArgumentException("Hospital name is required.")
            Return Await _db.InsertAsync("hospitals", New With {
                .hospital_name = hospital.HospitalName, .address = hospital.Address,
                .phone = hospital.Phone, .email = hospital.Email, .is_active = hospital.IsActive
            })
        End Function
    End Class
End Namespace
