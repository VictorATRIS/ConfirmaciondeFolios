Imports System.Configuration
Public Class uc_analisis_tiempo_muerto
    Dim sql As String
    Dim Cadena As String
    'Private Sub CargarCombo()
    '    Try
    '        Dim Arreglo() As String
    '        Cadena = ConfigurationManager.AppSettings("aaids_monitor_available_lines")
    '        Arreglo = Cadena.Split(";")
    '        For Each i In Arreglo
    '            cb_linea.Properties.Items.Add(i)
    '        Next i
    '    Catch ex As Exception
    '        DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
    '    End Try
    'End Sub
    Public Sub CargarLineasGenerales()
        sql = "SP_AAIDS_CONSULTA_LINEAS"
        lu_linea.Properties.DataSource = Consulta_Datos(sql, conexionERP).Tables(0)
        lu_linea.Properties.DisplayMember = "Linea"
        lu_linea.Properties.ValueMember = "Linea"
        lu_linea.Properties.BestFitMode = DevExpress.XtraEditors.Controls.BestFitMode.BestFitResizePopup
        lu_linea.Properties.BestFitWidth = 1
        lu_linea.EditValue = 0
    End Sub

    'Private Sub ConsultaTM()
    '    Try
    '        Dim ds As DataSet, Cadena As String

    '        Cadena = ConfigurationManager.AppSettings("aaids_monitor_available_lines")
    '        sql = "SELECT a.Line_c As Linea, format(a.Down_time_start, 'yyyy-MM-dd hh:mm:ss') As InicioTM, format(a.Down_time_end, 'yyyy-MM-dd hh:mm:ss') As FinTM, Format(a.Down_time,'0.##') As Total, a.Department As Departamento, a.Reason_1 As Motivo" & _
    '              " From ERP_AAIDS_DOWNTIME a left join ERP_AAIDS_DOWNTIME_ANALYSIS b on format(a.Crtd_datetime, 'yyyy-MM-dd hh:mm:ss') = format(b.Crtd_datetime, 'yyyy-MM-dd hh:mm:ss')" & _
    '              " Where a.down_time > 25 And a.Line_c in ('" & Cadena.Replace(";", "','") & "') And b.Analisis is null and b.Contramedida is null " & _
    '              " And a.crtd_datetime between getdate() and CONVERT(VARCHAR(10),dateadd(dd, -60, getdate()),101)"
    '        ds = Consulta_Datos(sql, conexionERP)
    '        gc_analisisTM.DataSource = ds.Tables(0)
    '        gv_analisisTM.BestFitColumns()
    '    Catch ex As Exception
    '        DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
    '    End Try
    'End Sub

    Private Sub uc_analisis_tiempo_muerto_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        CargarLineasGenerales()
        'ConsultaTM()
        de1.Text = Date.Today.AddDays(-1)
        de2.Text = Date.Today
        dtp_fecha.Text = Date.Today
    End Sub

    Private Sub gc_analisisTM_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles gc_analisisTM.Click
        Dim Linea, Fecha As String
        Dim ds As DataSet
        Try
            Dim RowSlct = gv_analisisTM.FocusedRowHandle()
            If RowSlct >= 0 Then
                Linea = gv_analisisTM.GetRowCellValue(RowSlct, "LineaMQ").ToString().Trim
                fecha = gv_analisisTM.GetRowCellValue(RowSlct, "Fecha").ToString().Trim

                sql = "SP_AAIDS_DOWN_TIME_TOTAL_DTL '" & Linea & "', '" & Fecha & "', '" & cb_turno.Text & "'"
                ds = Consulta_Datos(sql, conexionERP)
                gv_dtl.Columns.Clear()
                gc_dtl.DataSource = ds.Tables(0)
                gv_dtl.BestFitColumns()

            End If
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btn_consultar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_consultar.Click
        Try
            Dim ds As DataSet
            Cadena = ConfigurationManager.AppSettings("aaids_monitor_available_lines")
            sql = "SP_AAIDS_CONSULTA_DOWNTIME '" & lu_linea.Text & "', '" & de1.Text & "', '" & de2.Text & "'"
            ds = Consulta_Datos(sql, conexionERP)
            gc_tm.DataSource = ds.Tables(0)
            gv_tm.BestFitColumns()
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub SimpleButton1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles SimpleButton1.Click
        Dim XLSnm As String
        Try
            If gv_tm.RowCount > 0 Then
                XLSnm = My.Computer.FileSystem.SpecialDirectories.Desktop & "\Rpt_AAIDS_AnalisisTM.xls"
                gc_tm.ExportToXls(XLSnm)
                Process.Start(XLSnm)
            End If
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btn_registrar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_registrar.Click
        Try
            If te_linea.Text <> "" Or fechaini.Text <> "" Or te_motivo.Text <> "" Or te_motivo.Text <> "" Or te_analisis.Text <> "" Then
                sql = "INSERT INTO ERP_AAIDS_DOWNTIME_ANALYSIS VALUES ('" & te_linea.Text & "', '" & te_motivo.Text & "', '" & te_analisis.Text & "', '" & te_contramedida.Text & "', '" & fechaini.Text & "')"
                Executa_Query(sql, conexionERP)
                DevExpress.XtraEditors.XtraMessageBox.Show("Contramedida registrada correctamente", "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Information)
                te_linea.Text = ""
                fechaini.Text = ""
                te_motivo.Text = ""
                te_motivo.Text = ""
                te_analisis.Text = ""
                GroupControl2.Enabled = False
            Else
                DevExpress.XtraEditors.XtraMessageBox.Show("Llene todos los campos", "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End If
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub XtraTabControl1_SelectedPageChanged(ByVal sender As System.Object, ByVal e As DevExpress.XtraTab.TabPageChangedEventArgs) Handles XtraTabControl1.SelectedPageChanged
        te_linea.Text = ""
        fechaini.Text = ""
        te_motivo.Text = ""
        te_analisis.Text = ""
        te_contramedida.Text = ""
    End Sub



    Private Sub cb_turno_SelectedValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cb_turno.SelectedValueChanged
        Dim ds As DataSet
        Try
            sql = "[SP_AAIDS_DOWN_TIME_TOTAL] '" & dtp_fecha.Text & "', '" & cb_turno.Text & "'"
            ds = Consulta_Datos(sql, conexionERP)
            gv_analisisTM.Columns.Clear()
            gc_analisisTM.DataSource = ds.Tables(0)
            gv_analisisTM.BestFitColumns()
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub GenerarFolioToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles GenerarFolioToolStripMenuItem.Click
        Try
            Dim TM As Double 
            Dim RowSlctTot = gv_analisisTM.FocusedRowHandle()
            Dim RowSlctDtl = gv_dtl.FocusedRowHandle()
            If RowSlctTot >= 0 Or RowSlctDtl >= 0 Then
                TM = gv_analisisTM.GetRowCellValue(RowSlctTot, "TotalTM").ToString().Trim
                te_linea.Text = gv_dtl.GetRowCellValue(RowSlctDtl, "LineaMQ").ToString().Trim
                te_motivo.Text = gv_dtl.GetRowCellValue(RowSlctDtl, "Motivo").ToString().Trim

                If TM > 25 Then
                    GroupControl2.Enabled = True
                Else
                    DevExpress.XtraEditors.XtraMessageBox.Show("No se puede analizar tiempos menores a 25 min", "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Information)
                End If
            End If
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub dtp_fecha_EditValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles dtp_fecha.EditValueChanged
        Dim ds As DataSet
        Try
            If cb_turno.Text <> "" Then
                sql = "[SP_AAIDS_DOWN_TIME_TOTAL] '" & dtp_fecha.Text & "', '" & cb_turno.Text & "'"
                ds = Consulta_Datos(sql, conexionERP)
                gv_analisisTM.Columns.Clear()
                gc_analisisTM.DataSource = ds.Tables(0)
                gv_analisisTM.BestFitColumns()
            End If
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub
End Class
