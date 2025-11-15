Imports DevExpress.XtraPivotGrid

Public Class aaids_monitor_prod_hour
    Dim sql As String
    Private Sub aaids_monitor_prod_hour_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Try
            Date_produccion.Text = Now.ToShortDateString
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)

        End Try
    End Sub

    Private Sub Btn_aceptar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Btn_aceptar.Click
        Try
            Cursor = Cursors.WaitCursor
            sql = "SP_AAIDS_MONITOR_PROD_HOUR_ALL_LINES '" & CB_turno.Text & "','" & Date_produccion.Text & "'"
             

            Dim ds As DataSet
            ds = Consulta_Datos(sql, conexionERP)
            

            GridControl1.DataSource = ds.Tables(0)
            GridView1.BestFitColumns()
            Cursor = Cursors.Default

        Catch ex As Exception
            Cursor = Cursors.Default

            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub aaids_monitor_prod_hour_FormClosed(ByVal sender As System.Object, ByVal e As System.Windows.Forms.FormClosedEventArgs) Handles MyBase.FormClosed
        Application.Exit()
    End Sub
End Class