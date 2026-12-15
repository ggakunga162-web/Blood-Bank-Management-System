Imports System
Imports System.Windows.Forms

Friend Module Program
    <STAThread>
    Public Sub Main()
        Application.EnableVisualStyles()
        Application.SetCompatibleTextRenderingDefault(False)
        Application.Run(New BloodBankManagementSystem.Forms.LoginForm())
    End Sub
End Module
