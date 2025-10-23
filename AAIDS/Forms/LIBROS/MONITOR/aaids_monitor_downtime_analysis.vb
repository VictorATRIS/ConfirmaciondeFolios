Public Class aaids_monitor_downtime_analysis 
    Dim sql As String

    Private Sub ConsultaTiemposPendientes()
        Try
            sql = "SP_AAIDS_DOWNTIME_ANALYSIS_PEND '" & _var_monitor_line & "'"
        Catch ex As Exception
            Throw New Exception(ex.Message)
        End Try
    End Sub
    Private Sub aaids_monitor_downtime_analysis_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Try

        Catch ex As Exception

        End Try
    End Sub

End Class