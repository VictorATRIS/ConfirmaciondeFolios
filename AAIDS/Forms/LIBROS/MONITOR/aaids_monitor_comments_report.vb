Public Class aaids_monitor_comments_report
    Dim ds As DataSet
    Private Sub btn_cons_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_cons.Click
        Try
            'If
            sql = "SP_AAIDS_MONITOR_COMMENTS '" & de1.Text & "', '" & de2.Text & "'"
            ds = Consulta_Datos(sql, conexionERP)
            If ds.Tables(0).Rows.Count > 0 Then
                gc_consulta.DataSource = ds.Tables(0)
                gv_consulta.BestFitColumns()
            End If
            'End If
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "CAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub aaids_monitor_comments_report_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        de1.Text = Today().AddDays(-1)
        de2.Text = Today()
    End Sub

    Private Sub btn_excel_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_excel.Click
        Dim XLSnm As String
        Try
            If gv_consulta.RowCount > 0 Then
                XLSnm = My.Computer.FileSystem.SpecialDirectories.Desktop & "\Rpt_AAIDS_Comments.xls"
                gc_consulta.ExportToXls(XLSnm)
                Process.Start(XLSnm)
            End If
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub
End Class