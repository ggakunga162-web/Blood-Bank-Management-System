Namespace Events
    Public Class DomainEvent
        Public Sub New(eventName As String, payload As Object)
            Me.EventName = eventName
            Me.Payload = payload
            Me.OccurredAt = DateTimeOffset.UtcNow
        End Sub
        Public ReadOnly Property EventName As String
        Public ReadOnly Property Payload As Object
        Public ReadOnly Property OccurredAt As DateTimeOffset
    End Class
End Namespace
