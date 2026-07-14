Public Class aaids_monitor_production_dtl 
    Public _hora, _turno As String
    Public _no_registro As Int32

    Private Sub aaids_monitor_production_dtl_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Dim ds As New DataSet
        Dim hora_ini As String = _hora.Split("-").GetValue(0).ToString.Trim
        Dim hora_fin As String = _hora.Split("-").GetValue(1).ToString.Trim
        Dim turno_dia As String = DeterminaTurno()
        Dim ESTCON, LINCON As String

        Dim _FechaInicio As DateTime
        Dim _FechaFin As DateTime
        Dim _HoraInicio As Integer
        Dim _FechaActual As DateTime

        LINCON = _var_monitor_line
        ESTCON = "W5"

        If _var_monitor_line_BK <> "" Then
            LINCON = _var_monitor_line_BK
            ESTCON = _var_monitor_station_BK
        End If

        _HoraInicio = hora_ini.Substring(0, 2)


        Try

            _FechaActual = Consulta_Dato("select getdate()", conexionERP)


            If _FechaActual.Hour < 7 Then 'turno 2 siguiente dia  ****CONSULTA EN LA MADRUGADA o antes de las 7
                If _HoraInicio > 17 Then 'para consultar del dia anterior es decir antes de las 12am
                    _FechaInicio = _FechaActual.AddDays(-1)
                Else  'para consultar con el dia actual cuando pasa las 12
                    _FechaInicio = _FechaActual
                End If
                If _HoraInicio = 23 Then ' si la hora de inicio es las 11pm se agrega un dia a la fecha fin
                    _FechaFin = DateAdd(DateInterval.Day, 1, _FechaInicio)
                Else 'si no son las 11pm la fecha fin es igual a fecha inicio
                    _FechaFin = _FechaInicio
                End If
            Else ' ****CONSULTA EN EL TURNO 
                If _HoraInicio < 3 And Now.Hour > 6 Then 'SI CONSULTA DEL DIA ANTERIOR Y LA HORA ACTUAL ES DESPUES DE LAS 7 
                    _FechaInicio = DateAdd(DateInterval.Day, 1, _FechaActual) 'SE AGREGA UN DIA PARA QUE NO SALGA LA CONSULTA DEL DIA ANTERIOR
                    _FechaFin = _FechaInicio
                Else
                    _FechaInicio = _FechaActual ' SE QUEDA CON LA FECHA ACTUAL
                    If _HoraInicio = 23 Then ' si la hora de inicio es las 11pm se agrega un dia a la fecha fin para que acepte el 00
                        _FechaFin = DateAdd(DateInterval.Day, 1, _FechaInicio)
                    Else 'si no son las 11pm la fecha fin es igual a fecha inicio
                        _FechaFin = _FechaInicio
                    End If
                End If

            End If

                GridView1.GroupPanelText = "Total por numero de parte de " & _hora
            sql = "select product_no as NoParte, count(prodlbl_no)as Arneses " & _
                              "from insp_res " & _
                              "where line_c = '" & LINCON & "' and insp_dt between convert(char(10), '" & _FechaInicio & "', 101) + ' " & hora_ini & "' " & _
                              "and  convert(char(10), '" & _FechaFin & "' , 101) + ' " & hora_fin & "' and WRKPROC_C='" & ESTCON & "' group by product_no"
                ds = Consulta_Datos(sql, conexionGACS)
                For i = 0 To ds.Tables(0).Rows.Count - 1
                    GridView1.GroupPanelText = GridView1.GroupPanelText & vbCrLf & ds.Tables(0).Rows(i)(0).ToString.Trim & ": " & ds.Tables(0).Rows(i)(1).ToString.Trim
                Next i
                ds = New DataSet
            sql = "select prodlbl_no as Arnes, caselbl_no as Caja, product_no as NoParte, " & _
                "rtrim(ltrim(cusdesch_c1)) + rtrim(ltrim(cusdesch_c2)) + rtrim(ltrim(intdesch_c))as ND, convert(char(25), insp_dt, 120) as Fecha " & _
                "from insp_res " & _
                "where line_c = '" & LINCON & "' and insp_dt between convert(char(10), '" & _FechaInicio & "', 101) + ' " & hora_ini & "' " & _
                "and  convert(char(10), '" & _FechaFin & "', 101) + ' " & hora_fin & "' and WRKPROC_C='" & ESTCON & "' order by insp_dt"

                'If _turno = "1" And (turno_dia = "1" Or turno_dia = "2") Then

                'Else
                '    If _turno = "1" And turno_dia = "3" Then
                '        sql = "select product_no as NoParte, count(prodlbl_no)as Arneses " & _
                '      "from insp_res " & _
                '      "where line_c = '" & LINCON & "' and insp_dt between convert(char(10), dateadd(dd, -1, getdate()), 101) + ' " & hora_ini & "' " & _
                '      "and  convert(char(10), dateadd(dd, -1, getdate()), 101) + ' " & hora_fin & "' and WRKPROC_C='" & ESTCON & "' group by product_no"
                '        ds = Consulta_Datos(sql, conexionGACS)
                '        For i = 0 To ds.Tables(0).Rows.Count - 1
                '            GridView1.GroupPanelText = GridView1.GroupPanelText & vbCrLf & ds.Tables(0).Rows(i)(0).ToString.Trim & ": " & ds.Tables(0).Rows(i)(1).ToString.Trim
                '        Next i
                '        ds = New DataSet
                '        sql = "select prodlbl_no as Arnes, caselbl_no as Caja, product_no as NoParte, " & _
                '       "rtrim(ltrim(cusdesch_c1)) + rtrim(ltrim(cusdesch_c2)) + rtrim(ltrim(intdesch_c))as ND, convert(char(25), insp_dt, 120) as Fecha " & _
                '       "from insp_res " & _
                '       "where line_c = '" & LINCON & "' and insp_dt between convert(char(10), dateadd(dd, -1, getdate()), 101) + ' " & hora_ini & "' " & _
                '       "and  convert(char(10), dateadd(dd, -1, getdate()), 101) + ' " & hora_fin & "' and WRKPROC_C='" & ESTCON & "' order by insp_dt"
                '    End If
                'End If
                'If _turno = "2" And turno_dia = "2" Then
                '    sql = "select product_no as NoParte, count(prodlbl_no)as Arneses " & _
                '       "from insp_res " & _
                '       "where line_c = '" & LINCON & "' and insp_dt between convert(char(10), getdate(), 101) + ' " & hora_ini & "' " & _
                '       "and  convert(char(10), getdate(), 101) + ' " & hora_fin & "' and WRKPROC_C='" & ESTCON & "' group by product_no"
                '    ds = Consulta_Datos(sql, conexionGACS)
                '    For i = 0 To ds.Tables(0).Rows.Count - 1
                '        GridView1.GroupPanelText = GridView1.GroupPanelText & vbCrLf & ds.Tables(0).Rows(i)(0).ToString.Trim & ": " & ds.Tables(0).Rows(i)(1).ToString.Trim
                '    Next i
                '    ds = New DataSet
                '    sql = "select prodlbl_no as Arnes, caselbl_no as Caja, product_no as NoParte, " & _
                '        "rtrim(ltrim(cusdesch_c1)) + rtrim(ltrim(cusdesch_c2)) + rtrim(ltrim(intdesch_c))as ND, convert(char(25), insp_dt, 120) as Fecha " & _
                '        "from insp_res " & _
                '        "where line_c = '" & LINCON & "' and insp_dt between convert(char(10), getdate(), 101) + ' " & hora_ini & "' " & _
                '        "and  convert(char(10), getdate(), 101) + ' " & hora_fin & "' and WRKPROC_C='" & ESTCON & "' order by insp_dt"
                'Else
                '    If _turno = "2" And turno_dia = "3" Then
                '        If _no_registro <= 6 Then
                '            sql = "select product_no as NoParte, count(prodlbl_no)as Arneses " & _
                '               "from insp_res " & _
                '               "where line_c = '" & LINCON & "' and insp_dt between convert(char(10), dateadd(dd, -1, getdate()), 101) + ' " & hora_ini & "' " & _
                '               "and  convert(char(10), dateadd(dd, -1, getdate()), 101) + ' " & hora_fin & "' and WRKPROC_C='" & ESTCON & "' group by product_no"
                '            ds = Consulta_Datos(sql, conexionGACS)
                '            For i = 0 To ds.Tables(0).Rows.Count - 1
                '                GridView1.GroupPanelText = GridView1.GroupPanelText & vbCrLf & ds.Tables(0).Rows(i)(0).ToString.Trim & ": " & ds.Tables(0).Rows(i)(1).ToString.Trim
                '            Next i
                '            ds = New DataSet
                '            sql = "select prodlbl_no as Arnes, caselbl_no as Caja, product_no as NoParte, " & _
                '                "rtrim(ltrim(cusdesch_c1)) + rtrim(ltrim(cusdesch_c2)) + rtrim(ltrim(intdesch_c))as ND, convert(char(25), insp_dt, 120) as Fecha " & _
                '                "from insp_res " & _
                '                "where line_c = '" & LINCON & "' and insp_dt between convert(char(10), dateadd(dd, -1, getdate()), 101) + ' " & hora_ini & "' " & _
                '                "and  convert(char(10), dateadd(dd, -1, getdate()), 101) + ' " & hora_fin & "' and WRKPROC_C='" & ESTCON & "' order by insp_dt"
                '        Else
                '            sql = "select product_no as NoParte, count(prodlbl_no)as Arneses " & _
                '             "from insp_res " & _
                '             "where line_c = '" & LINCON & "' and insp_dt between convert(char(10), getdate(), 101) + ' " & hora_ini & "' " & _
                '             "and  convert(char(10), getdate(), 101) + ' " & hora_fin & "' and WRKPROC_C='" & ESTCON & "' group by product_no"
                '            ds = Consulta_Datos(sql, conexionGACS)
                '            For i = 0 To ds.Tables(0).Rows.Count - 1
                '                GridView1.GroupPanelText = GridView1.GroupPanelText & vbCrLf & ds.Tables(0).Rows(i)(0).ToString.Trim & ": " & ds.Tables(0).Rows(i)(1).ToString.Trim
                '            Next i
                '            ds = New DataSet
                '            sql = "select prodlbl_no as Arnes, caselbl_no as Caja, product_no as NoParte, " & _
                '                 "rtrim(ltrim(cusdesch_c1)) + rtrim(ltrim(cusdesch_c2)) + rtrim(ltrim(intdesch_c))as ND, convert(char(25), insp_dt, 120) as Fecha " & _
                '                 "from insp_res " & _
                '                 "where line_c = '" & LINCON & "' and insp_dt between convert(char(10), getdate(), 101) + ' " & hora_ini & "' " & _
                '                 "and  convert(char(10), getdate(), 101) + ' " & hora_fin & "' and WRKPROC_C='" & ESTCON & "' order by insp_dt"
                '        End If
                '    End If
                'End If
                If sql.Length > 0 Then
                    ds = Consulta_Datos(sql, conexionGACS)
                    GridControl1.DataSource = ds.Tables(0)
                End If
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub
End Class