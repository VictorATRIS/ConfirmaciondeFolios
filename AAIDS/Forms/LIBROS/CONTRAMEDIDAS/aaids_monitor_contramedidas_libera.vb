Public Class aaids_monitor_contramedidas_libera 
    Dim sql As String

    Private Sub ConsultaContramedidasPendientes(FECHA As String, LINEA As String)
        Dim ds As DataSet
        Try
            sql = "SP_AAIDS_CONTRAMEDIDAS_ROJOS_PENDIENTES '" & FECHA & "','" & LINEA & "'"
            ds = Consulta_Datos(sql, conexionERP)

            gc1.DataSource = ds.Tables(0)
            gv1.BestFitColumns()


        Catch ex As Exception
            Throw New Exception(ex.Message)
        End Try
    End Sub

    Private Sub aaids_monitor_contramedidas_libera_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Try
            de1.DateTime = Today

        Catch ex As Exception

        End Try
    End Sub

    Private Sub gv1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles gv1.Click
        Try

        Catch ex As Exception

        End Try
    End Sub

    Private Sub de1_EditValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles de1.EditValueChanged
        Dim linea As String
        Try
            If lu_linea.Text.Trim = "" Then
                linea = "%"
            End If
            ConsultaContramedidasPendientes(de1.Text, linea)


        Catch ex As Exception

        End Try
    End Sub
End Class