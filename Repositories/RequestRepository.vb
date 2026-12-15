Imports BloodBankManagementSystem.Services
Imports BloodBankManagementSystem.Models

Namespace Repositories
    Public Class RequestRepository
        Private ReadOnly _service As RequestService
        Public Sub New(service As RequestService)
            _service = service
        End Sub
        Public Function GetAllAsync() As Task(Of String)
            Return _service.GetAllAsync()
        End Function
        Public Function SubmitAsync(request As BloodRequest) As Task(Of String)
            Return _service.SubmitAsync(request)
        End Function
    End Class
End Namespace
