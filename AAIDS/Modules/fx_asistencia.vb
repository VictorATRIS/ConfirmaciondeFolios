Public Class fx_asistencia


  
    Public Sub CargaDptos(ByVal LuArea As DevExpress.XtraEditors.LookUpEdit)
        Try
            Dim sql = "select distinct rtrim(Departamento) Departamento from     erp_aaids_checklist_departamentos_mst  "
            Dim ds As DataSet
            ds = Consulta_Datos(sql, conexionERP)
            LuArea.Properties.DataSource = ds.Tables(0)
            LuArea.Properties.DisplayMember = "Departamento"
            LuArea.Properties.ValueMember = "Departamento"
        Catch ex As Exception
            Throw New Exception(ex.Message)
        End Try
    End Sub

    Public Sub ConsultaPuntos(ByVal LuArea As String, ByRef ds As DataSet)
        Try
            Dim sql = "select Secuencia 'No',Punto 'Descripcion', case Rango when 0 then 'Pto Checklist' else 'Pto Seguridad' end Tipo from dbo.erp_aaids_checklist_mst where area ='" & LuArea & "'  "

            ds = Consulta_Datos(sql, conexionERP)

        Catch ex As Exception
            Throw New Exception(ex.Message)
        End Try
    End Sub

    Public Sub AgregaPunto(ByVal secuencia As Int16, ByVal area As String, ByVal descripcion As String, ByVal tipo As Int16)
        Try
            Dim Sql = "insert into erp_aaids_checklist_mst values ('" & area & "','" & tipo & "','" & secuencia & "','" & descripcion & "')"
            Executa_query(Sql, conexionERP)
        Catch ex As Exception
            Throw New Exception(ex.Message)
        End Try
    End Sub

    Public Sub EliminaPunto(ByVal secuencia As Int16, ByVal area As String, ByVal descripcion As String, ByVal tipo As Int16)
        Try
            Dim Sql = "delete from    erp_aaids_checklist_mst  where area = '" & area & "' and secuencia = '" & secuencia & "'  "

            Executa_query(Sql, conexionERP)
        Catch ex As Exception
            Throw New Exception(ex.Message)
        End Try
    End Sub


    Public Sub CargaAreas(ByVal LuArea As DevExpress.XtraEditors.LookUpEdit)
        Try
            Dim sql = "select distinct rtrim(LINE_C) Area,name Nombre from ERP_AAIDS_ATTEND A LEFT JOIN ERP_CTRL_XREF_AAIDS B ON A.LINE_C = B.LINE_GACS " & _
            " WHERE DATE > DATEADD(DAY,-7,GETDATE())  union all select 'Todas','' order by area"
            Dim ds As DataSet
            ds = Consulta_Datos(sql, conexionERP)
            LuArea.Properties.DataSource = ds.Tables(0)
            LuArea.Properties.DisplayMember = "Area"
            LuArea.Properties.ValueMember = "Area"
        Catch ex As Exception
            Throw New Exception(ex.Message)

        End Try
    End Sub

      Public Sub CargaTIPO_Checklist(ByVal LuArea As DevExpress.XtraEditors.LookUpEdit)
        Try
            Dim sql = "select distinct Area from [ERP_AAIDS_Checklist_Estaciones] where area is not null order by area"
            Dim ds As DataSet
            ds = Consulta_Datos(sql, conexionERP)
            LuArea.Properties.DataSource = ds.Tables(0)
            LuArea.Properties.DisplayMember = "Area"
            LuArea.Properties.ValueMember = "Area"
        Catch ex As Exception
            Throw New Exception(ex.Message)

        End Try
    End Sub

    Public Function ValidaClaveAdmin(ByVal noreloj As String) As Boolean
        Dim ds As New DataSet

        Try
            noreloj = noreloj.ToUpper.Replace("A", "")
            If Not IsNumeric(noreloj) Then
                Return False
            End If
            noreloj = Convert.ToInt64(noreloj)

            Dim Sql = "select * from   erp_aaids_checklist_permisos where no_reloj =   '" & noreloj & "' and PERMISOS = 'Admin'"
            Return Existe_Dato(Sql, conexionERP)
        Catch ex As Exception
            Throw New Exception(ex.Message)
        End Try
    End Function


 

    '-PUNTOS CHECKLIST---------------------------------------------------------------------------------------------------------------------------------------------
    Public Sub ValidaClave(ByVal clave_libera As String, ByVal Tipo As String, ByVal _Area As String)
        Dim sql As String
        Dim noReloj As Int64
        Dim RELOJ As String

        Try
            RELOJ = clave_libera.ToUpper.Replace("A", "")
            If Not IsNumeric(RELOJ) Then
                ClaveAutoriza = False
                Exit Sub
            End If
            noReloj = Convert.ToInt64(RELOJ)
            sql = " select * from  erp_aaids_checklist_permisos where no_reloj = '" & noReloj & "' and permisos ='" & Tipo & "' "
            NoAutoriza = noReloj
            ClaveAutoriza = Existe_Dato(sql, conexionERP)
        Catch ex As Exception
            Throw New Exception(ex.Message)
        End Try
    End Sub

    Public Sub RegistraDescripcionPto(ByVal estacion As String, ByVal fecha As DateTime, ByVal turno As String, ByVal punto As Int16, ByVal Descripcion As String, ByVal dpto As String, ByVal area As String, ByVal revision As String)
        Dim sql As String


        Try
            sql = "update dbo.erp_aaids_checklist_dtl set departamento ='" & dpto & "',  Descripcion='" & Descripcion & _
                "' where convert(varchar(10),fecha,101 ) ='" & fecha.ToShortDateString & "' and punto ='" & punto & "' and area ='" & _
                area & "' and estacion ='" & estacion & "' and turno ='" & turno & "' and revision = '" & revision & "' "
            Executa_Query(sql, conexionERP)

        Catch ex As Exception
            Throw New Exception(ex.Message)
        End Try
    End Sub


    Public Sub AgregaUsuarioChecklist(ByVal area As String, ByVal usuario As String, ByVal departamento As String, ByVal permisos As String)
        Dim sql As String


        Try
            sql = "delete from  erp_aaids_checklist_permisos where area = '" & area & "' and no_reloj = '" & usuario & "'  and permisos = '" & permisos & "' "
            Executa_query(sql, conexionERP)

            sql = "insert into  erp_aaids_checklist_permisos values ('" & area & "' ,'" & departamento & "' ,'" & usuario & "' ,'" & permisos & "' )  "
            Executa_query(sql, conexionERP)

        Catch ex As Exception
            Throw New Exception(ex.Message)
        End Try
    End Sub

    Public Function ObtieneEmpleado(ByVal estacion As String, ByVal area As String, ByVal turno As Int16) As String 'Obtiene el empleado que trabaja en la estacion
        Dim sql As String
        Try
            sql = "select rtrim(ltrim(OPERATOR_NO)) + ',' + rtrim(ltrim(OPERATOR_NM)) from ERP_AAIDS_OPERATORS where LINE = '" & _VAR_MONITOR_LINE & "' and SHIFT = '" & turno & "' and STATION = '" & estacion & "'  "
            Return Consulta_Dato(sql, conexionERP)
        Catch ex As Exception
            Throw New Exception(ex.Message)
        End Try
    End Function

    Public Sub RegistraContramedidasPto(ByVal estacion As String, ByVal fecha As DateTime, ByVal turno As String, ByVal punto As Int16, ByVal responsable As String, ByVal contram As String, ByVal fechaprom As DateTime, ByVal area As String, ByVal revision As String)
        Dim sql As String


        Try
            sql = "update dbo.erp_aaids_checklist_dtl set contra_resp='" & responsable & "', contra_fecha ='" & fechaprom & "', contra_Descr='" & contram & _
                "' where convert(varchar(10),fecha,101 ) ='" & fecha.ToShortDateString & "' and punto ='" & punto & "' and area ='" & area & _
                "' and estacion ='" & estacion & "' and turno ='" & turno & "' and revision = '" & revision & "'"
            Executa_Query(sql, conexionERP)

        Catch ex As Exception
            Throw New Exception(ex.Message)
        End Try
    End Sub

    Public Sub RegistraContramedidasCORRIGE(ByVal estacion As String, ByVal fecha As DateTime, ByVal turno As String, ByVal punto As Int16, ByVal area As String, ByVal revision As String, ByRef noReloj As String)
        Dim sql As String


        Try
            'Modificado a contra_CORRIGE siendo varchar
            sql = "update dbo.erp_aaids_checklist_dtl set contra_CORRIGE= CONVERT(varchar(20), GETDATE(), 100) + ' ' + '" & noReloj & "'" & _
            " where convert(varchar(10),fecha,101 ) = '" & fecha.ToShortDateString.Trim & "' and punto = '" & punto & "' and area = '" & area.Trim & "' and estacion = '" & estacion.Trim & "'" & _
            " and turno = '" & turno & "' and revision = '" & revision & "' "
            Executa_Query(sql, conexionERP)

        Catch ex As Exception
            Throw New Exception(ex.Message)
        End Try
    End Sub


    Public Sub ConsultaDescripcionPto(ByVal estacion As String, ByVal fecha As DateTime, ByVal turno As String, ByVal punto As Int16, ByRef Describe As String, ByVal AREA As String)
        Dim sql As String
        Dim ds As DataSet

        Try
            sql = "select  Descripcion  from ERP_AAIDS_Checklist_dtl  where convert(varchar(10),fecha,101 ) ='" & fecha.ToShortDateString & "' and punto ='" & punto & "' and area ='" & AREA & "' and estacion ='" & estacion & "' and turno ='" & turno & "' "
            ds = Consulta_Datos(sql, conexionERP)
            If ds.Tables(0).Rows.Count > 0 Then
                Describe = ds.Tables(0).Rows(0)("Descripcion").ToString

            Else
                Describe = ""
            End If
        Catch ex As Exception
            Throw New Exception(ex.Message)
        End Try
    End Sub

    Public Sub ConsultaContramedidasPto(ByVal estacion As String, ByVal fecha As DateTime, ByVal turno As String, ByVal punto As Int16, ByRef contram As String, ByRef fechaprom As String, ByVal area As String, ByVal REVISION As String)
        Dim sql As String
        Dim ds As DataSet

        Try
            sql = "select  contra_Descr,isnull(contra_fecha,getdate()) contra_fecha  from erp_aaids_checklist_dtl  where convert(varchar(10),fecha,101 ) ='" & fecha.ToShortDateString & "' and punto ='" & punto & "' and area ='" & area & "' and estacion ='" & estacion & "' and turno ='" & turno & "' AND REVISION = '" & REVISION & "'"
            ds = Consulta_Datos(sql, conexionERP)
            If ds.Tables(0).Rows.Count > 0 Then
                contram = ds.Tables(0).Rows(0)("contra_Descr").ToString
                fechaprom = ds.Tables(0).Rows(0)("contra_fecha").ToString
            Else
                contram = ""
                fechaprom = Now
            End If
        Catch ex As Exception
            Throw New Exception(ex.Message)
        End Try
    End Sub
    Public Sub RechazaContramedidas(ByVal estacion As String, ByVal fecha As DateTime, ByVal turno As String, ByVal punto As Int16, ByVal responsable As String, ByVal area As String, ByVal revision As Int16)

        Try

            sql = "update dbo.Checklist_dtl  set  estatus =0,  CONTRA_CORRIGE=NULL,libera_resp=0,libera_fecha=NULL" & _
                "  where convert(varchar(10),fecha,101 ) ='" & fecha.ToShortDateString & "' and punto ='" & punto & "' and area ='" & area & "' and estacion ='" & estacion & "' and turno ='" & turno & "'   and revision = '" & revision & "' "
            Executa_Query(sql, conexionERP)

        Catch ex As Exception
            Throw New Exception(ex.Message)
        End Try
    End Sub

    Public Sub ActualizaPtoChecklist(ByVal estacion As String, ByVal fecha As DateTime, ByVal turno As String, ByVal punto As Int16, ByVal responsable As String, ByVal area As String, ByVal revision As String)
        Dim sql As String


        Try
            sql = "update    dbo.erp_aaids_checklist_dtl set  libera_resp = '" & responsable & "',libera_fecha =getdate(), estatus ='2' " & _
                "  where convert(varchar(10),fecha,101 ) ='" & fecha.ToShortDateString & "' and punto ='" & punto & "' and area ='" & area & _
                "' and estacion ='" & estacion & "' and turno ='" & turno & "' and revision = '" & revision & "' "
            Executa_Query(sql, conexionERP)

        Catch ex As Exception
            Throw New Exception(ex.Message)
        End Try
    End Sub

    Public Sub EliminaPtoChecklist(ByVal estacion As String, ByVal fecha As DateTime, ByVal turno As String, ByVal punto As Int16, ByVal resp_onsable As String, ByVal area As String, ByVal REVISION As String)
        Dim sql As String


        Try
            sql = "delete from  dbo.erp_aaids_checklist_dtl  " & _
                "  where convert(varchar(10),fecha,101 ) ='" & fecha.ToShortDateString & "' and punto ='" & punto & _
                "' and area ='" & area & "' and estacion ='" & estacion & "' and turno ='" & turno & "' and revision = '" & REVISION & "'"
            Executa_Query(sql, conexionERP)

        Catch ex As Exception
            Throw New Exception(ex.Message)
        End Try
    End Sub

    Public Function CargaHistorialPuntosChecklist(ByVal area As String, ByVal fecha As DateTime, ByVal Fecha2 As DateTime) As DataSet
        Dim sql As String
        Dim ds As New DataSet

        Try
            If area = "Todas" Then
                area = ""
            End If
            sql = "[SP_AAIDS_REPORTE_PUNTOS_CHECKLIST_POR_AREA] '" & area & "%','" & fecha & "','" & Fecha2 & "'"

            ds = Consulta_Datos(sql, conexionERP)
            Return ds
        Catch ex As Exception
            Throw New Exception(ex.Message)
        End Try
    End Function

    Public Function CargaPuntosRegistrados(ByVal Estacion As String, ByVal fechaP As String, ByVal turnoP As String) As DataSet
        Dim sql As String
        Dim ds As DataSet
        Try
            sql = "SP_AAIDS_CONSULTA_PUNTOS_CHECKLIST '" & _var_monitor_line & "','" & Estacion & "','" & fechaP & "','" & turnoP & "' "
            ds = Consulta_Datos(sql, conexionERP)
            Return ds
        Catch ex As Exception
            Throw New Exception(ex.Message)
        End Try
    End Function


    Public Sub CorregirDescripcion(ByVal estacion As String, ByVal fecha As DateTime, ByVal turno As String, ByVal punto As Int16, ByVal DESCRIPCION As String, ByVal area As String, ByVal DEPARTAMENTO As String, ByVal revision As String)
        Dim sql As String


        Try
            sql = "update dbo.ERP_AAIDS_Checklist_dtl  set DESCRIPCION='" & DESCRIPCION & "', DEPARTAMENTO = '" & DEPARTAMENTO & "'  " & _
               "  where convert(varchar(10),fecha,101 ) ='" & fecha.ToShortDateString & "' and punto ='" & punto & "' and area ='" & area & _
               "' and estacion ='" & estacion & "' and turno ='" & turno & "' and revision = '" & revision & "'"
            Executa_Query(sql, conexionERP)

        Catch ex As Exception
            Throw New Exception(ex.Message)
        End Try
    End Sub

    Public Sub EliminaContramedidas(ByVal estacion As String, ByVal fecha As DateTime, ByVal turno As String, ByVal punto As Int16, ByVal responsable As String, ByVal area As String, ByVal revision As String)
        Dim sql As String


        Try
            sql = "update dbo.ERP_AAIDS_Checklist_dtl  set  estatus =0, contra_resp=0,contra_descr='',contra_fecha= NULL,CONTRA_CORRIGE=NULL,libera_resp=0,libera_fecha=NULL" & _
                "  where convert(varchar(10),fecha,101 ) ='" & fecha.ToShortDateString & "' and punto ='" & punto & "' and area ='" & area & "' and estacion ='" & estacion & _
                "' and turno ='" & turno & "' and revision = '" & revision & "' "
            Executa_Query(sql, conexionERP)

        Catch ex As Exception
            Throw New Exception(ex.Message)
        End Try
    End Sub


    Public Function ConsultaRangoPuntoChecklist(ByVal punto As String) As String
        Dim ds As New DataSet

        Try
            Dim Sql = "select isnull(rango,0) rango from erp_aaids_checklist_mst where secuencia  =   '" & punto & "' and area = '" & _var_monitor_line & "'"
            Return Consulta_Dato(Sql, conexionERP)
        Catch ex As Exception
            Throw New Exception(ex.Message)
        End Try
    End Function

    Public Sub ConsultaNombreEstacion(ByVal noreloj As String, ByRef nombre As String, ByRef estacion As String)
        Dim ds As New DataSet

        Try

            Dim Sql = "select * from ERP_AAIDS_OPERATORS  where OPERATOR_NO =   '" & noreloj & "' and LINE = '" & _var_monitor_line & "'"
            If Not IsNumeric(noreloj) Then
                nombre = ""
                Exit Sub
            End If
            ds = Consulta_Datos(Sql, conexionERP)
            If ds.Tables(0).Rows.Count > 0 Then
                nombre = ds.Tables(0).Rows(0)("Operator_nm")
                estacion = ds.Tables(0).Rows(0)("Station")
            Else
                nombre = Consulta_Dato("select prettyname from erp_aaids_colabora where cb_codigo = '" & noreloj & "'", conexionERP)
                estacion = ""
            End If
        Catch ex As Exception
            Throw New Exception(ex.Message)
        End Try
    End Sub

    Public Function ExisteEstacionChecklist(ByVal Estacion) As STRING
        Dim sql As String

        Try
            sql = "select AREA FROM ERP_AAIDS_Checklist_Estaciones where eSTAcION ='" & Estacion & "'  "
            Return CONSULTA_DATO(sql, conexionERP)

        Catch ex As Exception
            Throw New Exception(ex.Message)
        End Try
    End Function


    Public Sub CargaTiposPorArea(ByVal Area As String, ByVal LuArea As DevExpress.XtraEditors.ComboBoxEdit)
        Dim ds As DataSet
        Try
            Dim sql = "select distinct rtrim(aREA) Tipo from ERP_AAIDS_Checklist_Estaciones    "
            LuArea.Properties.Items.Clear()
            ds = Consulta_Datos(sql, conexionERP)
            For i = 0 To ds.Tables(0).Rows.Count - 1
                LuArea.Properties.Items.Add(ds.Tables(0).Rows(i)(0))

            Next i
        Catch ex As Exception
            Throw New Exception(ex.Message)
        End Try
    End Sub

    Public Sub ConsultaEstacionesPorArea(ByVal Area As String, ByVal estacion As String, ByVal gc As DevExpress.XtraGrid.GridControl)
        Try
            Dim sql = "select Estacion, Area as TipoChecklist from ERP_AAIDS_Checklist_Estaciones WHERE     estacion like '" & estacion & "%' order by estacion"
            Dim ds As DataSet
            ds = Consulta_Datos(sql, conexionERP)
            gc.DataSource = ds.Tables(0)
        Catch ex As Exception
            Throw New Exception(ex.Message)
        End Try
    End Sub


    Public Sub AgregaNuevaEstacion(ByVal Area As String, ByVal estacion As String, ByVal tipo As String)
        Try
            Dim sql = "DELETE FROM   ERP_AAIDS_Checklist_Estaciones WHERE   ESTACION ='" & estacion & "' "
            Executa_Query(sql, conexionERP)

            sql = "insert into  ERP_AAIDS_Checklist_Estaciones values (  '" & estacion & "','" & tipo & "')"
            Executa_Query(sql, conexionERP)

              sql = "SELECT * FROM   ERP_AAIDS_STATIONS WHERE   STATION ='" & estacion & "' "
           if not existe_dato(sql, conexionerp) then
            sql = "insert into  ERP_AAIDS_STATIONS values (  '" & estacion & "',NULL,'" & tipo & "')"
            Executa_Query(sql, conexionERP)
           End If

          

        Catch ex As Exception
            Throw New Exception(ex.Message)
        End Try
    End Sub


    Public Function ValidaChecklistDuplicado(ByVal estacion As String, ByVal fecha As DateTime, ByVal revision As Int16, ByVal turno As Integer) As Boolean
        Try
            Dim sql As String
            'Dim turno As Int16
            Dim fechaC As DateTime
            '  turno = DeterminaTurno()
            If turno = 1 Then
                fechaC = fecha.ToShortDateString & " 06:40"
            Else
                fechaC = fecha.ToShortDateString & " 16:40"
            End If
            sql = "select * from ERP_AAIDS_Checklist_dtl where area ='" & _var_monitor_line & "'  and fecha > '" & fechaC & "' and estacion ='" & estacion & "' and revision = '" & revision & "' "
            Return Existe_Dato(sql, conexionERP)
        Catch ex As Exception
            Throw New Exception(ex.Message)
        End Try
    End Function

    Public Function CargaLayOutChecklist(ByVal area As String, ByVal FECHA As DateTime, ByVal TURNO As Int16, ByVal DE_FECHAMST As DateTime) As DataSet
        Dim sql As String
        Dim ds As New DataSet
        Dim FechaSemana As DateTime
        Try
            Select Case DE_FECHAMST.DayOfWeek
                Case DayOfWeek.Monday
                    FechaSemana = DE_FECHAMST

                Case DayOfWeek.Tuesday
                    FechaSemana = DE_FECHAMST.AddDays(-1)
                Case DayOfWeek.Wednesday
                    FechaSemana = DE_FECHAMST.AddDays(-2)
                Case DayOfWeek.Thursday
                    FechaSemana = DE_FECHAMST.AddDays(-3)
                Case DayOfWeek.Friday
                    FechaSemana = DE_FECHAMST.AddDays(-4)
                Case DayOfWeek.Saturday
                    FechaSemana = DE_FECHAMST.AddDays(-5)
                Case DayOfWeek.Sunday
                    FechaSemana = DE_FECHAMST.AddDays(-6)
            End Select

            sql = "[SP_AAIDS_CARGA_LAYOUT_CHECKLIST] '" & area & "','" & FECHA & "','" & TURNO & "','" & FechaSemana & "'"
            ds = Consulta_Datos(sql, conexionERP)
            Return ds
        Catch ex As Exception
            Throw New Exception(ex.Message)
        End Try
    End Function


    Public Function CargaListadoPuntos(ByVal area As String) As DataSet
        Dim sql As String
        Dim ds As DataSet
        Try
            sql = "select * from ERP_AAIDS_Checklist_mst where Area = '" & area & "' order by secuencia"
            ds = Consulta_Datos(sql, conexionERP)
            Return ds
        Catch ex As Exception
            Throw New Exception(ex.Message)
        End Try
    End Function

     Public Function ConsultaClaveRevisiones(Noreloj As String, ByRef Nombre_Operador As String, revision As String, ByRef NumReloj As Int64) As Boolean
        Dim ds As DataSet
        Dim sql As String
        Try
            If Not IsNumeric(Noreloj) Then
                Noreloj = Noreloj.ToUpper.Replace("A", "")
            Else
                Noreloj = Convert.ToInt64(Noreloj)
            End If
            If IsNumeric(Noreloj) Then
                Noreloj = Convert.ToInt64(Noreloj)
            Else
                Return False
            End If
            sql = "select * from erp_aaids_Checklist_permisos where no_reloj = '" & Noreloj & "' and permisos ='Revision" & _RevisionActual & "' "
            ds =  Consulta_Datos(sql,  conexionerp)
            If ds.Tables(0).Rows.Count > 0 Then
                Nombre_Operador = Consulta_Dato("Select prettyname from erp_aaids_colabora where cb_codigo = '" & Noreloj & "'", conexionERP)
                NumReloj = Noreloj
                Return True
            Else
                NumReloj = 0
                Nombre_Operador = ""
                Return False
            End If
        Catch ex As Exception
            Throw New Exception(ex.Message)
        End Try
    End Function


    '----------------------------------------------------------------------------------------------------------------------------------------------

End Class
