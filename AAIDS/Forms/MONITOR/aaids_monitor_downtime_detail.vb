Public Class aaids_monitor_downtime_detail 
    Public departamento As String
    Public conexion As String
    Public motivo As String
    Public fecha As Date
    Public turno As String

    Private Sub aaids_monitor_downtime_detail_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Dim ds As New DataSet
         Try
            If departamento = "" Then
                If turno = "1" Then
                    sql = "select convert(char(25), down_time_start, 120) as Hora_ini, convert(char(25), down_time_end, 120) as Hora_fin, down_time as TpoMuerto, Employee_id as Empleado from ERP_AAIDS_DOWNTIME " & _
                    "where 	line_c = '" & _var_monitor_line & "' and reason_1 = '" & motivo & "' and down_time_end between '" & fecha & " 07:00' and '" & fecha & " 16:59' order by down_time_start"
                Else
                    sql = "select convert(char(25), down_time_start, 120) as Hora_ini, convert(char(25), down_time_end, 120) as Hora_fin, down_time as TpoMuerto, Employee_id as Empleado from ERP_AAIDS_DOWNTIME " & _
                    "where 	line_c = '" & _var_monitor_line & "' and reason_1 = '" & motivo & "' and down_time_end between '" & fecha & " 17:00' and '" & fecha.AddDays(1).ToShortDateString & " 06:49' order by down_time_start"
                End If
            Else
                Text = "Tiempo muerto - " & departamento
                sql = "SP_AAIDS_MONITOR_DOWNTIME_DETAIL '" & turno & "','" & _var_monitor_line & "','" & departamento & "'"
            End If
            ds = Consulta_Datos(sql, conexionERP)
            GridControl1.DataSource = ds.Tables(0)
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub
End Class