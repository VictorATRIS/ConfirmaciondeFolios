Public Class aaids_monitor_elimina_anormalidades
    Dim ds As DataSet
    Public Sub ConsultaInfo()
        Try
            sql = "select Folio, Area, Linea, Clasificacion, Fecha_hallazgo from OTHERS_ABNORMALITIES_RECORD where Folio = '" & var_folio_abnormal & "'"
            ds = Consulta_Datos(sql, conexionERP)
            If ds.Tables(0).Rows.Count > 0 Then
                gc_consulta.DataSource = ds.Tables(0)
                gv_consulta.BestFitColumns()
            End If
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btn_carga_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_carga.Click
        Try
            If gv_consulta.RowCount > 0 Then
                Dim rowslct = gv_consulta.FocusedRowHandle()
                If rowslct >= 0 Then
                    var_folio_abnormal = gv_consulta.GetRowCellValue(rowslct, "Folio").ToString.Trim
                    sql = "INSERT INTO OTHERS_ABNORMALITIES_DELETE_LOG VALUES('" & var_folio_abnormal & "','" & LabelControl1.Text.Trim & "', GETDATE())"
                    Executa_Query(sql, conexionERP)
                    sql = "DELETE FROM OTHERS_ABNORMALITIES_RECORD WHERE Folio = '" & var_folio_abnormal & "'"
                    Executa_Query(sql, conexionERP)
                    DevExpress.XtraEditors.XtraMessageBox.Show("Folio eliminado correcramente", "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    var_flag_elimina = True
                    Me.Close()
                End If
            End If

        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub aaids_monitos_elimina_anormalidades_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Try
            ConsultaInfo()
            LabelControl1.Text = var_adm_usr_abnormal
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

End Class