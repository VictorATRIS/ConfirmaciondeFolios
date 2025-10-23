Imports System.Configuration
Imports DevExpress.XtraCharts

Public Class aaids_production
    Dim bandera_load As Boolean = True
    Dim revision As String
    Dim ds_prod As New DataSet
    Dim Pendientes As Boolean

    Private Sub aaids_production_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Try
            conexionPlanta = DesencriptaCadenaConexion(ConfigurationManager.ConnectionStrings("ERP_cnn").ConnectionString)
            ConsultaRevision()
            CargaAreas()
            Pendientes = False
            Timer_produccion.Interval = ConfigurationManager.AppSettings("aaids_monitor_interval")
            Timer1.Enabled = True
            bandera_load = False
        Catch ex As Exception
            Timer_produccion.Enabled = False
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Timer_produccion.Enabled = True
        End Try
    End Sub

    Public Sub CargaAreas()
        Dim ds As New DataSet
        sql = "select distinct Area from erp_aaids_areas order by area"
        ds = Consulta_Datos(sql, conexionPlanta)
        LookUp_area.Properties.DisplayMember = "Area"
        LookUp_area.Properties.DataSource = ds.Tables(0)
    End Sub

    Public Sub ConsultaProduccion()
        Dim turno As String

        If CB_turno.Text.Trim = "1" Then
            sql = String.Format("SP_AAIDS_PRODUCTION_1SHIFT '{0}','{1}','{2}','{3}'", CB_planta.Text.Trim, revision, Date_produccion.DateTime, LookUp_area.Text.Trim)
        Else
            turno = DeterminaTurno()
            'turno = "2"
            sql = String.Format("SP_AAIDS_PRODUCTION_2SHIFT '{0}','{1}','{2}','{3}'", CB_planta.Text.Trim, revision, Date_produccion.DateTime, turno, LookUp_area.Text.Trim)
        End If

        ds_prod = New DataSet
        Cursor = Cursors.WaitCursor
        ds_prod = Consulta_Datos(sql, conexionPlanta)
        ChartControl2.Series(0).DataSource = Nothing
        ChartControl2.Series(1).DataSource = Nothing
        ChartControl2.DataSource = Nothing
        ChartControl2.DataSource = ds_prod.Tables(0)

        ChartControl2.Series(0).ArgumentDataMember = "Nombre_comun"
        ChartControl2.Series(0).ValueDataMembers.AddRange(New String() {"Min", "Porc_tot"})
        ChartControl2.Series(1).ArgumentDataMember = "Nombre_comun"
        ChartControl2.Series(1).ValueDataMembers.AddRange(New String() {"Min", "Porc_meta"})
        ChartControl2.Series(2).ArgumentDataMember = "Nombre_comun"
        ChartControl2.Series(2).ValueDataMembers.AddRange(New String() {"Min", "Porc_real"})
        Cursor = Cursors.Default
    End Sub

    Private Sub Timer_produccion_Tick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Timer_produccion.Tick
        Try
            ConsultaProduccion()
        Catch ex As Exception
            Timer_produccion.Enabled = False
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Timer_produccion.Enabled = True
        End Try
    End Sub

    Public Sub ConsultaRevision()
        sql = "select revision from erp_ctrl_plan_rev where active = '1'"
        revision = Consulta_Dato(sql, conexionPlanta)
    End Sub

    Private Sub Btn_aceptar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Btn_aceptar.Click
        Try
            If Date_produccion.Text.Length <= 0 Then
                MessageBox.Show("Favor de seleccionar la fecha", "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Exit Sub
            End If
            ConsultaProduccion()
            Timer_produccion.Enabled = True
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub CB_planta_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CB_planta.SelectedIndexChanged
        Try
            Select Case CB_planta.Text.Trim
                Case "SAU"
                    conexionPlanta = DesencriptaCadenaConexion(ConfigurationManager.ConnectionStrings("SAU_ERP_cnn").ConnectionString)
                Case "GPL"
                    conexionPlanta = DesencriptaCadenaConexion(ConfigurationManager.ConnectionStrings("GPL_ERP_cnn").ConnectionString)
                Case "SNP"
                    conexionPlanta = DesencriptaCadenaConexion(ConfigurationManager.ConnectionStrings("SNP_ERP_cnn").ConnectionString)
                Case "CME"
                    conexionPlanta = DesencriptaCadenaConexion(ConfigurationManager.ConnectionStrings("CUE_ERP_cnn").ConnectionString)
                Case "FIM"
                    conexionPlanta = DesencriptaCadenaConexion(ConfigurationManager.ConnectionStrings("FIM_ERP_cnn").ConnectionString)
                Case "MAZ"
                    conexionPlanta = DesencriptaCadenaConexion(ConfigurationManager.ConnectionStrings("MAZ_ERP_cnn").ConnectionString)
                Case "RIO"
                    conexionPlanta = DesencriptaCadenaConexion(ConfigurationManager.ConnectionStrings("RIO_ERP_cnn").ConnectionString)
            End Select
            CargaAreas()
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub ChartControl2_MouseDown(ByVal sender As System.Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles ChartControl2.MouseDown
        Dim nombre_comun As String
        Try
            Dim hi As ChartHitInfo = ChartControl2.CalcHitInfo(e.X, e.Y)
            Dim point As SeriesPoint = hi.SeriesPoint
            If point IsNot Nothing Then
                nombre_comun = point.Argument
                If CB_planta.Text.Trim = "SNP" Or CB_planta.Text.Trim = "JBO" Then
                    If nombre_comun.Substring(nombre_comun.Length - 2, 2) = "PT" Then
                        nombre_comun = nombre_comun.Substring(0, nombre_comun.Length - 3)
                    Else
                        nombre_comun = nombre_comun.Substring(0, nombre_comun.Length - 5)
                    End If
                End If
                _var_production_line = Consulta_Dato("select line_gacs from erp_ctrl_xref_aaids where name = '" & nombre_comun & "' and line_gacs is not null", conexionPlanta)
                _var_production_date = Date_produccion.DateTime.ToShortDateString
                _var_production_plant = CB_planta.Text.Trim
                For i = 0 To ds_prod.Tables(0).Rows.Count - 1
                    If ds_prod.Tables(0).Rows(i)("Nombre_comun").ToString.Trim = nombre_comun Then
                        _var_production_target = ds_prod.Tables(0).Rows(i)("Qty_plan").ToString.Trim
                        _var_production_actual = ds_prod.Tables(0).Rows(i)("Qty_prod").ToString.Trim
                    End If
                Next i
                Dim forma_detalle As New aaids_production_detail
                Timer_produccion.Enabled = False
                forma_detalle.ShowDialog()
                Timer_produccion.Enabled = True
            End If
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub aaids_production_KeyDown(ByVal sender As System.Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles MyBase.KeyDown
        Try
            Select Case e.KeyCode
                Case Keys.F1
                    Timer_produccion.Enabled = False
                    Dim forma As New aaids_monitor_set_goals
                    forma.ShowDialog()
                    Timer_produccion.Enabled = False
            End Select
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub aaids_production_FormClosed(ByVal sender As System.Object, ByVal e As System.Windows.Forms.FormClosedEventArgs) Handles MyBase.FormClosed
        Application.Exit()
    End Sub

    Private Sub ConsultaPendientes()

        'ACTUALIZA LOS DATOS Y MUESTRA EL TIEMPO CORRIENDO
        Dim ds As DataSet
        Dim txtLine, txtMins As String
        Try
            Label5.Text = "Tiempo muerto corriendo"
            Label5.BackColor = Color.OrangeRed
            Pendientes = False
            txtLine = ""
            txtMins = ""
            sql = "select distinct  A.Line_c, B.Name,  DATEDIFF(SECOND,Init_Downtime, GETDATE()) /60.0 Mins " & _
            "from erp.dbo.ERP_AAIDS_DOWNTIME_TIME A LEFT JOIN ERP.DBO.ERP_CTRL_XREF_AAIDS B ON A.Line_c = B.Line_gacs where status = 1   AND End_Downtime IS NULL	"
            ds = Consulta_Datos(sql, conexionERP)
            If ds.Tables(0).Rows.Count > 0 Then
                PnlTM.Visible = True
                For i = 0 To ds.Tables(0).Rows.Count - 1
                    txtLine = txtLine & ds.Tables(0).Rows(i)("Line_c").ToString & " - " & ds.Tables(0).Rows(i)("Name").ToString & vbCrLf
                    txtMins = txtMins & Math.Round(ds.Tables(0).Rows(i)("Mins"), 1) & vbCrLf
                Next
                lbl_Linea.Text = txtLine
                lbl_tiempo.Text = txtMins
                Timer2.Enabled = True
            Else
                PnlTM.Visible = False
                Timer2.Enabled = False
            End If
        Catch ex As Exception

        End Try
    End Sub


    Private Sub Timer1_Tick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Timer1.Tick
        Dim ds As DataSet
        Dim txtLine, txtMins As String
        Try
            Pendientes = True
            Dim InicioTurno As DateTime
            txtLine = ""
            txtMins = ""
            Label5.Text = "Tiempo muerto acumulado"
            Label5.BackColor = Color.Blue

            If Now.Hour < 6 Then
                InicioTurno = Today.AddDays(-1)
                InicioTurno = New DateTime(InicioTurno.Year, InicioTurno.Month, InicioTurno.Day, 17, 0, 0)
            Else
                InicioTurno = Today
                If Now.Hour > 16 Then
                    InicioTurno = New DateTime(InicioTurno.Year, InicioTurno.Month, InicioTurno.Day, 17, 0, 0)
                Else
                    InicioTurno = New DateTime(InicioTurno.Year, InicioTurno.Month, InicioTurno.Day, 7, 0, 0)
                End If
            End If


            sql = "SELECT Line_c,B.Name, SUM(DOWN_TIME)Mins FROM    dbo.ERP_AAIDS_DOWNTIME  A LEFT JOIN (select distinct line_gacs, name from  ERP_CTRL_XREF_AAIDS)   B ON A.Line_c = B.Line_gacs " & _
   " WHERE Down_time_start > '" & InicioTurno & "' GROUP BY LINE_C , B.NAME order by SUM(DOWN_TIME) desc "
            ds = Consulta_Datos(sql, conexionERP)
            If ds.Tables(0).Rows.Count > 0 Then
                PnlTM.Visible = True
                For i = 0 To ds.Tables(0).Rows.Count - 1
                    txtLine = txtLine & ds.Tables(0).Rows(i)("Line_c").ToString & " - " & ds.Tables(0).Rows(i)("Name").ToString & vbCrLf
                    txtMins = txtMins & Math.Round(ds.Tables(0).Rows(i)("Mins"), 1) & vbCrLf
                Next
                lbl_Linea.Text = txtLine
                lbl_tiempo.Text = txtMins
                Timer2.Enabled = True

            Else
                PnlTM.Visible = False
            End If
        Catch ex As Exception

        End Try


    End Sub

    Private Sub Timer2_Tick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Timer2.Tick


        Try
            If Pendientes Then
                ConsultaPendientes()
            Else
                PnlTM.Visible = False
                Timer2.Enabled = False
            End If










        Catch ex As Exception

        End Try
    End Sub
End Class