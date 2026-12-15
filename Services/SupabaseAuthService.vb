Imports System.Net.Http
Imports System.Text
Imports System.Text.Json
Imports BloodBankManagementSystem.Database

Namespace Services
    Public Class AuthSession
        Public Property AccessToken As String = ""
        Public Property UserId As String = ""
        Public Property Email As String = ""
    End Class

    Public Class SupabaseAuthService
        Private ReadOnly _settings As SupabaseSettings
        Public Sub New(settings As SupabaseSettings)
            _settings = settings
        End Sub

        Public Async Function SignInAsync(email As String, password As String) As Task(Of AuthSession)
            Using client As New HttpClient()
                client.DefaultRequestHeaders.Add("apikey", _settings.AnonKey)
                Dim payload = JsonSerializer.Serialize(New With {.email = email, .password = password})
                Using body As New StringContent(payload, Encoding.UTF8, "application/json")
                    Dim url = _settings.ProjectUrl & "/auth/v1/token?grant_type=password"
                    Using response = Await client.PostAsync(url, body)
                        Dim content = Await response.Content.ReadAsStringAsync()
                        If Not response.IsSuccessStatusCode Then Throw New InvalidOperationException("Sign-in failed. Check the email, password, Supabase Auth settings and API key. " & content)
                        Using doc = JsonDocument.Parse(content)
                            Dim user = doc.RootElement.GetProperty("user")
                            Dim emailElement As JsonElement
                            Dim returnedEmail = email
                            If user.TryGetProperty("email", emailElement) Then returnedEmail = emailElement.GetString()
                            Return New AuthSession With {
                                .AccessToken = doc.RootElement.GetProperty("access_token").GetString(),
                                .UserId = user.GetProperty("id").GetString(),
                                .Email = returnedEmail
                            }
                        End Using
                    End Using
                End Using
            End Using
        End Function
    End Class
End Namespace
