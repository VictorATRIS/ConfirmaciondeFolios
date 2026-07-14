Public Class aaids_monitor_unlock_line
    Dim sql, Linea_seleccionada As String
    Public _TurnoBloq As Int16
    Dim FechaProd As DateTime
    Dim BloqCheckList, _BloqueoTarjetas, _BloqueoInserciones, _BloqueoEncintes, _BloqueoRojos As String


    Public Sub CargaLineas()
        Dim query, linea_actual As String
        Try
            Dim ds As New DataSet

            sql = "select distinct   rtrim(ltrim(Line_gacs)) + ' - ' + rtrim(ltrim(name))AS Linea FROM ERP_CTRL_XREF_AAIDS where Line_gacs in (select Line_c from ERP_AAIDS_ATTEND where date > DATEADD(month,-3,getdate())) "

            ds = Consulta_Datos(sql, conexionERP)
            lu_linea.Properties.DisplayMember = "Linea"
            lu_linea.Properties.ValueMember = "Linea"
            lu_linea.Properties.DataSource = ds.Tables(0)

            query = " select distinct   rtrim(ltrim(Line_gacs)) + ' - ' + rtrim(ltrim(name))AS Linea FROM ERP_CTRL_XREF_AAIDS where Line_gacs   = '" & _var_monitor_line & "'"
            linea_actual = Consulta_Dato(query, conexionERP)
            lu_linea.EditValue = linea_actual
            lu_linea.Enabled = False

        Catch ex As Exception
            Throw New Exception(ex.Message)
        End Try

    End Sub

    Private Sub Consulta_Puntos_Cambio_pend()
        Try
            Dim turno As String
            lbl_pts_Cambio.Text = "0"

            If FechaProd.Hour > 6 And FechaProd.Hour < 16 Then
                turno = "1"
            Else
                turno = "2"
            End If

            sql = " SP_AAIDS_MONITOR_CHANGE_POINTS_PEND '" & Linea_seleccionada & "','" & FechaProd.ToShortDateString & "','" & turno & "'"
            Dim ds As DataSet
            ds = Consulta_Datos(sql, conexionERP)
            If ds.Tables(0).Rows.Count > 0 Then
                lbl_pts_Cambio.Text = ds.Tables(0).Rows.Count
                lbl_pts_Cambio.ForeColor = Color.Red
            Else
                lbl_pts_Cambio.Text = "0"
                lbl_pts_Cambio.ForeColor = Color.Green
            End If
        Catch ex As Exception
            Throw New Exception(ex.Message)
        End Try

    End Sub

    Private Sub Consulta_Practica_WP050_Pend()
        Try
            Dim turno As String
            lbl_tarjetas.Text = "0"

            If FechaProd.Hour > 6 And FechaProd.Hour < 16 Then
                turno = "1"
            Else
                turno = "2"
            End If

            sql = "SP_AAIDS_SKILL_PRACTICES_PEND  '" & Linea_seleccionada & "','" & FechaProd.ToShortDateString & "','" & turno & "'"
            Dim ds As DataSet
            ds = Consulta_Datos(sql, conexionERP)


            If ds.Tables(0).Rows.Count > 0 Then
                lbl_tarjetas.Text = ds.Tables(0).Rows.Count
                lbl_tarjetas.ForeColor = Color.Red
            Else
                lbl_tarjetas.Text = "0"
                lbl_tarjetas.ForeColor = Color.Green
            End If
        Catch ex As Exception
            Throw New Exception(ex.Message)
        End Try

    End Sub

    Private Sub Consulta_Defectos_Pend()
        Try
            '' sql = String.Format("select * from ERP_QA_ASEG_REINSPECTION_DEFECTREPORT where line_c = '{0}' and status = '1' and datediff(hh, crtd_datetime,  getdate()) > 23   ", Linea_seleccionada)
            lbl_dfct.Text = "0"
            sql = " [SP_AAIDS_BLOQUEO_DEFECTOS_REINSPECCION_PENDIENTES] '" & Linea_seleccionada & "'  "
            Dim ds As DataSet
            ds = Consulta_Datos(sql, conexionERP)

            If ds.Tables(0).Rows.Count > 0 Then

                lbl_dfct.Text = ds.Tables(0).Rows.Count
                lbl_dfct.ForeColor = Color.Red
            Else

                lbl_dfct.Text = "0"
                lbl_dfct.ForeColor = Color.Green
            End If
        Catch ex As Exception
            Throw New Exception(ex.Message)
        End Try
    End Sub

    Private Sub Consulta_TiemposMuertos_Pend()
        Try

            lbl_Tiempos.Text = "0"

            If _TurnoBloq = "1" Then
                sql = "select  '' Estacion, '' as Motivo, isnull(down_time, 0) as TpoMuerto, convert(char(25), down_time_start, 120)as HoraInicio, convert(char(25), down_time_end, 120)as HoraFin FROM ERP_AAIDS_DOWNTIME where line_c = '" & Linea_seleccionada & "' " & _
                "and department = '' and down_time_start between convert(char(15), getdate(), 101) + ' 07:00' and convert(char(15), getdate(), 101) + ' 16:59' order by crtd_datetime"
            Else
                If FechaProd.Hour > 16 Then ' segundo turno despues de las 5pm
                    sql = "select  '' Estacion, '' as Motivo, isnull(down_time, 0) as TpoMuerto, convert(char(25), down_time_start, 120)as HoraInicio, convert(char(25), down_time_end, 120)as HoraFin FROM ERP_AAIDS_DOWNTIME where line_c = '" & Linea_seleccionada & "' " & _
                    " and department = '' and down_time_start between convert(char(15), getdate(), 101) + ' 16:59' and convert(char(15), dateadd(dd, 1, getdate()), 101) + ' 02:30' order by crtd_datetime"
                Else 'segundo turno al dia siguiente 1 o 2 am
                    sql = "select '' Estacion,  '' as Motivo, isnull(down_time, 0) as TpoMuerto, convert(char(25), down_time_start, 120)as HoraInicio, convert(char(25), down_time_end, 120)as HoraFin FROM ERP_AAIDS_DOWNTIME where line_c = '" & Linea_seleccionada & "' " & _
                    " and department = '' and down_time_start between convert(char(15), dateadd(dd, -1, getdate()), 101) + ' 16:59' and convert(char(15), getdate(), 101) + ' 02:30' order by crtd_datetime"
                End If
            End If


            Dim ds As DataSet
            ds = Consulta_Datos(sql, conexionERP)
            If ds.Tables(0).Rows.Count > 0 Then
                lbl_Tiempos.Text = ds.Tables(0).Rows.Count
                lbl_Tiempos.ForeColor = Color.Red
            Else
                lbl_Tiempos.Text = "0"
                lbl_Tiempos.ForeColor = Color.Green
            End If
        Catch ex As Exception
            Throw New Exception(ex.Message)
        End Try
    End Sub


    Private Sub Consulta_Checklist_Pend()
        Try
            If BloqCheckList = "S" Then
                lbl_cheklist.Text = "0"

                If _TurnoBloq = "1" Then
                    sql = "SP_AAIDS_CHECKLIST_PENDIENTES_POR_LINEA '" & Linea_seleccionada & "','" & FechaProd & "','1' "
                Else
                    If FechaProd.Hour > 16 Then ' segundo turno despues de las 5pm
                        sql = "SP_AAIDS_CHECKLIST_PENDIENTES_POR_LINEA '" & Linea_seleccionada & "','" & FechaProd & "','2' "
                    Else 'segundo turno al dia siguiente 1 o 2 am
                        sql = "SP_AAIDS_CHECKLIST_PENDIENTES_POR_LINEA '" & Linea_seleccionada & "','" & FechaProd & "','3' "
                    End If
                End If


                Dim ds As DataSet
                ds = Consulta_Datos(sql, conexionERP)
                If ds.Tables(0).Rows.Count > 0 Then
                    lbl_cheklist.Text = ds.Tables(0).Rows.Count
                    lbl_cheklist.ForeColor = Color.Red
                Else
                    lbl_cheklist.Text = "0"
                    lbl_cheklist.ForeColor = Color.Green
                End If
            Else
                lbl_cheklist.Text = "0"
                lbl_cheklist.Visible = False
                LabelControl7.Visible = False
            End If

        Catch ex As Exception
            Throw New Exception(ex.Message)
        End Try
    End Sub

    Private Sub Consulta_tarjetas_Pend()
        Try
            lbl_tarjetas.Text = "0"
            If _BloqueoTarjetas = "S" Then
                Dim dsT As DataSet
                sql = "SP_AAIDS_BLOQUEO_TARJETAS_PENDIENTES_POR_LINEA '" & Linea_seleccionada & "','" & _TurnoBloq & "' "
                dsT = Consulta_Datos(sql, conexionERP)
                If dsT.Tables(0).Rows.Count > 0 Then
                    lbl_tarjetas.Text = dsT.Tables(0).Rows.Count
                    lbl_tarjetas.ForeColor = Color.Red
                Else
                    lbl_tarjetas.Text = "0"
                    lbl_tarjetas.ForeColor = Color.Green
                End If
            Else
                lbl_tarjetas.Text = "0"
                lbl_tarjetas.Visible = False
                lbl_ttlTarjetas.Visible = False
            End If

        Catch ex As Exception
            Throw New Exception(ex.Message)
        End Try
    End Sub

    Private Sub Consulta_inserciones_pendientes()
        Dim dsInserciones, dsEncintes As DataSet
        Try
            If _BloqueoEncintes = "S" Then
                lbl_encintes.Text = "0"
                sql = "SP_AAIDS_BLOQUEO_ENCINTES_PENDIENTES_POR_LINEA '" & Linea_seleccionada & "','" & _TurnoBloq & "'"
                dsEncintes = Consulta_Datos(sql, conexionERP)
                If dsEncintes.Tables(0).Rows.Count > 0 Then
                    lbl_encintes.Text = dsEncintes.Tables(0).Rows.Count
                    lbl_encintes.ForeColor = Color.Red
                Else
                    lbl_encintes.Text = "0"
                    lbl_encintes.ForeColor = Color.Green
                End If
            Else
                lbl_encintes.Text = "0"
                lbl_encintes.Visible = False
                LabelControl9.Visible = False
            End If

            If _BloqueoInserciones = "S" Then
                lbl_inserciones.Text = "0"
                sql = "SP_AAIDS_BLOQUEO_INSERCIONES_PENDIENTES_POR_LINEA '" & Linea_seleccionada & "','" & _TurnoBloq & "'"
                dsInserciones = Consulta_Datos(sql, conexionERP)
                If dsInserciones.Tables(0).Rows.Count > 0 Then
                    lbl_inserciones.Text = dsInserciones.Tables(0).Rows.Count
                    lbl_inserciones.ForeColor = Color.Red
                Else
                    lbl_inserciones.Text = "0"
                    lbl_inserciones.ForeColor = Color.Green
                End If
            Else
                lbl_inserciones.Text = "0"
                lbl_inserciones.Visible = False
                LabelControl8.Visible = False
            End If
        Catch ex As Exception
            Throw New Exception(ex.Message)
        End Try
    End Sub

    Private Sub Consulta_Rojos_pendientes()
        Dim dsInserciones As DataSet
        Try
            If _BloqueoRojos = "S" Then
                lbl_rojos.Text = "0"
                sql = "SP_AAIDS_BLOQUEO_CONTRAMEDIDAS_PENDIENTES_POR_LINEA '" & Linea_seleccionada & "','" & _TurnoBloq & "'"
                dsInserciones = Consulta_Datos(sql, conexionERP)
                If dsInserciones.Tables(0).Rows.Count > 0 Then
                    lbl_rojos.Text = dsInserciones.Tables(0).Rows.Count
                    lbl_rojos.ForeColor = Color.Red
                Else
                    lbl_rojos.Text = "0"
                    lbl_rojos.ForeColor = Color.Green
                    
                End If


            Else
                lbl_rojos.Text = "0"
                lbl_rojos.Visible = False
                lbl_rojos_dtl.Visible = False

                 
            End If
        Catch ex As Exception
            Throw New Exception(ex.Message)
        End Try
    End Sub

    Private Sub Consulta_AnalisisWeb_pendientes()
        Dim dsw As DataSet
        Try

            lbl_analisisPend.Text = "0"
            sql = "PROC_AAIDS_BLOQUEO_ANALISIS_PENDIENTES_LINEA '" & Linea_seleccionada & "','" & FechaProd.ToShortDateString & "','" & _TurnoBloq & "'"
            dsw = Consulta_Datos(sql, conexionERP)
            If dsw.Tables(0).Rows.Count > 0 Then
                lbl_analisisPend.Text = dsw.Tables(0).Rows.Count
                lbl_analisisPend.ForeColor = Color.Red
            Else
                lbl_analisisPend.Text = "0"
                lbl_analisisPend.ForeColor = Color.Green

            End If


           
        Catch ex As Exception
            Throw New Exception(ex.Message)
        End Try
    End Sub


    Private Sub SimpleButton1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles SimpleButton1.Click
        Dim ds As New DataSet
        Try
            If SimpleButton1.Text = "Desbloquear linea" Then
                
                If lbl_dfct.Text <> "0" Then
                    DevExpress.XtraEditors.XtraMessageBox.Show("La linea tiene una notificacion de rechazo pendiente. Favor de verificar", "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    Exit Sub
                End If

                If lbl_pts_Cambio.Text <> "0" Then
                    DevExpress.XtraEditors.XtraMessageBox.Show("Aun no se completa la formacion de la linea. Favor de verificar", "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    Exit Sub
                End If

                If lbl_Tiempos.Text <> "0" Then
                    DevExpress.XtraEditors.XtraMessageBox.Show("La linea tiene una tiempos muertos sin asignar." & vbCrLf & "Deberá asignarlos para poder desbloquear", "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    Exit Sub
                End If

                If BloqCheckList = "S" Then
                    If lbl_cheklist.Text <> "0" Then
                        DevExpress.XtraEditors.XtraMessageBox.Show("La linea tiene checklist pendientes de registrar." & vbCrLf & "Favor de verificar", "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                        Exit Sub
                    End If
                End If

                If _BloqueoTarjetas = "S" Then
                    If lbl_tarjetas.Text <> "0" Then
                        DevExpress.XtraEditors.XtraMessageBox.Show("La linea tiene tarjetas de rechazo sin liberar." & vbCrLf & "Favor de verificar", "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                        Exit Sub
                    End If
                End If

                If _BloqueoInserciones = "S" Then
                    If lbl_inserciones.Text <> "0" Then
                        DevExpress.XtraEditors.XtraMessageBox.Show("La linea tiene inserciones pendientes." & vbCrLf & "Favor de verificar", "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                        Exit Sub
                    End If

                    If lbl_encintes.Text <> "0" Then
                        DevExpress.XtraEditors.XtraMessageBox.Show("La linea tiene encintes pendientes." & vbCrLf & "Favor de verificar", "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                        Exit Sub
                    End If
                End If

                If _BloqueoRojos = "S" Then
                    If lbl_rojos.Text <> "0" Then
                        DevExpress.XtraEditors.XtraMessageBox.Show("La linea tiene contramedidas de produccion pendientes." & vbCrLf & "Favor de verificar", "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                        Exit Sub
                    End If
                End If

                If lbl_analisisPend.Text <> "0" And lbl_analisisPend.Visible Then ' agregado Abril 2026 
                    DevExpress.XtraEditors.XtraMessageBox.Show("La linea tiene analisis de Tiempo Muerto o IPD pendientes." & vbCrLf & "Favor de verificar", "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    Exit Sub
                End If

            End If

            sql = "SP_OTHERS_DEFECT_ACTIVA_LINEA '" & Linea_seleccionada & "'"
            Executa_Query(sql, conexionERP)

            sql = "insert into ERP_AAIDS_UNLOCKLINE_LOG VALUES ('" & Linea_seleccionada & "',GETDATE())"
            Executa_Query(sql, conexionERP)

            Close()

            ' If LBL_BLOQ.Visible Then
            'If lbl_tarjetas.Visible = True Then
            '    If lbl_tarjetas.Text <> "0" Then
            '        Exit Sub
            '        DevExpress.XtraEditors.XtraMessageBox.Show("La linea tiene operadores que no han realizado las practicas de entrenamiento." & vbCrLf & "Deberán ira a la practica para poder desbloquear", "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            '    End If
            'End If
            ''verifica tiempos--------------------------------------------
            'Consulta_TiemposMuertos_Pend()

            'If lbl_Tiempos.Text = 0 Then

            '    'verifica defectos
            '    sql = String.Format("select * from ERP_QA_ASEG_REINSPECTION_DEFECTREPORT where line_c = '{0}' and status = '1' and datediff(hh, crtd_datetime, getdate()) > 23", Linea_seleccionada)
            '    ds = Consulta_Datos(sql, conexionERP)
            '    If ds.Tables(0).Rows.Count <= 0 Then 'si no tiene defectos
            '        'verifica puntos de cambio

            '        Dim turno As String

            '        If FechaProd.Hour > 6 And FechaProd.Hour < 17 Then
            '            turno = "1"
            '        Else
            '            turno = "2"
            '        End If
            '        sql = "SP_AAIDS_MONITOR_CHANGE_POINTS_PEND '" & Linea_seleccionada & "','" & FechaProd.ToShortDateString & "','" & turno & "'"
            '        If Existe_Dato(sql, conexionERP) Then ' si aun tiene pendientes
            '            DevExpress.XtraEditors.XtraMessageBox.Show("Aun no se completa la formacion de la linea. Favor de verificar", "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            '        Else
            '            If BloqCheckList = "S" Then
            '                If FechaProd.Hour < 6 Then
            '                    turno = "3"
            '                End If
            '                sql = "SP_AAIDS_CHECKLIST_PENDIENTES_POR_LINEA '" & Linea_seleccionada & "','" & FechaProd.ToShortDateString & "','" & turno & "'"
            '                If Existe_Dato(sql, conexionERP) Then ' si aun tiene pendientes
            '                    DevExpress.XtraEditors.XtraMessageBox.Show("Linea tiene checklist pendientes de registrar." & vbCrLf & "Favor de verificar", "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            '                Else
            '                    sql = "SP_OTHERS_DEFECT_ACTIVA_LINEA '" & Linea_seleccionada & "'"
            '                    Executa_Query(sql, conexionERP)

            '                    sql = "insert into ERP_AAIDS_UNLOCKLINE_LOG VALUES ('" & Linea_seleccionada & "',GETDATE())"
            '                    Executa_Query(sql, conexionERP)

            '                    Close()
            '                End If
            '            Else

            '                If _BloqueoTarjetas = "S" Then
            '                    If FechaProd.Hour < 6 Then
            '                        turno = "3"
            '                    End If

            '                    sql = ""
            '                    If Existe_Dato(sql, conexionERP) Then 'valida si aun tiene rechazos pendientes de liberar 
            '                        DevExpress.XtraEditors.XtraMessageBox.Show("Linea tiene tarjetas de rechazo pendientes de liberar." & vbCrLf & "Favor de confirmar", "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Warning)

            '                    Else ' si ya no tiene pendientes libera la linea
            '                        sql = "SP_OTHERS_DEFECT_ACTIVA_LINEA '" & Linea_seleccionada & "'"
            '                        Executa_Query(sql, conexionERP)

            '                        sql = "insert into ERP_AAIDS_UNLOCKLINE_LOG VALUES ('" & Linea_seleccionada & "',GETDATE())"
            '                        Executa_Query(sql, conexionERP)

            '                        Close()
            '                    End If


            '                Else

            '                    sql = "SP_OTHERS_DEFECT_ACTIVA_LINEA '" & Linea_seleccionada & "'"
            '                    Executa_Query(sql, conexionERP)

            '                    sql = "insert into ERP_AAIDS_UNLOCKLINE_LOG VALUES ('" & Linea_seleccionada & "',GETDATE())"
            '                    Executa_Query(sql, conexionERP)

            '                    Close()
            '                End If


            '            End If


            '        End If

            '    Else
            '        DevExpress.XtraEditors.XtraMessageBox.Show("La linea tiene una notificacion de rechazo pendiente. Favor de verificar", "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            '    End If

            'Else
            '    DevExpress.XtraEditors.XtraMessageBox.Show("La linea tiene una tiempos muertos sin asignar." & vbCrLf & "Deberá asignarlos para poder desbloquear", "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            'End If

            'End If

        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub aaids_monitor_unlock_line_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Dim query, linea_actual As String

        Try
            BloqCheckList = Consulta_Dato("Select Valor from ERP_AAIDS_SETTINGS where parametro = 'BloqueoCheckList'", conexionERP)
            _BloqueoTarjetas = Consulta_Dato("Select Valor from ERP_AAIDS_SETTINGS where parametro = 'BloqueoTarjetas'", conexionERP)
            _BloqueoInserciones = Consulta_Dato("Select Valor from ERP_AAIDS_SETTINGS where parametro = 'BloqueInserciones'", conexionERP)
            _BloqueoEncintes = Consulta_Dato("Select Valor from ERP_AAIDS_SETTINGS where parametro = 'BloqueoEncintes'", conexionERP)
            _BloqueoRojos = Consulta_Dato("Select Valor from ERP_AAIDS_SETTINGS where parametro = 'BloqueoRojosProd'", conexionERP)

            FechaProd = Consulta_Dato("select getdate()", conexionERP)
            CargaLineas()

            LabelControl_titulo.Text = "Modulo para desbloqueo de linea (T" & _TurnoBloq.ToString & ")"

            If FechaProd.Hour < 7 Then
                FechaProd = FechaProd.AddDays(-1)
            End If

            lbl_Fecha.Text = "Fecha Prod: " & FechaProd.ToShortDateString

            ' If Configuration.ConfigurationManager.AppSettings("aaids_practicas_etto").ToUpper = "N" Then

            LabelControl6.Visible = False
            '  End If

            

            If _TurnoBloq = 1 Then
                If Now.Hour < 10 Then
                    lbl_analisisPend.Visible = False
                    lbl_descAnalisis.Visible = False
                End If
            Else
                If Now.Hour < 20 Then
                    lbl_analisisPend.Visible = False
                    lbl_descAnalisis.Visible = False
                End If
            End If
          

            If lu_linea.Text = "" Then
                DevExpress.XtraEditors.XtraMessageBox.Show("Linea sin asistencias en los ultimos 60 dias. Favor de verificar", "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End If

        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub SimpleButton2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles SimpleButton2.Click
        lu_linea.Enabled = True
    End Sub

    Private Sub lu_linea_EditValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles lu_linea.EditValueChanged
        Try
            Linea_seleccionada = lu_linea.Text.Split("-")(0)
            If conexionERP <> "" Then
                te_pass.Visible = False
                te_pass.Text = ""
                Consulta_Defectos_Pend()
                Consulta_Puntos_Cambio_pend()
                ' Consulta_Practica_WP050_Pend()
                Consulta_Checklist_Pend()
                Consulta_TiemposMuertos_Pend()
                Consulta_tarjetas_Pend()
                Consulta_inserciones_pendientes()
                Consulta_Rojos_pendientes()
                Consulta_AnalisisWeb_pendientes()

                lu_linea.Enabled = False

                sql = "SELECT * FROM  GACS_massy_sch WHERE LINE_C = '" & Linea_seleccionada & "' "
                If Existe_Dato(sql, conexionERP) Then
                    LBL_BLOQ.Visible = True

                End If
            End If
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try

    End Sub

    Private Sub btn_Actualizar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_Actualizar.Click
        Dim query, linea_actual As String
        Try
            Me.Cursor = Cursors.WaitCursor

            FechaProd = Consulta_Dato("SELECT GETDATE()", conexionERP)
            CargaLineas()

         

            If FechaProd.Hour < 7 Then
                FechaProd = FechaProd.AddDays(-1)
            End If

            lbl_Fecha.Text = "Fecha Prod: " & FechaProd.ToShortDateString

            ' If Configuration.ConfigurationManager.AppSettings("aaids_practicas_etto").ToUpper = "N" Then

            LabelControl6.Visible = False
            '  End If

            Consulta_Defectos_Pend()
            Consulta_Puntos_Cambio_pend()
            Consulta_TiemposMuertos_Pend()
            Consulta_Checklist_Pend()
            Consulta_tarjetas_Pend()
            Consulta_inserciones_pendientes()
            Consulta_Rojos_pendientes()
            Consulta_AnalisisWeb_pendientes()

            If lu_linea.Text = "" Then
                DevExpress.XtraEditors.XtraMessageBox.Show("Linea sin registros en los ultimos 60 dias. Favor de verificar", "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End If
            Me.Cursor = Cursors.Default
        Catch ex As Exception
            Me.Cursor = Cursors.Default
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub LabelControl1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles LabelControl1.Click
        Try
            If lbl_dfct.ForeColor = Color.Red Then
                sql = String.Format("select * from ERP_QA_ASEG_REINSPECTION_DEFECTREPORT where line_c = '{0}' and status = '1' and datediff(hh, crtd_datetime,  getdate()) > 23   ", Linea_seleccionada)
                Dim FRM_DTL As New aaids_monitor_lockline_dtl
                FRM_DTL.Tipo = " [Rechazos pendientes]"
                FRM_DTL.sql = sql
                FRM_DTL.ShowDialog()
            End If

        Catch ex As Exception
            Me.Cursor = Cursors.Default
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
       
    End Sub

    Private Sub LabelControl2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles LabelControl2.Click
        Try
            If lbl_pts_Cambio.ForeColor = Color.Red Then
                sql = " SP_AAIDS_MONITOR_CHANGE_POINTS_PEND '" & Linea_seleccionada & "','" & FechaProd.ToShortDateString & "','" & _TurnoBloq & "'"
                Dim FRM_DTL As New aaids_monitor_lockline_dtl
                FRM_DTL.Tipo = " [Puntos de cambio pendientes]"
                FRM_DTL.sql = sql
                FRM_DTL.ShowDialog()
            End If
        Catch ex As Exception
            Me.Cursor = Cursors.Default
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub LabelControl4_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles LabelControl4.Click
        Try
            If lbl_Tiempos.ForeColor = Color.Red Then
                If _TurnoBloq = "1" Then
                    sql = "select  '' Estacion, '' as Motivo, isnull(down_time, 0) as TpoMuerto, convert(char(25), down_time_start, 120)as HoraInicio, convert(char(25), down_time_end, 120)as HoraFin FROM ERP_AAIDS_DOWNTIME where line_c = '" & Linea_seleccionada & "' " & _
                    "and department = '' and down_time_start between convert(char(15), getdate(), 101) + ' 07:00' and convert(char(15), getdate(), 101) + ' 16:59' order by crtd_datetime"
                Else
                    If FechaProd.Hour > 16 Then ' segundo turno despues de las 5pm
                        sql = "select  '' Estacion, '' as Motivo, isnull(down_time, 0) as TpoMuerto, convert(char(25), down_time_start, 120)as HoraInicio, convert(char(25), down_time_end, 120)as HoraFin FROM ERP_AAIDS_DOWNTIME where line_c = '" & Linea_seleccionada & "' " & _
                        " and department = '' and down_time_start between convert(char(15), getdate(), 101) + ' 16:59' and convert(char(15), dateadd(dd, 1, getdate()), 101) + ' 02:30' order by crtd_datetime"
                    Else 'segundo turno al dia siguiente 1 o 2 am
                        sql = "select '' Estacion,  '' as Motivo, isnull(down_time, 0) as TpoMuerto, convert(char(25), down_time_start, 120)as HoraInicio, convert(char(25), down_time_end, 120)as HoraFin FROM ERP_AAIDS_DOWNTIME where line_c = '" & Linea_seleccionada & "' " & _
                        " and department = '' and down_time_start between convert(char(15), dateadd(dd, -1, getdate()), 101) + ' 16:59' and convert(char(15), getdate(), 101) + ' 02:30' order by crtd_datetime"
                    End If
                End If

                Dim FRM_DTL As New aaids_monitor_lockline_dtl
                FRM_DTL.Tipo = " [Tiempos muertos pendientes]"
                FRM_DTL.sql = sql
                FRM_DTL.ShowDialog()
            End If
        Catch ex As Exception
            Me.Cursor = Cursors.Default
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub LabelControl7_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles LabelControl7.Click
        Try
            If lbl_cheklist.ForeColor = Color.Red Then
                If _TurnoBloq = "1" Then
                    sql = "SP_AAIDS_CHECKLIST_PENDIENTES_POR_LINEA '" & Linea_seleccionada & "','" & FechaProd & "','1' "
                Else
                    If FechaProd.Hour > 16 Then ' segundo turno despues de las 5pm
                        sql = "SP_AAIDS_CHECKLIST_PENDIENTES_POR_LINEA '" & Linea_seleccionada & "','" & FechaProd & "','2' "
                    Else 'segundo turno al dia siguiente 1 o 2 am
                        sql = "SP_AAIDS_CHECKLIST_PENDIENTES_POR_LINEA '" & Linea_seleccionada & "','" & FechaProd & "','3' "
                    End If
                End If

                Dim FRM_DTL As New aaids_monitor_lockline_dtl
                FRM_DTL.Tipo = " [Checklist pendientes]"
                FRM_DTL.sql = sql
                FRM_DTL.ShowDialog()
            End If
        Catch ex As Exception
            Me.Cursor = Cursors.Default
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub lbl_ttlTarjetas_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles lbl_ttlTarjetas.Click
        Try
            If lbl_tarjetas.ForeColor = Color.Red Then
                sql = "SP_AAIDS_BLOQUEO_TARJETAS_PENDIENTES_POR_LINEA '" & Linea_seleccionada & "','" & _TurnoBloq & "' "
                Dim FRM_DTL As New aaids_monitor_lockline_dtl
                FRM_DTL.Tipo = " [Tarjetas de rechazo pendientes]"
                FRM_DTL.sql = sql
                FRM_DTL.ShowDialog()
            End If
        Catch ex As Exception
            Me.Cursor = Cursors.Default
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub LabelControl8_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles LabelControl8.Click
        Try
            If lbl_inserciones.ForeColor = Color.Red Then
                sql = "SP_AAIDS_BLOQUEO_INSERCIONES_PENDIENTES_POR_LINEA '" & Linea_seleccionada & "','" & _TurnoBloq & "'"
                Dim FRM_DTL As New aaids_monitor_lockline_dtl
                FRM_DTL.Tipo = " [Metodos insercion pendientes]"
                FRM_DTL.sql = sql
                FRM_DTL.ShowDialog()
            End If
        Catch ex As Exception
            Me.Cursor = Cursors.Default
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub LabelControl9_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles LabelControl9.Click
        Try
            If lbl_encintes.ForeColor = Color.Red Then
                sql = "SP_AAIDS_BLOQUEO_ENCINTES_PENDIENTES_POR_LINEA '" & Linea_seleccionada & "','" & _TurnoBloq & "'"

                Dim FRM_DTL As New aaids_monitor_lockline_dtl
                FRM_DTL.Tipo = " [Metodos encinte pendientes]"
                FRM_DTL.sql = sql
                FRM_DTL.ShowDialog()
            End If
        Catch ex As Exception
            Me.Cursor = Cursors.Default
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub lbl_rojos_dtl_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles lbl_rojos_dtl.Click
        Try
            If lbl_rojos.ForeColor = Color.Red Then
                sql = "SP_AAIDS_BLOQUEO_CONTRAMEDIDAS_PENDIENTES_POR_LINEA '" & Linea_seleccionada & "','" & _TurnoBloq & "'"

                Dim FRM_DTL As New aaids_monitor_lockline_dtl
                FRM_DTL.Tipo = " [Contramedidas produccion por hora]"
                FRM_DTL.sql = sql
                FRM_DTL.ShowDialog()
            End If
        Catch ex As Exception
            Me.Cursor = Cursors.Default
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub LBL_BLOQ_DoubleClick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles LBL_BLOQ.DoubleClick
        Try
            If te_pass.Visible = False Then
                te_pass.Visible = True
                te_pass.BackColor = Color.PaleGreen
            Else
                te_pass.Visible = False
            End If
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)

        End Try
    End Sub

    Private Sub te_pass_KeyPress(ByVal sender As System.Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles te_pass.KeyPress
        Try
            If e.KeyChar = Chr(13) Then

                sql = "SELECT DESCRIPCION FROM  ERP_AAIDS_SETTINGS WHERE PARAMETRO = 'ClaveISDesbloqueo' AND VALOR = '" & te_pass.Text.ToUpper.Trim & "'"
                If Existe_Dato(sql, conexionERP) Then
                    te_pass.Text = ""
                    te_pass.BackColor = Color.PaleGreen
                    SimpleButton1.Text = "Desbloqueo Esp"
                    sql = "insert into ERP_AAIDS_UNLOCKLINE_LOG VALUES ('E" & Linea_seleccionada & "',GETDATE())"
                    Executa_Query(sql, conexionERP)
                Else
                    SimpleButton1.Text = "Desbloquear linea"
                    te_pass.BackColor = Color.Red
                    te_pass.Text = ""

                End If
            End If
        Catch ex As Exception

        End Try
    End Sub

    Private Sub lbl_descAnalisis_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles lbl_descAnalisis.Click
        Try
            If lbl_analisisPend.ForeColor = Color.Red Then
                sql = "PROC_AAIDS_BLOQUEO_ANALISIS_PENDIENTES_LINEA '" & Linea_seleccionada & "','" & FechaProd.ToShortDateString & "','" & _TurnoBloq & "'"

                Dim FRM_DTL As New aaids_monitor_lockline_dtl
                FRM_DTL.Tipo = " [Analisis Tiempo Muerto / IPD]"
                FRM_DTL.sql = sql
                FRM_DTL.ShowDialog()
            End If
        Catch ex As Exception
            Me.Cursor = Cursors.Default
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub
End Class