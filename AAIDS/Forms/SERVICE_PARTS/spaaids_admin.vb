Imports Microsoft.Office.Interop
Imports Microsoft.Office.Interop.Excel
Imports System.IO

Public Class spaaids_admin

    Private Sub CargaPlanActual()
        Dim ds As DataSet
        Try
            sql = "select * from erp_ctrl_plan_SP"
            ds = Consulta_Datos(sql, conexionPlanta)
            gc_plan.DataSource = ds.Tables(0)
            gv_plan.BestFitColumns()
        Catch ex As Exception
            Throw New Exception(ex.Message)
        End Try
    End Sub
    Private Sub ConsultaWOCargadas()
        Dim ds As DataSet
        Try
            sql = "select * from ERP_AAIDS_SP_SHORTPARTNO where FechaPlan > Getdate()-180 ORDER BY WO "
            ds = Consulta_Datos(sql, conexionPlanta)
            gcWO.DataSource = ds.Tables(0)
            gvWO.BestFitColumns()
        Catch ex As Exception
            Throw New Exception(ex.Message)
        End Try
    End Sub

    Private Sub ExportarAExcelToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ExportarAExcelToolStripMenuItem.Click
        Dim NombreXLS As String
        Try
            If gv_plan.RowCount > 0 Then
                NombreXLS = My.Computer.FileSystem.SpecialDirectories.Desktop & "\PlanActual.xls"
                gc_plan.ExportToXls(NombreXLS)
                Process.Start(NombreXLS)
            End If
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "SPAAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub spaaids_admin_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Try
            CargaPlanActual()
            de_woFEcha.DateTime = Today
            ConsultaWOCargadas()
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "SPAAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub


    Public Sub Importar()
        Dim dialog As New OpenFileDialog
        Dim Ds As New DataSet
        Dim dt As New System.Data.DataTable

        Dim CurrentCI = System.Threading.Thread.CurrentThread.CurrentCulture
        Try

      
            System.Threading.Thread.CurrentThread.CurrentCulture = New System.Globalization.CultureInfo("en-US")


            Dim _excel As New Application

            Dim ObjExcel As Excel.Application
            Dim ObjW As Excel.Workbook
            Dim ruta, nomHoja As String

            dt.Columns.Add("NPARTE", Type.GetType("System.String"))
            dt.Columns.Add("DL", Type.GetType("System.String"))
            dt.Columns.Add("FLUJO", Type.GetType("System.String"))
            dt.Columns.Add("PIEZAS", Type.GetType("System.String"))
            dt.Columns.Add("F_EMP", Type.GetType("System.String"))
            dt.Columns.Add("F_RUT", Type.GetType("System.String"))
            dt.Columns.Add("F_ENC", Type.GetType("System.String"))
            dt.Columns.Add("F_CLP", Type.GetType("System.String"))
            dt.Columns.Add("F_PE", Type.GetType("System.String"))

            dialog.Filter = "Excel files (*.xlsx)|*.xlsx|Excel 97-03 (*.xls)|*.xls"
            If dialog.ShowDialog() = System.Windows.Forms.DialogResult.OK Then
                ruta = dialog.FileName
                ObjExcel = New Excel.Application
                ObjW = ObjExcel.Workbooks.Open(ruta)
                nomHoja = ObjW.Sheets(1).Name
                ObjW.Close()
                ObjExcel.Quit()
                BE_PDF.Text = ruta
                Dim fi As New FileInfo(dialog.FileName)
                Dim wBook As Workbook = _excel.Workbooks.Open(fi.DirectoryName & "\" & fi.Name)
                Dim sheet As Worksheet = DirectCast(wBook.Worksheets(nomHoja), Worksheet)


                Dim I = 2
                While sheet.Range("A" & I).Value <> ""
                    Dim workRow As DataRow = dt.NewRow()
                    workRow(0) = sheet.Range("A" & I).Value
                    workRow(1) = ""
                    workRow(2) = sheet.Range("B" & I).Value
                    workRow(3) = sheet.Range("C" & I).Value
                    workRow(4) = sheet.Range("D" & I).Value.ToString.Trim
                    workRow(5) = sheet.Range("E" & I).Value
                    workRow(6) = sheet.Range("F" & I).Value
                    workRow(7) = sheet.Range("G" & I).Value.ToString.Trim
                    workRow(7) = sheet.Range("H" & I).Value
                    dt.Rows.Add(workRow)
                    I += 1


                End While


                System.Threading.Thread.CurrentThread.CurrentCulture = CurrentCI

                If Not _excel Is Nothing Then
                    _excel.Quit()
                    _excel.Workbooks.Close()
                    _excel = Nothing
                End If


                gc_nw.DataSource = dt
                gv_nw.BestFitColumns()
            End If
        Catch ex As Exception
            Throw New Exception(ex.Message)
        End Try
    End Sub

    Public Sub ImportarWO()
        Dim dialog As New OpenFileDialog
        Dim Ds As New DataSet
        Dim dt As New System.Data.DataTable

        Dim CurrentCI = System.Threading.Thread.CurrentThread.CurrentCulture
        Try


            System.Threading.Thread.CurrentThread.CurrentCulture = New System.Globalization.CultureInfo("en-US")


            Dim _excel As New Application

            Dim ObjExcel As Excel.Application
            Dim ObjW As Excel.Workbook
            Dim ruta, nomHoja As String

            dt.Columns.Add("WO", Type.GetType("System.String"))
            dt.Columns.Add("ShortPart", Type.GetType("System.String"))
            dt.Columns.Add("FechaPlan", Type.GetType("System.String"))

            dialog.Filter = "Excel files (*.xlsx)|*.xlsx|Excel 97-03 (*.xls)|*.xls"
            If dialog.ShowDialog() = System.Windows.Forms.DialogResult.OK Then
                ruta = dialog.FileName
                ObjExcel = New Excel.Application
                ObjW = ObjExcel.Workbooks.Open(ruta)
                nomHoja = ObjW.Sheets(1).Name
                ObjW.Close()
                ObjExcel.Quit()
                BE_PDF.Text = ruta
                Dim fi As New FileInfo(dialog.FileName)
                Dim wBook As Workbook = _excel.Workbooks.Open(fi.DirectoryName & "\" & fi.Name)
                Dim sheet As Worksheet = DirectCast(wBook.Worksheets(nomHoja), Worksheet)


                Dim I = 2
                While sheet.Range("A" & I).Value <> ""
                    Dim workRow As DataRow = dt.NewRow()
                    workRow(0) = sheet.Range("A" & I).Value
                    workRow(1) = sheet.Range("B" & I).Value
                    workRow(2) = sheet.Range("C" & I).Value.ToString
                    dt.Rows.Add(workRow)
                    I += 1


                End While


                System.Threading.Thread.CurrentThread.CurrentCulture = CurrentCI

                If Not _excel Is Nothing Then
                    _excel.Quit()
                    _excel.Workbooks.Close()
                    _excel = Nothing
                End If


                gcImport.DataSource = dt
                gvImport.BestFitColumns()
            End If
        Catch ex As Exception
            Throw New Exception(ex.Message)
        End Try
    End Sub


    Private Sub BE_PDF_ButtonClick(ByVal sender As System.Object, ByVal e As DevExpress.XtraEditors.Controls.ButtonPressedEventArgs) Handles BE_PDF.ButtonClick
        Try
            Cursor = Cursors.WaitCursor
            Importar()
            Cursor = Cursors.Default

        Catch ex As Exception
            Cursor = Cursors.Default
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "SPAAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub


    Private Sub SimpleButton1_Click_1(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles SimpleButton1.Click
        If gv_nw.RowCount > 0 Then
            Dim revision As String
            Try
                Cursor = Cursors.WaitCursor
                revision = Now.Year & Now.DayOfYear
                sql = "delete from erp_ctrl_plan_SP where rev = '" & revision & "' "
                Executa_Query(sql, conexionPlanta)

                For i = 0 To gv_nw.RowCount - 1
                    sql = "insert into erp_ctrl_plan_SP values ('" & revision & "','" & gv_nw.GetRowCellValue(i, "NPARTE").ToString.Trim & "','" & gv_nw.GetRowCellValue(i, "DL").ToString.Trim & "','0','" & gv_nw.GetRowCellValue(i, "FLUJO") & _
                    "','" & gv_nw.GetRowCellValue(i, "F_EMP") & "','" & gv_nw.GetRowCellValue(i, "PIEZAS") & "','" & gv_nw.GetRowCellValue(i, "F_RUT") & _
                    "','" & gv_nw.GetRowCellValue(i, "F_ENC") & "','" & gv_nw.GetRowCellValue(i, "F_CLP") & "','" & gv_nw.GetRowCellValue(i, "F_PE") & "') "
                    Executa_Query(sql, conexionPlanta)
                Next i
                Cursor = Cursors.Default
                CargaPlanActual()
            Catch ex As Exception
                Cursor = Cursors.Default
                DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "SPAAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End If
    End Sub

    Private Sub BE_PDF_EditValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BE_PDF.EditValueChanged

    End Sub

   
    Private Sub btn_Agrega_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_Agrega.Click
        Try
            If te_woWO.Text.Trim <> "" Then
                If te_woSPN.Text.Length = 4 Then
                    sql = "select * from ERP_AAIDS_SP_SHORTPARTNO where WO = '" & te_woWO.Text.Trim & "'"
                    If Existe_Dato(sql, conexionERP) Then
                        If DevExpress.XtraEditors.XtraMessageBox.Show("Ya existe un registro para esa WO desea actualizar?", "SPAAIDS", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = System.Windows.Forms.DialogResult.Yes Then
                            sql = "delete from ERP_AAIDS_SP_SHORTPARTNO where WO = '" & te_woWO.Text.Trim & "'"
                            Executa_Query(sql, conexionERP)
                        Else
                            Exit Sub
                        End If
                    End If
                    sql = "insert into ERP_AAIDS_SP_SHORTPARTNO values ('" & te_woWO.Text.Trim & "','" & te_woSPN.Text.Trim & "','" & de_woFEcha.Text.Trim & "') "
                    Executa_Query(sql, conexionERP)
                    ConsultaWOCargadas()
                End If
            End If
        Catch ex As Exception
            Cursor = Cursors.Default
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "SPAAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btn_Quita_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_Quita.Click
        Dim RnSel As Integer
        Dim WOsl As String
        Try
            RnSel = gvWO.FocusedRowHandle
            WOsl = gvWO.GetRowCellValue(RnSel, "WO").ToString

            If DevExpress.XtraEditors.XtraMessageBox.Show("Desea eliminar el registro de la WO: " & WOsl & "?", "SPAAIDS", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = System.Windows.Forms.DialogResult.Yes Then
                sql = "delete from ERP_AAIDS_SP_SHORTPARTNO where WO = '" & WOsl & "'"
                Executa_Query(sql, conexionERP)
                ConsultaWOCargadas()
            Else
                Exit Sub
            End If
        Catch ex As Exception
            Cursor = Cursors.Default
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "SPAAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub ButtonEdit1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ButtonEdit1.Click
        Try
            Cursor = Cursors.WaitCursor
            ImportarWO()
            Cursor = Cursors.Default

        Catch ex As Exception
            Cursor = Cursors.Default
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "SPAAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    
    Private Sub btn_Import_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_Import.Click
        Dim iWO, iSPN, iFecha As String
        Try
            If DevExpress.XtraEditors.XtraMessageBox.Show("Desea importar el plan, en caso de tener duplicados WO y ShortPart se actualizara la fecha?", "SPAAIDS", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = System.Windows.Forms.DialogResult.Yes Then
                For i = 0 To gvImport.RowCount - 1
                    iWO = gvImport.GetRowCellValue(i, "WO")
                    iSPN = gvImport.GetRowCellValue(i, "ShortPart")
                    iFecha = gvImport.GetRowCellValue(i, "FechaPlan")

                    sql = "delete from ERP_AAIDS_SP_SHORTPARTNO where wo = '" & iWO & "' and shortpartno = '" & iSPN & "' "
                    Executa_Query(sql, conexionERP)


                    sql = "insert into ERP_AAIDS_SP_SHORTPARTNO values ('" & iWO & "','" & iSPN & "','" & iFecha & "')"
                    Executa_Query(sql, conexionERP)

                Next
                DevExpress.XtraEditors.XtraMessageBox.Show("Informacion Actualizada", "SPAAIDS", MessageBoxButtons.OK, MessageBoxIcon.Information)
                ConsultaWOCargadas()

                gcImport.DataSource = Nothing
                ButtonEdit1.Text = ""
            End If


        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "SPAAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub
End Class