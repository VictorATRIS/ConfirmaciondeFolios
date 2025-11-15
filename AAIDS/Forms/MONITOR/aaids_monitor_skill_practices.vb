Public Class aaids_monitor_skill_practices
    Dim sql As String

   

    Private Sub aaids_monitor_skill_practices_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Dim ds As DataSet
        Try

            sql = "select distinct Practica   from  ERP_AAIDS_SKILL_PRACTICES_MST  "
            ds = Consulta_Datos(sql, conexionERP)
            lu_practica.Properties.DataSource = ds.Tables(0)
            lu_practica.Properties.DisplayMember = "Practica"
            lu_cPractica.Properties.DataSource = ds.Tables(0)
            lu_cPractica.Properties.DisplayMember = "Practica"

            lbl_fecha.Text = Consulta_Dato("select convert(varchar(10),getdate(),101)", conexionERP)
            de_fecha.EditValue = lbl_fecha.Text
            If Now.Hour > 5 And Now.Hour < 16 Then
                lbl_turno.Text = "1"
            Else
                lbl_turno.Text = "2"
            End If 
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub lu_practica_EditValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles lu_practica.EditValueChanged
        Dim DS As DataSet
        Dim frecuencia As Int16
        Try
            sql = "select frecuencia from ERP_AAIDS_SKILL_PRACTICES_MST where practica = '" & lu_practica.Text.Trim & "' "
            frecuencia = Consulta_Dato(sql, conexionERP)
            Select Case frecuencia
                Case 1
                    lbl_frecuencia.Text = "Diario"
                Case 30
                    lbl_frecuencia.Text = "Mensual"
                Case 15
                    lbl_frecuencia.Text = "Quincenal"
                Case 90
                    lbl_frecuencia.Text = "Trimestral"
                Case 180
                    lbl_frecuencia.Text = "Semestral"
                Case 360
                    lbl_frecuencia.Text = "Anual"

                Case 0
                    lbl_frecuencia.Text = "Cada defecto"
                Case Else
                    lbl_frecuencia.Text = ""
            End Select
            If lu_practica.Text.Trim = "Retroalimentaciones" Then
                te_dft.Visible = True
                lbl_dft.Visible = True
            Else
                te_dft.Text = ""
                te_dft.Visible = False
                lbl_dft.Visible = False
            End If
            sql = "SP_AAIDS_CONSULTA_PRACTICA_SKILL '" & frecuencia & "','" & lbl_turno.Text & "','" & lu_practica.Text.Trim & "','" & lbl_fecha.Text & "'"
            DS = Consulta_Datos(sql, conexionERP)
            gc_rpt.DataSource = DS.Tables(0)
            gv_rpt.BestFitColumns()
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub SimpleButton3_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        Dim DS As DataSet
        Dim frecuencia As Int16
        Try
            sql = "select frecuencia from ERP_AAIDS_SKILL_PRACTICES_MST where practica = '" & lu_practica.Text.Trim & "' "
            frecuencia = Consulta_Dato(sql, conexionERP)
            sql = "SP_AAIDS_REPORTE_PRACTICA_SKILL '" & frecuencia & "','" & lbl_turno.Text & "','" & lu_practica.Text.Trim & "','" & lbl_fecha.Text & "'"
            DS = Consulta_Datos(sql, conexionERP)
            gc_rpt.DataSource = DS.Tables(0)
            gv_rpt.BestFitColumns()
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Public Function ValidaSiYaRealizo(ByVal NoReloj As String, ByVal Practica As String) As Boolean
        Try
            If lbl_frecuencia.Text = "Mensual" Then
                sql = "Select * from ERP_AAIDS_SKILL_PRACTICES_dtl where practica = '" & Practica.Trim & "' and no_empleado = '" & NoReloj & _
                "' and datepart(month, fecha) = datepart(month,'" & lbl_fecha.Text & "')"
            Else
                sql = "Select * from ERP_AAIDS_SKILL_PRACTICES_dtl where practica = '" & Practica.Trim & "' and no_empleado = '" & NoReloj & _
                "' and convert(varchar(10), fecha,101) = '" & lbl_fecha.Text & "'"
            End If
            Return Existe_Dato(sql, conexionERP)
        Catch ex As Exception
            Throw New Exception(ex.Message)
        End Try
    End Function

    Private Sub te_reloj_KeyPress(ByVal sender As System.Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles te_reloj.KeyPress
        Dim NoReloj As Int64
        Dim defecto As String
        Try
            If e.KeyChar = Chr(13) Then
                te_reloj.Text = te_reloj.Text.ToUpper.Replace("A", "")
                If IsNumeric(te_reloj.Text) Then
                    NoReloj = te_reloj.Text

                    If Not ValidaSiYaRealizo(NoReloj, lu_practica.Text.Trim) Then
                        sql = "select * from erp_aaids_operators where operator_no ='" & NoReloj & "'"
                        If Existe_Dato(sql, conexionERP) Then
                            sql = "INSERT INTO ERP_AAIDS_SKILL_PRACTICES_DTL VALUES (  '" & lu_practica.Text.Trim & "','" & te_dft.Text.Trim & "','" & te_reloj.Text & "', GETDATE(),'OK') "
                            Executa_Query(sql, conexionERP)
                            lu_practica_EditValueChanged(Nothing, Nothing)
                        Else
                            DevExpress.XtraEditors.XtraMessageBox.Show("Empleado no registrado en el AAIDS", "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
                        End If
                    Else
                        DevExpress.XtraEditors.XtraMessageBox.Show("Ya se habia registrado empleado", "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    End If
                Else
                    DevExpress.XtraEditors.XtraMessageBox.Show("Gafete incorrecto", "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
                End If
                te_reloj.Text = ""
            End If
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub gv_rpt_RowStyle(ByVal sender As System.Object, ByVal e As DevExpress.XtraGrid.Views.Grid.RowStyleEventArgs) Handles gv_rpt.RowStyle

    End Sub

    Private Sub gv_rpt_RowCellStyle(ByVal sender As System.Object, ByVal e As DevExpress.XtraGrid.Views.Grid.RowCellStyleEventArgs) Handles gv_rpt.RowCellStyle
        Try
            If gv_rpt.RowCount > 0 Then
                If gv_rpt.GetRowCellValue(e.RowHandle, "Asistio").ToString.Trim = "OK" Then ' Asistio(GV_Attend.GetRowCellDisplayText(e.RowHandle, "No_Reloj")) <> "NA" Then
                    e.Appearance.BackColor = Color.LightGreen
                End If
            End If
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btn_consulta_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_consulta.Click
        Dim DS As DataSet
        Dim frecuencia As Int16
        Try
            gv_cons.Columns.Clear()
            sql = "select frecuencia from ERP_AAIDS_SKILL_PRACTICES_MST where practica = '" & lu_cPractica.Text.Trim & "' "
            frecuencia = Consulta_Dato(sql, conexionERP)

            sql = "SP_AAIDS_REPORTE_PRACTICA_SKILL '" & frecuencia & "','" & cb_turno.Text & "','" & lu_cPractica.Text.Trim & "','" & de_fecha.Text & "'"
            DS = Consulta_Datos(sql, conexionERP)
            gc_cons.DataSource = DS.Tables(0)
            gv_cons.BestFitColumns()
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btn_export_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_export.Click
        Dim NOMBRERPT As String
        Try
            If gv_cons.RowCount > 0 Then
                NOMBRERPT = My.Computer.FileSystem.SpecialDirectories.Desktop & "\ReportePracticaEtto_" & lu_cPractica.Text.Trim & ".xls"
                gc_cons.ExportToXls(NOMBRERPT)
                If IO.File.Exists(NOMBRERPT) Then
                    Process.Start(NOMBRERPT)
                End If
            End If

        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub gv_cons_RowCellStyle(ByVal sender As System.Object, ByVal e As DevExpress.XtraGrid.Views.Grid.RowCellStyleEventArgs) Handles gv_cons.RowCellStyle
        Try
            If chk_listado.Checked = False Then
                If gv_cons.RowCount > 0 Then
                    If gv_cons.GetRowCellValue(e.RowHandle, "Fecha").ToString.Trim <> "" Then ' Asistio(GV_Attend.GetRowCellDisplayText(e.RowHandle, "No_Reloj")) <> "NA" Then
                        e.Appearance.BackColor = Color.LightGreen
                    End If
                End If
            End If
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub lu_cPractica_EditValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles lu_cPractica.EditValueChanged
        gc_cons.DataSource = Nothing
        chk_listado.Checked = False
    End Sub

    Private Sub RegistroEspecialToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles RegistroEspecialToolStripMenuItem.Click
        Dim rsel As Int16
        Try
            rsel = gv_rpt.FocusedRowHandle
            If gv_rpt.GetRowCellValue(rsel, "Asistio").ToString <> "NoAsistio" Then
                Exit Sub
            End If
            Dim frmRegEsp As New aaids_monitor_skill_special_reg
            frmRegEsp._Estacion = gv_rpt.GetRowCellValue(rsel, "station").ToString.Trim
            frmRegEsp._Practica = lu_practica.Text.Trim
            frmRegEsp._Noreloj = gv_rpt.GetRowCellValue(rsel, "Operator_no").ToString.Trim
            frmRegEsp._Operador = gv_rpt.GetRowCellValue(rsel, "Operator_nm").ToString.Trim
            frmRegEsp._Fecha = Today
            frmRegEsp._frecuencia = lbl_frecuencia.Text.Trim
            frmRegEsp._defecto = te_dft.Text
            frmRegEsp.ShowDialog()

            lu_practica_EditValueChanged(Nothing, Nothing)

        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub chk_listado_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs)

    End Sub

    Private Sub chk_listado_CheckedChanged_1(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles chk_listado.CheckedChanged
        If lu_cPractica.Text <> "" Then
            gc_cons.DataSource = Nothing
            gv_cons.Columns.Clear()
            Dim ds As DataSet
            If chk_listado.Checked Then
                chk_listado.BackColor = Color.PaleGreen
                sql = "[SP_AAIDS_SKILL_PRACTICES_LIST] '" & lu_cPractica.Text & "','" & cb_turno.Text & "' "
                ds = Consulta_Datos(sql, conexionERP)
                gc_cons.DataSource = ds.Tables(0)
            Else
                chk_listado.BackColor = Color.Transparent
            End If
        End If

    End Sub
End Class