Public Class aaids_monitor_comments
    Dim sql As String
    Dim horaRegistro As String
    Dim fecha As String
    Dim fechaUpdate As String

    Private Sub Button1_MouseLeave(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_guardar.MouseLeave
        btn_guardar.BackColor = Color.White
        btn_guardar.ForeColor = Color.Black
    End Sub

    Private Sub btn_guardar_MouseEnter(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_guardar.MouseEnter
        Try
            If btn_guardar.Text = "Actualizar" Then
                btn_guardar.BackColor = Color.SteelBlue
                btn_guardar.ForeColor = Color.White
            Else
                btn_guardar.BackColor = Color.Green
                btn_guardar.ForeColor = Color.White
            End If
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub txt_verificador_KeyPress(ByVal sender As System.Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txt_verificador.KeyPress
        Try
            If Asc(e.KeyChar) = 13 Then
                e.Handled = True

                txt_verificador.Text = txt_verificador.Text.ToUpper.Replace("A", "")
                txt_verificador.Text = Convert.ToInt64(txt_verificador.Text).ToString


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

    Private Sub btn_guardar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_guardar.Click
        Try
            If me_detalle.Text = "" Then
                MessageBox.Show("Por favor ingresa un detalle.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                me_detalle.Focus()
                Return
            End If

            If me_contramedida.Text = "" Then
                MessageBox.Show("Por favor ingresa una contramedida.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                me_contramedida.Focus()
                Return
            End If

            If LookUp_depto.Text.Trim = "" Then
                MessageBox.Show("Por favor ingresa un responsable.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                LookUp_depto.Focus()
                Return
            End If

            If cb_estatus.Text = "" Then
                MessageBox.Show("Por favor seleccione un estatus.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                cb_estatus.Focus()
                Return
            End If

            If cb_efectividad.Text = "" Then
                MessageBox.Show("Por favor seleccione la efectividad.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning)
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
                txt_verificador.Focus()
                Return
            End If

            Dim efectividad As Integer
            If cb_efectividad.Text = "SI" Then
                efectividad = 1
            Else
                efectividad = 0
            End If

            If horaRegistro <> "" Then
                sql = "SP_aaids_produccion_analisis_ng '" & horaRegistro & "','" & _var_monitor_line & "','" & txt_meta.Text.Trim & "','" & txt_produccion.Text.Trim & "','" & txt_diferencia.Text.Trim & "','" & me_detalle.Text.Trim & "','" & me_contramedida.Text.Trim & "','" & LookUp_depto.Text.Trim & "','" & cb_estatus.Text.Replace("%", "") & "','" & efectividad & "','" & txt_nombre.Text.Trim & "'"
                Dim mensaje As String = Consulta_Dato(sql, conexionERP)

                sql = "UPDATE ERP_AAIDS_PRODUCTION_HOURS_LOW_PROD SET Updt_datetime = GETDATE() WHERE LINE_C = '" & _var_monitor_line & "' AND UPDT_DATETIME IS NULL and prod_hour = '" & _Rojos_Hora.Trim & "'  AND PROD_DATE > GETDATE()-1"
                Executa_Query(sql, conexionERP)

                DevExpress.XtraEditors.XtraMessageBox.Show(mensaje, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Else
                sql = "update erp_aaids_produccion_analisis_ng set Detalle = '" & me_detalle.Text.Trim & "',Contramedidas = '" & me_contramedida.Text.Trim & "',Responsable = '" & LookUp_depto.Text.Trim & "',Estatus = '" & Replace(cb_estatus.Text.Trim, "%", "") & "',Efectividad = '" & efectividad & "',Usuario_actualiza = '" & txt_nombre.Text.Trim & "',Fecha_actualiza = getDate() where Fecha_actualiza = '" & fechaUpdate & "' AND LINEA = '" & _var_monitor_line & "'"
                Executa_Query(sql, conexionERP)

                sql = "UPDATE ERP_AAIDS_PRODUCTION_HOURS_LOW_PROD SET Updt_datetime = GETDATE() WHERE LINE_C = '" & _var_monitor_line & "' AND UPDT_DATETIME IS NULL and prod_hour = '" & _Rojos_Hora.Trim & "' AND PROD_DATE > GETDATE()-1"
                Executa_Query(sql, conexionERP)

                DevExpress.XtraEditors.XtraMessageBox.Show("Contramedida actualizada correctamente", "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Information)
            End If
            
            Me.Close()

        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Public Sub asignarHora(ByVal hora As String)
        Try
            horaRegistro = Split(hora, "-")(0).ToString.Trim
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub
    Public Sub asignarFechaActual(ByVal fechaActual As String)
        Try
            fecha = fechaActual
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub
    Public Sub fechaUp(ByVal fechaActualiza As String)
        Try
            fechaUpdate = fechaActualiza
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Public Sub CargaDepartamentos()
        Dim ds As New DataSet
        Try
            sql = "select rtrim(departamento)as Depto from ERP_AAIDS_Checklist_departamentos_mst order by departamento"
            ds = Consulta_Datos(sql, conexionERP)
            LookUp_depto.Properties.DisplayMember = "Depto"
            LookUp_depto.Properties.DataSource = ds.Tables(0)
        Catch ex As Exception
            Throw New Exception(ex.Message)
        End Try

    End Sub


    Private Sub aaids_monitor_comments_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Dim fechaCompleta As String
        Dim fechaActual, usuario, estatus, resp As String
        Dim ds As DataSet

        Try
            If fecha <> "" Then
                fechaCompleta = fecha
            Else
                ' Obtener la fecha y hora actual
                fechaActual = Now.ToString("yyyy-MM-dd")

                ' Concatenar la fecha actual con la variable horaRegistro
                fechaCompleta = fechaActual & " " & horaRegistro
            End If
             

            CargaDepartamentos()

            sql = "select * from erp_aaids_produccion_analisis_ng where Fecha = '" & fechaCompleta & "' and linea = '" & _var_monitor_line & "'"
            ds = Consulta_Datos(sql, conexionERP)
            If ds.Tables(0).Rows.Count > 0 Then
                me_contramedida.Text = ds.Tables(0).Rows(0)("Contramedidas").ToString()
                me_detalle.Text = ds.Tables(0).Rows(0)("Detalle").ToString()
                resp = ds.Tables(0).Rows(0)("Responsable").ToString().Trim

                cb_efectividad.Text = IIf(ds.Tables(0).Rows(0)("Efectividad").ToString() = 0, "NO", "SI")
                usuario = ds.Tables(0).Rows(0)("Usuario_actualiza").ToString()
                estatus = ds.Tables(0).Rows(0)("Estatus").ToString()

                LookUp_depto.Text = resp

            End If

          

            If estatus <> "" Then
                cb_estatus.Text = estatus + "%"
            End If

            If cb_estatus.Text = "100%" Then
               
                txt_nombre.Text = usuario
                sql = "select cb_codigo from erp_aaids_colabora where prettyname = '" & usuario & "'"
                Dim verificador As String = Consulta_Dato(sql, conexionERP)
                txt_verificador.Text = verificador
            End If

            If me_detalle.Text <> "" Then
                btn_guardar.Text = "Actualizar"
                btn_guardar.FlatAppearance.BorderColor = Color.SteelBlue
            End If

        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub
End Class