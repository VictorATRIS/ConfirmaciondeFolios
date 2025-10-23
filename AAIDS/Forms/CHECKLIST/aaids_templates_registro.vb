Public Class aaids_templates_registro
    Dim sql, _NombreCaptura As String
    Dim Registrado As Boolean
    Dim contador As Int16
    Public NoTab, Turno As String
    Dim posX, posY As Int16
    Dim Noreloj As Int64
    Public Mesactual As Boolean
    Public FechaConsulta As DateTime

    Public Sub Panel_DoubleClick(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs)


        Dim picture As Panel = DirectCast(sender, Panel)
        Dim estacion As String = picture.Name.Replace("pnl", "")
        Dim Mensaje As String = ""
        Dim ds As DataSet
        Try
            sql = "Select * from ERP_AAIDS_TEMPLATES_DTL where tablero = '" & lbl_tab.Text & "' and linea = '" & _var_monitor_line & "' and datepart(month,fecha) = '" & _
            FechaConsulta.Month & "' and datepart(year,fecha) = '" & FechaConsulta.Year & "'  and secuencia  = '" & estacion & "' "

            ds = Consulta_Datos(sql, conexionERP)
            If ds.Tables(0).Rows.Count > 0 Then
                Mensaje = "Herramienta: " & ds.Tables(0).Rows(0)("Punto").ToString & vbCrLf
                Mensaje = Mensaje & "Ubicacion: " & ds.Tables(0).Rows(0)("Herramienta").ToString & vbCrLf
                Mensaje = Mensaje & "Condicion: " & ds.Tables(0).Rows(0)("Condicion").ToString & vbCrLf
                Mensaje = Mensaje & "Descripcion: " & ds.Tables(0).Rows(0)("Descripcion").ToString & vbCrLf

            End If
            MessageBox.Show(Mensaje, "Detalle", MessageBoxButtons.OK, MessageBoxIcon.Information)






        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub





    Private Sub CargaPuntosRegistrados()
        Dim ds As DataSet
        Try
            sql = "Select * from ERP_AAIDS_TEMPLATES_DTL where tablero = '" & lbl_tab.Text & "' and linea = '" & _var_monitor_line & "' and datepart(month,fecha) = '" & FechaConsulta.Month & "' and datepart(year,fecha) = '" & FechaConsulta.Year & "'   "

            ds = Consulta_Datos(sql, conexionERP)
            P1.Controls.Clear()
            For I = 0 To ds.Tables(0).Rows.Count - 1
                contador = ds.Tables(0).Rows(I)("Secuencia")
                Dim Nomb As Label = New Label
                Nomb.Text = contador
                Nomb.ForeColor = Color.White
                Nomb.Name = "lb" & contador
                Nomb.Font = New Font("Tahoma", 10, FontStyle.Bold)
                Nomb.SetBounds(5, 5, 110, 15)

                Dim Pn1 As Panel = New Panel


                Pn1.SetBounds(ds.Tables(0).Rows(I)("X"), ds.Tables(0).Rows(I)("Y"), 30, 30)
                Pn1.Name = "pnl" & contador
                Pn1.BorderStyle = BorderStyle.FixedSingle
                Pn1.BackColor = Color.Red
                Pn1.Controls.Add(Nomb)
                AddHandler Pn1.DoubleClick, AddressOf Panel_DoubleClick

                P1.Controls.Add(Pn1)
            Next


        Catch ex As Exception

        End Try
    End Sub

    Private Sub Combobox_SelectedIndexChanged(ByVal sender As Object, ByVal e As EventArgs)

        Dim cb As ComboBox = DirectCast(sender, ComboBox)
        If cb.Text <> "OK" Then
            cb.BackColor = Color.Red
        Else
            cb.BackColor = Color.PaleGreen
        End If

    End Sub



    Private Sub P1_MouseClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles P1.MouseClick
        Try
            Dim ds As DataSet
            If Registrado Then

                posX = e.X
                posY = e.Y
                sql = "select Punto Herramienta from erp_aaids_templates_mst order by orden "
                ds = Consulta_Datos(sql, conexionERP)
                lu_hta.Properties.DataSource = ds.Tables(0)
                lu_hta.Properties.DisplayMember = "Herramienta"
                pnlCont.Visible = True

            End If


        Catch ex As Exception

        End Try
    End Sub

    Public Function ValidaChecklistDuplicado(ByVal estacion As String, ByVal fecha As DateTime) As Boolean
        Try
            Dim sql As String

            Dim fechaC As DateTime

            If Turno = 1 Then
                fechaC = fecha.ToShortDateString & " 06:40"
            Else
                fechaC = fecha.ToShortDateString & " 16:40"
            End If
            sql = "select * from erp_aaids_templates_DTL where LINEA ='" & _var_monitor_line & "'  and fecha > '" & fechaC & "' and TABLERO ='" & estacion & "'   "
            Return Existe_Dato(sql, conexionERP)
        Catch ex As Exception
            Throw New Exception(ex.Message)
        End Try
    End Function

    '*******************************************************************************************************************************************************************

    Private Sub aaids_templates_registro_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Dim tablero, tipoMylar As String
        Try
            P1.Visible = False
            lbl_tab.Text = NoTab
            lbl_tab2.Text = NoTab
            sql = "select imagen from erp_aaids_templates_estaciones where linea = '" & _var_monitor_line & "' and estacion  = '" & NoTab & "' "
            tipoMylar = Consulta_Dato(sql, conexionERP)

            tablero = Application.StartupPath & "\Images\" & _var_monitor_line & "\" & tipoMylar & ".png"
            If IO.File.Exists(tablero) Then
                P1.BackgroundImage = Image.FromFile(tablero)
                P1.BackgroundImageLayout = ImageLayout.Stretch

            Else
                DevExpress.XtraEditors.XtraMessageBox.Show("No se encontro imagen del Mylar", "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Warning)

                Close()
            End If
            P1.Visible = True
            CargaPuntosRegistrados()
            If Mesactual = False Then
                GroupControl4.Visible = False
            End If
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)

        End Try
    End Sub

    Private Sub te_noreloj_KeyPress(ByVal sender As System.Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles te_noreloj.KeyPress

        If e.KeyChar = Chr(13) Then
            Try
                te_noreloj.Text = te_noreloj.Text.ToUpper.Replace("A", "").Trim
                If IsNumeric(te_noreloj.Text) Then
                    Noreloj = te_noreloj.Text
                    te_noreloj.Text = Noreloj
                    sql = "select prettyname from erp_aaids_colabora where cb_codigo = '" & Noreloj & "'"
                    _NombreCaptura = Consulta_Dato(sql, conexionERP)
                    If _NombreCaptura = "" Then
                        DevExpress.XtraEditors.XtraMessageBox.Show("No. de empleado no existe", "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                        Registrado = False

                    Else
                        lbl_nombre.Text = _NombreCaptura
                        te_noreloj.BackColor = Color.PaleGreen
                        CargaPuntosRegistrados()

                        Registrado = True
                        P1.Visible = True
                    End If
                Else
                    DevExpress.XtraEditors.XtraMessageBox.Show("No. de empleado incorrecto", "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Warning)

                End If
            Catch ex As Exception
                DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try

        End If
    End Sub

    Private Sub btn_cancel_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        Try
            te_noreloj.Text = ""
            lbl_nombre.Text = ""
            Me.Close()
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btn_save_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_save.Click
        Try
            Me.Close()
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub


    Private Sub btn_guarda_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_guarda.Click
        Dim Estatus As Int16 = 0
        Dim PuntoActual As Int16 = 0
        Try
            If DxValidationProvider1.Validate Then
                Dim rango = Consulta_Dato("select rango from erp_aaids_templates_rangos where punto = '" & lu_hta.Text.Trim & "' and opcion = '" & lu_cond.Text.Trim & "' ", conexionERP)
                If lu_cond.Text.Trim <> "OK" Then
                    If te_descr.Text.Trim = "" Then
                        DevExpress.XtraEditors.XtraMessageBox.Show("Capture la descripcion", "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                        Exit Sub
                    End If

                    Estatus = 0
                Else
                    Estatus = 3

                End If

                sql = "Select isnull( max(secuencia),0) from ERP_AAIDS_TEMPLATES_DTL where tablero = '" & lbl_tab.Text & "' and linea = '" & _var_monitor_line & "' and datepart(month,fecha) = '" & Now.Month & "' and datepart(year,fecha) = '" & Now.Year & "'   "

                PuntoActual = Consulta_Dato(sql, conexionERP)
                PuntoActual += 1

                sql = "INSERT INTO erp_aaids_templates_DTL  values (getdate(),'" & PuntoActual & "','" & Noreloj & "','" & lbl_nombre.Text.Trim & "','" & _var_monitor_line & _
                     "','" & lbl_tab.Text.Trim & "','" & cbx_Ubicacion.Text & "','" & lu_hta.Text.Trim & "','" & lu_cond.Text.Trim & "','" & rango & _
                     "','" & te_descr.Text.Trim & "','','','','" & Estatus & "',0,'',NULL,NULL,0,NULL,0,NULL,0,NULL,'" & posX & "','" & posY & "')"

                Executa_Query(sql, conexionERP)
                CargaPuntosRegistrados()
                lu_hta.EditValue = ""
                cbx_Ubicacion.Text = ""
                te_descr.Text = ""
                pnlCont.Visible = False
            End If

        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btn_limpia_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_limpia.Click
        pnlCont.Visible = False
        te_noreloj.Text = ""
        cbx_Ubicacion.Text = ""
    End Sub


    Private Sub lu_hta_EditValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles lu_hta.EditValueChanged
        Dim ds As DataSet
        Try
            sql = " select 'OK' as Condicion  union all SELECT opcion   from [erp_aaids_templates_rangos] where punto = '" & lu_hta.Text.Trim & "'"
            ds = Consulta_Datos(sql, conexionERP)
            lu_cond.Properties.DataSource = ds.Tables(0)
            lu_cond.Properties.DisplayMember = "Condicion"

            Carga_ComboDX(cbx_Ubicacion, "select Nombre from ERP_AAIDS_TEMPLATES_HTAL_MST where opcion ='" & lu_hta.Text.Trim & "'", conexionERP)

            btn_guarda.Enabled = True
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)

        End Try
    End Sub
End Class