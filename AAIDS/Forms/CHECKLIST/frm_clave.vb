Public Class frm_clave
    Dim fx_asistencia As fx_asistencia = New fx_asistencia
    Public _TipoReg As Int16

    Public _MQ, _Fecha, _Turno, _Punto, _Area, _Revision As String

    Private Sub frm_clave_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        te_text.Enabled = True
        dt_fecha.Value = Now
        dt_fecha.CustomFormat = "dd/MMM/yyyy HH:mm"
        lu_dpto.Visible = False
        TIMER1.ENABLED=TRUE
        Select Case _TipoReg
            Case 0 'descripcion
                lbl_tipo.Text = "Descripcion del problema"
                LabelControl1.Text = "Departamento:"
                fx_asistencia.CargaDptos(lu_dpto)
                te_text.Focus()
                lu_dpto.Visible = True
                dt_fecha.Visible = False


            Case 1 'contramedidas
                lbl_tipo.Text = "Contramedidas"
                PanelContramedida.Visible = True

                fx_asistencia.ConsultaContramedidasPto(_MQ, _Fecha, _Turno, _Punto, te_text.Text, dt_fecha.Text, _Area, _Revision)
                te_cc.Focus()
                te_cc.Focus()
            Case 2 'liberacion
                lbl_tipo.Text = "Contramedidas"
                fx_asistencia.ConsultaContramedidasPto(_MQ, _Fecha, _Turno, _Punto, te_text.Text, dt_fecha.Text, _Area, _Revision)
                te_text.Enabled = False
                dt_fecha.Enabled = False
                TextEdit1.Focus()
            Case 3 'cORREGIDO
                lbl_tipo.Text = "Contramedidas"
                fx_asistencia.ConsultaContramedidasPto(_MQ, _Fecha, _Turno, _Punto, te_text.Text, dt_fecha.Text, _Area, _Revision)
                te_text.Enabled = False
                dt_fecha.Enabled = False
                TextEdit1.Focus()
            Case 4 'ELIMINA
                    lbl_tipo.Text = "Contramedidas"
                fx_asistencia.ConsultaContramedidasPto(_MQ, _Fecha, _Turno, _Punto, te_text.Text, dt_fecha.Text, _Area, _Revision)
                    te_text.Enabled = False
                    dt_fecha.Enabled = False
                    TextEdit1.Focus()

                Case 5 'CORREGIR DESCRIPCION
                    lbl_tipo.Text = "Descripcion del problema"
                    LabelControl1.Text = "Departamento:"
                    fx_asistencia.CargaDptos(lu_dpto)
                    fx_asistencia.ConsultaDescripcionPto(_MQ, _Fecha, _Turno, _Punto, te_text.Text, _Area)
                    te_text.Focus()
                    lu_dpto.Visible = True
                    dt_fecha.Visible = False

                Case 6 'ELIMINA CONTRAMEDIDAS
                    lbl_tipo.Text = "Contramedidas"
                fx_asistencia.ConsultaContramedidasPto(_MQ, _Fecha, _Turno, _Punto, te_text.Text, dt_fecha.Text, _Area, _Revision)
                    te_text.Enabled = False
                    dt_fecha.Enabled = False
                TextEdit1.Focus()
            Case 7
                dt_fecha.Visible = False
                LabelControl1.Visible = False
                lbl_tipo.Text = "Operador"
                TextEdit1.Focus()
            Case 8 'rechaza contramedidas
                lbl_tipo.Text = "Contramedidas"
                fx_asistencia.ConsultaContramedidasPto(_MQ, _Fecha, _Turno, _Punto, te_text.Text, dt_fecha.Text, _Area, _Revision)
                te_text.Enabled = False
                dt_fecha.Enabled = False
                TextEdit1.Focus()
               


        End Select
    End Sub

    Public Sub RegistraRetro(ByVal estacion As String, ByVal fecha As DateTime, ByVal turno As String, ByVal revision As Int16, ByVal no_retro As String, ByVal area As String)
        Dim sql As String


        Try
            no_retro = no_retro.ToUpper.Replace("A", "")

            sql = "update dbo.erp_aaids_Checklist_dtl  set no_retro='" & no_retro & "', fecha_retro=getdate()  " & _
               "  where convert(varchar(10),fecha,101 ) ='" & fecha.ToShortDateString & "' and revision ='" & revision & "' and area ='" & area & "' and estacion ='" & estacion & "' and turno ='" & turno & "' "
            Executa_Query(sql, conexionERP)

        Catch ex As Exception
            Throw New Exception(ex.Message)
        End Try
    End Sub


    Private Sub TextEdit1_KeyPress(ByVal sender As System.Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles TextEdit1.KeyPress
        If e.KeyChar = Chr(13) Then
            If te_text.Text = "" And _TipoReg <> 4 Then
                DevExpress.XtraEditors.XtraMessageBox.Show("Capture el dato", "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                te_text.Focus()
                Exit Sub

            End If
            Select Case _TipoReg
                Case 0 'descripcion

                    If lu_dpto.Text.Trim = "" Then
                        DevExpress.XtraEditors.XtraMessageBox.Show("Seleccione el dpto", "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                        Exit Sub
                    End If
                    fx_asistencia.ValidaClave(TextEdit1.Text, "Descripcion", _Area)
                    If ClaveAutoriza Then
                        fx_asistencia.RegistraDescripcionPto(_MQ, _Fecha, _Turno, _Punto, te_text.Text, lu_dpto.Text.Trim, _Area, _Revision)
                    Else
                        DevExpress.XtraEditors.XtraMessageBox.Show("Usuario incorrecto", "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                        TextEdit1.Text = ""
                        Exit Sub
                    End If
                    TextEdit1.Text = ""
                    te_text.Text = ""
                Case 1 'contramedidas
                    fx_asistencia.ValidaClave(TextEdit1.Text, "Contramedidas", _Area)
                    If ClaveAutoriza Then
                        fx_asistencia.RegistraContramedidasPto(_MQ, _Fecha, _Turno, _Punto, NoAutoriza, te_text.Text, dt_fecha.Value, _Area, _Revision)
                    Else
                        DevExpress.XtraEditors.XtraMessageBox.Show("Usuario incorrecto", "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                        TextEdit1.Text = ""
                        Exit Sub
                    End If
                    te_text.Text = ""
                    TextEdit1.Text = ""
                Case 3 'contramedidas
                    fx_asistencia.ValidaClave(TextEdit1.Text, "Contramedidas", _Area)
                    If ClaveAutoriza Then
                        Dim noReloj = TextEdit1.Text.Trim
                        fx_asistencia.RegistraContramedidasCORRIGE(_MQ, _Fecha, _Turno, _Punto, _Area, _Revision, noReloj)
                    Else
                        DevExpress.XtraEditors.XtraMessageBox.Show("Usuario incorrecto", "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                        TextEdit1.Text = ""
                        Exit Sub
                    End If
                    te_text.Text = ""
                    TextEdit1.Text = ""
                Case 2 'liberacion
                    fx_asistencia.ValidaClave(TextEdit1.Text, "Liberacion", _Area)
                    If ClaveAutoriza Then
                        fx_asistencia.ActualizaPtoChecklist(_MQ, _Fecha, _Turno, _Punto, NoAutoriza, _Area, _Revision)
                    Else
                        DevExpress.XtraEditors.XtraMessageBox.Show("Usuario incorrecto", "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                        TextEdit1.Text = ""
                        Exit Sub
                    End If
                    te_text.Text = ""
                    TextEdit1.Text = ""
             Case 4 'liberacion
                    fx_asistencia.ValidaClave(TextEdit1.Text, "Elimina", _Area)
                    If  ClaveAutoriza Then
                        fx_asistencia.EliminaPtoChecklist(_MQ, _Fecha, _Turno, _Punto,  NoAutoriza, _Area, _Revision)
                    Else
                        DevExpress.XtraEditors.XtraMessageBox.Show("Usuario incorrecto", "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                        TextEdit1.Text = ""
                        Exit Sub
                    End If
                    te_text.Text = ""
                    TextEdit1.Text = ""


                Case 5 'actualiza descr
                    fx_asistencia.ValidaClave(TextEdit1.Text, "Admin", _Area)
                    If  ClaveAutoriza Then
                        fx_asistencia.CorregirDescripcion(_MQ, _Fecha, _Turno, _Punto, te_text.Text, _Area, lu_dpto.Text.Trim, _Revision)
                    Else
                        DevExpress.XtraEditors.XtraMessageBox.Show("Usuario incorrecto", "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                        TextEdit1.Text = ""
                        Exit Sub
                    End If
                    te_text.Text = ""
                    TextEdit1.Text = ""

                Case 6 'elimina contra
                    fx_asistencia.ValidaClave(TextEdit1.Text, "Admin", _Area)
                    If  ClaveAutoriza Then
                        fx_asistencia.EliminaContramedidas(_MQ, _Fecha, _Turno, _Punto, NoAutoriza, _Area, _Revision)
                    Else
                        DevExpress.XtraEditors.XtraMessageBox.Show("Usuario incorrecto", "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                        TextEdit1.Text = ""
                        Exit Sub
                    End If
                    te_text.Text = ""
                    TextEdit1.Text = ""
                Case 7 'Retroalimentacion 


                    fx_asistencia.ValidaClave(TextEdit1.Text, "Revision" & _Revision, _Area)
                    If ClaveAutoriza Then
                        RegistraRetro(_MQ, _Fecha, _Turno, _Revision, te_text.Text.Trim, _Area)
                    Else
                        DevExpress.XtraEditors.XtraMessageBox.Show("Usuario incorrecto", "SAPC", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                        TextEdit1.Text = ""
                        Exit Sub
                    End If

                    te_text.Text = ""
                    TextEdit1.Text = ""
                Case 8 'rechaza contra
                    fx_asistencia.ValidaClave(TextEdit1.Text, "Liberacion", _Area)
                    If ClaveAutoriza Then
                        fx_asistencia.RechazaContramedidas(_MQ, _Fecha, _Turno, _Punto, NoAutoriza, _Area, _Revision)
                    Else
                        DevExpress.XtraEditors.XtraMessageBox.Show("Usuario incorrecto", "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                        TextEdit1.Text = ""
                        Exit Sub
                    End If
                    te_text.Text = ""
                    TextEdit1.Text = ""
            End Select


            Close()
        End If
    End Sub

    Private Sub Timer1_Tick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Timer1.Tick
        TextEdit1.Text = ""

    End Sub

    Private Sub frm_clave_FormClosed(ByVal sender As System.Object, ByVal e As System.Windows.Forms.FormClosedEventArgs) Handles MyBase.FormClosed
        Timer1.Enabled = False
    End Sub

    Private Sub te_cc_KeyPress(ByVal sender As System.Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles te_cc.KeyPress
        Try
            If e.KeyChar = Chr(13) Then
                Dim Noreloj As Int64
                te_cc.Text = te_cc.Text.ToUpper.Replace("A", "")
                If Not IsNumeric(te_cc.Text) Then
                    DevExpress.XtraEditors.XtraMessageBox.Show("Usuario incorrecto", "SAPC", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    te_cc.Text = ""
                    Exit Sub
                End If

                Noreloj = te_cc.Text
                Dim Clasif As String
                Clasif = Consulta_Dato("SP_AAIDS_CHECKLIST_CLASIFICACION_CONTRAMEDIDAS '" & Noreloj & "'", conexionERP)
                If Clasif.ToUpper <> "A" Then
                    dt_fecha.MaxDate = DateAdd(DateInterval.Day, 1, Today())
                Else
                    dt_fecha.MaxDate = DateAdd(DateInterval.Year, 1, Today())
                End If
                PanelContramedida.Visible = False
                te_cc.Text = ""
                te_text.Focus()

            End If
        Catch ex As Exception
            Throw New Exception(ex.Message)
        End Try

    End Sub
End Class