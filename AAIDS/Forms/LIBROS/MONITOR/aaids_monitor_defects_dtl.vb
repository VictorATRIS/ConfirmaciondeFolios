Public Class aaids_monitor_defects_dtl 
    Public defecto As String
    Public año As Int32
    Public mes, turno As String
    Public fecha As Date

    Private Sub aaids_monitor_defects_dtl_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Dim ds As New DataSet
        Try
            If mes = "" Then
                If turno = "1" Then
                    sql = "select prodlbl_no as Arnes, product_no as NoParte, component_no as Componente, wire1 as Cable1, wire2 as Cable2, station as Estacion, operator_no as Operador, defect_datetime as Fecha from OTHERS_DEFECT_RECORD " & _
               "where 	defect_nm = '" & defecto & "' and line_c = '" & _var_monitor_line & "' " & _
               "and defect_datetime between '" & fecha & " 07:00' and '" & fecha & " 16:59'"
                Else
                    sql = "select prodlbl_no as Arnes, product_no as NoParte, component_no as Componente, wire1 as Cable1, wire2 as Cable2, station as Estacion, operator_no as Operador, defect_datetime as Fecha from OTHERS_DEFECT_RECORD " & _
                        "where 	defect_nm = '" & defecto & "' and line_c = '" & _var_monitor_line & "' " & _
                        "and defect_datetime between '" & fecha & " 17:00' and '" & fecha.AddDays(1).ToShortDateString & " 06:49'"
                End If

            Else
                sql = "select prodlbl_no as Arnes, product_no as NoParte, component_no as Componente, wire1 as Cable1, wire2 as Cable2, station as Estacion, operator_no as Operador, defect_datetime as Fecha from OTHERS_DEFECT_RECORD " & _
                "where 	defect_nm = '" & defecto & "' and line_c = '" & _var_monitor_line & "' " & _
                "and year(defect_datetime) = '" & año & "' and datename(month, defect_datetime) = '" & mes & "' order by defect_datetime"
                End If
            ds = Consulta_Datos(sql, conexionERP)
            GridControl1.DataSource = ds.Tables(0)
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub
End Class