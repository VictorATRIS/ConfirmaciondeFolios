Public Class aaids_monitor_layout_admin_pass 
    Dim sql, usuario, _Cod_Linea_Sel  As String
    Dim NoForm As Int16
    Public _EstacionSel as string

    Sub New(ByVal Form_Abrir As Int16, ByVal LineaSel As String)

        InitializeComponent() 'es necesario que lleve esta linea
        NoForm = Form_Abrir
        _Cod_Linea_Sel = LIneaSel
    End Sub

    Private Sub Usuario_valido()
        Dim ds As DataSet
        Try
            Select Case NoForm
                Case 0, 1 'AGREGAR ASISTENCIA - SUPERVISOR, GERENTE O PROCESOS
                    sql = "select user_id from ERP_AAIDS_USERS where  pass = '" & te_Pass.Text & "' AND USER_LEVEL < 3 "

                Case 2 'CONFIRMAR PUNTO DE CAMBIO - SOLO ENCARGADOS DE CALIDAD
                    sql = "select user_id from ERP_AAIDS_USERS where  pass = '" & te_Pass.Text & "' AND USER_LEVEL =2 "
                Case 3 'ADMINISTRAR LAYOUT - TODOS
                    sql = "select user_id from ERP_AAIDS_USERS where  pass = '" & te_Pass.Text & "'  "
                Case 4
                    sql = "select user_id from ERP_AAIDS_USERS where  pass = '" & te_Pass.Text & "' AND USER_LEVEL =0 "
                Case 5
                    sql = "select user_id from ERP_AAIDS_USERS where  pass = '" & te_Pass.Text & "' AND USER_LEVEL =0 "
                Case 20
                    sql = "select user_id from ERP_AAIDS_USERS where  pass = '" & te_Pass.Text & "' AND USER_LEVEL =30 "

                Case 100, 101
                    sql = "select user_id from ERP_AAIDS_USERS where  pass = '" & te_Pass.Text & "' AND USER_LEVEL =100 "

            End Select

            ds = Consulta_Datos(sql, conexionERP)
            If ds.Tables(0).Rows.Count > 0 Then
                usuario = ds.Tables(0).Rows(0)(0).ToString
                _var_monitor_admin_usr = True

                If NoForm = 1 Then 'para trabajar sin estacion
                    Dim form2 As New aaids_monitor_layout_admin_station(usuario, _Cod_Linea_Sel)
                    form2.ShowDialog()
                End If
                If NoForm = 2 Then ' para confirmar punto de cambio
                    If _var_flag_form = True Then
                        Dim form2 As New aaids_monitor_confirm_folios()
                        form2.ShowDialog()
                        Close()
                    Else
                        Dim form2 As New aaids_monitor_change_point_confirm(usuario, _Cod_Linea_Sel)
                        form2.EstacionSeleccionada = _EstacionSel
                        form2.ShowDialog()
                    End If
                End If
                If NoForm = 3 Then ' para administrar layout
                    Dim form2 As New aaids_monitor_layout_line(_Cod_Linea_Sel)
                    form2.ShowDialog()
                End If
                If NoForm = 4 Then ' para administrar layout
                    Dim form2 As New aaids_monitor_users()
                    form2.ShowDialog()
                End If
                If NoForm = 5 Then ' para administrar metas
                    Dim forma As New aaids_monitor_set_target_by_hour
                    forma.ShowDialog()

                End If
                If NoForm = 20 Then
                    Dim forma As New aaids_monitor_set_target_by_hour
                    forma.ShowDialog()
                End If

                If NoForm = 100 Then ' para administrar metas
                    Dim forma As New aaids_monitor_elimina_anormalidades
                    var_adm_usr_abnormal = usuario
                    forma.ShowDialog()

                End If
                If NoForm = 101 Then ' para administrar metas
                    Dim forma As New aaids_monitor_cambia_rango
                    var_adm_usr_abnormal = usuario
                    forma.ShowDialog()

                End If

            Else
                DevExpress.XtraEditors.XtraMessageBox.Show("Usuario incorrecto", "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
                _var_monitor_admin_usr = False

            End If
            Timer1.Enabled = False
            te_Pass.Text = ""

        Catch ex As Exception
            Throw New Exception(ex.Message)
        End Try
    End Sub

  

    Private Sub te_Pass_KeyPress(ByVal sender As System.Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles te_Pass.KeyPress
        Try
            If e.KeyChar = Chr(13) Then
                If te_Pass.Text.Length > 0 Then
                    If te_Pass.Text.Substring(0, 1) = "0" And te_Pass.Text.ToUpper.Substring(te_Pass.Text.Length - 1, 1) = "A" Then
                        te_Pass.Text = te_Pass.Text.ToUpper().Replace("A", "")
                        te_Pass.Text = Convert.ToInt64(te_Pass.Text)
                    End If
                    Usuario_valido()

                Else
                    DevExpress.XtraEditors.XtraMessageBox.Show("Favor de escanear su gafete", "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
                End If
            End If
            If e.KeyChar = Chr(27) Then
                _var_monitor_admin_usr = False
                te_Pass.Text = ""
                Close()
            End If
        Catch ex As Exception
            Throw New Exception(ex.Message)
        End Try
    End Sub

    Private Sub Timer1_Tick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Timer1.Tick
        te_Pass.Text = ""
        Clipboard.Clear()
    End Sub

    Private Sub aaids_monitor_layout_admin_pass_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Timer1.Enabled = True
    End Sub

    Private Sub aaids_monitor_layout_admin_pass_FormClosed(ByVal sender As System.Object, ByVal e As System.Windows.Forms.FormClosedEventArgs) Handles MyBase.FormClosed
        Timer1.Enabled = False
    End Sub
End Class