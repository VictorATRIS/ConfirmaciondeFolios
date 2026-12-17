Imports System.Threading
Imports System.Globalization

Public Class aaids_main
    Dim bandera As Boolean
    Dim NoMonitor As Integer

    Private Sub aaids_main_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Dim hora As Date
        Try
            If Convert.ToInt32(Configuration.ConfigurationManager.AppSettings("aaids_startup")) < 100 Then
                If cls_InstanciaPrevia.InstanciaPrevia(cls_InstanciaPrevia.eTipo.POR_SESION) Then
                    Close()
                End If
            End If

            Thread.CurrentThread.CurrentCulture = CultureInfo.CreateSpecificCulture("en-US")
            Thread.CurrentThread.CurrentCulture.DateTimeFormat.DateSeparator = "/"
            Thread.CurrentThread.CurrentCulture.DateTimeFormat.ShortDatePattern = "MM/dd/yyyy"
            Thread.CurrentThread.CurrentCulture.DateTimeFormat.ShortTimePattern = "H:mm tt"
            Thread.CurrentThread.CurrentCulture.DateTimeFormat.LongTimePattern = "HH:mm:ss"

            conexionERP = DesencriptaCadenaConexion(Configuration.ConfigurationManager.ConnectionStrings("ERP_cnn").ConnectionString)
            conexionGACS = DesencriptaCadenaConexion(Configuration.ConfigurationManager.ConnectionStrings("GACS_cnn").ConnectionString)
            _var_monitor_plant = Configuration.ConfigurationManager.AppSettings("aaids_monitor_plant")
            _var_monitor_line = Configuration.ConfigurationManager.AppSettings("aaids_monitor_line")

            sql = "SELECT GETDATE()"
            hora = Convert.ToDateTime(Consulta_Dato(sql, conexionERP)).ToShortTimeString
            CargaConfiguraciones()
            Select Case Configuration.ConfigurationManager.AppSettings("aaids_startup")
                Case "0"
                    Dim forma_startup As New aaids_production
                    forma_startup.Show()
                    System.Threading.Thread.Sleep(5000)
                    '  Dim forma_startup2 As New aaids_defects_total
                    ' forma_startup2.Show()
                Case "1"
                    Timer1.Enabled = False
                    Dim forma_startup As New aaids_production
                    forma_startup.Show()
                Case "2"
                    Timer1.Enabled = False
                    Dim forma_startup As New aaids_monitor 'tiempo muerto
                    forma_startup.Show()
                Case "3"
                    Timer1.Enabled = False
                    Dim forma_startup As New aaids_defects_total
                    forma_startup.Show()
                    Dim forma_counter As New aaids_defects_counter
                    forma_counter.Show()
                Case "4"
                    Timer1.Enabled = False
                    If _var_monitor_plant = "SPA" Then
                        Dim forma_startup As New aaids_monitor_SP
                        forma_startup.Show()
                    Else
                        Dim forma_startup As New aaids_monitor_tv
                        forma_startup.Show()
                    End If
                Case "5"
                    Timer1.Enabled = False
                    Dim forma_startup As New aaids_defects_byline
                    forma_startup.Show()
                Case "6"
                    Timer1.Enabled = False
                    _var_monitor_line = "0000"

                    Dim forma_startup As New aaids_monitor_im
                    forma_startup.ShowDialog()
                    Close()
                Case "7"
                    Timer1.Enabled = False
                    Dim forma_startup As New aaids_monitor_prod_hour
                    forma_startup.Show()


                Case "100"
                    Dim forma As New aaids_monitor_layout_admin_pass(2, _var_monitor_line)
                    _var_flag_form = True
                    forma.ShowDialog()

                Case "104"
                    NoMonitor = Configuration.ConfigurationManager.AppSettings("monitor")
                    NoMonitor = NoMonitor - 1
                    Dim displayL As New aaids_monitor_layout_tactime 'Formulario a mostrar en la pantalla secundaria
                    Dim pantalla As System.Windows.Forms.Screen = System.Windows.Forms.Screen.AllScreens(NoMonitor)

                    ' MsgBox(pantalla.Bounds.Width.ToString() + "x" + pantalla.Bounds.Height.ToString())

                    Try
                        displayL.Location = New Point(Screen.AllScreens(NoMonitor).Bounds.X + 0, Screen.AllScreens(NoMonitor).Bounds.Y)
                    Catch
                        displayL.Location = New Point(0, 0)
                    End Try

                    '----------------------------------------------------------------------------------------------------------
                    displayL.Show()
                Case Else
                    MessageBox.Show("Parametro de startup no es correcto la aplicacion se cerrara ")
                    Application.Exit()
            End Select

            'Dim forma_counter As New aaids_defects_counter
            'forma_counter.Show()

            'If hora > "06:50" And hora < "07:30" Then
            '    Dim forma_startup As New aaids_startuptime
            '    forma_startup.Show()
            'Else
            '    Dim forma_production As New aaids_production
            '    forma_production.Show()
            'End If

        Catch ex As Exception
            MessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub CargaConfiguraciones()
        Dim ds As DataSet
        Try
            sql = "select * from [ERP_AAIDS_SETTINGS] "
            ds = Consulta_Datos(sql, conexionERP)
            If ds.Tables(0).Rows.Count > 0 Then
                For i = 0 To ds.Tables(0).Rows.Count - 1
                    Select Case ds.Tables(0).Rows(i)("Parametro").ToString.Trim
                        Case "SegundosEncinte"
                            _SegundosEncinte = ds.Tables(0).Rows(i)("Valor")
                        Case "SegundosVisualesQA"
                            _SegundosVisualesQA = ds.Tables(0).Rows(i)("Valor")
                    End Select
                Next i
            End If
        Catch ex As Exception
            Throw New Exception(ex.Message)
        End Try
    End Sub

    Private Sub Timer1_Tick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Timer1.Tick
        Dim forma_qa As New aaids_defects_total
        Dim forma_prod As New aaids_production
        Try
            If forma_qa.WindowState = FormWindowState.Maximized Then
                forma_qa.WindowState = FormWindowState.Minimized
                forma_prod.WindowState = FormWindowState.Maximized
            Else
                If forma_prod.WindowState = FormWindowState.Maximized Then
                    forma_qa.WindowState = FormWindowState.Maximized
                    forma_prod.WindowState = FormWindowState.Minimized
                End If
            End If
        Catch ex As Exception
            MessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub
End Class
