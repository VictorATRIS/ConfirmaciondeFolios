Imports System.Configuration
Imports DevExpress.XtraCharts

Public Class uc_graficas_puntos_cambio

    Public Sub CargarLineasGenerales()
        Try
            sql = "SP_AAIDS_CONSULTA_LINEAS"
            lu_linea.Properties.DataSource = Consulta_Datos(sql, conexionERP).Tables(0)
            lu_linea.Properties.DisplayMember = "Linea"
            lu_linea.Properties.ValueMember = "Linea"
            lu_linea.Properties.BestFitMode = DevExpress.XtraEditors.Controls.BestFitMode.BestFitResizePopup
            lu_linea.Properties.BestFitWidth = 1

            lu_linea.EditValue = 0
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
        'sql = "SELECT distinct Rtrim(Line_c) FROM OTHERS_DEFECT_RECORD where line_c not in ('null','')"
        'lu_linea.Properties.Items.Clear()
        'Carga_ComboDX(lu_linea, sql, conexionERP)
        'lu_linea.Properties.Items.Add("TODAS")
    End Sub

    Public Sub ConsultaTop10()
        Dim ds As DataSet
        Try
            sql = "SP_AAIDS_ERP_CHANGE_POINTS_TOP10 '" & de1.Text.Trim & "', '" & cb_turno.Text.Trim & "'"
            ds = Consulta_Datos(sql, conexionERP)
            If ds.Tables(0).Rows.Count > 0 Then
                ChartControl3.Series(0).DataSource = Nothing
                ChartControl3.DataSource = Nothing
                ChartControl3.Series(0).ArgumentDataMember = ""
                ChartControl3.DataSource = ds.Tables(0)

                ChartControl3.Series(0).ArgumentDataMember = "Linea"
                ChartControl3.Series(0).ValueDataMembers.AddRange(New String() {"CantPts"})
            End If
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Public Sub ConsultaPuntosCambioGenerales()
        Dim ds As DataSet
        Dim dat As String
        Try
            sql = "SP_AAIDS_GRAFICO_PUNTOS_CAMBIO_MMM '" & de1.Text.Trim & "', '" & cb_turno.Text & "'"
            ds = Consulta_Datos(sql, conexionERP)
            dat = "Dias"
            If ds.Tables(0).Rows.Count > 0 Then
                ChartControl2.DataSource = Nothing
                ChartControl2.Series(0).ArgumentDataMember = ""
                ChartControl2.Series(1).ArgumentDataMember = ""
                ChartControl2.Series(2).ArgumentDataMember = ""
                ChartControl2.Series(3).ArgumentDataMember = ""
                ChartControl2.Series(4).ArgumentDataMember = ""
                ChartControl2.Series(5).ArgumentDataMember = ""
                ChartControl2.DataSource = ds.Tables(0)

                ChartControl2.Series(0).ArgumentDataMember = dat
                ChartControl2.Series(0).ValueDataMembers.AddRange(New String() {"Asociado"})

                ChartControl2.Series(1).ArgumentDataMember = dat
                ChartControl2.Series(1).ValueDataMembers.AddRange(New String() {"Metodo"})

                ChartControl2.Series(2).ArgumentDataMember = dat
                ChartControl2.Series(2).ValueDataMembers.AddRange(New String() {"Material"})

                ChartControl2.Series(3).ArgumentDataMember = dat
                ChartControl2.Series(3).ValueDataMembers.AddRange(New String() {"Maquina"})

                ChartControl2.Series(4).ArgumentDataMember = dat
                ChartControl2.Series(4).ValueDataMembers.AddRange(New String() {"Soporte"})

                ChartControl2.Series(5).ArgumentDataMember = dat
                ChartControl2.Series(5).ValueDataMembers.AddRange(New String() {"Temporal"})
            End If
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Public Sub ConsultaPuntosCambioLinea()
        Dim ds As DataSet
        Dim dat As String
        Try
            If cb_turno.Text = "1" Or cb_turno.Text = "2" Then
                sql = "SP_AAIDS_GRAFICO_PUNTOS_CAMBIO_MMM_LINEA '" & de1.Text.Trim & "', '" & cb_turno.Text.Trim & "', '" & lu_linea.Text.Trim & "'"
            Else
                sql = "SP_AAIDS_GRAFICO_PUNTOS_CAMBIO_MMM_LINEA '" & de1.Text.Trim & "', '" & cb_turno.Text.Trim & "', '" & lu_linea.Text.Trim & "'"
            End If
            ds = Consulta_Datos(sql, conexionERP)
            dat = "Dias"
            If ds.Tables(0).Rows.Count > 0 Then
                ChartControl1.DataSource = Nothing
                ChartControl1.Series(0).ArgumentDataMember = ""
                ChartControl1.Series(1).ArgumentDataMember = ""
                ChartControl1.Series(2).ArgumentDataMember = ""
                ChartControl1.Series(3).ArgumentDataMember = ""
                ChartControl1.Series(4).ArgumentDataMember = ""
                ChartControl1.Series(5).ArgumentDataMember = ""
                ChartControl1.DataSource = ds.Tables(0)

                ChartControl1.Series(0).ArgumentDataMember = dat
                ChartControl1.Series(0).ValueDataMembers.AddRange(New String() {"Asociado"})

                ChartControl1.Series(1).ArgumentDataMember = dat
                ChartControl1.Series(1).ValueDataMembers.AddRange(New String() {"Metodo"})

                ChartControl1.Series(2).ArgumentDataMember = dat
                ChartControl1.Series(2).ValueDataMembers.AddRange(New String() {"Material"})

                ChartControl1.Series(3).ArgumentDataMember = dat
                ChartControl1.Series(3).ValueDataMembers.AddRange(New String() {"Maquina"})

                ChartControl1.Series(4).ArgumentDataMember = dat
                ChartControl1.Series(4).ValueDataMembers.AddRange(New String() {"Soporte"})

                ChartControl1.Series(5).ArgumentDataMember = dat
                ChartControl1.Series(5).ValueDataMembers.AddRange(New String() {"Temporal"})
            End If
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btn_exportar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        Try
            Dim NOmbrerpt As String
            NOmbrerpt = My.Computer.FileSystem.SpecialDirectories.Desktop & "\GraficaPuntosCambio.xls"
            ChartControl2.ExportToXls(NOmbrerpt)
            Process.Start(NOmbrerpt)
            DevExpress.XtraEditors.XtraMessageBox.Show("Archivo generado correctamente", "CAIDS", MessageBoxButtons.OK, MessageBoxIcon.Information)
        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try
    End Sub


    Private Sub uc_graficas_puntos_cambio_KeyDown(ByVal sender As System.Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles MyBase.KeyDown
        Try
            If e.KeyCode = Keys.Escape Then

            End If
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub de1_EditValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles de1.EditValueChanged
        Try
            If cb_turno.Text <> "" And lu_linea.Text <> "" Then
                ConsultaPuntosCambioGenerales()
                ConsultaTop10()
                CargarLineasGenerales()
                ConsultaPuntosCambioLinea()
            Else
                cb_turno.Enabled = True
            End If
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub lu_linea_EditValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles lu_linea.EditValueChanged
        Try
            If lu_linea.Text <> "" And lu_linea.EditValue <> "" Then
                ConsultaPuntosCambioLinea()
            End If
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub cb_turno_EditValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cb_turno.EditValueChanged
        Try
            If cb_turno.Text <> "" Then
                ConsultaPuntosCambioGenerales()
                ConsultaTop10()
                CargarLineasGenerales()
                lu_linea.Enabled = True
                If lu_linea.Text <> "" Then
                    ConsultaPuntosCambioLinea()
                End If
            End If
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub ChartControl2_MouseDown(ByVal sender As System.Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles ChartControl2.MouseDown
        Dim hi As ChartHitInfo = ChartControl2.CalcHitInfo(e.X, e.Y)
        Dim point As SeriesPoint = hi.SeriesPoint
        Dim ds As DataSet
        Dim forma_detalle As New frm_tabla_resultados
        Try
            If point IsNot Nothing Then
                If de1.Text <> "" Then
                    If cb_turno.Text = "1" Or cb_turno.Text = "2" Then
                        sql = "SELECT line Linea, CAST(Operator_ant as varchar) OperadorAnt, Date Fecha, CAST(Operator_no as varchar) Operator_no, Operator_nm, Station, Shift Turno " & _
                              "FROM ERP_AAIDS_CHANGE_POINTS_CERTIF  where month(date)  = month('" & de1.Text.Trim & "') " & _
                              "and year(date) = year('" & de1.Text.Trim & "') and day(date) = '" & point.Argument & "' and shift = '" & cb_turno.Text & "' " & _
                              "UNION " & _
                              "select Area Linea, 'NA' OperadorAnt, Fecha Fecha, Entrenamiento Operator_no, b.prettyname Operator_nm, Estacion Station, Turno Turno  " & _
                              "from erp_aaids_checklist_PuntosCambioMMM a left join erp_aaids_colabora b on a.entrenamiento = b.cb_codigo " & _
                              "where month(fecha)  = month('" & de1.Text.Trim & "') and year(fecha) = year('" & de1.Text.Trim & "') and day(fecha) = '" & point.Argument & "' and turno = '" & cb_turno.Text & "'"
                    Else
                        sql = "SELECT line Linea, CAST(Operator_ant as varchar) OperadorAnt, Date Fecha, CAST(Operator_no as varchar) Operator_no, Operator_nm, Station, Shift Turno" & _
                              "FROM ERP_AAIDS_CHANGE_POINTS_CERTIF  where month(date)  = month('05/01/2024') " & _
                              "and year(date) = year('05/01/2024') and day(date) = '2' and shift = '1' " & _
                              "UNION " & _
                              "select Area Linea, 'NA' OperadorAnt, Fecha Fecha, Entrenamiento Operator_no, b.prettyname Operator_nm, Estacion Station, Turno Turno  " & _
                              "from erp_aaids_checklist_PuntosCambioMMM a left join erp_aaids_colabora b on a.entrenamiento = b.cb_codigo " & _
                              "where month(fecha)  = month('" & de1.Text.Trim & "') and year(fecha) = year('" & de1.Text.Trim & "') and day(fecha) = '" & point.Argument & "'"
                    End If
                End If
                ds = Consulta_Datos(sql, conexionERP)
                If ds.Tables(0).Rows.Count > 0 Then
                    forma_detalle.gc_datos.DataSource = ds.Tables(0)
                    forma_detalle.lbl_grafica.Text = ChartControl2.Titles(1).ToString
                    var_tipo_entrd = "PtsCambio"
                    forma_detalle.ShowDialog()
                End If
            End If
        Catch ex As Exception
            Cursor = Cursors.Default
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "CAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub ChartControl3_MouseDown(ByVal sender As System.Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles ChartControl3.MouseDown
        Dim hi As ChartHitInfo = ChartControl3.CalcHitInfo(e.X, e.Y)
        Dim point As SeriesPoint = hi.SeriesPoint
        Dim ds As DataSet
        Dim forma_detalle As New frm_tabla_resultados
        Try
            If point IsNot Nothing Then
                If de1.Text <> "" Then
                    If cb_turno.Text = "1" Or cb_turno.Text = "2" Then
                        sql = "SELECT line Linea, CAST(Operator_ant as varchar) OperadorAnt, Date Fecha, CAST(Operator_no as varchar) Operator_no, Operator_nm, Station, Shift Turno " & _
                              "FROM ERP_AAIDS_CHANGE_POINTS_CERTIF  where month(date)  = month('" & de1.Text.Trim & "') " & _
                              "and year(date) = year('" & de1.Text.Trim & "') and shift = '" & cb_turno.Text & "' and Area = '" & point.Argument & "'" & _
                              "UNION " & _
                              "select Area Linea, 'NA' OperadorAnt, Fecha Fecha, Entrenamiento Operator_no, b.prettyname Operator_nm, Estacion Station, Turno Turno  " & _
                              "from erp_aaids_checklist_PuntosCambioMMM a left join erp_aaids_colabora b on a.entrenamiento = b.cb_codigo " & _
                              "where month(fecha)  = month('" & de1.Text.Trim & "') and year(fecha) = year('" & de1.Text.Trim & "') and Area = '" & point.Argument & "' and turno = '" & cb_turno.Text & "'"
                    Else
                        sql = "SELECT line Linea, CAST(Operator_ant as varchar) OperadorAnt, Date Fecha, CAST(Operator_no as varchar) Operator_no, Operator_nm, Station, Shift Turno" & _
                              "FROM ERP_AAIDS_CHANGE_POINTS_CERTIF  where month(date)  = month('" & de1.Text.Trim & "') " & _
                              "and year(date) = year('" & de1.Text.Trim & "') and line = '" & point.Argument & "'" & _
                              "UNION " & _
                              "select Area Linea, 'NA' OperadorAnt, Fecha Fecha, Entrenamiento Operator_no, b.prettyname Operator_nm, Estacion Station, Turno Turno  " & _
                              "from erp_aaids_checklist_PuntosCambioMMM a left join erp_aaids_colabora b on a.entrenamiento = b.cb_codigo " & _
                              "where month(fecha)  = month('" & de1.Text.Trim & "') and year(fecha) = year('" & de1.Text.Trim & "') and Area = '" & point.Argument & "'"
                    End If
                End If
                ds = Consulta_Datos(sql, conexionERP)
                If ds.Tables(0).Rows.Count > 0 Then
                    forma_detalle.gc_datos.DataSource = ds.Tables(0)
                    forma_detalle.lbl_grafica.Text = ChartControl3.Titles(1).ToString
                    var_tipo_entrd = "PtsCambio"
                    forma_detalle.ShowDialog()
                End If
            End If
        Catch ex As Exception
            Cursor = Cursors.Default
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "CAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub ChartControl1_MouseDown(ByVal sender As System.Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles ChartControl1.MouseDown
        Dim hi As ChartHitInfo = ChartControl1.CalcHitInfo(e.X, e.Y)
        Dim point As SeriesPoint = hi.SeriesPoint
        Dim ds As DataSet
        Dim forma_detalle As New frm_tabla_resultados
        Try
            If point IsNot Nothing Then
                If de1.Text <> "" Then
                    If cb_turno.Text = "1" Or cb_turno.Text = "2" Then
                        sql = "SELECT line Linea, CAST(Operator_ant as varchar) OperadorAnt, Date Fecha, CAST(Operator_no as varchar) Operator_no, Operator_nm, Station, Shift Turno " & _
                              "FROM ERP_AAIDS_CHANGE_POINTS_CERTIF  where month(date)  = month('" & de1.Text.Trim & "') " & _
                              "and year(date) = year('" & de1.Text.Trim & "') and day(date) = '" & point.Argument & "' and shift = '" & cb_turno.Text & "' and line = '" & lu_linea.Text & "'" & _
                              "UNION " & _
                              "select Area Linea, 'NA' OperadorAnt, Fecha Fecha, Entrenamiento Operator_no, b.prettyname Operator_nm, Estacion Station, Turno Turno  " & _
                              "from erp_aaids_checklist_PuntosCambioMMM a left join erp_aaids_colabora b on a.entrenamiento = b.cb_codigo " & _
                              "where month(fecha)  = month('" & de1.Text.Trim & "') and year(fecha) = year('" & de1.Text.Trim & "') and day(fecha) = '" & point.Argument & "' and turno = '" & cb_turno.Text & "' and Area = '" & lu_linea.Text & "'"
                    Else
                        sql = "SELECT line Linea, CAST(Operator_ant as varchar) OperadorAnt, Date Fecha, CAST(Operator_no as varchar) Operator_no, Operator_nm, Station, Shift Turno " & _
                              "FROM ERP_AAIDS_CHANGE_POINTS_CERTIF  where month(date)  = month('" & de1.Text.Trim & "') " & _
                              "and year(date) = year('" & de1.Text.Trim & "') and day(date) = '" & point.Argument & "' and shift = '" & cb_turno.Text & "' and line = '" & lu_linea.Text & "'" & _
                              "UNION " & _
                              "select Area Linea, 'NA' OperadorAnt, Fecha Fecha, Entrenamiento Operator_no, b.prettyname Operator_nm, Estacion Station, Turno Turno  " & _
                              "from erp_aaids_checklist_PuntosCambioMMM a left join erp_aaids_colabora b on a.entrenamiento = b.cb_codigo " & _
                              "where month(fecha)  = month('" & de1.Text.Trim & "') and year(fecha) = year('" & de1.Text.Trim & "') and day(fecha) = '" & point.Argument & "' and Area = '" & lu_linea.Text & "'"
                    End If
                End If
                ds = Consulta_Datos(sql, conexionERP)
                If ds.Tables(0).Rows.Count > 0 Then
                    forma_detalle.gc_datos.DataSource = ds.Tables(0)
                    forma_detalle.lbl_grafica.Text = ChartControl1.Titles(1).ToString
                    var_tipo_entrd = "PtsCambio"
                    forma_detalle.ShowDialog()
                End If
            End If
        Catch ex As Exception
            Cursor = Cursors.Default
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "CAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub uc_graficas_puntos_cambio_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Try
            lu_linea.EditValue = ""
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "CAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub


End Class
