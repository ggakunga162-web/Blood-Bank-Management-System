Imports System.IO
Imports System.Text.Json

Namespace Database
    Public NotInheritable Class DatabaseConnection
        Private Sub New()
        End Sub

        Public Shared Function LoadSettings() As SupabaseSettings
            Dim settingsFilePath = System.IO.Path.Combine(AppContext.BaseDirectory, "appsettings.json")
            If Not File.Exists(settingsFilePath) Then
                settingsFilePath = System.IO.Path.Combine(AppContext.BaseDirectory, "appsettings.example.json")
            End If
            If Not File.Exists(settingsFilePath) Then Throw New FileNotFoundException("Supabase settings file was not found.")
            Dim json = File.ReadAllText(settingsFilePath)
            Dim root = JsonDocument.Parse(json).RootElement
            Dim section = root.GetProperty("Supabase")
            Dim url = section.GetProperty("ProjectUrl").GetString()
            Dim key = section.GetProperty("AnonKey").GetString()
            If String.IsNullOrWhiteSpace(url) OrElse String.IsNullOrWhiteSpace(key) OrElse key.Contains("PASTE_") Then
                Throw New InvalidOperationException("Supabase is not linked yet. Copy appsettings.example.json to appsettings.json and enter your project URL and anon/publishable key.")
            End If
            Return New SupabaseSettings(url.TrimEnd("/"c), key)
        End Function
    End Class

    Public Class SupabaseSettings
        Public Sub New(projectUrl As String, anonKey As String)
            Me.ProjectUrl = projectUrl
            Me.AnonKey = anonKey
        End Sub
        Public ReadOnly Property ProjectUrl As String
        Public ReadOnly Property AnonKey As String
    End Class
End Namespace
