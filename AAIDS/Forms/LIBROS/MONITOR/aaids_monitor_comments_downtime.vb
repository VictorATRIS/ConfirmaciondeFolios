Public Class aaids_monitor_comments_downtime
    Dim fechaActualiza As String

    Private Sub btn_guardar_MouseEnter(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_actualizar.MouseEnter
        btn_actualizar.BackColor = Color.SteelBlue
        btn_actualizar.ForeColor = Color.White
    End Sub

    Private Sub btn_guardar_MouseLeave(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_actualizar.MouseLeave
        btn_actualizar.BackColor = Color.White
        btn_actualizar.ForeColor = Color.Black
    End Sub

    Private Sub btn_actualizar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_actualizar.Click
        If me_contramedida.Text = "" Then
            MessageBox.Show("Por favor ingresa una contramedida.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            me_contramedida.Focus()
            Return
        End If

        If txt_responsable.Text = "" Then
            MessageBox.Show("Por favor ingresa un departamento responsable.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txt_responsable.Focus()
            Return
        End If

        If cb_estatus.Text = "" Then
            MessageBox.Show("Por favor selecciona un estatus.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            cb_estatus.Focus()
            Return
        End If

        If cb_efectividad.Text = "" Then
            MessageBox.Show("Por favor selecciona si tiene o no efectividad.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            cb_efectividad.Focus()
            Return
        End If

        If txt_verificador.Text = "" Then
            MessageBox.Show("Por favor ingresa un verificador.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txt_verificador.Focus()
            Return
        End If

        If txt_nombre.Text = "" Then
            MessageBox.Show("Por favor ingresa un verificador.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txt_nombre.Focus()
            Return
        End If

        Dim efectividad As Integer
        If cb_efectividad.Text = "SI" Then
            efectividad = 1
        Else
            efectividad = 0
        End If

        sql = "update erp_aaids_downtime_analisis_ng set Contramedida = '" & me_contramedida.Text.Trim & "',Responsable = '" & txt_responsable.Text.Trim & "',Estatus = '" & cb_estatus.Text.Replace("%", "") & "',Efectividad = '" & efectividad & "',Usuario_actualiza = '" & txt_nombre.Text.Trim & "',Fecha_actualiza = getdate() where Fecha_actualiza = '" & fechaActualiza & "'"
        Executa_Query(sql, conexionERP)

    End Sub

    Private Sub txt_verificador_KeyPress(ByVal sender As System.Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txt_verificador.KeyPress
        Try
            If Asc(e.KeyChar) = 13 Then
                e.Handled = True

                sql = "SELECT PRETTYNAME FROM erp_aaids_colabora where cb_codigo = '" & txt_verificador.Text.Trim & "'"

                If Existe_Dato(sql, conexionERP) Then
                    Dim nombre As String = Consulta_Dato(sql, conexionERP)
                    txt_nombre.Text = nombre
                Else
                    MessageBox.Show("El colaborador ingresado no existe.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    txt_nombre.Text = ""
                    txt_verificador.Text = ""
                    txt_verificador.Focus()
                End If

            End If
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub
    Public Sub fecha_Actualiza(ByVal fecha As String)
        fechaActualiza = fecha
    End Sub
End Class