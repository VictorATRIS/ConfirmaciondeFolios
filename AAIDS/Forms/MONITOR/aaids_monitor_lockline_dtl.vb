Public Class aaids_monitor_lockline_dtl 
    Public sql As String
    Public Tipo As String

    Private Sub aaids_monitor_lockline_dtl_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Dim ds As DataSet
        Try
            Text = "AAIDS - Detalle bloqueo " & Tipo
            gc1.DataSource = Nothing
            gv1.Columns.Clear()

            ds = Consulta_Datos(sql, conexionERP)
            gc1.DataSource = ds.Tables(0)

            gv1.BestFitColumns()
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)

        End Try
    End Sub
End Class