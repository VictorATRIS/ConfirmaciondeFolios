Public Class aaids_defects_byday_detail 

    Private Sub aaids_defects_byday_detail_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Try
            CargaDefectos()
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Public Sub CargaDefectos()
        Dim ds As New DataSet
        sql = "select product_no as NoParte, rtrim(ltrim(defect_nm)) as Defecto, (case when type = 'D' then 'Defecto' else 'Rechazo' end)as Tipo " & _
            "from 	OTHERS_DEFECT_RECORD  " & _
            "where defect_datetime between '" & Convert.ToDateTime(_var_defects_byday_date).ToShortDateString & " 00:00' and '" & Convert.ToDateTime(_var_defects_byday_date).ToShortDateString & " 23:59'"
        ds = Consulta_Datos(sql, conexionERP)
        GridControl1.DataSource = ds.Tables(0)
    End Sub
End Class