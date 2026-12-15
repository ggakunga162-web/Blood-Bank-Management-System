Imports BloodBankManagementSystem.Models

Namespace Utilities
    Public NotInheritable Class FEFOAllocator
        Private Sub New()
        End Sub

        Public Shared Function SelectUnits(units As IEnumerable(Of BloodUnit), bloodGroup As String, component As String, requestedQuantity As Integer, Optional today As Date? = Nothing) As List(Of BloodUnit)
            If requestedQuantity <= 0 Then Throw New ArgumentOutOfRangeException(NameOf(requestedQuantity))
            Dim onDate = If(today.HasValue, today.Value.Date, Date.Today)
            Dim eligible = units.Where(Function(u) u.Status.Equals("Available", StringComparison.OrdinalIgnoreCase) AndAlso
                u.BloodGroup.Equals(bloodGroup, StringComparison.OrdinalIgnoreCase) AndAlso
                u.Component.Equals(component, StringComparison.OrdinalIgnoreCase) AndAlso
                u.ExpiryDate.Date >= onDate).
                OrderBy(Function(u) u.ExpiryDate.Date).
                ThenBy(Function(u) u.CollectionDate.Date).
                Take(requestedQuantity).ToList()
            If eligible.Count < requestedQuantity Then Return New List(Of BloodUnit)()
            Return eligible
        End Function
    End Class
End Namespace
