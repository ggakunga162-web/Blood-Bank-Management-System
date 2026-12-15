Imports System.Drawing
Imports System.Windows.Forms
Imports BloodBankManagementSystem.Database
Imports BloodBankManagementSystem.Services

Namespace Forms
    Public Class DashboardForm
        Inherits Form
        Private ReadOnly _db As SupabaseRestClient
        Private ReadOnly _email As String
        Public Sub New(db As SupabaseRestClient, email As String)
            _db = db : _email = email
            Text = "Blood Bank Management System"
            Width = 900 : Height = 620 : StartPosition = FormStartPosition.CenterScreen
            BuildUi()
        End Sub

        Private Sub BuildUi()
            Dim root As New FlowLayoutPanel With {.Dock = DockStyle.Fill, .Padding = New Padding(24), .AutoScroll = True}
            root.Controls.Add(New Label With {.Text = "Blood Bank Management System", .Font = New Font("Segoe UI", 20, FontStyle.Bold), .AutoSize = True, .Width = 800})
            root.Controls.Add(New Label With {.Text = "Signed in: " & _email, .AutoSize = True, .Width = 800})
            AddModuleButton(root, "Donor Management", AddressOf ShowDonors)
            AddModuleButton(root, "Hospital Management", AddressOf ShowHospitals)
            AddModuleButton(root, "Blood Inventory / Expiry", AddressOf ShowInventory)
            AddModuleButton(root, "Hospital Requests", AddressOf ShowRequests)
            AddModuleButton(root, "Supabase connection settings", AddressOf ShowConnectionHelp)
            Controls.Add(root)
        End Sub

        Private Sub AddModuleButton(parent As FlowLayoutPanel, caption As String, handler As EventHandler)
            Dim b As New Button With {.Text = caption, .Width = 240, .Height = 54, .Margin = New Padding(8)}
            AddHandler b.Click, handler
            parent.Controls.Add(b)
        End Sub

        Private Sub ShowDonors(sender As Object, e As EventArgs)
            Using f As New DataViewerForm(_db, "donors", "select=*&order=full_name.asc")
                f.ShowDialog(Me)
            End Using
        End Sub
        Private Sub ShowHospitals(sender As Object, e As EventArgs)
            Using f As New DataViewerForm(_db, "hospitals", "select=*&order=hospital_name.asc")
                f.ShowDialog(Me)
            End Using
        End Sub
        Private Sub ShowInventory(sender As Object, e As EventArgs)
            Using f As New DataViewerForm(_db, "blood_units", "select=*&order=expiry_date.asc")
                f.ShowDialog(Me)
            End Using
        End Sub
        Private Sub ShowRequests(sender As Object, e As EventArgs)
            Using f As New DataViewerForm(_db, "blood_requests", "select=*&order=request_date.desc")
                f.ShowDialog(Me)
            End Using
        End Sub
        Private Sub ShowConnectionHelp(sender As Object, e As EventArgs)
            MessageBox.Show("Edit appsettings.json beside the application executable. Copy appsettings.example.json and enter your Supabase Project URL and anon/publishable key.", "Supabase setup")
        End Sub
    End Class
End Namespace
