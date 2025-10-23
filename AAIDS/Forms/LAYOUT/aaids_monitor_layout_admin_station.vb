Public Class aaids_monitor_layout_admin_station 
    Dim sql, usuario, _Cod_Linea_Sel As String

    Sub New(ByVal usuario_c As String, ByVal LineaSel As String)

        InitializeComponent() 'es necesario que lleve esta linea
        usuario = usuario_c
        _Cod_Linea_Sel = LineaSel
    End Sub

    Private Sub btn_Aceptar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_Aceptar.Click
        Try
            If te_motivo.Text <> "" Then
                Dim motivo = _Cod_Linea_Sel & "-" & _var_monitor_ChangeP & "-" & te_motivo.Text.Trim
                sql = "INSERT INTO ERP_AAIDS_CHANGE_POINTS_REASONS VALUES ('" & usuario & "','" & _
                motivo & "',GETDATE())"
                Executa_Query(sql, conexionERP)
                te_motivo.Text = ""
                Close()
            Else
                DevExpress.XtraEditors.XtraMessageBox.Show("Capture el motivo", "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
                te_motivo.Focus()
            End If
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub te_motivo_KeyPress(ByVal sender As System.Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles te_motivo.KeyPress
        If e.KeyChar = Chr(13) Then
            If te_motivo.Text <> "" Then
                btn_Aceptar_Click(Nothing, Nothing)
            End If
        End If
    End Sub
End Class