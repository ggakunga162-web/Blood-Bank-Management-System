Namespace Utilities
    Public NotInheritable Class EligibilityChecker
        Private Sub New()
        End Sub
        Public Shared Function IsEligible(lastDonationDate As Date?, Optional today As Date? = Nothing) As Boolean
            If Not lastDonationDate.HasValue Then Return True
            Dim referenceDate = If(today.HasValue, today.Value.Date, Date.Today)
            Return referenceDate >= lastDonationDate.Value.Date.AddDays(56)
        End Function
        Public Shared Function NextEligibleDate(lastDonationDate As Date) As Date
            Return lastDonationDate.Date.AddDays(56)
        End Function
    End Class
End Namespace
