Public Class aaids_monitor_set_target_by_hour 
    Dim conexion, sql As String

    Private Sub aaids_monitor_set_target_by_hour_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Try
            TB_linea.Text = _var_monitor_line
            ConsultaMetasPorHora()
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub SumaMetaInicial()
        Dim total As Int64 
        Try
            For i = 0 To gv1.RowCount - 1
                total += gv1.GetRowCellValue(i, "Meta")
            Next
            lbl_Suma.Text = total
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub calcularMetaDiaria1()
        Dim total As Int64
        Dim TotalMinFatiga As Int64
        Try
            Dim i As Int16
            For i = 0 To gv1.RowCount - 1
                total += gv1.GetRowCellValue(i, "Meta")
                TotalMinFatiga += 60 - gv1.GetRowCellValue(i, "-Minutos")
            Next
            'i = i + 1
            'total += gv1.GetRowCellValue(i, "Meta")
            'TotalMinFatiga += 90 - gv1.GetRowCellValue(i, "-Minutos")

            '  te_Meta.Text = total
            lbl_totalmins.Text = TotalMinFatiga
            lbl_seg.Text = TotalMinFatiga * 60
            lbl_fatiga.Text = Math.Round(TotalMinFatiga * 0.0495, 0)
            lbl_totalfatiga.Text = Math.Round(TotalMinFatiga * 0.0495 * 60, 0)
            lbl_tcFatiga.Text = Convert.ToDouble(lbl_seg.Text) - Convert.ToDouble(lbl_totalfatiga.Text)

            lbl_tc.Text = Math.Round(Convert.ToDouble(lbl_tcFatiga.Text) / Convert.ToDouble(te_Meta.Text), 2)
            lbl_subTC.Text = Math.Round(Convert.ToDouble(lbl_seg.Text) / Convert.ToDouble(te_Meta.Text), 2)

        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub calcularMetaDiariaT1(ByVal Meta As Int32, ByRef PzasXMin As Double)

        Dim TotalMinFatiga As Int64
        Try
            Dim i As Int16
            For i = 0 To gv1.RowCount - 1
                TotalMinFatiga += 60 - gv1.GetRowCellValue(i, "-Minutos")
            Next
            ' i = i + 1
            '  TotalMinFatiga += 90 - gv1.GetRowCellValue(i, "-Minutos")

            PzasXMin = Meta / TotalMinFatiga
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub calcularMetaDiariaT2(ByVal Meta As Int32, ByRef PzasXMin As Double)

        Dim TotalMinFatiga As Int64
        Try
            Dim i As Int16
            For i = 0 To gv1.RowCount - 1
                TotalMinFatiga += 60 - gv1.GetRowCellValue(i, "-Minutos")
            Next


            PzasXMin = Meta / TotalMinFatiga
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub


    Private Sub calcularMetaDiaria2()
        Dim total As Int64
        Dim TotalMinFatiga As Int64
        Try
            Dim i As Int16
            For i = 0 To gv1.RowCount - 1
                total += gv1.GetRowCellValue(i, "Meta")
                TotalMinFatiga += 60 - gv1.GetRowCellValue(i, "-Minutos")
            Next


            '  te_Meta.Text = total
            lbl_totalmins.Text = TotalMinFatiga
            lbl_seg.Text = TotalMinFatiga * 60
            lbl_fatiga.Text = Math.Round(TotalMinFatiga * 0.0495, 0)
            lbl_totalfatiga.Text = Math.Round(TotalMinFatiga * 0.0495 * 60, 0)
            lbl_tcFatiga.Text = Convert.ToDouble(lbl_seg.Text) - Convert.ToDouble(lbl_totalfatiga.Text)

            lbl_tc.Text = Math.Round(Convert.ToDouble(lbl_tcFatiga.Text) / Convert.ToDouble(te_Meta.Text), 2)
            lbl_subTC.Text = Math.Round(Convert.ToDouble(lbl_seg.Text) / Convert.ToDouble(te_Meta.Text), 2)

        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub ConsultaMetasPorHora()
        Try
            'If CB_turno.Text = "1" Then
            '    sql = "Select Shift as Turno, line_c as Linea,Start_hour H_inicio, End_hour H_fin,Minutes as '-Minutos', isnull(target,0) as Meta " & _
            '               "from   ERP_AAIDS_PRODUCTION_HOURS_TARGET where line_c = '" & _var_monitor_line & "' and shift = '" & CB_turno.Text & "' order by shift,Start_hour"

            'Else


            'End If
            sql = "Select A.Shift as Turno, line_c as Linea,A.Start_hour H_inicio, A.End_hour H_fin,Minutes as '-Minutos', isnull(target,0) as Meta  " & _
                        "from   ERP_AAIDS_PRODUCTION_HOURS_TARGET A LEFT JOIN ERP_AAIDS_PRODUCTION_HOURS B ON A.START_HOUR = B.START_HOUR where line_c = '" & _var_monitor_line & "' and A.shift = '" & CB_turno.Text & "' order by A.shift,B.Order_hour "

            Dim ds As DataSet
            ds = Consulta_Datos(sql, conexionERP)

            gc1.DataSource = ds.Tables(0)
            gv1.BestFitColumns()

            SumaMetaInicial()
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub CB_turno_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CB_turno.SelectedIndexChanged
        Try
            ConsultaMetasPorHora()
            Btn_guardar.Enabled = False
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub Btn_guardar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Btn_guardar.Click
        Dim minutos, NvaMeta As Int32
        Dim h_inicio, h_final As String
        Try
            If DevExpress.XtraEditors.XtraMessageBox.Show("Desea actualizar las metas de la linea " & TB_linea.Text, "AAIDS", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = Windows.Forms.DialogResult.Yes Then
                For i = 0 To gv1.RowCount - 1
                    h_inicio = gv1.GetRowCellValue(i, "H_inicio").ToString.Trim
                    h_final = gv1.GetRowCellValue(i, "H_fin").ToString.Trim
                    minutos = gv1.GetRowCellValue(i, "-Minutos").ToString.Trim
                    NvaMeta = gv1.GetRowCellValue(i, "Meta").ToString.Trim
                    sql = "update ERP_AAIDS_PRODUCTION_HOURS_TARGET set minutes = " & minutos & ",Target = " & NvaMeta & " " & _
                        "where line_c = '" & TB_linea.Text & "' and shift = '" & CB_turno.Text.Trim & "' and start_hour = '" & h_inicio & "' and end_hour = '" & h_final & "'"
                    Executa_Query(sql, conexionERP)
                Next i
                DevExpress.XtraEditors.XtraMessageBox.Show("Actualizacion exitosa", "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Btn_guardar.Enabled = False
                SumaMetaInicial()

            End If
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub gv1_CellValueChanged(ByVal sender As System.Object, ByVal e As DevExpress.XtraGrid.Views.Base.CellValueChangedEventArgs) Handles gv1.CellValueChanged

    End Sub

    Private Sub btn_Calcular_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_Calcular.Click
        Dim QtyMinut As Double
        Try
            If gv1.RowCount > 0 Then
                If IsNumeric(te_Meta.Text) Then
                    Dim minutos, Meta As Int32
                    Dim MinsHora As Double
                    If CB_turno.Text = "1" Then
                        ' calcularMetaDiaria1()
                        calcularMetaDiariaT1(te_Meta.Text, QtyMinut)
                        Dim i As Int16
                        For i = 0 To gv1.RowCount - 1
                            minutos = gv1.GetRowCellValue(i, "-Minutos").ToString.Trim
                            MinsHora = Math.Round((60 - minutos), 0) ' MinsHora = Math.Round((90 - minutos) * 0.99, 0) '
                            Meta = Math.Round((MinsHora * QtyMinut), 0) '  Meta = Math.Round(((MinsHora * 60) / Convert.ToDouble(lbl_tc.Text)), 0) '  
                            gv1.SetRowCellValue(i, "Meta", Meta)
                        Next
                        ' i = i + 1
                        ''minutos = gv1.GetRowCellValue(i, "-Minutos").ToString.Trim
                        ''MinsHora = Math.Round((90 - minutos) * 0.99, 0)  '     MinsHora = Math.Round((90 - minutos) * 0.99, 0) ' 
                        ''Meta = Math.Round((MinsHora * QtyMinut), 0) '           Meta = Math.Round(((MinsHora * 60) / Convert.ToDouble(lbl_tc.Text)), 0) '

                        ''gv1.SetRowCellValue(i, "Meta", Meta)
                    Else
                        calcularMetaDiariaT2(te_Meta.Text, QtyMinut) '   calcularMetaDiaria2()
                        For i = 0 To gv1.RowCount - 1
                            minutos = gv1.GetRowCellValue(i, "-Minutos").ToString.Trim
                            MinsHora = Math.Round((60 - minutos), 0) ' MinsHora = Math.Round((60 - minutos) * 0.99, 0)
                            Meta = Math.Round((MinsHora * QtyMinut), 0) '   Meta = Math.Round(((MinsHora * 60) / Convert.ToDouble(lbl_tc.Text)), 0)
                            gv1.SetRowCellValue(i, "Meta", Meta)
                        Next i
                    End If



                    Btn_guardar.Enabled = True
                    SumaMetaInicial()

                    Dim DiferenciaMetas As Int16
                    Dim lastrn As Int16 = gv1.RowCount - 1
                    Dim UltimaMeta As Int64 = gv1.GetRowCellValue(lastrn, "Meta")
                    DiferenciaMetas = Convert.ToInt64(te_Meta.Text) - Convert.ToInt64(lbl_Suma.Text)
                    gv1.SetRowCellValue(lastrn, "Meta", UltimaMeta + DiferenciaMetas)
                    SumaMetaInicial()

                End If
            End If
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub
End Class