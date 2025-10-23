Imports System.Configuration
Imports DevExpress.XtraCharts

Public Class uc_graficas_defectos
    Dim sql As String
    Dim Tipo As String
    'Dim _tpo_turno As Int16
    Dim prod As Int32

    Public Sub CargaProdHora()
        Try
            Dim ds As DataSet
            If cb_turno.Text = "1" Then
                sql = "SP_AAIDS_MONITOR_PROD_BYHOUR_1SHIFT   '" & lu_linea.Text & "'"
            Else
                If cb_turno.Text = "2" Then

                    sql = "SP_AAIDS_MONITOR_PROD_BYHOUR_2SHIFT   '" & lu_linea.Text & "'"
                Else
                    sql = "SP_AAIDS_MONITOR_PROD_BYHOUR_3SHIFT   '" & lu_linea.Text & "'"
                End If
            End If
            ds = Consulta_Datos(sql, conexionPlanta)
            For i = 0 To ds.Tables(0).Rows.Count - 2
                prod += Convert.ToInt32(ds.Tables(0).Rows(i)("Produccion"))
            Next i
            ConsultaIPD()
        Catch ex As Exception
            Throw New Exception(ex.Message)
        End Try
    End Sub

    Public Sub CargarCategoriasDefecto()
        Dim ds As DataSet
        Try
            If lu_linea.Text <> "" Then
                If cb_turno.Text = "1" Then

                    sql = "select LEFT(Defect_nm,CHARINDEX(':',Defect_nm)-1) Defecto, count(*) Total from OTHERS_DEFECT_RECORD " & _
                          "where month(Defect_datetime)  = month('" & de1.Text.Trim & "') and year(Defect_datetime) = year('" & de1.Text.Trim & "') and line_c  = '" & lu_linea.Text.Trim & "'" & _
                          "and Operator_no not like 'prov%' and Operator_no not like 'PROCESO%' " & _
                          "and (CONVERT(VARCHAR,Defect_datetime,114) BETWEEN '07:00:00' AND '16:50:00') and line_c = '" & lu_linea.Text.Trim & "' group by LEFT(Defect_nm,CHARINDEX(':',Defect_nm)-1)"
                ElseIf cb_turno.Text = "2" Then
                    sql = "select LEFT(Defect_nm,CHARINDEX(':',Defect_nm)-1) Defecto, count(*) Total from OTHERS_DEFECT_RECORD " & _
                          "where month(Defect_datetime)  = month('" & de1.Text.Trim & "') and year(Defect_datetime) = year('" & de1.Text.Trim & "') and line_c  = '" & lu_linea.Text.Trim & "'" & _
                          "and Operator_no not like 'prov%' and Operator_no not like 'PROCESO%' " & _
                          "and (CONVERT(VARCHAR,Defect_datetime,114) BETWEEN '17:00:00' AND DATEADD(DD,1,Defect_datetime) + ' 02:50:00') and line_c = '" & lu_linea.Text.Trim & "' group by LEFT(Defect_nm,CHARINDEX(':',Defect_nm)-1)"
                Else
                    sql = "select LEFT(Defect_nm,CHARINDEX(':',Defect_nm)-1) Defecto, count(*) Total from OTHERS_DEFECT_RECORD " & _
                          "where month(Defect_datetime)  = month('" & de1.Text.Trim & "') and year(Defect_datetime) = year('" & de1.Text.Trim & "') and line_c  = '" & lu_linea.Text.Trim & "' group by LEFT(Defect_nm,CHARINDEX(':',Defect_nm)-1)"
                End If
                ds = Consulta_Datos(sql, conexionERP)
                If ds.Tables(0).Rows.Count > 0 Then
                    ChartControl4.Series(0).DataSource = Nothing
                    ChartControl4.DataSource = Nothing
                    ChartControl4.Series(0).ArgumentDataMember = ""
                    ChartControl4.DataSource = ds.Tables(0)
                    ChartControl4.Series(0).ArgumentDataMember = "Defecto"
                    ChartControl4.Series(0).ValueDataMembers.AddRange(New String() {"Total"})
                Else
                    ChartControl4.Series(0).DataSource = Nothing
                    ChartControl4.DataSource = Nothing
                    ChartControl4.Series(0).ArgumentDataMember = ""
                End If
            End If
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Public Sub CargarLineasGenerales()
        'Dim ds As DataSet
        sql = "SP_AAIDS_CONSULTA_LINEAS"
        lu_linea.Properties.DataSource = Consulta_Datos(sql, conexionERP).Tables(0)
        lu_linea.Properties.DisplayMember = "Linea"
        lu_linea.Properties.ValueMember = "Linea"
        lu_linea.Properties.BestFitMode = DevExpress.XtraEditors.Controls.BestFitMode.BestFitResizePopup
        lu_linea.Properties.BestFitWidth = 1
        lu_linea.EditValue = 0
        'lu_linea.Properties.DisplayMember = "Nombre"
        'lu_linea.Properties.ValueMember = "Nombre"
        'lu_linea.Properties.DisplayMember = "Linea"
        'lu_linea.Properties.ValueMember = "Linea"



        'lu_linea.Properties.Items.Clear()
        'Carga_ComboDX(lu_linea, sql, conexionERP)
        'lu_linea.Properties.Items.Add("TODAS")
    End Sub

    Public Sub ConsultaIPD()
        Dim ds As DataSet
        Try
            If de1.Text <> "" Then

                sql = "SP_OTHERS_IPD_GRAPHIC '" & Format(prod, "0.0") & "', '" & lu_linea.Text.Trim & "', '" & de1.Text.Trim & "', '" & cb_turno.Text.Trim & "'"
                ds = Consulta_Datos(sql, conexionERP)
                If ds.Tables(0).Rows.Count > 0 Then
                    ChartControl1.Series(0).DataSource = Nothing
                    ChartControl1.DataSource = Nothing
                    ChartControl1.Series(1).ArgumentDataMember = ""
                    ChartControl1.Series(1).DataSource = Nothing
                    ChartControl1.Series(0).ArgumentDataMember = ""
                    ChartControl1.DataSource = ds.Tables(0)

                    ChartControl1.Series(0).ArgumentDataMember = "Dia"
                    ChartControl1.Series(0).ValueDataMembers.AddRange(New String() {"IPD"})
                    ChartControl1.Series(1).ArgumentDataMember = "Dia"
                    ChartControl1.Series(1).ValueDataMembers.AddRange(New String() {"Meta"})
                Else
                    ChartControl1.Series(0).DataSource = Nothing
                    ChartControl1.DataSource = Nothing
                    ChartControl1.Series(1).ArgumentDataMember = ""
                    ChartControl1.Series(1).DataSource = Nothing
                    ChartControl1.Series(0).ArgumentDataMember = ""
                End If
            End If
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Public Sub ConsultaDefectosOperador()
        Dim ds As DataSet
        Try
            If de1.Text <> "" Then
                If cb_turno.Text = "1" Then
                    sql = "SELECT ISNULL(B.PRETTYNAME,'Operador Baja') as Operator, COUNT(ISNULL(B.CB_CODIGO,'1'))CantDefects FROM OTHERS_DEFECT_RECORD A " & _
                          "LEFT JOIN erp_aaids_colabora B ON A.Operator_no = B.CB_CODIGO " & _
                          "where month(Defect_datetime)  = month('" & de1.Text.Trim & "') and year(Defect_datetime) = year('" & de1.Text.Trim & "') " & _
                          "and A.Operator_no not like 'prov%' and A.Operator_no not like 'PROCESO%' " & _
                          "and (CONVERT(VARCHAR,Defect_datetime,114) BETWEEN '07:00:00' AND '16:50:00') and line_c = '" & lu_linea.Text.Trim & "' group by B.PRETTYNAME"
                ElseIf cb_turno.Text = "2" Then
                    sql = "SELECT ISNULL(B.PRETTYNAME,'Operador Baja') as Operator, COUNT(ISNULL(B.CB_CODIGO,'1'))CantDefects  FROM OTHERS_DEFECT_RECORD A " & _
                          "LEFT JOIN erp_aaids_colabora B ON A.Operator_no = B.CB_CODIGO " & _
                          "where month(Defect_datetime)  = month('" & de1.Text.Trim & "') and year(Defect_datetime) = year('" & de1.Text.Trim & "') " & _
                          "and A.Operator_no not like 'prov%' and A.Operator_no not like 'PROCESO%' " & _
                          "and (CONVERT(VARCHAR,Defect_datetime,114) BETWEEN '17:00:00' AND DATEADD(DD,1,Defect_datetime) + ' 02:50:00') and line_c = '" & lu_linea.Text.Trim & "' group by B.PRETTYNAME"
                Else
                    sql = "SELECT ISNULL(B.PRETTYNAME,'Operador Baja') as Operator, COUNT(ISNULL(B.CB_CODIGO,'1'))CantDefects  FROM OTHERS_DEFECT_RECORD A " & _
                          "LEFT JOIN erp_aaids_colabora B ON A.Operator_no = B.CB_CODIGO " & _
                         "where month(Defect_datetime)  = month('" & de1.Text.Trim & "') and year(Defect_datetime) = year('" & de1.Text.Trim & "') " & _
                         "and A.Operator_no not like 'prov%' and A.Operator_no not like 'PROCESO%' and line_c = '" & lu_linea.Text.Trim & "' group by B.PRETTYNAME"
                End If
                ds = Consulta_Datos(sql, conexionERP)
                If ds.Tables(0).Rows.Count > 0 Then
                    ChartControl3.Series(0).DataSource = Nothing
                    ChartControl3.DataSource = Nothing
                    ChartControl3.Series(0).ArgumentDataMember = ""
                    ChartControl3.DataSource = ds.Tables(0)

                    ChartControl3.Series(0).ArgumentDataMember = "Operator"
                    ChartControl3.Series(0).ValueDataMembers.AddRange(New String() {"CantDefects"})
                Else
                    ChartControl3.Series(0).DataSource = Nothing
                    ChartControl3.DataSource = Nothing
                    ChartControl3.Series(0).ArgumentDataMember = ""
                End If
            End If
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Public Sub ConsultaDefectosGenerales()
        Dim ds As DataSet
        Try
            If de1.Text <> "" Then
                sql = "SP_AAIDS_DEFECTS_MONTH '" & lu_linea.Text.Trim & "', '" & de1.Text.Trim & "', '" & cb_turno.Text & "'"
                ds = Consulta_Datos(sql, conexionERP)
                If ds.Tables(0).Rows.Count > 0 Then
                    ChartControl2.Series(0).DataSource = Nothing
                    ChartControl2.DataSource = Nothing
                    ChartControl2.Series(0).ArgumentDataMember = ""
                    ChartControl2.DataSource = ds.Tables(0)

                    ChartControl2.Series(0).ArgumentDataMember = "Dias"
                    ChartControl2.Series(0).ValueDataMembers.AddRange(New String() {"CantDefects"})
                Else
                    ChartControl2.Series(0).DataSource = Nothing
                    ChartControl2.DataSource = Nothing
                    ChartControl2.Series(0).ArgumentDataMember = ""
                End If
            End If
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub uc_graficas_defectos_Load_1(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        de1.Text = Date.Today.AddDays(-1)
        lu_linea.EditValue = Nothing
    End Sub

    Private Sub de1_EditValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles de1.EditValueChanged
        Try
            If cb_turno.Text <> "" And lu_linea.Text <> "" Then
                ConsultaDefectosGenerales()
                ConsultaDefectosOperador()
                ConsultaIPD()
                CargarCategoriasDefecto()
                'CargaProdHora()
            Else
                cb_turno.Enabled = True
            End If
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub cb_turno_EditValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cb_turno.EditValueChanged
        Try
            If cb_turno.Text <> "" Then
                lu_linea.Enabled = True
                CargarLineasGenerales()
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
                    If cb_turno.Text = "1" Then
                        sql = "SELECT Line_c, Defect_no, Defect_nm, A.Station,A.Operator_no, ISNULL(B.PRETTYNAME,'Operador Baja') Nombre , Repaired_by,Inspector_no,Comments,Defect_datetime " & _
                              "FROM OTHERS_DEFECT_RECORD  A LEFT JOIN erp_aaids_colabora B ON A.Operator_no = B.CB_CODIGO " & _
                              "where month(Defect_datetime)  = month('" & de1.Text.Trim & "') and year(Defect_datetime) = year('" & de1.Text.Trim & "') " & _
                              "and A.Operator_no not like 'prov%' and A.Operator_no not like 'PROCESO%' " & _
                              "and (CONVERT(VARCHAR,Defect_datetime,114) BETWEEN '07:00:00' AND '16:50:00')and day(Defect_datetime) = '" & point.Argument & "' and line_c = '" & lu_linea.Text & "'"
                    ElseIf cb_turno.Text = "2" Then
                        sql = "SELECT Line_c, Defect_no, Defect_nm, A.Station, A.Operator_no, ISNULL(B.PRETTYNAME,'Operador Baja') Nombre , Repaired_by,Inspector_no,Comments,Defect_datetime " & _
                              "FROM OTHERS_DEFECT_RECORD  A LEFT JOIN erp_aaids_colabora B ON A.Operator_no = B.CB_CODIGO " & _
                              "where month(Defect_datetime)  = month('" & de1.Text.Trim & "') and year(Defect_datetime) = year('" & de1.Text.Trim & "') " & _
                              "and A.Operator_no not like 'prov%' and A.Operator_no not like 'PROCESO%' " & _
                              "and (CONVERT(VARCHAR,Defect_datetime,114) BETWEEN '17:00:00' AND DATEADD(DD,1,Defect_datetime) + ' 02:50:00') and day(Defect_datetime) between '" & point.Argument & "' and '" & point.Argument & "' + 1 and line_c = '" & lu_linea.Text & "'"
                    Else
                        sql = "SELECT Line_c, Defect_no, Defect_nm, A.Station, A.Operator_no, ISNULL(B.PRETTYNAME,'Operador Baja') Nombre , Repaired_by,Inspector_no,Comments,Defect_datetime " & _
                              "FROM OTHERS_DEFECT_RECORD  A LEFT JOIN erp_aaids_colabora B ON A.Operator_no = B.CB_CODIGO " & _
                              "where month(Defect_datetime)  = month('" & de1.Text.Trim & "') and year(Defect_datetime) = year('" & de1.Text.Trim & "') " & _
                              "and A.Operator_no not like 'prov%' and A.Operator_no not like 'PROCESO%' and day(Defect_datetime) = '" & point.Argument & "' and line_c = '" & lu_linea.Text & "'"
                    End If
                End If
                ds = Consulta_Datos(sql, conexionERP)
                If ds.Tables(0).Rows.Count > 0 Then
                    forma_detalle.gc_datos.DataSource = ds.Tables(0)
                    forma_detalle.lbl_grafica.Text = ChartControl2.Titles.Item(1).Text
                    var_tipo_entrd = "Defectos"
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
                    If cb_turno.Text = "1" Then
                        sql = "SELECT Line_c, Defect_no, Defect_nm, A.Station, A.Operator_no, ISNULL(B.PRETTYNAME,'Operador Baja') Nombre, Repaired_by,Inspector_no,Comments,Defect_datetime " & _
                              "FROM OTHERS_DEFECT_RECORD  A LEFT JOIN erp_aaids_colabora B ON A.Operator_no = B.CB_CODIGO " & _
                              "where month(Defect_datetime)  = month('" & de1.Text.Trim & "') and year(Defect_datetime) = year('" & de1.Text.Trim & "') " & _
                              "and A.Operator_no not like 'prov%' and A.Operator_no not like 'PROCESO%' " & _
                              "and (CONVERT(VARCHAR,Defect_datetime,114) BETWEEN '07:00:00' AND '16:50:00') and ISNULL(B.PRETTYNAME,'Operador Baja') = '" & point.Argument & "' and line_c = '" & lu_linea.Text & "' order by Defect_datetime"
                    ElseIf cb_turno.Text = "2" Then
                        sql = "SELECT Line_c, Defect_no, Defect_nm, A.Station, A.Operator_no, ISNULL(B.PRETTYNAME,'Operador Baja') Nombre, Repaired_by,Inspector_no,Comments,Defect_datetime " & _
                              "FROM OTHERS_DEFECT_RECORD  A LEFT JOIN erp_aaids_colabora B ON A.Operator_no = B.CB_CODIGO " & _
                              "where month(Defect_datetime)  = month('" & de1.Text.Trim & "') and year(Defect_datetime) = year('" & de1.Text.Trim & "') " & _
                              "and A.Operator_no not like 'prov%' and A.Operator_no not like 'PROCESO%' " & _
                              "and (CONVERT(VARCHAR,Defect_datetime,114) BETWEEN '17:00:00' AND DATEADD(DD,1,Defect_datetime) + ' 02:50:00') and ISNULL(B.PRETTYNAME,'Operador Baja')  = '" & point.Argument & "' and line_c = '" & lu_linea.Text & "' order by Defect_datetime"
                    Else
                        sql = "SELECT Line_c, Defect_no, Defect_nm, A.Station, A.Operator_no, ISNULL(B.PRETTYNAME,'Operador Baja') Nombre, Repaired_by,Inspector_no,Comments,Defect_datetime " & _
                              "FROM OTHERS_DEFECT_RECORD  A LEFT JOIN erp_aaids_colabora B ON A.Operator_no = B.CB_CODIGO " & _
                             "where month(Defect_datetime)  = month('" & de1.Text.Trim & "') and year(Defect_datetime) = year('" & de1.Text.Trim & "') " & _
                             "and A.Operator_no not like 'prov%' and A.Operator_no not like 'PROCESO%' and (CONVERT(VARCHAR,Defect_datetime,114) BETWEEN '07:00:00' AND DATEADD(DD,1,Defect_datetime) + ' 02:50:00') and ISNULL(B.PRETTYNAME,'Operador Baja')  = '" & point.Argument & "' and line_c = '" & lu_linea.Text & "' order by Defect_datetime"
                    End If
                End If
                ds = Consulta_Datos(sql, conexionERP)
                If ds.Tables(0).Rows.Count > 0 Then
                    forma_detalle.gc_datos.DataSource = ds.Tables(0)
                    forma_detalle.lbl_grafica.Text = ChartControl3.Titles.Item(1).Text
                    var_tipo_entrd = "Defectos"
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
                    If cb_turno.Text = "1" Then
                        sql = "SELECT Line_c, Defect_no, Defect_nm, A.Station, A.Operator_no, B.Operator_nm , Repaired_by,Inspector_no,Comments,Defect_datetime " & _
                              "FROM OTHERS_DEFECT_RECORD  A LEFT JOIN ERP_AAIDS_OPERATORS B ON A.Operator_no = B.Operator_no AND A.Line_c = B.Line " & _
                              "where month(Defect_datetime)  = month('" & de1.Text.Trim & "') and year(Defect_datetime) = year('" & de1.Text.Trim & "') " & _
                              "and A.Operator_no not like 'prov%' and A.Operator_no not like 'PROCESO%' " & _
                              "and (CONVERT(VARCHAR,Defect_datetime,114) BETWEEN '07:00:00' AND '16:50:00')and day(Defect_datetime) = '" & point.Argument & "' and line_c = '" & lu_linea.Text & "'"
                    ElseIf cb_turno.Text = "2" Then
                        sql = "SELECT Line_c, Defect_no, Defect_nm, A.Station, A.Operator_no, B.Operator_nm , Repaired_by,Inspector_no,Comments,Defect_datetime " & _
                              "FROM OTHERS_DEFECT_RECORD  A LEFT JOIN ERP_AAIDS_OPERATORS B ON A.Operator_no = B.Operator_no AND A.Line_c = B.Line " & _
                              "where month(Defect_datetime)  = month('" & de1.Text.Trim & "') and year(Defect_datetime) = year('" & de1.Text.Trim & "') " & _
                              "and A.Operator_no not like 'prov%' and A.Operator_no not like 'PROCESO%' " & _
                              "and (CONVERT(VARCHAR,Defect_datetime,114) BETWEEN '17:00:00' AND DATEADD(DD,1,Defect_datetime) + ' 02:50:00') and day(Defect_datetime) = '" & point.Argument & "' and line_c = '" & lu_linea.Text & "'"
                    Else
                        sql = "SELECT Line_c, Defect_no, Defect_nm, A.Station, A.Operator_no, B.Operator_nm , Repaired_by,Inspector_no,Comments,Defect_datetime " & _
                              "FROM OTHERS_DEFECT_RECORD  A LEFT JOIN ERP_AAIDS_OPERATORS B ON A.Operator_no = B.Operator_no AND A.Line_c = B.Line " & _
                              "where month(Defect_datetime)  = month('" & de1.Text.Trim & "') and year(Defect_datetime) = year('" & de1.Text.Trim & "') " & _
                              "and A.Operator_no not like 'prov%' and A.Operator_no not like 'PROCESO%' and day(Defect_datetime) = '" & point.Argument & "' and line_c = '" & lu_linea.Text & "'"
                    End If
                End If
                ds = Consulta_Datos(sql, conexionERP)
                If ds.Tables(0).Rows.Count > 0 Then
                    ' gc_consultaOP.DataSource = ds.Tables(0)
                    forma_detalle.gc_datos.DataSource = ds.Tables(0)
                    forma_detalle.lbl_grafica.Text = ChartControl1.Titles(1).ToString
                    var_tipo_entrd = "Defectos"
                    forma_detalle.ShowDialog()

                End If
            End If
        Catch ex As Exception
            Cursor = Cursors.Default
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "CAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub lu_linea_EditValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles lu_linea.EditValueChanged
        Try
            If lu_linea.Text.Trim <> "" Then
                ConsultaDefectosGenerales()
                ConsultaDefectosOperador()
                ConsultaIPD()
                CargarCategoriasDefecto()
                'CargaProdHora()
            End If
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "CAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub ChartControl4_MouseDown(ByVal sender As System.Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles ChartControl4.MouseDown
        Dim hi As ChartHitInfo = ChartControl4.CalcHitInfo(e.X, e.Y)
        Dim point As SeriesPoint = hi.SeriesPoint
        Dim ds As DataSet
        Dim forma_detalle As New frm_tabla_resultados
        Try
            If point IsNot Nothing Then
                If de1.Text <> "" Then
                    If cb_turno.Text = "1" Then
                        sql = "SELECT Line_c, Defect_no, Defect_nm, A.Station, A.Operator_no, ISNULL(B.PRETTYNAME,'Operador Baja') Nombre , Repaired_by,Inspector_no,Comments,Defect_datetime " & _
                              "FROM OTHERS_DEFECT_RECORD  A LEFT JOIN erp_aaids_colabora B ON A.Operator_no = B.CB_CODIGO " & _
                              "where month(Defect_datetime)  = month('" & de1.Text.Trim & "') and year(Defect_datetime) = year('" & de1.Text.Trim & "') " & _
                              "and A.Operator_no not like 'prov%' and A.Operator_no not like 'PROCESO%' " & _
                              "and (CONVERT(VARCHAR,Defect_datetime,114) BETWEEN '07:00:00' AND '16:50:00')and LEFT(Defect_nm,CHARINDEX(':',Defect_nm)-1) = '" & point.Argument & "' and line_c = '" & lu_linea.Text & "'"

                    ElseIf cb_turno.Text = "2" Then
                        sql = "SELECT Line_c, Defect_no, Defect_nm, A.Station, A.Operator_no, ISNULL(B.PRETTYNAME,'Operador Baja') Nombre , Repaired_by,Inspector_no,Comments,Defect_datetime " & _
                              "FROM OTHERS_DEFECT_RECORD  A LEFT JOIN erp_aaids_colabora B ON A.Operator_no = B.CB_CODIGO " & _
                              "where month(Defect_datetime)  = month('" & de1.Text.Trim & "') and year(Defect_datetime) = year('" & de1.Text.Trim & "') " & _
                              "and A.Operator_no not like 'prov%' and A.Operator_no not like 'PROCESO%' " & _
                              "and (CONVERT(VARCHAR,Defect_datetime,114) BETWEEN '17:00:00' AND DATEADD(DD,1,Defect_datetime) + ' 02:50:00') and LEFT(Defect_nm,CHARINDEX(':',Defect_nm)-1) = '" & point.Argument & "' and line_c = '" & lu_linea.Text & "'"
                    Else
                        sql = "SELECT Line_c, Defect_no, Defect_nm, A.Station, A.Operator_no, ISNULL(B.PRETTYNAME,'Operador Baja') Nombre , Repaired_by,Inspector_no,Comments,Defect_datetime " & _
                              "FROM OTHERS_DEFECT_RECORD  A LEFT JOIN erp_aaids_colabora B ON A.Operator_no = B.CB_CODIGO " & _
                              "where month(Defect_datetime)  = month('" & de1.Text.Trim & "') and year(Defect_datetime) = year('" & de1.Text.Trim & "') " & _
                              "and A.Operator_no not like 'prov%' and A.Operator_no not like 'PROCESO%' and LEFT(Defect_nm,CHARINDEX(':',Defect_nm)-1) = '" & point.Argument & "' and line_c = '" & lu_linea.Text & "'"
                    End If
                End If
                ds = Consulta_Datos(sql, conexionERP)
                If ds.Tables(0).Rows.Count > 0 Then
                    forma_detalle.gc_datos.DataSource = ds.Tables(0)
                    forma_detalle.lbl_grafica.Text = ChartControl4.Titles(1).ToString
                    var_tipo_entrd = "Defectos"
                    forma_detalle.ShowDialog()
                End If
            End If
        Catch ex As Exception
            Cursor = Cursors.Default
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "CAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

End Class
