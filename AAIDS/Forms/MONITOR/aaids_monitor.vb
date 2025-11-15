 

Imports DevExpress.XtraCharts

 

Public Class aaids_monitor 
    Dim sql, conexionPlanta, conexionGACSPlanta, _turno As String
    Dim _revision As String
    Dim _tpo_turno As Int32

    Private Sub aaids_monitor_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Try
            Dim UC_MTTO As New uc_menu
            pnl.BackgroundImage = Nothing
            pnl.Controls.Clear()
            UC_MTTO.Width = pnl.Width
            UC_MTTO.Height = pnl.Height
            pnl.Controls.Add(UC_MTTO)
            Cursor = Cursors.WaitCursor

            Cursor = Cursors.Default
        Catch ex As Exception
            Cursor = Cursors.Default
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    
      
    Private Sub BarButtonItem3_ItemClick(ByVal sender As System.Object, ByVal e As DevExpress.XtraBars.ItemClickEventArgs) Handles BarButtonItem3.ItemClick
        Dim ruta_Org As String
        Try
            ruta_Org = Application.StartupPath & "\Images\orga.jpg"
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

    Private Sub BarButtonItem4_ItemClick(ByVal sender As System.Object, ByVal e As DevExpress.XtraBars.ItemClickEventArgs) Handles BarButtonItem4.ItemClick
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

    Private Sub BarButtonItem1_ItemClick(ByVal sender As System.Object, ByVal e As DevExpress.XtraBars.ItemClickEventArgs) Handles BarButtonItem1.ItemClick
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

    Private Sub BarButtonItem2_ItemClick(ByVal sender As System.Object, ByVal e As DevExpress.XtraBars.ItemClickEventArgs) Handles BarButtonItem2.ItemClick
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

    Private Sub BarButtonItem6_ItemClick(ByVal sender As System.Object, ByVal e As DevExpress.XtraBars.ItemClickEventArgs) Handles BarButtonItem6.ItemClick
        Try
            Dim UC_MTTO As New uc_analisis_tiempo_muerto
            pnl.BackgroundImage = Nothing
            pnl.Controls.Clear()
            UC_MTTO.Width = pnl.Width
            UC_MTTO.Height = pnl.Height
            pnl.Controls.Add(UC_MTTO)
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)

        End Try
    End Sub

    Private Sub btn_consulta_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        Dim ruta_Org As String
        Try
            ruta_Org = Application.StartupPath & "\Images\orga.png"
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

    Private Sub pnl_Paint(ByVal sender As System.Object, ByVal e As System.Windows.Forms.PaintEventArgs) Handles pnl.Paint

    End Sub

    Private Sub btn_manual_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        Dim ruta_Org As String
        Try
            ruta_Org = Application.StartupPath & "\Files\manual.pdf"
            If IO.File.Exists(ruta_Org) Then
                Process.Start(ruta_Org)
            Else
                DevExpress.XtraEditors.XtraMessageBox.Show("No se cargo archivo de manuales", "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            End If
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub SimpleButton3_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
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

    Private Sub SimpleButton2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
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

    Private Sub BarButtonItem7_ItemClick(ByVal sender As System.Object, ByVal e As DevExpress.XtraBars.ItemClickEventArgs) Handles BarButtonItem7.ItemClick
        Try
            Dim UC_MTTO As New uc_menu
            pnl.BackgroundImage = Nothing
            pnl.Controls.Clear()
            UC_MTTO.Width = pnl.Width
            UC_MTTO.Height = pnl.Height
            pnl.Controls.Add(UC_MTTO)
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)

        End Try
    End Sub

    Private Sub SimpleButton4_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)

    End Sub

    Private Sub BarButtonItem10_ItemClick(ByVal sender As System.Object, ByVal e As DevExpress.XtraBars.ItemClickEventArgs) Handles BarButtonItem10.ItemClick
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

    Private Sub BarButtonItem11_ItemClick(ByVal sender As System.Object, ByVal e As DevExpress.XtraBars.ItemClickEventArgs) Handles BarButtonItem11.ItemClick
        Dim UC_MTTO As New uc_graficas_anormalidades
        pnl.BackgroundImage = Nothing
        pnl.Controls.Clear()
        UC_MTTO.Width = pnl.Width
        UC_MTTO.Height = pnl.Height
        pnl.Controls.Add(UC_MTTO)
    End Sub

    Private Sub BarButtonItem8_ItemClick(ByVal sender As System.Object, ByVal e As DevExpress.XtraBars.ItemClickEventArgs) Handles BarButtonItem8.ItemClick
        Dim UC_MTTO As New uc_actualiza_metas_ipd
        pnl.BackgroundImage = Nothing
        pnl.Controls.Clear()
        UC_MTTO.Width = pnl.Width
        UC_MTTO.Height = pnl.Height
        pnl.Controls.Add(UC_MTTO)
    End Sub
End Class