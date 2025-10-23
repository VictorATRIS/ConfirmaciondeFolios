Public Class aaids_monitor_layout 

    Private Sub aaids_monitor_layout_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Try
            AxAcroPDF1.LoadFile(Application.StartupPath & "\" & _var_monitor_line & ".pdf")
        Catch ex As Exception
            MessageBox.Show(ex.Message, "CAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub
End Class