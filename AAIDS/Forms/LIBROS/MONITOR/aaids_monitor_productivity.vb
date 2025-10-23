Imports DevExpress.XtraCharts

Public Class aaids_monitor_productivity
    Dim sql As String
    Dim _linea_nm, _planta, _planta_tress As String

    Private Sub aaids_monitor_productivity_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Try
            _linea_nm = Configuration.ConfigurationManager.AppSettings("aaids_monitor_local_line")
            _planta = Configuration.ConfigurationManager.AppSettings("aaids_monitor_plant")
            Select Case _planta
                Case "SAU"
                    _planta_tress = "S"
                Case "MAZ"
                    _planta_tress = "M"
                Case "FIM"
                    _planta_tress = "F"
                Case "CUE"
                    _planta_tress = "C"
                Case "SNP"
                    _planta_tress = "P"
            End Select
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub Btn_consultar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Btn_consultar.Click
        Dim ds As New DataSet
        Dim meta_prod As Int32 = Configuration.ConfigurationManager.AppSettings("aaids_monitor_productivity")
        Try
            Cursor = Cursors.WaitCursor
            If CB_turno.Text = "1" Then
                sql = "SP_AAIDS_MONITOR_PRODUCTIVITY_1SHIFT '" & _planta & "','" & _planta_tress & "','" & Date_inicial.DateTime.ToShortDateString & "','" & Date_final.DateTime.ToShortDateString & "','" & _
                 _var_monitor_line & "','" & _linea_nm & "'," & meta_prod
            Else
                sql = "SP_AAIDS_MONITOR_PRODUCTIVITY_2SHIFT '" & _planta & "','" & _planta_tress & "','" & Date_inicial.DateTime.ToShortDateString & "','" & Date_final.DateTime.ToShortDateString & "','" & _
                 _var_monitor_line & "','" & _linea_nm & "'," & meta_prod
            End If
            ds = Consulta_Datos(sql, conexionERP)
            ChartControl1.DataSource = Nothing
            ChartControl1.DataSource = ds.Tables(0)
            ChartControl1.Series(0).ArgumentScaleType = ScaleType.Qualitative
            ChartControl1.Series(0).ArgumentDataMember = "Fecha"
            ChartControl1.Series(0).ValueScaleType = ScaleType.Numerical
            ChartControl1.Series(0).ValueDataMembers.AddRange(New String() {"Productividad"})
            Cursor = Cursors.Default
        Catch ex As Exception
            Cursor = Cursors.Default
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub
End Class