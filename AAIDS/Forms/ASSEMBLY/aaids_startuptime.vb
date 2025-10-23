Imports DevExpress.XtraCharts

Public Class aaids_startuptime

    Private Sub aaids_startuptime_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Try
            CargaGrafica()
            Timer_startup.Enabled = True
        Catch ex As Exception
            MessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Public Sub CargaGrafica()
        Dim ds As New DataSet
        Try
            Cursor = Cursors.WaitCursor
            ChartControl1.Series(0).DataSource = Nothing
            sql = "SP_AAIDS_STARTUPTIME"
            ds = Consulta_Datos(sql, conexionERP)
            ChartControl1.Series(0).DataSource = ds.Tables(0)
            ChartControl1.Series(0).ArgumentDataMember = "line_nm"
            ChartControl1.Series(0).ValueScaleType = ScaleType.DateTime
            ChartControl1.Series(0).ValueDataMembers.AddRange(New String() {"startuptime"})
            Cursor = Cursors.Default
        Catch ex As Exception
            Timer_startup.Enabled = False
            MessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Timer_startup.Enabled = True
        End Try
    End Sub

    Private Sub Timer_startup_Tick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Timer_startup.Tick
        Dim hora As Date
        Try
            sql = "SELECT GETDATE()"
            hora = Convert.ToDateTime(Consulta_Dato(sql, conexionERP)).ToShortTimeString
            If hora > "07:30" Then
                'Dim forma_produccion As New aaids_production
                'forma_produccion.Show()
                'Close()
                CargaGrafica()
            Else
                CargaGrafica()
            End If
        Catch ex As Exception
            Timer_startup.Enabled = False
            MessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Timer_startup.Enabled = True
        End Try
    End Sub
End Class