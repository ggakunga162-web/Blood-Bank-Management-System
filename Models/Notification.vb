Namespace Models
    Public Class Notification
        Public Property NotificationID As Integer
        Public Property NotificationType As String = ""
        Public Property Message As String = ""
        Public Property IsRead As Boolean
        Public Property CreatedAt As DateTimeOffset
    End Class
End Namespace
