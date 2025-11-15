Public Class aaids_monitor_issues_countermeasure 

    Private Sub aaids_monitor_issues_countermeasure_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Try
            CargaDepartamentos()
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Public Sub CargaDepartamentos()
        Dim ds As New DataSet
        sql = "select rtrim(ltrim(department))as Depto from ERP_AAIDS_ISSUES_EMAIL order by department"
        ds = Consulta_Datos(sql, conexionERP)
        LookUp_depto.Properties.DisplayMember = "Depto"
        LookUp_depto.Properties.DataSource = ds.Tables(0)
    End Sub

    Private Sub LookUp_depto_EditValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles LookUp_depto.EditValueChanged
        Try
            CargaAnormalidades()
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Public Sub CargaAnormalidades()
        Dim ds As New DataSet
        sql = "select  Id, rtrim(ltrim(Employee)) as Supervisor, Area, type as Tipo, Issue as Problema, countermeasure as Contramedida, prom_datetime as FPromesa, crtd_datetime as FCaptura " & _
               "from erp_aaids_issues where line_c = '" & _var_monitor_line & "' and status in ('1','2') and department = '" & LookUp_depto.Text.Trim & "' "
        ds = Consulta_Datos(sql, conexionERP)
        GridControl1.DataSource = ds.Tables(0)
        GridView1.Columns(0).Width = 25
        GridView1.Columns(1).Width = 80
        GridView1.Columns(2).Width = 80
        GridView1.Columns(3).Width = 80
        GridView1.Columns(4).Width = 300
        GridView1.Columns(5).Width = 300
        GridView1.Columns(6).Width = 80
        GridView1.Columns(7).Width = 80
    End Sub

    Private Sub Btn_guardar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Btn_guardar.Click
        Dim registro As Int32 = GridView1.FocusedRowHandle
        Dim id As Int32 = GridView1.GetRowCellValue(registro, "Id")
        Try
            If registro < 0 Then
                DevExpress.XtraEditors.XtraMessageBox.Show("Debe de seleccionar una anormalidad a contestar", "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Exit Sub
            End If
            If Date_fecha_promesa.Text.Length <= 0 Then
                DevExpress.XtraEditors.XtraMessageBox.Show("Debe de seleccionar una fecha promesa para resolver el problema", "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Exit Sub
            End If
            If MemoEdit1.Text.Length <= 0 Then
                DevExpress.XtraEditors.XtraMessageBox.Show("Debe de teclear una contramedida para la anormalidad reportada", "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Exit Sub
            End If
            If DevExpress.XtraEditors.XtraMessageBox.Show("Desea actualizar la contramedida de la anormalidad con folio " & id, "AAIDS", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = Windows.Forms.DialogResult.Yes Then
                sql = "update erp_aaids_issues set status = '2',countermeasure = '" & MemoEdit1.Text.Trim & "',prom_datetime = '" & Date_fecha_promesa.DateTime.ToShortDateString & "' " & _
                "where id = '" & id & "'"
                Executa_Query(sql, conexionERP)
            End If
            DevExpress.XtraEditors.XtraMessageBox.Show("Registro actualizado", "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Information)
            CargaAnormalidades()
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub
End Class