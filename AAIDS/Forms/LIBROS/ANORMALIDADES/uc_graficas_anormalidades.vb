Imports DevExpress.XtraCharts

Public Class uc_graficas_anormalidades

    Public Sub ConsultaTurno()
        Try

        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Public Sub Top10Lineas()
        Try
            Dim ds As DataSet
            Dim dat As String
            sql = "SP_OTHERS_ABNORMALITIES_TOP10 '" & CB_turno.Text.Trim & "', '" & de1.Text.Trim & "'"
            dat = "Linea"
            ds = Consulta_Datos(sql, conexionERP)
            If ds.Tables(0).Rows.Count > 0 Then
                ChartControl3.Series(0).DataSource = Nothing
                ChartControl3.DataSource = Nothing
                ChartControl3.Series(0).ArgumentDataMember = ""
                ChartControl3.DataSource = ds.Tables(0)
                ChartControl3.Series(0).ArgumentDataMember = dat
                ChartControl3.Series(0).ValueDataMembers.AddRange(New String() {"Total"})
            End If

        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Public Sub consultaLineas()
        Try
            sql = "SELECT DISTINCT Rtrim(A.Linea) Linea, RTRIM(B.Name) Nombre from OTHERS_ABNORMALITIES_RECORD A " & _
                  "LEFT JOIN ERP_CTRL_XREF_AAIDS B ON A.Linea = B.Line_gacs where b.Name is not null"
            lu_lineas.Properties.DataSource = Consulta_Datos(sql, conexionERP).Tables(0)
            lu_lineas.Properties.DisplayMember = "Linea"
            lu_lineas.Properties.ValueMember = "Linea"
            lu_lineas.Properties.BestFitMode = DevExpress.XtraEditors.Controls.BestFitMode.BestFitResizePopup
            lu_lineas.Properties.BestFitWidth = 1
            lu_lineas.EditValue = 0
            'lu_lineas.Properties.Items.Clear()
            'Carga_ComboDX(lu_lineas, sql, conexionERP)
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Public Sub consultaAnormalidadesLinea()
        Try
            Dim ds As DataSet
            Dim dat As String
            sql = "[SP_OTHERS_ABNORMALITIES_GRAPHICS] 'Linea', '" & CB_turno.Text.Trim & "', '" & de1.Text.Trim & "', '" & lu_lineas.Text.Trim & "'"
            dat = "Dias"

            ds = Consulta_Datos(sql, conexionERP)
            If ds.Tables(0).Rows.Count > 0 Then
                'ChartControl1.Series(0).DataSource = Nothing
                ChartControl1.DataSource = Nothing
                ChartControl1.Series(0).ArgumentDataMember = ""
                ChartControl1.Series(1).ArgumentDataMember = ""
                ChartControl1.Series(2).ArgumentDataMember = ""
                ChartControl1.Series(3).ArgumentDataMember = ""
                ChartControl1.Series(4).ArgumentDataMember = ""
                ChartControl1.Series(5).ArgumentDataMember = ""
                ChartControl1.DataSource = ds.Tables(0)

                ChartControl1.Series(0).ArgumentDataMember = dat
                ChartControl1.Series(0).ValueDataMembers.AddRange(New String() {"AbnOpnA"})

                ChartControl1.Series(1).ArgumentDataMember = dat
                ChartControl1.Series(1).ValueDataMembers.AddRange(New String() {"AbnClsA"})

                ChartControl1.Series(2).ArgumentDataMember = dat
                ChartControl1.Series(2).ValueDataMembers.AddRange(New String() {"AbnOpnB"})

                ChartControl1.Series(3).ArgumentDataMember = dat
                ChartControl1.Series(3).ValueDataMembers.AddRange(New String() {"AbnClcB"})

                ChartControl1.Series(4).ArgumentDataMember = dat
                ChartControl1.Series(4).ValueDataMembers.AddRange(New String() {"AbnOpnC"})

                ChartControl1.Series(5).ArgumentDataMember = dat
                ChartControl1.Series(5).ValueDataMembers.AddRange(New String() {"AbnClsC"})
            End If
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub


    Public Sub consultaAnormalidadesMes()
        Try
            Dim ds As DataSet
            Dim dat As String
            sql = "[SP_OTHERS_ABNORMALITIES_GRAPHICS] 'Mes', '" & CB_turno.Text.Trim & "', '" & de1.Text.Trim & "', ''"
            dat = "Dias"

            ds = Consulta_Datos(sql, conexionERP)
            If ds.Tables(0).Rows.Count > 0 Then
                ChartControl2.Series(0).DataSource = Nothing
                ChartControl2.DataSource = Nothing
                ChartControl2.Series(0).ArgumentDataMember = ""
                ChartControl2.Series(1).ArgumentDataMember = ""
                ChartControl2.Series(2).ArgumentDataMember = ""
                ChartControl2.Series(3).ArgumentDataMember = ""
                ChartControl2.Series(4).ArgumentDataMember = ""
                ChartControl2.Series(5).ArgumentDataMember = ""
                ChartControl2.DataSource = ds.Tables(0)

                ChartControl2.Series(0).ArgumentDataMember = dat
                ChartControl2.Series(0).ValueDataMembers.AddRange(New String() {"AbnOpnA"})

                ChartControl2.Series(1).ArgumentDataMember = dat
                ChartControl2.Series(1).ValueDataMembers.AddRange(New String() {"AbnClsA"})

                ChartControl2.Series(2).ArgumentDataMember = dat
                ChartControl2.Series(2).ValueDataMembers.AddRange(New String() {"AbnOpnB"})

                ChartControl2.Series(3).ArgumentDataMember = dat
                ChartControl2.Series(3).ValueDataMembers.AddRange(New String() {"AbnClsB"})

                ChartControl2.Series(4).ArgumentDataMember = dat
                ChartControl2.Series(4).ValueDataMembers.AddRange(New String() {"AbnOpnC"})

                ChartControl2.Series(5).ArgumentDataMember = dat
                ChartControl2.Series(5).ValueDataMembers.AddRange(New String() {"AbnClsC"})
            End If
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Public Sub consultaRango()
        Dim ds As DataSet
        Dim dat As String
        Try
            sql = "SELECT Clasificacion Rango," & _
                  "SUM(CASE WHEN Clasificacion = 'A' THEN 1 ELSE 0 END) as RangoA, " & _
                  "SUM(CASE WHEN Clasificacion = 'B' THEN 1 ELSE 0 END) as RangoB, " & _
                  "SUM(CASE WHEN Clasificacion = 'C' THEN 1 ELSE 0 END) as RangoC " & _
                  "FROM OTHERS_ABNORMALITIES_RECORD WHERE Turno = '" & CB_turno.Text & "' and MONTH(Fecha_hallazgo) = MONTH('" & de1.Text.Trim & "') AND YEAR(Fecha_hallazgo) = YEAR('" & de1.Text.Trim & "') GROUP BY Clasificacion"
            dat = "Rango"
            ds = Consulta_Datos(sql, conexionERP)
            If ds.Tables(0).Rows.Count > 0 Then
                ChartControl4.Series(0).DataSource = Nothing
                ChartControl4.DataSource = Nothing
                ChartControl4.Series(0).ArgumentDataMember = ""
                ChartControl2.Series(0).ArgumentDataMember = ""
                ChartControl2.Series(1).ArgumentDataMember = ""
                ChartControl2.Series(2).ArgumentDataMember = ""
                ChartControl4.DataSource = ds.Tables(0)
                ChartControl4.Series(0).ArgumentDataMember = dat
                ChartControl4.Series(0).ValueDataMembers.AddRange(New String() {"RangoA"})
                ChartControl4.Series(1).ArgumentDataMember = dat
                ChartControl4.Series(1).ValueDataMembers.AddRange(New String() {"RangoB"})
                ChartControl4.Series(2).ArgumentDataMember = dat
                ChartControl4.Series(2).ValueDataMembers.AddRange(New String() {"RangoC"})
            End If

        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub



    Private Sub de1_EditValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles de1.EditValueChanged
        Try
            If de1.Text <> "" Then
                CB_turno.Enabled = True
            End If
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub CB_turno_EditValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CB_turno.EditValueChanged
        Try
            If CB_turno.Text <> "" Then
                consultaRango()
                consultaAnormalidadesMes()
                consultaLineas()
                Top10Lineas()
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
                    If CB_turno.Text = "1" Then
                        sql = "SELECT Area, Linea, Mes, Num, Turno, Clasificacion, Fecha_hallazgo, Problema, Estacion, Dpto, Contramedida, Fecha_promesa, Confirmacion, NoControl FROM OTHERS_ABNORMALITIES_RECORD " & _
                              "where month(Fecha_hallazgo)  = month('" & de1.Text.Trim & "') and year(Fecha_hallazgo) = year('" & de1.Text.Trim & "') " & _
                              "and day(Fecha_hallazgo) = '" & point.Argument & "' and Turno = '" & CB_turno.Text & "'"
                    ElseIf CB_turno.Text = "2" Then
                        sql = "SELECT Area, Linea, Mes, Num, Turno, Clasificacion, Fecha_hallazgo, Problema, Estacion, Dpto, Contramedida, Fecha_promesa, Confirmacion, NoControl FROM OTHERS_ABNORMALITIES_RECORD " & _
                              "where month(Fecha_hallazgo)  = month('" & de1.Text.Trim & "') and year(Fecha_hallazgo) = year('" & de1.Text.Trim & "') " & _
                              "and day(Fecha_hallazgo) = '" & point.Argument & "' and Turno = '" & CB_turno.Text & "'"
                    Else
                        sql = "SELECT Area, Linea, Mes, Num, Turno, Clasificacion, Fecha_hallazgo, Problema, Estacion, Dpto, Contramedida, Fecha_promesa, Confirmacion, NoControl FROM OTHERS_ABNORMALITIES_RECORD " & _
                              "where month(Fecha_hallazgo)  = month('" & de1.Text.Trim & "') and year(Fecha_hallazgo) = year('" & de1.Text.Trim & "') " & _
                              "and day(Fecha_hallazgo) = '" & point.Argument & "'"
                    End If
                End If
                ds = Consulta_Datos(sql, conexionERP)
                If ds.Tables(0).Rows.Count > 0 Then
                    forma_detalle.gc_datos.DataSource = ds.Tables(0)
                    forma_detalle.lbl_grafica.Text = ChartControl2.Titles(1).ToString
                    var_tipo_entrd = "Abnormal"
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
                    If CB_turno.Text = "1" Then
                        sql = "SELECT Area, Linea, Mes, Num, Turno, Clasificacion, Fecha_hallazgo, Problema, Estacion, Dpto, Contramedida, Fecha_promesa, Confirmacion, NoControl FROM OTHERS_ABNORMALITIES_RECORD A " & _
                              "LEFT JOIN ERP_CTRL_XREF_AAIDS B ON A.Linea = B.Line_gacs " & _
                              "where month(Fecha_hallazgo)= month('" & de1.Text.Trim & "') and year(Fecha_hallazgo) = year('" & de1.Text.Trim & "') " & _
                              "and B.Name = '" & point.Argument & "' and Turno = '" & CB_turno.Text & "'"
                    ElseIf CB_turno.Text = "2" Then
                        sql = "SELECT Area, Linea, Mes, Num, Turno, Clasificacion, Fecha_hallazgo, Problema, Estacion, Dpto, Contramedida, Fecha_promesa, Confirmacion, NoControl FROM OTHERS_ABNORMALITIES_RECORD A " & _
                              "LEFT JOIN ERP_CTRL_XREF_AAIDS B ON A.Linea = B.Line_gacs " & _
                              "where month(Fecha_hallazgo)  = month('" & de1.Text.Trim & "') and year(Fecha_hallazgo) = year('" & de1.Text.Trim & "') " & _
                              "and B.Name = '" & point.Argument & "' and Turno = '" & CB_turno.Text & "'"
                    Else
                        sql = "SELECT Area, Linea, Mes, Num, Turno, Clasificacion, Fecha_hallazgo, Problema, Estacion, Dpto, Contramedida, Fecha_promesa, Confirmacion, NoControl FROM OTHERS_ABNORMALITIES_RECORD A " & _
                              "LEFT JOIN ERP_CTRL_XREF_AAIDS B ON A.Linea = B.Line_gacs " & _
                              "where month(Fecha_hallazgo)  = month('" & de1.Text.Trim & "') and year(Fecha_hallazgo) = year('" & de1.Text.Trim & "') " & _
                              "and B.Name = '" & point.Argument & "'"
                    End If
                End If
                ds = Consulta_Datos(sql, conexionERP)
                If ds.Tables(0).Rows.Count > 0 Then
                    forma_detalle.gc_datos.DataSource = ds.Tables(0)
                    forma_detalle.lbl_grafica.Text = ChartControl3.Titles(1).ToString
                    var_tipo_entrd = "Abnormal"
                    forma_detalle.ShowDialog()
                End If
            End If
        Catch ex As Exception
            Cursor = Cursors.Default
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
                    If CB_turno.Text = "1" Then
                        sql = "SELECT Area, Linea, Mes, Num, Turno, Clasificacion, Fecha_hallazgo, Problema, Estacion, Dpto, Contramedida, Fecha_promesa, Confirmacion, NoControl FROM OTHERS_ABNORMALITIES_RECORD " & _
                              "where month(Fecha_hallazgo)  = month('" & de1.Text.Trim & "') and year(Fecha_hallazgo) = year('" & de1.Text.Trim & "') " & _
                              "and Clasificacion = '" & point.Argument & "' and Turno = '" & CB_turno.Text & "'"
                    ElseIf CB_turno.Text = "2" Then
                        sql = "SELECT Area, Linea, Mes, Num, Turno, Clasificacion, Fecha_hallazgo, Problema, Estacion, Dpto, Contramedida, Fecha_promesa, Confirmacion, NoControl FROM OTHERS_ABNORMALITIES_RECORD " & _
                              "where month(Fecha_hallazgo)  = month('" & de1.Text.Trim & "') and year(Fecha_hallazgo) = year('" & de1.Text.Trim & "') " & _
                              "and Clasificacion = '" & point.Argument & "' and Turno = '" & CB_turno.Text & "'"
                    Else
                        sql = "SELECT Area, Linea, Mes, Num, Turno, Clasificacion, Fecha_hallazgo, Problema, Estacion, Dpto, Contramedida, Fecha_promesa, Confirmacion, NoControl FROM OTHERS_ABNORMALITIES_RECORD " & _
                              "where month(Fecha_hallazgo)  = month('" & de1.Text.Trim & "') and year(Fecha_hallazgo) = year('" & de1.Text.Trim & "') " & _
                              "and Clasificacion = '" & point.Argument & "'"
                    End If
                End If
                ds = Consulta_Datos(sql, conexionERP)
                If ds.Tables(0).Rows.Count > 0 Then
                    forma_detalle.gc_datos.DataSource = ds.Tables(0)
                    forma_detalle.lbl_grafica.Text = ChartControl4.Titles(1).ToString
                    var_tipo_entrd = "Abnormal"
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
                    If CB_turno.Text = "1" Then
                        sql = "SELECT Area, Linea, Mes, Num, Turno, Clasificacion, Fecha_hallazgo, Problema, Estacion, Dpto, Contramedida, Fecha_promesa, Confirmacion, NoControl FROM OTHERS_ABNORMALITIES_RECORD " & _
                              "where month(Fecha_hallazgo)  = month('" & de1.Text.Trim & "') and year(Fecha_hallazgo) = year('" & de1.Text.Trim & "') " & _
                              "and day(Fecha_hallazgo) = '" & point.Argument & "' and Turno = '" & CB_turno.Text & "' and Linea = '" & lu_lineas.Text & "'"
                    ElseIf CB_turno.Text = "2" Then
                        sql = "SELECT Area, Linea, Mes, Num, Turno, Clasificacion, Fecha_hallazgo, Problema, Estacion, Dpto, Contramedida, Fecha_promesa, Confirmacion, NoControl FROM OTHERS_ABNORMALITIES_RECORD " & _
                              "where month(Fecha_hallazgo)  = month('" & de1.Text.Trim & "') and year(Fecha_hallazgo) = year('" & de1.Text.Trim & "') " & _
                              "and day(Fecha_hallazgo) = '" & point.Argument & "' and Turno = '" & CB_turno.Text & " and Linea = '" & lu_lineas.Text & "''"
                    Else
                        sql = "SELECT Area, Linea, Mes, Num, Turno, Clasificacion, Fecha_hallazgo, Problema, Estacion, Dpto, Contramedida, Fecha_promesa, Confirmacion, NoControl FROM OTHERS_ABNORMALITIES_RECORD " & _
                              "where month(Fecha_hallazgo)  = month('" & de1.Text.Trim & "') and year(Fecha_hallazgo) = year('" & de1.Text.Trim & "') " & _
                              "and day(Fecha_hallazgo) = '" & point.Argument & "' and Linea = '" & lu_lineas.Text & "'"
                    End If
                End If
                ds = Consulta_Datos(sql, conexionERP)
                If ds.Tables(0).Rows.Count > 0 Then
                    forma_detalle.gc_datos.DataSource = ds.Tables(0)
                    forma_detalle.lbl_grafica.Text = ChartControl1.Titles(1).ToString
                    var_tipo_entrd = "Abnormal"
                    forma_detalle.ShowDialog()
                End If
            End If
        Catch ex As Exception
            Cursor = Cursors.Default
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "CAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub lu_lineas_EditValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles lu_lineas.EditValueChanged
        Try
            If lu_lineas.Text <> "" Then
                consultaAnormalidadesLinea()
            End If
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub
End Class
