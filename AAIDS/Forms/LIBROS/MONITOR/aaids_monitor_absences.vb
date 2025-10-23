Public Class aaids_monitor_absences
    Dim sql As String
    Dim Linea
 

    Private Sub aaids_monitor_absences_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Try
            Linea = Configuration.ConfigurationManager.AppSettings("aaids_monitor_line")
            DateEdit1.DateTime = New DateTime(Now.Year, Now.Month, 1)
            DateEdit2.DateTime = Today
            lbl_linea.Text = _var_monitor_line & " - " & _var_monitor_line_nm
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub Btn_consultar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Btn_consultar.Click

        Dim dt As New DataTable
        Dim ds, dsO As New DataSet
        Dim FechaIni As DateTime
        Dim ValorCol As String
        Try

            GC_Attend.DataSource = Nothing
            GV_Attend.Columns.Clear()
            FechaIni = DateEdit1.DateTime
            dt.Columns.Add("No", Type.GetType("System.Int16"))
            dt.Columns.Add("NoReloj", Type.GetType("System.Int64"))
            dt.Columns.Add("Nombre", Type.GetType("System.String"))

            Dim Dias As Int32 = 1
            While FechaIni < DateEdit2.DateTime
                dt.Columns.Add(Format(FechaIni.Month, "00") & "/" & Format(FechaIni.Day, "00"), Type.GetType("System.String"))
                Dias += 1
                FechaIni = FechaIni.AddDays(1)
            End While




            sql = "SELECT distinct Operator_no,Operator_nm FROM ERP_AAIDS_OPERATORS WHERE LINe = '" & _var_monitor_line & "' AND SHIFT = '" & CB_turno.Text & "'"
            dsO = Consulta_Datos(sql, conexionERP)

            sql = "SP_AAIDS_MONITOR_REPORTE_ASISTENCIAS '" & _var_monitor_line & "','" & CB_turno.Text & "','" & DateEdit1.Text & "','" & DateEdit2.Text & "'"
            ds = Consulta_Datos(sql, conexionERP)


            For I = 0 To dsO.Tables(0).Rows.Count - 1
                Dim workRow As DataRow = dt.NewRow()
                workRow(0) = I + 1
                workRow(1) = dsO.Tables(0).Rows(I)("Operator_no")

                workRow(2) = dsO.Tables(0).Rows(I)("Operator_nm")

                dt.Rows.Add(workRow)
            Next
             
            GC_Attend.DataSource = dt
            For rgdv = 0 To GV_Attend.RowCount - 1
                For Col = 3 To GV_Attend.Columns.Count - 1
                    ValorCol = ""
                    For Ren = 0 To ds.Tables(0).Rows.Count - 1
                        If ds.Tables(0).Rows(Ren)("Operator_no") = GV_Attend.GetRowCellValue(rgdv, "NoReloj") Then 'Es el operador
                            If ds.Tables(0).Rows(Ren)("DATE") = DateEdit1.DateTime.AddDays(Col - 3) Then

                                If DateEdit1.DateTime.AddDays(Col - 3).DayOfWeek = DayOfWeek.Saturday Or DateEdit1.DateTime.AddDays(Col - 3).DayOfWeek = DayOfWeek.Sunday Then
                                    ValorCol = "NL"
                                Else
                                    ValorCol = ds.Tables(0).Rows(Ren)("Asistio")
                                End If
                            End If
                        End If
                    Next
                    GV_Attend.SetRowCellValue(rgdv, GV_Attend.Columns(Col), ValorCol)
                Next
            Next


            GV_Attend.BestFitColumns()
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub GridView1_RowCellStyle(ByVal sender As System.Object, ByVal e As DevExpress.XtraGrid.Views.Grid.RowCellStyleEventArgs) Handles GV_Attend.RowCellStyle
        Try
            If e.RowHandle < 0 Then
                Exit Sub
            End If
            If e.Column.ColumnHandle > 2 Then

                If GV_Attend.GetRowCellValue(e.RowHandle, GV_Attend.Columns(e.Column.ColumnHandle)).ToString.Trim = "NL" Then
                    e.Appearance.BackColor = Color.Silver
                    e.Appearance.ForeColor = Color.Silver
                Else
                    If GV_Attend.GetRowCellValue(e.RowHandle, GV_Attend.Columns(e.Column.ColumnHandle)).ToString.Trim <> "OK" Then
                        e.Appearance.BackColor = Color.Gold

                    End If
                End If
            End If
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub SimpleButton1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles SimpleButton1.Click
        Dim XLSnm As String
        Try
            If GV_Attend.RowCount > 0 Then
                XLSnm = My.Computer.FileSystem.SpecialDirectories.Desktop & "\Rpt_AAIDS_Asistencias.xls"
                GC_Attend.ExportToXls(XLSnm)

                Process.Start(XLSnm)
            End If
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)

        End Try

    End Sub
End Class