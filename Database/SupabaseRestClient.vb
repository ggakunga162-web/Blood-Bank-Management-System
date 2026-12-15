Imports System.Net.Http
Imports System.Net.Http.Headers
Imports System.Text
Imports System.Text.Json

Namespace Database
    Public Class SupabaseRestClient
        Implements IDisposable

        Private ReadOnly _http As HttpClient
        Private ReadOnly _settings As SupabaseSettings
        Private _accessToken As String

        Public Sub New(settings As SupabaseSettings)
            _settings = settings
            _http = New HttpClient()
            _http.DefaultRequestHeaders.Add("apikey", settings.AnonKey)
            _http.DefaultRequestHeaders.Accept.Add(New MediaTypeWithQualityHeaderValue("application/json"))
            _accessToken = settings.AnonKey
        End Sub

        Public Sub SetAccessToken(token As String)
            _accessToken = token
        End Sub

        Private Function Request(method As HttpMethod, path As String, Optional body As Object = Nothing, Optional prefer As String = Nothing) As HttpRequestMessage
            Dim req As New HttpRequestMessage(method, _settings.ProjectUrl & path)
            req.Headers.Authorization = New AuthenticationHeaderValue("Bearer", _accessToken)
            If Not String.IsNullOrWhiteSpace(prefer) Then req.Headers.TryAddWithoutValidation("Prefer", prefer)
            If body IsNot Nothing Then
                req.Content = New StringContent(JsonSerializer.Serialize(body), Encoding.UTF8, "application/json")
            End If
            Return req
        End Function

        Public Async Function SendAsync(method As HttpMethod, path As String, Optional body As Object = Nothing, Optional prefer As String = Nothing) As Task(Of String)
            Using req = Request(method, path, body, prefer)
                Using response = Await _http.SendAsync(req)
                    Dim content = Await response.Content.ReadAsStringAsync()
                    If Not response.IsSuccessStatusCode Then
                        Throw New HttpRequestException($"Supabase request failed ({CInt(response.StatusCode)}): {content}")
                    End If
                    Return content
                End Using
            End Using
        End Function

        Public Async Function GetRowsAsync(table As String, query As String) As Task(Of String)
            Return Await SendAsync(HttpMethod.Get, $"/rest/v1/{table}?{query}")
        End Function

        Public Async Function InsertAsync(table As String, values As Object) As Task(Of String)
            Return Await SendAsync(HttpMethod.Post, $"/rest/v1/{table}", values, "return=representation")
        End Function

        Public Async Function UpdateAsync(table As String, query As String, values As Object) As Task(Of String)
            Return Await SendAsync(HttpMethod.Patch, $"/rest/v1/{table}?{query}", values, "return=representation")
        End Function

        Public Async Function DeleteAsync(table As String, query As String) As Task(Of String)
            Return Await SendAsync(HttpMethod.Delete, $"/rest/v1/{table}?{query}")
        End Function

        Public Sub Dispose() Implements IDisposable.Dispose
            _http.Dispose()
        End Sub
    End Class
End Namespace
