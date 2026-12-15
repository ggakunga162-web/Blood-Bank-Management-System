Namespace Models
    Public Class BloodUnit
        Public Property UnitID As Integer
        Public Property DonationID As Integer?
        Public Property BloodGroup As String = ""
        Public Property Component As String = "Whole Blood"
        Public Property CollectionDate As Date
        Public Property ExpiryDate As Date
        Public Property Status As String = "Available"
    End Class
End Namespace
