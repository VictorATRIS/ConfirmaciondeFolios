Public Class aaids_defects_counter 

    Private Sub aaids_defects_counter_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Try
            Lbl_dias_tna.Text = Format(DiasSinTNA(), "00")
            Lbl_tna_x_dia.Text = Format(TNAxDia(), "00")
            Timer1.Interval = Configuration.ConfigurationManager.AppSettings("aaids_interval_production")
            Timer1.Enabled = True
        Catch ex As Exception
            Timer1.Enabled = False
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Timer1.Enabled = True
        End Try
    End Sub

    Public Function DiasSinTNA() As Int32
        Dim dias, horas As Int32
        Dim fecha As DateTime
        sql = "select isnull(datediff(dd, max(defect_datetime), getdate()), 0) from OTHERS_DEFECT_RECORD where defect_no = 21"
        'sql = "SP_AAIDS_DEFECTS_COUNT"
        dias = Consulta_Dato(sql, conexionERP)
        If dias > 0 Then
            dias = Consulta_Dato(sql, conexionERP) - 1
        End If
        sql = "select getdate()"
        fecha = Consulta_Dato(sql, conexionERP)
        Select Case fecha.DayOfWeek
            Case DayOfWeek.Monday
                If dias >= 1 Then dias = dias - 2
            Case DayOfWeek.Tuesday
                If dias >= 2 Then dias = dias - 2
            Case DayOfWeek.Wednesday
                If dias >= 3 Then dias = dias - 2
            Case DayOfWeek.Thursday
                If dias >= 4 Then dias = dias - 2
            Case DayOfWeek.Friday
                If dias >= 5 Then dias = dias - 2
        End Select
        If dias = -1 Then
            dias = 1
        End If
        DiasSinTNA = dias
    End Function

    Public Function TNAxDia() As Int16
        sql = "select count(*) from OTHERS_DEFECT_RECORD where defect_no = 21 and defect_datetime > convert(char(15), getdate(), 101) + ' 06:00'"
        'sql = "SP_AAIDS_DEFECTS_COUNT_B"
        TNAxDia = Convert.ToInt32(Consulta_Dato(sql, conexionERP))
    End Function

    Private Sub Timer1_Tick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Timer1.Tick
        Try
            Lbl_dias_tna.Text = Format(DiasSinTNA(), "00")
            Lbl_tna_x_dia.Text = Format(TNAxDia(), "00")
        Catch ex As Exception
            Timer1.Enabled = False
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Timer1.Enabled = True
        End Try
    End Sub

    Private Sub Lbl_dias_tna_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Lbl_dias_tna.Click

    End Sub
End Class
