Imports BloodBankManagementSystem.Database
Imports BloodBankManagementSystem.Events

Namespace Services
    Public Class NotificationService
        Private ReadOnly _db As SupabaseRestClient
        Public Sub New(db As SupabaseRestClient)
            _db = db
        End Sub
        Public Async Function CreateAsync(notificationType As String, message As String) As Task
            Await _db.InsertAsync("notifications", New With {
                .notification_type = notificationType, .message = message, .is_read = False
            })
            EventBus.Publish(New DomainEvent(EventNames.NotificationCreated, message))
        End Function
        Public Async Function GetAllAsync() As Task(Of String)
            Return Await _db.GetRowsAsync("notifications", "select=*&order=created_at.desc")
        End Function
    End Class
End Namespace
