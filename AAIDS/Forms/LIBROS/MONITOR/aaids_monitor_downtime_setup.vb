Public Class aaids_monitor_downtime_setup 
    Dim FechaProd As DateTime
    Dim OpNumb As Int64


    Private Sub aaids_monitor_downtime_setup_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Try
            FechaProd = Consulta_Dato("select getdate()", conexionERP)
            CargaTpoMuerto()
            te_codigo.Visible = False
            Label1.Visible = False
            Timer1.Enabled = False
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Public Sub CargaTpoMuerto()
        Try

            Dim RepositoryE, RepositoryM As New DevExpress.XtraEditors.Repository.RepositoryItemLookUpEdit

            Dim RepositoryEstatus As New DevExpress.XtraEditors.Repository.RepositoryItemComboBox


            Dim turno As String = DeterminaTurno()
            Dim ds, ds_depto, dsEstatus As New DataSet
            If turno = "1" Then
                'sql = "select  '' Estacion, '' as Motivo,'' Contramedida,'' Responsable,'' Estatus, isnull(down_time, 0) as TpoMuerto, convert(char(25), down_time_start, 120)as HoraInicio, convert(char(25), down_time_end, 120)as HoraFin FROM ERP_AAIDS_DOWNTIME where line_c = '" & _var_monitor_line & "' " & _
                '"and department = '' and down_time_start between convert(char(15), getdate(), 101) + ' 07:00' and convert(char(15), getdate(), 101) + ' 16:59' order by crtd_datetime"
                sql = "SP_AAIDS_DOWNTIME_CARGA_TIEMPOS_PEND_ASIGNAR '" & _var_monitor_line & "','1'"
            Else
                If FechaProd.Hour > 16 Then ' segundo turno despues de las 5pm
                    'sql = "select  '' Estacion, '' as Motivo,'' Contramedida,'' Responsable,'' Estatus, isnull(down_time, 0) as TpoMuerto, convert(char(25), down_time_start, 120)as HoraInicio, convert(char(25), down_time_end, 120)as HoraFin FROM ERP_AAIDS_DOWNTIME where line_c = '" & _var_monitor_line & "' " & _
                    '" and department = '' and down_time_start between convert(char(15), getdate(), 101) + ' 16:59' and convert(char(15), dateadd(dd, 1, getdate()), 101) + ' 02:30' order by crtd_datetime"
                    sql = "SP_AAIDS_DOWNTIME_CARGA_TIEMPOS_PEND_ASIGNAR '" & _var_monitor_line & "','2'"
                Else 'segundo turno al dia siguiente 1 o 2 am
                    'sql = "select '' Estacion,  '' as Motivo,'' Contramedida,'' Responsable,'' Estatus, isnull(down_time, 0) as TpoMuerto, convert(char(25), down_time_start, 120)as HoraInicio, convert(char(25), down_time_end, 120)as HoraFin FROM ERP_AAIDS_DOWNTIME where line_c = '" & _var_monitor_line & "' " & _
                    '" and department = '' and down_time_start between convert(char(15), dateadd(dd, -1, getdate()), 101) + ' 16:59' and convert(char(15), getdate(), 101) + ' 02:30' order by crtd_datetime"
                    sql = "SP_AAIDS_DOWNTIME_CARGA_TIEMPOS_PEND_ASIGNAR '" & _var_monitor_line & "','3'"
                End If
            End If

            ds = Consulta_Datos(sql, conexionERP)
            GridControl1.DataSource = Nothing
            GridControl1.DataSource = ds.Tables(0)

            sql = " SP_AAIDS_DOWNTIME_DEPARTMENT_ASSIGN "
            ds_depto = Consulta_Datos(sql, conexionERP)
            RepositoryM.DisplayMember = "Motivo"
            RepositoryM.ValueMember = "Motivo"
            RepositoryM.DataSource = ds_depto.Tables(0)
            GridView1.Columns(1).ColumnEdit = RepositoryM

            Dim ds_estac As DataSet
            sql = "select TOP 1 'NA' AS Estacion FROM ERP_AAIDS_OPERATORS union all select distinct rtrim(Station) Estacion from ERP_AAIDS_OPERATORS where Line = '" & _var_monitor_line & "' and Shift = '1'"
            ds_estac = Consulta_Datos(sql, conexionERP)
            RepositoryE.DisplayMember = "Estacion"
            RepositoryE.ValueMember = "Estacion"
            RepositoryE.DataSource = ds_estac.Tables(0)
            GridView1.Columns(0).ColumnEdit = RepositoryE

           

            RepositoryEstatus.Items.Add("0")
            RepositoryEstatus.Items.Add("25")
            RepositoryEstatus.Items.Add("50")
            RepositoryEstatus.Items.Add("75")
            RepositoryEstatus.Items.Add("100")
             
            GridView1.Columns(4).ColumnEdit = RepositoryEstatus

        Catch ex As Exception
            Throw New Exception(ex.Message)
        End Try
    End Sub

   

    Public Sub CargaTpoMuertoOprador(ByVal Noreloj As String)
        Dim RepositoryE, RepositoryM As New DevExpress.XtraEditors.Repository.RepositoryItemLookUpEdit
        Dim RepositoryEstatus As New DevExpress.XtraEditors.Repository.RepositoryItemComboBox

        Try
            Dim turno As String = DeterminaTurno()
            Dim ds, ds_depto, dsestatus As New DataSet
            If turno = "1" Then

                'sql = "select  '' Estacion, '' as Motivo, isnull(down_time, 0) as TpoMuerto, convert(char(25), down_time_start, 120)as HoraInicio, convert(char(25), down_time_end, 120)as HoraFin FROM ERP_AAIDS_DOWNTIME where line_c = '" & _var_monitor_line & "' " & _
                '"and department = '' and down_time_start between convert(char(15), getdate(), 101) + ' 07:00' and convert(char(15), getdate(), 101) + ' 16:59' order by crtd_datetime"
                sql = "SP_AAIDS_DOWNTIME_CARGA_TIEMPOS_PEND_ASIGNAR '" & _var_monitor_line & "','1'"
            Else
                If FechaProd.Hour > 16 Then ' segundo turno despues de las 5pm
                    'sql = "select  '' Estacion, '' as Motivo, isnull(down_time, 0) as TpoMuerto, convert(char(25), down_time_start, 120)as HoraInicio, convert(char(25), down_time_end, 120)as HoraFin FROM ERP_AAIDS_DOWNTIME where line_c = '" & _var_monitor_line & "' " & _
                    '" and department = '' and down_time_start between convert(char(15), getdate(), 101) + ' 16:59' and convert(char(15), dateadd(dd, 1, getdate()), 101) + ' 02:30' order by crtd_datetime"
                    sql = "SP_AAIDS_DOWNTIME_CARGA_TIEMPOS_PEND_ASIGNAR '" & _var_monitor_line & "','2'"
                Else 'segundo turno al dia siguiente 1 o 2 am
                    'sql = "select '' Estacion,  '' as Motivo, isnull(down_time, 0) as TpoMuerto, convert(char(25), down_time_start, 120)as HoraInicio, convert(char(25), down_time_end, 120)as HoraFin FROM ERP_AAIDS_DOWNTIME where line_c = '" & _var_monitor_line & "' " & _
                    '" and department = '' and down_time_start between convert(char(15), dateadd(dd, -1, getdate()), 101) + ' 16:59' and convert(char(15), getdate(), 101) + ' 02:30' order by crtd_datetime"
                    sql = "SP_AAIDS_DOWNTIME_CARGA_TIEMPOS_PEND_ASIGNAR '" & _var_monitor_line & "','3'"
                End If
            End If



            ds = Consulta_Datos(sql, conexionERP)
            GridControl1.DataSource = Nothing
            GridControl1.DataSource = ds.Tables(0)
            sql = " SP_AAIDS_DOWNTIME_DEPARTMENT_OPERATOR '" & Noreloj & "' "
            ds_depto = Consulta_Datos(sql, conexionERP)
            RepositoryM.DisplayMember = "Motivo"
            RepositoryM.ValueMember = "Motivo"
            RepositoryM.DataSource = ds_depto.Tables(0)
            GridView1.Columns(1).ColumnEdit = RepositoryM

            Dim ds_estac As DataSet
            sql = "select TOP 1 'NA' AS Estacion FROM ERP_AAIDS_OPERATORS union all select distinct rtrim(Station) Estacion from ERP_AAIDS_OPERATORS where Line = '" & _var_monitor_line & "' and Shift = '1'"
            ds_estac = Consulta_Datos(sql, conexionERP)
            RepositoryE.DisplayMember = "Estacion"
            RepositoryE.ValueMember = "Estacion"
            RepositoryE.DataSource = ds_estac.Tables(0)
            GridView1.Columns(0).ColumnEdit = RepositoryE

            RepositoryEstatus.Items.Add("0")
            RepositoryEstatus.Items.Add("25")
            RepositoryEstatus.Items.Add("50")
            RepositoryEstatus.Items.Add("75")
            RepositoryEstatus.Items.Add("100")

            GridView1.Columns(4).ColumnEdit = RepositoryEstatus
        Catch ex As Exception
            Throw New Exception(ex.Message)
        End Try
    End Sub


    Private Sub Btn_aceptar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Btn_aceptar.Click
        Dim turno As String = DeterminaTurno()
        Dim instr_sql As String
        Dim motivo, fechaInicio, contramedida, responsable, estatus As String
        Try

           
            Dim valorMotivo As Object = GridView1.GetRowCellValue(GridView1.FocusedRowHandle, GridView1.Columns(1).FieldName)

            If valorMotivo IsNot Nothing AndAlso Not String.IsNullOrEmpty(valorMotivo.ToString()) Then
                Dim partes As String() = valorMotivo.ToString().Split("-")
                If partes.Length > 1 Then
                    motivo = partes(1).Trim()
                Else
                    motivo = valorMotivo.ToString().Trim()
                End If
            Else
                DevExpress.XtraEditors.XtraMessageBox.Show("Debes ingresar un motivo", "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If

            Dim valorContramedida As Object = GridView1.GetRowCellValue(GridView1.FocusedRowHandle, GridView1.Columns(2).FieldName)
            If valorContramedida Is Nothing OrElse (TypeOf valorContramedida Is String AndAlso String.IsNullOrEmpty(CType(valorContramedida, String))) Then
                DevExpress.XtraEditors.XtraMessageBox.Show("Debes seleccionar una contramedida", "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If

            Dim valorResponsable As Object = GridView1.GetRowCellValue(GridView1.FocusedRowHandle, GridView1.Columns(3).FieldName)
            If valorResponsable Is Nothing OrElse (TypeOf valorResponsable Is String AndAlso String.IsNullOrEmpty(CType(valorResponsable, String))) Then
                DevExpress.XtraEditors.XtraMessageBox.Show("Debes ingresar un responsable", "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If

            Dim valorEstatus As Object = GridView1.GetRowCellValue(GridView1.FocusedRowHandle, GridView1.Columns(4).FieldName)
            If valorEstatus Is Nothing OrElse (TypeOf valorEstatus Is String AndAlso String.IsNullOrEmpty(CType(valorEstatus, String))) Then
                DevExpress.XtraEditors.XtraMessageBox.Show("Debes seleccionar un estatus", "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If

            fechaInicio = GridView1.GetRowCellValue(GridView1.FocusedRowHandle, GridView1.Columns(6).FieldName)
            contramedida = valorContramedida.ToString().Trim()
            responsable = valorResponsable.ToString().Trim()
            estatus = valorEstatus.ToString().Trim()

            If txt_verificador.Text = "" Then
                DevExpress.XtraEditors.XtraMessageBox.Show("Por favor ingresa un verificador", "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                txt_verificador.Focus()
                Return
            End If

            If txt_nombre.Text = "" Then
                DevExpress.XtraEditors.XtraMessageBox.Show("Por favor ingresa un verificador", "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                txt_verificador.Focus()
                Return
            End If
        

            sql = "SP_erp_aaids_downtime_analisis_ng '" & fechaInicio & "','" & _var_monitor_line & "','" & motivo & "','" & contramedida & "','" & responsable & "','" & estatus & "','" & txt_nombre.Text.Trim & "'"
            Executa_Query(sql, conexionERP)

            DevExpress.XtraEditors.XtraMessageBox.Show("Registrado con exito", "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Information)

            If turno = "1" Then
                instr_sql = "and down_time_start between convert(char(15), getdate(), 101) + ' 07:00' and convert(char(15), getdate(), 101) + ' 16:59'"
            Else
                If turno = "2" Then
                    instr_sql = "and down_time_start between convert(char(15), getdate(), 101) + ' 16:59' and convert(char(15), dateadd(dd, 1, getdate()), 101) + ' 02:30'"
                Else
                    instr_sql = "and down_time_start between convert(char(15), dateadd(dd, -1, getdate()), 101) + ' 16:59' and convert(char(15), getdate(), 101) + ' 02:30'"
                End If
            End If
            For i = 0 To GridView1.RowCount - 1
                If GridView1.GetRowCellValue(i, "Motivo").ToString.Trim.Length <> 0 Then
                    If GridView1.GetRowCellValue(i, "Estacion").ToString.Trim.Length <> 0 Then
                        sql = "update ERP_AAIDS_DOWNTIME set department = '" & GridView1.GetRowCellValue(i, "Motivo").ToString.Split("-").GetValue(0).ToString.Trim & "', " & _
                            "reason_1 = '" & GridView1.GetRowCellValue(i, "Motivo").ToString.Split("-").GetValue(1).ToString.Trim & "',employee_id = '" & OpNumb & "', Estacion = '" & GridView1.GetRowCellValue(i, "Estacion").ToString.Trim & "'  where line_c = '" & _var_monitor_line & "' " & _
                            "and rtrim(ltrim(department)) = '' and down_time = " & GridView1.GetRowCellValue(i, "TpoMuerto").ToString.Trim & " " & instr_sql
                        Executa_Query(sql, conexionERP)
                    Else
                        DevExpress.XtraEditors.XtraMessageBox.Show("Seleccione la estacion", "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)

                    End If
                End If
            Next i

            Me.Close()
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btn_asing_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_asing.Click
        Try
            GridControl1.DataSource = Nothing
            OpNumb = 0

            If btn_asing.Text = "Asignar TM Operador" Then
                Panel1.BackColor = Color.Orange
                btn_asing.Text = "Asignar TM General"
                Btn_aceptar.Enabled = False
                te_codigo.Visible = True
                Label1.Visible = True
                Timer1.Enabled = True
                te_codigo.Focus()
            Else
                btn_asing.Text = "Asignar TM Operador"
                Btn_aceptar.Enabled = True
                Panel1.BackColor = Color.Transparent

                te_codigo.Visible = False
                Label1.Visible = False
                Timer1.Enabled = False
                CargaTpoMuerto()

            End If


        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub Timer1_Tick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Timer1.Tick
        Try
            te_codigo.Text = ""
        Catch ex As Exception

        End Try
    End Sub

    Private Sub te_codigo_KeyPress(ByVal sender As System.Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles te_codigo.KeyPress
        Dim DS As DataSet
        Try
            If e.KeyChar = Chr(13) Then

                sql = "SP_AAIDS_DOWNTIME_DEPARTMENT_OPERATOR '" & te_codigo.Text & "'"
                DS = Consulta_Datos(sql, conexionERP)
                If DS.Tables(0).Rows.Count > 0 Then
                    CargaTpoMuertoOprador(te_codigo.Text)
                    Btn_aceptar.Enabled = True
                    OpNumb = te_codigo.Text
                Else
                    DevExpress.XtraEditors.XtraMessageBox.Show("Clave incorrecta", "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    Btn_aceptar.Enabled = False
                End If

            End If
        Catch ex As Exception

        End Try
    End Sub

    Private Sub txt_verificador_KeyPress(ByVal sender As System.Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txt_verificador.KeyPress
        Try
            If Asc(e.KeyChar) = 13 Then
                e.Handled = True

                txt_verificador.Text = txt_verificador.Text.ToUpper.Replace("A", "")
                txt_verificador.Text = Convert.ToInt64(txt_verificador.Text).ToString

                sql = "SELECT PRETTYNAME FROM erp_aaids_colabora where cb_codigo = '" & txt_verificador.Text.Trim & "'"

                If Existe_Dato(sql, conexionERP) Then
                    Dim nombre As String = Consulta_Dato(sql, conexionERP)
                    txt_nombre.Text = nombre
                Else
                    MessageBox.Show("El colaborador ingresado no existe.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    txt_nombre.Text = ""
                    txt_verificador.Text = ""
                    txt_verificador.Focus()
                End If

            End If
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub
End Class