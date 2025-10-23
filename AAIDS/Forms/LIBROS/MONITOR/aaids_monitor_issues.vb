Imports DevExpress.XtraEditors.Repository
Imports System.Text
Imports System.Web.Mail
Imports System.Reflection
Imports System.ServiceProcess

Public Class aaids_monitor_issues
    Dim sql As String

    Private Sub aaids_monitor_issues_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Try
            CargaAnormalidades()
            CargaDepartamentos()
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Public Sub CargaAnormalidades()
        Dim ds As New DataSet
        Dim Repository As New DevExpress.XtraEditors.Repository.RepositoryItemMemoEdit
        sql = "select  cast(null as image)as Imagen, Id, rtrim(ltrim(Employee)) as Supervisor, Area, type as Tipo, rtrim(ltrim(Department)) as Depto, Issue as Problema, " & _
               "countermeasure as Contramedida, Prom_datetime as FPromesa, crtd_datetime as FCaptura " & _
               "from erp_aaids_issues where line_c = '" & _var_monitor_line & "' and status in ('1', '2')"
        ds = Consulta_Datos(sql, conexionERP)
        GridControl1.DataSource = ds.Tables(0)
        GridView1.Columns(6).ColumnEdit = Repository
        GridView1.Columns(7).ColumnEdit = Repository
        GridView1.Columns(0).Width = 25
        GridView1.Columns(1).Width = 25
        GridView1.Columns(2).Width = 80
        GridView1.Columns(3).Width = 80
        GridView1.Columns(4).Width = 80
        GridView1.Columns(5).Width = 80
        GridView1.Columns(6).Width = 300
        GridView1.Columns(7).Width = 300
        GridView1.Columns(8).Width = 80
        GridView1.Columns(9).Width = 80
    End Sub

    Public Sub CargaDepartamentos()
        Dim ds As New DataSet
        sql = "select rtrim(ltrim(department))as Depto from ERP_AAIDS_ISSUES_EMAIL order by department"
        ds = Consulta_Datos(sql, conexionERP)
        LookUp_depto.Properties.DisplayMember = "Depto"
        LookUp_depto.Properties.DataSource = ds.Tables(0)
    End Sub

    Private Sub GridView1_CustomDrawCell(ByVal sender As System.Object, ByVal e As DevExpress.XtraGrid.Views.Base.RowCellCustomDrawEventArgs) Handles GridView1.CustomDrawCell

        Dim imageStream = My.Resources.task
        If e.Column.ColumnHandle = 0 Then
            'e.Graphics.DrawImage(System.Drawing.Image.FromStream(imageStream), e.Bounds)
            e.Graphics.DrawImage(My.Resources.task, e.Bounds)
            'If e.CellValue.Condition = "XXXX" Then
            e.Graphics.DrawRectangle(e.Cache.GetPen(Color.Red), e.Bounds)
            ' End If

            'e.DisplayText = Text
            Dim r As Rectangle = e.Bounds
            Dim w As New Rectangle(r.X, r.Y - 5, r.Width, r.Height)
            'Draw the cell value
            e.Appearance.DrawString(e.Cache, e.DisplayText, w)
            e.Bounds.Inflate(-2, -2)
        End If
    End Sub

    Private Sub Btn_aceptar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Btn_aceptar.Click
        Try
            Cursor = Cursors.WaitCursor
            sql = "insert into erp_aaids_issues values('" & _var_monitor_line & "','" & TB_supervisor.Text & "','" & CB_area.Text.Trim & "','" & _
            CB_tipo.Text.Trim & "','" & LookUp_depto.Text.Trim & "','" & MemoEdit1.Text & "','1',null,null,null, getdate())"
            Executa_Query(sql, conexionERP)
            EnviaEmail()
            CargaAnormalidades()
            TB_supervisor.Text = ""
            Lbl_nombre.Text = ""
            MemoEdit1.Text = ""
            LookUp_depto.Text = ""
            Cursor = Cursors.Default
        Catch ex As Exception
            Cursor = Cursors.Default
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub TB_supervisor_KeyPress(ByVal sender As System.Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles TB_supervisor.KeyPress
        Dim ds As New DataSet
        Try
            If e.KeyChar = Chr(13) Then
                If TB_supervisor.Text.Substring(TB_supervisor.Text.Length - 1, 1) = "A" Then
                    TB_supervisor.Text = TB_supervisor.Text.Substring(0, TB_supervisor.Text.Length - 1)
                Else
                    If IsNumeric(TB_supervisor.Text) = False Then
                        DevExpress.XtraEditors.XtraMessageBox.Show("El numero de empleado es incorrecto", "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
                        TB_supervisor.Text = ""
                        Lbl_nombre.Text = ""
                        Exit Sub
                    Else
                        TB_supervisor.Text = Convert.ToInt32(TB_supervisor.Text)
                    End If
                End If                
                sql = "select prettyname from erp_aaids_colabora where cb_codigo = '" & TB_supervisor.Text & "' and cb_activo = 'S'"
                ds = Consulta_Datos(sql, conexionERP)
                If ds.Tables(0).Rows.Count <= 0 Then
                    DevExpress.XtraEditors.XtraMessageBox.Show("El empleado no existe o no esta activo", "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    TB_supervisor.Text = ""
                    Lbl_nombre.Text = ""
                    Exit Sub
                Else
                    Lbl_nombre.Text = ds.Tables(0).Rows(0)(0).ToString.Trim
                End If
            End If
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Public Sub EnviaEmail()
        Dim destinatarios As String = Consulta_Dato("select emails from  ERP_AAIDS_ISSUES_EMAIL where department = '" & LookUp_depto.Text.Trim & "'", conexionERP)
        Dim linea_nm As String = Consulta_Dato("select line_nm from line_mst where line_c = '" & _var_monitor_line & "'", conexionGACS)
        Dim sb As New StringBuilder
        Dim mailMsg As New MailMessage


        sb.Append("Linea: " & linea_nm)
        sb.Append(vbCrLf)
        sb.Append("Departamento: " & LookUp_depto.Text.Trim)
        sb.Append(vbCrLf)
        sb.Append("Descripcion del problema: " & MemoEdit1.Text)
        sb.Append(vbCrLf)
        With mailMsg
            .From = "NotificacionesEnsamble@sewsus.com.mx"
            .To = destinatarios
            .Subject = "Anormalidades en linea"
            .Body = sb.ToString
        End With
        Try
            SmtpMail.SmtpServer = "172.30.75.10"
            SmtpMail.Send(mailMsg)
            Cursor = Cursors.Default
            DevExpress.XtraEditors.XtraMessageBox.Show("Defecto capturado satisfactoriamente", "Estatus del Envio", MessageBoxButtons.OK, MessageBoxIcon.Information)
        Catch exp As Exception
            Cursor = Cursors.Default
            DevExpress.XtraEditors.XtraMessageBox.Show(exp.Message, Text, MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub BarButtonItem1_ItemClick(ByVal sender As System.Object, ByVal e As DevExpress.XtraBars.ItemClickEventArgs) Handles BarButtonItem1.ItemClick
        Dim forma As New aaids_monitor_issues_countermeasure
        forma.ShowDialog()
        CargaAnormalidades()
    End Sub

    Private Sub BarButtonItem2_ItemClick(ByVal sender As System.Object, ByVal e As DevExpress.XtraBars.ItemClickEventArgs) Handles BarButtonItem2.ItemClick
        Dim forma As New aaids_monitor_issues_login
        Dim id As Int32
        Dim problema As String
        Try
            forma.ShowDialog()
            If _var_monitor_issues_login Then
                id = GridView1.GetRowCellValue(GridView1.FocusedRowHandle, "Id").ToString.Trim
                problema = GridView1.GetRowCellValue(GridView1.FocusedRowHandle, "Problema").ToString.Trim
                If DevExpress.XtraEditors.XtraMessageBox.Show("Desea liberar el problema: " & problema, "AAIDS", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = Windows.Forms.DialogResult.Yes Then
                    sql = "update erp_aaids_issues set status = '0',rel_datetime = getdate()  where id = " & id
                    Executa_Query(sql, conexionERP)
                    CargaAnormalidades()
                End If
            End If
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, Text, MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
        
    End Sub
End Class