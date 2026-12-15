Namespace Utilities
    Public NotInheritable Class ExpiryClassifier
        Private Sub New()
        End Sub
        Public Shared Function GetStatus(expiryDate As Date, Optional today As Date? = Nothing, Optional alertDays As Integer = 7) As String
            Dim d = If(today.HasValue, today.Value.Date, Date.Today)
            If expiryDate.Date < d Then Return "Expired"
            If expiryDate.Date <= d.AddDays(alertDays) Then Return "Expiring Soon"
            Return "Within Date"
        End Function
    End Class
End Namespace
