 

Imports DevExpress.XtraCharts

 

Public Class aaids_monitor_picas

    Dim sql As String
    Dim UC_PICAS As New uc_menu_picas
    Private Sub aaids_monitor_picas_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Try
            Dim ds As DataSet
            pnl.BackgroundImage = Nothing
            pnl.Controls.Clear()
            UC_PICAS.Width = pnl.Width
            UC_PICAS.Height = pnl.Height
            pnl.Controls.Add(UC_PICAS)
            Cursor = Cursors.WaitCursor
0:
            'se inicializa las picas por planta 
            Cursor = Cursors.Default
            sql = "SP_AAIDS_PICAS_POR_PLANTA"

            ds = Consulta_Datos(sql, conexionERP)
            If ds.Tables(0).Rows.Count > 0 Then
                tb_Pica.Properties.DisplayMember = "Pica"
                tb_Pica.Properties.ValueMember = "Pica"
                tb_Pica.Properties.DataSource = ds.Tables(0)
                tb_Pica.EditValue = ds.Tables(0).Rows(0)("Pica")
            End If
        Catch ex As Exception
            Cursor = Cursors.Default
            Timer1.Enabled = False
            Timer_prod.Enabled = False
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Timer1.Enabled = True
            Timer_prod.Enabled = True
        End Try
    End Sub

    Private Sub BarButtonItem8_ItemClick(ByVal sender As System.Object, ByVal e As DevExpress.XtraBars.ItemClickEventArgs) Handles BarButtonItem8.ItemClick
        pnl.BackgroundImage = Nothing
        pnl.Controls.Clear()
        pnl.Controls.Add(Panel_pass)
    End Sub

    Private Sub btn_Cancelar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        pnl.BackgroundImage = Nothing
        pnl.Controls.Clear()
        pnl.Controls.Add(UC_PICAS)
        teArchivoManual.Text = ""
    End Sub

    Private Sub TB_reloj_KeyPress(ByVal sender As System.Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles TB_reloj.KeyPress
        Try
            If e.KeyChar = Chr(13) Then
                If TB_reloj.Text <> "" Then
                    sql = "select User_id from [ERP_AAIDS_USERS] where Pass = '" & TB_reloj.Text & "' and User_Level = '80'"
                    Dim dsc As DataSet
                    dsc = Consulta_Datos(sql, conexionERP)
                    If dsc.Tables(0).Rows.Count > 0 Then
                        pnl.BackgroundImage = Nothing
                        pnl.Controls.Clear()
                        pnl.Controls.Add(Panel1)
                    Else
                        DevExpress.XtraEditors.XtraMessageBox.Show("El usuario no tiene acceso al modulo", "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    End If
                End If
            End If
        Catch ex As Exception
            TB_reloj.Text = ""
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub teArchivoManual_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles teArchivoManual.Click
        Dim dialog As New OpenFileDialog
        Try
            dialog.Filter = "MP4 files (*.MP4)|*.mp4"
            If dialog.ShowDialog() = System.Windows.Forms.DialogResult.OK Then
                teArchivoManual.Text = dialog.FileName
            End If
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub teArchivoEstandar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles teArchivoEstandar.Click
        Dim dialog As New OpenFileDialog
        Try
            dialog.Filter = "PDF files (*.PDF)|*.pdf"
            If dialog.ShowDialog() = System.Windows.Forms.DialogResult.OK Then
                teArchivoEstandar.Text = dialog.FileName
            End If
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub teArchivoAnormalidad_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles teArchivoAnormalidad.Click
        Dim dialog As New OpenFileDialog
        Try
            dialog.Filter = "PDF files (*.PDF)|*.pdf"
            If dialog.ShowDialog() = System.Windows.Forms.DialogResult.OK Then
                teArchivoAnormalidad.Text = dialog.FileName
            End If
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btn_Cancelar_Click_1(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_Cancelar.Click
        Limpiar()
    End Sub

    Private Sub SimpleButton1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles SimpleButton1.Click
        pnl.BackgroundImage = Nothing
        pnl.Controls.Clear()
        pnl.Controls.Add(UC_PICAS)
        TB_reloj.Text = ""
    End Sub

    Private Sub btn_guardarEstandar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_guardarEstandar.Click
        Try
            Dim _RUTA_IMAGEN As String
            Dim ds As DataSet

            If teArchivoEstandar.Text.Trim <> "" Then
                'Guarda en la bd cuando se registro una pica
                _RUTA_IMAGEN = "EstandarPicas"
                sql = " Select valor from [ERP_AAIDS_SETTINGS] where Parametro = 'RutaPdfEstandarPicas'"
                ds = Consulta_Datos(sql, conexionERP)
                If ds.Tables(0).Rows.Count > 0 Then
                    _RUTA_IMAGEN = ds.Tables(0).Rows(0)("valor") & "\" & _RUTA_IMAGEN & ".pdf"
                    If IO.File.Exists(_RUTA_IMAGEN) Then
                        Dim mensaje As String = "Ya existe con un estandar, ¿Desea actualizarlo?"
                        If MessageBox.Show(mensaje, "ERP", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = Windows.Forms.DialogResult.Yes Then
                            IO.File.Delete(_RUTA_IMAGEN)
                        Else
                            Return
                        End If
                    End If
                    IO.File.Copy(teArchivoEstandar.Text, _RUTA_IMAGEN)
                    DevExpress.XtraEditors.XtraMessageBox.Show("Archivo cargado con exito", "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.None)
                    Limpiar()
                End If
            End If
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btn_guardarManual_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_guardarManual.Click
        Try
            Dim _RUTA_IMAGEN As String
            Dim ds As DataSet

            If teArchivoManual.Text.Trim <> "" Then
                'busca en lo parametros donde se debe de guardar el archivo y si ya existia un archivo de este manual, edita el registro de la ultima modificacion y si existe, entonces lo genera
                _RUTA_IMAGEN = "Manual_pica_" & RTrim(tb_Pica.Text())
                sql = " Select valor from [ERP_AAIDS_SETTINGS] where Parametro = 'RutaVideoManualPicas'"
                ds = Consulta_Datos(sql, conexionERP)
                If ds.Tables(0).Rows.Count > 0 Then
                    _RUTA_IMAGEN = ds.Tables(0).Rows(0)("valor") & "\" & _RUTA_IMAGEN & ".mp4"
                    If IO.File.Exists(_RUTA_IMAGEN) Then
                        Dim mensaje As String = "La pica " & RTrim(tb_Pica.Text()) & " ya cuenta con un manual, ¿Desea actualizarlo?"
                        If MessageBox.Show(mensaje, "ERP", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = Windows.Forms.DialogResult.Yes Then
                            IO.File.Delete(_RUTA_IMAGEN)
                        Else
                            Return
                        End If
                    End If
                    IO.File.Copy(teArchivoManual.Text, _RUTA_IMAGEN)
                    sql = "select No_Pica from AAIDS_QA_MANUAL_PICAS where No_Pica = '" & RTrim(tb_Pica.Text()) & "'"
                    ds = Consulta_Datos(sql, conexionERP)
                    If ds.Tables(0).Rows.Count > 0 Then
                        sql = "update AAIDS_QA_MANUAL_PICAS set Updt_datetime = GETDATE() where No_Pica = '" & RTrim(tb_Pica.Text()) & "'"
                        Executa_Query(sql, conexionERP)
                    Else
                        sql = "INSERT INTO AAIDS_QA_MANUAL_PICAS VALUES ('" & RTrim(tb_Pica.Text()) & "', GETDATE(), GETDATE())"
                        Executa_Query(sql, conexionERP)
                    End If
                    DevExpress.XtraEditors.XtraMessageBox.Show("Archivo cargado con exito", "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.None)
                    Limpiar()
                End If
            End If
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub
    Private Function Limpiar()
        teArchivoAnormalidad.Text = ""
        teArchivoEstandar.Text = ""
        teArchivoManual.Text = ""
        tb_Pica.EditValue = Nothing
        tb_Pica.ClosePopup()
        TB_reloj.Text = ""
        pnl.BackgroundImage = Nothing
        pnl.Controls.Clear()
        pnl.Controls.Add(UC_PICAS)
        UC_PICAS.RefreshData()
        pnl.Focus()
    End Function

    Private Sub btnGuardarAnormalidad_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnGuardarAnormalidad.Click
        Try
            Dim _RUTA_IMAGEN As String
            Dim ds As DataSet

            If teArchivoAnormalidad.Text.Trim <> "" Then
                'guarda el archivo de las anormalidades
                _RUTA_IMAGEN = "AnormalidadesPicas"
                sql = " Select valor from [ERP_AAIDS_SETTINGS] where Parametro = 'RutaPdfAnormalidadesPicas'"
                ds = Consulta_Datos(sql, conexionERP)
                If ds.Tables(0).Rows.Count > 0 Then
                    _RUTA_IMAGEN = ds.Tables(0).Rows(0)("valor") & "\" & _RUTA_IMAGEN & ".pdf"
                    If IO.File.Exists(_RUTA_IMAGEN) Then
                        Dim mensaje As String = "Ya existe con un estandar, ¿Desea actualizarlo?"
                        If MessageBox.Show(mensaje, "ERP", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = Windows.Forms.DialogResult.Yes Then
                            IO.File.Delete(_RUTA_IMAGEN)
                        Else
                            Return
                        End If
                    End If
                    IO.File.Copy(teArchivoAnormalidad.Text, _RUTA_IMAGEN)
                    DevExpress.XtraEditors.XtraMessageBox.Show("Archivo cargado con exito", "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.None)
                    Limpiar()
                End If
            End If
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub
End Class