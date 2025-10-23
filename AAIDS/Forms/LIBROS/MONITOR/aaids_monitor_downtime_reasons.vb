Public Class aaids_monitor_downtime_reasons 

    private sub CargaEstaciones
        dim ds_estac as dataset
        sql = "select TOP 1 'NA' AS Estacion FROM ERP_AAIDS_OPERATORS union all select distinct rtrim(Station) Estacion from ERP_AAIDS_OPERATORS where Line = '" & _var_monitor_lineMASTER & "' and Shift = '1'"
        ds_estac = Consulta_Datos(sql, conexionERP)
        lu_estacion.properties.datasource = ds_estac.tables(0)
         lu_estacion.properties.displaymember = "Estacion"
    End Sub

    Private Sub aaids_monitor_downtime_reasons_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Dim ds As New DataSet
        Dim check_box As New CheckBox
        Dim loc_x, loc_y, cont_check As Int32

        Try
            loc_x = 20
            loc_y = 20
            cont_check = 1
            sql = "SELECT Reason FROM ERP_AAIDS_DOWNTIME_REASONS WHERE rtrim(ltrim(Department)) = '" & _var_monitor_department & "'"
            ds = Consulta_Datos(sql, conexionERP)
            For i = 0 To ds.Tables(0).Rows.Count - 1
                check_box = New CheckBox
                check_box.Text = ds.Tables(0).Rows(i)(0).ToString.Trim
                check_box.Width = 232
                check_box.Location = New Point(loc_x, loc_y)
                GroupControl1.Controls.Add(check_box)
                loc_y += 20
                cont_check += 1
                If cont_check > 15 Then
                    loc_x += 235
                    loc_y = 20
                    cont_check = 1
                End If
            Next i
            CargaEstaciones
        Catch ex As Exception
            MessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub Btn_aceptar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Btn_aceptar.Click
        Try
            if lu_estacion.text.trim = "" then
                MessageBox.Show("Seleccione la estacion", "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                exit sub
            End If

            _var_downtime_station =  lu_estacion.text.trim
            Dim bandera As Boolean = False
            Dim ctrl As Control = Nothing

            sql = "delete ERP_AAIDS_DOWNTIME_TMP where line_c = '" & _var_monitor_lineMASTER & "'"
            Executa_Query(sql, conexionERP)
            For Each ctrl In GroupControl1.Controls
                If TypeOf (ctrl) Is CheckBox Then
                    Dim check As CheckBox = TryCast(ctrl, CheckBox)
                    If check.Checked Then
                        sql = String.Format("INSERT INTO ERP_AAIDS_DOWNTIME_TMP VALUES('{0}','{1}','{2}')", _var_monitor_lineMASTER, _var_monitor_department, ctrl.Text)
                        Executa_Query(sql, conexionERP)
                        bandera = True
                        _var_downtime_reasons = True
                    End If
                End If
            Next
            If bandera Then
                Close()
            Else
                MessageBox.Show("Debe seleccionar como minimo 1 razon de tiempo muerto", "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Information)
            End If
        Catch ex As Exception
            MessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub SimpleButton1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles SimpleButton1.Click
        _var_downtime_reasons = False
        Close()
    End Sub
End Class