Public Class aaids_production_detail 
    Dim sql, _revision, _tpo_turno As String

    Private Sub aaids_production_detail_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Dim ds As New DataSet
        Try
            Cursor = Cursors.WaitCursor
            CargaProdHora()
            Cursor = Cursors.Default
        Catch ex As Exception
            Cursor = Cursors.Default
            MessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Public Sub CargaProdHora()
        Dim ds, ds_meta As New DataSet
        Dim prod, defectos As Int32
        Dim tpomuerto As Decimal
        Dim fecha As DateTime
        Dim turno As String = DeterminaTurno()
        If turno = "1" Then
            sql = "SP_AAIDS_MONITOR_PROD_BYHOUR_1SHIFT '" & _var_production_line & "'"
            _tpo_turno = Consulta_Dato("select top 1 time_shift from  ERP_AAIDS_PRODUCTION_HOURS_TARGET where line_c = '" & _var_production_line & "' and shift = '1'", conexionPlanta)
        Else
            If turno = "2" Then
                sql = "SP_AAIDS_MONITOR_PROD_BYHOUR_2SHIFT '" & _var_production_line & "'"
                _tpo_turno = Consulta_Dato("select top 1 time_shift from  ERP_AAIDS_PRODUCTION_HOURS_TARGET where line_c = '" & _var_production_line & "' and shift = '2'", conexionPlanta)
            Else
                sql = "SP_AAIDS_MONITOR_PROD_BYHOUR_3SHIFT '" & _var_production_line & "'"
            End If
        End If
        ds = Consulta_Datos(sql, conexionPlanta)
        GridControl1.DataSource = Nothing
        GridView1.Columns.Clear()
        GridControl1.DataSource = ds.Tables(0)
        GridView1.Columns("TpoMuerto").DisplayFormat.FormatType = DevExpress.Utils.FormatType.Custom
        GridView1.Columns("TpoMuerto").DisplayFormat.FormatString = "###.##"
        GridView1.AddNewRow()
        GridView1.AddNewRow()
        For i = 0 To ds.Tables(0).Rows.Count - 3           
            prod += Convert.ToInt32(GridView1.GetRowCellValue(i, "Produccion").ToString)
            defectos += Convert.ToInt32(GridView1.GetRowCellValue(i, "Defectos").ToString)
            tpomuerto += Convert.ToDecimal(GridView1.GetRowCellValue(i, "TpoMuerto").ToString)
        Next i
        GridView1.SetRowCellValue(9, "Hora", "Total:")
        GridView1.SetRowCellValue(9, "Produccion", prod)
        GridView1.SetRowCellValue(9, "Defectos", defectos)
        GridView1.SetRowCellValue(9, "TpoMuerto", tpomuerto)
        ConsultaRevision()
        fecha = Consulta_Dato("select getdate()", conexionERP)
        If turno = "1" Then
            sql = "SP_AAIDS_MONITOR_PRODUCTION_1SHIFT '" & _revision & "','" & _var_production_line & "','" & _var_production_plant & "','" & fecha.ToShortDateString & "'"
        Else
            sql = "SP_AAIDS_MONITOR_PRODUCTION_2SHIFT  '" & _revision & "','" & _var_production_line & "','" & _var_production_plant & "','" & fecha.ToShortDateString & "','" & turno & "'"
        End If
        ds_meta = Consulta_Datos(sql, conexionPlanta)
        If ds_meta.Tables(0).Rows.Count > 0 Then
            MuestraMetaxHora(ds_meta.Tables(0).Rows(0)("Porc_meta").ToString)
        End If
        GridView1.BestFitColumns()
    End Sub

    Public Sub MuestraMetaxHora(ByVal meta As Int32)
        Dim minutos, t_ciclo, suma_meta As Int32
        For i = 0 To GridView1.RowCount - 2
            minutos = GridView1.GetRowCellValue(i, "Meta").ToString
            t_ciclo = _tpo_turno / meta
            GridView1.SetRowCellValue(i, "Meta", minutos / t_ciclo)
            suma_meta += minutos / t_ciclo
        Next i
        GridView1.SetRowCellValue(GridView1.RowCount - 1, "Meta", suma_meta)
    End Sub

    Public Sub ConsultaRevision()
        sql = "select revision from erp_ctrl_plan_rev where active = '1'"
        _revision = Consulta_Dato(sql, conexionPlanta)
    End Sub
End Class