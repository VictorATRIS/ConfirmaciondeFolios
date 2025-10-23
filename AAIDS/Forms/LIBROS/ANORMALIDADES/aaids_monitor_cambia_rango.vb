Public Class aaids_monitor_cambia_rango 

    Private Sub aaids_monitor_cambia_rango_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Try
            lbl_usuario.Text = var_adm_usr_abnormal

            lbl_folio.Text = var_folio_abnormal
            lbl_area.Text = var_area_abnormal
            lbl_anormalidad.Text = _var_anormal_descr
            lbl_rangoA.Text = _var_anormal_rango

        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)

        End Try
    End Sub

    Private Sub btn_carga_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_carga.Click
        Try
            If cb_clasificacion.Text.Trim <> "" And cb_clasificacion.Text <> lbl_rangoA.Text.Trim Then
                sql = "update OTHERS_ABNORMALITIES_RECORD set clasificacion = '" & cb_clasificacion.Text.Trim & "' where folio = '" & lbl_folio.Text.Trim & "' "
                Executa_Query(sql, conexionERP)
                DevExpress.XtraEditors.XtraMessageBox.Show("Rango actualizado", "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Information)

                lbl_usuario.Text = ""

                lbl_folio.Text = ""
                lbl_area.Text = ""
                lbl_anormalidad.Text = ""
                lbl_rangoA.Text = ""

                Close()
            End If


        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)

        End Try
    End Sub
End Class