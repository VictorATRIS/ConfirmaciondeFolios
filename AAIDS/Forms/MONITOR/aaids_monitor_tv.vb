Option Strict Off
Option Explicit On

Imports DevExpress.XtraCharts
Imports Microsoft.VisualBasic
Imports System.Windows
Imports System.Windows.Controls.Primitives
Imports System.Windows.Input
Imports DevExpress.Charts
Imports System.Threading
Imports System.Globalization
Imports DevExpress.XtraEditors
Imports DevExpress.Utils.Menu
Imports DevExpress.Utils


'Module InpOut32_Declarations
'    'Inp and Out declarations for port I/O using inpout32.dll.
'    Public Declare Function Inp Lib "inpout32.dll" Alias "Inp32" (ByVal PortAddress As Short) As Short
'    Public Declare Sub Out Lib "inpout32.dll" Alias "Out32" (ByVal PortAddress As Short, ByVal Value As Short)
'End Module

Public Class aaids_monitor_tv
    Dim sql, _turno As String
    Dim Metodo As Boolean
    Dim _revision As String
    Dim _tpo_turno As Int16
    Dim _IntervaloGraficas, _TM_Activo As Boolean
    Dim MesAnt As Integer
    Dim _NoPuede_Cerrar As Boolean

    Dim _UltimoReng As Integer


    'Private ToolTipEnabled As DefaultBoolean

    'VARIABLES PARA AGREGAR COMENTARIOS EN LA TABLA

    'Public Property Argument() As String
    '        Public Property Value() As Double
    '        Public Property Comment() As String
    '        Public Sub New(ByVal arguments As String, ByVal value As Double, ByVal comment As String)
    '    Argument = arguments
    '    Me.Value = value
    '    Me.Comment = comment
    'End Sub
    Private comments As Dictionary(Of CommentCoordinates2, String)
    Dim bandedView As New DevExpress.XtraGrid.Views.BandedGrid.BandedGridView()

    Dim _fecha_ini, _fecha_fin, _fecha_inprocess, _fecha_tpomuerto, _Fecha_hoy, _Fecha_Hora_Actual, _FechaInicioTurno As DateTime
    Dim _bandera_inprocess_dtl As Boolean = False
    Dim _bandera_tpomuerto_dtl As Boolean = False

    Public Sub CargaAherencia()
        Dim ds As DataSet
        Dim plant As String
        Try
            plant = Configuration.ConfigurationManager.AppSettings("aaids_monitor_plant")
            sql = "SP_AAIDS_CONSULTA_ADHERENCIA_LINEA '" & _var_monitor_line & "', '" & plant & "'"
            ds = Consulta_Datos(sql, conexionERP)
            GridControlAdherencia.DataSource = ds.Tables(0)
            GridView1.BestFitColumns()
        Catch ex As Exception
            Throw New Exception(ex.Message)
        End Try
    End Sub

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
            DevExpress.LookAndFeel.UserLookAndFeel.Default.SetSkinStyle("Blue")
            '  _var_monitor_attend = "0"


            sql = "SP_CONFIG_VALIDA_REVISION_SISTEMA 'AAIDS', '" & _RevisionSISTEMA & "'"
            If Not Existe_Dato(sql, conexionERP) Then
                DevExpress.XtraEditors.XtraMessageBox.Show("La revision del AAIDS no es la actual, favor de actualizar", "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Warning)

                Close()
                Exit Sub
            End If
            If _RevisionPrueba = 1 Then
                lbl_rev.Text = "**Pruebas** Rev. " & _RevisionSISTEMA
                Lbl_linea_nm.BackColor = Color.Orange
            Else
                lbl_rev.Text = "Rev. " & _RevisionSISTEMA
            End If

            _turno = DeterminaTurno()
            _Fecha_Hora_Actual = Consulta_Dato("select getdate()", conexionERP)
            _fecha_ini = New DateTime(_Fecha_Hora_Actual.Year, _Fecha_Hora_Actual.Month, _Fecha_Hora_Actual.Day)
            _Fecha_hoy = _fecha_ini
            _fecha_ini = _fecha_ini.Year & "/" & _fecha_ini.Month & "/01"
            _fecha_fin = DateSerial(Year(_fecha_ini), Month(_fecha_ini) + 1, 0)
            _IntervaloGraficas = Configuration.ConfigurationManager.AppSettings("aaids_graficas")
            _var_monitor_segundos_tm = Configuration.ConfigurationManager.AppSettings("aaids_minimo_segundos_tm")
            file_path = Configuration.ConfigurationManager.AppSettings("aaids_ruta_guarda")
            AddHandler GridView1.ShowGridMenu, AddressOf gv_ShowGrid

            'System.Diagnostics.Process.Start("DateFormat.exe")
            Thread.CurrentThread.CurrentCulture = CultureInfo.CreateSpecificCulture("en-US")
            Thread.CurrentThread.CurrentCulture.DateTimeFormat.DateSeparator = "/"
            Thread.CurrentThread.CurrentCulture.DateTimeFormat.ShortDatePattern = "MM/dd/yyyy"

            Select Case Configuration.ConfigurationManager.AppSettings("aaids_monitor_plant")
                Case "SAU"
                    conexionPlanta = DesencriptaCadenaConexion(Configuration.ConfigurationManager.ConnectionStrings("ERP_cnn").ConnectionString)
                    conexionGACS = DesencriptaCadenaConexion(Configuration.ConfigurationManager.ConnectionStrings("GACS_cnn").ConnectionString)
                Case "CME"
                    conexionPlanta = DesencriptaCadenaConexion(Configuration.ConfigurationManager.ConnectionStrings("CUE_ERP_cnn").ConnectionString)
                    conexionGACS = DesencriptaCadenaConexion(Configuration.ConfigurationManager.ConnectionStrings("CUE_GACS_cnn").ConnectionString)
                Case "MAZ"
                    conexionPlanta = DesencriptaCadenaConexion(Configuration.ConfigurationManager.ConnectionStrings("MAZ_ERP_cnn").ConnectionString)
                    conexionGACS = DesencriptaCadenaConexion(Configuration.ConfigurationManager.ConnectionStrings("MAZ_GACS_cnn").ConnectionString)
                Case "FIM"
                    conexionPlanta = DesencriptaCadenaConexion(Configuration.ConfigurationManager.ConnectionStrings("FIM_ERP_cnn").ConnectionString)
                    conexionGACS = DesencriptaCadenaConexion(Configuration.ConfigurationManager.ConnectionStrings("FIM_GACS_cnn").ConnectionString)
                Case "SNP"
                    conexionPlanta = DesencriptaCadenaConexion(Configuration.ConfigurationManager.ConnectionStrings("SNP_ERP_cnn").ConnectionString)
                    conexionGACS = DesencriptaCadenaConexion(Configuration.ConfigurationManager.ConnectionStrings("SNP_GACS_cnn").ConnectionString)
                Case "HA"
                    conexionPlanta = DesencriptaCadenaConexion(Configuration.ConfigurationManager.ConnectionStrings("HGO_ERP_cnn").ConnectionString)
                    conexionGACS = DesencriptaCadenaConexion(Configuration.ConfigurationManager.ConnectionStrings("HGO_GACS_cnn").ConnectionString)
                Case "RIO"
                    conexionPlanta = DesencriptaCadenaConexion(Configuration.ConfigurationManager.ConnectionStrings("RIO_ERP_cnn").ConnectionString)
                    conexionGACS = DesencriptaCadenaConexion(Configuration.ConfigurationManager.ConnectionStrings("RIO_GACS_cnn").ConnectionString)
                Case Else
                    conexionPlanta = DesencriptaCadenaConexion(Configuration.ConfigurationManager.ConnectionStrings("ERP_cnn").ConnectionString)
                    conexionGACS = DesencriptaCadenaConexion(Configuration.ConfigurationManager.ConnectionStrings("GACS_cnn").ConnectionString)

            End Select
            _var_monitor_line = Configuration.ConfigurationManager.AppSettings("aaids_monitor_line")
            _var_monitor_lineMASTER = Configuration.ConfigurationManager.AppSettings("aaids_monitor_line")

            _var_monitor_plant = Configuration.ConfigurationManager.AppSettings("aaids_monitor_plant")

            _var_monitor_line_BK = Configuration.ConfigurationManager.AppSettings("aaids_monitor_lineBK")
            _var_monitor_station_BK = Configuration.ConfigurationManager.AppSettings("aaids_monitor_stationBK")

            Timer_prod.Interval = Configuration.ConfigurationManager.AppSettings("aaids_monitor_interval")
            SerialPort1.PortName = Configuration.ConfigurationManager.AppSettings("aaids_monitor_port")
            'If SerialPort1.IsOpen Then
            '    DevExpress.XtraEditors.XtraMessageBox.Show("El puerto ya se encuentra abierto. Favor de verificar", "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
            '    Application.Exit()
            '    Exit Sub
            'Else
            '    SerialPort1.Open()
            '    SerialPort1.DtrEnable = True
            'End If

            If SerialPort1.IsOpen Then
                DevExpress.XtraEditors.XtraMessageBox.Show("El puerto ya se encuentra abierto. No se podra realizar el metodo de insercion", "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Timer1.Enabled = False
                'Close()
                Exit Sub
            Else
                Try
                    SerialPort1.Open()
                    Timer1.Enabled = True
                    SerialPort1.DtrEnable = True
                    _TM_Activo = True
                Catch ex As Exception
                    _TM_Activo = False
                    DevExpress.XtraEditors.XtraMessageBox.Show("Error con el puerto COM. No se contara tiempo muerto del conveyor", "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    Timer1.Enabled = False
                End Try
            End If

            If _var_monitor_line_BK <> "N" And _var_monitor_line_BK <> "" Then
                Text = "AAIDS BK - " & _var_monitor_line
            Else
                Text = "AAIDS - " & _var_monitor_line
            End If
            PictureEdit1.Image = Image.FromFile(Application.StartupPath & "\auto.jpg")
            'Se dispara el evento checked change y carga las graficas:
            '*'BarCheckItem1.Checked = True
            ''''''''''''''''''''''''''''''''''''''''''''''''''''''''''
            MuestraNombreLinea()
            CargaProdHora()
            'PruebaComentariosChart()

            'If Configuration.ConfigurationManager.AppSettings("aaids_display_defect").ToUpper = "S" Then

            '    '--------------------------CODIGO PARA MANDA A SEGUNDA PANTALLA------------------------------------------
            '    Dim posicion As Point 'Punto de control
            '    Dim display As New aaids_monitor_defect_day
            '    Try
            '        display.Location = New Point(Screen.AllScreens(1).Bounds.X, Screen.AllScreens(1).Bounds.Y)
            '    Catch
            '        display.Location = New Point(0, 0)
            '    End Try

            '    display.Show()
            '    '----------------------------------------------------------------------------------------------------------
            'End If
            cargaAherencia()
            CargaPlanNoParte()
            MuestraPuntosCambio(conexionERP)
            ReseteaTiempoMuerto()
            If Configuration.ConfigurationManager.AppSettings("aaids_practicas_etto").ToUpper = "N" Then
                BarButtonItem9.Visibility = DevExpress.XtraBars.BarItemVisibility.Never
            End If

            If Existe_Dato("select * FROM            ERP_AAIDS_SETTINGS where parametro = 'GraficosTodos' and valor = 'N'", conexionERP) Then
                BarCheckItem1.Visibility = DevExpress.XtraBars.BarItemVisibility.Never
                BarCheckItem2.Visibility = DevExpress.XtraBars.BarItemVisibility.Never
            End If

            _NoPuede_Cerrar = True
            TimerDowntime.Enabled = True

            Metodo = False

            Cursor = Cursors.Default
        Catch ex As Exception
            Cursor = Cursors.Default
            Timer1.Enabled = False
            Timer_prod.Enabled = False
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Timer1.Enabled = True
            Timer_prod.Enabled = True
        End Try
    End Sub

    Private Sub ReseteaTiempoMuerto()
        Dim fechaHOy As DateTime
        Try
            fechaHOy = Consulta_Dato("select getdate()", conexionERP)
            sql = "select * from ERP_AAIDS_DOWNTIME_TIME where Line_c = '" & _var_monitor_line & "' and Status = 1 "
            Dim ds As DataSet
            ds = Consulta_Datos(sql, conexionERP)
            If ds.Tables(0).Rows.Count > 0 Then
                Dim fecha_ini As DateTime
                Dim minutos As Double
                fecha_ini = ds.Tables(0).Rows(0)("Init_Downtime")
                minutos = DateDiff(DateInterval.Second, fecha_ini, fechaHOy)
                minutos = minutos / 60
                If minutos > 0.185 Then
                    sql = "delete ERP_AAIDS_DOWNTIME_TMP where line_c = '" & _var_monitor_line & "'"
                    Executa_Query(sql, conexionERP)

                    sql = "insert into   ERP_AAIDS_DOWNTIME values('" & _var_monitor_line & "','','" & fecha_ini & "',getdate(),getdate()," & _
                     minutos & ",'','','','','','',getdate())"
                    '    Executa_Query(sql, conexionERP)
                    sql = "update ERP_AAIDS_DOWNTIME_TIME set init_downtime = null, end_downtime = null, status = 0, department = null where line_c = '" & _var_monitor_line & "'"
                    Executa_Query(sql, conexionERP)
                End If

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
                sql = "select name from ERP_CTRL_XREF_AAIDS where line_gacs = '" & _var_monitor_lineMASTER & "'"
                _var_monitor_line_nmMASTER = Consulta_Dato(sql, conexionPlanta)
            Else
                DevExpress.XtraEditors.XtraMessageBox.Show("No existe linea cargada en XREF", "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Application.Exit()
            End If
        Catch ex As Exception
            Throw New Exception(ex.Message)
        End Try
    End Sub


    Public Sub CargaProdHora()
        Try
            '----------SECCION PARA AGREGAR COMENTARIOS
            comments = New Dictionary(Of CommentCoordinates2, String)()
            AddHandler GridView1.CustomDrawCell, AddressOf gv_CustomDrawCell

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
                _UltimoReng = GridView1.RowCount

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
                    sql = "SP_AAIDS_MONITOR_PROD_BYHOUR_1SHIFT   '" & _var_monitor_line & "'"
                    _tpo_turno = Consulta_Dato("select top 1 time_shift from  ERP_AAIDS_PRODUCTION_HOURS_TARGET where line_c = '" & _var_monitor_line & "' and shift = '1'", conexionPlanta)
                Else
                    _tpo_turno = Consulta_Dato("select top 1 time_shift from  ERP_AAIDS_PRODUCTION_HOURS_TARGET where line_c = '" & _var_monitor_line & "' and shift = '2'", conexionPlanta)
                    If _turno = "2" Then

                        sql = "SP_AAIDS_MONITOR_PROD_BYHOUR_2SHIFT   '" & _var_monitor_line & "'"
                    Else
                        sql = "SP_AAIDS_MONITOR_PROD_BYHOUR_3SHIFT   '" & _var_monitor_line & "'"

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
                _UltimoReng = GridView1.RowCount
                GridView1.SetRowCellValue(ds.Tables(0).Rows.Count - 1, "Hora", "Total:")
                GridView1.SetRowCellValue(ds.Tables(0).Rows.Count - 1, "Produccion", prod)
                GridView1.SetRowCellValue(ds.Tables(0).Rows.Count - 1, "Defectos", defectos)
                GridView1.SetRowCellValue(ds.Tables(0).Rows.Count - 1, "TpoMuerto", tpomuerto)
                GridView1.SetRowCellValue(ds.Tables(0).Rows.Count - 1, "Meta", meta)



                'GridView1.SetRowCellValue(ds.Tables(0).Rows.Count - 11, "Produccion", 9)
                'GridView1.SetRowCellValue(ds.Tables(0).Rows.Count - 11, "Dif", 0)

                'GridView1.SetRowCellValue(ds.Tables(0).Rows.Count - 10, "Produccion", 10)
                'GridView1.SetRowCellValue(ds.Tables(0).Rows.Count - 10, "Dif", 0)

                'GridView1.SetRowCellValue(ds.Tables(0).Rows.Count - 9, "Produccion", 13)
                'GridView1.SetRowCellValue(ds.Tables(0).Rows.Count - 9, "Dif", 0)

                'GridView1.SetRowCellValue(ds.Tables(0).Rows.Count - 8, "Produccion", 14)
                'GridView1.SetRowCellValue(ds.Tables(0).Rows.Count - 8, "Dif", 1)


                'GridView1.SetRowCellValue(ds.Tables(0).Rows.Count - 7, "Produccion", 12)
                'GridView1.SetRowCellValue(ds.Tables(0).Rows.Count - 7, "Dif", 1)



                'GridView1.SetRowCellValue(ds.Tables(0).Rows.Count - 6, "Produccion", 6)
                'GridView1.SetRowCellValue(ds.Tables(0).Rows.Count - 6, "Defectos", 1)
                'GridView1.SetRowCellValue(ds.Tables(0).Rows.Count - 6, "Dif", 0)

                'GridView1.SetRowCellValue(ds.Tables(0).Rows.Count - 5, "Produccion", 12)
                'GridView1.SetRowCellValue(ds.Tables(0).Rows.Count - 5, "TpoMuerto", 5.4)
                'GridView1.SetRowCellValue(ds.Tables(0).Rows.Count - 5, "Dif", -1)

                'GridView1.SetRowCellValue(ds.Tables(0).Rows.Count - 4, "Produccion", 11)
                'GridView1.SetRowCellValue(ds.Tables(0).Rows.Count - 4, "Dif", -3)

                'GridView1.SetRowCellValue(ds.Tables(0).Rows.Count - 3, "Produccion", 10)
                'GridView1.SetRowCellValue(ds.Tables(0).Rows.Count - 3, "Dif", -5)

                'GridView1.SetRowCellValue(ds.Tables(0).Rows.Count - 2, "Produccion", 6)
                'GridView1.SetRowCellValue(ds.Tables(0).Rows.Count - 2, "Dif", -5)

                'GridView1.SetRowCellValue(ds.Tables(0).Rows.Count - 1, "Produccion", 103)




                GridView1.Columns(0).Width = 140
                'GridView1.Columns(1).Width = 80
                'GridView1.Columns(2).Width = 80
                'GridView1.Columns(3).Width = 80
                'GridView1.Columns(4).Width = 80
                GridView1.Columns(6).Width = 45

                CargaComentarios()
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

        If _var_monitor_line_BK <> "N" And _var_monitor_line_BK <> "" Then
            If _turno = "1" Then
                sql = "SP_AAIDS_MONITOR_PRODUCTION_1SHIFT_BK '" & _revision & "','" & _var_monitor_line & "','" & _var_monitor_plant & "','" & fecha.ToShortDateString & "'"
            Else
                sql = "SP_AAIDS_MONITOR_PRODUCTION_2SHIFT_BK '" & _revision & "','" & _var_monitor_line & "','" & _var_monitor_plant & "','" & fecha.ToShortDateString & "'"
            End If
        Else
            If _turno = "1" Then
                sql = "SP_AAIDS_MONITOR_PRODUCTION_1SHIFT '" & _revision & "','" & _var_monitor_line & "','" & _var_monitor_plant & "','" & fecha.ToShortDateString & "'"
            Else
                If fecha.Hour < 7 Then
                    fecha = fecha.AddDays(-1)
                End If
                sql = "SP_AAIDS_MONITOR_PRODUCTION_2SHIFT '" & _revision & "','" & _var_monitor_line & "','" & _var_monitor_plant & "','" & fecha.ToShortDateString & "'"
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
                sql = "SP_AAIDS_MONITOR_PRODUCTION_1SHIFT '" & _revision & "','" & _var_monitor_line & "','" & _var_monitor_plant & "','" & fecha.ToShortDateString & "'"
            Else
                If fecha.Hour < 7 Then
                    fecha = fecha.AddDays(-1)
                End If
                sql = "SP_AAIDS_MONITOR_PRODUCTION_2SHIFT '" & _revision & "','" & _var_monitor_line & "','" & _var_monitor_plant & "','" & fecha.ToShortDateString & "'"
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

            sql = "select count(*) from erp_aaids_change_points_certif where line = '" & _var_monitor_line & "' and date = '" & fecha & _
           "' and   shift = '" & _turno & "' "
            p_de_cambio = Consulta_Dato(sql, conexionERP)

            _var_monitor_attend = asistencias
            Lbl_formacion.Text = "Formacion: " & formacion
            Lbl_asistencia.Text = "Asistencia: " & asistencias
            Lbl_pdecambio.Text = "P. de Cambio: " & p_de_cambio
        Catch ex As Exception
            Throw New Exception(ex.Message)
        End Try
    End Sub

    Private Sub Timer1_Tick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Timer1.Tick
        '  Dim valor As String
        ' Dim forma As New aaids_monitor_downtime
        Try

            If _TM_Activo Then
                If SerialPort1.IsOpen Then
                    If SerialPort1.CDHolding Then

                        SerialPort1.Close()
                        OpenSubForm(aaids_monitor_downtime)

                        '  CargaProdHora()
                        '   CargaGrafica()
                        '  CargaTpoMuertoSem()

                        'Else
                        '    If SerialPort1.DsrHolding Then
                        '        SerialPort1.Close()
                        '        OpenSubForm(aaids_monitor_downtime)
                        '    End If
                    End If
                End If
                If Not FormOpen(aaids_monitor_downtime) Then
                    If SerialPort1.IsOpen Then
                    Else
                        SerialPort1.Open()
                        SerialPort1.DtrEnable = True
                    End If
                End If
            End If

        Catch ex As Exception
            Cursor = Cursors.Default
            Timer1.Enabled = False
            Timer_prod.Enabled = False
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Timer1.Enabled = True
            Timer_prod.Enabled = True
        End Try
    End Sub

    Private Sub aaids_monitor_FormClosed(ByVal sender As System.Object, ByVal e As System.Windows.Forms.FormClosedEventArgs) Handles MyBase.FormClosed

        Try
            TimerDowntime.Enabled = False
            If Not Metodo Then

                ReseteaTiempoMuerto()

                Application.Exit()
            End If
        Catch ex As Exception

        End Try


    End Sub

    Private Sub Timer_prod_Tick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Timer_prod.Tick
        Try
            _Fecha_Hora_Actual = Consulta_Dato("select getdate()", conexionERP)
            _turno = DeterminaTurno()

            If _Fecha_Hora_Actual.Hour > 16 Then 'turno 2
                _FechaInicioTurno = New DateTime(_Fecha_Hora_Actual.Year, _Fecha_Hora_Actual.Month, _Fecha_Hora_Actual.Day, 17, 0, 0)
            Else
                If _Fecha_Hora_Actual.Hour < 7 Then 'turno 2 siguiente dia
                    _FechaInicioTurno = New DateTime(_Fecha_Hora_Actual.Year, _Fecha_Hora_Actual.Month, _Fecha_Hora_Actual.Day, 17, 0, 0)
                    _FechaInicioTurno = DateAdd(DateInterval.Day, -1, _FechaInicioTurno)

                Else 'turno 1
                    _FechaInicioTurno = New DateTime(_Fecha_Hora_Actual.Year, _Fecha_Hora_Actual.Month, _Fecha_Hora_Actual.Day, 7, 0, 0)

                End If
            End If

            Cursor = Cursors.WaitCursor
            If SerialPort1.IsOpen Then
                SerialPort1.Write(Consulta_Defectos_turno())
            End If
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
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Timer1.Enabled = True
            Timer_prod.Enabled = True
        End Try
    End Sub

    'Se dispara al dar clic a la grafica de tpo muerto
    Private Sub ChartControl2_MouseDown(ByVal sender As System.Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles Chart_tpomuerto.MouseDown
        'Dim hi As ChartHitInfo = Chart_tpomuerto.CalcHitInfo(e.X, e.Y)
        'Dim point As SeriesPoint = hi.SeriesPoint
        'Dim ds As DataSet
        'Dim forma_detalle As New frm_registro_coms_prod
        'var_graphic_comment = "TM"
        'Try
        '    If point IsNot Nothing Then
        '        sql = "SELECT Line_c, Down_time, Prod_date, Comment FROM ERP_AAIDS_DOWN_TIME_COMMENTS WHERE Line_c = '" & _var_monitor_line & "' AND day(Prod_date)  = '" & Replace(point.Argument, "*", "") & "'"
        '        If Existe_Dato(sql, conexionERP) Then
        '            sql = "SELECT Line_c, Down_time, Prod_date, Comment FROM ERP_AAIDS_DOWN_TIME_COMMENTS WHERE Line_c = '" & _var_monitor_line & "' AND day(Prod_date)  = '" & Replace(point.Argument, "*", "") & "'"
        '            ds = Consulta_Datos(sql, conexionERP)
        '            If ds.Tables(0).Rows.Count > 0 Then
        '                forma_detalle.lbl_linea.Text = ds.Tables(0).Rows(0)("Line_c")
        '                forma_detalle.LabelControl4.Text = "TM:"
        '                forma_detalle.lbl_prod.Location = New Point(58, 56)
        '                forma_detalle.lbl_prod.Text = ds.Tables(0).Rows(0)("Down_time")
        '                forma_detalle.RichTextBox1.Text = ds.Tables(0).Rows(0)("Comment")
        '                forma_detalle.lbl_date.Text = Replace(ds.Tables(0).Rows(0)("Prod_date"), "*", "")
        '                forma_detalle.ShowDialog()
        '                CargaTpoMuertoSem()
        '            End If
        '        Else
        '            forma_detalle.lbl_linea.Text = _var_monitor_line
        '            forma_detalle.LabelControl4.Text = "TM:"
        '            forma_detalle.lbl_prod.Location = New Point(58, 56)
        '            forma_detalle.lbl_prod.Text = point.Values(0).ToString
        '            forma_detalle.lbl_date.Text = Month(Today).ToString + "/" + Replace(point.Argument, "*", "") + "/" + Year(Today).ToString
        '            forma_detalle.ShowDialog()
        '            CargaTpoMuertoSem()
        '        End If
        '    End If
        'Catch ex As Exception
        '    Cursor = Cursors.Default
        '    DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "CAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        'End Try


        Try
            Dim hi As ChartHitInfo = Chart_tpomuerto.CalcHitInfo(e.X, e.Y)
            Dim point As SeriesPoint = hi.SeriesPoint
            Dim ds As New DataSet
            Dim fechaRptIni As DateTime = DateAdd(DateInterval.Month, MesAnt, _fecha_ini)
            If point IsNot Nothing Then
                If _bandera_tpomuerto_dtl = False Then
                    Cursor = Cursors.WaitCursor
                    LayoutControlItem4.Text = "Regresar"
                    _fecha_tpomuerto = Convert.ToDateTime(fechaRptIni.Year & "/" & fechaRptIni.Month & "/" & point.Argument)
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
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try




    End Sub

    Private Sub GridView1_RowCellStyle(ByVal sender As System.Object, ByVal e As DevExpress.XtraGrid.Views.Grid.RowCellStyleEventArgs) Handles GridView1.RowCellStyle

        Try
            'If e.RowHandle < 0 Or e.RowHandle = 11 Then
            '    Exit Sub
            'End If
            'If e.Column.ColumnHandle = 6 Then
            '    If Convert.ToDecimal(e.CellValue.ToString) > 0 Then
            '        e.Appearance.ForeColor = Color.Red
            '    Else
            '        e.Appearance.ForeColor = Color.Black
            '    End If
            'End If
            'If e.RowHandle = 10 Then
            '    If e.Column.ColumnHandle <> 6 Then
            '        e.Appearance.ForeColor = Color.Blue
            '    End If
            'End If
            'If e.Column.ColumnHandle = 2 And e.RowHandle < 9 Then
            '    If Convert.ToInt32(e.CellValue.ToString) < Convert.ToInt32(GridView1.GetRowCellValue(e.RowHandle, "Meta").ToString) Then
            '        e.Appearance.ForeColor = Color.Red
            '    Else
            '        e.Appearance.ForeColor = Color.Green
            '    End If
            'End If
            'If e.Column.ColumnHandle = 4 And e.RowHandle < 9 Then
            '    If Convert.ToInt32(e.CellValue.ToString) < 0 Then
            '        e.Appearance.ForeColor = Color.Red
            '    Else
            '        e.Appearance.ForeColor = Color.Green
            '    End If
            'End If
             
            If e.RowHandle < 0 Or e.RowHandle = _UltimoReng Then
                Exit Sub
            End If
            If e.Column.ColumnHandle = 6 Then
                If e.CellValue.ToString <> "" Then
                    If Convert.ToDecimal(e.CellValue.ToString) > 0 Then
                        e.Appearance.ForeColor = Color.Red
                    Else
                        e.Appearance.ForeColor = Color.Black
                    End If
                End If


            End If
            If e.RowHandle = IIf(_turno = 1, 10, 9) Then
                If e.Column.ColumnHandle <> 6 Then
                    e.Appearance.ForeColor = Color.Blue
                End If
            End If
            If e.Column.ColumnHandle = 2 And e.RowHandle < _UltimoReng - 1 Then
                If e.CellValue.ToString <> "" Then
                    If Convert.ToInt32(e.CellValue.ToString) < Convert.ToInt32(GridView1.GetRowCellValue(e.RowHandle, "Meta").ToString) Then
                        e.Appearance.ForeColor = Color.Red
                    Else
                        e.Appearance.ForeColor = Color.Green
                    End If
                End If
            End If
            If e.Column.ColumnHandle = 4 And e.RowHandle < _UltimoReng - 1 Then
                If e.CellValue.ToString <> "" Then
                    If Convert.ToInt32(e.CellValue.ToString) < 0 Then
                        e.Appearance.ForeColor = Color.Red
                    Else
                        e.Appearance.ForeColor = Color.Green
                    End If
                End If
            End If
        Catch ex As Exception
            Cursor = Cursors.Default
            Timer1.Enabled = False
            Timer_prod.Enabled = False
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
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
                    'Case Keys.F3
                    '    Timer_prod.Enabled = False
                    '    Dim forma As New aaids_monitor_productivity
                    '    forma.ShowDialog()
                    '    Timer_prod.Enabled = True
                Case Keys.F4
                    Timer_prod.Enabled = False
                    Dim forma As New aaids_monitor_defects
                    forma.ShowDialog()
                    Timer_prod.Enabled = True

                Case Keys.F5 'DESBLOQUEO DE LINEA
                    Timer_prod.Enabled = False
                    Dim forma As New aaids_monitor_unlock_line
                    forma._TurnoBloq = _turno

                    forma.ShowDialog()
                    Timer_prod.Enabled = True
                Case Keys.F6 ' checklist templates
                    Timer_prod.Enabled = False
                    Dim forma As New aaids_templates_ckecklist
                    forma.ShowDialog()
                    Timer_prod.Enabled = True

                Case Keys.F7    'registro checklist

                    OpenSubForm(aaids_checklist_mst)

                Case Keys.F8
                    OpenSubForm(aaids_monitor_im)
                Case Keys.F3
                    OpenSubForm(aaids_monitor_seguimiento_contramedidas)


                Case Keys.F9


                    Dim formaIM As New aaids_monitor_layout_preview(_var_monitor_line)
                    formaIM.ShowDialog()
                Case Keys.F10
                    sql = "select * from ERP_AAIDS_DOWNTIME_TIME  where Status > 0 and line_c = '" & _var_monitor_lineMASTER & "' "
                    If Existe_Dato(sql, conexionERP) Then
                        Exit Select
                    End If

                    Timer_prod.Enabled = False
                    CambiarLinea()
                    Timer_prod.Enabled = True
                Case Keys.F11
                    OpenSubForm(aaids_monitor_skill_practices)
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
                    TimerDowntime_Tick(Nothing, Nothing)
            End Select
        Catch ex As Exception
            Cursor = Cursors.Default
            Timer1.Enabled = False
            Timer_prod.Enabled = False
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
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
            '    DevExpress.XtraEditors.XtraMessageBox.Show("La cantidad de operadores es incorrecta", "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
            'End If
        Catch ex As Exception
            Cursor = Cursors.Default
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub BarButtonItem2_ItemClick(ByVal sender As System.Object, ByVal e As DevExpress.XtraBars.ItemClickEventArgs) Handles BarButtonItem2.ItemClick
        Dim forma As New aaids_monitor_absences
        forma.ShowDialog()
    End Sub

    Private Sub BarButtonItem3_ItemClick(ByVal sender As System.Object, ByVal e As DevExpress.XtraBars.ItemClickEventArgs) Handles BarButtonItem3.ItemClick
        '  Dim forma As New aaids_monitor_change_points
        '  forma.ShowDialog()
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

                sql = "SP_AAIDS_MONITOR_PLAN_VS_REAL '" & revision & "','" & _var_monitor_line & "','" & _turno & "','" & _var_monitor_plant & "','" & _fecha_ini & "','" & _fecha_fin & "'"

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
        Dim dsTM As DataSet
        Dim minutos As Double
        Dim fechaRptIni, fechaRptFin As DateTime

        Try
            Dim ds As New DataSet
            fechaRptIni = DateAdd(DateInterval.Month, MesAnt, _fecha_ini)
            fechaRptFin = DateAdd(DateInterval.Month, MesAnt, _fecha_fin)

            If fechaRptIni > Today Then
                MesAnt = 0
                Exit Sub
            End If

            sql = "SP_AAIDS_MONITOR_DOWNTIME_WEEK '" & _var_monitor_line & "','" & fechaRptIni & "','" & fechaRptFin & "','" & _turno & "'"
            ds = Consulta_Datos(sql, conexionPlanta)
            Chart_tpomuerto.DataSource = Nothing
            Chart_tpomuerto.DataSource = ds.Tables(0)
            Chart_tpomuerto.Series(0).ArgumentScaleType = ScaleType.Qualitative
            Chart_tpomuerto.Series(0).ArgumentDataMember = "Fecha"
            Chart_tpomuerto.Series(0).ValueScaleType = ScaleType.Numerical
            Chart_tpomuerto.Series(0).ValueDataMembers.AddRange(New String() {"TpoMuerto"})
            LayoutControlItem4.Text = "Tiempo Muerto " & NumeroAMes(fechaRptIni.Month) & " " & fechaRptIni.Year.ToString.Substring(2)

            If Now.Hour > 16 Then 'turno 2
                _FechaInicioTurno = New DateTime(Now.Year, Now.Month, Now.Day, 17, 0, 0)
            Else
                If Now.Hour < 7 Then 'turno 2 siguiente dia
                    _FechaInicioTurno = New DateTime(Now.Year, Now.Month, Now.Day, 17, 0, 0)
                    _FechaInicioTurno = DateAdd(DateInterval.Day, -1, _FechaInicioTurno)

                Else 'turno 1
                    _FechaInicioTurno = New DateTime(Now.Year, Now.Month, Now.Day, 7, 0, 0)

                End If
            End If



            sql = "select round( isnull(sum(down_time),0),1,0) Minutos from ERP_AAIDS_DOWNTIME where line_c = '" & _var_monitor_lineMASTER & "' and Down_time_start > '" & _FechaInicioTurno & "'"
            dsTM = Consulta_Datos(sql, conexionERP)

            If dsTM.Tables(0).Rows.Count > 0 Then
                minutos = dsTM.Tables(0).Rows(0)(0).ToString

                lbl_downtime.Text = minutos.ToString & "mins"
                If minutos > 60 Then
                    pgb_downtime.Value = 60
                Else
                    pgb_downtime.Value = Convert.ToInt32(minutos)
                End If

                If pgb_downtime.Value > 25 Then
                    pgb_downtime.ForeColor = Color.Red
                Else
                    If pgb_downtime.Value < 10 Then
                        pgb_downtime.ForeColor = Color.Green
                    Else
                        pgb_downtime.ForeColor = Color.Yellow
                    End If
                End If
            Else
                minutos = 0
                lbl_downtime.Text = minutos.ToString & "mins"
                pgb_downtime.Value = Convert.ToInt32(minutos)
            End If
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
                _Fecha_Hora_Actual = Consulta_Dato("select getdate()", conexionERP)
                _turno = DeterminaTurno()

                If _Fecha_Hora_Actual.Hour > 16 Then 'turno 2
                    _FechaInicioTurno = New DateTime(_Fecha_Hora_Actual.Year, _Fecha_Hora_Actual.Month, _Fecha_Hora_Actual.Day, 17, 0, 0)
                Else
                    If _Fecha_Hora_Actual.Hour < 7 Then 'turno 2 siguiente dia
                        _FechaInicioTurno = New DateTime(_Fecha_Hora_Actual.Year, _Fecha_Hora_Actual.Month, _Fecha_Hora_Actual.Day, 17, 0, 0)
                        _FechaInicioTurno = DateAdd(DateInterval.Day, -1, _FechaInicioTurno)

                    Else 'turno 1
                        _FechaInicioTurno = New DateTime(_Fecha_Hora_Actual.Year, _Fecha_Hora_Actual.Month, _Fecha_Hora_Actual.Day, 7, 0, 0)

                    End If
                End If


                Cursor = Cursors.WaitCursor
                BarCheckItem2.Checked = False
                BarCheckItem3.Checked = False
                BarCheckItem5.Checked = False
                _turno = "1"
                CargaAherencia()
                CargaProdHora()
                CargaGrafica()
                If _IntervaloGraficas Then
                    MesAnt = 0
                    CargaProdSem()
                    CargaTpoMuertoSem()
                    CargaDefectosSem()
                    MuestraProductividad()
                End If
                CargaPlanNoParte()
                Cursor = Cursors.Default
            End If
        Catch ex As Exception
            Cursor = Cursors.Default
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    'Segundo Turno
    Private Sub BarCheckItem2_CheckedChanged(ByVal sender As System.Object, ByVal e As DevExpress.XtraBars.ItemClickEventArgs) Handles BarCheckItem2.CheckedChanged
        Try
            If BarCheckItem2.Checked Then
                _Fecha_Hora_Actual = Consulta_Dato("select getdate()", conexionERP)
                _turno = DeterminaTurno()

                If _Fecha_Hora_Actual.Hour > 16 Then 'turno 2
                    _FechaInicioTurno = New DateTime(_Fecha_Hora_Actual.Year, _Fecha_Hora_Actual.Month, _Fecha_Hora_Actual.Day, 17, 0, 0)
                Else
                    If _Fecha_Hora_Actual.Hour < 7 Then 'turno 2 siguiente dia
                        _FechaInicioTurno = New DateTime(_Fecha_Hora_Actual.Year, _Fecha_Hora_Actual.Month, _Fecha_Hora_Actual.Day, 17, 0, 0)
                        _FechaInicioTurno = DateAdd(DateInterval.Day, -1, _FechaInicioTurno)

                    Else 'turno 1
                        _FechaInicioTurno = New DateTime(_Fecha_Hora_Actual.Year, _Fecha_Hora_Actual.Month, _Fecha_Hora_Actual.Day, 7, 0, 0)

                    End If
                End If


                Cursor = Cursors.WaitCursor
                BarCheckItem1.Checked = False
                BarCheckItem3.Checked = False
                BarCheckItem5.Checked = False
                If Now.Hour < 6 Then
                    _turno = DeterminaTurno()
                Else
                    _turno = "2"
                End If
                CargaAherencia()
                CargaProdHora()
                CargaGrafica()
                If _var_monitor_plant <> "SNP" Then
                    CargaProdSem()
                    CargaTpoMuertoSem()
                    MuestraProductividad()
                    CargaDefectosSem()
                    CargaPlanNoParte()
                End If
                MuestraPuntosCambio(conexionERP)
                Cursor = Cursors.Default
            End If
        Catch ex As Exception
            Cursor = Cursors.Default
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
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
            End Select
            If _turno = "1" Then
                turno_tress = "02"
            Else
                turno_tress = "55"
            End If
            If _turno = "1" Then
                sql = "SP_AAIDS_MONITOR_PRODUCTIVITY_1 '" & _var_monitor_plant & "','" & planta_tress & "','" & _fecha_ini & "','" & _fecha_fin & "','" & _
                 _var_monitor_line & "','" & linea_nm & "'," & meta_prod
            Else
                sql = "SP_AAIDS_MONITOR_PRODUCTIVITY_2 '" & _var_monitor_plant & "','" & planta_tress & "','" & _fecha_ini & "','" & _fecha_fin & "','" & _
                 _var_monitor_line & "','" & linea_nm & "'," & meta_prod
            End If
            ds = Consulta_Datos(sql, conexionERP)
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
            Dim revision As String = Consulta_Dato("select revision from erp_ctrl_plan_rev where active = '1'", conexionERP)

            _Fecha_Hora_Actual = Consulta_Dato("select getdate()", conexionERP) 'New DateTime(Now.Year, Now.Month, Now.Day, 0, 4, 0)
            Dim fecha As Date = New DateTime(_Fecha_Hora_Actual.Year, _Fecha_Hora_Actual.Month, _Fecha_Hora_Actual.Day)

            If _Fecha_Hora_Actual.Hour <= 6 And _Fecha_Hora_Actual.Minute < 50 Then
                fecha = fecha.AddDays(-1)
            End If
            fecha = fecha.AddDays(-1)

            If _var_monitor_line_BK <> "N" And _var_monitor_line_BK <> "" Then
                sql = "select ihs_part_no as NoParte,  qty_plan as CantPlan " & _
                        "from erp_ctrl_plan a left join erp_ctrl_xref_aaids b on b.product_no = a.part_no and b.flow = a.tipo " & _
                        "where rev = '" & revision & "' and date_plan = '" & fecha & "' and tipo like '[PT,ESQ]%' and line_gacs = '" & _var_monitor_line_BK & "' " & _
                        "and shift = '" & _turno & "' and qty_plan > 0 order by ihs_part_no"

            Else
                sql = "select ihs_part_no as NoParte,  qty_plan as CantPlan " & _
                      "from erp_ctrl_plan a left join erp_ctrl_xref_aaids b on b.product_no = a.part_no and b.flow = a.tipo " & _
                      "where rev = '" & revision & "' and date_plan = '" & fecha & "' and tipo like '[PT,ESQ]%' and line_gacs = '" & _var_monitor_line & "' " & _
                      "and shift = '" & _turno & "' and qty_plan > 0 order by ihs_part_no"
            End If


            ds = Consulta_Datos(sql, conexionERP)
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

    

    'Al dar click sobre una celda en el grid de prod x hora, muestra el detalle de las pzas
    'que se corrieron a esa hora
    Private Sub GridView1_DoubleClick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles GridView1.DoubleClick
        Dim forma As New aaids_monitor_production_dtl
        Try
            If GridView1.FocusedRowHandle <= _UltimoReng - 1 Then
                Dim hora As String = GridView1.GetRowCellValue(GridView1.FocusedRowHandle, "Hora")
                forma._hora = hora
                forma._turno = _turno
                forma._no_registro = GridView1.FocusedRowHandle
                forma.ShowDialog()
            End If

        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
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
            CargaDefectosSem()
            _bandera_inprocess_dtl = False
            LayoutControlItem3.Text = "InProcess"
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub LayoutControlItem4_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles LayoutControlItem4.Click
        Try
            CargaTpoMuertoSem()
            _bandera_tpomuerto_dtl = False
            LayoutControlItem4.Text = "Tiempo Muerto"
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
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
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub ProdPorNoParte()
        Try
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
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)

        End Try


    End Sub

    Private Sub DateEdit1_EditValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles de_FRpt.EditValueChanged
        Try
            ProdPorNoParte()
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)

        End Try


    End Sub

    Private Sub rb_Turno2_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles rb_Turno2.CheckedChanged
        Try
            ProdPorNoParte()
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)

        End Try

    End Sub

    Private Sub aaids_monitor_tv_Activated(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Activated
        Try
            ActualizaAsistencia()
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)

        End Try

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
       

        Dim forma As New aaids_monitor_layout_admin_pass(20, _var_monitor_line)
        _var_flag_form = False
        forma.ShowDialog()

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
        _var_flag_form = False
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

    Private Sub BarButtonItem12_ItemClick(ByVal sender As System.Object, ByVal e As DevExpress.XtraBars.ItemClickEventArgs) Handles BarButtonItem12.ItemClick
        Dim forma As New aaids_templates_ckecklist
        forma.ShowDialog()
    End Sub

    Private Sub BarButtonItem14_ItemClick(ByVal sender As System.Object, ByVal e As DevExpress.XtraBars.ItemClickEventArgs) Handles BarButtonItem14.ItemClick
        OpenSubForm(aaids_monitor_im)
    End Sub

    Private Sub BarButtonItem13_ItemClick(ByVal sender As System.Object, ByVal e As DevExpress.XtraBars.ItemClickEventArgs) Handles BarButtonItem13.ItemClick
        Dim forma As New aaids_checklist_mst
        forma.ShowDialog()
    End Sub

    Private Sub BarButtonItem15_ItemClick(ByVal sender As System.Object, ByVal e As DevExpress.XtraBars.ItemClickEventArgs) Handles BarButtonItem15.ItemClick
        Dim forma As New aaids_solicitud_materiales
        forma.ShowDialog()
    End Sub

    Private Sub lnk_mesAnt_LinkClicked(ByVal sender As System.Object, ByVal e As System.Windows.Forms.LinkLabelLinkClickedEventArgs)

    End Sub

    Private Sub LinkLabel1_LinkClicked(ByVal sender As System.Object, ByVal e As System.Windows.Forms.LinkLabelLinkClickedEventArgs)

    End Sub

    Private Sub TMMesAnteriorToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TMMesAnteriorToolStripMenuItem.Click
        Try
            MesAnt = MesAnt - 1
            CargaTpoMuertoSem()

        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)

        End Try
    End Sub

    Private Sub TMMesSiguienteToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TMMesSiguienteToolStripMenuItem.Click
        Try
            MesAnt = MesAnt + 1
            CargaTpoMuertoSem()

        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)

        End Try
    End Sub

    Private Sub BarButtonItem16_ItemClick(ByVal sender As System.Object, ByVal e As DevExpress.XtraBars.ItemClickEventArgs) Handles BarButtonItem16.ItemClick
        Try
            Dim frm_monit As New aaids_monitor
            frm_monit.Show()
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)

        End Try
    End Sub

    Private Sub ShowPopup(ByVal item As DXMenuItem)
        Dim Form As New aaids_monitor_comments()
        Dim HoraSelecc As Integer
        Try
            Form.StartPosition = FormStartPosition.CenterScreen

            _Rojos_Hora = GridView1.GetRowCellValue(GridView1.FocusedRowHandle, "Hora")


            HoraSelecc = _Rojos_Hora.Substring(8, 2)

            If Now.Hour > 7 And HoraSelecc > Now.Hour Then

                Exit Sub

            End If

            Form.asignarHora(GridView1.GetRowCellValue(GridView1.FocusedRowHandle, GridView1.Columns(0).FieldName))
            Form.txt_meta.Text = GridView1.GetRowCellValue(GridView1.FocusedRowHandle, GridView1.Columns(1).FieldName)
            Form.txt_produccion.Text = GridView1.GetRowCellValue(GridView1.FocusedRowHandle, GridView1.Columns(2).FieldName)
            Form.txt_metaAcum.Text = GridView1.GetRowCellValue(GridView1.FocusedRowHandle, GridView1.Columns(3).FieldName)
            Form.txt_diferencia.Text = GridView1.GetRowCellValue(GridView1.FocusedRowHandle, GridView1.Columns(4).FieldName)
            Form.txt_defectos.Text = GridView1.GetRowCellValue(GridView1.FocusedRowHandle, GridView1.Columns(5).FieldName)
            Form.txt_tiempo.Text = GridView1.GetRowCellValue(GridView1.FocusedRowHandle, GridView1.Columns(6).FieldName)

            Form.Show()
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)

        End Try

    End Sub
    Private Sub ShowPopup(ByVal item As DXMenuItem, ByVal text As String)
        memoEdit1.Text = text
        ShowPopup(item)
    End Sub
    Private Sub editItem_Click(ByVal sender As Object, ByVal e As EventArgs)
        Dim comment As String = GetComment(GridView1.FocusedColumn.Name, GridView1.GetFocusedDataSourceRowIndex())
        ShowPopup(CType(sender, DXMenuItem), comment)
    End Sub

    Private Sub insertItem_Click(ByVal sender As Object, ByVal e As EventArgs)
        ShowPopup(CType(sender, DXMenuItem))
        CargaComentarios()
    End Sub


    'Private Sub bandedV_ShowGrid(ByVal sender As System.Object, ByVal e As DevExpress.XtraGrid.Views.Grid.GridMenuEventArgs) 'Handles bandedView.ShowGridMenu
    '    If Not e.HitInfo.InRowCell Then
    '        Return
    '    End If
    '    If Not ContainsComment(e.HitInfo.Column.Name, bandedView.GetDataSourceRowIndex(e.HitInfo.RowHandle)) Then
    '        Dim insertItem As New DXMenuItem("Agregar Contramedida")
    '        e.Menu.Items.Add(insertItem)
    '        insertItem.Tag = e.Point
    '        AddHandler insertItem.Click, AddressOf insertItem_Click
    '    Else
    '        Dim editItem As New DXMenuItem("Modificar Contramedida")
    '        e.Menu.Items.Add(editItem)
    '        editItem.Tag = e.Point
    '        AddHandler editItem.Click, AddressOf editItem_Click
    '    End If
    'End Sub

    Private Sub gv_ShowGrid(ByVal sender As System.Object, ByVal e As DevExpress.XtraGrid.Views.Grid.GridMenuEventArgs) 'Handles bandedView.ShowGridMenu
        If Not e.HitInfo.InRowCell Then
            Return
        End If
        Try
            If Not ContainsComment(e.HitInfo.Column.Name, GridView1.GetDataSourceRowIndex(e.HitInfo.RowHandle)) Then
                Dim insertItem As New DXMenuItem("Agregar Comentarios")
                e.Menu.Items.Add(insertItem)
                insertItem.Tag = e.Point
                AddHandler insertItem.Click, AddressOf insertItem_Click
                CargaComentarios()
            Else
                Dim editItem As New DXMenuItem("Modificar Comentarios")
                e.Menu.Items.Add(editItem)
                editItem.Tag = e.Point
                AddHandler editItem.Click, AddressOf editItem_Click
                CargaComentarios()
            End If
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Public Sub CargaComentarios()
        Dim ds As New DataSet
        Try
            sql = "select * from ERP_AAIDS_PRODUCTIONLINE_COMMENTS where line_c = '" & _var_monitor_line & "' and convert(date,crtd_datetime,101) = convert(date,GETDATE(),101)"
 

            sql = "SP_AAIDS_SEGUIMIENTO_CARGA_COMENTARIOS_PRODUCCION '" & _var_monitor_line & "'"

            ds = Consulta_Datos(sql, conexionERP)
            If ds.Tables(0).Rows.Count > 0 Then
                For i = 0 To ds.Tables(0).Rows.Count - 1
                    Dim coordinates As New CommentCoordinates2(ds.Tables(0).Rows(i)("Row").ToString.Trim, "colDif")
                    comments(coordinates) = ds.Tables(0).Rows(i)("Detalle").ToString.Trim
                Next i
            End If
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Function ContainsComment(ByVal columnName As String, ByVal rowIndex As Integer) As Boolean
        Return comments.ContainsKey(New CommentCoordinates2(rowIndex, columnName))
    End Function

    Private Function GetComment(ByVal columnName As String, ByVal rowIndex As Integer) As String
        Dim coordinates As New CommentCoordinates2(rowIndex, columnName)
        If comments.ContainsKey(coordinates) Then
            Return comments(coordinates)
        Else
            Return String.Empty
        End If
    End Function

    Private Sub ToolTipController1_GetActiveObjectInfo(ByVal sender As System.Object, ByVal e As DevExpress.Utils.ToolTipControllerGetActiveObjectInfoEventArgs) Handles ToolTipController1.GetActiveObjectInfo
        Try
            If e.Info IsNot Nothing Then
                Return
            End If
            If GridControl1.MainView.RowCount <= 0 Then
                Return
            End If
            Dim columnName As String = String.Empty
            Dim dataSourceRowIndex As Integer = -1, rowHandle As Integer = -1
            If e.SelectedControl Is GridControl1 Then
                '  Dim info As GridHitInfo = bandedView.CalcHitInfo(e.ControlMousePosition)
                'If info.InRowCell Then
                'columnName = info.Column.Name
                ' dataSourceRowIndex = bandedView.GetDataSourceRowIndex(info.RowHandle)
                ' rowHandle = info.RowHandle
                ' End If
            ElseIf TypeOf e.SelectedControl Is BaseEdit AndAlso bandedView.ActiveEditor.Equals(e.SelectedControl) Then
                columnName = bandedView.FocusedColumn.Name
                dataSourceRowIndex = bandedView.GetFocusedDataSourceRowIndex()
                rowHandle = bandedView.FocusedRowHandle
            End If
            If columnName <> String.Empty Then
                'INSTANT VB NOTE: The variable text was renamed since Visual Basic does not handle local variables named the same as class members well:
                Dim text_Renamed As String = GetComment(columnName, dataSourceRowIndex)
                Dim cellKey As String = String.Format("{0}-{1}", rowHandle, columnName)
                e.Info = New DevExpress.Utils.ToolTipControlInfo(cellKey, text_Renamed)
            End If
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Public Sub InsertaComentarioBD(ByVal renglon As Int16, ByVal columna As String, ByVal comentario As String)
        Dim Hora As String
        Hora = GridView1.GetRowCellValue(renglon, GridView1.Columns(0))
        Try
            sql = "select * from ERP_AAIDS_PRODUCTIONLINE_COMMENTS where line_c = '" & _var_monitor_line & "' and row = " & renglon & " and column_nm = '" & columna & "' and convert(date,crtd_datetime,101) = convert(date,GETDATE(),101)"
            If Existe_Dato(sql, conexionERP) Then
                sql = "delete from ERP_AAIDS_PRODUCTIONLINE_COMMENTS where line_c = '" & _var_monitor_line & "' and row = " & renglon & " and column_nm = '" & columna & "' and convert(date,crtd_datetime,101) = convert(date,GETDATE(),101)"
                Executa_Query(sql, conexionERP)
            Else
                Select Case Hora
                    Case "06:45 - 8:00"
                        Hora = GridView1.GetRowCellValue(renglon, GridView1.Columns(0))
                    Case "08:00 - 9:00"
                        Hora = GridView1.GetRowCellValue(renglon - 1, GridView1.Columns(0))
                    Case "09:00 - 10:00"
                        Hora = GridView1.GetRowCellValue(renglon - 2, GridView1.Columns(0))
                    Case "10:00 - 11:00"
                        Hora = GridView1.GetRowCellValue(renglon - 3, GridView1.Columns(0))
                    Case "11:00 - 12:00"
                        Hora = GridView1.GetRowCellValue(renglon - 4, GridView1.Columns(0))
                    Case "12:00 - 13:00"
                        Hora = GridView1.GetRowCellValue(renglon - 5, GridView1.Columns(0))
                    Case "13:00 - 14:00"
                        Hora = GridView1.GetRowCellValue(renglon - 6, GridView1.Columns(0))
                    Case "14:00 - 15:00"
                        Hora = GridView1.GetRowCellValue(renglon - 7, GridView1.Columns(0))
                    Case "15:00 - 16:59"
                        Hora = GridView1.GetRowCellValue(renglon - 8, GridView1.Columns(0))
                End Select
            End If
            sql = "insert into ERP_AAIDS_PRODUCTIONLINE_COMMENTS values('" & _var_monitor_line & "','" & renglon & "','" & columna & "','" & Hora & "','" & comentario & "',getdate())"
            Executa_Query(sql, conexionERP)
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub popupControlContainer1_CloseUp(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles popupControlContainer1.CloseUp
        ' Dim coordinates As New CommentCoordinates(bandedView.GetFocusedDataSourceRowIndex(), bandedView.FocusedColumn.Name)
        Dim coordinates As New CommentCoordinates2(GridView1.GetFocusedDataSourceRowIndex(), GridView1.FocusedColumn.Name)
        If String.IsNullOrEmpty(memoEdit1.Text) Then
            If comments.ContainsKey(coordinates) Then
                comments.Remove(coordinates)
            End If
        Else
            comments(coordinates) = memoEdit1.Text
            'InsertaComentarioBD(bandedView.FocusedRowHandle, bandedView.FocusedColumn.Name, memoEdit1.Text)
            InsertaComentarioBD(GridView1.FocusedRowHandle, GridView1.FocusedColumn.Name, memoEdit1.Text)
            memoEdit1.Text = String.Empty
        End If
    End Sub


    Public Sub gv_CustomDrawCell(ByVal sender As System.Object, ByVal e As DevExpress.XtraGrid.Views.Base.RowCellCustomDrawEventArgs)
        If ContainsComment(e.Column.Name, GridView1.GetDataSourceRowIndex(e.RowHandle)) Then
            Dim triangle() As Point = { _
             New Point(e.Bounds.Right, e.Bounds.Top), _
             New Point(e.Bounds.Right, e.Bounds.Top + 7), _
             New Point(e.Bounds.Right - 7, e.Bounds.Top) _
            }
            'e.Cache.DrawPolygon(triangle, Color.Green, 2)
            'e.Cache.FillPolygon(triangle, Color.Green)
            e.Graphics.DrawPolygon(New Pen(Color.Green), triangle)
            e.Graphics.FillPolygon(New SolidBrush(Color.Green), triangle)
        End If
    End Sub

    Private Sub Chart_productividad_MouseDown(ByVal sender As System.Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles Chart_productividad.MouseDown
        Dim hi As ChartHitInfo = Chart_productividad.CalcHitInfo(e.X, e.Y)
        Dim point As SeriesPoint = hi.SeriesPoint
        Dim ds As DataSet
        Dim forma_detalle As New frm_registro_coms_prod
        var_graphic_comment = "Productivity"
        Try
            If point IsNot Nothing Then
                sql = "SELECT Line_c, Productivity, Prod_date, Comment FROM ERP_AAIDS_PRODUCTIVITY_COMMENTS WHERE Line_c = '" & _var_monitor_line & "' AND day(Prod_date)  = '" & Replace(point.Argument, "*", "") & "'"
                If Existe_Dato(sql, conexionERP) Then
                    sql = "SELECT Line_c, Productivity, Prod_date, Comment FROM ERP_AAIDS_PRODUCTIVITY_COMMENTS WHERE Line_c = '" & _var_monitor_line & "' AND day(Prod_date)  = '" & Replace(point.Argument, "*", "") & "'"
                    ds = Consulta_Datos(sql, conexionERP)
                    If ds.Tables(0).Rows.Count > 0 Then
                        forma_detalle.lbl_linea.Text = ds.Tables(0).Rows(0)("Line_c")
                        forma_detalle.lbl_prod.Text = ds.Tables(0).Rows(0)("Productivity")
                        forma_detalle.RichTextBox1.Text = ds.Tables(0).Rows(0)("Comment")
                        forma_detalle.lbl_date.Text = Replace(ds.Tables(0).Rows(0)("Prod_date"), "*", "")
                        forma_detalle.ShowDialog()
                        MuestraProductividad()
                    End If
                Else
                    forma_detalle.lbl_linea.Text = _var_monitor_line
                    forma_detalle.lbl_prod.Text = point.Values(0).ToString
                    forma_detalle.lbl_date.Text = Month(Today).ToString + "/" + Replace(point.Argument, "*", "") + "/" + Year(Today).ToString
                    forma_detalle.ShowDialog()
                    MuestraProductividad()
                End If
            End If
        Catch ex As Exception
            Cursor = Cursors.Default
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "CAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub BarButtonItem17_ItemClick(ByVal sender As System.Object, ByVal e As DevExpress.XtraBars.ItemClickEventArgs) Handles BarButtonItem17.ItemClick
        Try
            Dim forma As New aaids_monitor_comments_report
            forma.ShowDialog()
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "CAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)

        End Try

    End Sub

    Private Sub Chart_produccion_sem_MouseDown(ByVal sender As System.Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles Chart_produccion_sem.MouseDown
        Dim hi As ChartHitInfo = Chart_produccion_sem.CalcHitInfo(e.X, e.Y)
        Dim point As SeriesPoint = hi.SeriesPoint
        Dim ds As DataSet
        Dim forma_detalle As New frm_registro_coms_prod
        var_graphic_comment = "Production"
        Try
            If point IsNot Nothing Then
                sql = "SELECT Line_c, Production, Prod_date, Comment FROM ERP_AAIDS_PRODUCTION_COMMENTS WHERE Line_c = '" & _var_monitor_line & "' AND day(Prod_date)  = '" & Replace(point.Argument, "*", "") & "'"
                If Existe_Dato(sql, conexionERP) Then
                    sql = "SELECT Line_c, Production, Prod_date, Comment FROM ERP_AAIDS_PRODUCTION_COMMENTS WHERE Line_c = '" & _var_monitor_line & "' AND day(Prod_date)  = '" & Replace(point.Argument, "*", "") & "'"
                    ds = Consulta_Datos(sql, conexionERP)
                    If ds.Tables(0).Rows.Count > 0 Then
                        forma_detalle.lbl_linea.Text = ds.Tables(0).Rows(0)("Line_c")
                        forma_detalle.LabelControl4.Text = "Produccion:"
                        forma_detalle.lbl_prod.Location = New Point(110, 56)
                        forma_detalle.lbl_prod.Text = ds.Tables(0).Rows(0)("Production")
                        forma_detalle.RichTextBox1.Text = ds.Tables(0).Rows(0)("Comment")
                        forma_detalle.lbl_date.Text = Replace(ds.Tables(0).Rows(0)("Prod_date"), "*", "")
                        forma_detalle.ShowDialog()
                    End If
                Else
                    forma_detalle.lbl_linea.Text = _var_monitor_line
                    forma_detalle.LabelControl4.Text = "Produccion:"
                    forma_detalle.lbl_prod.Location = New Point(110, 56)
                    forma_detalle.lbl_prod.Text = point.Values(0).ToString
                    forma_detalle.lbl_date.Text = Month(Today).ToString + "/" + Replace(point.Argument, "*", "") + "/" + Year(Today).ToString
                    forma_detalle.ShowDialog()
                End If
                CargaProdSem()
            End If
        Catch ex As Exception
            Cursor = Cursors.Default
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "CAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub Chart_tpomuerto_MouseDoubleClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles Chart_tpomuerto.MouseDoubleClick
        Try
            Dim hi As ChartHitInfo = Chart_tpomuerto.CalcHitInfo(e.X, e.Y)
            Dim point As SeriesPoint = hi.SeriesPoint
            Dim ds As New DataSet
            Dim fechaRptIni As DateTime = DateAdd(DateInterval.Month, MesAnt, _fecha_ini)
            If point IsNot Nothing Then
                If _bandera_tpomuerto_dtl = False Then
                    Cursor = Cursors.WaitCursor
                    LayoutControlItem4.Text = "Regresar"
                    _fecha_tpomuerto = Convert.ToDateTime(fechaRptIni.Year & "/" & fechaRptIni.Month & "/" & point.Argument)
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
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub Chart_defectos_MouseDown(ByVal sender As System.Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles Chart_defectos.MouseDown
        'Dim hi As ChartHitInfo = Chart_defectos.CalcHitInfo(e.X, e.Y)
        'Dim point As SeriesPoint = hi.SeriesPoint
        'Dim ds As DataSet
        'Dim forma_detalle As New frm_registro_coms_prod
        'var_graphic_comment = "Defects"
        'Try
        '    If point IsNot Nothing Then
        '        'sql = "SELECT Line_c, Defects, Prod_date, Comment FROM ERP_AAIDS_DEFECTS_COMMENTS WHERE Line_c = '" & _var_monitor_line & "' AND day(Prod_date)  = '" & Replace(point.Argument, "*", "") & "'"
        '        'If Existe_Dato(sql, conexionERP) Then
        '        '    sql = "SELECT Line_c, Defects, Prod_date, Comment FROM ERP_AAIDS_DEFECTS_COMMENTS WHERE Line_c = '" & _var_monitor_line & "' AND day(Prod_date)  = '" & Replace(point.Argument, "*", "") & "'"
        '        '    ds = Consulta_Datos(sql, conexionERP)
        '        '    If ds.Tables(0).Rows.Count > 0 Then
        '        '        forma_detalle.lbl_linea.Text = ds.Tables(0).Rows(0)("Line_c")
        '        '        forma_detalle.LabelControl4.Text = "Defectos:"
        '        '        forma_detalle.lbl_prod.Location = New Point(100, 56)
        '        '        forma_detalle.lbl_prod.Text = ds.Tables(0).Rows(0)("Defects")
        '        '        forma_detalle.RichTextBox1.Text = ds.Tables(0).Rows(0)("Comment")
        '        '        forma_detalle.lbl_date.Text = Replace(ds.Tables(0).Rows(0)("Prod_date"), "*", "")
        '        '        forma_detalle.ShowDialog()
        '        '        CargaDefectosSem()
        '        '    End If
        '        'Else
        '        '    forma_detalle.lbl_linea.Text = _var_monitor_line
        '        '    forma_detalle.LabelControl4.Text = "Defectos:"
        '        '    forma_detalle.lbl_prod.Location = New Point(100, 56)
        '        '    forma_detalle.lbl_prod.Text = String.Format("{0:#,##0.##}", point.Values(0)) 'point.Values(0).ToString
        '        '    forma_detalle.lbl_date.Text = Month(Today).ToString + "/" + Replace(point.Argument, "*", "") + "/" + Year(Today).ToString
        '        '    forma_detalle.ShowDialog()
        '        '    CargaDefectosSem()
        '        'End If
        '    End If
        'Catch ex As Exception
        '    Cursor = Cursors.Default
        '    DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "CAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        'End Try
    End Sub

    Private Sub Chart_defectos_MouseDoubleClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles Chart_defectos.MouseDoubleClick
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
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    'Private Sub Chart_tpomuerto_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Chart_tpomuerto.Click
    '    Dim hi As ChartHitInfo = Chart_tpomuerto.CalcHitInfo(e.X, e.Y)
    '    Dim point As SeriesPoint = hi.SeriesPoint
    '    Dim ds As DataSet
    '    Dim forma_detalle As New frm_registro_coms_prod
    '    var_graphic_comment = "TM"
    '    Try
    '        If point IsNot Nothing Then
    '            sql = "SELECT Line_c, Down_time, Prod_date, Comment FROM ERP_AAIDS_DOWN_TIME_COMMENTS WHERE Line_c = '" & _var_monitor_line & "' AND day(Prod_date)  = '" & Replace(point.Argument, "*", "") & "'"
    '            If Existe_Dato(sql, conexionERP) Then
    '                sql = "SELECT Line_c, Down_time, Prod_date, Comment FROM ERP_AAIDS_DOWN_TIME_COMMENTS WHERE Line_c = '" & _var_monitor_line & "' AND day(Prod_date)  = '" & Replace(point.Argument, "*", "") & "'"
    '                ds = Consulta_Datos(sql, conexionERP)
    '                If ds.Tables(0).Rows.Count > 0 Then
    '                    forma_detalle.lbl_linea.Text = ds.Tables(0).Rows(0)("Line_c")
    '                    forma_detalle.LabelControl4.Text = "TM:"
    '                    forma_detalle.lbl_prod.Location = New Point(58, 56)
    '                    forma_detalle.lbl_prod.Text = ds.Tables(0).Rows(0)("Down_time")
    '                    forma_detalle.RichTextBox1.Text = ds.Tables(0).Rows(0)("Comment")
    '                    forma_detalle.lbl_date.Text = Replace(ds.Tables(0).Rows(0)("Prod_date"), "*", "")
    '                    forma_detalle.ShowDialog()
    '                    CargaTpoMuertoSem()
    '                End If
    '            Else
    '                forma_detalle.lbl_linea.Text = _var_monitor_line
    '                forma_detalle.LabelControl4.Text = "TM:"
    '                forma_detalle.lbl_prod.Location = New Point(58, 56)
    '                forma_detalle.lbl_prod.Text = point.Values(0).ToString
    '                forma_detalle.lbl_date.Text = Month(Today).ToString + "/" + Replace(point.Argument, "*", "") + "/" + Year(Today).ToString
    '                forma_detalle.ShowDialog()
    '                CargaTpoMuertoSem()
    '            End If
    '        End If
    '    Catch ex As Exception
    '        Cursor = Cursors.Default
    '        DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "CAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
    '    End Try
    'End Sub

    Private Sub BarButtonItem18_ItemClick(ByVal sender As System.Object, ByVal e As DevExpress.XtraBars.ItemClickEventArgs) Handles BarButtonItem18.ItemClick
        Try
            Dim forma As New aaids_monitor_layout_admin_pass(2, _var_monitor_line)
            _var_flag_form = True
            forma.ShowDialog()
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub BarCheckItem3_CheckedChanged(ByVal sender As System.Object, ByVal e As DevExpress.XtraBars.ItemClickEventArgs) Handles BarCheckItem3.CheckedChanged
        Try
            If BarCheckItem3.Checked Then
                _Fecha_Hora_Actual = Consulta_Dato("select getdate()", conexionERP)
                _turno = DeterminaTurno()

                If _Fecha_Hora_Actual.Hour > 16 Then 'turno 2
                    _FechaInicioTurno = New DateTime(_Fecha_Hora_Actual.Year, _Fecha_Hora_Actual.Month, _Fecha_Hora_Actual.Day, 17, 0, 0)
                Else
                    If _Fecha_Hora_Actual.Hour < 7 Then 'turno 2 siguiente dia
                        _FechaInicioTurno = New DateTime(_Fecha_Hora_Actual.Year, _Fecha_Hora_Actual.Month, _Fecha_Hora_Actual.Day, 17, 0, 0)
                        _FechaInicioTurno = DateAdd(DateInterval.Day, -1, _FechaInicioTurno)

                    Else 'turno 1
                        _FechaInicioTurno = New DateTime(_Fecha_Hora_Actual.Year, _Fecha_Hora_Actual.Month, _Fecha_Hora_Actual.Day, 7, 0, 0)

                    End If
                End If


                Cursor = Cursors.WaitCursor
                BarCheckItem1.Checked = False
                BarCheckItem2.Checked = False
                BarCheckItem5.Checked = False
                _turno = "1"
                CargaAherencia()
                CargaProdHora()
                CargaGrafica()
                'If _IntervaloGraficas Then
                '    MesAnt = 0
                '    CargaProdSem()
                '    CargaTpoMuertoSem()
                '    CargaDefectosSem()
                '    MuestraProductividad()
                'End If
                CargaPlanNoParte()
                Cursor = Cursors.Default
            End If
        Catch ex As Exception
            Cursor = Cursors.Default
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub BarCheckItem5_CheckedChanged(ByVal sender As System.Object, ByVal e As DevExpress.XtraBars.ItemClickEventArgs) Handles BarCheckItem5.CheckedChanged
        Try
            If BarCheckItem5.Checked Then
                _Fecha_Hora_Actual = Consulta_Dato("select getdate()", conexionERP)
                _turno = DeterminaTurno()

                If _Fecha_Hora_Actual.Hour > 16 Then 'turno 2
                    _FechaInicioTurno = New DateTime(_Fecha_Hora_Actual.Year, _Fecha_Hora_Actual.Month, _Fecha_Hora_Actual.Day, 17, 0, 0)
                Else
                    If _Fecha_Hora_Actual.Hour < 7 Then 'turno 2 siguiente dia
                        _FechaInicioTurno = New DateTime(_Fecha_Hora_Actual.Year, _Fecha_Hora_Actual.Month, _Fecha_Hora_Actual.Day, 17, 0, 0)
                        _FechaInicioTurno = DateAdd(DateInterval.Day, -1, _FechaInicioTurno)

                    Else 'turno 1
                        _FechaInicioTurno = New DateTime(_Fecha_Hora_Actual.Year, _Fecha_Hora_Actual.Month, _Fecha_Hora_Actual.Day, 7, 0, 0)

                    End If
                End If


                Cursor = Cursors.WaitCursor
                BarCheckItem1.Checked = False
                BarCheckItem3.Checked = False
                BarCheckItem2.Checked = False
                If Now.Hour < 6 Then
                    _turno = DeterminaTurno()
                Else
                    _turno = "2"
                End If
                CargaAherencia()
                CargaProdHora()
                CargaGrafica()
                'If _var_monitor_plant <> "SNP" Then
                '    CargaProdSem()
                '    CargaTpoMuertoSem()
                '    MuestraProductividad()
                '    CargaDefectosSem()
                '    CargaPlanNoParte()f12

                'End If
                MuestraPuntosCambio(conexionERP)
                Cursor = Cursors.Default
            End If
        Catch ex As Exception
            Cursor = Cursors.Default
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub BarButtonItem21_ItemClick(ByVal sender As System.Object, ByVal e As DevExpress.XtraBars.ItemClickEventArgs) Handles BarButtonItem21.ItemClick
        Try
            Dim forma As New aaids_monitor_layout_tactime
            forma.Show()
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub Lbl_linea_nm_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Lbl_linea_nm.Click

    End Sub

    Private Sub BarButtonItem23_ItemClick(ByVal sender As System.Object, ByVal e As DevExpress.XtraBars.ItemClickEventArgs) Handles BarButtonItem23.ItemClick
        Try
            Dim forma As New frm_QA_AdministraTableros
            forma.ShowDialog()
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub aaids_monitor_tv_FormClosing(ByVal sender As System.Object, ByVal e As System.Windows.Forms.FormClosingEventArgs) Handles MyBase.FormClosing
        e.Cancel = _NoPuede_Cerrar
    End Sub

    Private Sub BarButtonItem24_ItemClick(ByVal sender As System.Object, ByVal e As DevExpress.XtraBars.ItemClickEventArgs) Handles BarButtonItem24.ItemClick
        _NoPuede_Cerrar = False
        Me.Close()
    End Sub

    Private Sub TimerDowntime_Tick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TimerDowntime.Tick
        Dim ds As DataSet
        Try
            If _turno = "1" Then
                sql = "select  '' Estacion, '' as Motivo, isnull(down_time, 0) as TpoMuerto, convert(char(25), down_time_start, 120)as HoraInicio, convert(char(25), down_time_end, 120)as HoraFin FROM ERP_AAIDS_DOWNTIME where line_c = '" & _var_monitor_line & "' " & _
                "and department = '' and down_time_start between convert(char(15), getdate(), 101) + ' 07:00' and convert(char(15), getdate(), 101) + ' 16:59' order by crtd_datetime"
            Else
                If Now.Hour > 16 Then ' segundo turno despues de las 5pm
                    sql = "select  '' Estacion, '' as Motivo, isnull(down_time, 0) as TpoMuerto, convert(char(25), down_time_start, 120)as HoraInicio, convert(char(25), down_time_end, 120)as HoraFin FROM ERP_AAIDS_DOWNTIME where line_c = '" & _var_monitor_line & "' " & _
                    " and department = '' and down_time_start between convert(char(15), getdate(), 101) + ' 16:59' and convert(char(15), dateadd(dd, 1, getdate()), 101) + ' 02:30' order by crtd_datetime"
                Else 'segundo turno al dia siguiente 1 o 2 am
                    sql = "select '' Estacion,  '' as Motivo, isnull(down_time, 0) as TpoMuerto, convert(char(25), down_time_start, 120)as HoraInicio, convert(char(25), down_time_end, 120)as HoraFin FROM ERP_AAIDS_DOWNTIME where line_c = '" & _var_monitor_line & "' " & _
                    " and department = '' and down_time_start between convert(char(15), dateadd(dd, -1, getdate()), 101) + ' 16:59' and convert(char(15), getdate(), 101) + ' 02:30' order by crtd_datetime"
                End If
            End If



            ds = Consulta_Datos(sql, conexionERP)
            If ds.Tables(0).Rows.Count > 0 Then
                pbx_tmPend.Visible = True
            Else
                pbx_tmPend.Visible = False
            End If
        Catch ex As Exception

        End Try
    End Sub

     
    Private Sub BarButtonItem26_ItemClick(ByVal sender As System.Object, ByVal e As DevExpress.XtraBars.ItemClickEventArgs) Handles BarButtonItem26.ItemClick
        Try
            OpenSubForm(aaids_monitor_seguimiento_contramedidas)
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)

        End Try

        'Dim frmContra As New aaids_monitor_seguimiento_contramedidas
        'frmContra.Show()
    End Sub

    Private Sub BarButtonItem25_ItemClick(ByVal sender As System.Object, ByVal e As DevExpress.XtraBars.ItemClickEventArgs) Handles BarButtonItem25.ItemClick
        Try
            Dim frm_monit As New aaids_monitor_picas
            frm_monit.Show()
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)

        End Try
    End Sub

    Private Sub BarButtonItem27_ItemClick(ByVal sender As System.Object, ByVal e As DevExpress.XtraBars.ItemClickEventArgs) Handles BarButtonItem27.ItemClick
        Try
            Dim frm_monit As New aaids_monitor_contramedidas_libera
            frm_monit.Show()
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)

        End Try
    End Sub
End Class

Public Structure CommentCoordinates2
    Public Sub New(ByVal rowIndex As Integer, ByVal columnName As String)
        Me.RowIndex = rowIndex
        Me.ColumnName = columnName
    End Sub
    Public RowIndex As Integer
    Public ColumnName As String
End Structure