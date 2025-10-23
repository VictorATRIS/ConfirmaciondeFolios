Public Class frm_tabla_resultados 

    Private Sub LabelControl2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles LabelControl2.Click
        Try
            Me.Close()
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try

    End Sub

    Private Sub TMMesAnteriorToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TMMesAnteriorToolStripMenuItem.Click
        Try
            If gv_datos.RowCount > 0 Then
                Dim frm As New frm_operator_details
                var_operator_num = gv_datos.GetRowCellValue(gv_datos.FocusedRowHandle, "Operator_no")
                var_operator_line = gv_datos.GetRowCellValue(gv_datos.FocusedRowHandle, "Line_c")
                frm.ShowDialog()
            End If
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub frm_tabla_resultados_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Try
            If var_tipo_entrd = "Abnormal" Then
                ContextMenuStrip1.Enabled = False
            End If
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub
End Class