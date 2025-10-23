Public Class aaids_monitor_absence_rpt
    Dim sql As String

    Private Sub COnsulta_Faltas()
        Try


            sql = "select Nombre, FechaFalta,rtrim(Aviso) AS Aviso, rtrim(Causa) as Causa, rtrim(TipoCausa) as Tipo_Causa, " & _
            "rtrim(Razon) as Razon, rtrim(Observaciones) as Observaciones  from ERP_RH_AUSENTISMO_ENTREVISTA" & _
    " where NoEmpleado = '" & _var_monitor_ChangeP & "' order by Fecha desc"
            Dim ds As DataSet
            ds = Consulta_Datos(sql, conexionERP)



            gc1.DataSource = ds.Tables(0)
            If gv1.RowCount > 0 Then
                lbl_Nombre.Text = _var_monitor_ChangeP & " - " & ds.Tables(0).Rows(0)("Nombre")
                gv1.Columns("Nombre").Visible = False
            End If
            gv1.BestFitColumns()
            lbl_total.Text = "Faltas registradas: " & gv1.RowCount
        Catch ex As Exception
            Throw New Exception(ex.Message)
        End Try
    End Sub

    Private Sub aaids_monitor_absence_rpt_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Try
            COnsulta_Faltas()
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub
End Class