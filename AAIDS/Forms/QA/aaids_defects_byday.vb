Imports DevExpress.XtraCharts

Public Class aaids_defects_byday
    Dim bandera_load As Boolean = True

    Private Sub aaids_defects_byday_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Try
            If String.IsNullOrEmpty(_var_defects_date_ini) Then
                Date_inicial.DateTime = Consulta_Dato("select convert(char(15), dateadd(dd, -7, getdate()), 101)", conexionERP)
                Date_final.DateTime = Consulta_Dato("select convert(char(15), getdate(), 101)", conexionERP)
            Else
                Date_inicial.DateTime = _var_defects_date_ini
                Date_final.DateTime = _var_defects_date_fin
            End If
            bandera_load = False
            CargaDefectos()
            Timer1.Interval = Configuration.ConfigurationManager.AppSettings("aaids_interval_production").ToString
            Timer1.Enabled = True
        Catch ex As Exception
            Cursor = Cursors.Default
            Timer1.Enabled = False
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Timer1.Enabled = True
        End Try
    End Sub

    Public Sub CargaDefectos()
        Dim ds As New DataSet
        sql = String.Format("SP_AAIDS_DEFECTS_BYDAY '{0}', '{1}'", Date_inicial.DateTime.ToShortDateString, Date_final.DateTime.ToShortDateString)
        ds = Consulta_Datos(sql, conexionERP)
        ChartControl1.Series("Defectos").DataSource = ds.Tables(0)
        ChartControl1.Series("Defectos").ArgumentDataMember = "Date"
        ChartControl1.Series("Defectos").ValueDataMembers.AddRange(New String() {"Defects"})
    End Sub

    Private Sub Timer1_Tick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Timer1.Tick
        Try
            CargaDefectos()           
        Catch ex As Exception
            Cursor = Cursors.Default
            Timer1.Enabled = False
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Timer1.Enabled = True
        End Try
    End Sub

    Private Sub Date_inicial_EditValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Date_inicial.EditValueChanged
        Try
            If bandera_load Then
                Exit Sub
            End If
            CargaDefectos()
            _var_defects_date_ini = Date_inicial.DateTime.ToShortDateString
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub Date_final_EditValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Date_final.EditValueChanged
        Try
            If bandera_load Then
                Exit Sub
            End If
            CargaDefectos()
            _var_defects_date_fin = Date_final.DateTime.ToShortDateString
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub ChartControl1_KeyDown(ByVal sender As System.Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles ChartControl1.KeyDown
        Select Case e.KeyCode
            Case Keys.F1
                Dim forma As New aaids_defects_total
                _var_defects_date_ini = Date_inicial.DateTime.ToShortDateString
                _var_defects_date_fin = Date_final.DateTime.ToShortDateString
                forma.Show()
                Close()
        End Select
    End Sub

    Private Sub ChartControl1_MouseDown(ByVal sender As System.Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles ChartControl1.MouseDown
        Try
            Dim hi As ChartHitInfo = ChartControl1.CalcHitInfo(e.X, e.Y)
            Dim point As SeriesPoint = hi.SeriesPoint           
            _var_defects_byday_date = point.Argument
            Timer1.Enabled = False
            Dim forma As New aaids_defects_byday_detail
            forma.ShowDialog()
            Timer1.Enabled = True
        Catch ex As Exception
            Exit Sub
            'DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub
End Class