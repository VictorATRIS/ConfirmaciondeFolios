Imports DevExpress.XtraCharts

Public Class aaids_monitor_defects
    Dim _bandera_grafica_mes As Boolean = False
    Dim _mes As String

    Private Sub aaids_monitor_defects_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Try

        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub Btn_consultar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Btn_consultar.Click
        Try
            CargaDefectos()
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Public Sub CargaDefectos()
        Dim ds As New DataSet
        Dim RepositoryItemPictureEdit1 As New DevExpress.XtraEditors.Repository.RepositoryItemPictureEdit
        Dim RepositoryItemCheckBox1 As New DevExpress.XtraEditors.Repository.RepositoryItemCheckEdit

        Dim Turno As String = DeterminaTurno()

       
        GridControl1.DataSource = Nothing
        GridView1.Columns.Clear()

        sql = String.Format("SP_AAIDS_DEFECTS_TOTAL '{0}','{1}','{2}','{3}'", Date_inicial.DateTime.ToShortDateString, Date_final.DateTime.ToShortDateString, aaids_public._var_monitor_line, Turno)
        ds = Consulta_Datos(sql, conexionERP)
        GridControl1.DataSource = Nothing
        GridView1.Columns.Clear()
   

        GridControl1.DataSource = ds.Tables(0)
        GridView1.Columns(8).Width = 100
        RepositoryItemPictureEdit1.SizeMode = DevExpress.XtraEditors.Controls.PictureSizeMode.Stretch
        GridView1.Columns(8).ColumnEdit = RepositoryItemPictureEdit1
        GridView1.Columns("Fecha").SortOrder = DevExpress.Data.ColumnSortOrder.Descending
        GridView1.FocusedRowHandle = 0

        Lbl_tot_defectos.Text = Format(GridView1.RowCount, "000")
        Lbl_dias_tna.Text = Format(DiasSinTNA(), "00")
    End Sub

    Public Function DiasSinTNA() As Int32
        Dim dias, horas As Int32
        Dim fecha As DateTime
        sql = "select isnull(datediff(dd, max(defect_datetime), getdate()), 0) from OTHERS_DEFECT_RECORD " & _
            "where defect_no = 21 and line_c = '" & _var_monitor_line & "'"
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
        DiasSinTNA = dias
    End Function

    Private Sub Btn_grafico_consultar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Btn_grafico_consultar.Click
        Dim ds As New DataSet
        Try
            Cursor = Cursors.WaitCursor
            _bandera_grafica_mes = False
            sql = "select month(defect_datetime)as NoMes, datename(month, defect_datetime)as Mes, count(*) as Cantidad from 	OTHERS_DEFECT_RECORD " & _
                "where 	line_c = '" & _var_monitor_line & "' and year(defect_datetime) = '" & CB_año.Text.Trim & "' " & _
                "group by month(defect_datetime), datename(month, defect_datetime) order by  month(defect_datetime)"
            ds = Consulta_Datos(sql, conexionERP)
            ChartControl1.DataSource = Nothing
            ChartControl1.DataSource = ds.Tables(0)
            ChartControl1.Series(0).ArgumentScaleType = ScaleType.Qualitative
            ChartControl1.Series(0).ArgumentDataMember = "Mes"
            ChartControl1.Series(0).ValueScaleType = ScaleType.Numerical
            ChartControl1.Series(0).ValueDataMembers.AddRange(New String() {"Cantidad"})
            Cursor = Cursors.Default
        Catch ex As Exception
            Cursor = Cursors.Default
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub ChartControl1_MouseDown(ByVal sender As System.Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles ChartControl1.MouseDown
        Try
            Dim hi As ChartHitInfo = ChartControl1.CalcHitInfo(e.X, e.Y)
            Dim point As SeriesPoint = hi.SeriesPoint
            Dim ds As New DataSet
            If point IsNot Nothing Then
                If _bandera_grafica_mes = False Then
                    Cursor = Cursors.WaitCursor
                    _mes = point.Argument
                    sql = "select defect_nm as Mes, count(*) as Cantidad from 	OTHERS_DEFECT_RECORD " & _
                    "where 	line_c = '" & _var_monitor_line & "' and datename(month, defect_datetime) = '" & point.Argument & "' " & _
                    "and year(defect_datetime) = '" & CB_año.Text.Trim & "' " & _
                    "group by defect_nm order by  defect_nm"
                    ds = Consulta_Datos(sql, conexionERP)
                    ChartControl1.DataSource = Nothing

                    ChartControl1.DataSource = ds.Tables(0)
                    ChartControl1.Series(0).ArgumentScaleType = ScaleType.Qualitative
                    ChartControl1.Series(0).ArgumentDataMember = "Mes"
                    ChartControl1.Series(0).ValueScaleType = ScaleType.Numerical
                    ChartControl1.Series(0).ValueDataMembers.AddRange(New String() {"Cantidad"})
                    _bandera_grafica_mes = True
                    Cursor = Cursors.Default
                Else
                    Dim forma_detalle As New aaids_monitor_defects_dtl
                    forma_detalle.defecto = point.Argument
                    forma_detalle.año = CB_año.Text.Trim
                    forma_detalle.mes = _mes
                    forma_detalle.ShowDialog()
                End If
            End If
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub LabelControl4_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles LabelControl4.Click

    End Sub

    Private Sub Lbl_tot_defectos_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Lbl_tot_defectos.Click

    End Sub

    Private Sub LabelControl5_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles LabelControl5.Click

    End Sub

    Private Sub Lbl_dias_tna_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Lbl_dias_tna.Click

    End Sub
End Class