Imports System.Text.Json
Imports System.Data
Imports System.Windows.Forms
Imports BloodBankManagementSystem.Database

Namespace Forms
    Public Class DataViewerForm
        Inherits Form
        Private ReadOnly _db As SupabaseRestClient
        Private ReadOnly _table As String
        Private ReadOnly _query As String
        Private ReadOnly grid As New DataGridView()
        Private ReadOnly status As New Label()

        Public Sub New(db As SupabaseRestClient, table As String, query As String)
            _db = db : _table = table : _query = query
            Text = "View " & table : Width = 900 : Height = 560
            grid.Dock = DockStyle.Fill : grid.ReadOnly = True : grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            Dim panel As New Panel With {.Dock = DockStyle.Top, .Height = 42}
            Dim refresh As New Button With {.Text = "Refresh", .Left = 8, .Top = 6}
            AddHandler refresh.Click, AddressOf RefreshClicked
            panel.Controls.Add(refresh)
            status.Dock = DockStyle.Bottom : status.Height = 26
            Controls.Add(grid) : Controls.Add(status) : Controls.Add(panel)
            AddHandler Shown, AddressOf RefreshOnShown
        End Sub

        Private Async Sub RefreshOnShown(sender As Object, e As EventArgs)
            Await LoadRows()
        End Sub
        Private Async Sub RefreshClicked(sender As Object, e As EventArgs)
            Await LoadRows()
        End Sub
        Private Async Function LoadRows() As Task
            Try
                status.Text = "Loading..."
                Dim json = Await _db.GetRowsAsync(_table, _query)
                Dim rows As New DataTable()
                Using doc = JsonDocument.Parse(json)
                    If doc.RootElement.ValueKind = JsonValueKind.Array AndAlso doc.RootElement.GetArrayLength() > 0 Then
                        For Each prop In doc.RootElement(0).EnumerateObject()
                            rows.Columns.Add(prop.Name)
                        Next
                        For Each item In doc.RootElement.EnumerateArray()
                            Dim values As New List(Of Object)
                            For Each col As DataColumn In rows.Columns
                                Dim v = item.GetProperty(col.ColumnName)
                                values.Add(If(v.ValueKind = JsonValueKind.Null, Nothing, v.ToString()))
                            Next
                            rows.Rows.Add(values.ToArray())
                        Next
                    End If
                End Using
                grid.DataSource = rows
                status.Text = rows.Rows.Count & " record(s)"
            Catch ex As Exception
                status.Text = ex.Message
            End Try
        End Function
    End Class
End Namespace
