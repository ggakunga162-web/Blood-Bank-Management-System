Imports BloodBankManagementSystem.Services
Imports BloodBankManagementSystem.Models

Namespace Repositories
    Public Class DonorRepository
        Private ReadOnly _service As DonorService
        Public Sub New(service As DonorService)
            _service = service
        End Sub
        Public Function GetAllAsync() As Task(Of String)
            Return _service.GetAllAsync()
        End Function
        Public Function AddAsync(donor As Donor) As Task(Of String)
            Return _service.AddAsync(donor)
        End Function
    End Class
End Namespace
