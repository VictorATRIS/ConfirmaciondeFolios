Option Strict Off
Option Explicit On

Imports DevExpress.XtraCharts
Imports Microsoft.VisualBasic
Imports System.Windows
Imports System.Windows.Controls.Primitives
Imports System.Windows.Input
Imports DevExpress.Xpf.Charts
Imports System.Threading
Imports System.Globalization


'Module InpOut32_Declarations
'    'Inp and Out declarations for port I/O using inpout32.dll.
'    Public Declare Function Inp Lib "inpout32.dll" Alias "Inp32" (ByVal PortAddress As Short) As Short
'    Public Declare Sub Out Lib "inpout32.dll" Alias "Out32" (ByVal PortAddress As Short, ByVal Value As Short)
'End Module

Public Class aaids_monitor_SP
    Dim sql, _turno As String
    Dim Metodo As Boolean
    Dim _revision As String
    Dim _tpo_turno As Int16
    Dim _IntervaloGraficas As Boolean


    Dim _fecha_ini, _fecha_fin, _fecha_inprocess, _fecha_tpomuerto, _Fecha_hoy, _Fecha_Hora_Actual As DateTime
    Dim _bandera_inprocess_dtl As Boolean = False
    Dim _bandera_tpomuerto_dtl As Boolean = False

    Private Sub CargaConfig()
        Try
            sql = "select * from erp_aaids_CONFIG order by ORDEN"
            Dim ds As DataSet
            ds = Consulta_Datos(sql, conexionERP)
            If ds.Tables(0).Rows.Count > 0 Then


            End If
        Catch ex As Exception
            Throw New Exception(ex.Message)
        End Try
    End Sub

    Private Sub aaids_monitor_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Try
            Cursor = Cursors.WaitCursor
            'System.Diagnostics.Process.Start("DateFormat.exe")
            Thread.CurrentThread.CurrentCulture = CultureInfo.CreateSpecificCulture("en-US")
            Thread.CurrentThread.CurrentCulture.DateTimeFormat.DateSeparator = "/"
            Thread.CurrentThread.CurrentCulture.DateTimeFormat.ShortDatePattern = "MM/dd/yyyy"

             
            conexionPlanta = DesencriptaCadenaConexion(Configuration.ConfigurationManager.ConnectionStrings("ERP_cnn").ConnectionString)
            conexionERP = DesencriptaCadenaConexion(Configuration.ConfigurationManager.ConnectionStrings("ERP_cnn").ConnectionString)
            conexionGACS = DesencriptaCadenaConexion(Configuration.ConfigurationManager.ConnectionStrings("GACS_cnn").ConnectionString)

            DevExpress.LookAndFeel.UserLookAndFeel.Default.SetSkinStyle("Black")
            '  _var_monitor_attend = "0"
            _Fecha_Hora_Actual = Consulta_Dato("select getdate()", conexionPlanta)
            _fecha_ini = New DateTime(_Fecha_Hora_Actual.Year, _Fecha_Hora_Actual.Month, _Fecha_Hora_Actual.Day)
            _Fecha_hoy = _fecha_ini
            _fecha_ini = _fecha_ini.Year & "/" & _fecha_ini.Month & "/01"
            _fecha_fin = DateSerial(Year(_fecha_ini), Month(_fecha_ini) + 1, 0)
            _IntervaloGraficas = Configuration.ConfigurationManager.AppSettings("aaids_graficas")

            _turno = DeterminaTurno()

            _var_monitor_line = Configuration.ConfigurationManager.AppSettings("aaids_monitor_line")
            _var_monitor_plant = Configuration.ConfigurationManager.AppSettings("aaids_monitor_plant")

            _var_monitor_line_BK = Configuration.ConfigurationManager.AppSettings("aaids_monitor_lineBK")
            _var_monitor_station_BK = Configuration.ConfigurationManager.AppSettings("aaids_monitor_stationBK")

            Timer_prod.Interval = Configuration.ConfigurationManager.AppSettings("aaids_monitor_interval")
            de_woFecha.Text = Today
            de_fechaWO2.Text = Today

            de_woFecha.Enabled = False
            de_fechaWO2.Enabled = False
             
            'SerialPort1.PortName = Configuration.ConfigurationManager.AppSettings("aaids_monitor_port")

            'If SerialPort1.IsOpen Then
            '    DevExpress.XtraEditors.XtraMessageBox.Show("El puerto ya se encuentra abierto. No se podra realizar el metodo de insercion", "SPAAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
            '    Timer1.Enabled = False

            '    Exit Sub
            'Else
            '    Try
            '        SerialPort1.Open()
            '        Timer1.Enabled = True
            '        SerialPort1.DtrEnable = True
            '    Catch ex As Exception
            '        DevExpress.XtraEditors.XtraMessageBox.Show("Error con el puerto COM. No se contara tiempo muerto del conveyor", "SPAAIDS", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            '        Timer1.Enabled = False
            '    End Try
            'End If

            If _var_monitor_line_BK <> "N" And _var_monitor_line_BK <> "" Then
                Text = "SP AAIDS BK - " & _var_monitor_line
            Else
                Text = "SP AAIDS - " & _var_monitor_line
            End If
            '  PictureEdit1.Image = Image.FromFile(Application.StartupPath & "\auto.jpg")
            'Se dispara el evento checked change y carga las graficas:
            '*'BarCheckItem1.Checked = True
            ''''''''''''''''''''''''''''''''''''''''''''''''''''''''''
            MuestraNombreLinea()
            CargaProdHora()


            CargaPlanNoParte()
              MuestraPuntosCambio(conexionERP)
            ReseteaTiempoMuerto()
            If Configuration.ConfigurationManager.AppSettings("aaids_practicas_etto").ToUpper = "N" Then
                BarButtonItem9.Visibility = DevExpress.XtraBars.BarItemVisibility.Never
            End If

            Metodo = False
            Cursor = Cursors.Default
        Catch ex As Exception
            Cursor = Cursors.Default
            Timer1.Enabled = False
            Timer_prod.Enabled = False
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "SPAAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Timer1.Enabled = True
            Timer_prod.Enabled = True
        End Try
    End Sub

    Private Sub ReseteaTiempoMuerto()
        Try
            sql = "select * from ERP_AAIDS_DOWNTIME_TIME where Line_c = '" & _var_monitor_line & "' and Status = 1 "
            Dim ds As DataSet
            ds = Consulta_Datos(sql, conexionERP)
            If ds.Tables(0).Rows.Count > 0 Then
                Dim fecha_ini As DateTime
                Dim minutos As Double
                fecha_ini = ds.Tables(0).Rows(0)("Init_Downtime")
                minutos = DateDiff(DateInterval.Second, fecha_ini, Now)
                minutos = minutos / 60
                sql = "delete ERP_AAIDS_DOWNTIME_TMP where line_c = '" & _var_monitor_line & "'"
                Executa_Query(sql, conexionERP)

                sql = "insert into   ERP_AAIDS_DOWNTIME values('" & _var_monitor_line & "','','" & fecha_ini & "',getdate(),getdate()," & _
                 minutos & ",'','','','','','',getdate())"
                Executa_Query(sql, conexionERP)
                sql = "update ERP_AAIDS_DOWNTIME_TIME set init_downtime = null, end_downtime = null, status = 0, department = null where line_c = '" & _var_monitor_line & "'"
                Executa_Query(sql, conexionERP)
            End If

        Catch ex As Exception
            Throw New Exception(ex.Message)
        End Try

    End Sub


    Private Function OpenSubForm(ByVal form As Form) As Boolean
        'Chequeo si ya está abierto.
        For Each f As Form In Application.OpenForms
            'Si está abierto devuelvo False (no se puede abrir).
            If f.Name = form.Name Then
                form.Focus()
                Return False
            End If
        Next

        'Si se llega a este punto es porque no está abierto.        'Abro el formulario.
        form.Show()

        'Indico apertura exitosa.
        Return True
    End Function


    Public Sub MuestraNombreLinea()
        Try
            Dim ds As New DataSet
            sql = "select name from ERP_CTRL_XREF_AAIDS where line_gacs = '" & _var_monitor_line & "'"
            ds = Consulta_Datos(sql, conexionPlanta)
            If ds.Tables(0).Rows.Count > 0 Then
                _var_monitor_line_nm = ds.Tables(0).Rows(0)(0).ToString.Trim
                Lbl_linea_nm.Text = _var_monitor_line_nm
            Else
                DevExpress.XtraEditors.XtraMessageBox.Show("No existe linea cargada en XREF", "SPAAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Application.Exit()
            End If
        Catch ex As Exception
            Throw New Exception(ex.Message)
        End Try
    End Sub



    Public Sub CargaProdHora()
        Try
            If _var_monitor_line_BK <> "N" And _var_monitor_line_BK <> "" Then
                'Consulta_Dato("select convert(char(10), getdate(), 101)", conexionERP)
                Dim ds As New DataSet
                Dim prod, defectos, meta As Int32
                Dim tpomuerto As Decimal

                If _turno = "1" Then
                    sql = "SP_AAIDS_MONITOR_PROD_BYHOUR_1SHIFT_BK '" & _var_monitor_line_BK & "','" & _var_monitor_station_BK & "'"
                    _tpo_turno = Consulta_Dato("select top 1 time_shift from  ERP_AAIDS_PRODUCTION_HOURS_TARGET where line_c = '" & _var_monitor_line & "' and shift = '1'", conexionPlanta)
                Else
                    _tpo_turno = Consulta_Dato("select top 1 time_shift from  ERP_AAIDS_PRODUCTION_HOURS_TARGET where line_c = '" & _var_monitor_line & "' and shift = '2'", conexionPlanta)
                    If _turno = "2" Then
                        sql = "SP_AAIDS_MONITOR_PROD_BYHOUR_2SHIFT_BK '" & _var_monitor_line_BK & "','" & _var_monitor_station_BK & "'"
                    Else
                        sql = "SP_AAIDS_MONITOR_PROD_BYHOUR_3SHIFT '" & _var_monitor_line_BK & "'"
                    End If

                End If
                ds = Consulta_Datos(sql, conexionPlanta)
                GridControl1.DataSource = Nothing
                GridView1.Columns.Clear()
                GridControl1.DataSource = ds.Tables(0)
                GridView1.Columns("TpoMuerto").DisplayFormat.FormatType = DevExpress.Utils.FormatType.Custom
                GridView1.Columns("TpoMuerto").DisplayFormat.FormatString = "###.##"
                GridView1.AddNewRow()
                GridView1.AddNewRow()
                For i = 0 To ds.Tables(0).Rows.Count - 2
                    prod += Convert.ToInt32(GridView1.GetRowCellValue(i, "Produccion").ToString)
                    defectos += Convert.ToInt32(GridView1.GetRowCellValue(i, "Defectos").ToString)
                    tpomuerto += Convert.ToDecimal(GridView1.GetRowCellValue(i, "TpoMuerto").ToString)
                    meta += Convert.ToDecimal(GridView1.GetRowCellValue(i, "Meta").ToString)
                Next i
                GridView1.SetRowCellValue(9, "Hora", "Total:")
                GridView1.SetRowCellValue(9, "Produccion", prod)
                GridView1.SetRowCellValue(9, "Defectos", defectos)
                GridView1.SetRowCellValue(9, "TpoMuerto", tpomuerto)
                GridView1.SetRowCellValue(9, "Meta", meta)

                GridView1.Columns(0).Width = 170
                GridView1.Columns(1).Width = 80
                GridView1.Columns(2).Width = 80
                GridView1.Columns(3).Width = 80
                GridView1.Columns(4).Width = 80
            Else

                'Consulta_Dato("select convert(char(10), getdate(), 101)", conexionERP)
                Dim ds As New DataSet
                Dim prod, defectos, meta As Int64
                Dim tpomuerto As Decimal

                If _turno = "1" Then
                    sql = "SP_AAIDS_MONITOR_PROD_BYHOUR_1SHIFT    '" & _var_monitor_line & "'"
                    _tpo_turno = Consulta_Dato("select top 1 time_shift from  ERP_AAIDS_PRODUCTION_HOURS_TARGET where line_c = '" & _var_monitor_line & "' and shift = '1'", conexionPlanta)
                Else
                    _tpo_turno = Consulta_Dato("select top 1 time_shift from  ERP_AAIDS_PRODUCTION_HOURS_TARGET where line_c = '" & _var_monitor_line & "' and shift = '2'", conexionPlanta)
                    If _turno = "2" Then

                        sql = "SP_AAIDS_MONITOR_PROD_BYHOUR_2SHIFT    '" & _var_monitor_line & "'"
                    Else
                        sql = "SP_AAIDS_MONITOR_PROD_BYHOUR_3SHIFT    '" & _var_monitor_line & "'"

                    End If
                End If
                ds = Consulta_Datos(sql, conexionPlanta)
                GridControl1.DataSource = Nothing
                GridView1.Columns.Clear()
                GridControl1.DataSource = ds.Tables(0)
                GridView1.Columns("TpoMuerto").DisplayFormat.FormatType = DevExpress.Utils.FormatType.Custom
                GridView1.Columns("TpoMuerto").DisplayFormat.FormatString = "###.##"
                GridView1.AddNewRow()
                GridView1.AddNewRow()
                For i = 0 To ds.Tables(0).Rows.Count - 2
                    prod += Convert.ToInt32(GridView1.GetRowCellValue(i, "Produccion").ToString)
                    defectos += Convert.ToInt32(GridView1.GetRowCellValue(i, "Defectos").ToString)
                    tpomuerto += Convert.ToDecimal(GridView1.GetRowCellValue(i, "TpoMuerto").ToString)
                    meta += Convert.ToDecimal(GridView1.GetRowCellValue(i, "Meta").ToString)
                Next i
                GridView1.SetRowCellValue(ds.Tables(0).Rows.Count - 1, "Hora", "Total:")
                GridView1.SetRowCellValue(ds.Tables(0).Rows.Count - 1, "Produccion", prod)
                GridView1.SetRowCellValue(ds.Tables(0).Rows.Count - 1, "Defectos", defectos)
                GridView1.SetRowCellValue(ds.Tables(0).Rows.Count - 1, "TpoMuerto", tpomuerto)
                GridView1.SetRowCellValue(ds.Tables(0).Rows.Count - 1, "Meta", meta)

                GridView1.Columns(0).Width = 140
                'GridView1.Columns(1).Width = 80
                'GridView1.Columns(2).Width = 80
                'GridView1.Columns(3).Width = 80
                'GridView1.Columns(4).Width = 80
                GridView1.Columns(6).Width = 45
            End If
        Catch ex As Exception
            Throw New Exception(ex.Message)
        End Try
    End Sub

    Public Sub ConsultaRevision()
        sql = "select revision from erp_ctrl_plan_rev where active = '1'"
        _revision = Consulta_Dato(sql, conexionERP)
    End Sub

    Public Sub CargaGrafica()
        Dim ds As New DataSet
        Dim fecha As Date
        ConsultaRevision()
        fecha = Consulta_Dato("select getdate()", conexionPlanta)
        If fecha.DayOfWeek = DayOfWeek.Saturday Then
            fecha = fecha.AddDays(-1)
        End If

        If _var_monitor_line_BK <> "N" And _var_monitor_line_BK <> "" Then
            If _turno = "1" Then
                sql = "SP_AAIDS_MONITOR_PRODUCTION_1SHIFT_BK '" & _revision & "','" & _var_monitor_line & "','" & _var_monitor_plant & "','" & fecha.ToShortDateString & "'"
            Else
                sql = "SP_AAIDS_MONITOR_PRODUCTION_2SHIFT_BK '" & _revision & "','" & _var_monitor_line & "','" & _var_monitor_plant & "','" & fecha.ToShortDateString & "'"
            End If
        Else
            If _turno = "1" Then
                sql = "SP_AAIDS_MONITOR_PRODUCTION_1SHIFT_SP '" & _revision & "','" & _var_monitor_line & "','" & _var_monitor_plant & "','" & fecha.ToShortDateString & "'"
            Else
                If fecha.Hour < 7 Then
                    fecha = fecha.AddDays(-1)
                End If
                sql = "SP_AAIDS_MONITOR_PRODUCTION_2SHIFT_SP '" & _revision & "','" & _var_monitor_line & "','" & _var_monitor_plant & "','" & fecha.ToShortDateString & "'"
            End If
        End If


        ds = Consulta_Datos(sql, conexionPlanta)

        ChartControl1.Series(0).DataSource = Nothing
        ChartControl1.Series(1).DataSource = Nothing
        ChartControl1.DataSource = Nothing
        ChartControl1.DataSource = ds.Tables(0)

        ChartControl1.Series(0).ArgumentDataMember = "Nombre_comun"
        ChartControl1.Series(0).ValueDataMembers.AddRange(New String() {"Min", "Porc_meta"})
        ChartControl1.Series(1).ArgumentDataMember = "Nombre_comun"
        ChartControl1.Series(1).ValueDataMembers.AddRange(New String() {"Min", "Porc_actual"})
        ChartControl1.Series(2).ArgumentDataMember = "Nombre_comun"
        ChartControl1.Series(2).ValueDataMembers.AddRange(New String() {"Min", "Porc_real"})

    End Sub

    Public Sub CargaGrafica_Lite()
        Dim ds As New DataSet
        Dim fecha As Date
        ConsultaRevision()
        fecha = Consulta_Dato("select getdate()", conexionPlanta)

        If _var_monitor_line_BK <> "N" And _var_monitor_line_BK <> "" Then
            If _turno = "1" Then
                sql = "SP_AAIDS_MONITOR_PRODUCTION_1SHIFT_BK '" & _revision & "','" & _var_monitor_line & "','" & _var_monitor_plant & "','" & fecha.ToShortDateString & "'"
            Else
                sql = "SP_AAIDS_MONITOR_PRODUCTION_2SHIFT_BK '" & _revision & "','" & _var_monitor_line & "','" & _var_monitor_plant & "','" & fecha.ToShortDateString & "'"
            End If
        Else
            If _turno = "1" Then
                sql = "SP_AAIDS_MONITOR_PRODUCTION_1SHIFT_SP '" & _revision & "','" & _var_monitor_line & "','" & _var_monitor_plant & "','" & fecha.ToShortDateString & "'"
            Else
                If fecha.Hour < 7 Then
                    fecha = fecha.AddDays(-1)
                End If
                sql = "SP_AAIDS_MONITOR_PRODUCTION_2SHIFT_SP '" & _revision & "','" & _var_monitor_line & "','" & _var_monitor_plant & "','" & fecha.ToShortDateString & "'"
            End If
        End If

        ds = Consulta_Datos(sql, conexionPlanta)
        If ds.Tables(0).Rows.Count <= 0 Then
            For i = 0 To GridView1.RowCount - 2
                GridView1.SetRowCellValue(i, "Meta", 0)
            Next i
            Exit Sub
        End If

        MuestraMetaxHora(ds.Tables(0).Rows(0)("Porc_meta").ToString)
    End Sub

    Public Sub CargaTpoMuerto()
        Dim ds As New DataSet
        Dim turno As String = DeterminaTurno()
        sql = "SP_AAIDS_MONITOR_DOWNTIME '" & turno & "','" & _var_monitor_line & "'"
        ds = Consulta_Datos(sql, conexionPlanta)
        Chart_tpomuerto.Series(0).DataSource = Nothing
        Chart_tpomuerto.DataSource = Nothing
        Chart_tpomuerto.DataSource = ds.Tables(0)
        Chart_tpomuerto.Series(0).ArgumentScaleType = ScaleType.Qualitative
        Chart_tpomuerto.Series(0).ArgumentDataMember = "Departamento"
        Chart_tpomuerto.Series(0).ValueScaleType = ScaleType.Numerical
        Chart_tpomuerto.Series(0).ValueDataMembers.AddRange(New String() {"TpoMuerto"})
    End Sub

    Public Sub MuestraMetaxHora(ByVal meta As Int32)
        Dim minutos, acum, meta_acum As Int32
        Dim t_ciclo, meta_tot As Decimal

        For i = 0 To GridView1.RowCount - 2
            minutos = GridView1.GetRowCellValue(i, "Meta").ToString
            t_ciclo = _tpo_turno / meta
            GridView1.SetRowCellValue(i, "Meta", minutos / t_ciclo)
            meta_tot = meta_tot + (minutos / t_ciclo)
            meta_acum += Convert.ToInt32(GridView1.GetRowCellValue(i, "Meta").ToString)
            If Convert.ToInt32(GridView1.GetRowCellValue(i, GridView1.Columns("Produccion"))) > 0 Then
                If i = 0 Then
                    acum = Convert.ToInt32(GridView1.GetRowCellValue(i, GridView1.Columns("Produccion"))) - Convert.ToInt32(GridView1.GetRowCellValue(i, GridView1.Columns("Meta")))
                Else
                    acum = (Convert.ToInt32(GridView1.GetRowCellValue(i, GridView1.Columns("Produccion"))) - Convert.ToInt32(GridView1.GetRowCellValue(i, GridView1.Columns("Meta")))) + Convert.ToInt32(GridView1.GetRowCellValue(i - 1, GridView1.Columns("Dif")))
                End If
                GridView1.SetRowCellValue(i, "Dif", acum)
            End If
            GridView1.SetRowCellValue(i, "MetaAcum", meta_acum)
        Next i
        GridView1.SetRowCellValue(9, "Meta", meta_tot)
    End Sub
    Private Function CalculaDiasHabiles(ByVal fecha_inicial As DateTime) As Int16
        Dim fecha_final As String = Consulta_Dato(" select getdate()  FROM OTHERS_DEFECT_RECORD", conexionERP)
        Dim dha As Integer = DateDiff(DateInterval.Day, Convert.ToDateTime(fecha_inicial), Convert.ToDateTime(fecha_final)) ' Val(CDate(fecha_final)) - Val(CDate(fecha_inicial))
        Dim dias As Integer
        Dim x As Integer
        Dim Dia_n As Integer
        For x = 0 To dha - 1
            Dia_n = Weekday(fecha_inicial.AddDays(x), FirstDayOfWeek.Monday)
            If Dia_n < 6 Then ' 6 Or Weekday(System.DateTime.FromOADate(CDate(fecha_inicial).ToOADate + x), Microsoft.VisualBasic.FirstDayOfWeek.Monday) <> 7 Then
                dias = dias + 1
            End If
        Next x
        Return dias
    End Function

    Private Function Dias_sin_defectos() As String
        sql = "SELECT  top 1    Defect_datetime          FROM OTHERS_DEFECT_RECORD  WHERE     Line_c = '" & _var_monitor_line & "'  ORDER BY Defect_datetime DESC"
        Dim FechaDefecto = Consulta_Dato(sql, conexionERP)
        If FechaDefecto = "" Then
            FechaDefecto = DateTime.Now
        End If
        Dim valorRet = "00" & CalculaDiasHabiles(FechaDefecto)
        Return valorRet.Substring(valorRet.Length - 2)
    End Function

    Private Function Consulta_Defectos_turno() As String
        Dim HoyInicio As DateTime
        Dim HoyFinal As DateTime

        If _turno = "1" Then
            HoyInicio = New DateTime(_Fecha_hoy.Year, _Fecha_hoy.Month, _Fecha_hoy.Day, 6, 30, 0)
            HoyFinal = New DateTime(_Fecha_hoy.Year, _Fecha_hoy.Month, _Fecha_hoy.Day, 16, 50, 0)
        Else
            HoyInicio = New DateTime(_Fecha_hoy.Year, _Fecha_hoy.Month, _Fecha_hoy.Day, 16, 51, 0)
            Dim Maniana = _Fecha_hoy.AddDays(1)
            HoyFinal = New DateTime(Maniana.Year, Maniana.Month, Maniana.Day, 6, 20, 0)
        End If
        sql = "select count (line_c) from others_defect_record where line_c= '" & _var_monitor_line & "' and  defect_datetime > '" & HoyInicio & "' and defect_datetime < '" & HoyFinal & "'"
        Dim valorRet = "00" & Consulta_Dato(sql, conexionERP)
        Return Dias_sin_defectos() & valorRet.Substring(valorRet.Length - 2)
    End Function

    Private Function FormOpen(ByVal _form As Form) As Boolean

        For Each f As Form In Application.OpenForms
            If f.Name = _form.Name Then
                Return True
            End If
        Next

        Return False
    End Function

    Public Sub MuestraPuntosCambio(ByVal CCone As String)
        Try
            Dim planta As String = Configuration.ConfigurationManager.AppSettings("aaids_monitor_plant")
            Dim fecha As Date = Consulta_Dato("select convert(char(10), getdate(), 101)", CCone)
            '  Dim linea As String = Configuration.ConfigurationManager.AppSettings("aaids_monitor_local_line")
            Dim formacion, asistencias, p_de_cambio As Int32
            Dim turno_tress As String

            Select Case planta
                Case "SAU"
                    planta = "S"
                Case "MAZ"
                    planta = "M"
                Case "FIM"
                    planta = "F"
                Case "CUE"
                    planta = "C"
                Case "SNP"
                    planta = "P"
                Case "RIO"
                    planta = "R"
                Case "HA"
                    planta = "H"
            End Select
            If _turno = "1" Then
                turno_tress = "02"
            Else
                turno_tress = "55"
            End If
            sql = "select count(distinct operator_no) from  ERP_AAIDS_OPERATORS where line = '" & _var_monitor_line & "' and shift = '" & _turno & "'"
            formacion = Consulta_Dato(sql, conexionERP)
            sql = "select count(distinct operator) from  ERP_AAIDS_ATTEND where line_c = '" & _var_monitor_line & "' and date = '" & fecha & "' and shift = '" & _turno & "'"
            asistencias = Consulta_Dato(sql, conexionERP)

                sql = "SP_AAIDS_MONITOR_CONSULTA_PUNTOS_CAMBIO '" & _var_monitor_line & "' , '" & fecha &        "' , '" & _turno & "' "
                p_de_cambio = Consulta_Dato(sql, conexionERP)

            _var_monitor_attend = asistencias
            Lbl_formacion.Text = "Formacion: " & formacion
            Lbl_asistencia.Text = "Asistencia: " & asistencias
            Lbl_pdecambio.Text = "P. de Cambio: " & p_de_cambio
        Catch ex As Exception
            Throw New Exception(ex.Message)
        End Try
    End Sub

    'Private Sub Timer1_Tick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Timer1.Tick
    '    '  Dim valor As String
    '    ' Dim forma As New aaids_monitor_downtime
    '    Try


    '        If SerialPort1.IsOpen Then
    '            If SerialPort1.CDHolding Then

    '                SerialPort1.Close()
    '                OpenSubForm(aaids_monitor_downtime)

    '                '  CargaProdHora()
    '                '   CargaGrafica()
    '                '  CargaTpoMuertoSem()

    '            Else
    '                If SerialPort1.DsrHolding Then
    '                    'SerialPort1.Close()
    '                    '  OpenSubForm(aaids_monitor_downtime)
    '                End If
    '            End If
    '        End If
    '        If Not FormOpen(aaids_monitor_downtime) Then
    '            If SerialPort1.IsOpen Then
    '            Else
    '                SerialPort1.Open()
    '                SerialPort1.DtrEnable = True
    '            End If
    '        End If

    '    Catch ex As Exception
    '        Cursor = Cursors.Default
    '        Timer1.Enabled = False
    '        Timer_prod.Enabled = False
    '        DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "SPAAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
    '        Timer1.Enabled = True
    '        Timer_prod.Enabled = True
    '    End Try
    'End Sub

    Private Sub aaids_monitor_FormClosed(ByVal sender As System.Object, ByVal e As System.Windows.Forms.FormClosedEventArgs) Handles MyBase.FormClosed
        If Not Metodo Then
            Application.Exit()
        End If

    End Sub

    Private Sub Timer_prod_Tick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Timer_prod.Tick
        Try
            _Fecha_Hora_Actual = Consulta_Dato("select getdate()", conexionERP)
            Cursor = Cursors.WaitCursor
            'If SerialPort1.IsOpen Then
            '    SerialPort1.Write(Consulta_Defectos_turno())
            'End If
            CargaProdHora()
            CargaGrafica()
            If _IntervaloGraficas Then

                CargaProdSem()
                CargaTpoMuertoSem()
                CargaDefectosSem()
                MuestraProductividad()
            End If
            MuestraPuntosCambio(conexionERP)
            Cursor = Cursors.Default
        Catch ex As Exception
            Cursor = Cursors.Default
            Timer1.Enabled = False
            Timer_prod.Enabled = False
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "SPAAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Timer1.Enabled = True
            Timer_prod.Enabled = True
        End Try
    End Sub

    'Se dispara al dar clic a la grafica de tpo muerto
    Private Sub ChartControl2_MouseDown(ByVal sender As System.Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles Chart_tpomuerto.MouseDown
        Try
            Dim hi As ChartHitInfo = Chart_tpomuerto.CalcHitInfo(e.X, e.Y)
            Dim point As SeriesPoint = hi.SeriesPoint
            Dim ds As New DataSet
            If point IsNot Nothing Then
                If _bandera_tpomuerto_dtl = False Then
                    Cursor = Cursors.WaitCursor
                    LayoutControlItem4.Text = "Regresar"
                    _fecha_tpomuerto = Convert.ToDateTime(Now.Year & "/" & Now.Month & "/" & point.Argument)
                    If _turno = "1" Then
                        sql = "select Reason_1 as Fecha, sum(down_time) as TpoMuerto from ERP_AAIDS_DOWNTIME " & _
                            "where 	line_c = '" & _var_monitor_line & "' and down_time_end between '" & _fecha_tpomuerto & " 07:00' and '" & _fecha_tpomuerto & " 16:59'" & _
                            "group by Reason_1 order by Reason_1"
                    Else
                        sql = "select Reason_1 as Fecha, sum(down_time) as TpoMuerto from ERP_AAIDS_DOWNTIME " & _
                           "where 	line_c = '" & _var_monitor_line & "' and down_time_end between '" & _fecha_tpomuerto & " 17:00' and '" & _fecha_tpomuerto.AddDays(1) & " 06:49'" & _
                           "group by Reason_1 order by Reason_1"
                    End If
                    ds = Consulta_Datos(sql, conexionERP)
                    Chart_tpomuerto.DataSource = Nothing
                    Chart_tpomuerto.DataSource = ds.Tables(0)
                    Chart_tpomuerto.Series(0).ArgumentScaleType = ScaleType.Qualitative
                    Chart_tpomuerto.Series(0).ArgumentDataMember = "Fecha"
                    Chart_tpomuerto.Series(0).ValueScaleType = ScaleType.Numerical
                    Chart_tpomuerto.Series(0).ValueDataMembers.AddRange(New String() {"TpoMuerto"})
                    _bandera_tpomuerto_dtl = True
                    Cursor = Cursors.Default
                Else
                    Dim forma_detalle As New aaids_monitor_downtime_detail
                    forma_detalle.motivo = point.Argument
                    forma_detalle.turno = _turno
                    forma_detalle.fecha = _fecha_tpomuerto
                    forma_detalle.ShowDialog()
                End If
            End If
        Catch ex As Exception
            Cursor = Cursors.Default
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "SPAAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub GridView1_RowCellStyle(ByVal sender As System.Object, ByVal e As DevExpress.XtraGrid.Views.Grid.RowCellStyleEventArgs) Handles GridView1.RowCellStyle
        Try
            If e.RowHandle < 0 Or e.RowHandle = 10 Then
                Exit Sub
            End If
            If e.Column.ColumnHandle = 6 Then
                If Convert.ToDecimal(e.CellValue.ToString) > 0 Then
                    e.Appearance.ForeColor = Color.Red
                Else
                    e.Appearance.ForeColor = Color.Black
                End If
            End If
            If e.RowHandle = 9 Then
                If e.Column.ColumnHandle <> 6 Then
                    e.Appearance.ForeColor = Color.Blue
                End If
            End If
            If e.Column.ColumnHandle = 2 And e.RowHandle < 9 Then
                If Convert.ToInt32(e.CellValue.ToString) < Convert.ToInt32(GridView1.GetRowCellValue(e.RowHandle, "Meta").ToString) Then
                    e.Appearance.ForeColor = Color.Red
                Else
                    e.Appearance.ForeColor = Color.Green
                End If
            End If
            If e.Column.ColumnHandle = 4 And e.RowHandle < 9 Then
                If Convert.ToInt32(e.CellValue.ToString) < 0 Then
                    e.Appearance.ForeColor = Color.Red
                Else
                    e.Appearance.ForeColor = Color.Green
                End If
            End If
        Catch ex As Exception
            Cursor = Cursors.Default
            Timer1.Enabled = False
            Timer_prod.Enabled = False
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "SPAAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Timer1.Enabled = True
            Timer_prod.Enabled = True
        End Try

    End Sub

    Public Sub ActualizaAsistencia()
        Lbl_asistencia.Text = "Asistencia: " & _var_monitor_attend
    End Sub

    Private Sub aaids_monitor_KeyDown(ByVal sender As System.Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles MyBase.KeyDown
        Try
            Select Case e.KeyCode
                Case Keys.F1
                    Dim proces As New Process()
                    proces.StartInfo.FileName = Application.StartupPath & "\ManualAAIDS.pdf"
                    proces.Start()
                Case Keys.F2
                    Timer_prod.Enabled = False
                    Dim forma As New aaids_monitor_prod_vs_plan
                    forma.Show()
                    Timer_prod.Enabled = True
                Case Keys.F3
                    Timer_prod.Enabled = False
                    Dim forma As New aaids_monitor_productivity
                    forma.ShowDialog()
                    Timer_prod.Enabled = True
                Case Keys.F4
                    Timer_prod.Enabled = False
                    Dim forma As New aaids_monitor_defects
                    forma.ShowDialog()
                    Timer_prod.Enabled = True
                Case Keys.F10
                    Timer_prod.Enabled = False
                    CambiarLinea()
                    Timer_prod.Enabled = True
                Case Keys.F6
                    Timer_prod.Enabled = False
                    Dim forma As New aaids_monitor_standards
                    forma.ShowDialog()
                    Timer_prod.Enabled = True
                    Case Keys.F7
                         Dim forma As New aaids_checklist_mst
        forma.Showdialog()
                    '    Timer_prod.Enabled = False
                    '    Dim forma As New aaids_monitor_issues
                    '    forma.ShowDialog()
                    '    MuestraPuntosCambio(conexionERP)
                    '    Timer_prod.Enabled = True
                Case Keys.F8
                    OpenSubForm(aaids_monitor_im)

                    'Metodo = True
                    'Close()
                Case Keys.F9
                    '  OpenSubForm(aaids_monitor_layout_preview())


                    Dim formaIM As New aaids_monitor_layout_preview(_var_monitor_line)
                    formaIM.ShowDialog()
                Case Keys.F12
                    Timer_prod.Enabled = False
                    Timer1.Enabled = False
                    Dim forma As New aaids_monitor_downtime_setup
                    forma.ShowDialog()
                    Cursor = Cursors.WaitCursor
                    CargaTpoMuertoSem()
                    Cursor = Cursors.Default
                    Timer_prod.Enabled = True
                    Timer1.Enabled = True
            End Select
        Catch ex As Exception
            Cursor = Cursors.Default
            Timer1.Enabled = False
            Timer_prod.Enabled = False
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "SPAAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Timer1.Enabled = True
            Timer_prod.Enabled = True
        End Try
    End Sub

    Private Sub Btn_aceptar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        Try
            Cursor = Cursors.WaitCursor
            MuestraProductividad()
            Cursor = Cursors.Default
            'If IsNumeric(TB_operadores.Text) Then
            '    MuestraProductividad()
            'Else
            '    DevExpress.XtraEditors.XtraMessageBox.Show("La cantidad de operadores es incorrecta", "SPAAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
            'End If
        Catch ex As Exception
            Cursor = Cursors.Default
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "SPAAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub BarButtonItem2_ItemClick(ByVal sender As System.Object, ByVal e As DevExpress.XtraBars.ItemClickEventArgs) Handles BarButtonItem2.ItemClick
        Dim forma As New aaids_monitor_absences
        forma.ShowDialog()
    End Sub

    Private Sub BarButtonItem3_ItemClick(ByVal sender As System.Object, ByVal e As DevExpress.XtraBars.ItemClickEventArgs)
      
    End Sub

    Public Sub CargaProdSem()
        Try
            Dim ds As New DataSet
            Dim revision As String
            sql = "select revision from erp_ctrl_plan_rev where active = '1'"
            revision = Consulta_Dato(sql, conexionERP)
            If _var_monitor_line_BK <> "N" And _var_monitor_line_BK <> "" Then

                sql = "SP_AAIDS_MONITOR_PLAN_VS_REAL_BK '" & revision & "','" & _var_monitor_line & "','" & _turno & "','" & _var_monitor_plant & "','" & _fecha_ini & "','" & _fecha_fin & "'"
            Else

                sql = "SP_AAIDS_MONITOR_PLAN_VS_REAL_SP '" & revision & "','" & _var_monitor_line & "','" & _turno & "','" & _var_monitor_plant & "','" & _fecha_ini & "','" & _fecha_fin & "'"

            End If
            ds = Consulta_Datos(sql, conexionPlanta)

            Chart_produccion_sem.DataSource = Nothing
            Chart_produccion_sem.DataSource = ds.Tables(0)
            Chart_produccion_sem.Series(0).ArgumentScaleType = ScaleType.Qualitative
            Chart_produccion_sem.Series(0).ArgumentDataMember = "Fecha"
            Chart_produccion_sem.Series(0).ValueScaleType = ScaleType.Numerical
            Chart_produccion_sem.Series(0).ValueDataMembers.AddRange(New String() {"CantPlan"})

            Chart_produccion_sem.Series(1).ArgumentScaleType = ScaleType.Qualitative
            Chart_produccion_sem.Series(1).ArgumentDataMember = "Fecha"
            Chart_produccion_sem.Series(1).ValueScaleType = ScaleType.Numerical
            Chart_produccion_sem.Series(1).ValueDataMembers.AddRange(New String() {"CantReal"})
        Catch ex As Exception
            Throw New Exception(ex.Message)
        End Try
    End Sub

    Public Sub CargaTpoMuertoSem()
        Try
            Dim ds As New DataSet
            sql = "SP_AAIDS_MONITOR_DOWNTIME_WEEK '" & _var_monitor_line & "','" & _fecha_ini & "','" & _fecha_fin & "','" & _turno & "'"
            ds = Consulta_Datos(sql, conexionPlanta)
            Chart_tpomuerto.DataSource = Nothing
            Chart_tpomuerto.DataSource = ds.Tables(0)
            Chart_tpomuerto.Series(0).ArgumentScaleType = ScaleType.Qualitative
            Chart_tpomuerto.Series(0).ArgumentDataMember = "Fecha"
            Chart_tpomuerto.Series(0).ValueScaleType = ScaleType.Numerical
            Chart_tpomuerto.Series(0).ValueDataMembers.AddRange(New String() {"TpoMuerto"})
        Catch ex As Exception
            Throw New Exception(ex.Message)
        End Try
    End Sub

    Public Sub CargaDefectosSem()
        Try
            Dim ds As New DataSet
            sql = "SP_AAIDS_MONITOR_INPROCESS '" & _var_monitor_line & "','" & _fecha_ini & "','" & _fecha_fin & "','" & _turno & "'"
            ds = Consulta_Datos(sql, conexionPlanta)
            Chart_defectos.DataSource = Nothing
            Chart_defectos.DataSource = ds.Tables(0)
            Chart_defectos.Series(0).ArgumentScaleType = ScaleType.Qualitative
            Chart_defectos.Series(0).ArgumentDataMember = "Fecha"
            Chart_defectos.Series(0).ValueScaleType = ScaleType.Numerical
            Chart_defectos.Series(0).ValueDataMembers.AddRange(New String() {"Valor"})
        Catch ex As Exception
            Throw New Exception(ex.Message)
        End Try
    End Sub

    'Primer Turno
    Private Sub BarCheckItem1_CheckedChanged(ByVal sender As System.Object, ByVal e As DevExpress.XtraBars.ItemClickEventArgs) Handles BarCheckItem1.CheckedChanged
        Try
            If BarCheckItem1.Checked Then
                Cursor = Cursors.WaitCursor
                BarCheckItem2.Checked = False
                _turno = "1"
                CargaProdHora()
                CargaGrafica()
                If _IntervaloGraficas Then

                    CargaProdSem()
                    CargaTpoMuertoSem()
                    CargaDefectosSem()
                    '  MuestraProductividad()
                End If
                CargaPlanNoParte()
                Cursor = Cursors.Default
            End If
        Catch ex As Exception
            Cursor = Cursors.Default
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "SPAAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    'Segundo Turno
    Private Sub BarCheckItem2_CheckedChanged(ByVal sender As System.Object, ByVal e As DevExpress.XtraBars.ItemClickEventArgs) Handles BarCheckItem2.CheckedChanged
        Try
            If BarCheckItem2.Checked Then
                Cursor = Cursors.WaitCursor
                BarCheckItem1.Checked = False
                _turno = "2"
                CargaProdHora()
                CargaGrafica()
                If _var_monitor_plant <> "SNP" Then
                    CargaProdSem()
                    CargaTpoMuertoSem()
                    '  MuestraProductividad()
                    CargaDefectosSem()
                    CargaPlanNoParte()
                End If
                MuestraPuntosCambio(conexionERP)
                Cursor = Cursors.Default
            End If
        Catch ex As Exception
            Cursor = Cursors.Default
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "SPAAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    'Muestra la productividad mensual
    Public Sub MuestraProductividad()
        Dim ds As New DataSet
        Dim planta_tress, turno_tress As String
        Dim fecha As Date = Consulta_Dato("select convert(char(10), getdate(), 101)", conexionERP)
        Dim linea_nm As String = Configuration.ConfigurationManager.AppSettings("aaids_monitor_local_line")
        Dim meta_prod As Decimal = Configuration.ConfigurationManager.AppSettings("aaids_monitor_productivity")
        Try
            Cursor = Cursors.WaitCursor
            Select Case _var_monitor_plant
                Case "SAU"
                    planta_tress = "S"
                Case "MAZ"
                    planta_tress = "M"
                Case "FIM"
                    planta_tress = "F"
                Case "CME"
                    planta_tress = "C"
                Case "SNP"
                    planta_tress = "P"
                Case "RIO"
                    planta_tress = "G"
                Case "HA"
                    planta_tress = "H"
                Case "GPL"
                    planta_tress = "L"
            End Select
            If _turno = "1" Then
                turno_tress = "02"
            Else
                turno_tress = "55"
            End If
            If _turno = "1" Then
                sql = "SP_AAIDS_MONITOR_PRODUCTIVITY_1SHIFT '" & _var_monitor_plant & "','" & planta_tress & "','" & _fecha_ini & "','" & _fecha_fin & "','" & _
                 _var_monitor_line & "','" & linea_nm & "'," & meta_prod
            Else
                sql = "SP_AAIDS_MONITOR_PRODUCTIVITY_2SHIFT '" & _var_monitor_plant & "','" & planta_tress & "','" & _fecha_ini & "','" & _fecha_fin & "','" & _
                 _var_monitor_line & "','" & linea_nm & "'," & meta_prod
            End If
            ds = Consulta_Datos(sql, conexionPlanta)
            Chart_productividad.DataSource = Nothing
            Chart_productividad.DataSource = ds.Tables(0)
            Chart_productividad.Series(0).ArgumentScaleType = ScaleType.Qualitative
            Chart_productividad.Series(0).ArgumentDataMember = "Fecha"
            Chart_productividad.Series(0).ValueScaleType = ScaleType.Numerical
            Chart_productividad.Series(0).ValueDataMembers.AddRange(New String() {"MetaProd"})

            Chart_productividad.Series(1).ArgumentScaleType = ScaleType.Qualitative
            Chart_productividad.Series(1).ArgumentDataMember = "Fecha"
            Chart_productividad.Series(1).ValueScaleType = ScaleType.Numerical
            Chart_productividad.Series(1).ValueDataMembers.AddRange(New String() {"Productividad"})
            Cursor = Cursors.Default


        Catch ex As Exception
            Cursor = Cursors.Default
            Throw New Exception(ex.Message)
        End Try
    End Sub

    Public Sub CargaPlanNoParte()
        Try

            Dim ds As New DataSet
            Dim revision As String = Consulta_Dato("select revision from erp_ctrl_plan_rev where active = '1'", conexionPlanta)

            _Fecha_Hora_Actual = Consulta_Dato("select getdate()", conexionPlanta) 'New DateTime(Now.Year, Now.Month, Now.Day, 0, 4, 0)
            Dim fecha As Date = New DateTime(_Fecha_Hora_Actual.Year, _Fecha_Hora_Actual.Month, _Fecha_Hora_Actual.Day)

            If _Fecha_Hora_Actual.Hour <= 6 And _Fecha_Hora_Actual.Minute < 50 Then
                fecha = fecha.AddDays(-1)
            End If

            If fecha.DayOfWeek = DayOfWeek.Saturday Then
                fecha = fecha.AddDays(-1)
            End If

            If _var_monitor_line_BK <> "N" And _var_monitor_line_BK <> "" Then
                sql = "select ihs_part_no as NoParte,  qty_plan as CantPlan " & _
                        "from erp_ctrl_plan a left join erp_ctrl_xref_aaids b on b.product_no = a.part_no and b.flow = a.tipo " & _
                        "where rev = '" & revision & "' and date_plan = '" & fecha & "' and tipo like '[PT,ESQ]%' and line_gacs = '" & _var_monitor_line_BK & "' " & _
                        "and shift = '" & _turno & "' and qty_plan > 0 order by ihs_part_no"

            Else
                sql = "select ihs_part_no as NoParte,  qty_plan as CantPlan " & _
                      "from erp_ctrl_plan_SP a left join erp_ctrl_xref_aaids b on b.product_no = a.part_no   " & _
                      "where   date_plan = '" & fecha & "'   and line_gacs = '" & _var_monitor_line & "' " & _
                      "and shift = '" & _turno & "' and qty_plan > 0 order by ihs_part_no"
            End If


            ds = Consulta_Datos(sql, conexionPlanta)
            GridControl_plan_noparte.DataSource = ds.Tables(0)
        Catch ex As Exception
            Throw New Exception(ex.Message)
        End Try
    End Sub



    'Public Sub MuestraProductividad()
    '    Dim ds As New DataSet
    '    Dim planta As String = Configuration.ConfigurationManager.AppSettings("aaids_monitor_plant")
    '    Dim linea As String = Configuration.ConfigurationManager.AppSettings("aaids_monitor_local_line")
    '    Dim turno As String = CB_turno.Text
    '    Dim turno_tress As String
    '    Dim planta_aux As String = ""
    '    Dim mh, pzas, smh, productividad As Decimal
    '    Dim fecha As Date = Consulta_Dato("select convert(char(10), getdate(), 101)", conexionPlanta)
    '    Dim horas As Decimal
    '    Dim no_empleados As Int16

    '    Select Case planta
    '        Case "SAU"
    '            planta_aux = "S"
    '        Case "MAZ"
    '            planta_aux = "M"
    '        Case "FIM"
    '            planta_aux = "F"
    '        Case "CUE"
    '            planta_aux = "C"
    '        Case "SNP"
    '            planta_aux = "P"
    '    End Select

    '    If turno = "1" Then
    '        turno_tress = "02"
    '    Else
    '        turno_tress = "55"
    '    End If

    '    sql = "SP_AAIDS_MONITOR_ABSENCE_COUNT '" & linea & "','" & planta_aux & "','" & Format(DateEdit_inicial.DateTime, "MM/dd/yyyy") & "','" & turno_tress & "'"
    '    no_empleados = Convert.ToInt32(Consulta_Dato(sql, conexionPlanta))
    '    sql = "select count(*) from erp_aaids_movs_operator where line = '" & _var_monitor_line & "' and date = '" & DateEdit_inicial.DateTime.ToShortDateString & "'"
    '    no_empleados = no_empleados + Convert.ToInt32(Consulta_Dato(sql, conexionPlanta))
    '    sql = "SP_AAIDS_MONITOR_PRODUCTION_PARTNO '" & planta & "','" & _var_monitor_line & "', '" & DateEdit_inicial.DateTime.ToShortDateString & "','" & turno & "'"
    '    ds = Consulta_Datos(sql, conexionPlanta)
    '    GridControl2.DataSource = ds.Tables(0)
    '    GridView2.Columns(2).Visible = False
    '    For i = 0 To ds.Tables(0).Rows.Count - 1
    '        pzas = Convert.ToDecimal(GridView2.GetRowCellValue(i, "Produccion").ToString)
    '        smh = Convert.ToDecimal(GridView2.GetRowCellValue(i, "smh").ToString)
    '        mh = mh + (pzas * smh)
    '    Next i
    '    If turno = "1" Then
    '        If DateEdit_inicial.DateTime < fecha Then
    '            'productividad = (mh / (9 * Convert.ToInt32(TB_operadores.Text))) * 100
    '            productividad = (mh / (9 * no_empleados)) * 100
    '        Else
    '            horas = Convert.ToInt32(Consulta_Dato("select datediff(mi,'" & DateEdit_inicial.DateTime.ToShortDateString & " 07:00', getdate())", conexionERP)) / 60
    '            'productividad = (mh / (horas * Convert.ToInt32(TB_operadores.Text))) * 100
    '            productividad = (mh / (horas * no_empleados)) * 100
    '        End If
    '    Else
    '        If DateEdit_inicial.DateTime < fecha Then
    '            'productividad = (mh / (8.5 * Convert.ToInt32(TB_operadores.Text))) * 100
    '            productividad = (mh / (8.5 * no_empleados)) * 100
    '        Else
    '            If turno = "2" Then
    '                horas = Convert.ToInt32(Consulta_Dato("select datediff(mi,'" & DateEdit_inicial.DateTime.ToShortDateString & " 17:00', getdate())", conexionPlanta)) / 60
    '                'productividad = (mh / (horas * Convert.ToInt32(TB_operadores.Text))) * 100
    '                productividad = (mh / (horas * no_empleados)) * 100
    '            Else
    '                horas = Convert.ToInt32(Consulta_Dato("select datediff(mi,dateadd(dd, -1, convert(char(10), getdate(), 101) + ' 17:00') , getdate())", conexionPlanta)) / 60
    '                'productividad = (mh / (horas * Convert.ToInt32(TB_operadores.Text))) * 100
    '                productividad = (mh / (horas * no_empleados)) * 100
    '            End If
    '        End If
    '    End If

    '    TB_productividad.Text = FormatNumber(productividad, 1) & "%"
    'End Sub

    Private Sub Chart_defectos_MouseDown(ByVal sender As System.Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles Chart_defectos.MouseDown
        Try
            Dim hi As ChartHitInfo = Chart_defectos.CalcHitInfo(e.X, e.Y)
            Dim point As SeriesPoint = hi.SeriesPoint
            Dim ds As New DataSet
            Dim Fecha As Date
            If point IsNot Nothing Then
                If _bandera_inprocess_dtl = False Then
                    Cursor = Cursors.WaitCursor
                    LayoutControlItem3.Text = "Regresar"
                    _fecha_inprocess = Convert.ToDateTime(Now.Year & "/" & Now.Month & "/" & point.Argument)
                    If _turno = "1" Then
                        sql = "select defect_nm as Fecha, count(*) as Valor from 	OTHERS_DEFECT_RECORD " & _
                            "where 	line_c = '" & _var_monitor_line & "' and defect_datetime between '" & _fecha_inprocess & " 07:00' and '" & _fecha_inprocess & " 16:59'" & _
                            "group by defect_nm order by defect_nm"
                    Else
                        sql = "select defect_nm as Fecha, count(*) as Valor from 	OTHERS_DEFECT_RECORD " & _
                        "where 	line_c = '" & _var_monitor_line & "' and defect_datetime between '" & _fecha_inprocess & " 17:00' and '" & Convert.ToDateTime(_fecha_inprocess).AddDays(1).ToShortDateString & " 06:49'" & _
                        "group by defect_nm order by defect_nm"
                    End If
                    ds = Consulta_Datos(sql, conexionERP)
                    Chart_defectos.DataSource = Nothing
                    Chart_defectos.DataSource = ds.Tables(0)
                    Chart_defectos.Series(0).ArgumentScaleType = ScaleType.Qualitative
                    Chart_defectos.Series(0).ArgumentDataMember = "Fecha"
                    Chart_defectos.Series(0).ValueScaleType = ScaleType.Numerical
                    Chart_defectos.Series(0).ValueDataMembers.AddRange(New String() {"Valor"})
                    _bandera_inprocess_dtl = True
                    Cursor = Cursors.Default
                Else
                    Dim forma_detalle As New aaids_monitor_defects_dtl
                    forma_detalle.defecto = point.Argument
                    forma_detalle.turno = _turno
                    forma_detalle.fecha = _fecha_inprocess
                    forma_detalle.ShowDialog()
                End If
            End If
        Catch ex As Exception
            Cursor = Cursors.Default
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "SPAAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    'Al dar click sobre una celda en el grid de prod x hora, muestra el detalle de las pzas
    'que se corrieron a esa hora
    Private Sub GridView1_DoubleClick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles GridView1.DoubleClick
        Dim forma As New aaids_monitor_production_dtl
        Try
            If GridView1.FocusedRowHandle <= 8 Then
                Dim hora As String = GridView1.GetRowCellValue(GridView1.FocusedRowHandle, "Hora")
                forma._hora = hora
                forma._turno = _turno
                forma._no_registro = GridView1.FocusedRowHandle
                forma.ShowDialog()
            End If

        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "SPAAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub ChartControl1_ObjectHotTracked(ByVal sender As System.Object, ByVal e As DevExpress.XtraCharts.HotTrackEventArgs) Handles ChartControl1.ObjectHotTracked
        Dim ds As New DataSet
        Dim mensaje As String = ""
        If e.HitInfo.InSeries Then
            Dim point As SeriesPoint = CType(e.AdditionalObject, SeriesPoint)
            Dim argument As String = point.Argument
            ' TODO:// display tooltip
            If e.HitInfo.SeriesPoint Is Nothing Then
                ToolTipController1.HideHint()

            Else
                sql = "select product_no, count(prodlbl_no) from insp_res " & _
                    "where line_c = '" & _var_monitor_line & "' and insp_dt between convert(char(12), getdate(), 101) + ' 06:59' and convert(char(12), getdate(), 101) + ' 16:59' " & _
                    "and caselbl_no is not null group by product_no"
                ds = Consulta_Datos(sql, conexionGACS)
                For i = 0 To ds.Tables(0).Rows.Count - 1
                    mensaje = mensaje & ds.Tables(0).Rows(i)(0).ToString.Trim & ": " & ds.Tables(0).Rows(i)(1).ToString.Trim
                    mensaje = mensaje & vbCrLf
                Next i
                'ToolTipController1.ShowHint(e.HitInfo.SeriesPoint.Argument, Form.MousePosition)
                ToolTipController1.ShowHint(mensaje, Form.MousePosition)
            End If
        End If

    End Sub

    Private Sub LayoutControlItem3_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles LayoutControlItem3.Click
        Try
            'CargaDefectosSem()
            _bandera_inprocess_dtl = False
            LayoutControlItem3.Text = "InProcess"
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "SPAAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub LayoutControlItem4_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles LayoutControlItem4.Click
        Try
            CargaTpoMuertoSem()
            _bandera_tpomuerto_dtl = False
            LayoutControlItem4.Text = "Tiempo Muerto"
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "SPAAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub BarButtonItem1_ItemClick(ByVal sender As System.Object, ByVal e As DevExpress.XtraBars.ItemClickEventArgs)
        Try
            Timer_prod.Enabled = False
            Dim forma As New aaids_monitor_set_goals
            forma.ShowDialog()
            CargaProdHora()
            CargaGrafica()
            Timer_prod.Enabled = True
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "SPAAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub ProdPorNoParte()
        Dim F1 As DateTime
        Dim F2 As DateTime
        Dim FRpt = de_FRpt.DateTime
        If rb_Turno1.Checked Then
            F1 = New DateTime(FRpt.Year, FRpt.Month, FRpt.Day, 7, 0, 0)
            F2 = New DateTime(FRpt.Year, FRpt.Month, FRpt.Day, 16, 59, 59)
        Else
            F1 = New DateTime(FRpt.Year, FRpt.Month, FRpt.Day, 17, 0, 0)
            FRpt = FRpt.AddDays(1)
            F2 = New DateTime(FRpt.Year, FRpt.Month, FRpt.Day, 6, 59, 59)

        End If

        If _var_monitor_line_BK <> "N" And _var_monitor_line_BK <> "" Then
            sql = "select product_no, count(prodlbl_no) as Piezas from insp_res where line_c = '" & _var_monitor_line_BK & _
          "' and insp_dt between '" & F1 & "' and '" & F2 & "' and  wrkproc_c = '" & _var_monitor_station_BK & "' group by product_no, wrkproc_c"
        Else
            sql = "select product_no, count(prodlbl_no) as Piezas        from insp_res where line_c = '" & _var_monitor_line & _
                     "' and insp_dt between '" & F1 & "' and '" & F2 & "' and caselbl_no is not null group by product_no"
        End If


        Dim ds As DataSet
        If conexionGACS <> "" And _var_monitor_line <> "" Then
            ds = Consulta_Datos(sql, conexionGACS) ' conexionERP)  atrgacs.gacs_db.dbo.
            GC_Produccion.DataSource = ds.Tables(0)
        End If
    End Sub

    Private Sub DateEdit1_EditValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles de_FRpt.EditValueChanged
        ProdPorNoParte()

    End Sub

    Private Sub rb_Turno2_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles rb_Turno2.CheckedChanged
        ProdPorNoParte()
    End Sub

    Private Sub aaids_monitor_tv_Activated(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Activated
        ActualizaAsistencia()
    End Sub

    Private Sub BarButtonItem5_ItemClick(ByVal sender As System.Object, ByVal e As DevExpress.XtraBars.ItemClickEventArgs) Handles BarButtonItem5.ItemClick
        Dim forma As New aaids_monitor_layout_admin_pass(3, _var_monitor_line)
        forma.ShowDialog()
    End Sub

    Private Sub BarButtonItem6_ItemClick(ByVal sender As System.Object, ByVal e As DevExpress.XtraBars.ItemClickEventArgs) Handles BarButtonItem6.ItemClick

        Dim forma As New aaids_monitor_unlock_line
        forma._TurnoBloq = _turno
        forma.Show()
    End Sub

    Private Sub BarButtonItem7_ItemClick(ByVal sender As System.Object, ByVal e As DevExpress.XtraBars.ItemClickEventArgs) Handles BarButtonItem7.ItemClick
        Dim forma As New aaids_monitor_set_target_by_hour
        forma.Show()
    End Sub

    Private Sub CambiarLinea()
        Try
            Dim lineasDisponibles As String
            lineasDisponibles = Configuration.ConfigurationManager.AppSettings("aaids_monitor_available_lines")

            If lineasDisponibles = "" Then
                Exit Sub
            End If

            Dim formLin As New aaids_monitor_change_line(lineasDisponibles)
            formLin.ShowDialog()
            Cursor = Cursors.WaitCursor
            ChartControl1.DataSource = Nothing
            Chart_produccion_sem.DataSource = Nothing
            Chart_productividad.DataSource = Nothing
            Chart_tpomuerto.DataSource = Nothing
            Chart_defectos.DataSource = Nothing
            GC_Produccion.DataSource = Nothing

            Text = "AAIDS - " & _var_monitor_line

            MuestraNombreLinea()
            CargaProdHora()

            CargaPlanNoParte()
            MuestraPuntosCambio(conexionERP)
            ReseteaTiempoMuerto()


            Metodo = False
            Cursor = Cursors.Default
        Catch ex As Exception
            Cursor = Cursors.Default
            Throw New Exception(ex.Message)
        End Try
    End Sub

    Private Sub BarButtonItem1_ItemClick_1(ByVal sender As System.Object, ByVal e As DevExpress.XtraBars.ItemClickEventArgs)

    End Sub

    Private Sub BarButtonItem1_ItemClick_2(ByVal sender As System.Object, ByVal e As DevExpress.XtraBars.ItemClickEventArgs) Handles BarButtonItem1.ItemClick


        Dim formaIM As New aaids_monitor_layout_preview(_var_monitor_line)
        formaIM.ShowDialog()
    End Sub

    Private Sub BarButtonItem8_ItemClick(ByVal sender As System.Object, ByVal e As DevExpress.XtraBars.ItemClickEventArgs) Handles BarButtonItem8.ItemClick
        Dim forma As New aaids_monitor_layout_admin_pass(4, _var_monitor_line)
        forma.ShowDialog()
    End Sub

    Private Sub BarButtonItem9_ItemClick(ByVal sender As System.Object, ByVal e As DevExpress.XtraBars.ItemClickEventArgs) Handles BarButtonItem9.ItemClick
        Dim forma As New aaids_monitor_skill_practices
        forma.ShowDialog()
    End Sub

    Private Sub BarButtonItem11_ItemClick(ByVal sender As System.Object, ByVal e As DevExpress.XtraBars.ItemClickEventArgs) Handles BarButtonItem11.ItemClick
        Dim forma As New aaids_qa_circuits_defects
        forma.Show()
    End Sub

    Private Sub lnk_Admin_ItemClick(ByVal sender As System.Object, ByVal e As DevExpress.XtraBars.ItemClickEventArgs) Handles lnk_Admin.ItemClick
        Dim forma As New spaaids_admin
        forma.ShowDialog()
    End Sub

    Private Sub BarButtonItem3_ItemClick_1(ByVal sender As System.Object, ByVal e As DevExpress.XtraBars.ItemClickEventArgs) Handles BarButtonItem3.ItemClick
             Dim forma As New aaids_checklist_mst
        forma.Showdialog()
    End Sub

    Private Sub BarButtonItem13_ItemClick(ByVal sender As System.Object, ByVal e As DevExpress.XtraBars.ItemClickEventArgs) Handles BarButtonItem13.ItemClick
            Dim forma As New aaids_solicitud_materiales
        forma.ShowDialog()
    End Sub

    Private Sub BarButtonItem12_ItemClick(ByVal sender As System.Object, ByVal e As DevExpress.XtraBars.ItemClickEventArgs) Handles BarButtonItem12.ItemClick
           Dim forma As New aaids_templates_ckecklist
        forma.Show  ()
    End Sub

    Private Sub BarButtonItem14_ItemClick(ByVal sender As System.Object, ByVal e As DevExpress.XtraBars.ItemClickEventArgs) Handles BarButtonItem14.ItemClick
        Dim ds As DataSet
        Try
            sql = "select WO from ERP_AAIDS_SP_SHORTPARTNO where fechaplan > getdate()-180 ORDER BY WO"
            ds = Consulta_Datos(sql, conexionERP)
            LU_WO.Properties.DataSource = ds.Tables(0)
            LU_WO.Properties.ValueMember = "WO"
            LU_WO.Properties.DisplayMember = "WO"
            gctWO.Visible = True
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "SPAAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub LinkLabel1_LinkClicked(ByVal sender As System.Object, ByVal e As System.Windows.Forms.LinkLabelLinkClickedEventArgs) Handles LinkLabel1.LinkClicked
        gctWO.Visible = False
        LU_WO.EditValue = Nothing
        gcWO.DataSource = Nothing
    End Sub

    Private Sub LU_WO_EditValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles LU_WO.EditValueChanged
        Dim ds As DataSet
        Try
            If LU_WO.Text.Trim <> "" Then
                sql = " SP_AAIDS_REPORTE_ESTATUS_SPAAIDS '" & LU_WO.Text.Trim & "'"
                ds = Consulta_Datos(sql, conexionERP)
                gcWO.DataSource = ds.Tables(0)
            End If
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "SPAAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub LinkLabel2_LinkClicked(ByVal sender As System.Object, ByVal e As System.Windows.Forms.LinkLabelLinkClickedEventArgs) Handles LinkLabel2.LinkClicked
        Dim nombreXls As String
        Try
            nombreXls = My.Computer.FileSystem.SpecialDirectories.Desktop & "\RptSPAAIDS_wo" & LU_WO.Text.Trim & ".xls"
            gcWO.ExportToXls(nombreXls)
            Process.Start(nombreXls)
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "SPAAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub rb_fech_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles rb_fech.CheckedChanged
        If rb_fech.Checked Then
            de_woFecha.Enabled = True
            LU_WO.Enabled = False
            de_fechaWO2.Enabled = True
        Else
            de_fechaWO2.Enabled = False
            de_woFecha.Enabled = False
            LU_WO.Enabled = True
        End If
    End Sub

    Private Sub de_woFecha_EditValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles de_woFecha.EditValueChanged
        Dim ds As DataSet
        Try
            If de_woFecha.Text.Trim <> "" And de_fechaWO2.Text.Trim <> "" And rb_fech.Checked Then
                sql = " [SP_AAIDS_REPORTE_ESTATUS_SPAAIDS_FECHAs] '" & de_woFecha.Text.Trim & "', '" & de_fechaWO2.Text.Trim & "'"
                ds = Consulta_Datos(sql, conexionERP)
                gcWO.DataSource = ds.Tables(0)
                gvWO.BestFitColumns()
            End If
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "SPAAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub de_fechaWO2_EditValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles de_fechaWO2.EditValueChanged
        Dim ds As DataSet
        Try
            If de_woFecha.Text.Trim <> "" And de_fechaWO2.Text.Trim <> "" And rb_fech.Checked Then
                sql = " [SP_AAIDS_REPORTE_ESTATUS_SPAAIDS_FECHAs] '" & de_woFecha.Text.Trim & "', '" & de_fechaWO2.Text.Trim & "'"
                ds = Consulta_Datos(sql, conexionERP)
                gcWO.DataSource = ds.Tables(0)
                gvWO.BestFitColumns()
            End If
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "SPAAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub
End Class