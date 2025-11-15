Imports DevExpress.XtraCharts
Public Class aaids_monitor_defect_day
    Dim _turno As String
    Dim _bandera_grafica_mes As Boolean = False
    Dim _fecha_ini, _fecha_fin, _fecha_inprocess, _fecha_tpomuerto, _Fecha_hoy, _Fecha_Hora_Actual As DateTime
    Dim _mes As String
    Private Sub aaids_monitor_defect_day_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Try
            tim_fotos.Interval = Configuration.ConfigurationManager.AppSettings("aaids_timer_defect")
            _Fecha_Hora_Actual = Consulta_Dato("select getdate()", conexionERP)
            _fecha_ini = New DateTime(_Fecha_Hora_Actual.Year, _Fecha_Hora_Actual.Month, _Fecha_Hora_Actual.Day)
            _Fecha_hoy = _fecha_ini
            _fecha_ini = _fecha_ini.Year & "/" & _fecha_ini.Month & "/01"
            _fecha_fin = DateSerial(Year(_fecha_ini), Month(_fecha_ini) + 1, 0)
            Dias_sin_defectos()
            Consulta_Defectos_turno()

        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub
    Private Function Dias_sin_defectos() As String
        sql = "SELECT  top 1    Defect_datetime          FROM OTHERS_DEFECT_RECORD  WHERE     Line_c = '" & _var_monitor_line & "'  ORDER BY Defect_datetime DESC"
        'sql = "SELECT  top 1    Defect_datetime          FROM OTHERS_DEFECT_RECORD  WHERE     Line_c = '0040'  ORDER BY Defect_datetime DESC"
        Dim FechaDefecto = Consulta_Dato(sql, conexionERP)
        If FechaDefecto = "" Then
            FechaDefecto = DateTime.Now
        End If
        Dim valorRet = "00" & CalculaDiasHabiles(FechaDefecto)
        lb_SDefectos.Text = valorRet.Substring(valorRet.Length - 2)
    End Function
    Private Function Consulta_Defectos_turno() As String
        Dim HoyInicio As DateTime
        Dim HoyFinal As DateTime
        _turno = DeterminaTurno()
        If _turno = "1" Then
            HoyInicio = New DateTime(_Fecha_hoy.Year, _Fecha_hoy.Month, _Fecha_hoy.Day, 6, 30, 0)
            HoyFinal = New DateTime(_Fecha_hoy.Year, _Fecha_hoy.Month, _Fecha_hoy.Day, 16, 50, 0)
        Else
            HoyInicio = New DateTime(_Fecha_hoy.Year, _Fecha_hoy.Month, _Fecha_hoy.Day, 16, 51, 0)
            Dim Maniana = _Fecha_hoy.AddDays(1)
            HoyFinal = New DateTime(Maniana.Year, Maniana.Month, Maniana.Day, 6, 20, 0)
        End If
        sql = "select count (line_c) from others_defect_record where line_c= '" & _var_monitor_line & "' and  defect_datetime > '" & HoyInicio & "' and defect_datetime < '" & HoyFinal & "'"
        'sql = "select count (line_c) from others_defect_record where line_c = '0040' and  defect_datetime > '" & HoyInicio & "' and defect_datetime < '" & HoyFinal & "'"
        Dim valorRet = "00" & Consulta_Dato(sql, conexionERP)
        lbl_dfdia.Text = valorRet.Substring(valorRet.Length - 2)
    End Function
    Private Function CalculaDiasHabiles(ByVal fecha_inicial As DateTime) As Int16
        Dim fecha_final As String = Consulta_Dato(" select getdate()  FROM OTHERS_DEFECT_RECORD", conexionERP)
        Dim dha As Integer = DateDiff(DateInterval.Day, Convert.ToDateTime(fecha_inicial), Convert.ToDateTime(fecha_final))
        Dim dias As Integer
        Dim x As Integer
        Dim Dia_n As Integer
        For x = 0 To dha - 1
            Dia_n = Weekday(fecha_inicial.AddDays(x), FirstDayOfWeek.Monday)
            If Dia_n < 6 Then
                dias = dias + 1
            End If
        Next x
        Return dias
    End Function
    Public Function DeterminaTurno() As String
        Dim turno_aux As String
        sql = "select case when getdate() between convert(char(15), getdate(), 101) + ' 07:00' and convert(char(15), getdate(), 101) + '16:59' then 1 else 2 end"
        turno_aux = Consulta_Dato(sql, conexionERP)
        If turno_aux = "2" Then

            sql = "select case when getdate() between convert(char(15), getdate(), 101) + ' 00:00' and convert(char(15), getdate(), 101) + ' 06:49' then 3 else 2 end"
            turno_aux = Consulta_Dato(sql, conexionERP)
        End If
        DeterminaTurno = turno_aux
    End Function

    'Actualizar Informacion
    Private Sub Timer1_Tick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles tim_defect.Tick
        Try
            Dias_sin_defectos()
            Consulta_Defectos_turno()
        Catch ex As Exception
            Cursor = Cursors.Default
            tim_defect.Enabled = False
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
            tim_defect.Enabled = True
        End Try
    End Sub

    Private Sub tim_fotos_Tick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles tim_fotos.Tick
        Try
          
            Me.Close()

            Dim posicion As Point 'Punto de control
            Dim display As New aaids_monitor_defect_day_img
            Try
                display.Location = New Point(Screen.AllScreens(1).Bounds.X, Screen.AllScreens(1).Bounds.Y)
            Catch
                display.Location = New Point(0, 0)
            End Try

            display.Show()

            'tim_fotos.Enabled = False


        Catch ex As Exception
            Cursor = Cursors.Default
            tim_defect.Enabled = False
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
            tim_defect.Enabled = True
        End Try
    End Sub

    
    Private Sub aaids_monitor_defect_day_FormClosing(ByVal sender As System.Object, ByVal e As System.Windows.Forms.FormClosingEventArgs) Handles MyBase.FormClosing
        tim_fotos.ENABLED = FALSE
        TIM_DEFECT.ENABLED = FALSE
    End Sub
End Class