Option Strict Off
Option Explicit On

Public Class aaids_monitor_downtime
    Public Declare Function Inp Lib "inpout32.dll" Alias "Inp32" (ByVal PortAddress As Short) As Short
    Public Declare Sub Out Lib "inpout32.dll" Alias "Out32" (ByVal PortAddress As Short, ByVal Value As Short)
    Dim var_tpo_muerto_segundos, var_tpo_muerto_minutos, var_tpo_muerto_horas As Int32
    Dim var_fecha_inicio_trabajo, var_inicio_turno As Date
    Dim var_color As Color
    Dim var_color_contador As Int32
    Dim var_bandera_cerrar As Boolean
    Dim _NOpuede_Cerrar As Boolean

    Dim contador As Int16
    Dim NoReloj As String


    Public Sub MuestraForma()
        Me.Show()
    End Sub

    Private Sub aaids_monitor_downtime_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Try
            var_color = BackColor
            _var_downtime_reasons = False
            var_color_contador = 1
            contador = 1
            NoReloj = ""
            var_bandera_cerrar = False
            _NOpuede_Cerrar = False
            SerialPort1.PortName = Configuration.ConfigurationManager.AppSettings("aaids_monitor_port")

            lbl_lineMst.Text = _var_monitor_lineMASTER & " - " & _var_monitor_line_nmMASTER

            If SerialPort1.IsOpen Then
                DevExpress.XtraEditors.XtraMessageBox.Show("El puerto ya se encuentra abierto. Favor de verificar", "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Application.Exit()
                Exit Sub
            Else
                SerialPort1.Open()
                SerialPort1.DtrEnable = True
            End If
            Timer_reloj.Enabled = True
            Timer1.Enabled = True
            sql = "select * from ERP_AAIDS_DOWNTIME_TIME where line_c = '" & _var_monitor_lineMASTER & "' and init_downtime is not null"
            If Existe_Dato(sql, conexionERP) = False Then
                sql = "update ERP_AAIDS_DOWNTIME_TIME set init_downtime = getdate(),End_Downtime = NULL, status = '1' where line_c = '" & _var_monitor_lineMASTER & "'"
                Executa_Query(sql, conexionERP)
                '********
                sql = " INSERT INTO  [ERP_AAIDS_DOWNTIME_TIME_TEST]   VALUES ('" & _var_monitor_lineMASTER & "',GETDATE())"
                '  Executa_Query(sql, conexionERP)

            Else

            End If
            TB_depto1.Focus()
            sql = "select getdate()"
            var_fecha_inicio_trabajo = Consulta_Dato(sql, conexionERP)
            If var_fecha_inicio_trabajo.Hour > 16 Then 'turno 2
                var_inicio_turno = New DateTime(var_fecha_inicio_trabajo.Year, var_fecha_inicio_trabajo.Month, var_fecha_inicio_trabajo.Day, 17, 0, 0)
            Else
                If var_fecha_inicio_trabajo.Hour < 7 Then 'turno 2 dia siguiente
                    Dim dAyer As DateTime = DateAdd(DateInterval.Day, -1, var_fecha_inicio_trabajo)
                    var_inicio_turno = New DateTime(dAyer.Year, dAyer.Month, dAyer.Day, 17, 0, 0)
                Else 'turno 1
                    var_inicio_turno = New DateTime(var_fecha_inicio_trabajo.Year, var_fecha_inicio_trabajo.Month, var_fecha_inicio_trabajo.Day, 7, 0, 0)

                End If
            End If

        Catch ex As Exception
            Cursor = Cursors.Default
            Timer_reloj.Enabled = False
            Timer_inicia_segundo.Enabled = False
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Timer_reloj.Enabled = True
            Timer_inicia_segundo.Enabled = True
        End Try
    End Sub

    Private Sub Btn_tpo_muerto_working_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Btn_tpo_muerto_working.Click
        Try
            sql = "update ERP_AAIDS_DOWNTIME_TIME set status = 2 where line_c = '" & _var_monitor_lineMASTER & "' and status = '1'"
            Executa_Query(sql, conexionERP)
            sql = "select getdate()"
            var_fecha_inicio_trabajo = Consulta_Dato(sql, conexionERP)
            If var_fecha_inicio_trabajo.Hour > 16 Then 'turno 2
                var_inicio_turno = New DateTime(var_fecha_inicio_trabajo.Year, var_fecha_inicio_trabajo.Month, var_fecha_inicio_trabajo.Day, 17, 0, 0)
            Else
                If var_fecha_inicio_trabajo.Hour < 7 Then 'turno 2 dia siguiente
                    Dim dAyer As DateTime = DateAdd(DateInterval.Day, -1, var_fecha_inicio_trabajo)
                    var_inicio_turno = New DateTime(dAyer.Year, dAyer.Month, dAyer.Day, 17, 0, 0)
                Else 'turno 1
                    var_inicio_turno = New DateTime(var_fecha_inicio_trabajo.Year, var_fecha_inicio_trabajo.Month, var_fecha_inicio_trabajo.Day, 7, 0, 0)

                End If
            End If

        Catch ex As Exception
            Cursor = Cursors.Default
            Timer_reloj.Enabled = False
            Timer_inicia_segundo.Enabled = False
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Timer_reloj.Enabled = True
            Timer_inicia_segundo.Enabled = True
        End Try
    End Sub

    Private Sub TB_depto1_KeyPress(ByVal sender As System.Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles TB_depto1.KeyPress
        Try
            If e.KeyChar = Chr(13) Then
                If TB_depto1.Text.Substring(TB_depto1.Text.Length - 1, 1) = "a" Or TB_depto1.Text.Substring(TB_depto1.Text.Length - 1, 1) = "A" Then
                    TB_depto1.Text = TB_depto1.Text.Substring(0, TB_depto1.Text.Length - 1)
                End If
                sql = "select rtrim(ltrim(operator_nm)) + ' - ' + rtrim(ltrim(department)) from ERP_AAIDS_DOWNTIME_OPERATOR where operator_no = '" & TB_depto1.Text & "'"
                If Existe_Dato(sql, conexionERP) Then
                    Lbl_nombre1.Text = Consulta_Dato(sql, conexionERP)
                    _var_monitor_department = Lbl_nombre1.Text.Split("-").GetValue(1).ToString.Trim
                    NoReloj = TB_depto1.Text
                Else
                    sql = " SP_AAIDS_CONSULTA_DEPARTAMENTO_TRESS '" & Convert.ToInt64(TB_depto1.Text) & "' "
                    If Existe_Dato(sql, conexionERP) Then
                        Lbl_nombre1.Text = Consulta_Dato(sql, conexionERP)
                        _var_monitor_department = Lbl_nombre1.Text.Split("-").GetValue(1).ToString.Trim
                        NoReloj = TB_depto1.Text
                    Else
                        DevExpress.XtraEditors.XtraMessageBox.Show("Numero de empleado no existe. Favor de verificar", "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
                        TB_depto1.Text = ""
                        Exit Sub
                    End If
                End If
                sql = "select * from  ERP_AAIDS_DOWNTIME_REASONS where department = '" & _var_monitor_department & "'"
                If Existe_Dato(sql, conexionERP) = False Then
                    DevExpress.XtraEditors.XtraMessageBox.Show("No existen motivos cargados a este departamento", "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    TB_depto1.Text = ""
                    Exit Sub
                End If
                Dim forma As New aaids_monitor_downtime_reasons
                forma.ShowDialog()
                If _var_downtime_reasons Then
                    RegistraTMuerto()
                    Timer_flash.Enabled = False
                    Timer_reloj.Enabled = False
                    Timer_inicia_segundo.Enabled = False
                    SerialPort1.Close()
                    var_bandera_cerrar = True
                    _NOpuede_Cerrar = False
                    Close()
                Else
                    TB_depto1.Text = ""
                    Lbl_nombre1.Text = ""
                    TB_depto1.Focus()
                    Exit Sub
                End If
            End If
        Catch ex As Exception
            Cursor = Cursors.Default
            Timer_reloj.Enabled = False
            Timer_inicia_segundo.Enabled = False
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Timer_reloj.Enabled = True
            Timer_inicia_segundo.Enabled = True
        End Try
    End Sub

    Public Sub RegistraTMuerto()
        Try
            Dim ds As New DataSet
            Dim minutos As Decimal
            Dim fecha_ini, fecha_fin As Date
            Dim motivo1 As String = ""
            Dim motivo2 As String = ""
            Dim motivo3 As String = ""
            Dim motivo4 As String = ""
            Dim motivo5 As String = ""
            sql = "select init_downtime from erp_aaids_downtime_time where line_c = '" & _var_monitor_lineMASTER & "' and init_downtime is not null"
            If Existe_Dato(sql, conexionERP) = False Then
                Exit Sub
            Else
                '  Me.Close()
            End If
            sql = "select isnull(init_downtime, getdate()) from ERP_AAIDS_DOWNTIME_TIME where line_c = '" & _var_monitor_lineMASTER & "'"
            fecha_ini = Consulta_Dato(sql, conexionERP)
            sql = "select isnull(end_downtime, getdate()) from ERP_AAIDS_DOWNTIME_TIME where line_c = '" & _var_monitor_lineMASTER & "'"
            fecha_fin = Consulta_Dato(sql, conexionERP)
            sql = "select datediff(ss, isnull(init_downtime, getdate()), isnull(end_downtime, getdate()))  from ERP_AAIDS_DOWNTIME_TIME where line_c = '" & _var_monitor_lineMASTER & "'"
            minutos = Convert.ToInt32(Consulta_Dato(sql, conexionERP)) / 60
            sql = "SELECT * FROM ERP_AAIDS_DOWNTIME_TMP WHERE Line_c = '" & _var_monitor_lineMASTER & "' AND Department = '" & _var_monitor_department & "'"
            ds = Consulta_Datos(sql, conexionERP)
            Select Case ds.Tables(0).Rows.Count
                Case 1
                    motivo1 = ds.Tables(0).Rows(0)("Reason").ToString.Trim
                Case 2
                    motivo1 = ds.Tables(0).Rows(0)("Reason").ToString.Trim
                    motivo2 = ds.Tables(0).Rows(1)("Reason").ToString.Trim
                Case 3
                    motivo1 = ds.Tables(0).Rows(0)("Reason").ToString.Trim
                    motivo2 = ds.Tables(0).Rows(1)("Reason").ToString.Trim
                    motivo3 = ds.Tables(0).Rows(2)("Reason").ToString.Trim
                Case 4
                    motivo1 = ds.Tables(0).Rows(0)("Reason").ToString.Trim
                    motivo2 = ds.Tables(0).Rows(1)("Reason").ToString.Trim
                    motivo3 = ds.Tables(0).Rows(2)("Reason").ToString.Trim
                    motivo4 = ds.Tables(0).Rows(3)("Reason").ToString.Trim
                Case 5
                    motivo1 = ds.Tables(0).Rows(0)("Reason").ToString.Trim
                    motivo2 = ds.Tables(0).Rows(1)("Reason").ToString.Trim
                    motivo3 = ds.Tables(0).Rows(2)("Reason").ToString.Trim
                    motivo4 = ds.Tables(0).Rows(3)("Reason").ToString.Trim
                    motivo5 = ds.Tables(0).Rows(4)("Reason").ToString.Trim
            End Select

            'sql = "select  * from insp_res where line_c = '" & _var_monitor_lineMASTER & "' and insp_dt > '" & var_inicio_turno & "'"
            'If Existe_Dato(sql, conexionGACS) Then
            sql = "insert into   ERP_AAIDS_DOWNTIME values('" & _var_monitor_lineMASTER & "','" & _var_monitor_department & "','" & fecha_ini & "','" & fecha_fin & "','" & var_fecha_inicio_trabajo & "'," & _
                minutos & ",'" & motivo1 & "','" & motivo2 & "','" & motivo3 & "','" & motivo4 & "','" & _var_downtime_station & "','" & NoReloj & "',getdate())"
            Executa_Query(sql, conexionERP)
            '  End If
            sql = "update ERP_AAIDS_DOWNTIME_TIME set init_downtime = null, end_downtime = null, status = 0, department = null where line_c = '" & _var_monitor_lineMASTER & "'"
            Executa_Query(sql, conexionERP)
            '  DigitalGauge1.Text = "00:00:00"
            var_bandera_cerrar = False
            _NOpuede_Cerrar = False
            TB_depto1.Text = ""
            _var_downtime_station = ""
        Catch ex As Exception
            Throw New Exception(ex.Message)
        End Try
     
    End Sub

    Public Sub RegistraTiempoMuertoSinAsignar()
        Try
            Dim ds As New DataSet
            Dim minutos As Decimal
            Dim fecha_ini, fecha_fin As Date

            sql = "select init_downtime from erp_aaids_downtime_time where line_c = '" & _var_monitor_lineMASTER & "' and init_downtime is not null"
            If Existe_Dato(sql, conexionERP) = False Then
                Exit Sub
            Else
                '  Me.Close()
            End If
            sql = "select isnull(init_downtime, getdate()) from ERP_AAIDS_DOWNTIME_TIME where line_c = '" & _var_monitor_lineMASTER & "'"
            fecha_ini = Consulta_Dato(sql, conexionERP)
            sql = "select isnull(end_downtime, getdate()) from ERP_AAIDS_DOWNTIME_TIME where line_c = '" & _var_monitor_lineMASTER & "'"
            fecha_fin = Consulta_Dato(sql, conexionERP)
            sql = "select datediff(ss, isnull(init_downtime, getdate()), isnull(end_downtime, getdate()))  from ERP_AAIDS_DOWNTIME_TIME where line_c = '" & _var_monitor_lineMASTER & "'"
            minutos = Convert.ToInt32(Consulta_Dato(sql, conexionERP)) / 60



            'sql = "select  * from insp_res where line_c = '" & _var_monitor_lineMASTER & "' and insp_dt > '" & var_inicio_turno & "'"
            'If Existe_Dato(sql, conexionGACS) Then
            sql = "insert into   ERP_AAIDS_DOWNTIME values('" & _var_monitor_lineMASTER & "','','" & fecha_ini & "','" & fecha_fin & "','" & var_fecha_inicio_trabajo & "'," & _
                minutos & ",'','','','','','0',getdate())"
            Executa_Query(sql, conexionERP)
            '  End If
            sql = "update ERP_AAIDS_DOWNTIME_TIME set init_downtime = null, end_downtime = null, status = 0, department = null where line_c = '" & _var_monitor_lineMASTER & "'"
            Executa_Query(sql, conexionERP)
            '  DigitalGauge1.Text = "00:00:00"
            var_bandera_cerrar = True
            _NOpuede_Cerrar = False
            TB_depto1.Text = ""
            _var_downtime_station = ""

        Catch ex As Exception
            Throw New Exception(ex.Message)
        End Try

    End Sub

    Private Sub Timer_reloj_Tick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Timer_reloj.Tick
        Dim valor As String
        Try
            contador += 1
            var_tpo_muerto_segundos += 1
            If var_tpo_muerto_segundos >= 60 Then
                var_tpo_muerto_segundos = 0
                var_tpo_muerto_minutos += 1
                If var_tpo_muerto_minutos >= 60 Then
                    var_tpo_muerto_minutos = 0
                    var_tpo_muerto_horas += 1
                End If
            End If
            If BackColor = var_color Then
                BackColor = Color.Yellow
            Else
                BackColor = var_color
            End If
            'Dim bandera As Boolean = True
            'If contador = 12 Then
            '    bandera = False
            'End If
            If SerialPort1.CDHolding = False Then
                'If bandera = False Then
                If var_tpo_muerto_horas = 0 And var_tpo_muerto_minutos = 0 And var_tpo_muerto_segundos <= _var_monitor_segundos_tm Then
                    var_tpo_muerto_horas = 0
                    var_tpo_muerto_minutos = 0
                    var_tpo_muerto_segundos = 0
                    sql = "update ERP_AAIDS_DOWNTIME_TIME set init_downtime = null, end_downtime = null, status = 0, department = null where line_c = '" & _var_monitor_lineMASTER & "'"
                    Executa_Query(sql, conexionERP)
                    Timer_reloj.Enabled = False
                    SerialPort1.Close()
                    var_bandera_cerrar = True
                    _NOpuede_Cerrar = False
                    Close()
                    Exit Sub
                End If
                sql = "update ERP_AAIDS_DOWNTIME_TIME set end_downtime = getdate() where line_c = '" & _var_monitor_lineMASTER & "' and init_downtime is not null"
                Executa_Query(sql, conexionERP)
                Timer_reloj.Enabled = False
                'Timer_flash.Enabled = True
                Timer_inicia_segundo.Enabled = True
                TB_depto1.Enabled = True
                BackColor = Color.Yellow


                'ControlBox = True
                TB_depto1.Focus()
                'nuevo metodo para guardar tiempo muerto y cerrar pantalla 
                Timer_flash.Enabled = False
                Timer_reloj.Enabled = False
                Timer_inicia_segundo.Enabled = False
                SerialPort1.Close()
                var_bandera_cerrar = True
                _NOpuede_Cerrar = False


                RegistraTiempoMuertoSinAsignar()
                Close()
                Exit Sub
            Else
                _NOpuede_Cerrar = True
            End If
            DigitalGauge1.Text = String.Format("{0}:{1}:{2}", Format(var_tpo_muerto_horas, "00"), Format(var_tpo_muerto_minutos, "00"), Format(var_tpo_muerto_segundos, "00"))
        Catch ex As Exception
            Cursor = Cursors.Default
            Timer_reloj.Enabled = False
            Timer_inicia_segundo.Enabled = False
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Timer_reloj.Enabled = True
            Timer_inicia_segundo.Enabled = True
        End Try
    End Sub

    Private Sub Timer_flash_Tick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Timer_flash.Tick
        Try
            If var_color_contador = 1 Then
                BackColor = var_color
                var_color_contador = 0
            Else
                BackColor = Color.Red
                var_color_contador = 1
            End If
        Catch ex As Exception
            Cursor = Cursors.Default
            Timer_reloj.Enabled = False
            Timer_inicia_segundo.Enabled = False
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Timer_reloj.Enabled = True
            Timer_inicia_segundo.Enabled = True
        End Try

    End Sub

    Private Sub Timer_inicia_segundo_Tick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Timer_inicia_segundo.Tick

        Try
            'valor = Inp(&H379S)
            If SerialPort1.CDHolding Then
                '*''*'*'*'*'*'*'*'*'*'*'*'*'*'*''*''*'*'*'*'*'*'*'*'*'*'*'*'*'*''*''*'*'*'*'*'*'*'*'*'*'*'*'*'*'
                Dim valor As String
                Dim fecha_ini, fecha_fin As Date
                Dim minutos As Decimal
                '*''*'*'*'*'*'*'*'*'*'*'*'*'*'*''*''*'*'*'*'*'*'*'*'*'*'*'*'*'*''*''*'*'*'*'*'*'*'*'*'*'*'*'*'*'

                Timer_inicia_segundo.Enabled = False
                DigitalGauge1.Text = "00:00:00"
                var_tpo_muerto_horas = 0
                var_tpo_muerto_minutos = 0
                var_tpo_muerto_segundos = 0
                sql = "select isnull(init_downtime, getdate()) from ERP_AAIDS_DOWNTIME_TIME where line_c = '" & _var_monitor_lineMASTER & "'"
                fecha_ini = Consulta_Dato(sql, conexionERP)
                sql = "select isnull(end_downtime, getdate()) from ERP_AAIDS_DOWNTIME_TIME where line_c = '" & _var_monitor_lineMASTER & "'"
                fecha_fin = Consulta_Dato(sql, conexionERP)
                sql = String.Format("select datediff(ss, isnull(init_downtime, getdate()), isnull(end_downtime, getdate())) from ERP_AAIDS_DOWNTIME_TIME where line_c = '{0}'", _var_monitor_lineMASTER)
                minutos = Convert.ToInt32(Consulta_Dato(sql, conexionERP)) / 60

                sql = "update ERP_AAIDS_DOWNTIME_TIME set init_downtime = getdate(), end_downtime = null, status = 1, department = null where line_c = '" & _var_monitor_lineMASTER & "'"
                Executa_Query(sql, conexionERP)
                '******
                sql = " INSERT INTO  [ERP_AAIDS_DOWNTIME_TIME_TEST]   VALUES ('" & _var_monitor_lineMASTER & "',GETDATE())"
                '*' Executa_Query(sql, conexionERP)

                If minutos > (_var_monitor_segundos_tm / 60) Then
                    '  sql = "select  * from insp_res where line_c = '" & _var_monitor_lineMASTER & "' and insp_dt > '" & var_inicio_turno & "'"
                    '  If Existe_Dato(sql, conexionGACS) Then ' valida que la linea tiene piezas registradas en el turno
                    sql = "insert into   ERP_AAIDS_DOWNTIME values('" & _var_monitor_lineMASTER & "','','" & fecha_ini & "','" & fecha_fin & "',NULL," & _
                    minutos & ",'','','','','','',getdate())"
                    Executa_Query(sql, conexionERP)
                    ' End If
                End If
                GaugeControl1.BackColor = Color.Transparent
                ControlBox = False
                Timer_reloj.Enabled = True
                Timer_flash.Enabled = False
                TB_depto1.Enabled = False
            End If
        Catch ex As Exception
            Cursor = Cursors.Default
            Timer_reloj.Enabled = False
            Timer_inicia_segundo.Enabled = False
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Timer_reloj.Enabled = True
            Timer_inicia_segundo.Enabled = True
        End Try
    End Sub

    Private Sub aaids_monitor_downtime_FormClosed(ByVal sender As System.Object, ByVal e As System.Windows.Forms.FormClosedEventArgs) Handles MyBase.FormClosed
        Dim fecha_ini, fecha_fin As Date
        Dim minutos As Decimal
        Try
            If var_bandera_cerrar = False Then
                Timer1.Enabled = False
                'sql = "select  * from insp_res where line_c = '" & _var_monitor_lineMASTER & "' and insp_dt > '" & var_inicio_turno & "'"
                'If Existe_Dato(sql, conexionGACS) Then


                sql = "select isnull(init_downtime, getdate()) from ERP_AAIDS_DOWNTIME_TIME where line_c = '" & _var_monitor_lineMASTER & "'"
                fecha_ini = Consulta_Dato(sql, conexionERP)
                sql = "select isnull(end_downtime, getdate()) from ERP_AAIDS_DOWNTIME_TIME where line_c = '" & _var_monitor_lineMASTER & "'"
                fecha_fin = Consulta_Dato(sql, conexionERP)
                sql = String.Format("select datediff(ss, init_downtime, isnull(end_downtime,getdate())) from ERP_AAIDS_DOWNTIME_TIME where line_c = '{0}'", _var_monitor_lineMASTER)
                minutos = Convert.ToInt32(Consulta_Dato(sql, conexionERP)) / 60
                sql = "insert into   ERP_AAIDS_DOWNTIME values('" & _var_monitor_lineMASTER & "','','" & fecha_ini & "','" & fecha_fin & "',NULL," & _
                minutos & ",'','','','','','',getdate())"
                Executa_Query(sql, conexionERP)
                sql = "update ERP_AAIDS_DOWNTIME_TIME set init_downtime = null, end_downtime = null, status = 0, department = null where line_c = '" & _var_monitor_lineMASTER & "'"
                Executa_Query(sql, conexionERP)
                '  End If
                Timer_inicia_segundo.Enabled = False
                Timer_reloj.Enabled = False
                Timer_flash.Enabled = False
                Timer1.Enabled = False
                TimerClose.Enabled = False

                SerialPort1.Close()


            End If
            'Dim forma As New aaids_monitor_tv
            'forma.CerroTiempoMuerto()
        Catch ex As Exception
            Cursor = Cursors.Default
            Timer_reloj.Enabled = False
            Timer_inicia_segundo.Enabled = False
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Timer_reloj.Enabled = True
            Timer_inicia_segundo.Enabled = True
        End Try
    End Sub


    Private Sub Timer1_Tick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Timer1.Tick
        TB_depto1.Text = ""
    End Sub

    Private Sub aaids_monitor_downtime_FormClosing(ByVal sender As System.Object, ByVal e As System.Windows.Forms.FormClosingEventArgs) Handles MyBase.FormClosing
        e.Cancel = _NOpuede_Cerrar
    End Sub

    Private Sub TimerClose_Tick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TimerClose.Tick
        Try
            _NOpuede_Cerrar = False
            Close()
        Catch ex As Exception

        End Try
    End Sub
End Class