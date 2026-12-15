Imports BloodBankManagementSystem.Database
Imports BloodBankManagementSystem.Events
Imports BloodBankManagementSystem.Models
Imports BloodBankManagementSystem.Utilities

Namespace Services
    Public Class DonationService
        Private ReadOnly _db As SupabaseRestClient
        Public Sub New(db As SupabaseRestClient)
            _db = db
        End Sub

        Public Async Function RecordDonationAsync(donation As Donation, lastDonationDate As Date?) As Task
            If Not EligibilityChecker.IsEligible(lastDonationDate, donation.DonationDate) Then
                Throw New InvalidOperationException("Donor is not eligible: at least 56 days must have passed since the previous donation.")
            End If
            If donation.QuantityUnits <= 0 Then Throw New ArgumentException("Quantity must be greater than zero.")
            Dim inserted = Await _db.InsertAsync("donations", New With {
                .donor_id = donation.DonorID, .donation_date = donation.DonationDate.Date,
                .blood_group = donation.BloodGroup, .component = donation.Component,
                .quantity_units = donation.QuantityUnits, .notes = donation.Notes
            })
            EventBus.Publish(New DomainEvent(EventNames.DonationRecorded, inserted))
        End Function
    End Class
End Namespace
