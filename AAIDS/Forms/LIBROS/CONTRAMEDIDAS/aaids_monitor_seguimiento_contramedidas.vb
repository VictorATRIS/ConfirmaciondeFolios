Public Class aaids_monitor_seguimiento_contramedidas
    Dim sql As String
    Dim ds As New DataSet

    Private Sub aaids_monitor_seguimiento_contramedidas_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Try

            'Inicializa los date en la fecha actual en modulo de produccion
            de_ini.DateTime = DateTime.Now
            de_final.DateTime = DateTime.Now

            'Inicializa los date en la fecha actual en modulo de tiempo muerto
            de_inicio.DateTime = DateTime.Now
            de_fin.DateTime = DateTime.Now

            'Realiza la consulta de la tabla de produccion
            btn_buscar_Click(Nothing, Nothing)
            btn_consultar_Click(Nothing, Nothing)
            'sql = "select * from erp_aaids_produccion_analisis_ng order by Fecha_actualiza desc"
            'ds = Consulta_Datos(sql, conexionERP)

            'gc1.DataSource = Nothing
            'gc1.DataSource = ds.Tables(0)

            ''Cambio el formato de la columna para que muestre la fecha y hora
            'If gv1.Columns.Count > 0 Then
            '    For Each col As DevExpress.XtraGrid.Columns.GridColumn In gv1.Columns
            '        If col.FieldName = "Fecha" Or col.FieldName = "Fecha_actualiza" Then
            '            col.DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime
            '            col.DisplayFormat.FormatString = "yyyy/MM/dd HH:mm:ss.fff"
            '        End If
            '    Next
            'End If

            ''Realiza la consulta de la tabla de tiempo muerto
            'sql = "select * from erp_aaids_downtime_analisis_ng order by Fecha_actualiza desc"
            'ds = Consulta_Datos(sql, conexionERP)

            'gc2.DataSource = Nothing
            'gc2.DataSource = ds.Tables(0)

            ''Cambio el formato de la columna para que muestre la fecha y hora
            'If gv2.Columns.Count > 0 Then
            '    For Each col As DevExpress.XtraGrid.Columns.GridColumn In gv2.Columns
            '        If col.FieldName = "Down_time_start" Or col.FieldName = "Fecha_actualiza" Then
            '            col.DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime
            '            col.DisplayFormat.FormatString = "yyyy/MM/dd HH:mm:ss.fff"
            '        End If
            '    Next
            'End If
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub ComentariosToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ComentariosToolStripMenuItem.Click
        Try
            Dim Form As New aaids_monitor_comments_downtime
            Form.StartPosition = FormStartPosition.CenterScreen

            Form.txt_inicio.Text = Convert.ToDateTime(gv2.GetRowCellValue(gv2.FocusedRowHandle, gv2.Columns(0).FieldName)).ToString("yyyy/MM/dd HH:mm:ss.fff")
            Form.txt_linea.Text = gv2.GetRowCellValue(gv2.FocusedRowHandle, gv2.Columns(1).FieldName)
            Form.txt_motivo.Text = gv2.GetRowCellValue(gv2.FocusedRowHandle, gv2.Columns(2).FieldName)
            Form.me_contramedida.Text = gv2.GetRowCellValue(gv2.FocusedRowHandle, gv2.Columns(3).FieldName)
            Form.txt_responsable.Text = gv2.GetRowCellValue(gv2.FocusedRowHandle, gv2.Columns(4).FieldName)
            Form.cb_estatus.Text = gv2.GetRowCellValue(gv2.FocusedRowHandle, gv2.Columns(5).FieldName).ToString() & "%"
            Form.fecha_Actualiza(Convert.ToDateTime(gv2.GetRowCellValue(gv2.FocusedRowHandle, gv2.Columns(8).FieldName)).ToString("yyyy/MM/dd HH:mm:ss.fff"))

            Dim efectividad As String = gv2.GetRowCellValue(gv2.FocusedRowHandle, gv2.Columns(6).FieldName)
            If efectividad = 0 Then
                Form.cb_efectividad.Text = "NO"
            Else
                Form.cb_efectividad.Text = "SI"
            End If

            Form.ShowDialog()

            'Realiza la consulta de la tabla de tiempo muerto
            btn_buscar_Click(Nothing, Nothing)
            'sql = "select * from erp_aaids_downtime_analisis_ng order by Fecha_actualiza desc"
            'ds = Consulta_Datos(sql, conexionERP)

            'gc2.DataSource = Nothing
            'gc2.DataSource = ds.Tables(0)

        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btn_buscar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_buscar.Click
        Try
            sql = "select * from erp_aaids_downtime_analisis_ng WHERE convert(date,Fecha_actualiza,101) BETWEEN '" & de_inicio.Text & "' AND '" & de_fin.Text & "'   order by Fecha_actualiza desc"
            ds = Consulta_Datos(sql, conexionERP)

            gc2.DataSource = Nothing
            gc2.DataSource = ds.Tables(0)

            'Cambio el formato de la columna para que muestre la fecha y hora
            If gv2.Columns.Count > 0 Then
                For Each col As DevExpress.XtraGrid.Columns.GridColumn In gv2.Columns
                    If col.FieldName = "Down_time_start" Or col.FieldName = "Fecha_actualiza" Then
                        col.DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime
                        col.DisplayFormat.FormatString = "yyyy/MM/dd HH:mm:ss.fff"
                    End If
                Next
            End If
            gv2.BestFitColumns()
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btn_consultar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_consultar.Click
        Try
            sql = "select * from erp_aaids_produccion_analisis_ng WHERE convert(date,Fecha_actualiza,101) BETWEEN '" & de_ini.Text & "' AND '" & de_final.Text & "' order by Fecha_actualiza desc"
            ds = Consulta_Datos(sql, conexionERP)

            gc1.DataSource = Nothing
            gc1.DataSource = ds.Tables(0)

            'Cambio el formato de la columna para que muestre la fecha y hora
            If gv1.Columns.Count > 0 Then
                For Each col As DevExpress.XtraGrid.Columns.GridColumn In gv1.Columns
                    If col.FieldName = "Fecha" Or col.FieldName = "Fecha_actualiza" Then
                        col.DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime
                        col.DisplayFormat.FormatString = "yyyy/MM/dd HH:mm:ss.fff"
                    End If
                Next
            End If
            gv1.BestFitColumns()
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub ComentariosToolStripMenuItem1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ComentariosToolStripMenuItem1.Click
        Try
            Dim Form As New aaids_monitor_comments
            Form.StartPosition = FormStartPosition.CenterScreen

            Form.asignarFechaActual(gv1.GetRowCellValue(gv1.FocusedRowHandle, gv1.Columns(0).FieldName).ToString())
            Form.txt_meta.Text = gv1.GetRowCellValue(gv1.FocusedRowHandle, gv1.Columns(2).FieldName)
            Form.txt_produccion.Text = gv1.GetRowCellValue(gv1.FocusedRowHandle, gv1.Columns(3).FieldName)
            Form.txt_diferencia.Text = gv1.GetRowCellValue(gv1.FocusedRowHandle, gv1.Columns(4).FieldName)
            Form.fechaUp(Convert.ToDateTime(gv1.GetRowCellValue(gv1.FocusedRowHandle, gv1.Columns(11).FieldName)).ToString("yyyy/MM/dd HH:mm:ss.fff"))

            Form.me_detalle.Text = gv1.GetRowCellValue(gv1.FocusedRowHandle, "Detalle").ToString
            Form.me_contramedida.Text = gv1.GetRowCellValue(gv1.FocusedRowHandle, "Contramedidas").ToString
            Form.LookUp_depto.EditValue = gv1.GetRowCellValue(gv1.FocusedRowHandle, "Responsable").ToString.Trim
            Form.cb_estatus.Text = gv1.GetRowCellValue(gv1.FocusedRowHandle, "Estatus").ToString & "%"
            Form.cb_efectividad.Text = gv1.GetRowCellValue(gv1.FocusedRowHandle, "Efectividad").ToString


            Form.txt_metaAcum.Hide()
            Form.txt_defectos.Hide()
            Form.txt_tiempo.Hide()
            Form.lbl_metaAcumulada.Hide()
            Form.lbl_defectos.Hide()
            Form.lbl_tiempo.Hide()

            Form.ShowDialog()

            'Realiza la consulta de la tabla de produccion
            btn_consultar_Click(Nothing, Nothing)
            'sql = "select * from erp_aaids_produccion_analisis_ng order by Fecha_actualiza desc"
            'ds = Consulta_Datos(sql, conexionERP)
            'gc1.DataSource = Nothing
            'gc1.DataSource = ds.Tables(0)
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub Button2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button2.Click
        Dim nmArchivo As String
        Try
            nmArchivo = My.Computer.FileSystem.SpecialDirectories.Desktop & "\ReporteSeguimientoTMMuerto.xls"
            gc2.ExportToXls(nmArchivo)
            Process.Start(nmArchivo)

        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        Dim nmArchivo As String
        Try
            nmArchivo = My.Computer.FileSystem.SpecialDirectories.Desktop & "\ReporteSeguimientoProduccion.xls"
            gc1.ExportToXls(nmArchivo)
            Process.Start(nmArchivo)

        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub
End Class