Imports System.IO.Ports
Imports System.Threading
Imports System.Globalization

Public Class aaids_monitor_im
    Dim sql As String
    Dim CB_CODIGO As String

    Dim Cuenta As Int16
    Dim InsertOk As Boolean
    Dim Valor, PrimeraVez As String
    Dim Det_Turno As Int16
    Dim FechaServer As DateTime
    Dim MetNum As Int16 
    Dim _Cod_Linea_Seleccionada As String
    Dim mETODOPTOC, _VerFoto As Boolean
    Dim _EscalaFoto As Double = 0.2

    Private Sub Porcentaje()
        Try
            Dim TotalRows = 0 'total de renglones del grid
            Dim Asistencias As Int16 ' total de asistencias
            Dim Prcnt = 0 ' porcentaje en base al calculo 
            Dim CuantosRealizan = gv_inserc.RowCount ' total de operadores que realizan metodo


            If gv_inserc.RowCount > 0 Then
                For i As Integer = 0 To gv_inserc.RowCount - 1
                    If gv_inserc.GetRowCellDisplayText(i, "Rslt").Trim = "OK" Then
                        Asistencias = Asistencias + 1
                    End If
                    If gv_inserc.GetRowCellDisplayText(i, "Rslt").Trim <> "NA" Then
                        TotalRows = TotalRows + 1
                    End If
                Next

                TotalRows = CuantosRealizan


                If TotalRows = 0 Then
                    lbl_Porcentaje.Text = "0%"
                Else
                    Prcnt = Math.Round((100 / TotalRows) * Asistencias, 0)
                    lbl_Porcentaje.Text = Prcnt.ToString() & "%"
                End If


            End If
            If Prcnt < 100 Then
                lbl_Porcentaje.ForeColor = Color.Red
            Else
                lbl_Porcentaje.ForeColor = Color.DarkGreen
            End If
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

  

    Public Function Insert_XMinuto(ByRef CB_Codigo As String) As Boolean
        Try
            '  Dim Fechahoy as datetime = now 
            sql = "select * from ERP_AAIDS_INSERTION_METHOD WHERE operator_NO = '" & CB_Codigo & "' and  (CONVERT(varchar(20), crtd_datetime, 120) = CONVERT(varchar(20), GETDATE(), 120))"
            '  sql = "select * from ERP_AAIDS_INSERTION_METHOD WHERE operator_NO = '" & CB_Codigo & "' and  (CONVERT(varchar(20), crtd_datetime, 120) = CONVERT(varchar(20), '" & fechahoy & "', 120))"

            If Existe_Dato(sql, conexionERP) Then  ' regresa true si ya inserto en ese minuto
                Return True
            Else
                Return False 'regresa False si no ha insertado
            End If
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Function
    Private Sub Datos_Empleado(ByRef No_Reloj)
        If VerificaOperadorLinea(No_Reloj) Then

            ' Carga_Foto(CB_CODIGO)
            Timer_Listener.Enabled = True
            PB_Stat.Image = Nothing
        End If
    End Sub
     
    Private Function Asistio(ByRef CB_CODIGO As String) As String
        Try
            sql = "select date from ERP_AAIDS_ATTEND WHERE operator = '" & CB_CODIGO & "' and  Date = LEFT(CONVERT(varchar(10), GETDATE(), 101), 10)"
            Dim ValCons = Consulta_Dato(sql, conexionERP)
            If ValCons <> "" Then
                Return "NG"
            Else
                Return "NA"
            End If
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Function

    Private Function ConsReslt(ByRef Op_no As String) As String
        Try
            sql = "select status from ERP_AAIDS_INSERTION_METHOD WHERE operator_no = '" & Op_no & "' and shift=" & Det_Turno & " AND (LEFT(CONVERT(varchar(10), crtd_datetime, 101), 10) = LEFT(CONVERT(varchar(10), GETDATE(), 101), 10)) and metnum=" & MetNum & " order by status desc"
            Dim ValCons = Consulta_Dato(sql, conexionERP)
            If ValCons <> "" Then
                Return ValCons
            Else
                Return Asistio(Op_no)
            End If
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Function

    Private Sub CargaInserciones2()
        Try
            Dim ds As New DataSet
          

            sql = "  SP_AAIDS_METODO_INSERCION_LINEA '" & _Cod_Linea_Seleccionada & "','" & Det_Turno & "','" & MetNum & "'"

            ds = Consulta_Datos(sql, conexionERP)
            gc_inserc.DataSource = ds.Tables(0)
            If gv_inserc.RowCount > 0 Then

                gv_inserc.BestFitColumns()
            End If

            Porcentaje()
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub CargaLayout(ByVal ds As DataSet)
        Try
         
            pan_Formacion.Controls.Clear()

            For i = 0 To ds.Tables(0).Rows.Count - 1
                If Not ds.Tables(0).Rows(i)("PosX").ToString = "0" Then
                    If ds.Tables(0).Rows(i)("Fecha2").ToString <> "" Then 'punto de cambio
                        
                        InsertarEstacionLayout(ds.Tables(0).Rows(i)("Estacion").ToString, ds.Tables(0).Rows(i)("No_Reloj").ToString, ds.Tables(0).Rows(i)("PosX").ToString, _
                        ds.Tables(0).Rows(i)("PosY").ToString, ds.Tables(0).Rows(i)("Fecha2").ToString, ds.Tables(0).Rows(i)("Foto"), 1, _
                         ds.Tables(0).Rows(i)("IM1"), ds.Tables(0).Rows(i)("IM2"), ds.Tables(0).Rows(i)("TM1"), ds.Tables(0).Rows(i)("TM2"), _
                            ds.Tables(0).Rows(i)("Mq"), ds.Tables(0).Rows(i)("Mt"), ds.Tables(0).Rows(i)("Eq"), ds.Tables(0).Rows(i)("Et"), _
                            ds.Tables(0).Rows(i)("CC"), ds.Tables(0).Rows(i)("PC"), ds.Tables(0).Rows(i)("YK"), ds.Tables(0).Rows(i)("PPH"), ds.Tables(0).Rows(i)("PCT").ToString)

                    Else
                        If Not ds.Tables(0).Rows(i)("Foto") Is Nothing Then
                            If _VerFoto Then
                                InsertarEstacionLayout(ds.Tables(0).Rows(i)("Estacion").ToString, ds.Tables(0).Rows(i)("No_Reloj").ToString, ds.Tables(0).Rows(i)("PosX").ToString, _
                                                                             ds.Tables(0).Rows(i)("PosY").ToString, ds.Tables(0).Rows(i)("Fecha").ToString, ds.Tables(0).Rows(i)("Foto"), 0, _
                                                                             ds.Tables(0).Rows(i)("IM1"), ds.Tables(0).Rows(i)("IM2"), ds.Tables(0).Rows(i)("TM1"), ds.Tables(0).Rows(i)("TM2"), _
                                                                                ds.Tables(0).Rows(i)("Mq"), ds.Tables(0).Rows(i)("Mt"), ds.Tables(0).Rows(i)("Eq"), ds.Tables(0).Rows(i)("Et"), _
                                                                                ds.Tables(0).Rows(i)("CC"), ds.Tables(0).Rows(i)("PC"), ds.Tables(0).Rows(i)("YK"), ds.Tables(0).Rows(i)("PPH"), ds.Tables(0).Rows(i)("PCT").ToString)

                            Else
                                InsertarEstacionLayout(ds.Tables(0).Rows(i)("Estacion").ToString, ds.Tables(0).Rows(i)("No_Reloj").ToString, ds.Tables(0).Rows(i)("PosX").ToString, _
                                                   ds.Tables(0).Rows(i)("PosY").ToString, ds.Tables(0).Rows(i)("Fecha").ToString, Nothing, 0, _
                                                   ds.Tables(0).Rows(i)("IM1"), ds.Tables(0).Rows(i)("IM2"), ds.Tables(0).Rows(i)("TM1"), ds.Tables(0).Rows(i)("TM2"), _
                                                      ds.Tables(0).Rows(i)("Mq"), ds.Tables(0).Rows(i)("Mt"), ds.Tables(0).Rows(i)("Eq"), ds.Tables(0).Rows(i)("Et"), _
                                                      ds.Tables(0).Rows(i)("CC"), ds.Tables(0).Rows(i)("PC"), ds.Tables(0).Rows(i)("YK"), ds.Tables(0).Rows(i)("PPH"), ds.Tables(0).Rows(i)("PCT").ToString)
                            End If
                        Else
                            InsertarEstacionLayout(ds.Tables(0).Rows(i)("Estacion").ToString, ds.Tables(0).Rows(i)("No_Reloj").ToString, ds.Tables(0).Rows(i)("PosX").ToString, _
                                                   ds.Tables(0).Rows(i)("PosY").ToString, ds.Tables(0).Rows(i)("Fecha").ToString, Nothing, 0, _
                         ds.Tables(0).Rows(i)("IM1"), ds.Tables(0).Rows(i)("IM2"), ds.Tables(0).Rows(i)("TM1"), ds.Tables(0).Rows(i)("TM2"), _
                            ds.Tables(0).Rows(i)("Mq"), ds.Tables(0).Rows(i)("Mt"), ds.Tables(0).Rows(i)("Eq"), ds.Tables(0).Rows(i)("Et"), _
                            ds.Tables(0).Rows(i)("CC"), ds.Tables(0).Rows(i)("PC"), ds.Tables(0).Rows(i)("YK"), ds.Tables(0).Rows(i)("PPH"), ds.Tables(0).Rows(i)("PCT").ToString)
                        End If
                    End If
                End If
            Next
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub CargaAsistenciaFormacion()
        Try
            Dim ds As New DataSet


            '   sql = "SP_AAIDS_OPERATORS_LAYOUT '" & _Cod_Linea_Seleccionada & "','" & Det_Turno & "','" & FechaServer.ToShortDateString & "'"
            sql = "SP_AAIDS_OPERATORS_QA_LAYOUT '" & _Cod_Linea_Seleccionada & "','" & Det_Turno & "','" & FechaServer.ToShortDateString & "'"

            Dim fecha As Date = FechaServer.ToShortDateString()
            ds = Consulta_Datos(sql, conexionERP)
            GC_Attend.DataSource = ds.Tables(0)

            If GV_Attend.RowCount > 0 Then
                GV_Attend.BestFitColumns()
                GV_Attend.Columns("Fecha").Visible = False
                GV_Attend.Columns("Fecha2").Visible = False
                GV_Attend.Columns("Foto").Visible = False
                GV_Attend.Columns("PosX").Visible = False
                GV_Attend.Columns("PosY").Visible = False
                GV_Attend.Columns("IM1").Visible = False
                GV_Attend.Columns("IM2").Visible = False
                GV_Attend.Columns("TM1").Visible = False
                GV_Attend.Columns("TM2").Visible = False
                GV_Attend.Columns("Mt").Visible = False
                GV_Attend.Columns("Mq").Visible = False
                GV_Attend.Columns("Eq").Visible = False
                GV_Attend.Columns("Et").Visible = False

                GV_Attend.Columns("PCT").Visible = False

                GV_Attend.Columns("PC").Visible = False
                GV_Attend.Columns("CC").Visible = False
                GV_Attend.Columns("PPH").Visible = False
                GV_Attend.Columns("YK").Visible = False
                'GV_Attend.Columns("FotoPC").Visible = False
                CargaLayout(ds)
            End If

            sql = "select count( distinct operator) from  ERP_AAIDS_ATTEND where line_c = '" & _Cod_Linea_Seleccionada & "' and date = '" & fecha & "' and shift = '" & Det_Turno & "'"
            Dim asistencias As Int32 = Consulta_Dato(sql, conexionERP)

            sql = "select count(distinct operator_no) from  ERP_AAIDS_operators where line = '" & _Cod_Linea_Seleccionada & "' and shift = '" & Det_Turno & "'"
            Dim formacion As Int32 = Consulta_Dato(sql, conexionERP)

            sql = "select isnull(count(operator_no),0) from  ERP_AAIDS_CHANGE_POINTS_CERTIF where line  = '" & _Cod_Linea_Seleccionada & "' and date = '" & fecha & _
            "' and shift = '" & Det_Turno & "'  "
            Dim PtsCamb As Int32 = Consulta_Dato(sql, conexionERP)

            ' GV_Attend.RowCount 'Consulta_Dato(sql, conexionERP) ' Configuration.ConfigurationManager.AppSettings("aaids_monitor_formation")
            lbl_PorcentajeA.Text = asistencias+ptscamb & "/" & formacion
            _var_monitor_attend = asistencias

              lbl_total_pts_cambio.text = ptscamb  & " Pts cambio"

            ds.Dispose()

            TB_reloj.Focus()
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub ColoreaPBX(ByVal NombreCtrl As String, ByVal ColorCtrl As Int16)
        For Each PanelCl As Panel In pan_Formacion.Controls.OfType(Of Panel)()
            If PanelCl.Name = NombreCtrl Then
                Select Case ColorCtrl
                    Case 0 'falta
                        PanelCl.BackColor = Color.Yellow
                    Case 1 'asistencia
                        PanelCl.BackColor = Color.LightBlue
                    Case 2 'Punto de cambio
                        PanelCl.BackColor = Color.PaleGreen
                    Case 3
                        PanelCl.BackColor = Color.PaleGreen
                End Select

            End If
        Next

    End Sub
 

    Private Sub CargaAsistenciaFormacionLite(ByVal NoReloj As String, ByVal Opcion As Integer)
        Try
            Dim ds As New DataSet


            sql = "SP_AAIDS_OPERATORS_QA_LAYOUT '" & _Cod_Linea_Seleccionada & "','" & Det_Turno & "','" & FechaServer.ToShortDateString & "'"

            Dim fecha As Date = FechaServer.ToShortDateString() ' Consulta_Dato("select convert(char(10), getdate(), 101)", conexionERP)
            '    sql = "select distinct OPERATOR_No as No_Reloj, operator_nm as Nombre, Station as Estacion from erp_aaids_operators where line = '" & Linea & "'  AND shift=" & Det_Turno() & "  UNION ALL " & _
            '    "select distinct OPERATOR_No as No_Reloj, operator_nm as Nombre, '' from erp_aaids_change_points where line = '" & Linea & "'   AND shift=" & Det_Turno() & " and date =  LEFT(CONVERT(varchar(10), GETDATE(), 101), 10) order by station"
            ds = Consulta_Datos(sql, conexionERP)
            GC_Attend.DataSource = ds.Tables(0)


            sql = "select count(distinct operator) from  ERP_AAIDS_ATTEND where line_c = '" & _Cod_Linea_Seleccionada & "' and date = '" & fecha & "' and shift = '" & Det_Turno & "'"
            Dim asistencias As Int32 = Consulta_Dato(sql, conexionERP)

            sql = "select isnull(count(operator_no),0) from  ERP_AAIDS_CHANGE_POINTS_CERTIF where line  = '" & _Cod_Linea_Seleccionada & "' and date = '" & fecha & _
            "' and shift = '" & Det_Turno & "' "
            Dim PtsCamb As Int32 = Consulta_Dato(sql, conexionERP)

            Dim formacion As Int32 = GV_Attend.RowCount 'Consulta_Dato(sql, conexionERP) ' Configuration.ConfigurationManager.AppSettings("aaids_monitor_formation")
            lbl_PorcentajeA.Text = asistencias + PtsCamb & "/" & formacion
            _var_monitor_attend = asistencias

            lbl_total_pts_cambio.Text = PtsCamb & " Pts cambio"

            ds.Dispose()

            ColoreaPBX(NoReloj.Trim, Opcion)

            TB_reloj.Focus()
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Function VerificaInsercionOK(ByRef CodeEmpl As String) As Boolean
        '    Dim Fechahoy as datetime = now.toshortdatestring
        sql = "select * from erp_aaids_insertion_method where operator_no = '" & CodeEmpl & "' and status='OK' and line = '" & _Cod_Linea_Seleccionada & "' and shift= " & Det_Turno & _
               " and (LEFT(CONVERT(varchar(10), crtd_datetime, 101), 10) = LEFT(CONVERT(varchar(10), GETDATE(), 101), 10)) and metnum =  " & MetNum ' by ISNUMERIC(SUBSTRING(machine,3,3)) " 
        '     sql = "select * from erp_aaids_insertion_method where operator_no = '" & CodeEmpl & "' and status='OK' and shift= " & Det_Turno & _
        '        " and (LEFT(CONVERT(varchar(10), crtd_datetime, 101), 10) = '" & Fechahoy & "' and metnum =  " & MetNum 
        If Existe_Dato(sql, conexionERP) Then 'si ya inserto correctamente
            LimpiarCampos()
            Return True
        Else                                            ' si no ha realizado crrectamente el metodo
            Return False
        End If
    End Function

    Private Function VerificaOperador(ByRef CodeEmpl As String) As Boolean
        Try
            sql = "select * from erp_aaids_operators where operator_no = '" & CodeEmpl & "'  and line='" & _Cod_Linea_Seleccionada & "' and shift=  " & Det_Turno  ' order by RIGHT(rtrim(ltrim(machine)),2)+0"' by ISNUMERIC(SUBSTRING(machine,3,3)) " 
            If Consulta_Dato(sql, conexionERP) <> "" Then 'si Pertenece a la linea
                Return True
            Else ' si no pertenece a la linea
                DevExpress.XtraEditors.XtraMessageBox.Show("Este operador no pertenece a la linea", "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Return False
            End If
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Function

    Private Function VerificaOperadorLinea(ByRef CodeEmpl As String) As Boolean
        Dim dse As DataSet
        Try
            sql = "select * from erp_aaids_operators where operator_no = '" & CodeEmpl & "' and insertion='s' and line='" & _Cod_Linea_Seleccionada & "' and shift=  " & Det_Turno  ' order by RIGHT(rtrim(ltrim(machine)),2)+0"' by ISNUMERIC(SUBSTRING(machine,3,3)) " 
            dse = Consulta_Datos(sql, conexionERP)
            If dse.Tables(0).Rows.Count > 0 Then
                lbl_IM_Estacion.Text = dse.Tables(0).Rows(0)("Station").ToString
                Lbl_IM_Operador.Text = dse.Tables(0).Rows(0)("Operator_nm").ToString
                Return True
            Else ' si no pertenece a la linea --punto de cambio normal
                sql = "select * from ERP_AAIDS_CHANGE_POINTS_CERTIF where operator_no = '" & CodeEmpl & "'   and line='" & _Cod_Linea_Seleccionada & "' and  CONVERT(varchar(10), DATE, 101)  =   CONVERT(varchar(10), GETDATE(), 101)   "   ' order by RIGHT(rtrim(ltrim(machine)),2)+0"' by ISNUMERIC(SUBSTRING(machine,3,3)) " 
                dse = Consulta_Datos(sql, conexionERP)
                If dse.Tables(0).Rows.Count > 0 Then
                    lbl_IM_Estacion.Text = dse.Tables(0).Rows(0)("Station").ToString
                    Lbl_IM_Operador.Text = dse.Tables(0).Rows(0)("Operator_nm").ToString
                    ' Carga_Foto(CB_CODIGO)
                    Return True
                Else 'punto de cambio temporal
                    sql = "select * from ERP_AAIDS_CHANGE_POINTS_TEMP where operator_no = '" & CodeEmpl & "'   and line_C ='" & _Cod_Linea_Seleccionada & "' and  CONVERT(varchar(10), START_dT, 101)  =   CONVERT(varchar(10), GETDATE(), 101)   "   ' order by RIGHT(rtrim(ltrim(machine)),2)+0"' by ISNUMERIC(SUBSTRING(machine,3,3)) " 
                    dse = Consulta_Datos(sql, conexionERP)
                    If dse.Tables(0).Rows.Count > 0 Then
                        lbl_IM_Estacion.Text = dse.Tables(0).Rows(0)("Station").ToString
                        Lbl_IM_Operador.Text = dse.Tables(0).Rows(0)("Operator_nm").ToString
                        ' Carga_Foto(CB_CODIGO)
                        Return True
                    Else ' punto de cambio etto
                        sql = "select * from erp_aaids_checklist_PuntosCambioMMM where Entrenamiento = '" & CodeEmpl & "'   and area='" & _Cod_Linea_Seleccionada & "' and  CONVERT(varchar(10), FECHA, 101) =   CONVERT(varchar(10), GETDATE(), 101)   "   ' order by RIGHT(rtrim(ltrim(machine)),2)+0"' by ISNUMERIC(SUBSTRING(machine,3,3)) " 
                        dse = Consulta_Datos(sql, conexionERP)
                        If dse.Tables(0).Rows.Count > 0 Then
                            lbl_IM_Estacion.Text = dse.Tables(0).Rows(0)("Estacion").ToString
                            Lbl_IM_Operador.Text = "Entrenamiento"
                            ' Carga_Foto(CB_CODIGO)
                            Return True
                        Else
                            LimpiarCampos()
                            DevExpress.XtraEditors.XtraMessageBox.Show("Este operador no pertenece a la linea, o no debe realizar el metodo", "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
                            Return False
                        End If
                    End If
                End If

            End If
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Function

    Private Sub LimpiarCampos()
        CB_CODIGO = ""
        TB_Codigo_Empl.Text = ""
        lbl_IM_Estacion.Text = "-"
        Lbl_IM_Operador.Text = "-"

        InsertOk = False
        Timer_Listener.Enabled = False

        PB_Stat.Image = Nothing
        PB1.Visible = False

    End Sub

    Private Sub LimpiarEncinte()
        CB_CODIGO = ""
        te_eNoReloj.Text = ""
        lbl_eEstacion.Text = ""
        lbl_eNOmbre.Text = "-"

        InsertOk = False
        '  pe_eFoto.Image = Nothing
        pb_eImg.Image = Nothing
        Timer2.Enabled = False
    End Sub

    Private Sub InsertaRegistro(ByRef Rslt As String)
        Try
            If Lbl_IM_Operador.Text.Trim <> "" Then
                If Not VerificaInsercionOK(CB_CODIGO) Then
                    If Not Insert_XMinuto(CB_CODIGO) Then

                        sql = "insert into erp_aaids_insertion_method values('" & _Cod_Linea_Seleccionada & "','" & CB_CODIGO & "','" & Lbl_IM_Operador.Text.Trim & "','" & Rslt & "','" & Det_Turno & "',GETDATE()," & MetNum & ") "
                        Executa_Query(sql, conexionERP)
                        CargaInserciones2()
                    End If
                Else
                    DevExpress.XtraEditors.XtraMessageBox.Show("El operador ya realizo correctamente el Metodo hoy ", "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    '  XtraTabControl2.SelectedTabPageIndex = 0
                End If
            End If
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Function FormatoNoGafete(ByRef CveGafete As String) As Integer
        Try
            Dim VRetorno As String = "0"
            Dim Caracter As Char
            If IsNumeric(CveGafete) Then
                VRetorno = CveGafete
            Else
                For i As Integer = 0 To CveGafete.Trim.Length - 1
                    Caracter = CveGafete(i)
                    If IsNumeric(Caracter) Then
                        VRetorno += CveGafete(i)
                    End If
                Next
            End If
            Return Convert.ToInt32(VRetorno)
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Function

    Public Sub CargaOperadores()
        Dim ds As New DataSet
        Dim FTurno As String
        If RB_1T.Checked Then
            FTurno = "1"
            CB_Fturno.SelectedIndex = 0
        Else
            CB_Fturno.SelectedIndex = 1
            FTurno = "2"
        End If
        sql = "select RTRIM(operator_no) as NoEmpl, RTRIM(operator_nm) as Nombre, RTRIM(A.station) as Estacion, insertion as Ins, a.TAPE AS Enc, ISNULL(B.PPH,0) PPH," & _
        " ISNULL(B.Yokoten,0)YOKOTEN,ISNULL(B.C_Features,0) CARACT_CRIT,ISNULL(C_Process,0) PROC_CRIT,ISNULL(WP064,0) WP_064 " & _
        " from erp_aaids_operators A LEFT JOIN ERP_AAIDS_STATIONS_QA_VISUAL B ON A.Line = B.Line_c AND A.Station = B.Station AND A.Shift = B.Shift where line = '" & _Cod_Linea_Seleccionada & "' and A.shift = " & FTurno
        ds = Consulta_Datos(sql, conexionERP)
        GC_Formacion.DataSource = ds.Tables(0)
        If GV_Formacion.RowCount > 0 Then
            GV_Formacion.BestFitColumns()
        End If
        lbl_NoOpera.Text = GV_Formacion.RowCount & " Estaciones"
    End Sub



    Public Sub CargaEstaciones()
        Dim ds As New DataSet
        Try
            sql = "select rtrim(ltrim(station)) as Estacion from erp_aaids_stations order by station"
            ds = Consulta_Datos(sql, conexionERP)
            LookUp_estacion.Properties.DisplayMember = "Estacion"
            LookUp_estacion.Properties.DataSource = ds.Tables(0)

            lu_qa_estacion.Properties.DisplayMember = "Estacion"
            lu_qa_estacion.Properties.DataSource = ds.Tables(0)


            sql = "select rtrim(ltrim(station_mst)) as Estacion from   ERP_AAIDS_STATIONS_DYNALISTENER order by station_mst"
            ds = Consulta_Datos(sql, conexionERP)
            lu_dEstacion.Properties.DisplayMember = "Estacion"
            lu_dEstacion.Properties.DataSource = ds.Tables(0)
        Catch ex As Exception
            Throw New Exception(ex.Message)
        End Try



    End Sub


    Private Sub ValidaFoto()
        Dim valor, escala As String
        Try
            sql = "SELECT VALOR FROM     ERP_AAIDS_SETTINGS WHERE PARAMETRO = '" & _var_monitor_line & "FOTOS'"
            valor = Consulta_Dato(sql, conexionERP)
            If valor = "N" Then
                _VerFoto = False
            End If


            sql = "SELECT VALOR FROM     ERP_AAIDS_SETTINGS WHERE PARAMETRO = 'EscalaFotos'"
            escala = Consulta_Dato(sql, conexionERP)
            If escala <> "" Then
                _EscalaFoto = escala
            End If

        Catch ex As Exception
            Throw New Exception(ex.Message)
        End Try
    End Sub

    Private Sub aaids_im_principal_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Try
            _Cod_Linea_Seleccionada = _var_monitor_line

            Thread.CurrentThread.CurrentCulture = CultureInfo.CreateSpecificCulture("en-US")
            Thread.CurrentThread.CurrentCulture.DateTimeFormat.DateSeparator = "/"
            Thread.CurrentThread.CurrentCulture.DateTimeFormat.ShortDatePattern = "MM/dd/yyyy"
            Thread.CurrentThread.CurrentCulture.DateTimeFormat.ShortTimePattern = "H:mm tt"
            Thread.CurrentThread.CurrentCulture.DateTimeFormat.LongTimePattern = "HH:mm:ss"
            InsertOk = False
            PrimeraVez = True
            MetNum = 1
            '--------------------------------------------------------------------------------------
            '************************************************************************************************
            Dim PB_CC As PictureBox = New PictureBox
            Dim PB_PC As PictureBox = New PictureBox
            Dim PB_YK As PictureBox = New PictureBox
            Dim PB_PPH As PictureBox = New PictureBox

            PB_CC.BackgroundImage = Image.FromFile(Application.StartupPath & "\Images\cc.png")
            PB_PC.BackgroundImage = Image.FromFile(Application.StartupPath & "\Images\pc.png")
            PB_YK.BackgroundImage = Image.FromFile(Application.StartupPath & "\Images\yk.png")
            PB_PPH.BackgroundImage = Image.FromFile(Application.StartupPath & "\Images\pph.png")
            '************************************************************************************************
            _VerFoto = True
            ValidaFoto()
            Det_Turno = Determina_Turno_IM()


            _var_monitor_Server_dt = Consulta_Dato("SELECT GETDATE()", conexionERP) ' obtenemos la fecha actual
            FechaServer = _var_monitor_Server_dt 'la asignamos a una variable que esta activa mientras el form este abierto

            If FechaServer.Hour < 6 Then  ' si la hora actual es menor a las 6 AM, la fecha se le quita un dia 
                FechaServer = FechaServer.AddDays(-1)
            End If
            lbl_fechaTurno.Text = FechaServer.ToShortDateString

            mETODOPTOC = False
            ' conexionTRESS = Configuration.ConfigurationManager.ConnectionStrings("TRESS_cnn").ConnectionString

            SerialPort1.PortName = Configuration.ConfigurationManager.AppSettings("aaids_monitor_im_port")
            RB_1M.Checked = True
            CargaEstaciones() 'llena look up de estaciones
            CargaInserciones2() 'carga tabla metodo de insecion
            CargaAsistenciaFormacion()    'carga tabla de asistencia

            CargaOperadores()   'carga tabla de formacion

            Text = "AAIDS - Metodo de Insercion (Linea: " & _Cod_Linea_Seleccionada & ".  " & FechaServer.ToLongDateString() & " Turno " & Det_Turno & ")"

            My.Computer.Ports.SerialPortNames.ToArray()
            If SerialPort1.IsOpen Then
                DevExpress.XtraEditors.XtraMessageBox.Show("El puerto ya se encuentra abierto. No se podra realizar el metodo de insercion", "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
                XtraTabControl2.TabPages(1).PageEnabled = False
                'Close()
                Exit Sub
            Else
                Try
                    SerialPort1.Open()
                Catch ex As Exception
                    DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message & " No se podra realizar el metodo de insercion", "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    ' XtraTabControl2.TabPages(1).PageEnabled = False
                End Try
            End If

            If Me.Width > 1800 Then
                GC_Attend.Visible = True
                btn_Contraer.Visible = False
            End If

            If _Cod_Linea_Seleccionada = "0000" Then
                btn_AdminLayout.Enabled = False
                GC_Attend.Visible = True
            End If

            Dim blankContextMenu = New ContextMenuStrip()
            TB_Codigo_Empl.ContextMenuStrip = blankContextMenu
            de_miFecha.DateTime = DateTime.Now
            Cuenta = 0
            PB_Stat.SizeMode = PictureBoxSizeMode.Zoom
            XtraTabControl2.SelectedTabPageIndex = 0
            RB_1M.Checked = True
            Timergafete.Enabled = True
            _var_monitor_admin_usr = False
            EnfocaTB()
            gct_Encinte.Visible = False
            te_eNoReloj.Enabled = True

        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub


    Public Sub Metodo_Insercion()
        CB_CODIGO = FormatoNoGafete(TB_Codigo_Empl.Text.Trim)
        If RelizaMetodo(CB_CODIGO) Then
            Datos_Empleado(CB_CODIGO)
            If TresHorasDespues(CB_CODIGO) Then

            Else
                ' XtraTabControl2.SelectedTabPageIndex = 0
                DevExpress.XtraEditors.XtraMessageBox.Show("Deben pasar 3 horas para realizar el segundo metodo", "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Exit Sub
            End If
        Else
            DevExpress.XtraEditors.XtraMessageBox.Show("No esta registrado para realizar el metodo de insercion", "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
            ' XtraTabControl2.SelectedTabPageIndex = 0
            Exit Sub
        End If
    End Sub

    Private Sub TB_Codigo_Empl_KeyDown(ByVal sender As System.Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles TB_Codigo_Empl.KeyDown
        Try
            If TB_Codigo_Empl.TextLength > 1 Then
                If e.KeyCode = 13 Then
                    mETODOPTOC = False

                    If Not TB_Codigo_Empl.Text.Contains("A") And Not TB_Codigo_Empl.Text.Contains("a") Then
                        DevExpress.XtraEditors.XtraMessageBox.Show("Por favor escanee su gafete", "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)

                        Exit Sub
                    End If
                    Metodo_Insercion()
                End If
            End If
            If e.KeyCode = 27 Then
                LimpiarCampos()
            End If
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub TimerColor_Tick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Timer_Listener.Tick
        Try
            If SerialPort1.IsOpen Then
                If SerialPort1.CDHolding Then
                    Cuenta = Cuenta + 1
                    PB1.Visible = True
                    If (Cuenta * 20) < 100 Then
                        PB1.Value = Cuenta * 25
                    End If
                    If Cuenta = 10 Then
                        Lbl_Mensaje.Text = "Su insercion fue:"
                        PB_Stat.Image = Image.FromFile("SOK.png")
                        ' ReproduceSonido(1)
                        InsertaRegistro("OK")
                        Timer2.Enabled = True
                    End If
                Else
                    Cuenta = 0
                    PB1.Visible = False
                End If

                If SerialPort1.DsrHolding Then 'Pines 4 y 6
                    '  ReproduceSonido(0)
                    Lbl_Mensaje.Text = "Su insercion fue:"
                    PB_Stat.Image = Image.FromFile("SNG.png")
                    PB1.Value = 0
                    PB1.Visible = False
                    InsertaRegistro("NG")

                End If
            End If
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try

    End Sub

    Private Sub ReproduceSonido(ByVal Tipo As Int16)
        Dim Sonido = ""
        If Tipo = 1 Then 'Sonido Ok
            Sonido = "wok.wav"

        Else 'Sonido NG
            Sonido = "wng.wav"
        End If
        If System.IO.File.Exists(Sonido) Then
            My.Computer.Audio.Play(Sonido)
        End If
    End Sub

    Private Sub SimpleButton2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        '  Dim NForm As New aaids_monitor_change_points
        '  NForm.Show()
    End Sub

    Private Sub SimpleButton3_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles SimpleButton3.Click
        Try
            Dim Insercion
            If CE_Actualiza_IM.Checked Then
                Insercion = "S"
            Else
                Insercion = "N"
            End If
            sql = "update ERP_AAIDS_OPERATORS set insertion = '" & Insercion & "' WHERE operator_no = '" & TE_Actualiza_IM.Text & "'"
            Executa_Query(sql, conexionERP)
            ' CargaInserciones2()
            SimpleButton3.Enabled = False
            CE_Actualiza_IM.Checked = False
            TE_Actualiza_IM.Text = ""
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub SimpleButton1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles SimpleButton1.Click
        Dim MetNumC = "1"
        If rb_CRslt2.Checked Then
            MetNumC = "2"
        End If
        If de_miFecha.Text <> "" Then
            Dim ds As New DataSet
            Try
                lbl_lider_insercion.Text = ""

                sql = "select  OPERATOR_No as No_Reloj, rtrim(operator_nm) as Nombre, RIGHT(CONVERT(varchar(20),crtd_datetime,100),8) as Hora, status from erp_aaids_insertion_method " & _
                 "where line = '" & _Cod_Linea_Seleccionada & "' and shift = " & CB_turno.Text & " and CONVERT(varchar(10), crtd_datetime, 101) = CONVERT(varchar(10),  '" & de_miFecha.Text & "',101 )  and metnum = " & MetNumC & "   order by OPERATOR_No, crtd_datetime"
               
                sql = "[SP_AAIDS_METODO_INSERCION_REPORTE] '" & _Cod_Linea_Seleccionada & "','" & de_miFecha.Text & "','" & CB_turno.Text & "','" & MetNumC & "' "

                 ds = Consulta_Datos(sql, conexionERP)
                gc_iReporte.DataSource = ds.Tables(0)
                gv_iReporte.BestFitColumns()

                sql = " select CONVERT(VARCHAR(6),Operator_no)+ '-' +operator_nm from [ERP_AAIDS_INSERTION_METHOD_LEADER_DTL] where line_c = '" & _
               _Cod_Linea_Seleccionada & "' and shift = '" & CB_turno.Text & "' and Met_Num = '" & MetNumC & "' and Crtd_Datetime between '" & _
               de_miFecha.DateTime.ToShortDateString & " 06:00' and '" & de_miFecha.DateTime.AddDays(1).ToShortDateString & " 06:00' "
                lbl_lider_insercion.Text = Consulta_Dato(sql, conexionERP)
            Catch ex As Exception
                DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End If
    End Sub

    

    Private Sub GridView1_RowCellStyle(ByVal sender As System.Object, ByVal e As DevExpress.XtraGrid.Views.Grid.RowCellStyleEventArgs) Handles gv_inserc.RowCellStyle
        Try
            If e.Column.ColumnHandle = 3 Then
                e.Appearance.ForeColor = Color.White
                If e.CellValue.ToString = "OK" Then
                    e.Appearance.BackColor = Color.Green
                Else
                    e.Appearance.BackColor = Color.Red
                End If
            End If

        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub aaids_im_principal_FormClosing(ByVal sender As System.Object, ByVal e As System.Windows.Forms.FormClosingEventArgs) Handles MyBase.FormClosing
        Try
            SerialPort1.Close()
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)

        End Try


    End Sub

    Private Sub GridView3_RowCellStyle(ByVal sender As System.Object, ByVal e As DevExpress.XtraGrid.Views.Grid.RowCellStyleEventArgs) Handles gv_iReporte.RowCellStyle
        Try
            If e.Column.ColumnHandle = 3 Then
                e.Appearance.ForeColor = Color.White
                If e.CellValue.ToString = "OK" Then
                    e.Appearance.BackColor = Color.Green
                Else
                    e.Appearance.BackColor = Color.Red
                End If
            End If
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub CleanMethod()
        If XtraTabControl2.SelectedTabPageIndex = 2 Then
            gct_Encinte.Visible = True
            LimpiarEncinte()
            te_eNoReloj.Focus()
        Else
            PB_Stat.Image = Nothing
            Lbl_Mensaje.Text = "Escanee su gafete:"
            gct_LiderInsercion.Visible = True

            LimpiarCampos()
            te_iLider.Focus()

        End If
        Timer2.Enabled = False

    End Sub

    Private Function RelizaMetodo(ByRef No_Reloj As String) As Boolean
        Try


            sql = "select insertion from erp_aaids_operators where line = '" & _Cod_Linea_Seleccionada & "' and operator_no = '" & No_Reloj & "' and shift= " & Det_Turno   ' by ISNUMERIC(SUBSTRING(machine,3,3)) " 
            If Consulta_Dato(sql, conexionERP) = "S" Then 'si existe en la formaicon inicial
                Return True
            Else                                            ' si no existe en la formacion inicial
                sql = " SP_AAIDS_VALIDA_METODO_INSERCION '" & _Cod_Linea_Seleccionada & "', '" & No_Reloj & "'  "
                If Consulta_Dato(sql, conexionERP).Contains("S") Then 'si es pto de cambio en estacion con insercion
                    mETODOPTOC = True
                    Return True
                Else                                            ' si no existe en la formacion inicial
                    Return False
                End If
            End If
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return False
        End Try
    End Function

    Public Function FtoNombre(ByRef Nombre) As String
        Try
            If Nombre.ToString.Contains(",") Then
                Dim VRetorno = Nombre.ToString.Split(",")
                Return VRetorno(0) & "," & vbCrLf & VRetorno(1)
            Else
                Return Nombre
            End If

        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Function

    Private Function TresHorasDespues(ByVal Empleado As String) As Boolean
        Dim FechaHoy As DateTime = Consulta_Dato("select getdate()", conexionERP)  'se requiere fecha y hora actual
        FechaHoy = Now
        ' se consulta con la fecha server para cuando revisen despues de las 00 horas
        sql = "select crtd_datetime from erp_aaids_insertion_method where operator_no = '" & Empleado & "' and status='OK' and shift= " & Det_Turno & _
             " and (LEFT(CONVERT(varchar(10), crtd_datetime, 101), 10) = LEFT(CONVERT(varchar(10), '" & FechaServer & "', 101), 10)) and metnum =1"

        Dim ds As DataSet
        ds = Consulta_Datos(sql, conexionERP)
        If ds.Tables(0).Rows.Count > 0 Then
            Dim FechaUltimoEscaneoOK As DateTime = ds.Tables(0).Rows(0)(0)
            FechaUltimoEscaneoOK = FechaUltimoEscaneoOK.AddHours(3)
            If FechaHoy > FechaUltimoEscaneoOK Then
                Return True ' VERDADERO SI YA PASARON 3 HORAS DESDE LA ULTIMA INSERCION OK
            Else
                Return False
            End If
        Else
            Return True
        End If

    End Function

    Private Function TresHorasDespuesEncinte(ByVal Empleado As String) As Boolean
        Dim FechaHoy As DateTime = Consulta_Dato("select getdate()", conexionERP)  'se requiere fecha y hora actual

        ' se consulta con la fecha server para cuando revisen despues de las 00 horas
        sql = "select crtd_datetime from ERP_AAIDS_TAPE_METHOD where operator_no = '" & Empleado & "' and status='OK' and shift= " & Det_Turno & _
             " and (LEFT(CONVERT(varchar(10), crtd_datetime, 101), 10) = LEFT(CONVERT(varchar(10), '" & FechaServer & "', 101), 10)) and metnum =1"
        Dim ds As DataSet
        ds = Consulta_Datos(sql, conexionERP)
        If ds.Tables(0).Rows.Count > 0 Then
            Dim FechaUltimoEscaneoOK As DateTime = ds.Tables(0).Rows(0)(0)
            FechaUltimoEscaneoOK = FechaUltimoEscaneoOK.AddHours(3)
            If FechaHoy > FechaUltimoEscaneoOK Then
                Return True ' VERDADERO SI YA PASARON 3 HORAS DESDE LA ULTIMA INSERCION OK
            Else
                Return False
            End If
        Else
            Return True
        End If

    End Function

    Private Sub TB_reloj_KeyDown(ByVal sender As System.Object, ByVal e As System.Windows.Forms.KeyEventArgs)
        If e.KeyCode = 27 Then
            TB_reloj.Text = ""
        End If
    End Sub

    Private Sub XtraTabControl2_SelectedPageChanged(ByVal sender As System.Object, ByVal e As DevExpress.XtraTab.TabPageChangedEventArgs) Handles XtraTabControl2.SelectedPageChanged
        Dim HoraActual As DateTime
        Try

            pnl_admin.Visible = True

            If XtraTabControl2.SelectedTabPageIndex = 4 Then

                HoraActual = Consulta_Dato("select getdate()", conexionERP)

                If HoraActual.Hour = 16 Then
                    If HoraActual.Minute < 30 Then
                        lbl_turnAct.Text = "1"
                    Else
                        lbl_turnAct.Text = "2"
                    End If
                Else
                    If HoraActual.Hour > 15 Then
                        lbl_turnAct.Text = "2"
                    Else
                        If HoraActual.Hour = 6 Then
                            If HoraActual.Minute < 30 Then
                                lbl_turnAct.Text = "2"
                            Else
                                lbl_turnAct.Text = "1"
                            End If
                        Else
                            If HoraActual.Hour < 6 Then
                                lbl_turnAct.Text = "2"
                            Else
                                lbl_turnAct.Text = "1"

                            End If
                        End If
                    End If

                End If


            End If



            If XtraTabControl2.SelectedTabPageIndex = 0 Then
                TB_reloj.Text = ""
                TB_reloj.Focus()
            End If

            If XtraTabControl2.SelectedTabPageIndex = 2 Then

                'sql = "select * from ERP_AAIDS_TAPE_METHOD_LEADER_DTL where line_c ='" & _Cod_Linea_Seleccionada & "' and met_num = '" & MetNum & "' and shift = '" & Det_Turno & "' and convert(varchar(10), crtd_datetime,101) = convert(varchar(10), getdate(),101) "
                'If Existe_Dato(sql, conexionERP) Then
                '    gct_Encinte.Visible = False
                '    te_eNoReloj.Enabled = True

                'Else

                'End If
                gct_Encinte.Visible = True
                te_eNoReloj.Enabled = False

                te_meLider.Focus()

            End If


            If XtraTabControl2.SelectedTabPageIndex = 1 Then

                'sql = "select * from [ERP_AAIDS_INSERTION_METHOD_LEADER_DTL] where line_c ='" & _Cod_Linea_Seleccionada & "' and met_num = '" & MetNum & "' and shift = '" & Det_Turno & "' and convert(varchar(10), crtd_datetime,101) = convert(varchar(10), getdate(),101) "
                'If Existe_Dato(sql, conexionERP) Then
                '    gct_LiderInsercion.Visible = False


                'Else


                'End If
                gct_LiderInsercion.Visible = True


                te_iLider.Focus()
            Else
                TB_Codigo_Empl.Focus()

            End If
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub GV_Attend_RowStyle(ByVal sender As System.Object, ByVal e As DevExpress.XtraGrid.Views.Grid.RowStyleEventArgs) Handles GV_Attend.RowStyle
        Try
            If GV_Attend.GetRowCellValue(e.RowHandle, "PCT").ToString <> "" Then
                e.Appearance.BackColor = Color.DarkSeaGreen
            Else
                If GV_Attend.GetRowCellValue(e.RowHandle, "Et").ToString = "1" Then
                    e.Appearance.BackColor = Color.Orange
                Else

                    If GV_Attend.GetRowCellValue(e.RowHandle, "Fecha").ToString <> "" Then ' Asistio(GV_Attend.GetRowCellDisplayText(e.RowHandle, "No_Reloj")) <> "NA" Then
                        e.Appearance.BackColor = Color.LightBlue
                        ' e.Appearance.BackColor2 = Color.PaleGreen
                    Else
                        If GV_Attend.GetRowCellValue(e.RowHandle, "Fecha2").ToString <> "" Then
                            e.Appearance.BackColor = Color.PaleGreen
                        Else
                            e.Appearance.BackColor = Color.Yellow
                        End If
                        'e.Appearance.BackColor2 = Color.LemonChiffon
                    End If
                End If
            End If
        Catch ex As Exception
            '     DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Cursor = Cursors.Default
        End Try
    End Sub



    Private Sub Btn_agregar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Btn_agregar.Click
        Dim nombre, inserta, encinta As String

        If DxVP.Validate() Then
            Try
                If _Cod_Linea_Seleccionada <> "0000" Then ' cuando no es la linea comun
                    sql = "SELECT * FROM erp_aaids_operators WHERE LINE = '" & _Cod_Linea_Seleccionada & "' AND STATION = '" & LookUp_estacion.Text.Trim & "' AND SHIFT = '" & CB_Fturno.SelectedIndex + 1 & "'"
                    If Existe_Dato(sql, conexionERP) Then
                        DevExpress.XtraEditors.XtraMessageBox.Show("No se pueden agregar dos empleados en la misma estacion. Favor de verificar", "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)

                        TB_empleado.Text = ""
                        Exit Sub
                    End If
                End If


                If Check_insercion.Checked Then
                    inserta = "S"
                Else
                    inserta = "N"
                End If

                If Check_encinte.Checked Then
                    encinta = "S"
                Else
                    encinta = "N"
                End If


                sql = "select * from erp_aaids_operators where operator_no = '" & TB_empleado.Text & "'"
                Dim ds As DataSet
                ds = Consulta_Datos(sql, conexionERP)

                If ds.Tables(0).Rows.Count > 0 Then 'Ya existe el operador
                    Dim _LineaAnt, _TurnoAnt As String
                    _LineaAnt = ds.Tables(0).Rows(0)("Line").ToString.Trim
                    _TurnoAnt = ds.Tables(0).Rows(0)("Shift").ToString
                    If _LineaAnt = _Cod_Linea_Seleccionada Then 'REGISTRADO EN LA MISMA LINEA
                        If Not chk_doblesta.Checked Then
                            If DevExpress.XtraEditors.XtraMessageBox.Show("El operador ya ha sido dado de alta en esta linea en turno: " & _TurnoAnt & vbCrLf & _
                                                                          "¿Desea cambiarlo al turno seleccionado?", "AAIDS", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = Windows.Forms.DialogResult.Yes Then

                                sql = "update erp_aaids_operators set shift = '" & CB_Fturno.SelectedIndex + 1 & "', station = '" & LookUp_estacion.Text.Trim & _
                                "', insertion =  '" & inserta & "',tape =  '" & encinta & "'  where operator_no = '" & TB_empleado.Text & "' "
                                Executa_Query(sql, conexionERP)
                                CargaOperadores()
                            End If
                            TB_empleado.Text = ""
                            Exit Sub
                        End If

                    Else
                        If lbl_idCertif.Text <> "" Then
                            sql = "SP_AAIDS_VALIDA_OPERADOR_CERTIFICADO '" & lbl_idCertif.Text & "', '" & TB_empleado.Text.Trim & "'"
                            If Not Existe_Dato(sql, conexionERP) Then
                                DevExpress.XtraEditors.XtraMessageBox.Show("Operador no esta certificado para esta estacion", "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
                                Exit Sub
                            End If
                        End If

                        'registrado en otra linea
                        ' If DevExpress.XtraEditors.XtraMessageBox.Show("El operador ya esta dado de alta en otra linea: " & _LineaAnt & vbCrLf & "¿Desea agregarlo en esta linea tambien?", "AAIDS", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = Windows.Forms.DialogResult.No Then
                        If DevExpress.XtraEditors.XtraMessageBox.Show("El operador ya esta dado de alta en otra linea: " & _LineaAnt & vbCrLf & _
                                                                   "¿Desea registrarlo tambien en esta linea " & _var_monitor_line & "?", "AAIDS", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = Windows.Forms.DialogResult.Yes Then

                            nombre = Consulta_Dato("select prettyname from erp_aaids_colabora where cb_codigo = '" & TB_empleado.Text & "'", conexionERP)
                            sql = "insert into erp_aaids_operators values('" & _Cod_Linea_Seleccionada & "','" & TB_empleado.Text & "','" & nombre & _
                            "','" & LookUp_estacion.Text.Trim & "','" & CB_Fturno.SelectedIndex + 1 & "','" & inserta & "','" & encinta & "')"
                            Executa_Query(sql, conexionERP)
                            CargaOperadores()
                        End If
                        TB_empleado.Text = ""
                        Exit Sub


                    End If


                End If


                sql = "select prettyname from erp_aaids_colabora where cb_codigo = '" & TB_empleado.Text & "'"
                If Existe_Dato(sql, conexionERP) Then
                    nombre = Consulta_Dato(sql, conexionERP)

                    If lbl_idCertif.Text <> "" Then
                        sql = "SP_AAIDS_VALIDA_OPERADOR_CERTIFICADO '" & lbl_idCertif.Text & "', '" & TB_empleado.Text.Trim & "'"
                        If Not Existe_Dato(sql, conexionERP) Then
                            DevExpress.XtraEditors.XtraMessageBox.Show("Operador no esta certificado para esta estacion", "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
                            Exit Sub
                        End If
                    End If


                    sql = "insert into erp_aaids_operators values('" & _Cod_Linea_Seleccionada & "','" & TB_empleado.Text & "','" & nombre & _
                    "','" & LookUp_estacion.Text.Trim & "','" & CB_Fturno.SelectedIndex + 1 & "','" & inserta & "','" & encinta & "')"
                    Executa_Query(sql, conexionERP)
                    CargaOperadores()
                    Check_insercion.Checked = False
                    TB_empleado.Text = ""
                    TB_empleado.Focus()
                Else
                    DevExpress.XtraEditors.XtraMessageBox.Show("Operador no se ha importado del TRESS. Favor de verificar", "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)


                    TB_empleado.Text = ""
                End If

            Catch ex As Exception
                DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End If
    End Sub

    Private Sub Btn_eliminar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Btn_eliminar.Click
        Dim cod_empl As String = GV_Formacion.GetRowCellValue(GV_Formacion.FocusedRowHandle, "NoEmpl").ToString.Trim
        Try
            If DevExpress.XtraEditors.XtraMessageBox.Show("Desea eliminar al empleado " & cod_empl, "AAIDS", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = Windows.Forms.DialogResult.Yes Then
                sql = "delete erp_aaids_operators where operator_no = '" & cod_empl & "' and line = '" & _Cod_Linea_Seleccionada & "'"
                Executa_Query(sql, conexionERP)

                sql = "delete erp_aaids_attend where operator = '" & cod_empl & "' and date = '" & FechaServer.ToShortDateString & "'"
                Executa_Query(sql, conexionERP)

                sql = "DELETE FROM  ERP_AAIDS_CHANGE_POINTS_CERTIF WHERE DATE   = '" & FechaServer.ToShortDateString & "' AND OPERATOR_ANT = '" & cod_empl & "'  "
                Executa_Query(sql, conexionERP)

                CargaOperadores()
                DevExpress.XtraEditors.XtraMessageBox.Show("Registro actualizado", "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Information)
            End If
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try

    End Sub

    Private Sub TE_Actualiza_IM_KeyPress(ByVal sender As System.Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles TE_Actualiza_IM.KeyPress
        Try
            Dim No_RelojA
            If TE_Actualiza_IM.Text.Length > 0 Then
                If e.KeyChar = Chr(13) Then
                    No_RelojA = FormatoNoGafete(TE_Actualiza_IM.Text)
                    If VerificaOperador(No_RelojA) Then
                        sql = "select insertion from erp_aaids_operators where operator_no = '" & No_RelojA & "'"
                        If Consulta_Dato(sql, conexionERP) = "S" Then
                            CE_Actualiza_IM.Checked = True
                        End If
                        TE_Actualiza_IM.Text = No_RelojA
                        SimpleButton3.Enabled = True
                    Else
                        CE_Actualiza_IM.Checked = False
                        TE_Actualiza_IM.Text = ""
                        SimpleButton3.Enabled = False
                    End If
                End If
            End If
            If e.KeyChar = Chr(27) Then
                CE_Actualiza_IM.Checked = False
                TE_Actualiza_IM.Text = ""
                SimpleButton3.Enabled = False
            End If
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub RB_1T_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles RB_1T.CheckedChanged
        CargaOperadores()

    End Sub

    Private Sub RB_2T_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles RB_2T.CheckedChanged
        CargaOperadores()
    End Sub

    Private Sub TB_empleado_KeyPress(ByVal sender As System.Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles TB_empleado.KeyPress
        Try
            If e.KeyChar = Chr(13) Then
                If TB_empleado.Text <> "" Then
                    TB_empleado.Text = FormatoNoGafete(TB_empleado.Text.Trim)
                    sql = "select * from erp_aaids_colabora where cb_codigo = '" & TB_empleado.Text & "'"
                    If Not Existe_Dato(sql, conexionERP) Then
                        If DevExpress.XtraEditors.XtraMessageBox.Show("El numero de reloj ingresado no existe, desea importarlo del TRESS?", "AAIDS", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = Windows.Forms.DialogResult.Yes Then
                            sql = "SP_AAIDS_IMPORTA_COLABORA '" & TB_empleado.Text & "'"
                            Executa_Query(sql, conexionERP)
                            sql = "select * from erp_aaids_colabora where cb_codigo = '" & TB_empleado.Text & "'"
                            If Existe_Dato(sql, conexionERP) Then
                                DevExpress.XtraEditors.XtraMessageBox.Show("Importacion exitosa", "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Information)
                            End If
                        Else
                            TB_empleado.Text = ""
                        End If

                    End If
                End If
            End If
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub TB_empleado_Leave(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TB_empleado.Leave
        If TB_empleado.Text <> "" Then
            TB_empleado.Text = FormatoNoGafete(TB_empleado.Text.Trim)
        End If
    End Sub


    Private Sub Timer2_Tick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Timer2.Tick
        CleanMethod()
    End Sub

    Private Sub RB_1M_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles RB_1M.CheckedChanged
        If RB_1M.Checked Then
            RB_1M.BackColor = Color.PaleGreen
            MetNum = 1
            If XtraTabControl2.SelectedTabPageIndex = 0 Then
                TB_reloj.Focus()
            End If
        Else
            RB_1M.BackColor = Color.Transparent
        End If
    End Sub

    Private Sub RB_2M_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles RB_2M.CheckedChanged
        If RB_2M.Checked Then
            RB_2M.BackColor = Color.PaleGreen
            MetNum = 2
            If XtraTabControl2.SelectedTabPageIndex = 0 Then
                TB_reloj.Focus()
            End If
        Else
            RB_2M.BackColor = Color.Transparent
        End If
    End Sub

    Private Sub PictureEdit1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        TB_reloj.Focus()
    End Sub

    Private Sub GC_Attend_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles GC_Attend.Click
        TB_reloj.Focus()
    End Sub

    Private Sub LabelControl10_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        TB_reloj.Focus()
    End Sub

    Private Sub lbl_PorcentajeA_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles lbl_PorcentajeA.Click
        TB_reloj.Focus()
    End Sub

    Private Sub XtraTabPage5_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles XtraTabPage5.Click
        TB_reloj.Focus()
    End Sub

    Private Sub XtraTabControl2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles XtraTabControl2.Click
        TB_reloj.Focus()
    End Sub

    Private Sub EnfocaTB()
        TB_reloj.Focus()
    End Sub



    Private Sub TB_reloj_KeyPress_1(ByVal sender As System.Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles TB_reloj.KeyPress
        Dim ds As New DataSet
        Dim nr As String
        Dim Turno_Operador, NoReloj As String
        Try
            If e.KeyChar = Chr(13) Then
                nr = TB_reloj.Text
                If Not nr.Contains("A") And Not nr.Contains("a") Then
                    DevExpress.XtraEditors.XtraMessageBox.Show("Por favor escanee su gafete", "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    TB_reloj.Focus()
                    Exit Sub
                End If
                'CONVIERTE DEL FORMATO DE GAFETE A NUMERO DEL SISTEMA TRESS
                If TB_reloj.Text.Substring(TB_reloj.Text.Length - 1, 1) = "A" Or TB_reloj.Text.Substring(TB_reloj.Text.Length - 1, 1) = "a" Then
                    TB_reloj.Text = Convert.ToInt32(TB_reloj.Text.Substring(0, TB_reloj.Text.Length - 1))
                Else
                    TB_reloj.Text = Convert.ToInt32(TB_reloj.Text)
                End If
                NoReloj = TB_reloj.Text
                'PARA EL PRIMER METODO DEL DIA
                If RB_1M.Checked Then '--------------------------------------------------------------------------------------------------------------------------------------------------
                    'VERIFICA QUE EL OPERADOR PERTENEZCA A LA LINEA
                    sql = "select * from erp_aaids_operators where operator_no = '" & TB_reloj.Text & "' and line = '" & _Cod_Linea_Seleccionada & "'  "
                    ds = Consulta_Datos(sql, conexionERP)
                    If ds.Tables(0).Rows.Count > 0 Then
                        'CONSULTA LOS DATOS DEL OPERADOR

                        Turno_Operador = ds.Tables(0).Rows(0)("Shift").ToString.Trim
                        If Det_Turno.ToString <> Turno_Operador Then
                            DevExpress.XtraEditors.XtraMessageBox.Show("El empleado esta registrado en el otro turno de esta linea", "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                            TB_reloj.Text = ""
                            Exit Sub

                        End If


                        'CONSULTA SI YA PASO ASISTENCIA
                        sql = "select * from erp_aaids_attend where operator = '" & TB_reloj.Text & "' AND LINE_C = '" & _Cod_Linea_Seleccionada & "' and date = convert(char(10), getdate(), 101)"
                        If Existe_Dato(sql, conexionERP) Then
                            DevExpress.XtraEditors.XtraMessageBox.Show("Empleado ya paso asistencia", "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
                            TB_reloj.Text = ""
                            Exit Sub
                        End If

                        sql = "select * from ERP_AAIDS_CHANGE_POINTS_CERTIF where Operator_no = '" & TB_reloj.Text & "' and DATE = convert(char(10), getdate(), 101)"
                        If Existe_Dato(sql, conexionERP) Then
                            DevExpress.XtraEditors.XtraMessageBox.Show("Empleado ya se registro como punto de cambio hoy. Debe remover punto de cambio para agregar asistencia", "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
                            TB_reloj.Text = ""
                            Exit Sub
                        End If

                        '"values('" & _Cod_Linea_Seleccionada & "','" & TB_reloj.Text & "','',convert(char(10), getdate(), 102))"
                        'INSERTA EN LA TABLA DE ASISTENCIA

                        sql = "insert into erp_aaids_attend " & _
                        "  select A.line,Operator_no,'" & Det_Turno & "',convert(char(10), getdate(), 101)  ,  A.Station, ISNULL(B.PosX,0),ISNULL(B.PosY,0) " & _
                        " from ERP_AAIDS_OPERATORS A LEFT JOIN ERP_AAIDS_LAYOUT_LINES_SYS B ON A.Line = B.Line AND A.Station = B.Station AND A.Shift = B.Shift " & _
                        " where Operator_no = '" & TB_reloj.Text & "' AND A.LINE = '" & _Cod_Linea_Seleccionada & "'"

                        Executa_Query(sql, conexionERP)

                        Dim _eSTACIONoPERADOR = Consulta_Dato("SELECT TOP 1 STATION FROM ERP_AAIDS_OPERATORS WHERE LINE = '" & _Cod_Linea_Seleccionada & "' AND OPERATOR_NO ='" & TB_reloj.Text & "' ", conexionERP)

                        sql = "SELECT * FROM ERP_AAIDS_STATIONS_QA_VISUAL WHERE LINE_C = '" & _Cod_Linea_Seleccionada & "' AND SHIFT = '" & Turno_Operador & "' AND STATION = '" & _eSTACIONoPERADOR & "' "
                        If Existe_Dato(sql, conexionERP) Then
                            Dim FRMcRITICA As New frm_critica
                            FRMcRITICA._Estacion = _eSTACIONoPERADOR
                            FRMcRITICA._TipoVisualizacion = "Asistencia"
                            FRMcRITICA._Turno = Turno_Operador
                            FRMcRITICA.ShowDialog()
                        End If


                        'VERIFICA SI REALIZA EL METODO DE INSERCION
                        ''If RelizaMetodo(NoReloj) Then
                        ''    ' pan_Formacion.Controls.Clear()
                        ''    XtraTabControl2.SelectedTabPageIndex = 1
                        ''    TB_Codigo_Empl.Text = NoReloj.Trim & "A"
                        ''    TB_Codigo_Empl.Focus()
                        ''    SendKeys.Send("{ENTER}")
                        ''End If

                        CargaAsistenciaFormacionLite(NoReloj, 1)

                        TB_reloj.Text = ""
                        NoReloj = ""
                    Else
                        DevExpress.XtraEditors.XtraMessageBox.Show("El empleado no esta registrado en esta linea", "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
                        TB_reloj.Text = ""
                        Exit Sub
                    End If

                End If


                'PARA EL SEGUNDO METODO'--------------------------------------------------------------------------------------------------------------------------------------------------
                If RB_2M.Checked Then

                    'VERIFICA QUE EL OPERADOR PERTENEZCA A LA LINEA
                    sql = "select * from erp_aaids_operators where operator_no = '" & TB_reloj.Text & "' and line = '" & _Cod_Linea_Seleccionada & "' "
                    ds = Consulta_Datos(sql, conexionERP)
                    If ds.Tables(0).Rows.Count > 0 Then
                        'CONSULTA LOS DATOS DEL OPERADOR

                        Turno_Operador = ds.Tables(0).Rows(0)("Shift").ToString.Trim
                        If Det_Turno <> Turno_Operador Then
                            DevExpress.XtraEditors.XtraMessageBox.Show("El empleado esta registrado en el otro turno de esta linea", "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
                            TB_reloj.Text = ""
                            Exit Sub
                        End If

                        'CONSULTA SI YA PASO ASISTENCIA
                        sql = "select * from erp_aaids_attend where operator = '" & TB_reloj.Text & "' and date = convert(char(10), getdate(), 101)"
                        If Not Existe_Dato(sql, conexionERP) Then
                            'SI NO ESTABA REGISTRADO EN LA ASISTENCIA LO INSERTA EN LA TABLA DE ASISTENCIA
                            sql = "insert into erp_aaids_attend values('" & _Cod_Linea_Seleccionada & "','" & TB_reloj.Text & "','" & Det_Turno & "',convert(char(10), getdate(), 102))"
                            'Executa_Query(sql, conexionERP)

                        End If

                        'VERIFICA SI REALIZA EL METODO DE INSERCION
                        If RelizaMetodo(TB_reloj.Text) Then

                            If TresHorasDespues(TB_reloj.Text.Trim) Then
                                '  pan_Formacion.Controls.Clear()
                                '  XtraTabControl2.SelectedTabPageIndex = 1
                                TB_Codigo_Empl.Text = TB_reloj.Text.Trim & "A"
                                TB_Codigo_Empl.Focus()
                                SendKeys.Send("{ENTER}")
                            Else
                                DevExpress.XtraEditors.XtraMessageBox.Show("Deben pasar 3 horas para realizar el segundo metodo", "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
                                Exit Sub
                            End If

                        End If
                        TB_reloj.Text = ""
                    Else
                        DevExpress.XtraEditors.XtraMessageBox.Show("El empleado no esta registrado en esta linea", "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
                        TB_reloj.Text = ""
                        Exit Sub
                    End If


                End If

            End If

        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub


    '****METODO DE ENCINTE **************************************************************************************************
    Dim Segundos As Int16 = 0

    Private Sub CargaEncintes()
        Try
            Dim ds As New DataSet
            'sql = " select rtrim(a.station)Estacion, A.OPERATOR_NO as No_Reloj,A.OPERATOR_NM as Nombre, ISNULL(STATUS,'NA') as Rslt from (" & _
            ' "select  *  from erp_aaids_operators" & _
            ' " where line = '" & _Cod_Linea_Seleccionada & "' and Station LIKE 'enc%' AND shift=" & Det_Turno & " ) A " & _
            ' "left join (" & _
            ' "select  operator_no,  STATUS from ERP_AAIDS_TAPE_METHOD A  " & _
            ' "where METNUM = " & MetNum & " AND (LEFT(CONVERT(varchar(10), crtd_datetime, 101), 10) = LEFT(CONVERT(varchar(10), GETDATE(), 101), 10))" & _
            ' "and crtd_datetime = (" & _
            '  " Select max(crtd_datetime)" & _
            ' "		FROM ERP_AAIDS_TAPE_METHOD  " & _
            ' "		WHERE OPERATOR_NO = A.OPERATOR_NO  AND METNUM = " & MetNum & " AND " & _
            ' "		(LEFT(CONVERT(varchar(10), crtd_datetime, 101), 10) = LEFT(CONVERT(varchar(10), GETDATE(), 101), 10)))" & _
            '  ")B on B.OPERATOR_NO = A.OPERATOR_NO"

            sql = "SP_AAIDS_TAPE_METHOD_BYLINE '" & _Cod_Linea_Seleccionada & "','" & MetNum & "','" & Det_Turno & "'"

            ds = Consulta_Datos(sql, conexionERP)
            gc_eAsistencia.DataSource = ds.Tables(0)
            If gv_eAsistencia.RowCount > 0 Then

                gv_eAsistencia.BestFitColumns()
            End If

            PorcentajeEncinte()
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub



    Public Sub Metodo_encinte()
        Dim Turno_Operador, Estacion As String
        Try
            CB_CODIGO = FormatoNoGafete(te_eNoReloj.Text.Trim)

            sql = "select * from erp_aaids_operators where operator_no = '" & CB_CODIGO & "' and line = '" & _Cod_Linea_Seleccionada & "' AND TAPE = 'S'  "
            Dim ds As DataSet = Consulta_Datos(sql, conexionERP)
            If ds.Tables(0).Rows.Count > 0 Then
                'CONSULTA LOS DATOS DEL OPERADOR

                Turno_Operador = ds.Tables(0).Rows(0)("Shift").ToString.Trim
                Estacion = ds.Tables(0).Rows(0)("Station").ToString.Trim
                ' Carga_FotoEncinte(CB_CODIGO)


                If Det_Turno.ToString <> Turno_Operador Then
                    DevExpress.XtraEditors.XtraMessageBox.Show("El empleado esta registrado en el otro turno de esta linea", "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    te_eNoReloj.Text = ""
                    Exit Sub
                End If

                lbl_eNOmbre.Text = ds.Tables(0).Rows(0)("Operator_nm").ToString.Trim
                lbl_eEstacion.Text = Estacion

                If TresHorasDespuesEncinte(CB_CODIGO) Then
                    If InsertaRegistroENCINTE(CB_CODIGO, "OK") Then
                        tmr_Enc.Enabled = True
                    Else
                        te_eNoReloj.Text = ""
                        lbl_eEstacion.Text = ""
                        lbl_eNOmbre.Text = ""
                        'pe_eFoto.Image = Nothing
                        gct_Encinte.Visible = True
                        te_meLider.Focus()
                    End If
                Else
                    DevExpress.XtraEditors.XtraMessageBox.Show("Deben pasar tres horas para realizar el segundo metodo", "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    te_eNoReloj.Text = ""
                    Exit Sub
                End If


            Else
                Estacion = Consulta_Dato(" SP_AAIDS_VALIDA_METODO_ENCINTE '" & _Cod_Linea_Seleccionada & "','" & CB_CODIGO & "'", conexionERP)



                If Not Estacion.ToUpper.Contains("S") Then
                    DevExpress.XtraEditors.XtraMessageBox.Show("El empleado no esta registrado en alguna estacion de encinte", "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    te_eNoReloj.Text = ""
                    Exit Sub
                Else
                    lbl_eNOmbre.Text = Consulta_Dato("select PRETTYNAME FROM ERP_AAIDS_COLABORA WHERE CB_CODIGO ='" & CB_CODIGO & "'", conexionERP)
                    lbl_eEstacion.Text = Estacion

                    If TresHorasDespuesEncinte(CB_CODIGO) Then
                        If InsertaRegistroENCINTE(CB_CODIGO, "OK") Then
                            tmr_Enc.Enabled = True
                        Else
                            te_eNoReloj.Text = ""
                            lbl_eEstacion.Text = ""
                            lbl_eNOmbre.Text = ""
                            'pe_eFoto.Image = Nothing
                            te_eNoReloj.Focus()
                        End If
                    Else
                        DevExpress.XtraEditors.XtraMessageBox.Show("Deben pasar tres horas para realizar el segundo metodo", "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                        te_eNoReloj.Text = ""
                        Exit Sub
                    End If

                End If


            End If
        Catch ex As Exception
            Throw New Exception(ex.Message)
        End Try
    End Sub

    Private Sub te_eNoReloj_KeyPress(ByVal sender As System.Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles te_eNoReloj.KeyPress
        Try
            If e.KeyChar = Chr(13) Then
                If te_eNoReloj.Text.Contains("A") Or te_eNoReloj.Text.Contains("a") Then
                    If Not tmr_Enc.Enabled Then
                        Metodo_encinte()
                    End If
                Else
                    DevExpress.XtraEditors.XtraMessageBox.Show("Por favor escanee su gafete", "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    te_eNoReloj.Text = ""
                End If

            End If
            If e.KeyChar = Chr(27) Then
                te_eNoReloj.Text = ""
                lbl_eNOmbre.Text = ""
                lbl_eEstacion.Text = ""

            End If
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Public Function MuestraTiempo() As String
        Try

            Return String.Format("{0}:{1}:{2}", Format(0, "00"), Format(Segundos, "00"), Format(0, "00"))
        Catch ex As Exception
            Return String.Format("{0}:{1}:{2}", Format(0, "00"), Format(0, "00"), Format(0, "00"))
        End Try
    End Function


    Private Sub tmr_Enc_Tick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles tmr_Enc.Tick
        Segundos = Segundos + 1
        If Segundos = _SegundosEncinte Then
            tmr_Enc.Enabled = False
            Segundos = 0
            pb_eImg.Image = Image.FromFile("SOK.png")


            CargaEncintes()
            Timer2.Enabled = True
            LimpiarEncinte()

        End If
        DigitalGauge1.Text = MuestraTiempo()
    End Sub

    Private Function InsertaRegistroENCINTE(ByRef NoReloj As String, ByVal Resultado As String) As Boolean
        Try
            If Not Verifica_ENCINTE_OK(CB_CODIGO) Then

                sql = "insert into ERP_AAIDS_TAPE_METHOD values('" & _Cod_Linea_Seleccionada & "','" & NoReloj & "','" & lbl_eNOmbre.Text.Trim & _
                "','" & Resultado & "','" & Det_Turno & "',GETDATE()," & MetNum & ") "
                Executa_Query(sql, conexionERP)

                Return True

            Else
                DevExpress.XtraEditors.XtraMessageBox.Show("El operador ya realizo correctamente el Metodo hoy ", "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return False
            End If
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Function

    Private Function Verifica_ENCINTE_OK(ByRef CodeEmpl As String) As Boolean
        '    Dim Fechahoy as datetime = now.toshortdatestring

        Dim FHoy1 As New DateTime(FechaServer.Year, FechaServer.Month, FechaServer.Day, 7, 0, 0)
        Dim FHoy2 As New DateTime(FechaServer.Year, FechaServer.Month, FechaServer.Day, 17, 0, 0)

        If Det_Turno > 1 Then
            FHoy1 = New DateTime(FechaServer.Year, FechaServer.Month, FechaServer.Day, 17, 0, 0)
            FHoy2 = New DateTime(FechaServer.AddDays(1).Year, FechaServer.AddDays(1).Month, FechaServer.AddDays(1).Day, 7, 0, 0)

        End If

        sql = "select * from ERP_AAIDS_TAPE_METHOD where operator_no = '" & CodeEmpl & "' and status='OK' and shift= " & Det_Turno & _
               " and crtd_datetime between '" & FHoy1 & "' and '" & FHoy2 & "' and metnum =  " & MetNum ' by ISNUMERIC(SUBSTRING(machine,3,3)) " 
        If Existe_Dato(sql, conexionERP) Then 'si ya inserto correctamente
            LimpiarCampos()
            Return True
        Else                                            ' si no ha realizado crrectamente el metodo
            Return False
        End If
    End Function

    Private Sub gv_eAsistencia_RowCellStyle(ByVal sender As System.Object, ByVal e As DevExpress.XtraGrid.Views.Grid.RowCellStyleEventArgs) Handles gv_eAsistencia.RowCellStyle
        Try
            If e.Column.ColumnHandle = 3 Then
                e.Appearance.ForeColor = Color.White
                If e.CellValue.ToString = "OK" Then
                    e.Appearance.BackColor = Color.Green
                Else
                    e.Appearance.BackColor = Color.Red
                End If
            End If

        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub


    Private Sub PorcentajeEncinte()
        Try
            Dim TotalRows = 0 'total de renglones del grid
            Dim Asistencias As Int16 ' total de asistencias
            Dim Prcnt = 0 ' porcentaje en base al calculo 
            Dim CuantosRealizan = gv_eAsistencia.RowCount ' total de operadores que realizan metodo


            If gv_eAsistencia.RowCount - 1 >= 0 Then
                For i As Integer = 0 To gv_eAsistencia.RowCount - 1
                    If gv_eAsistencia.GetRowCellDisplayText(i, "Rslt").Trim = "OK" Then
                        Asistencias = Asistencias + 1
                    End If

                Next
                TotalRows = CuantosRealizan

                If TotalRows = 0 Then
                    lbl_Porcentaje.Text = "0%"
                Else
                    Prcnt = Math.Round((100 / TotalRows) * Asistencias, 0)
                    lbl_ePorcentaje.Text = Prcnt.ToString() & "%"
                End If


            End If
            If Prcnt < 100 Then
                lbl_ePorcentaje.ForeColor = Color.Red
            Else
                lbl_ePorcentaje.ForeColor = Color.DarkGreen
            End If
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btn_eConsultar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_eConsultar.Click
        Dim MetNumC = "1"
        If rb_e2Metod.Checked Then
            MetNumC = "2"
        End If
        gc_eRpt.DataSource = Nothing

        If de_eFecha.Text <> "" Then
            Try
                Dim ds As New DataSet
                ''sql = "select  OPERATOR_No as No_Reloj, rtrim(operator_nm) as Nombre, RIGHT(CONVERT(varchar(20),crtd_datetime,100),8) as Hora, status from erp_aaids_tape_method " & _
                ''" where line = '" & _Cod_Linea_Seleccionada & "' and shift = " & CB_turno.Text & _
                ''" and crtd_datetime between '" & de_eFecha.DateTime.ToShortDateString & " 06:00' and '" & de_eFecha.DateTime.AddDays(1).ToShortDateString & " 03:00' " & _
                ''" and metnum = " & MetNumC & "   order by OPERATOR_No, crtd_datetime"

                ''sql = " SELECT DISTINCT Operator,isnull(rtrim(B.Operator_nm),rtrim(c.operator_nm)) Nombre , isnull(CONVERT(VARCHAR(5), B.crtd_datetime,108),'') Hora , isnull(b.status,'NG') Estatus" & _
                ''" FROM ERP_AAIDS_ATTEND A  LEFT JOIN ERP_AAIDS_TAPE_METHOD B ON A.Line_c = B.Line AND A.Operator = B.Operator_no " & _
                ''" AND A.Shift = B.shift AND CONVERT(VARCHAR(10), A.Date,101) = CONVERT(VARCHAR(10), B.crtd_datetime,101) AND B.MetNum = '" & MetNumC & "'" & _
                ''"  left join (SELECT OPERATOR_NO, OPERATOR_NM FROM ERP_AAIDS_OPERATORS )c on a.Operator = c.Operator_no  " & _
                ''"  WHERE A.Station LIKE 'ENC%' AND DATE = '" & de_eFecha.DateTime.ToShortDateString & "'   AND A.Shift = '" & cb_eTurno.Text & "'  AND Line_c ='" & _var_monitor_line & "'" & _
                ''" UNION ALL SELECT Operator_no,Operator_nm, isnull(CONVERT(VARCHAR(5),  crtd_datetime,108),''),status FROM ERP_AAIDS_TAPE_METHOD " & _
                ''"  WHERE Shift = '" & CB_turno.Text & "' and metnum = " & MetNumC & " AND Line ='" & _Cod_Linea_Seleccionada & "' AND  CONVERT(VARCHAR(10), crtd_datetime,101) = '" & de_eFecha.DateTime.ToShortDateString & "' " & _
                ''" AND Operator_no NOT IN ( SELECT Operator_no FROM ERP_AAIDS_OPERATORS WHERE Line = '" & _Cod_Linea_Seleccionada & "' AND Station LIKE 'ENC%')"

                sql = "SP_AAIDS_TAPE_METHOD_REPORT '" & _Cod_Linea_Seleccionada & "','" & de_eFecha.DateTime.ToShortDateString & "','" & cb_eTurno.Text & "','" & MetNumC & "'"

                ds = Consulta_Datos(sql, conexionERP)
                gc_eRpt.DataSource = ds.Tables(0)
                gv_eRpt.BestFitColumns()

                sql = "select CONVERT(VARCHAR(6),A.Operator_no)+ '-' + B.PRETTYNAME from ERP_AAIDS_TAPE_METHOD_LEADER_DTL A LEFT JOIN ERP_AAIDS_COLABORA B ON A.OPERATOR_NO = B.CB_CODIGO where line_c = '" & _
                _Cod_Linea_Seleccionada & "' and shift = '" & cb_eTurno.Text & _
                "' and Met_Num = '" & MetNumC & "' and Crtd_Datetime between '" & de_eFecha.DateTime.ToShortDateString & " 06:00' and '" & de_eFecha.DateTime.AddDays(1).ToShortDateString & " 06:00' "
                lbl_encinte_lider.Text = Consulta_Dato(sql, conexionERP)


            Catch ex As Exception
                DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End If
    End Sub

    Private Sub gv_eRpt_RowCellStyle(ByVal sender As System.Object, ByVal e As DevExpress.XtraGrid.Views.Grid.RowCellStyleEventArgs) Handles gv_eRpt.RowCellStyle
        Try
            If e.Column.ColumnHandle = 3 Then
                e.Appearance.ForeColor = Color.White
                If e.CellValue.ToString = "OK" Then
                    e.Appearance.BackColor = Color.Green
                Else
                    e.Appearance.BackColor = Color.Red
                End If
            End If
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub


    Private Function RelizaMetodoEncinte(ByRef No_Reloj As String) As Boolean
        Try
            sql = "select * from erp_aaids_operators where operator_no = '" & No_Reloj & _
            "' and Station LIKE 'enc%'  and shift= " & Det_Turno
            Return Existe_Dato(sql, conexionERP)
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return False
        End Try
    End Function


    '*PUNTO DE CAMBIO POR INASISTENCIA **********************************************************************************************************************************

    Private Sub SimpleButton5_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_AdminLayout.Click
        Dim forma As New aaids_monitor_layout_admin_pass(3, _Cod_Linea_Seleccionada)
        forma.ShowDialog()
    End Sub

    Private Sub Timergafete_Tick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Timergafete.Tick
        TB_reloj.Text = ""
        te_melider.text = ""
        te_eNoReloj.Text = ""
        te_clave_admin.Text = ""

        te_iLider.Text = ""
    End Sub

    Private Sub aaids_monitor_im_FormClosed(ByVal sender As System.Object, ByVal e As System.Windows.Forms.FormClosedEventArgs) Handles MyBase.FormClosed
        Try
            Timergafete.Enabled = False
            Timer_Listener.Enabled = False
            tmr_Enc.Enabled = False
            pan_Formacion.Dispose()
            Me.Dispose()
            'sql = "delete from ERP_AAIDS_STATIONS_DYNALISTENER_DTL where estatus = 0 and line_c  = '" & _var_monitor_line & "'"
            'Executa_Query(sql, conexionERP)
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try


    End Sub



    Private Sub TrabajarSinEstaEstacionToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TrabajarSinEstaEstacionToolStripMenuItem.Click
        _var_monitor_ChangeP = GV_Attend.GetRowCellValue(GV_Attend.FocusedRowHandle, "No_Reloj").ToString.Trim
        Dim sEstacion As String = GV_Attend.GetRowCellValue(GV_Attend.FocusedRowHandle, "Estacion").ToString.Trim
        Dim _fechaPCambio As String = GV_Attend.GetRowCellValue(GV_Attend.FocusedRowHandle, "Fecha2").ToString.Trim
        Dim _FechaAsi As String = GV_Attend.GetRowCellValue(GV_Attend.FocusedRowHandle, "Fecha").ToString.Trim
        Try
            If _FechaAsi <> "" Then
                Exit Sub
            End If
            If _fechaPCambio = "" Then
                If DevExpress.XtraEditors.XtraMessageBox.Show("Desea trabajar sin la estacion: " & sEstacion & " el dia de hoy? ", "AAIDS", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = Windows.Forms.DialogResult.Yes Then
                    _var_monitor_admin_usr = False
                    Dim forma As New aaids_monitor_layout_admin_pass(1, _Cod_Linea_Seleccionada)
                    forma.ShowDialog()

                    If _var_monitor_admin_usr Then

                        sql = "insert into ERP_AAIDS_CHANGE_POINTS_CERTIF values ('" & _Cod_Linea_Seleccionada & "','" & _var_monitor_ChangeP & "','" & FechaServer.ToShortDateString & _
                        "','" & _var_monitor_ChangeP & "','Trabajar sin estacion','" & sEstacion & "','" & Det_Turno & "')"
                        Executa_Query(sql, conexionERP)
                        CargaAsistenciaFormacionLite(_var_monitor_ChangeP, 2)
                        _var_monitor_admin_usr = False
                    End If
                End If
            Else
                DevExpress.XtraEditors.XtraMessageBox.Show("Ya tiene un movimiento de punto de cambio", "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            End If
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub AgregarAsistenciaToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles AgregarAsistenciaToolStripMenuItem.Click
        _var_monitor_ChangeP = GV_Attend.GetRowCellValue(GV_Attend.FocusedRowHandle, "No_Reloj").ToString.Trim
        Dim sEstacion As String = GV_Attend.GetRowCellValue(GV_Attend.FocusedRowHandle, "Estacion").ToString.Trim
        Dim _fechaPCambio As String = GV_Attend.GetRowCellValue(GV_Attend.FocusedRowHandle, "Fecha2").ToString.Trim
        Dim _FechaAsi As String = GV_Attend.GetRowCellValue(GV_Attend.FocusedRowHandle, "Fecha").ToString.Trim
        Try
            If _FechaAsi <> "" Then
                Exit Sub
            End If
            If _fechaPCambio = "" Then
                If DevExpress.XtraEditors.XtraMessageBox.Show("Desea agregar manualmente la asistencia al operador: " & _var_monitor_ChangeP & " el dia de hoy? ", "AAIDS", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = Windows.Forms.DialogResult.Yes Then
                    _var_monitor_admin_usr = False
                    Dim forma As New aaids_monitor_layout_admin_pass(0, _Cod_Linea_Seleccionada)
                    forma.ShowDialog()
                    If _var_monitor_admin_usr Then

                        'INSERTA EN LA TABLA DE ASISTENCIA
                        sql = "insert into erp_aaids_attend values('" & _Cod_Linea_Seleccionada & "','" & _var_monitor_ChangeP & "','" & Det_Turno & "',convert(char(10), getdate(), 102))"

                        sql = "insert into erp_aaids_attend " & _
                       "  select A.line,Operator_no,'" & Det_Turno & "',convert(char(10), getdate(), 101)  ,  A.Station, ISNULL(B.PosX,0),ISNULL(B.PosY,0) " & _
                       " from ERP_AAIDS_OPERATORS A LEFT JOIN ERP_AAIDS_LAYOUT_LINES_SYS B ON A.Line = B.Line AND A.Station = B.Station AND A.Shift = B.Shift " & _
                       " where Operator_no = '" & _var_monitor_ChangeP & "'"

                        Executa_Query(sql, conexionERP)
                        CargaAsistenciaFormacionLite(_var_monitor_ChangeP, 1)
                        _var_monitor_admin_usr = False
                    End If
                End If
            Else
                DevExpress.XtraEditors.XtraMessageBox.Show("Ya tiene un movimiento de punto de cambio", "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            End If
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try

    End Sub


    '  layout -------------------------------------------------------------------------------------------------------------------------
    Private Sub InsertarEstacionLayout(ByVal Estacion As String, ByVal NReloj As String, ByVal PosX As Int16, ByVal PosY As Int16, ByVal Asistio As String, ByVal Foto As Byte(), _
                ByVal PtoCambio As Int16, ByVal inm1 As String, ByVal inm2 As String, ByVal tam1 As String, ByVal tam2 As String, ByVal Maq As Int16, ByVal Met As Int16, _
                ByVal Eq As Int16, ByVal Et As Int64, ByVal CC As Int16, ByVal PC As Int16, ByVal YK As Int16, ByVal pph As Int16, ByVal PCT As String)
        ' Dim NoImagen As Image
        Dim Nomb As Label = New Label
        Nomb.Text = Estacion
        Nomb.Name = NReloj
        Nomb.Font = New Font("Arial", 6, FontStyle.Bold)
        Nomb.SetBounds(0, 0, 120, 10)
         

        Dim Icon As PictureBox = New PictureBox
        Dim memorybits As System.IO.MemoryStream
        Dim bits As Byte()
        If _VerFoto Then 'valida si muestra la foto

            Dim bitmap As Bitmap


            If Foto.Length > 0 Then
                bits = Foto

                memorybits = New System.IO.MemoryStream(bits)
                bitmap = New Bitmap(memorybits)

                bitmap = New Bitmap(bitmap, bitmap.Width * _EscalaFoto, bitmap.Height * _EscalaFoto)

                If Not bitmap Is Nothing Then
                    Icon.Image = bitmap

                    
                    Icon.SizeMode = PictureBoxSizeMode.Zoom

                    Icon.SetBounds(0, 10, 50, 50)
                End If
            End If
        Else
            Icon.BackColor = Color.Gold
          

        End If

        Icon.Name = NReloj.Trim & "-" & Estacion.Trim
        AddHandler Icon.DoubleClick, AddressOf Dobleclick_Foto

        Dim Pn1 As Panel = New Panel

        If Et <> 0 Then
            Pn1.BackColor = Color.Orange
        Else

            If Asistio = "" Then
                Pn1.BackColor = Color.Yellow
            Else
                If PCT <> "" Then
                    Pn1.BackColor = Color.DarkSeaGreen
                Else
                    If PtoCambio = 1 Then
                        Pn1.BackColor = Color.PaleGreen
                    Else
                        Pn1.BackColor = Color.LightBlue
                    End If
                End If

            End If
        End If

        'Pn1.Dispose()

        Pn1.SetBounds(PosX, PosY, 50, 84)
        Pn1.Name = NReloj.Trim
        Pn1.BorderStyle = BorderStyle.FixedSingle

        Pn1.Controls.Add(Nomb)
        Pn1.Controls.Add(Icon)




        'INSERTAR RECUADROS METODOS INSERCION Y ENCINTE
        Dim PNIM1 As Label = New Label
        Dim PNIM2 As Label = New Label
        Dim PNTM1 As Label = New Label
        Dim PNTM2 As Label = New Label

        'insertar recuadros puntos maquina metodo equipo
        Dim PnlMq As Panel = New Panel
        Dim PnlMt As Panel = New Panel
        Dim PnlMd As Panel = New Panel

        If inm1 <> "" Then
            PNIM1.SetBounds(1, 60, 8, 8)
            If inm1 = "OK" Then
                PNIM1.BackColor = Color.Green
            Else
                PNIM1.BackColor = Color.Red
            End If
            PNIM1.Font = New Font("Arial", 6, FontStyle.Bold)
            PNIM1.Text = "I"
            PNIM1.ForeColor = Color.White
            Pn1.Controls.Add(PNIM1)
        End If

        If inm2 <> "" Then
            PNIM2.SetBounds(10, 60, 8, 8)
            If inm2 = "OK" Then
                PNIM2.BackColor = Color.Green
            Else
                PNIM2.BackColor = Color.Red
            End If
            PNIM2.Font = New Font("Arial", 6, FontStyle.Bold)
            PNIM2.Text = "I"
            PNIM2.ForeColor = Color.White
            Pn1.Controls.Add(PNIM2)
        End If


        If tam1 <> "" Then
            PNTM1.SetBounds(30, 60, 8, 8)
            If tam1 = "OK" Then
                PNTM1.BackColor = Color.Green
            Else
                PNTM1.BackColor = Color.Red
            End If
            PNTM1.Font = New Font("Arial", 6, FontStyle.Bold)
            PNTM1.Text = "E"
            PNTM1.ForeColor = Color.White
            Pn1.Controls.Add(PNTM1)
        End If

        If tam2 <> "" Then
            PNTM2.SetBounds(40, 60, 8, 8)
            If tam2 = "OK" Then
                PNTM2.BackColor = Color.Green
            Else
                PNTM2.BackColor = Color.Red
            End If
            PNTM2.Font = New Font("Arial", 6, FontStyle.Bold)
            PNTM2.Text = "E"
            PNTM2.ForeColor = Color.White
            Pn1.Controls.Add(PNTM2)
        End If



        PnlMq.Name = "PnlMq_" & Estacion
        PnlMq.Width = 10
        PnlMq.Height = 10
        PnlMq.BorderStyle = Windows.Forms.BorderStyle.Fixed3D

        PnlMq.BackColor = Color.Firebrick
        PnlMq.Location = New Point(40, 0)


        PnlMt.Name = "PnlMt_" & Estacion
        PnlMt.Width = 10
        PnlMt.BorderStyle = Windows.Forms.BorderStyle.Fixed3D
        PnlMt.Height = 10
        PnlMt.BackColor = Color.Gold
        PnlMt.Location = New Point(40, 20)


        PnlMd.Name = "PnlMd_" & Estacion
        PnlMd.Width = 10
        PnlMd.BorderStyle = Windows.Forms.BorderStyle.Fixed3D
        PnlMd.Height = 10
        PnlMd.BackColor = Color.DodgerBlue
        PnlMd.Location = New Point(40, 40)

        If Maq = 1 Then
            Icon.Controls.Add(PnlMq)
        End If
        If Met = 1 Then
            Icon.Controls.Add(PnlMt)
        End If
        If Eq = 1 Then
            Icon.Controls.Add(PnlMd)
        End If

        Dim PB_CC As PictureBox = New PictureBox
        Dim PB_PC As PictureBox = New PictureBox
        Dim PB_YK As PictureBox = New PictureBox
        Dim PB_PPH As PictureBox = New PictureBox

        PB_CC.BackgroundImage = Image.FromFile(Application.StartupPath & "\Images\cc.png")
        PB_PC.BackgroundImage = Image.FromFile(Application.StartupPath & "\Images\pc.png")
        PB_YK.BackgroundImage = Image.FromFile(Application.StartupPath & "\Images\yk.png")
        PB_PPH.BackgroundImage = Image.FromFile(Application.StartupPath & "\Images\pph.png")

        PB_CC.BackgroundImageLayout = ImageLayout.Stretch
        PB_PC.BackgroundImageLayout = ImageLayout.Stretch
        PB_YK.BackgroundImageLayout = ImageLayout.Stretch
        PB_PPH.BackgroundImageLayout = ImageLayout.Stretch


        If CC = 1 Then
            PB_CC.Width = 16
            PB_CC.Height = 16
            PB_CC.Location = New Point(0, 66)

            Pn1.Controls.Add(PB_CC)
        End If
        If PC = 1 Then
            PB_PC.Width = 16
            PB_PC.Height = 16
            PB_PC.Location = New Point(16, 66)

            Pn1.Controls.Add(PB_PC)

        End If
        If YK = 1 Then
            PB_YK.Width = 16
            PB_YK.Height = 16
            PB_YK.Location = New Point(32, 66)
            Pn1.Controls.Add(PB_YK)
        End If
        If pph = 1 Then
            PB_PPH.Width = 30
            PB_PPH.Height = 15
            PB_PPH.Location = New Point(0, 0)
            Icon.Controls.Add(PB_PPH)
        End If


        pan_Formacion.Controls.Add(Pn1)

        If _VerFoto Then
            memorybits.Dispose()
            bits = Nothing
        End If

    End Sub

    Private Sub Dobleclick_Foto(ByVal sender As System.Object, ByVal e As System.EventArgs)

        Dim PictureBoxX As PictureBox = DirectCast(sender, PictureBox)

        Dim NoRelojSeleccionado = PictureBoxX.Name.Split("-")(0)
        Dim Estacion_sel = PictureBoxX.Name.Split("-")(1)
        _var_monitor_ChangeP = NoRelojSeleccionado
        sql = " select * from erp_aaids_attend where operator = '" & _var_monitor_ChangeP & _
        "' AND LINE_C = '" & _Cod_Linea_Seleccionada & "'   AND SHIFT = '" & Det_Turno & "' AND DATE = '" & FechaServer.ToShortDateString & "' "
        If Not Existe_Dato(sql, conexionERP) Then
            Dim forma As New aaids_monitor_change_point(Estacion_sel, _Cod_Linea_Seleccionada)

            forma.ShowDialog()
            CargaAsistenciaFormacion() '(_var_monitor_ChangeP, 3)
        Else
            Dim dsc As DataSet
            Dim mensaje As String
            sql = " select * from ERP_AAIDS_CHANGE_POINTS_temp where operator_ANT = '" & _var_monitor_ChangeP & _
      "' AND LINE_C = '" & _Cod_Linea_Seleccionada & "' AND SHIFT = '" & Det_Turno & "' AND START_DT BETWEEN '" & FechaServer.ToShortDateString & " 07:00' AND '" & FechaServer.AddDays(1).ToShortDateString & " 07:00'  "
            dsc = Consulta_Datos(sql, conexionERP)
            If dsc.Tables(0).Rows.Count > 0 Then

                mensaje = "Fecha: " & dsc.Tables(0).Rows(0)("start_dt") & " - " & dsc.Tables(0).Rows(0)("end_dt") & vbCrLf & _
                  "Estacion: " & dsc.Tables(0).Rows(0)("Station") & vbCrLf & _
                  "Operador de titular:   " & dsc.Tables(0).Rows(0)("Operator_ant") & vbCrLf & _
                  "Operador de cambio temp: " & dsc.Tables(0).Rows(0)("Operator_no") & " - " & dsc.Tables(0).Rows(0)("Operator_nm")
                DevExpress.XtraEditors.XtraMessageBox.Show(mensaje, "AAIDS - Punto de cambio temporal", MessageBoxButtons.OK, MessageBoxIcon.Information)
            End If
        End If

        ' MessageBox.Show("Selecciono la estacion " & NoRelojSeleccionado)

    End Sub

    '  CONFIRMAR PUNTO DE CAMBIO  ----------------------------------------------------------------------------------------------------------------------------------------------
    Private Sub ConfirmarPuntoDeCambioToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ConfirmarPuntoDeCambioToolStripMenuItem.Click
        _var_monitor_ChangeP = GV_Attend.GetRowCellValue(GV_Attend.FocusedRowHandle, "No_Reloj").ToString.Trim
        Dim sEstacion As String = GV_Attend.GetRowCellValue(GV_Attend.FocusedRowHandle, "Estacion").ToString.Trim
        Dim _fechaPCambio As String = GV_Attend.GetRowCellValue(GV_Attend.FocusedRowHandle, "Fecha2").ToString.Trim
        Dim _FechaAsi As String = GV_Attend.GetRowCellValue(GV_Attend.FocusedRowHandle, "Fecha").ToString.Trim
        Dim _PCT As String = GV_Attend.GetRowCellValue(GV_Attend.FocusedRowHandle, "PCT").ToString.Trim
        Try
            'If _FechaAsi <> "" Then
            '    Exit Sub
            'End If
            If _fechaPCambio <> "" Then
                sql = " select * from ERP_AAIDS_CHANGE_POINTS_CONFIRMATION where line='" & _Cod_Linea_Seleccionada & "' and shift = '" & Det_Turno & _
                "' and station = '" & sEstacion & "' and date = '" & _var_monitor_Server_dt.ToShortDateString & "' "
                If Not Existe_Dato(sql, conexionERP) Then
                    _var_monitor_admin_usr = False
                    Dim forma As New aaids_monitor_layout_admin_pass(2, _Cod_Linea_Seleccionada)
                    forma._estacionsel = sEstacion
                    forma.ShowDialog()
                Else
                    DevExpress.XtraEditors.XtraMessageBox.Show("Ya se habia confirmado este punto de cambio", "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                End If
            Else
                If _PCT <> "" Then
                    sql = " select * from ERP_AAIDS_CHANGE_POINTS_CONFIRMATION where line='" & _Cod_Linea_Seleccionada & "' and shift = '" & Det_Turno & _
                "' and station = '" & sEstacion & "' and date = '" & _var_monitor_Server_dt.ToShortDateString & "' "
                    If Not Existe_Dato(sql, conexionERP) Then
                        _var_monitor_admin_usr = False
                        Dim forma As New aaids_monitor_layout_admin_pass(2, _Cod_Linea_Seleccionada)
                        forma._estacionsel = sEstacion
                        forma.ShowDialog()
                    Else
                        DevExpress.XtraEditors.XtraMessageBox.Show("Ya se habia confirmado este punto de cambio", "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    End If
                End If
            End If

        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub LookUp_estacion_EditValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles LookUp_estacion.EditValueChanged
        Dim ds As DataSet
        Dim turno As Int16
        Try
            If LookUp_estacion.Text <> "" And conexionERP <> "" Then
                If RB_1T.Checked Then
                    turno = 1
                Else
                    turno = 2
                End If
                sql = "select id_certif from erp_aaids_stations where station = '" & LookUp_estacion.Text.Trim & "'"
                lbl_idCertif.Text = Consulta_Dato(sql, conexionERP)
                If lbl_idCertif.Text <> "" Then
                    lbl_requierecert.Visible = True
                Else
                    lbl_requierecert.Visible = False
                End If
                sql = "select *   FROM ERP_AAIDS_STATIONS_QA_VISUAL where line_c = '" & _var_monitor_line & "' and station = '" & LookUp_estacion.Text.Trim & "' and shift = '" & turno & "'"
                ds = Consulta_Datos(sql, conexionERP)
                If ds.Tables(0).Rows.Count > 0 Then
                    If ds.Tables(0).Rows(0)("Yokoten").ToString = "1" Then
                        pb_yk.Visible = True
                    Else
                        pb_yk.Visible = False
                    End If
                    If ds.Tables(0).Rows(0)("PPH").ToString = "1" Then
                        pb_pph.Visible = True
                    Else
                        pb_pph.Visible = False
                    End If
                    If ds.Tables(0).Rows(0)("C_Process").ToString = "1" Then
                        pb_pc.Visible = True
                    Else
                        pb_pc.Visible = False
                    End If
                    If ds.Tables(0).Rows(0)("C_Features").ToString = "1" Then
                        pb_cc.Visible = True
                    Else
                        pb_cc.Visible = False
                    End If
                Else
                    pb_cc.Visible = False
                    pb_pc.Visible = False
                    pb_yk.Visible = False
                    pb_pph.Visible = False
                End If

            End If
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btn_Contraer_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_Contraer.Click
        GC_Attend.Visible = False
        btn_Contraer.Visible = False
        TB_reloj.Focus()
    End Sub

    Private Sub btn_Expandir_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_Expandir.Click
        GC_Attend.Visible = True
        btn_Contraer.Visible = True
        TB_reloj.Focus()
    End Sub



    Private Sub btn_mActualizar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_mActualizar.Click
        Try
            CargaInserciones2()
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try

    End Sub

    Private Sub btn_eActualiza_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_eActualiza.Click
        Try
            CargaEncintes()
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub pan_Formacion_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles pan_Formacion.Click
        TB_reloj.Focus()
    End Sub


    Private Sub MatrizDeFelxibilidadToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MatrizDeFelxibilidadToolStripMenuItem.Click
        Dim sEstacion As String = GV_Attend.GetRowCellValue(GV_Attend.FocusedRowHandle, "Estacion").ToString.Trim

        Try
            Dim Codigo As Int16

            sql = " Select isnull(id_certif,0) from  ERP_AAIDS_STATIONS where station = '" & sEstacion.Trim & "' "
            Codigo = Consulta_Dato(sql, conexionERP)
            Dim forma As New aaids_monitor_flex_matrix(sEstacion, Codigo, Det_Turno, _Cod_Linea_Seleccionada)
            forma.ShowDialog()
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try

    End Sub

    Private Sub RemoverPuntoDeCambioToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles RemoverPuntoDeCambioToolStripMenuItem.Click
        _var_monitor_ChangeP = GV_Attend.GetRowCellValue(GV_Attend.FocusedRowHandle, "No_Reloj").ToString.Trim
        Dim sEstacion As String = GV_Attend.GetRowCellValue(GV_Attend.FocusedRowHandle, "Estacion").ToString.Trim
        Dim _fechaPCambio As String = GV_Attend.GetRowCellValue(GV_Attend.FocusedRowHandle, "Fecha2").ToString.Trim
        Dim _FechaAsi As String = GV_Attend.GetRowCellValue(GV_Attend.FocusedRowHandle, "Fecha").ToString.Trim
        Dim _temporal As String = GV_Attend.GetRowCellValue(GV_Attend.FocusedRowHandle, "PCT").ToString.Trim
        Try
            If _temporal <> "" Then
                If DevExpress.XtraEditors.XtraMessageBox.Show("¿Desea remover el punto de cambio temporal?", "AAIDS", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = Windows.Forms.DialogResult.Yes Then
                    sql = " delete from  ERP_AAIDS_CHANGE_POINTS_temp where Line_c ='" & _Cod_Linea_Seleccionada & "'   and station = '" & sEstacion & "'   and convert(varchar(10), Start_dt,101)  = '" & _var_monitor_Server_dt.ToShortDateString & "' "
                    Executa_Query(sql, conexionERP)

                  
                    CargaAsistenciaFormacion() '_var_monitor_ChangeP, 0)
                End If

            Else

                If _FechaAsi <> "" Then
                    Exit Sub
                End If
                If _fechaPCambio <> "" Then

                    If DevExpress.XtraEditors.XtraMessageBox.Show("¿Desea remover el punto de cambio de esta estacion?", "AAIDS", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = Windows.Forms.DialogResult.Yes Then
                        sql = " delete from  ERP_AAIDS_CHANGE_POINTS_CERTIF where line='" & _Cod_Linea_Seleccionada & "'   and station = '" & sEstacion & "' and date = '" & _var_monitor_Server_dt.ToShortDateString & "' "
                        Executa_Query(sql, conexionERP)

                        sql = " delete from  ERP_AAIDS_CHANGE_POINTS_ARROWS_CHK_DTL where line_c='" & _Cod_Linea_Seleccionada & "'   and station = '" & _
                             sEstacion & "' and shift = '" & Det_Turno & "' and crtd_date = '" & _var_monitor_Server_dt.ToShortDateString & "' "
                        Executa_Query(sql, conexionERP)

                        CargaAsistenciaFormacion() '_var_monitor_ChangeP, 0)
                    End If

                End If

            End If
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btn_faltas_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_faltas.Click
        If pan_Listado.Visible Then
            pan_Listado.Visible = False

        Else
            If GC_Attend.Visible Then
                GC_Attend.Visible = False
                btn_Contraer.Visible = False
            End If
            pan_Listado.Visible = True
            Consulta_faltas()
        End If
    End Sub

    Dim ren As Int16


    Private Sub AgregarIcono(ByVal Estacion As String, ByVal Columna As Int16, ByVal Noreloj As String, ByVal Foto As Byte())

        'esacion
        ' Dim NoImagen As Image
        Dim Nomb As Label = New Label
        Nomb.Text = Estacion
        Nomb.Name = Noreloj
        Nomb.Font = New Font("Arial", 6, FontStyle.Bold)
        Nomb.SetBounds(0, 0, 120, 10)


        Dim Icon As PictureBox = New PictureBox
        Dim bits As Byte() = Foto

        Dim memorybits As New System.IO.MemoryStream(bits)
        Dim bitmap As New Bitmap(memorybits)

        bitmap = New Bitmap(bitmap, bitmap.Width * 0.15, bitmap.Height * 0.15)

        If Not bitmap Is Nothing Then
            Icon.Image = bitmap

            Icon.SizeMode = PictureBoxSizeMode.Zoom

            Icon.SetBounds(0, 12, 60, 60)
            Icon.Name = Noreloj.Trim & "-" & Estacion.Trim
            AddHandler Icon.DoubleClick, AddressOf Dobleclick_Falta
        End If

        Dim Pn1 As Panel = New Panel


        Pn1.SetBounds(Columna, ren, 60, 70)
        Pn1.Name = Noreloj
        Pn1.BackColor = Color.Yellow
        Pn1.BorderStyle = BorderStyle.FixedSingle

        Pn1.Controls.Add(Nomb)
        Pn1.Controls.Add(Icon)
        pan_Listado.Controls.Add(Pn1)


        memorybits.Dispose()
        bits = Nothing


    End Sub




    Private Sub Dobleclick_Falta(ByVal sender As System.Object, ByVal e As System.EventArgs)

        Dim PictureBoxX As PictureBox = DirectCast(sender, PictureBox)
        Try
            Dim NoRelojSeleccionado = PictureBoxX.Name.Split("-")(0)
            Dim Estacion_sel = PictureBoxX.Name.Split("-")(1)
            _var_monitor_ChangeP = NoRelojSeleccionado

            Dim forma As New aaids_monitor_absence_rpt()
            forma.ShowDialog()

        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub


    Private Sub Consulta_faltas()
        Try
            sql = "SP_AAIDS_MONITOR_CHANGE_POINTS_ABSENCE '" & _Cod_Linea_Seleccionada & "', '" & FechaServer.ToShortDateString & "','" & Det_Turno & "'"

            pan_Listado.Controls.Clear()

            Dim Column = 5
            ren = 5

            Dim ds As DataSet

            ds = Consulta_Datos(sql, conexionERP)
            For i = 0 To ds.Tables(0).Rows.Count - 1
                AgregarIcono(ds.Tables(0).Rows(i)("Station").ToString.Trim, Column, ds.Tables(0).Rows(i)("Operator_no"), ds.Tables(0).Rows(i)("IM_BLOB"))
                Column = Column + 75
            Next
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub AgregarPuntoDeCambioToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles AgregarPuntoDeCambioToolStripMenuItem.Click
        Try
            _var_monitor_ChangeP = GV_Attend.GetRowCellValue(GV_Attend.FocusedRowHandle, "No_Reloj").ToString.Trim
            Dim Estacion_sel = GV_Attend.GetRowCellValue(GV_Attend.FocusedRowHandle, "Estacion").ToString.Trim
            Dim forma As New aaids_monitor_change_point(Estacion_sel, _Cod_Linea_Seleccionada)
            forma.ShowDialog()
            CargaAsistenciaFormacion()
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub


    Private Sub lu_dEstacion_EditValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles lu_dEstacion.EditValueChanged
        Dim ds As DataSet
        Try
            btn_dGuardar.Enabled = False
            sql = "SP_AAIDS_CARGA_OPERADORES_ESCANEO_DYNALISTENER '" & FechaServer.ToShortDateString & "','" & _Cod_Linea_Seleccionada & "' , '" & lu_dEstacion.Text.Trim & "' ,'" & lbl_turnAct.Text & "'  "
            ds = Consulta_Datos(sql, conexionERP)
            If ds.Tables(0).Rows.Count > 0 Then
                lbl_dTotal.Text = ds.Tables(0).Rows.Count
                te_dNoReloj.Focus()
                ConsultaEscaneosDynaHoy()

            Else
                lbl_dTotal.Text = "0"
                gc_Dyna.DataSource = Nothing
                lbl_dEscan.Text = "0"
            End If

        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub ConsultaEscaneosDynaHoy()
        Dim ds As DataSet
        Dim HoraInicioRpt, FinRpt As String
        Try
            If lbl_turnAct.Text = "1" Then
                HoraInicioRpt = FechaServer.ToShortDateString & " 06:29:00" 'PRIMER TURNO
                FinRpt = FechaServer.ToShortDateString & " 16:30:00" 'PRIMER TURNO
            Else
                ' If Now.Hour > 15 Then 'SEGUNDO TURNO MISMO DIA
                HoraInicioRpt = FechaServer.ToShortDateString & " 16:30:00" 'PRIMER TURNO
                FinRpt = FechaServer.AddDays(1).ToShortDateString & " 06:59:00" 'PRIMER TURNO

                'Else 'SEGUNDO TURNO SIGUIENTE DIA
                '    HoraInicioRpt = FechaServer.AddDays(-1).ToShortDateString & " 16:30:00" 'PRIMER TURNO
                '    FinRpt = FechaServer.ToShortDateString & " 06:30:00" 'PRIMER TURNO

                'End If

            End If
            sql = " select Shift Turno, estatus,rtrim( Station) Estacion,Operator Operador, Operator_nm NombreOp, convert(varchar(20),crtd_datetime,120) Fecha  " & _
            " from ERP_AAIDS_STATIONS_DYNALISTENER_DTL where line_c = '" & _Cod_Linea_Seleccionada & _
            "' and crtd_Datetime between '" & HoraInicioRpt & "' and '" & FinRpt & "' and station like '" & lu_dEstacion.Text & "%' and estatus >= 0  order by fecha"



            ds = Consulta_Datos(sql, conexionERP)
            gc_Dyna.DataSource = ds.Tables(0)
            gv_Dyna.BestFitColumns()
            lbl_dEscan.Text = gv_Dyna.RowCount

            If lbl_dEscan.Text = lbl_dTotal.Text Then
                te_dNoReloj.Enabled = False
                btn_dGuardar.Enabled = True
            Else
                btn_dGuardar.Enabled = False
                te_dNoReloj.Enabled = True
            End If
            If gv_Dyna.RowCount > 0 Then
                gv_Dyna.Columns("estatus").Visible = False
                If gv_Dyna.GetRowCellValue(gv_Dyna.RowCount - 1, "estatus") = 1 Then
                    btn_dGuardar.Enabled = False
                End If

            End If


        Catch ex As Exception
            Throw New Exception(ex.Message)
        End Try
    End Sub

    Private Function ValidaFlexibilidad(ByVal Estacion As String, ByVal NombreOp As String) As Boolean
        Dim HoraInicioRpt As String
        Try

            sql = "SELECT * FROM ERP_AAIDS_ATTEND WHERE DATE > DATEADD(DAY,-21,GETDATE()) AND Operator = '" & te_dNoReloj.Text.Trim & "' AND STATION LIKE '" & Estacion.Trim.Substring(0, Estacion.Trim.Length - 1) & "%'"
            If Not Existe_Dato(sql, conexionERP) Then
                sql = "SELECT * FROM ERP_AAIDS_CHANGE_POINTS_CERTIF  WHERE DATE > DATEADD(DAY,-21,GETDATE()) AND Operator_no = '" & te_dNoReloj.Text.Trim & "' AND STATION LIKE '" & Estacion.Trim.Substring(0, Estacion.Trim.Length - 1) & "%'"
                If Not Existe_Dato(sql, conexionERP) Then
                    sql = "SELECT * FROM ERP_AAIDS_CHANGE_POINTS_TEMP  WHERE Start_dt > DATEADD(DAY,-21,GETDATE()) AND Operator_no = '" & te_dNoReloj.Text.Trim & "' AND STATION LIKE '" & Estacion.Trim.Substring(0, Estacion.Trim.Length - 1) & "%'"
                    If Not Existe_Dato(sql, conexionERP) Then
                        DevExpress.XtraEditors.XtraMessageBox.Show("Operador no tiene practica en esta estacion en los ultimos dias", "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
                        te_dNoReloj.Text = ""
                        Return False
                    Else
                        Return True
                    End If
                Else
                    Return True
                End If
            Else
                Return True
            End If

        Catch ex As Exception
            Throw New Exception
        End Try
    End Function

    Private Sub te_dNoReloj_KeyPress(ByVal sender As System.Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles te_dNoReloj.KeyPress
        Dim ds As DataSet
        Dim dsC As DataSet
        Dim Noreloj As Int64
        Dim estacion, NombreOp, HoraInicioRpt, Turno, Linea, IdCertif As String
        Try
            If e.KeyChar = Chr(13) Then
                te_dNoReloj.Text = te_dNoReloj.Text.ToUpper.Replace("A", "")

                If IsNumeric(te_dNoReloj.Text) Then
                    Noreloj = te_dNoReloj.Text
                    te_dNoReloj.Text = Noreloj
                    sql = "select a.*  from erp_aaids_operators A   where Operator_no = '" & te_dNoReloj.Text.Trim & "'"
                    ds = Consulta_Datos(sql, conexionERP)
                    If ds.Tables(0).Rows.Count > 0 Then
                        estacion = lu_dEstacion.Text
                        NombreOp = ds.Tables(0).Rows(0)("Operator_nm")
                        Linea = ds.Tables(0).Rows(0)("Line")
                        Turno = Det_Turno
                        IdCertif = Consulta_Dato("SELECT  ISNULL(id_Certif,0) FROM ERP_AAIDS_STATIONS where Station like '" & estacion.Trim & "%'", conexionERP)

                    Else
                        sql = "Select prettyname from erp_aaids_colabora where cb_codigo = '" & te_dNoReloj.Text.Trim & "'"
                        dsC = Consulta_Datos(sql, conexionERP)
                        If dsC.Tables(0).Rows.Count > 0 Then
                            NombreOp = dsC.Tables(0).Rows(0)("prettyname")
                        Else
                            DevExpress.XtraEditors.XtraMessageBox.Show("Operador no existe en la tabla COLABORA", "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
                            te_dNoReloj.Text = ""
                            Exit Sub
                        End If
                        estacion = lu_dEstacion.Text.Trim
                        Linea = _Cod_Linea_Seleccionada
                        Turno = Det_Turno
                        IdCertif = Consulta_Dato("SELECT  ISNULL(id_Certif,0) FROM ERP_AAIDS_STATIONS where Station like '" & estacion.Trim & "%'", conexionERP)
                    End If

                    If IdCertif <> "0" Then
                        sql = "SP_AAIDS_VALIDA_OPERADOR_CERTIFICADO '" & IdCertif & "', '" & te_dNoReloj.Text.Trim & "'"
                        If Not Existe_Dato(sql, conexionERP) Then
                            DevExpress.XtraEditors.XtraMessageBox.Show("Operador no esta certificado para esta estacion", "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
                            te_dNoReloj.Text = ""
                            Exit Sub
                        End If
                    End If

                    If Not ValidaFlexibilidad(estacion, NombreOp) Then
                        Exit Sub
                    End If


                    If Det_Turno = 1 Then
                        HoraInicioRpt = "06"
                    Else
                        HoraInicioRpt = "16"
                    End If
                    sql = " select * from ERP_AAIDS_STATIONS_DYNALISTENER_DTL where operator = '" & te_dNoReloj.Text.Trim & "' and line_c = '" & _Cod_Linea_Seleccionada & "' and station = '" & lu_dEstacion.Text.Trim & "' and crtd_Datetime > '" & FechaServer.ToShortDateString & " " & HoraInicioRpt & ":00:00' and estatus >= 0 "
                    If Not Existe_Dato(sql, conexionERP) Then
                        sql = "INSERT INTO      ERP_AAIDS_STATIONS_DYNALISTENER_DTL VALUES ('" & _Cod_Linea_Seleccionada & "','" & lu_dEstacion.Text.Trim & "','" & estacion & "','" & Det_Turno & _
                        "','" & te_dNoReloj.Text.Trim & "','" & NombreOp & "',getdate(),0)"
                        Executa_Query(sql, conexionERP)
                        ConsultaEscaneosDynaHoy()
                        te_dNoReloj.Text = ""
                    Else
                        te_dNoReloj.Text.Trim()
                        DevExpress.XtraEditors.XtraMessageBox.Show("Operador ya se habia escaneado hoy en esta estacion", "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    End If
                Else
                    DevExpress.XtraEditors.XtraMessageBox.Show("No. de empleado incorrecto", "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
                End If

            End If
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btn_dGuardar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_dGuardar.Click
        Try
            sql = "update ERP_AAIDS_STATIONS_DYNALISTENER_DTL set estatus = 1 where estatus = 0 and station like '" & lu_dEstacion.Text.Trim & "%' and line_c  = '" & _Cod_Linea_Seleccionada & "'"
            Executa_Query(sql, conexionERP)
            btn_dGuardar.Enabled = False
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)

        End Try
    End Sub

    Private Sub gv_Dyna_RowStyle(ByVal sender As System.Object, ByVal e As DevExpress.XtraGrid.Views.Grid.RowStyleEventArgs) Handles gv_Dyna.RowStyle
        Try
            If e.RowHandle = 0 Then
                e.Appearance.BackColor = Color.PaleGreen
            End If

        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub ToolStripMenuItem6_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)

    End Sub

    Private Sub te_meLider_KeyPress(ByVal sender As System.Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles te_meLider.KeyPress

        If e.KeyChar = Chr(13) Then
            Try
                Dim NoReloj As Int64
                If te_meLider.Text.ToUpper.Contains("A") Then
                    te_meLider.Text = te_meLider.Text.ToUpper.Replace("A", "")
                    If IsNumeric(te_meLider.Text) Then
                        NoReloj = te_meLider.Text
                        sql = "select * from ERP_AAIDS_USERS where USER_LEVEL =1 AND pass = '" & NoReloj & "' "
                        If Existe_Dato(sql, conexionERP) Then
                            gct_Encinte.Visible = False
                            te_eNoReloj.Enabled = True

                            sql = "select * from ERP_AAIDS_TAPE_METHOD_LEADER_DTL where line_c ='" & _Cod_Linea_Seleccionada & "' and met_num = '" & MetNum & "' and shift = '" & Det_Turno & "' and convert(varchar(10), crtd_datetime,101) = convert(varchar(10), getdate(),101) "
                            If Not Existe_Dato(sql, conexionERP) Then
                                sql = "insert into ERP_AAIDS_TAPE_METHOD_LEADER_DTL values ('" & _var_monitor_line & "','" & NoReloj & "','" & Det_Turno & "','" & MetNum & "',getdate())"
                                Executa_Query(sql, conexionERP)
                            End If
                            te_eNoReloj.Focus()
                        Else
                            DevExpress.XtraEditors.XtraMessageBox.Show("Numero de reloj incorrecto", "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
                            te_meLider.Text = ""
                            gct_Encinte.Visible = True
                            te_eNoReloj.Enabled = False
                        End If
                    Else

                        DevExpress.XtraEditors.XtraMessageBox.Show("Error al escanear gafete", "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
                        te_meLider.Text = ""
                    End If
                Else
                    DevExpress.XtraEditors.XtraMessageBox.Show("Escanee su gafete", "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    te_meLider.Text = ""
                End If
            Catch ex As Exception
                DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try



        End If


    End Sub

    Private Sub BTN_QA_ADD_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BTN_QA_ADD.Click
        Dim CC, PC, YK, PPH, TURNO As Int16
        Try
            If RB_1T.Checked Then
                TURNO = 1
            Else
                TURNO = 2
            End If

            If chk_cc.Checked Then
                CC = 1
            Else
                CC = 0
            End If
            If chk_pc.Checked Then
                PC = 1
            Else
                PC = 0
            End If
            If chk_pph.Checked Then
                PPH = 1
            Else
                PPH = 0
            End If
            If chk_yo.Checked Then
                YK = 1
            Else
                YK = 0
            End If

            sql = "DELETE FROM ERP_AAIDS_STATIONS_QA_VISUAL WHERE LINE_C= '" & _var_monitor_line & "' AND STATION = '" & lu_qa_estacion.Text & "' AND SHIFT = '" & TURNO & "' "
            Executa_Query(sql, conexionERP)
            sql = " INSERT INTO ERP_AAIDS_STATIONS_QA_VISUAL VALUES  ('" & _var_monitor_line & "','" & TURNO & "','" & lu_qa_estacion.Text & "','" & YK & "','" & PPH & "','" & PC & "','" & CC & "')"
            Executa_Query(sql, conexionERP)
            DevExpress.XtraEditors.XtraMessageBox.Show("Informacion registrada", "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Information)

            chk_cc.Checked = False
            chk_pc.Checked = False
            chk_pph.Checked = False
            chk_yo.Checked = False

        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub te_qagafetes_KeyPress(ByVal sender As System.Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles te_qagafetes.KeyPress
        If e.KeyChar = Chr(13) Then
            Dim noreloj As Int64
            Try
                te_qagafetes.Text = te_qagafetes.Text.ToUpper.Replace("A", "")
                If IsNumeric(te_qagafetes.Text) Then
                    noreloj = te_qagafetes.Text
                    sql = " select * from ERP_AAIDS_USERS where User_Level in (0,2) and Pass ='" & noreloj & "' "
                    If Existe_Dato(sql, conexionERP) Then
                        Dim frCrit As New aaids_qa_estaciones_criticas
                        If RB_1T.Checked Then
                            frCrit._Turno = 1
                        Else
                            frCrit._Turno = 2
                        End If
                        frCrit.ShowDialog()
                    Else
                        DevExpress.XtraEditors.XtraMessageBox.Show("No tiene permisos para administrar estaciones criticas", "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    End If
                Else
                    Panel4.Visible = True
                End If
                te_qagafetes.Text = ""
            Catch ex As Exception
                DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)

            End Try
        End If

    End Sub

    Private Sub GV_Formacion_RowCellStyle(ByVal sender As System.Object, ByVal e As DevExpress.XtraGrid.Views.Grid.RowCellStyleEventArgs) Handles GV_Formacion.RowCellStyle
        Try
            If e.Column.ColumnHandle > 4 Then
                e.Appearance.ForeColor = Color.White
                If e.CellValue.ToString = "1" Then
                    e.Appearance.BackColor = Color.DarkOrange
                    e.Appearance.ForeColor = Color.DarkOrange
                Else
                    e.Appearance.BackColor = Color.White
                    e.Appearance.ForeColor = Color.White
                End If
            End If

        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btn_sustituir_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_sustituir.Click
        btn_sustituir.Enabled = False
        Dim relojSel As Int64
        Dim HoraInicioRpt As String
        Try
            If Det_Turno = 1 Then
                HoraInicioRpt = "06"
            Else
                HoraInicioRpt = "16"
            End If

            relojSel = gv_Dyna.GetRowCellValue(gv_Dyna.FocusedRowHandle, "Operador")

            If DevExpress.XtraEditors.XtraMessageBox.Show("Desea eliminar el registro del operador: " & relojSel & "?" & vbCrLf & "Debera reemplazarlo para poder usar el Dynalistener", "AAIDS", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = Windows.Forms.DialogResult.Yes Then

                sql = "update  ERP_AAIDS_STATIONS_DYNALISTENER_DTL set estatus = -1 where operator = '" & relojSel & "' and crtd_Datetime > '" & FechaServer.ToShortDateString & " " & HoraInicioRpt & ":00:00'"
                Executa_Query(sql, conexionERP)
                sql = "update  ERP_AAIDS_STATIONS_DYNALISTENER_DTL set estatus = 0 where operator != '" & relojSel & "'  and estatus = 1 and crtd_Datetime > '" & _
                FechaServer.ToShortDateString & " " & HoraInicioRpt & ":00:00' and Station_mst = '" & lu_dEstacion.Text.Trim & "' and line_c = '" & _var_monitor_line & "' "

                Executa_Query(sql, conexionERP)
                ConsultaEscaneosDynaHoy()
            End If

        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)

        End Try
    End Sub

    Private Sub ContextMenuStrip2_Opening(ByVal sender As System.Object, ByVal e As System.ComponentModel.CancelEventArgs)

    End Sub

    Private Sub gc_Dyna_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles gc_Dyna.Click
        btn_sustituir.Enabled = True
    End Sub

    Private Sub RegistrarPuntoDeCambioTemporalToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles RegistrarPuntoDeCambioTemporalToolStripMenuItem.Click
        Try
            _var_monitor_ChangeP = GV_Attend.GetRowCellValue(GV_Attend.FocusedRowHandle, "No_Reloj").ToString.Trim
            Dim Estacion_sel = GV_Attend.GetRowCellValue(GV_Attend.FocusedRowHandle, "Estacion").ToString.Trim
            Dim forma As New aaids_monitor_change_points(Estacion_sel, _Cod_Linea_Seleccionada)
            forma.ShowDialog()
            CargaAsistenciaFormacion()
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub de_eFecha_EditValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles de_eFecha.EditValueChanged
        lbl_encinte_lider.Text = ""
    End Sub

    Private Sub te_iLider_KeyPress(ByVal sender As System.Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles te_iLider.KeyPress
        If e.KeyChar = Chr(13) Then
            Dim ds As DataSet
            Try
                Dim NoReloj As Int64
                If te_iLider.Text.ToUpper.Contains("A") Then
                    te_iLider.Text = te_iLider.Text.ToUpper.Replace("A", "")
                    If IsNumeric(te_iLider.Text) Then
                        NoReloj = te_iLider.Text
                        sql = "select * from ERP_AAIDS_USERS where USER_LEVEL =1 AND pass = '" & NoReloj & "' "
                        ds = Consulta_Datos(sql, conexionERP)
                        If ds.Tables(0).Rows.Count > 0 Then
                            gct_LiderInsercion.Visible = False

                            sql = "select * from ERP_AAIDS_INSERTION_METHOD_LEADER_DTL where line_c = '" & _var_monitor_line & "' and Shift = '" & Det_Turno & "' and Met_Num = '" & MetNum & "' and convert(varchar(10), Crtd_Datetime,101) = convert(varchar(10), getdate(),101) "
                            If Not Existe_Dato(sql, conexionERP) Then
                                sql = "insert into [ERP_AAIDS_INSERTION_METHOD_LEADER_DTL] values ('" & _var_monitor_line & "','" & NoReloj & "','" & ds.Tables(0).Rows(0)("User_Name").ToString & "','" & Det_Turno & "','" & MetNum & "',getdate())"
                                Executa_Query(sql, conexionERP)
                            End If
                            TB_Codigo_Empl.Focus()
                        Else
                            DevExpress.XtraEditors.XtraMessageBox.Show("Numero de reloj incorrecto", "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
                            te_meLider.Text = ""
                            gct_Encinte.Visible = True
                            te_eNoReloj.Enabled = False
                        End If
                    Else

                        DevExpress.XtraEditors.XtraMessageBox.Show("Error al escanear gafete", "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
                        te_meLider.Text = ""
                    End If
                Else
                    DevExpress.XtraEditors.XtraMessageBox.Show("Escanee su gafete", "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    te_meLider.Text = ""
                End If
            Catch ex As Exception
                DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try



        End If

    End Sub

    Private Sub te_clave_admin_KeyPress(ByVal sender As System.Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles te_clave_admin.KeyPress
        Try
            Dim NoReloj As Int64

            If e.KeyChar = Chr(13) Then

                te_clave_admin.Text = te_clave_admin.Text.ToUpper.Replace("A", "")

                If Not IsNumeric(te_clave_admin.Text) Then
                    DevExpress.XtraEditors.XtraMessageBox.Show("Clave incorrecta", "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    te_clave_admin.Text = ""
                    Exit Sub
                End If

                NoReloj = te_clave_admin.Text

                sql = "select user_id from ERP_AAIDS_USERS where  pass = '" & NoReloj & "' AND USER_LEVEL =0 "
                If Existe_Dato(sql, conexionERP) Then
                    pnl_admin.Visible = False

                Else
                    DevExpress.XtraEditors.XtraMessageBox.Show("Clave incorrecta", "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Warning)

                End If
                te_clave_admin.Text = ""
            End If
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub
End Class


