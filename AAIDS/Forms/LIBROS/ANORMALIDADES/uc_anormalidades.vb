Imports Microsoft.Office.Interop.Excel
Imports System.IO
Imports System.Drawing

Public Class uc_anormalidades
    Dim sql, folio As String
    Dim turnos As String

    Public Sub consultaAreas()
        Try
            sql = "SELECT RTRIM(Area) FROM ERP_ABNORMALITY_AREAS"
            If Existe_Dato(sql, conexionERP) Then
                cb_area.Properties.Items.Clear()
                Carga_ComboDX(cb_area, sql, conexionERP)

                cb_consArea.Properties.Items.Clear()
                Carga_ComboDX(cb_consArea, sql, conexionERP)
            End If
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Public Sub consultaDepartamentos()
        Try
            sql = "SELECT RTRIM(Department) Dpto FROM ERP_ABNORMALITY_DPTS"
            If Existe_Dato(sql, conexionERP) Then
                cb_dpto.Properties.Items.Clear()
                Carga_ComboDX(cb_dpto, sql, conexionERP)

            End If
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Public Sub consultaContramedida()
        Dim ds As DataSet
        Try
            sql = "select * from OTHERS_ABNORMALITIES_RECORD where area = '" & cb_area.Text & "'"
            ds = Consulta_Datos(sql, conexionERP)
            gc_anormalidades.DataSource = ds.Tables(0)
            gv_anormalidades.BestFitColumns()
        Catch ex As Exception

        End Try

    End Sub

    Public Sub CargaLineas()
        Try
            'sql = "SELECT Line_c FROM ERP_AAIDS_RELACION_AREAS WHERE Area = '" & cb_area.Text & "' ORDER BY Line_c"
            sql = "[SP_AAIDS_CONSULTA_LINEAS]"
            If Existe_Dato(sql, conexionERP) Then
                cb_linea.Properties.Items.Clear()
                Carga_ComboDX(cb_linea, sql, conexionERP)
            Else
                ConsultaLineas()
            End If
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Public Sub consultaAnormalidades()
        Dim ds As DataSet
        Try
            'sql = "select Folio, Area, Linea, Turno, Clasificacion, Fecha_hallazgo, Problema, Estacion, Dpto, Contramedida, " & _
            '             "CASE WHEN Confirmacion = '' THEN RTRIM(LTRIM('0')) ELSE RTRIM(LTRIM('1')) END Confirmacion, " & _
            '             "CASE WHEN ConfirmQA = '' THEN RTRIM(LTRIM('0')) ELSE RTRIM(LTRIM('1')) END Cierre " & _
            '             "from OTHERS_ABNORMALITIES_RECORD where area = '" & cb_area.Text.Trim & "' and ConfirmQA = ''"
            sql = " SP_AAIDS_ANORMALIDADES_CARGA_PENDIENTES '" & cb_area.Text.Trim & "'"
            ds = Consulta_Datos(sql, conexionERP)
            gc_anormalidades.DataSource = ds.Tables(0)
            gv_anormalidades.BestFitColumns()
        Catch ex As Exception
            Throw New Exception(ex.Message)
        End Try

    End Sub

    Public Sub ConsultaLineas()
        Try
            sql = "select distinct Line_c as Linea from OTHERS_DEFECT_RECORD ORDER BY Line_c"
            cb_linea.Properties.Items.Clear()
            Carga_ComboDX(cb_linea, sql, conexionERP)
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btn_registrar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_registrar.Click
        Try
            If cb_area.Text <> "" And cb_linea.Text.Trim <> "" And cb_turno.Text.Trim <> "" And cb_clasificacion.Text.Trim <> "" And txt_problema.Text.Trim <> "" And txt_Estacion.Text.Trim <> "" And cb_dpto.Text.Trim <> "" Then
                sql = "select folio from OTHERS_ABNORMALITIES_RECORD where folio =  '" & folio & "'"
                If Existe_Dato(sql, conexionERP) = False Then
                    sql = "SP_OTHERS_ABNORMALITIES '" & cb_area.Text.Trim & "', '" & cb_linea.Text.Trim & "', '" & cb_turno.Text.Trim & "', '" & cb_clasificacion.Text.Trim & "', '" & fechaHallazgo.Text.Trim & "', '" & txt_problema.Text.Trim & "', '" & txt_Estacion.Text.Trim & "', '" & cb_dpto.Text.Trim & "', '', ''"
                    Executa_Query(sql, conexionERP)
                    DevExpress.XtraEditors.XtraMessageBox.Show("Folio Registrado", "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    consultaAnormalidades()
                    cb_area.Text = ""
                    cb_linea.Text = ""
                    cb_turno.Text = ""
                    cb_clasificacion.Text = ""
                    fechaHallazgo.Text = ""
                    txt_problema.Text = ""
                    txt_Estacion.Text = ""
                    cb_dpto.Text = ""
                Else
                    DevExpress.XtraEditors.XtraMessageBox.Show("Folio ya registrado", "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
                End If
            Else
                DevExpress.XtraEditors.XtraMessageBox.Show("Llene todos los campos", "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End If
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub
    Private Sub uc_anormalidades_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Try
            consultaAreas()
            CargaLineas()
            dtp_fechaCierre.DateTime = Today

            dtp_prom.DateTime = Today
            dtp_prom.Properties.MinValue = Today
            dtp_fechaCierre.Properties.MinValue = Today

            de1.Text = Date.Today.AddDays(-1)
            de2.Text = Date.Today
            consultaDepartamentos()
            Timer1.Start()
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub cb_area_SelectedValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cb_area.SelectedValueChanged
        Dim ds As DataSet
        Try
            CargaLineas()
            If cb_area.Text.Trim <> "" Then
                sql = "select Folio, Area, Linea, Turno, Clasificacion, Fecha_hallazgo, Problema, Estacion, Dpto, Contramedida, " & _
                      "CASE WHEN Confirmacion = '' THEN RTRIM(LTRIM('0')) ELSE RTRIM(LTRIM('1')) END Confirmacion, " & _
                      "CASE WHEN ConfirmQA = '' THEN RTRIM(LTRIM('0')) ELSE RTRIM(LTRIM('1')) END Cierre " & _
                      "from OTHERS_ABNORMALITIES_RECORD where area = '" & cb_area.Text.Trim & "' and ConfirmQA = ''"
                ds = Consulta_Datos(sql, conexionERP)
                gc_anormalidades.DataSource = ds.Tables(0)
                gv_anormalidades.BestFitColumns()
            End If
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub GenerarFolioToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles GenerarFolioToolStripMenuItem.Click
        Dim rnslc As Integer
        Try
            If gv_anormalidades.RowCount > 0 Then
                rnslc = gv_anormalidades.FocusedRowHandle
                If gv_anormalidades.GetRowCellValue(rnslc, "Contramedida").ToString.Trim = "" Then
                    gpc_abnormal.Visible = False
                    gpc_confirmacion.Visible = False
                    gpc_Contramedida.Visible = True
                    gpc_cierre.Visible = False
                Else
                    gpc_abnormal.Visible = True
                    gpc_Contramedida.Visible = False
                End If

            End If
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub gv_anormalidades_RowCellStyle(ByVal sender As System.Object, ByVal e As DevExpress.XtraGrid.Views.Grid.RowCellStyleEventArgs) Handles gv_anormalidades.RowCellStyle
        Try
            If e.Column.Name = "colClasificacion" Then
                If e.CellValue.ToString = "A " Then
                    e.Appearance.BackColor = Color.Red
                    e.Appearance.ForeColor = Color.White
                ElseIf e.CellValue.ToString = "B " Then
                    e.Appearance.BackColor = Color.Green
                    e.Appearance.ForeColor = Color.White
                ElseIf e.CellValue.ToString = "C " Then
                    e.Appearance.BackColor = Color.Blue
                    e.Appearance.ForeColor = Color.White
                Else
                    e.Appearance.BackColor = Color.White
                End If
            End If

            If e.Column.Name = "colConfirmacion" Then
                If e.CellValue.ToString = "1" Then
                    e.Appearance.BackColor = Color.LightGreen
                    e.Appearance.ForeColor = Color.LightGreen
                Else
                    e.Appearance.BackColor = Color.LightCoral
                    e.Appearance.ForeColor = Color.LightCoral


                End If
            End If

            If e.Column.Name = "colCierre" Then
                If e.CellValue.ToString = "1" Then
                    e.Appearance.BackColor = Color.LightGreen
                    e.Appearance.ForeColor = Color.LightGreen
                Else
                    e.Appearance.BackColor = Color.LightCoral
                    e.Appearance.ForeColor = Color.LightCoral
                End If
            End If
        Catch ex As Exception
            '   DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btn_regContra_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_regContra.Click
        Dim Folio As String
        Try



            Folio = gv_anormalidades.GetRowCellValue(gv_anormalidades.FocusedRowHandle, "Folio")
            sql = "Update OTHERS_ABNORMALITIES_RECORD set Contramedida = '" & txt_contra.Text.Trim & "', Fecha_promesa = '" & dtp_prom.Text.Trim & "', NoControl = '" & txt_noControl.Text.Trim & "' where Folio = '" & Folio & "'"
            Executa_Query(sql, conexionERP)
            DevExpress.XtraEditors.XtraMessageBox.Show("Contramedida Registrada", "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Information)
            txt_contra.Text = ""
            dtp_prom.Text = ""
            txt_confirm.Text = ""
            txt_noControl.Text = ""

            gpc_Contramedida.Visible = False
            gpc_abnormal.Visible = True
            gpc_cierre.Visible = False
            gpc_confirmacion.Visible = False

            consultaAnormalidades()

        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btn_consulta_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_consulta.Click
        Dim ds As DataSet
        Try
            If cb_consArea.Text <> "" Then
                If ComboBoxEdit2.Text = "1" Then
                    turnos = "1"
                Else
                    turnos = "2"
                End If
                sql = "SELECT * FROM OTHERS_ABNORMALITIES_RECORD WHERE Area = '" & cb_consArea.Text.Trim & "' and Fecha_hallazgo between CONVERT(varchar,'" & de1.Text & "',101) and CONVERT(varchar,'" & de2.Text & "',101) and Turno = '" & ComboBoxEdit2.Text & "'"
                ds = Consulta_Datos(sql, conexionERP)
                If ds.Tables(0).Rows.Count > 0 Then
                    gc_consulta.DataSource = ds.Tables(0)
                    gv_consulta.BestFitColumns()
                Else
                    gc_consulta.DataSource = Nothing
                End If
            Else
                DevExpress.XtraEditors.XtraMessageBox.Show("Agregue una area", "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            End If
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub gv_consulta_RowCellStyle(ByVal sender As System.Object, ByVal e As DevExpress.XtraGrid.Views.Grid.RowCellStyleEventArgs) Handles gv_consulta.RowCellStyle
        Try
            If e.Column.Name = "colClasificacion" Then
                If e.CellValue.ToString = "A " Then
                    e.Appearance.BackColor = Color.Red
                    e.Appearance.ForeColor = Color.White
                ElseIf e.CellValue.ToString = "B " Then
                    e.Appearance.BackColor = Color.Green
                    e.Appearance.ForeColor = Color.White
                ElseIf e.CellValue.ToString = "C " Then
                    e.Appearance.BackColor = Color.Blue
                    e.Appearance.ForeColor = Color.White
                Else
                    e.Appearance.BackColor = Color.White
                End If
            End If
        Catch ex As Exception
            '  DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btn_formato_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn.Click
        Dim _excel As New Application
        Dim Folio As String
        'Dim _excel2 As New Application
        Cursor = Cursors.WaitCursor
        Try
            Folio = gv_anormalidades.GetRowCellValue(gv_anormalidades.FocusedRowHandle, "Folio")
            Dim Nombre_Excel = Folio.Trim & ".xls"
            Dim _wBook As Workbook = _excel.Workbooks.Open(String.Format("{0}\Files\E GS03P ATR SAU-1.xls", Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly.Location)))
            Dim _sheet As Worksheet = DirectCast(_wBook.Worksheets("OUT of Budget"), Worksheet)

            Dim ds As DataSet
            sql = "select * from OTHERS_ABNORMALITIES_RECORD where Folio = '" & Folio & "'"
            ds = Consulta_Datos(sql, conexionERP)

            _sheet.Range("J5").Value = ds.Tables(0).Rows(0)("Area").ToString.Trim
            _sheet.Range("Q5").Value = ds.Tables(0).Rows(0)("Linea").ToString.Trim
            _sheet.Range("J5").Value = ds.Tables(0).Rows(0)("Area").ToString.Trim
            _sheet.Range("C39").Value = ds.Tables(0).Rows(0)("Contramedida").ToString.Trim
            _sheet.Range("D5").Value = ds.Tables(0).Rows(0)("Contramedida").ToString.Trim
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub gc_consulta_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles gc_consulta.Click
        Dim clasificacion As String
        Try
            If gv_consulta.RowCount > 0 Then
                Dim rowslct = gv_consulta.FocusedRowHandle()
                If rowslct >= 0 Then
                    clasificacion = gv_consulta.GetRowCellValue(rowslct, "Clasificacion").ToString.Trim
                    If clasificacion = "A" Then
                        btn_formato.Visible = True
                    Else
                        btn_formato.Visible = False
                    End If
                End If
            End If
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub SimpleButton1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_formato.Click
        Try
            If gv_consulta.RowCount > 0 Then
                Dim rowslct = gv_consulta.FocusedRowHandle()
                If rowslct >= 0 Then
                    var_folio_formt = gv_consulta.GetRowCellValue(rowslct, "Folio").ToString.Trim
                    Dim forma As New aaids_monitor_formt_abnormal
                    forma.Show()
                End If
            End If
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub ToolStripMenuItem1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ToolStripMenuItem1.Click
        Try
            If gv_anormalidades.RowCount > 0 Then
                gpc_abnormal.Visible = False
                gpc_Contramedida.Visible = False
                gpc_confirmacion.Visible = True
                gpc_cierre.Visible = False
            End If
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    'Private Sub Txt_pswd_KeyPress(ByVal sender As System.Object, ByVal e As System.Windows.Forms.KeyPressEventArgs)
    '    Try
    '        If e.KeyChar = Chr(13) Then
    '            sql = "SELECT * FROM ERP_AAIDS_PSWRD_CONFIRMATION WHERE Pswrd = '" & Txt_pswd.Text & "' AND Dept = 'ADMIN'"
    '            If Existe_Dato(sql, conexionERP) Then
    '                LabelControl4.Visible = True
    '                txt_confirm.Visible = True
    '                SimpleButton2.Visible = True
    '            Else
    '                DevExpress.XtraEditors.XtraMessageBox.Show("Contraseña incorrecta", "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
    '                Txt_pswd.Text = ""
    '            End If
    '        ElseIf e.KeyChar = Chr(27) Then
    '            gpc_abnormal.Visible = True
    '            gpc_Contramedida.Visible = False
    '            gpc_confirmacion.Visible = False
    '            gpc_cierre.Visible = False
    '        End If

    '    Catch ex As Exception
    '        DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
    '    End Try
    'End Sub

    Private Sub SimpleButton2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles SimpleButton2.Click
        Dim var As String
        Try
            If gv_anormalidades.RowCount > 0 Then
                Dim rowslct = gv_anormalidades.FocusedRowHandle()
                If rowslct >= 0 Then
                    var_folio_formt = gv_anormalidades.GetRowCellValue(rowslct, "Folio").ToString.Trim
                    var = gv_anormalidades.GetRowCellValue(rowslct, "Contramedida").ToString.Trim
                    'sql = "select Contramedida from OTHERS_ABNORMALITIES_RECORD where Folio = '" & var_folio_formt & "'"
                    'var = Consulta_Dato(sql, conexionERP)
                    If var <> "" Then
                        sql = "UPDATE OTHERS_ABNORMALITIES_RECORD SET Confirmacion = '" & txt_confirm.Text.Trim & "' WHERE Folio = '" & var_folio_formt & "'"
                        Executa_Query(sql, conexionERP)
                        DevExpress.XtraEditors.XtraMessageBox.Show("Confirmacion Registrada", "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Information)
                        gpc_abnormal.Visible = True
                        gpc_confirmacion.Visible = False
                        consultaAnormalidades()
                    Else
                        DevExpress.XtraEditors.XtraMessageBox.Show("No tiene contramedida", "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    End If
                End If
            End If
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub txt_contra_KeyUp(ByVal sender As System.Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txt_contra.KeyUp
        Try
            If e.KeyValue = Keys.Escape Then
                gpc_abnormal.Visible = True
                gpc_Contramedida.Visible = False
                gpc_confirmacion.Visible = False
                gpc_cierre.Visible = False
            End If
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub txt_confirm_KeyUp(ByVal sender As System.Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txt_confirm.KeyUp
        Try
            If e.KeyValue = Keys.Escape Then
                gpc_abnormal.Visible = True
                gpc_Contramedida.Visible = False
                gpc_confirmacion.Visible = False
                gpc_cierre.Visible = False
            End If
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub txt_cierrPunto_KeyUp(ByVal sender As System.Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txt_cierrPunto.KeyUp
        Try
            If e.KeyValue = Keys.Escape Then
                gpc_abnormal.Visible = True
                gpc_cierre.Visible = False
                gpc_Contramedida.Visible = False
                gpc_confirmacion.Visible = False
            End If
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub txt_cierrPunto_KeyPress(ByVal sender As System.Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txt_cierrPunto.KeyPress
        Try
            If e.KeyChar = Chr(13) Then
                sql = "SELECT * FROM ERP_AAIDS_PSWRD_CONFIRMATION WHERE Pswrd = '" & txt_cierrPunto.Text & "' AND Dept = 'QA'"
                If Existe_Dato(sql, conexionERP) Then
                    txt_cierrPunto.Visible = False
                    lbl_pswdCierre.Visible = False
                    lbl_confCierre.Visible = True
                    btn_regCierre.Visible = True
                    txt_cierre.Visible = True
                    lbl_fCierre.Visible = True
                    dtp_fechaCierre.Visible = True
                Else
                    DevExpress.XtraEditors.XtraMessageBox.Show("Contraseña incorrecta", "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    txt_cierrPunto.Text = ""
                End If
            ElseIf e.KeyChar = Chr(27) Then
                gpc_abnormal.Visible = True
                gpc_Contramedida.Visible = False
                gpc_confirmacion.Visible = False
            End If

        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub ToolStripMenuItem2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ToolStripMenuItem2.Click
        Dim rango As String
        Try

            If gv_anormalidades.RowCount > 0 Then
                Dim rowslct = gv_anormalidades.FocusedRowHandle()
                If rowslct >= 0 Then
                    rango = gv_anormalidades.GetRowCellValue(rowslct, "Clasificacion").ToString.Trim
                    If rango <> "A" Then
                        gpc_abnormal.Visible = False
                        gpc_Contramedida.Visible = False
                        gpc_confirmacion.Visible = False
                        gpc_cierre.Visible = True
                        txt_cierrPunto.Visible = False
                        lbl_pswdCierre.Visible = False
                        dtp_fechaCierre.Visible = True
                        lbl_fCierre.Visible = True
                        lbl_confCierre.Visible = True
                        txt_cierre.Visible = True
                        btn_regCierre.Visible = True

                    Else
                        gpc_abnormal.Visible = False
                        gpc_Contramedida.Visible = False
                        gpc_confirmacion.Visible = False
                        gpc_cierre.Visible = True
                        txt_cierrPunto.Visible = True
                        lbl_pswdCierre.Visible = True

                        dtp_fechaCierre.Visible = False
                        lbl_fCierre.Visible = False
                    End If
                End If
            End If
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btn_regCierre_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_regCierre.Click
        Dim Folio As String
        Try
            Folio = gv_anormalidades.GetRowCellValue(gv_anormalidades.FocusedRowHandle, "Folio")
            sql = "select * from OTHERS_ABNORMALITIES_RECORD where confirmacion <> '' and folio = '" & Folio & "'"

            If dtp_fechaCierre.Text = "" Then
                DevExpress.XtraEditors.XtraMessageBox.Show("Seleccione una fecha", "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                dtp_fechaCierre.Focus()
                Exit Sub
            End If
            If txt_cierre.Text = "" Then
                DevExpress.XtraEditors.XtraMessageBox.Show("Capture quien realiza la confirmacion", "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                txt_cierre.Focus()
                Exit Sub
            End If

            If Existe_Dato(sql, conexionERP) Then
                sql = "Update OTHERS_ABNORMALITIES_RECORD set ConfirmQA = '" & txt_cierre.Text.Trim & "', Confirm_datetime = '" & dtp_fechaCierre.Text.Trim & "' where Folio = '" & Folio & "'"
                Executa_Query(sql, conexionERP)
                DevExpress.XtraEditors.XtraMessageBox.Show("Anormalidad Cerrada", "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Information)
                txt_contra.Text = ""
                'dtp_fechaCierre.Text = ""
                txt_cierre.Text = ""

                gpc_Contramedida.Visible = False
                gpc_abnormal.Visible = True
                gpc_cierre.Visible = False
                gpc_confirmacion.Visible = False

                consultaAnormalidades()
            Else
                DevExpress.XtraEditors.XtraMessageBox.Show("Confirmacion no registrada", "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End If
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    'Private Sub te_Pass_KeyPress(ByVal sender As System.Object, ByVal e As System.Windows.Forms.KeyPressEventArgs)
    '    Try
    '        If e.KeyChar = Chr(13) Then
    '            sql = "SELECT * FROM ERP_AAIDS_PSWRD_CONFIRMATION WHERE DEPT = 'QA' and pswrd = '" & te_Pass.Text.Trim & "'"
    '            If Existe_Dato(sql, conexionERP) Then
    '                LabelControl14.Visible = True
    '                txt_confirm.Visible = True
    '                te_Pass.Visible = False
    '                lbl_pwd.Visible = False
    '            Else
    '                DevExpress.XtraEditors.XtraMessageBox.Show("Contraseña incorrecta", "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
    '            End If
    '        End If
    '    Catch ex As Exception
    '        DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
    '    End Try
    'End Sub

    Private Sub te_Pass_KeyUp(ByVal sender As System.Object, ByVal e As System.Windows.Forms.KeyEventArgs)
        Try
            If e.KeyValue = Keys.Escape Then
                gpc_abnormal.Visible = True
                gpc_Contramedida.Visible = False
                gpc_confirmacion.Visible = False
                gpc_cierre.Visible = False
            End If
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub dtp_fechaCierre_KeyUp(ByVal sender As System.Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles dtp_fechaCierre.KeyUp
        Try
            If e.KeyValue = Keys.Escape Then
                gpc_abnormal.Visible = True
                gpc_cierre.Visible = False
                gpc_Contramedida.Visible = False
                gpc_confirmacion.Visible = False
            End If
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btn_exportar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_exportar.Click
        Dim XLSnm As String
        Try
            If gv_consulta.RowCount > 0 Then
                XLSnm = My.Computer.FileSystem.SpecialDirectories.Desktop & "\Rpt_AAIDS_Anormalidades.xls"
                gv_consulta.ExportToXls(XLSnm)
                Process.Start(XLSnm)
            End If
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub ToolStripMenuItem3_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ToolStripMenuItem3.Click
        Try
            If gv_anormalidades.RowCount > 0 Then
                Dim rowslct = gv_anormalidades.FocusedRowHandle()
                If rowslct >= 0 Then
                    var_folio_abnormal = gv_anormalidades.GetRowCellValue(rowslct, "Folio").ToString.Trim
                    var_area_abnormal = gv_anormalidades.GetRowCellValue(rowslct, "Area").ToString.Trim
                    Dim forma As New aaids_monitor_layout_admin_pass(100, _var_monitor_line)
                    forma.ShowDialog()
                End If
            End If
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub Timer1_Tick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Timer1.Tick
        Dim ds As DataSet
        Try
            If var_flag_elimina = True Then
                If var_area_abnormal <> "" Then
                    sql = "select Folio, Area, Linea, Turno, Clasificacion, Fecha_hallazgo, Problema, Estacion, Dpto, Contramedida, " & _
                          "CASE WHEN Confirmacion = '' THEN RTRIM(LTRIM('0')) ELSE RTRIM(LTRIM('1')) END Confirmacion, " & _
                          "CASE WHEN ConfirmQA = '' THEN RTRIM(LTRIM('0')) ELSE RTRIM(LTRIM('1')) END Cierre " & _
                          "from OTHERS_ABNORMALITIES_RECORD where area = '" & var_area_abnormal & "' and ConfirmQA = ''"
                    ds = Consulta_Datos(sql, conexionERP)
                    gc_anormalidades.DataSource = ds.Tables(0)
                    gv_anormalidades.BestFitColumns()
                    var_flag_elimina = False
                    var_area_abnormal = ""
                End If
            End If
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub CorregirRangoToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CorregirRangoToolStripMenuItem.Click
        Try
            If gv_anormalidades.RowCount > 0 Then
                Dim rowslct = gv_anormalidades.FocusedRowHandle()
                If rowslct >= 0 Then
                    var_folio_abnormal = gv_anormalidades.GetRowCellValue(rowslct, "Folio").ToString.Trim
                    var_area_abnormal = gv_anormalidades.GetRowCellValue(rowslct, "Area").ToString.Trim
                    _var_anormal_descr = gv_anormalidades.GetRowCellValue(rowslct, "Problema").ToString.Trim
                    _var_anormal_rango = gv_anormalidades.GetRowCellValue(rowslct, "Clasificacion").ToString.Trim
                    Dim forma As New aaids_monitor_layout_admin_pass(101, _var_monitor_line)
                    forma.ShowDialog()
                    Threading.Thread.Sleep(500)
                    consultaAnormalidades()
                End If
            End If
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub cb_area_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cb_area.SelectedIndexChanged

    End Sub
End Class
