Public Class aaids_monitor_change_point_confirm
    Dim _Cod_Linea_Sel, sql, usuario As String

    Public EstacionSeleccionada as string

    Sub New(ByVal usuario_c As String, ByVal Lineasel As String)
        InitializeComponent() 'es necesario que lleve esta linea
        usuario = usuario_c
        _Cod_Linea_Sel = Lineasel
    End Sub

    Private Sub ConsultaInformacionPtoCambio()
        Dim ds As DataSet
        sql = "select A.*, B.Operator_nm AS Nombre from  dbo.ERP_AAIDS_CHANGE_POINTS_CERTIF A" & _
        " LEFT JOIN ERP_AAIDS_OPERATORS B ON A.Operator_ant = B.Operator_no where A.line = '" & _Cod_Linea_Sel & _
        " ' and operator_ant = '" & _var_monitor_ChangeP & "' and date = '" & _var_monitor_Server_dt.ToShortDateString & "' "
        ds = Consulta_Datos(sql, conexionERP)

        If ds.Tables(0).Rows.Count > 0 Then
            lbl_aNoreloj.Text = ds.Tables(0).Rows(0)("Operator_ant")
            Lbl_aNombre.Text = ds.Tables(0).Rows(0)("Nombre")
            lbl_pNoreloj.Text = ds.Tables(0).Rows(0)("Operator_no")
            lbl_pNombre.Text = ds.Tables(0).Rows(0)("Operator_nm")
            lbl_Estacion.Text =  EstacionSeleccionada
            lbl_fecha.Text = ds.Tables(0).Rows(0)("Date")

            If lbl_pNombre.Text = "Trabajar sin estacion" Then
                lbl_Motivo.Visible = True
                Dim motivo As String
                motivo = Consulta_Dato("select top 1 reason from ERP_AAIDS_CHANGE_POINTS_REASONS where reason like '%-" & _var_monitor_ChangeP & "-%' order by crtd_datetime desc", conexionERP)
                lbl_Motivo.Text = "Motivo:           " & motivo.Split("-")(2).Trim
            End If
            SimpleButton1.Enabled = True
        Else
            sql = "select A.*, B.Operator_nm AS Nombre from  dbo.ERP_AAIDS_CHANGE_POINTS_temp A" & _
        " LEFT JOIN ERP_AAIDS_OPERATORS B ON A.Operator_ant = B.Operator_no where A.line_c = '" & _Cod_Linea_Sel & _
        " ' and operator_ant = '" & _var_monitor_ChangeP & "' and start_dt between '" & _var_monitor_Server_dt.ToShortDateString & " 07:00' and '" & _var_monitor_Server_dt.AddDays(1).ToShortDateString & " 07:00' "
            ds = Consulta_Datos(sql, conexionERP)

            If ds.Tables(0).Rows.Count > 0 Then
                lbl_aNoreloj.Text = ds.Tables(0).Rows(0)("Operator_ant")
                Lbl_aNombre.Text = ds.Tables(0).Rows(0)("Nombre")
                lbl_pNoreloj.Text = ds.Tables(0).Rows(0)("Operator_no")
                lbl_pNombre.Text = ds.Tables(0).Rows(0)("Operator_nm")
                lbl_Estacion.Text = ds.Tables(0).Rows(0)("Station") & vbCrLf & "TEMPORAL"
                lbl_fecha.Text = ds.Tables(0).Rows(0)("start_dt") & vbCrLf & ds.Tables(0).Rows(0)("end_dt")

                 
                SimpleButton1.Enabled = True
             
            End If
        End If
    End Sub


    Private Sub aaids_monitor_change_point_confirm_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Try
            ConsultaInformacionPtoCambio()
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Function ValidaFolio()
        If lbl_pNombre.Text = "Trabajar sin estacion" Then
            Return True
        Else

            sql = "select * from ERP_AAIDS_CHANGE_POINTS_PRINT where folio = '" & te_folio.Text.Trim & "'"
            Dim ds As DataSet
            ds = Consulta_Datos(sql, conexionERP)
            Dim dsf As DataSet
            Dim operat As String

            If ds.Tables(0).Rows.Count > 0 Then ' si existe el folio
                sql = "Select operator from ERP_AAIDS_CHANGE_POINTS_CONFIRMATION where format_id = '" & te_folio.Text.Trim & "' "
                dsf = Consulta_Datos(sql, conexionERP)

                If dsf.Tables(0).Rows.Count > 0 Then
                    operat = dsf.Tables(0).Rows(0)(0).ToString
                    If operat = lbl_pNoreloj.Text.Trim Then 'folio existe, ya se uso y es del mismo operador
                        Return True
                    Else ' folio existe, se uso pero no es el mismo operador
                        DevExpress.XtraEditors.XtraMessageBox.Show("Formato ya se habia usado en otro operador", "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
                        Return False
                    End If

                Else ' existe pero no esta asignado
                    Return True
                End If
            Else 'no existe el folio
                Return False
            End If

        End If
    End Function

    Private Sub SimpleButton1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles SimpleButton1.Click
        Try
            If ValidaFolio() Then
                sql = "insert into ERP_AAIDS_CHANGE_POINTS_CONFIRMATION values ('" & te_folio.Text & "','" & _Cod_Linea_Sel & "','" & DeterminaTurno() & _
                "','" & lbl_pNoreloj.Text & "','" & lbl_pNombre.Text & "','" & lbl_Estacion.Text & "','" & lbl_fecha.Text.Substring(0, 10) & "','" & _
                te_comentarios.Text.Trim & "','" & usuario & "',getdate()) "
                Executa_Query(sql, conexionERP)
                Close()
            Else
                DevExpress.XtraEditors.XtraMessageBox.Show("Folio incorrecto. Favor de verificar", "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
                te_folio.Focus()
            End If

        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub SimpleButton2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles SimpleButton2.Click
        _var_monitor_admin_usr = False
        Close()
    End Sub

    Private Sub te_folio_KeyPress(ByVal sender As System.Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles te_folio.KeyPress
        If e.KeyChar = Chr(13) Then
            te_comentarios.Focus()
        End If
    End Sub

    Private Sub te_comentarios_KeyPress(ByVal sender As System.Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles te_comentarios.KeyPress
        If e.KeyChar = Chr(13) Then
            SimpleButton1_Click(Nothing, Nothing)
        End If
    End Sub
End Class