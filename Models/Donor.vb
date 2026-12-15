Namespace Models
    Public Class Donor
        Public Property DonorID As Integer
        Public Property FullName As String = ""
        Public Property BloodGroup As String = ""
        Public Property Phone As String = ""
        Public Property Email As String = ""
        Public Property DateOfBirth As Date?
        Public Property LastDonationDate As Date?
        Public Property IsActive As Boolean = True
    End Class
End Namespace
