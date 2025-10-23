Public Class aaids_qa_estaciones_criticas

    Dim sql As String
    Public _Turno As Int16

    Private Sub CargaEstacione()
        Dim ds As DataSet
        Try
            sql = "Select distinct station  Estacion from erp_aaids_operators where line = '" & _var_monitor_line & "'"
            ds = Consulta_Datos(sql, conexionERP)

            luEstacion.Properties.DataSource = ds.Tables(0)
            luEstacion.Properties.DisplayMember = "Estacion"
        Catch ex As Exception
            Throw New Exception(ex.Message)
        End Try
    End Sub

    Private Sub CargaProcesosCriticos()
        Dim ds As DataSet
        Try
            sql = "Select Valor AS Proceso   from   ERP_AAIDS_SETTINGS where parametro like 'Visuales%'  order by parametro "
            ds = Consulta_Datos(sql, conexionERP)

            luTipo.Properties.DataSource = ds.Tables(0)
            luTipo.Properties.DisplayMember = "Proceso"
        Catch ex As Exception
            Throw New Exception(ex.Message)
        End Try
    End Sub

    Private Sub ConsultaEstacion()
        Dim DS As DataSet
        Try
            sql = "select *   FROM ERP_AAIDS_STATIONS_QA_VISUAL where line_c = '" & _var_monitor_line & _
            "' and station = '" & luEstacion.Text.Trim & "' and shift = '" & _Turno & "'"
            DS = Consulta_Datos(sql, conexionERP)
            If DS.Tables(0).Rows.Count > 0 Then
                If DS.Tables(0).Rows(0)("Yokoten").ToString = "1" Then
                    pb_yk.Visible = True
                Else
                    pb_yk.Visible = False
                End If
                If DS.Tables(0).Rows(0)("PPH").ToString = "1" Then
                    pb_pph.Visible = True
                Else
                    pb_pph.Visible = False
                End If
                If DS.Tables(0).Rows(0)("C_Process").ToString = "1" Then
                    pb_pc.Visible = True
                Else
                    pb_pc.Visible = False
                End If
                If DS.Tables(0).Rows(0)("C_Features").ToString = "1" Then
                    pb_cc.Visible = True
                Else
                    pb_cc.Visible = False
                End If
                If DS.Tables(0).Rows(0)("WP064").ToString = "1" Then
                    pb_064.Visible = True
                Else
                    pb_064.Visible = False
                End If
            Else
                pb_cc.Visible = False
                pb_pc.Visible = False
                pb_yk.Visible = False
                pb_pph.Visible = False
            End If
        Catch ex As Exception
            Throw New Exception(ex.Message)
        End Try
    End Sub
    Private Sub aaids_qa_estaciones_criticas_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Try
            CargaEstacione()
            CargaProcesosCriticos()
            Text = "AAIDS - Administracion de estaciones criticas linea : " & _var_monitor_line & ", Turno: " & _Turno
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)

        End Try
    End Sub
 

    Private Sub teArchivo_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles teArchivo.Click
        Dim dialog As New OpenFileDialog
        Try
            dialog.Filter = "PNG files (*.PNG)|*.png"
            If dialog.ShowDialog() = System.Windows.Forms.DialogResult.OK Then
                teArchivo.Text = dialog.FileName
                pbx.BackgroundImage = Image.FromFile(dialog.FileName)

                pbx.BackgroundImageLayout = ImageLayout.Stretch
            End If
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnAdd_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnAdd.Click
        Dim _COLUMNA, _TIPO_VISUAL, _RUTA_IMAGEN As String
        Dim ds As DataSet
        Try
            If luEstacion.Text.Trim <> "" Then
                If luTipo.Text.Trim <> "" Then
                    If teArchivo.Text.Trim <> "" Then
                        sql = "select * from ERP_AAIDS_SETTINGS where valor = '" & luTipo.Text & "'  "
                        ds = Consulta_Datos(sql, conexionERP)

                        If ds.Tables(0).Rows.Count > 0 Then
                            _COLUMNA = ds.Tables(0).Rows(0)("Descripcion")
                            _TIPO_VISUAL = ds.Tables(0).Rows(0)("Parametro")
                        Else
                            DevExpress.XtraEditors.XtraMessageBox.Show("Ocurrio un error al actualizar. favor de verificar", "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                            Exit Sub
                        End If

                        If _TIPO_VISUAL = "VisualesAsistencia" Then 'visuales al pasar asistencia
                            sql = "select * FROM ERP_AAIDS_STATIONS_QA_VISUAL where line_c = '" & _var_monitor_line & _
                      "' and station = '" & luEstacion.Text.Trim & "' and shift = '" & _Turno & "' "

                            If Existe_Dato(sql, conexionERP) Then
                                sql = " UPDATE ERP_AAIDS_STATIONS_QA_VISUAL SET " & _COLUMNA & " = 1  where line_c = '" & _var_monitor_line & _
                          "' and station = '" & luEstacion.Text.Trim & "' and shift = '" & _Turno & "'"
                            Else
                                Select Case luTipo.Text.Trim
                                    Case "YOKOTEN"
                                        sql = "INSERT INTO ERP_AAIDS_STATIONS_QA_VISUAL VALUES('" & _var_monitor_line & "', '" & _Turno & "','" & luEstacion.Text.Trim & "' ,1,0,0,0,0) "
                                        _COLUMNA = "YOKOTEN"
                                    Case "PROCESO CRITICO"
                                        sql = "INSERT INTO ERP_AAIDS_STATIONS_QA_VISUAL VALUES('" & _var_monitor_line & "', '" & _Turno & "','" & luEstacion.Text.Trim & "' ,0,0,1,0,0) "
                                        _COLUMNA = "C_PROCESS"
                                    Case "064 WP"
                                        sql = "INSERT INTO ERP_AAIDS_STATIONS_QA_VISUAL VALUES('" & _var_monitor_line & "', '" & _Turno & "','" & luEstacion.Text.Trim & "' ,0,0,0,0,1) "
                                        _COLUMNA = "WP064"
                                    Case "PPH"
                                        sql = "INSERT INTO ERP_AAIDS_STATIONS_QA_VISUAL VALUES('" & _var_monitor_line & "', '" & _Turno & "','" & luEstacion.Text.Trim & "' ,0,1,0,0,0) "
                                        _COLUMNA = "PPH"
                                    Case Else
                                        sql = "INSERT INTO ERP_AAIDS_STATIONS_QA_VISUAL VALUES('" & _var_monitor_line & "', '" & _Turno & "','" & luEstacion.Text.Trim & "' ,0,0,0,1,0) "
                                        _COLUMNA = "C_FEATURES"
                                End Select
                            End If
                        Else    'visuales al meter punto de cambio

                            sql = "delete from ERP_AAIDS_STATIONS_CHANGEPOINT_VISUAL where line_c = '" & _var_monitor_line & _
                      "' and station = '" & luEstacion.Text.Trim & "' and shift = '" & _Turno & "' AND FEATURE = '" & _COLUMNA & "' "
                            Executa_Query(sql, conexionERP)
                            sql = "insert into ERP_AAIDS_STATIONS_CHANGEPOINT_VISUAL values ('" & _var_monitor_line & "','" & _Turno & _
                            "','" & luEstacion.Text.Trim & "','" & _COLUMNA & "') "
                        End If
                       
                        Executa_Query(sql, conexionERP)
                        _RUTA_IMAGEN = Application.StartupPath & "\Images\" & luEstacion.Text.Trim & "." & _cOLUMNA & ".png"
                        If IO.File.Exists(_RUTA_IMAGEN) Then
                            IO.File.Delete(_RUTA_IMAGEN)
                        End If
                        IO.File.Copy(teArchivo.Text, _RUTA_IMAGEN)

                        DevExpress.XtraEditors.XtraMessageBox.Show("Informacion almacenada", "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Information)
                        luEstacion.EditValue = ""
                        luTipo.EditValue = ""
                        teArchivo.Text = ""
                        pbx.BackgroundImage = Nothing
                    Else
                        DevExpress.XtraEditors.XtraMessageBox.Show("Seleccione la visual", "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Warning)

                    End If
                Else
                    DevExpress.XtraEditors.XtraMessageBox.Show("Seleccione el tipo", "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Warning)

                End If
            Else
                DevExpress.XtraEditors.XtraMessageBox.Show("Seleccione la estacion", "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Warning)

            End If
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub BtnQuit_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BtnQuit.Click
        Dim _cOLUMNA, _TIPO_VISUAL, _RUTA_IMAGEN As String
        Dim ds As DataSet
        Try
            If luEstacion.Text.Trim <> "" Then
                If luTipo.Text.Trim <> "" Then

                    sql = "select * from ERP_AAIDS_SETTINGS where valor = '" & luTipo.Text & "'  "
                    ds = Consulta_Datos(sql, conexionERP)

                    If ds.Tables(0).Rows.Count > 0 Then
                        _cOLUMNA = ds.Tables(0).Rows(0)("Descripcion")
                        _TIPO_VISUAL = ds.Tables(0).Rows(0)("Parametro")
                    Else
                        DevExpress.XtraEditors.XtraMessageBox.Show("Ocurrio un error al actualizar. favor de verificar", "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                        Exit Sub
                    End If

                    If _TIPO_VISUAL = "VisualesAsistencia" Then 'visuales al pasar asistencia
                        sql = " UPDATE    ERP_AAIDS_STATIONS_QA_VISUAL SET " & _cOLUMNA & " = 0 where line_c = '" & _var_monitor_line & _
                   "' and station = '" & luEstacion.Text.Trim & "' and shift = '" & _Turno & "'"
                    Else
                        sql = " delete from     ERP_AAIDS_STATIONS_CHANGEPOINT_VISUAL    where line_c = '" & _var_monitor_line & _
                 "' and station = '" & luEstacion.Text.Trim & "' and shift = '" & _Turno & "' AND FEATURE = '" & _cOLUMNA & "'"
                    End If
                    Executa_Query(sql, conexionERP)
                    _RUTA_IMAGEN = Application.StartupPath & "\Images\" & luEstacion.Text.Trim & "." & _cOLUMNA & ".png"
                    If IO.File.Exists(_RUTA_IMAGEN) Then
                        IO.File.Delete(_RUTA_IMAGEN)
                    End If


                    DevExpress.XtraEditors.XtraMessageBox.Show("Estacion Actualizada", "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    luEstacion.EditValue = ""
                    luTipo.EditValue = ""
                    teArchivo.Text = ""
                    pbx.BackgroundImage = Nothing
                Else
                    DevExpress.XtraEditors.XtraMessageBox.Show("Seleccione el tipo", "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Warning)

                End If
                Else
                    DevExpress.XtraEditors.XtraMessageBox.Show("Seleccione la estacion", "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Warning)

                End If
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub luEstacion_EditValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles luEstacion.EditValueChanged
        Try
            If luEstacion.Text.Trim <> "" Then
                ConsultaEstacion()
            End If
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub LookUpEdit1_EditValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles luTipo.EditValueChanged
      
        Try

            sql = "select * from ERP_AAIDS_STATIONS_CHANGEPOINT_VISUAL where line_c = '" & _var_monitor_line & _
                          "' and station = '" & luEstacion.Text.Trim & "' and shift = '" & _Turno & "' AND FEATURE in (select descripcion from ERP_AAIDS_SETTINGS where valor = '" & luTipo.Text & "' ) "
            If Existe_Dato(sql, conexionERP) Then
                luTipo.BackColor = Color.PaleGreen
            Else
                luTipo.BackColor = Color.White

            End If
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub
End Class