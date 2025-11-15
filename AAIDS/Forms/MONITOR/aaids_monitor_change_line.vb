Public Class aaids_monitor_change_line
    Dim sql, _LineasDisp As String

    Sub New(ByVal LinDisp As String)

        ' Llamada necesaria para el Diseñador de Windows Forms.
        InitializeComponent()

        ' Agregue cualquier inicialización después de la llamada a InitializeComponent().
        _LineasDisp = LinDisp
    End Sub

    Private Sub aaids_monitor_change_line_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Try
            sql = "select distinct line_gacs Linea,Name Nombre from ERP_CTRL_XREF_AAIDS where   line_gacs in ('" & _LineasDisp.Replace(";", "','") & "')"
            Dim ds As DataSet
            ds = Consulta_Datos(sql, conexionERP)
            gc1.DataSource = ds.Tables(0)
            gv1.BestFitColumns()
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub gv1_DoubleClick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles gv1.DoubleClick

        Dim linea, nombre As String
        If gv1.RowCount > 0 Then
            linea = gv1.GetRowCellValue(gv1.FocusedRowHandle, "Linea")
            nombre = gv1.GetRowCellValue(gv1.FocusedRowHandle, "Nombre")
            _var_monitor_line = linea
            _var_monitor_line_nm = nombre
            Me.Close()

        End If
    End Sub
End Class