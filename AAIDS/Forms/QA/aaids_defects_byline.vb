Imports DevExpress.XtraCharts

Public Class aaids_defects_byline
    Dim bandera_load As Boolean = True

    Private Sub aaids_defects_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Try
            If String.IsNullOrEmpty(_var_defects_date_ini) Then
                Date_inicial.DateTime = Consulta_Dato("select convert(char(15), dateadd(dd, -7, getdate()), 101)", conexionERP)
                Date_final.DateTime = Consulta_Dato("select convert(char(15), getdate(), 101)", conexionERP)
            Else
                Date_inicial.DateTime = _var_defects_date_ini
                Date_final.DateTime = _var_defects_date_fin
            End If
            Timer1.Interval = Configuration.ConfigurationManager.AppSettings("aaids_interval_production").ToString
        Catch ex As Exception
            Cursor = Cursors.Default
            Timer1.Enabled = False
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Timer1.Enabled = True
        End Try
    End Sub

    Public Sub CargaDefectos()
        Dim ds As New DataSet

        sql = "SP_AAIDS_DEFECTS_BYLINE '" & Date_inicial.DateTime.ToShortDateString & "', '" & Date_final.DateTime.ToShortDateString & "','" & ComboBox_turno.Text.Trim & "'"
        ds = Consulta_Datos(sql, conexionERP)
        ChartControl1.Series("Defectos").DataSource = ds.Tables(0)
        ChartControl1.Series("Defectos").ArgumentDataMember = "Linea"
        ChartControl1.Series("Defectos").ValueDataMembers.AddRange(New String() {"Defectos"})
    End Sub

    Private Sub Timer1_Tick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Timer1.Tick
        Try
            CargaDefectos()
            'Dim forma As New aaids_production_byhour
            'forma.Show()
            'Close()
        Catch ex As Exception
            Cursor = Cursors.Default
            Timer1.Enabled = False
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Timer1.Enabled = True
        End Try
    End Sub

    'Private Sub ChartControl1_KeyDown(ByVal sender As System.Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles ChartControl1.KeyDown
    '    Select Case e.KeyCode
    '        Case Keys.F1
    '            Dim forma As New aaids_defects_total
    '            _var_defects_date_ini = Date_inicial.DateTime.ToShortDateString
    '            _var_defects_date_fin = Date_final.DateTime.ToShortDateString
    '            forma.Show()
    '            Close()
    '    End Select
    'End Sub

    Private Sub aaids_defects_byline_FormClosed(ByVal sender As System.Object, ByVal e As System.Windows.Forms.FormClosedEventArgs) Handles MyBase.FormClosed
        Application.Exit()
    End Sub

    Private Sub Btn_consultar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Btn_consultar.Click
        Try
            CargaDefectos()
            Timer1.Enabled = True
        Catch ex As Exception
            Cursor = Cursors.Default
            Timer1.Enabled = False
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Timer1.Enabled = True
        End Try
    End Sub
End Class