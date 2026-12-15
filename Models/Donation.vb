Namespace Models
    Public Class Donation
        Public Property DonationID As Integer
        Public Property DonorID As Integer
        Public Property DonationDate As Date
        Public Property BloodGroup As String = ""
        Public Property Component As String = "Whole Blood"
        Public Property QuantityUnits As Integer = 1
        Public Property Notes As String = ""
    End Class
End Namespace
