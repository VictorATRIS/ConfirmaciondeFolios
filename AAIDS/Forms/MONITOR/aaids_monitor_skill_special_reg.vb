Public Class aaids_monitor_skill_special_reg 
    Public _Practica, _Operador, _Estacion, _Fecha, _Noreloj, _defecto, _frecuencia As String
    Dim sql As String

    Public Function ValidaSiYaRealizo(ByVal NoReloj As String, ByVal Practica As String) As Boolean
        Try
            If _frecuencia = "Mensual" Then
                sql = "Select * from ERP_AAIDS_SKILL_PRACTICES_dtl where practica = '" & Practica.Trim & "' and no_empleado = '" & NoReloj & _
                "' and datepart(month, fecha) = datepart(month,'" & _Fecha & "')"
            Else
                sql = "Select * from ERP_AAIDS_SKILL_PRACTICES_dtl where practica = '" & Practica.Trim & "' and no_empleado = '" & NoReloj & _
                "' and convert(varchar(10), fecha,101) = '" & _Fecha & "'"
            End If
            Return Existe_Dato(sql, conexionERP)
        Catch ex As Exception
            Throw New Exception(ex.Message)
        End Try
    End Function


    Private Sub rg_moti_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles rg_moti.SelectedIndexChanged
        te_otro.Text = ""
        If rg_moti.SelectedIndex = 3 Then
            te_otro.Enabled = True
        Else
            te_otro.Enabled = False
        End If
    End Sub

    Private Sub aaids_monitor_skill_special_reg_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Try
            lbl_esta.Text = _Estacion
            lbl_oper.Text = _Operador
            lbl_prac.Text = _Practica
            lbl_fech.Text = _Fecha
            rg_moti.SelectedIndex = 0
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btn_consulta_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_consulta.Click
        Dim tipoReg As String
        Try

            If Not ValidaSiYaRealizo(_Noreloj, _Practica) Then

                If rg_moti.SelectedIndex = 3 Then
                    tipoReg = "Ot-" & te_otro.Text
                Else
                    tipoReg = rg_moti.EditValue
                End If

                sql = "select * from erp_aaids_operators where operator_no ='" & _Noreloj & "'"
                If Existe_Dato(sql, conexionERP) Then
                    sql = "INSERT INTO ERP_AAIDS_SKILL_PRACTICES_DTL VALUES (  '" & _Practica & "','" & _defecto & "','" & _Noreloj & "', GETDATE(),'" & tipoReg & "') "
                    Executa_Query(sql, conexionERP)
                    Close()
                Else
                    DevExpress.XtraEditors.XtraMessageBox.Show("Empleado no registrado en el AAIDS", "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
                End If
            Else
                DevExpress.XtraEditors.XtraMessageBox.Show("Ya se habia registrado empleado", "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End If
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub
End Class