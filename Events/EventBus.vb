Namespace Events
    Public NotInheritable Class EventBus
        Private Shared ReadOnly _handlers As New Dictionary(Of String, List(Of Action(Of DomainEvent)))(StringComparer.OrdinalIgnoreCase)
        Private Shared ReadOnly _lock As New Object()
        Private Sub New()
        End Sub

        Public Shared Sub Subscribe(eventName As String, handler As Action(Of DomainEvent))
            SyncLock _lock
                If Not _handlers.ContainsKey(eventName) Then _handlers(eventName) = New List(Of Action(Of DomainEvent))()
                _handlers(eventName).Add(handler)
            End SyncLock
        End Sub

        Public Shared Sub Publish(evt As DomainEvent)
            Dim subscribers As Action(Of DomainEvent)() = {}
            SyncLock _lock
                If _handlers.ContainsKey(evt.EventName) Then subscribers = _handlers(evt.EventName).ToArray()
            End SyncLock
            For Each handler In subscribers
                handler.Invoke(evt)
            Next
        End Sub
    End Class
End Namespace
