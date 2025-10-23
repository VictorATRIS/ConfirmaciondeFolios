Imports System.IO

Public Class aaids_defects_picture
    Dim ds_def As New DataSet
    Dim _tot_def As Int32
    Dim _cont_def As Int32

    Private Sub aaids_defects_picture_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Try
            sql = "SP_AAIDS_DEFECTS_PICTURE"
            ds_def = Consulta_Datos(sql, conexionERP)
            If ds_def.Tables(0).Rows.Count <= 0 Then
                'Dim forma As New aaids_production_byhour
                'forma.Show()
                'Close()
                'Exit Sub
            End If
            _tot_def = ds_def.Tables(0).Rows.Count
            _cont_def = 0
            Timer1.Enabled = True
            Timer1_Tick(sender, e)
        Catch ex As Exception
            Cursor = Cursors.Default
            Timer1.Enabled = False
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Timer1.Enabled = True
        End Try
    End Sub

    Private Sub Timer1_Tick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Timer1.Tick        
        Try
            Dim img_byte() As Byte = ds_def.Tables(0).Rows(_cont_def)(6)
            Dim img_stm As New MemoryStream(img_byte)
            Lbl_nombre.Text = ds_def.Tables(0).Rows(_cont_def)(0).ToString.Trim
            Lbl_defecto.Text = "''" & ds_def.Tables(0).Rows(_cont_def)(1).ToString.Trim & "''"
            TB_noparte.Text = ds_def.Tables(0).Rows(_cont_def)(2).ToString.Trim
            TB_linea.Text = ds_def.Tables(0).Rows(_cont_def)(3).ToString.Trim
            TB_arnes.Text = ds_def.Tables(0).Rows(_cont_def)(5).ToString.Trim
            TB_conector.Text = ds_def.Tables(0).Rows(_cont_def)(4).ToString.Trim
            PictureBox1.Image = Image.FromStream(img_stm)
            PictureBox1.SizeMode = PictureBoxSizeMode.StretchImage
            _cont_def += 1
            If _cont_def >= _tot_def Then
                Dim forma As New aaids_defects_total
                forma.Show()
                Close()
                'ds_def.Tables.Clear()
                'sql = "SP_AAIDS_DEFECTS_PICTURE"
                'ds_def = Consulta_Datos(sql, conexionERP)
                '_tot_def = ds_def.Tables(0).Rows.Count
                '_cont_def = 0
            End If
        Catch ex As Exception
            Cursor = Cursors.Default
            Timer1.Enabled = False
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Timer1.Enabled = True
        End Try
    End Sub

 
End Class