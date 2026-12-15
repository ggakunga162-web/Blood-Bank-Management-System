Imports System.Drawing
Imports System.Windows.Forms
Imports BloodBankManagementSystem.Database
Imports BloodBankManagementSystem.Services

Namespace Forms
    Public Class LoginForm
        Inherits Form
        Private ReadOnly txtEmail As New TextBox()
        Private ReadOnly txtPassword As New TextBox()
        Private ReadOnly btnLogin As New Button()
        Private ReadOnly lblStatus As New Label()

        Public Sub New()
            Text = "Blood Bank Management System - Sign in"
            Width = 460 : Height = 300 : StartPosition = FormStartPosition.CenterScreen
            BuildUi()
        End Sub

        Private Sub BuildUi()
            Dim layout As New TableLayoutPanel With {.Dock = DockStyle.Fill, .Padding = New Padding(24), .ColumnCount = 2, .RowCount = 4}
            layout.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 32))
            layout.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 68))
            layout.Controls.Add(New Label With {.Text = "Supabase email", .AutoSize = True}, 0, 0)
            txtEmail.Dock = DockStyle.Top
            layout.Controls.Add(txtEmail, 1, 0)
            layout.Controls.Add(New Label With {.Text = "Password", .AutoSize = True}, 0, 1)
            txtPassword.Dock = DockStyle.Top : txtPassword.UseSystemPasswordChar = True
            layout.Controls.Add(txtPassword, 1, 1)
            btnLogin.Text = "Sign in" : btnLogin.Width = 120
            AddHandler btnLogin.Click, AddressOf LoginClicked
            layout.Controls.Add(btnLogin, 1, 2)
            lblStatus.AutoSize = True : lblStatus.ForeColor = Color.Firebrick
            layout.Controls.Add(lblStatus, 0, 3) : layout.SetColumnSpan(lblStatus, 2)
            Controls.Add(layout)
        End Sub

        Private Async Sub LoginClicked(sender As Object, e As EventArgs)
            btnLogin.Enabled = False : lblStatus.Text = "Connecting..."
            Try
                Dim settings = DatabaseConnection.LoadSettings()
                Dim auth = New SupabaseAuthService(settings)
                Dim session = Await auth.SignInAsync(txtEmail.Text.Trim(), txtPassword.Text)
                Dim db = New SupabaseRestClient(settings)
                db.SetAccessToken(session.AccessToken)
                Hide()
                Using dashboard As New DashboardForm(db, session.Email)
                    dashboard.ShowDialog()
                End Using
                Close()
            Catch ex As Exception
                lblStatus.Text = ex.Message
            Finally
                btnLogin.Enabled = True
            End Try
        End Sub
    End Class
End Namespace
