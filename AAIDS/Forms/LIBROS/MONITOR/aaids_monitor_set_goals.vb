Public Class aaids_monitor_set_goals
    Dim sql As String

    Private Sub aaids_monitor_set_goals_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Try
            TB_linea.Text = _var_monitor_line
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Public Sub ConsultaMetas()
        Dim ds As New DataSet
        sql = "select start_hour as H_inicio, end_hour as H_fin, minutes as Minutos, time_shift as Tpo_ciclo " & _
                "from ERP_AAIDS_PRODUCTION_HOURS_TARGET where line_c = '" & TB_linea.Text & "' and shift = '" & CB_turno.Text & "'"
        ds = Consulta_Datos(sql, conexionERP)
        If ds.Tables(0).Rows.Count > 0 Then
            GridControl1.DataSource = Nothing
            GridControl1.DataSource = ds.Tables(0)
        Else
            If DevExpress.XtraEditors.XtraMessageBox.Show("No se encontro el numero de linea, desea generar los datos de inicio", "AAIDS", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = Windows.Forms.DialogResult.No Then
                TB_linea.Text = ""
                Exit Sub
            End If
            sql = "insert into ERP_AAIDS_PRODUCTION_HOURS_TARGET values('" & TB_linea.Text & "','7:00', '8:00', '1', '0', '0')"
            Executa_Query(sql, conexionERP)
            sql = "insert into ERP_AAIDS_PRODUCTION_HOURS_TARGET values('" & TB_linea.Text & "','8:00', '9:00', '1', '0', '0')"
            Executa_Query(sql, conexionERP)
            sql = "insert into ERP_AAIDS_PRODUCTION_HOURS_TARGET values('" & TB_linea.Text & "','9:00', '10:00', '1', '0', '0')"
            Executa_Query(sql, conexionERP)
            sql = "insert into ERP_AAIDS_PRODUCTION_HOURS_TARGET values('" & TB_linea.Text & "','10:00', '11:00', '1', '0', '0')"
            Executa_Query(sql, conexionERP)
            sql = "insert into ERP_AAIDS_PRODUCTION_HOURS_TARGET values('" & TB_linea.Text & "','11:00', '12:00', '1', '0', '0')"
            Executa_Query(sql, conexionERP)
            sql = "insert into ERP_AAIDS_PRODUCTION_HOURS_TARGET values('" & TB_linea.Text & "','12:00', '13:00', '1', '0', '0')"
            Executa_Query(sql, conexionERP)
            sql = "insert into ERP_AAIDS_PRODUCTION_HOURS_TARGET values('" & TB_linea.Text & "','13:00', '14:00', '1', '0', '0')"
            Executa_Query(sql, conexionERP)
            sql = "insert into ERP_AAIDS_PRODUCTION_HOURS_TARGET values('" & TB_linea.Text & "','14:00', '15:00', '1', '0', '0')"
            Executa_Query(sql, conexionERP)
            sql = "insert into ERP_AAIDS_PRODUCTION_HOURS_TARGET values('" & TB_linea.Text & "','15:00', '16:30', '1', '0', '0')"
            Executa_Query(sql, conexionERP)

            sql = "insert into ERP_AAIDS_PRODUCTION_HOURS_TARGET values('" & TB_linea.Text & "','16:30', '17:30', '2', '0', '0')"
            Executa_Query(sql, conexionERP)
            sql = "insert into ERP_AAIDS_PRODUCTION_HOURS_TARGET values('" & TB_linea.Text & "','17:30', '18:30', '2', '0', '0')"
            Executa_Query(sql, conexionERP)
            sql = "insert into ERP_AAIDS_PRODUCTION_HOURS_TARGET values('" & TB_linea.Text & "','18:30', '19:30', '2', '0', '0')"
            Executa_Query(sql, conexionERP)
            sql = "insert into ERP_AAIDS_PRODUCTION_HOURS_TARGET values('" & TB_linea.Text & "','19:30', '20:30', '2', '0', '0')"
            Executa_Query(sql, conexionERP)
            sql = "insert into ERP_AAIDS_PRODUCTION_HOURS_TARGET values('" & TB_linea.Text & "','20:30', '21:30', '2', '0', '0')"
            Executa_Query(sql, conexionERP)
            sql = "insert into ERP_AAIDS_PRODUCTION_HOURS_TARGET values('" & TB_linea.Text & "','21:30', '22:30', '2', '0', '0')"
            Executa_Query(sql, conexionERP)
            sql = "insert into ERP_AAIDS_PRODUCTION_HOURS_TARGET values('" & TB_linea.Text & "','22:30', '23:30', '2', '0', '0')"
            Executa_Query(sql, conexionERP)
            sql = "insert into ERP_AAIDS_PRODUCTION_HOURS_TARGET values('" & TB_linea.Text & "','23:30', '00:30', '2', '0', '0')"
            Executa_Query(sql, conexionERP)
            sql = "insert into ERP_AAIDS_PRODUCTION_HOURS_TARGET values('" & TB_linea.Text & "','00:30', '01:30', '2', '0', '0')"
            Executa_Query(sql, conexionERP)

            ds = New DataSet
            sql = "select start_hour as H_inicio, end_hour as H_fin, minutes as Minutos, time_shift as Tpo_ciclo " & _
                "from ERP_AAIDS_PRODUCTION_HOURS_TARGET where line_c = '" & TB_linea.Text & "' and shift = '" & CB_turno.Text.Trim & "'"
            ds = Consulta_Datos(sql, conexionERP)
            GridControl1.DataSource = Nothing
            GridControl1.DataSource = ds.Tables(0)
        End If
    End Sub

    Private Sub Btn_guardar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Btn_guardar.Click
        Dim minutos, tpo_ciclo As Int32
        Dim h_inicio, h_final As String
        Try
            If DevExpress.XtraEditors.XtraMessageBox.Show("Desea actualizar las metas de la linea " & TB_linea.Text, "AAIDS", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = Windows.Forms.DialogResult.Yes Then
                For i = 0 To GridView1.RowCount - 1
                    h_inicio = GridView1.GetRowCellValue(i, "H_inicio").ToString.Trim
                    h_final = GridView1.GetRowCellValue(i, "H_fin").ToString.Trim
                    minutos = GridView1.GetRowCellValue(i, "Minutos").ToString.Trim
                    tpo_ciclo = GridView1.GetRowCellValue(i, "Tpo_ciclo").ToString.Trim
                    sql = "update ERP_AAIDS_PRODUCTION_HOURS_TARGET set minutes = " & minutos & ",time_shift = " & tpo_ciclo & " " & _
                        "where line_c = '" & TB_linea.Text & "' and shift = '" & CB_turno.Text.Trim & "' and start_hour = '" & h_inicio & "' and end_hour = '" & h_final & "'"
                    Executa_Query(sql, conexionERP)
                Next i
                DevExpress.XtraEditors.XtraMessageBox.Show("Actualizacion exitosa", "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Information)
            End If
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub GridView1_ValidateRow(ByVal sender As Object, ByVal e As DevExpress.XtraGrid.Views.Base.ValidateRowEventArgs) Handles GridView1.ValidateRow
        If GridView1.FocusedColumn.ColumnHandle <= 1 Then
            GridView1.CancelUpdateCurrentRow()
        End If
    End Sub

    Private Sub GridView1_CellValueChanged(ByVal sender As System.Object, ByVal e As DevExpress.XtraGrid.Views.Base.CellValueChangedEventArgs) Handles GridView1.CellValueChanged
        If GridView1.FocusedColumn.ColumnHandle <= 1 Then
            GridView1.CancelUpdateCurrentRow()
        End If
    End Sub

    'Private Sub aaids_monitor_set_goals_FormClosing(ByVal sender As System.Object, ByVal e As System.Windows.Forms.FormClosingEventArgs) Handles MyBase.FormClosing
    '    Try
    '        If sender.GetType.ToString.Equals("AAIDS.aaids_monitor_set_goals") Then
    '            If DevExpress.XtraEditors.XtraMessageBox.Show("Realmente desea salir, no se guardaran los cambios", "AAIDS", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = Windows.Forms.DialogResult.No Then
    '                e.Cancel = True
    '            End If
    '        End If
    '    Catch ex As Exception
    '        DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
    '    End Try
    'End Sub

    Private Sub Btn_consultar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Btn_consultar.Click
        Try
            If TB_linea.Text.Length <= 0 Then
                DevExpress.XtraEditors.XtraMessageBox.Show("Favor de introducir el numero de linea", "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Exit Sub
            End If
            ConsultaMetas()
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub
End Class