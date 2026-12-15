Imports BloodBankManagementSystem.Database
Imports BloodBankManagementSystem.Events
Imports BloodBankManagementSystem.Models

Namespace Services
    Public Class DonorService
        Private ReadOnly _db As SupabaseRestClient
        Public Sub New(db As SupabaseRestClient)
            _db = db
        End Sub
        Public Async Function GetAllAsync() As Task(Of String)
            Return Await _db.GetRowsAsync("donors", "select=*&order=full_name.asc")
        End Function
        Public Async Function AddAsync(donor As Donor) As Task(Of String)
            If String.IsNullOrWhiteSpace(donor.FullName) Then Throw New ArgumentException("Donor name is required.")
            If Not {"A+", "A-", "B+", "B-", "AB+", "AB-", "O+", "O-"}.Contains(donor.BloodGroup) Then Throw New ArgumentException("Select a valid blood group.")
            Dim result = Await _db.InsertAsync("donors", New With {
                .full_name = donor.FullName, .blood_group = donor.BloodGroup,
                .phone = donor.Phone, .email = donor.Email,
                .date_of_birth = donor.DateOfBirth, .last_donation_date = donor.LastDonationDate,
                .is_active = donor.IsActive
            })
            EventBus.Publish(New DomainEvent(EventNames.DonorRegistered, donor))
            Return result
        End Function
    End Class
End Namespace
