Public Class frm_QA_AdministraTableros 
    Dim sql, _usuarioLog As String
    Dim ttlTab As Integer


    Private Sub COnsultaTablerosLinea()
        Dim ds As DataSet
        Try
            sql = "SELECT  Board_no Tablero, BoardStatus Activo, Crtd_User Usuario, convert(varchar(16),Crtd_datetime,120) FechaAct FROM     OTHERS_DYNA_BOARDNO_SETTINGS where line_c = '" & _var_monitor_line & "'"
            ds = Consulta_Datos(sql, conexionERP)
            gc_consulta.DataSource = ds.Tables(0)
            gv_consulta.Columns("Tablero").OptionsColumn.AllowEdit = False
            gv_consulta.Columns("Usuario").OptionsColumn.AllowEdit = False
            gv_consulta.Columns("FechaAct").OptionsColumn.AllowEdit = False


            gv_consulta.BestFitColumns()
            ttlTab = gv_consulta.RowCount
            lbl_total.Text = "Total tableros: " & ttlTab.ToString
        Catch ex As Exception
            Throw New Exception(ex.Message)
        End Try
    End Sub

    Private Sub frm_QA_AdministraTableros_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Try
            lbl_lin.Text = "Linea: " & _var_monitor_line & " - " & _var_monitor_line_nm
            COnsultaTablerosLinea()
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
   
    End Sub

    Private Sub btn_carga_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_carga.Click
        Try
            Me.Close()

        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btn_add_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_add.Click
        Try
            sql = "insert into OTHERS_DYNA_BOARDNO_SETTINGS values ('" & _var_monitor_line & "','" & ttlTab + 1 & "',1,'" & _usuarioLog & "',getdate()) "

            Executa_Query(sql, conexionERP)
            COnsultaTablerosLinea()
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btn_quit_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_quit.Click
        Try
            sql = "delete from  OTHERS_DYNA_BOARDNO_SETTINGS where line_c = '" & _var_monitor_line & "' and board_no = '" & ttlTab & "' "

            Executa_Query(sql, conexionERP)
            COnsultaTablerosLinea()
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub tb_pwd_KeyPress(ByVal sender As System.Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles tb_pwd.KeyPress
        Try
            If e.KeyChar = Chr(13) Then
                sql = "select User_id from ERP_AAIDS_USERS where User_Level  = 20  and Pass = '" & tb_pwd.Text.Trim & "'"
                _usuarioLog = Consulta_Dato(sql, conexionERP)
                If _usuarioLog = "" Then
                    DevExpress.XtraEditors.XtraMessageBox.Show("Clave incorrecta", "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Else
                    Panel1.Visible = False
                End If
                tb_pwd.Text = ""
            Else
                If e.KeyChar = Chr(27) Then
                    tb_pwd.Text = ""
                End If
            End If
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)

        End Try
    End Sub

    Private Sub gv_consulta_CellValueChanged(ByVal sender As System.Object, ByVal e As DevExpress.XtraGrid.Views.Base.CellValueChangedEventArgs) Handles gv_consulta.CellValueChanged
        Dim TABL, ColSel, rSEL As Int16
        Dim ESTAT As String
        Try
            Rsel = gv_consulta.FocusedRowHandle()
            ColSel = e.Column.ColumnHandle


            TABL = gv_consulta.GetRowCellValue(rSEL, "Tablero").ToString.Trim
            ESTAT = gv_consulta.GetRowCellValue(rSEL, "Activo").ToString.Trim

            If ESTAT.Trim = "0" Or ESTAT.Trim = "1" Then

                sql = "update OTHERS_DYNA_BOARDNO_SETTINGS set boardstatus = '" & ESTAT & "', crtd_Datetime = getdate(), crtd_user = '" & _usuarioLog & "' where line_c = '" & _var_monitor_line & "' and board_no = '" & TABL & "' "
                Executa_Query(sql, conexionERP)
                '
            Else
                DevExpress.XtraEditors.XtraMessageBox.Show("Solo se permite 0 para inactivo y 1 para activo, no se realizara el cambio", "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)

            End If
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub
End Class