Public Class aaids_monitor_issues_login

    ' TODO: Insert code to perform custom authentication using the provided username and password 
    ' (See http://go.microsoft.com/fwlink/?LinkId=35339).  
    ' The custom principal can then be attached to the current thread's principal as follows: 
    '     My.User.CurrentPrincipal = CustomPrincipal
    ' where CustomPrincipal is the IPrincipal implementation used to perform authentication. 
    ' Subsequently, My.User will return identity information encapsulated in the CustomPrincipal object
    ' such as the username, display name, etc.

    Private Sub OK_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles OK.Click
        Dim forma As New aaids_monitor_issues
        Try
            sql = "select * from erp_aaids_issues_users where user_id = '" & UsernameTextBox.Text & "' and user_pswd = '" & PasswordTextBox.Text & "'"
            If Existe_Dato(sql, conexionERP) Then
                _var_monitor_issues_login = True
                Close()
            Else
                DevExpress.XtraEditors.XtraMessageBox.Show("Usuario o contraseña incorrectos", "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
                UsernameTextBox.Text = ""
                PasswordTextBox.Text = ""
                UsernameTextBox.Focus()
            End If
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub Cancel_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Cancel.Click
        Dim forma As New aaids_monitor_issues
        _var_monitor_issues_login = False
        Me.Close()
    End Sub
End Class
