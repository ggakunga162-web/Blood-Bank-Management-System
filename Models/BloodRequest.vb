Namespace Models
    Public Class BloodRequest
        Public Property RequestID As Integer
        Public Property HospitalID As Integer
        Public Property BloodGroup As String = ""
        Public Property Component As String = "Whole Blood"
        Public Property UnitsRequested As Integer
        Public Property RequestDate As DateTimeOffset
        Public Property Status As String = "Pending"
        Public Property Notes As String = ""
    End Class
End Namespace
