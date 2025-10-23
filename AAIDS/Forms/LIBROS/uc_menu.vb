Public Class uc_menu

    Private Sub SimpleButton3_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles SimpleButton3.Click
        Try
            Dim UC_MTTO As New uc_graficas_puntos_cambio
            pnl.BackgroundImage = Nothing
            pnl.Controls.Clear()
            UC_MTTO.Width = pnl.Width
            UC_MTTO.Height = pnl.Height
            pnl.Controls.Add(UC_MTTO)
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub SimpleButton4_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles SimpleButton4.Click
        Try
            Dim UC_MTTO As New uc_anormalidades
            pnl.BackgroundImage = Nothing
            pnl.Controls.Clear()
            UC_MTTO.Width = pnl.Width
            UC_MTTO.Height = pnl.Height
            pnl.Controls.Add(UC_MTTO)
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub SimpleButton2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles SimpleButton2.Click
        Try
            Dim UC_MTTO As New uc_graficas_defectos
            pnl.BackgroundImage = Nothing
            pnl.Controls.Clear()
            UC_MTTO.Width = pnl.Width
            UC_MTTO.Height = pnl.Height
            pnl.Controls.Add(UC_MTTO)
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)

        End Try
    End Sub

    Private Sub btn_organigrama_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_organigrama.Click
        Dim ruta_Org As String
        Try
            ruta_Org = Application.StartupPath & "\Images\organigrama.png"
            If IO.File.Exists(ruta_Org) Then
                pnl.Controls.Clear()
                pnl.BackgroundImage = Image.FromFile(ruta_Org)
                pnl.BackgroundImageLayout = ImageLayout.Zoom
            Else
                DevExpress.XtraEditors.XtraMessageBox.Show("No se cargo archivo de organigrama", "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            End If
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btn_manual_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_manual.Click
        Dim ruta_Org As String
        Try
            ruta_Org = Application.StartupPath & "\Files\MANUAL DE 3 PUNTOS DE CONTROL.pdf"
            If IO.File.Exists(ruta_Org) Then
                Process.Start(ruta_Org)
            Else
                DevExpress.XtraEditors.XtraMessageBox.Show("No se cargo archivo de manuales", "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            End If
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub
End Class
