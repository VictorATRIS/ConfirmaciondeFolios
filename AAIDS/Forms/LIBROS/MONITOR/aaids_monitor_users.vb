Public Class aaids_monitor_users 
    Dim sql As String

    Private Sub ConsultaUsuarios()
        Try
            Dim ds As DataSet

            sql = "select  Pass as NoReloj, User_name Nombre, case user_level when 1 then 'Lider' else 'Calidad' end Permisos  FROM         ERP_AAIDS_USERS where User_Level > 0 and User_Level <3"
            ds = Consulta_Datos(sql, conexionERP)
            GC_Attend.DataSource = ds.Tables(0)
            GV_Attend.BESTFITCOLUMNS()
            Btn_agregar.Enabled = False
            LBL_NOMBRE.TEXT = ""
            TB_EMPLEADO.TEXT = ""
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub


    Private Sub Btn_agregar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Btn_agregar.Click
        Try
            sql = "delete from ERP_AAIDS_USERS where user_id = '" & _var_monitor_line & "' and pass = '" & TB_empleado.Text & "'  "
            Executa_Query(sql, conexionERP)
            sql = "insert into  ERP_AAIDS_USERS values ('" & _var_monitor_line & "','" & TB_empleado.Text & "','" & LBL_NOMBRE.TEXT & "','" & CB_Fturno.SelectedIndex + 1 & "')  "
            Executa_Query(sql, conexionERP)
            ConsultaUsuarios()
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub aaids_monitor_users_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Try
            ConsultaUsuarios()

        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub TB_empleado_KeyPress(ByVal sender As System.Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles TB_empleado.KeyPress
        Try
            If e.KeyChar = Chr(13) Then
                sql = "select prettyname from erp_aaids_colabora where CB_CODIGO = '" & TB_empleado.Text & "'"
                Dim NOmbre As String
                NOmbre = Consulta_Dato(sql, conexionERP)
                If NOmbre.Trim = "" Then
                    Btn_agregar.Enabled = False
                    lbl_nombre.Text = ""
                Else
                    Btn_agregar.Enabled = True
                    lbl_nombre.Text = NOmbre
                End If
            End If
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btn_quit_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_quit.Click
        dim Noseleccion as string
        noseleccion = gv_attend.getrowcellvalue (gv_attend.focusedrowhandle,"NoReloj")
         if    DevExpress.XtraEditors.XtraMessageBox.Show("Desea eliminar el numero selecionado " & noseleccion, "AAIDS", MessageBoxButtons.yesno, MessageBoxIcon.question) =  Windows.Forms.DialogResult.Yes then
          sql = "delete from ERP_AAIDS_USERS where user_id = '" & _var_monitor_line & "' and pass = '" & NOSELECCION & "'  "
            Executa_Query(sql, conexionERP)
           CONSULTAUSUARIOS()
            end if
    End Sub

    Private Sub te_tnoreloj_KeyPress(ByVal sender As System.Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles te_tnoreloj.KeyPress

        Try
            If e.KeyChar = Chr(27) Then
                te_tnoreloj.Text = ""
                btn_tImportar.Enabled = False

                lbl_tNombre.Text = ""
            End If
            If e.KeyChar = Chr(13) Then
                sql = "select prettyname from erp_aaids_colabora where cb_codigo = '" & te_tnoreloj.Text & "'"
                lbl_tNombre.Text = Consulta_Dato(sql, conexionERP)

                If lbl_tNombre.Text = "" Then
                    If te_tnoreloj.Text > 0 Then
                        btn_tImportar.Enabled = True
                    End If
                Else
                    btn_tImportar.Enabled = False
                    DevExpress.XtraEditors.XtraMessageBox.Show("Ya existe en tabla colabora local", "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Warning)

                End If
            End If



        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btn_tImportar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_tImportar.Click
        Try
            sql = "sp_aaids_importa_colabora '" & te_tnoreloj.Text & "'"
            Executa_Query(sql, conexionERP)

            DevExpress.XtraEditors.XtraMessageBox.Show("Informacion importada", "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Information)
            te_tnoreloj.Text = ""
            btn_tImportar.Enabled = False
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub
End Class