Public Class uc_menu_picas
    Dim line As String
    Private wmp As AxWMPLib.AxWindowsMediaPlayer = Nothing
    Private btnCloseVideo As Button = Nothing

    Private Sub SimpleButton4_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles SimpleButton4.Click
        Dim ruta_Org As String
        Dim ds As DataSet
        Try
            'busca la ruta del estandar para mostrarlo
            sql = " Select valor from [ERP_AAIDS_SETTINGS] where Parametro = 'RutaPdfEstandarPicas'"
            ds = Consulta_Datos(sql, conexionERP)
            If ds.Tables(0).Rows.Count > 0 Then
                ruta_Org = ds.Tables(0).Rows(0)("valor") & "\EstandarPicas.pdf"
            End If

            If IO.File.Exists(ruta_Org) Then
                Process.Start(ruta_Org)
            Else
                DevExpress.XtraEditors.XtraMessageBox.Show("No se cargo archivo de estandar de picas", "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            End If
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub uc_menu_picas_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Try
            RefreshData()
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub
    Public Sub RefreshData()
        Dim ds As DataSet
        Try
            'obtiene solo las picas que si tienen un registro de manual
            line = Configuration.ConfigurationManager.AppSettings("aaids_monitor_line")
            sql = "select No_Pica from AAIDS_QA_MANUAL_PICAS group by No_Pica"

            ds = Consulta_Datos(sql, conexionERP)
            If ds.Tables(0).Rows.Count > 0 Then
                tb_Pica.Properties.DisplayMember = "No_Pica"
                tb_Pica.Properties.ValueMember = "No_Pica"
                tb_Pica.Properties.DataSource = ds.Tables(0)
                tb_Pica.EditValue = ds.Tables(0).Rows(0)("No_Pica")
            End If
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub SimpleButton3_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles SimpleButton3.Click
        'Dim ruta_Org As String
        Try
            'limpia la ventana
            Panel_manual.Visible = True
            SimpleButton3.Visible = False
            SimpleButton4.Visible = False
            SimpleButton5.Visible = False
            LabelControl1.Visible = False
            LabelControl5.Visible = False
            LabelControl6.Visible = False
            LabelControl7.Visible = False
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub
    Private Sub CloseVideo_Click(ByVal sender As Object, ByVal e As EventArgs)
        ' limpia la ventana y detiene el video
        If wmp IsNot Nothing Then
            wmp.Ctlcontrols.stop()
            pnl.Controls.Remove(wmp)
            wmp.Dispose()
            wmp = Nothing
        End If


        If btnCloseVideo IsNot Nothing Then
            pnl.Controls.Remove(btnCloseVideo)
            btnCloseVideo.Dispose()
            btnCloseVideo = Nothing
        End If
        SimpleButton3.Visible = True
        SimpleButton4.Visible = True
        SimpleButton5.Visible = True
        LabelControl1.Visible = True
        LabelControl5.Visible = True
        LabelControl6.Visible = True
        LabelControl7.Visible = True
        Panel_manual.Visible = False
    End Sub

    Private Sub SimpleButton5_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles SimpleButton5.Click
        Dim ruta_Org As String
        Dim ds As DataSet
        Try
            'busca el archivo de anormalidades
            sql = " Select valor from [ERP_AAIDS_SETTINGS] where Parametro = 'RutaPdfAnormalidadesPicas'"
            ds = Consulta_Datos(sql, conexionERP)
            If ds.Tables(0).Rows.Count > 0 Then
                ruta_Org = ds.Tables(0).Rows(0)("valor") & "\AnormalidadesPicas.pdf"
            End If

            If IO.File.Exists(ruta_Org) Then
                Process.Start(ruta_Org)
            Else
                DevExpress.XtraEditors.XtraMessageBox.Show("No se cargo archivo de anormalidades de picas", "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            End If
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try

    End Sub

    Private Sub btn_aceptar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_aceptar.Click
        Dim _RUTA_IMAGEN As String
        Dim ds As DataSet
        Try
            'reproduce el video del manual de picas seleccionado
            _RUTA_IMAGEN = "Manual_pica_" & RTrim(tb_Pica.Text())
            sql = " Select valor from [ERP_AAIDS_SETTINGS] where Parametro = 'RutaVideoManualPicas'"
            ds = Consulta_Datos(sql, conexionERP)
            If ds.Tables(0).Rows.Count > 0 Then
                _RUTA_IMAGEN = ds.Tables(0).Rows(0)("valor") & "\" & _RUTA_IMAGEN & ".mp4"
            End If

            If IO.File.Exists(_RUTA_IMAGEN) Then

                SimpleButton3.Visible = False
                SimpleButton4.Visible = False
                SimpleButton5.Visible = False
                LabelControl1.Visible = False
                LabelControl5.Visible = False
                LabelControl6.Visible = False
                LabelControl7.Visible = False
                Panel_manual.Visible = False
                ' Create and add Windows Media Player control
                wmp = New AxWMPLib.AxWindowsMediaPlayer()
                wmp.Dock = DockStyle.Fill
                pnl.Controls.Add(wmp)
                wmp.URL = _RUTA_IMAGEN
                wmp.Ctlcontrols.play()

                ' Create and add Close button
                btnCloseVideo = New Button()
                btnCloseVideo.Text = "Cerrar Video"
                btnCloseVideo.AutoSize = True
                btnCloseVideo.BackColor = Color.LightCoral
                btnCloseVideo.ForeColor = Color.White
                btnCloseVideo.FlatStyle = FlatStyle.Flat
                btnCloseVideo.FlatAppearance.BorderSize = 0
                btnCloseVideo.Anchor = AnchorStyles.Top Or AnchorStyles.Right
                btnCloseVideo.Location = New Point(pnl.Width - 100, 10) ' Adjust position as needed
                AddHandler btnCloseVideo.Click, AddressOf CloseVideo_Click
                pnl.Controls.Add(btnCloseVideo)
                btnCloseVideo.BringToFront()
            Else
                DevExpress.XtraEditors.XtraMessageBox.Show("No se cargo archivo de Manual de picas", "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            End If
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btn_Cancelar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_Cancelar.Click
        SimpleButton3.Visible = True
        SimpleButton4.Visible = True
        SimpleButton5.Visible = True
        LabelControl1.Visible = True
        LabelControl5.Visible = True
        LabelControl6.Visible = True
        LabelControl7.Visible = True
        Panel_manual.Visible = False
    End Sub
End Class
