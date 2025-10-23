Imports System.Net.Mime.MediaTypeNames
Imports System.Configuration

Public Class aaids_defects_total
    Dim bandera_load As Boolean = True
    Private Sub aaids_defects_total_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Try
            Date_final.DateTime = Convert.ToDateTime(Consulta_Dato("select getdate()", conexionERP)).ToShortDateString
            Date_inicial.DateTime = Date_final.DateTime.AddDays(-7).ToShortDateString
            CargaLineas()
            CargaDefectos()
            bandera_load = False
            Timer1.Interval = System.Configuration.ConfigurationManager.AppSettings("aaids_interval_production").ToString
            Timer1.Enabled = True
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Public Sub CargaDefectos()
        Dim ds As New DataSet
        Dim RepositoryItemPictureEdit1 As New DevExpress.XtraEditors.Repository.RepositoryItemPictureEdit
        Dim RepositoryItemCheckBox1 As New DevExpress.XtraEditors.Repository.RepositoryItemCheckEdit
        Dim linea As String
        Dim Turno As String = "0"
        If cb_Turno.Text = "1" Then
            Turno = "1"
        End If
        If cb_Turno.Text = "2" Then
            Turno = "2"
        End If

        If StrComp(CB_lineas.Text.Trim, "TODAS", CompareMethod.Text) = 0 Then
            linea = CB_lineas.Text.Trim
        Else
            linea = CB_lineas.Text.Split("-").GetValue(0).ToString.Trim
        End If
        GridControl1.DataSource = Nothing
        GridView1.Columns.Clear()

        sql = String.Format("SP_AAIDS_DEFECTS_TOTAL '{0}','{1}','{2}','{3}'", Date_inicial.DateTime.ToShortDateString, Date_final.DateTime.ToShortDateString, linea, Turno)
        ds = Consulta_Datos(sql, conexionERP)

        GridControl1.DataSource = ds.Tables(0)
        GridView1.Columns(8).Width = 100
        RepositoryItemPictureEdit1.SizeMode = DevExpress.XtraEditors.Controls.PictureSizeMode.Stretch
        GridView1.Columns(8).ColumnEdit = RepositoryItemPictureEdit1
        GridView1.Columns("Fecha").SortOrder = DevExpress.Data.ColumnSortOrder.Descending
        GridView1.FocusedRowHandle = 0

        Lbl_tot_defectos.Text = Format(GridView1.RowCount, "000")
        Lbl_dias_tna.Text = Format(DiasSinTNA(), "00")

        sql = "select * from others_defect_tna"
        If Existe_Dato(sql, conexionERP) Then
            'AxWindowsMediaPlayer1.URL = "C:\NG.wav"
            sql = "delete others_defect_tna"
            Executa_Query(sql, conexionERP)
            'Process.Start("C:\NG.wav")
        End If
    End Sub

    Public Function DiasSinTNA() As Int32
        Dim dias, horas As Int32
        Dim fecha As DateTime
        sql = "select isnull(datediff(dd, max(defect_datetime), getdate()), 0) from OTHERS_DEFECT_RECORD where defect_no = 21"
        'sql = "SP_AAIDS_DEFECTS_COUNT"
        dias = Consulta_Dato(sql, conexionERP)
        If dias > 0 Then
            dias = Consulta_Dato(sql, conexionERP) - 1
        End If

        sql = "select getdate()"
        fecha = Consulta_Dato(sql, conexionERP)
        Select Case fecha.DayOfWeek
            Case DayOfWeek.Monday
                If dias >= 1 Then dias = dias - 2
            Case DayOfWeek.Tuesday
                If dias >= 2 Then dias = dias - 2
            Case DayOfWeek.Wednesday
                If dias >= 3 Then dias = dias - 2
            Case DayOfWeek.Thursday
                If dias >= 4 Then dias = dias - 2
            Case DayOfWeek.Friday
                If dias >= 5 Then dias = dias - 2
        End Select
        If dias = -1 Then
            dias = 1
        End If
        DiasSinTNA = dias
    End Function

    Private Sub Date_inicial_EditValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Date_inicial.EditValueChanged
        Try
            If bandera_load Then
                Exit Sub
            End If
            CargaDefectos()
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub Date_final_EditValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Date_final.EditValueChanged
        Try
            If bandera_load Then
                Exit Sub
            End If
            CargaDefectos()
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub Timer1_Tick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Timer1.Tick
        Try
            MuestraPresentacion()
            CargaDefectos()
            'Dim forma As New aaids_production_byhour
            'forma.Show()
            'Close()
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Public Sub CargaLineas()
        Dim ds As New DataSet
        sql = "select rtrim(ltrim(line_c)) + ' - ' + rtrim(ltrim(line_nm))as Linea from line_mst where line_c in (select distinct line_c " & _
            "from insp_res where upd_dt between dateadd(dd, -20, getdate()) and getdate())order by line_c"
        ds = Consulta_Datos(sql, conexionGACS)
        CB_lineas.Properties.Items.Add("TODAS")
        For i = 0 To ds.Tables(0).Rows.Count - 1
            CB_lineas.Properties.Items.Add(ds.Tables(0).Rows(i)(0).ToString.Trim)
        Next i
        CB_lineas.SelectedIndex = 0
    End Sub

    Private Sub CB_lineas_SelectedValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CB_lineas.SelectedValueChanged
        Try
            CargaDefectos()
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub GridView1_RowStyle(ByVal sender As System.Object, ByVal e As DevExpress.XtraGrid.Views.Grid.RowStyleEventArgs) Handles GridView1.RowStyle
        Try
            If e.RowHandle < 0 Then
                Exit Sub
            End If
            If GridView1.GetRowCellValue(e.RowHandle, GridView1.Columns(0)).ToString.Trim = "9162" Then
                Dim aux As String
                aux = "0"
            End If
            If GridView1.GetRowCellValue(e.RowHandle, GridView1.Columns(1)).ToString.Trim.Length > 0 Then
                If GridView1.GetRowCellValue(e.RowHandle, GridView1.Columns(1)).ToString.Trim = "Terminal no asentada" Then
                    e.Appearance.BackColor = Color.Red
                End If
            End If
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub aaids_defects_total_KeyDown(ByVal sender As System.Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles MyBase.KeyDown
        Select Case e.KeyCode
            Case Keys.F1
                'Dim forma As New aaids_defects_byday
                '_var_defects_date_ini = Date_inicial.DateTime.ToShortDateString
                '_var_defects_date_fin = Date_final.DateTime.ToShortDateString
                'forma.Show()
                'Close()
        End Select
    End Sub

    Public Sub MuestraPresentacion()
        Timer1.Enabled = False
        Dim oApp As Microsoft.Office.Interop.PowerPoint.Application
        Dim oPres As Microsoft.Office.Interop.PowerPoint.Presentation
        Dim plantilla As String = String.Format("{0}\{1}", Windows.Forms.Application.StartupPath, ConfigurationManager.AppSettings("aaids_presentation"))

        If ConfigurationManager.AppSettings("aaids_presentation").Length = 0 Then
            Timer1.Enabled = True
            Exit Sub
        End If
        oApp = New Microsoft.Office.Interop.PowerPoint.Application()
        oApp.Visible = True
        oApp.WindowState = Microsoft.Office.Interop.PowerPoint.PpWindowState.ppWindowMaximized
        oPres = oApp.Presentations.Open(plantilla, , , True)
        System.Threading.Thread.Sleep(Convert.ToInt32(System.Configuration.ConfigurationManager.AppSettings("aaids_interval_presentation").ToString))
        'Do While oApp.SlideShowWindows.Count >= 1
        '    System.Windows.Forms.Application.DoEvents()
        'Loop
        oPres.Close()
        oPres = Nothing
        oApp.Quit()
        oApp = Nothing
        GC.Collect()
        Timer1.Enabled = True
    End Sub

    Private Sub Btn_consulta_avanzada_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Btn_consulta_avanzada.Click
        Try
            Dim forma As New aaids_defects_total_advanced_search
            forma.ShowDialog()
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub aaids_defects_total_FormClosing(ByVal sender As System.Object, ByVal e As System.Windows.Forms.FormClosingEventArgs) Handles MyBase.FormClosing
        System.Windows.Forms.Application.Exit()
    End Sub

    
    Private Sub cb_Turno_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cb_Turno.SelectedIndexChanged
        Try
            If bandera_load Then
                Exit Sub
            End If
            CargaDefectos()
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub CB_lineas_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CB_lineas.SelectedIndexChanged

    End Sub
End Class