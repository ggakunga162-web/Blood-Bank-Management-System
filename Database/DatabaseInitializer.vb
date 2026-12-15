Namespace Database
    ' Supabase schema is deployed in the Supabase SQL Editor, not created as a local database.
    Public NotInheritable Class DatabaseInitializer
        Private Sub New()
        End Sub
        Public Shared Function GetSetupInstruction() As String
            Return "Open Supabase Dashboard > SQL Editor and run Database/schema.sql."
        End Function
    End Class
End Namespace
