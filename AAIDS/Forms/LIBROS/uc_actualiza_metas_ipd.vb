Imports Microsoft.Office.Interop.Excel
Imports Microsoft.Office.Interop
Imports System.Configuration
Imports System.Data.OleDb
Imports System.IO
Imports System
Imports System.Data
Imports System.Data.SqlClient
Imports System.Data.SqlTypes
Imports System.Reflection
Imports System.Drawing.Point
Imports System.Drawing.Drawing2D
Public Class uc_actualiza_metas_ipd
    Dim sql As String
    Dim Impersonator As New Impersonation
    Dim fecha As String
    Private Sub btn_carga_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_carga.Click
        Dim dialog As New OpenFileDialog
        Dim ObjExcel As Excel.ApplicationClass
        Dim ObjW As Excel.WorkbookClass
        Dim nomHoja As String
        Dim sem1, sem2, sem3, sem4, sem5, MetaMes, Turno, Linea As String

        'Limpiamos la tabla donde se carga el archivo
        gc_metas.DataSource = Nothing
        gv_metas.Columns.Clear()
        Try
            'Le decimos al buscador de archivo que solo queremos los archivos tipo Excel
            dialog.Filter = "XLSX files (*.xlsx)|*.xlsx"
            'Verificamos que si se haya seleccionado un archivo
            If dialog.ShowDialog() = System.Windows.Forms.DialogResult.OK Then
                'Obtenemos la ruta del excel
                Dim ExcelFilePath = dialog.FileName
                ObjExcel = New Excel.ApplicationClass
                ObjW = ObjExcel.Workbooks.Open(ExcelFilePath)
                nomHoja = ObjW.Sheets(1).Name
                'ObjW.Close()
                'ObjExcel.Quit()
                'Cargamos el archivo de excel
                Dim conn As New System.Data.OleDb.OleDbConnection(String.Format("Provider=Microsoft.ACE.OLEDB.10.0;Data source={0};Extended Properties='Excel 10.0;HDR=YES;IMEX=1';", ExcelFilePath))
                conn.Open()
                Dim oBook As Workbook = ObjExcel.Workbooks.Open(ExcelFilePath, , False)
                Dim oSheet = ObjW.Worksheets(nomHoja)
                'Seleccionamos todo lo que haya en la hoja uno del excel

                sql = "SELECT * FROM ERP_AAIDS_METAS_IPD WHERE MONTH(Fecha) = MONTH('" & Today & "')"
                If Existe_Dato(sql, conexionERP) Then
                    sql = "DELETE FROM ERP_AAIDS_METAS_IPD WHERE MONTH(Fecha) = MONTH('" & Today & "')"
                    Executa_Query(sql, conexionERP)
                End If
                Dim filaaux As Integer
                Dim fila As Integer
                filaaux = 3
                For fila = 1 To 1000
                    fecha = Today()
                    Linea = oSheet.Range("A" & fila).Value
                    If Linea = "" Then
                        Exit For

                    End If
                    If Linea.Length = 3 Then
                        Linea = "0" + Linea
                    End If
                    If Linea.Length <= 2 Then
                        Linea = "00" + Linea
                    End If
                    Turno = oSheet.Range("D" & fila).Value
                    MetaMes = oSheet.Range("F" & filaaux).text
                    sem1 = "0%"
                    sem2 = "0%"
                    sem3 = "0%"
                    sem4 = "0%"
                    sem5 = "0%"
                    filaaux = filaaux + 3
                    fila = fila + 2
                    sql = "INSERT INTO ERP_AAIDS_METAS_IPD VALUES ('" & fecha & "', '" & Linea.Trim & "', '" & Turno.Trim & "', '" & sem1.Replace("%", "") & "', '" & sem2.Replace("%", "") & "', '" & sem3.Replace("%", "") & "', '" & sem4.Replace("%", "") & "', '" & sem5.Replace("%", "") & "', '" & MetaMes & "', '" & LabelControl2.Text & "')"
                    Executa_Query(sql, conexionERP)
                Next
                DevExpress.XtraEditors.XtraMessageBox.Show("Carga Exitosa", "ERP", MessageBoxButtons.OK, MessageBoxIcon.Information)
                ConsultaTabla()
            End If
        Catch ex As Exception
            gc_metas.DataSource = Nothing
            DevExpress.XtraEditors.XtraMessageBox.Show("No se pudo cargar el archivo. Formato no valido" & ex.ToString, "ERP", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Public Sub CargaLineas()
        Try
            sql = "SELECT distinct Rtrim(Line_c) FROM OTHERS_DEFECT_RECORD where line_c not in ('null','')"
            cb_linea.Properties.Items.Clear()
            Carga_ComboDX(cb_linea, sql, conexionERP)
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Public Sub ConsultaTabla()
        Dim ds As DataSet
        Try
            sql = "SELECT * FROM ERP_AAIDS_METAS_IPD"
            ds = Consulta_Datos(sql, conexionERP)
            If ds.Tables(0).Rows.Count > 0 Then
                gc_metas.DataSource = ds.Tables(0)
                gv_metas.BestFitColumns()
            End If
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub Txt_pwd_KeyPress(ByVal sender As System.Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles Txt_pwd.KeyPress
        Try

            If e.KeyChar = Chr(13) Then
                sql = "SELECT User_Name FROM ERP_AAIDS_USERS WHERE Pass = '" & Txt_pwd.Text.Trim & "' AND User_Level = 0"
                Executa_Query(sql, conexionERP)
                If Existe_Dato(sql, conexionERP) Then
                    LabelControl2.Text = Consulta_Dato(sql, conexionERP)
                    XtraTabControl1.Enabled = True
                    btn_carga.Enabled = True
                    ConsultaTabla()
                Else
                    DevExpress.XtraEditors.XtraMessageBox.Show("Usuario incorrecto", "ERP", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    LabelControl2.Text = ""
                    Txt_pwd.Text = ""
                End If
            End If
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub SimpleButton1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_registrar.Click
        Try
            If dtp_mes.Text <> "" Then
                fecha = dtp_mes.Text.Trim
                sql = "SELECT * FROM ERP_AAIDS_METAS_IPD WHERE YEAR(Fecha) = YEAR('" & fecha & "') AND MONTH(Fecha) = MONTH('" & fecha & "') AND Linea = '" & cb_linea.Text.Trim & "' AND TURNO = '" & cb_turno.Text.Trim & "'"
                If Existe_Dato(sql, conexionERP) Then
                    If DevExpress.XtraEditors.XtraMessageBox.Show("Metas del mes ya cargadas, Desea corregir?", "Confirmacion", MessageBoxButtons.YesNo, MessageBoxIcon.Information) = DialogResult.Yes Then
                        sql = "UPDATE ERP_AAIDS_METAS_IPD SET Fecha = '" & fecha & "', Linea = '" & cb_linea.Text.Trim & "', Turno = '" & cb_turno.Text.Trim & "', Semana_1 = '" & txt_sem1.Text.Trim & "', " & _
                              "Semana_2 = '" & txt_sem2.Text.Trim & "', Semana_3 = '" & txt_sem3.Text.Trim & "', Semana_4 = '" & txt_sem4.Text.Trim & "', " & _
                              "Semana_5 = '" & txt_sem5.Text.Trim & "', Meta_Mes = '" & txt_totMes.Text.Trim & "', Crtd_user = '" & LabelControl2.Text & "'  WHERE YEAR(Fecha) = YEAR('" & fecha & "') AND  MONTH(Fecha) = MONTH('" & fecha & "') AND Linea = '" & cb_linea.Text.Trim & "' AND TURNO = '" & cb_turno.Text.Trim & "'"
                        Executa_Query(sql, conexionERP)
                        DevExpress.XtraEditors.XtraMessageBox.Show("Actualizacion Exitosa", "ERP", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    End If
                Else
                    sql = "INSERT INTO ERP_AAIDS_METAS_IPD VALUES ('" & dtp_mes.Text.Trim & "', '" & cb_linea.Text.Trim & "', '" & cb_turno.Text.Trim & "', '" & txt_sem1.Text.Trim & "', '" & txt_sem2.Text.Trim & "', " & _
                    "'" & txt_sem3.Text.Trim & "', '" & txt_sem4.Text.Trim & "', '" & txt_sem5.Text.Trim & "', '" & txt_totMes.Text.Trim & "', '" & LabelControl2.Text & "')"
                    Executa_Query(sql, conexionERP)
                    DevExpress.XtraEditors.XtraMessageBox.Show("Carga Exitosa", "ERP", MessageBoxButtons.OK, MessageBoxIcon.Information)
                End If
                ConsultaTabla()
            End If
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub uc_actualiza_metas_ipd_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Dim ds As DataSet
        Try
            CargaLineas()
            sql = "select top 200 '' Linea, '' NombreLinea,''Tipo ,''Turno,''Dato,0.0 IPD from erp_aaids_operators"
            ds = Consulta_Datos(sql, conexionERP)

            DataGridView1.DataSource = ds.Tables(0)

        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub chk_sem5_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles chk_sem5.CheckedChanged
        Try
            If chk_sem5.Checked Then
                txt_sem5.Enabled = True
            Else
                txt_sem5.Enabled = False
            End If
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub CopySelectedCellsToClipboard()
        Try
            ' Copy selected cells to clipboard (tab-delimited text)
            Dim dataObj As DataObject = DataGridView1.GetClipboardContent()
            If dataObj IsNot Nothing Then
                Clipboard.SetDataObject(dataObj)
            End If
        Catch ex As Exception
            Throw New Exception(ex.Message) '    MessageBox.Show("Copy failed: " & ex.Message)
        End Try
    End Sub
    Private Sub PasteClipboardValue()
        Try
            Dim clipboardText As String = Clipboard.GetText()
            If String.IsNullOrEmpty(clipboardText) Then Return

            Dim startRow As Integer = DataGridView1.CurrentCell.RowIndex
            Dim startCol As Integer = DataGridView1.CurrentCell.ColumnIndex

            Dim lines() As String = clipboardText.Split(New String() {vbCrLf, vbLf}, StringSplitOptions.RemoveEmptyEntries)

            For i As Integer = 0 To lines.Length - 1
                Dim cells() As String = lines(i).Split(vbTab)
                For j As Integer = 0 To cells.Length - 1
                    Dim rowIndex As Integer = startRow + i
                    Dim colIndex As Integer = startCol + j

                    If rowIndex < DataGridView1.RowCount AndAlso colIndex < DataGridView1.ColumnCount Then
                        ' Optionally check if cell is editable
                        If Not DataGridView1.Rows(rowIndex).Cells(colIndex).ReadOnly Then
                            DataGridView1.Rows(rowIndex).Cells(colIndex).Value = cells(j)
                        End If
                    End If
                Next
            Next
        Catch ex As Exception
            Throw New Exception(ex.Message) '   MessageBox.Show("Paste failed: " & ex.Message)
        End Try
    End Sub


    Private Sub DataGridView1_KeyDown(ByVal sender As System.Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles DataGridView1.KeyDown
        Try
            ' Copy selected cells to clipboard
            If e.Control AndAlso e.KeyCode = Keys.C Then
                CopySelectedCellsToClipboard()
                e.Handled = True
            End If

            ' Paste clipboard content into DataGridView starting at current cell
            If e.Control AndAlso e.KeyCode = Keys.V Then
                PasteClipboardValue()
                e.Handled = True
            End If
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try

    End Sub
End Class
