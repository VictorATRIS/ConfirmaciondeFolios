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
        Dim RepositoryE, RepositoryM As New DevExpress.XtraEditors.Repository.RepositoryItemLookUpEdit
        Dim turno As String = DeterminaTurno()
        Dim ds, ds_depto As New DataSet
        If turno = "1" Then 
            sql = "select  '' Estacion, '' as Motivo, isnull(down_time, 0) as TpoMuerto, convert(char(25), down_time_start, 120)as HoraInicio, convert(char(25), down_time_end, 120)as HoraFin FROM ERP_AAIDS_DOWNTIME where line_c = '" & _var_monitor_line & "' " & _
            "and department = '' and down_time_start between convert(char(15), getdate(), 101) + ' 07:00' and convert(char(15), getdate(), 101) + ' 16:59' order by crtd_datetime"
        Else
            If FechaProd.Hour > 16 Then ' segundo turno despues de las 5pm
                sql = "select  '' Estacion, '' as Motivo, isnull(down_time, 0) as TpoMuerto, convert(char(25), down_time_start, 120)as HoraInicio, convert(char(25), down_time_end, 120)as HoraFin FROM ERP_AAIDS_DOWNTIME where line_c = '" & _var_monitor_line & "' " & _
                " and department = '' and down_time_start between convert(char(15), getdate(), 101) + ' 16:59' and convert(char(15), dateadd(dd, 1, getdate()), 101) + ' 02:30' order by crtd_datetime"
            Else 'segundo turno al dia siguiente 1 o 2 am
                sql = "select '' Estacion,  '' as Motivo, isnull(down_time, 0) as TpoMuerto, convert(char(25), down_time_start, 120)as HoraInicio, convert(char(25), down_time_end, 120)as HoraFin FROM ERP_AAIDS_DOWNTIME where line_c = '" & _var_monitor_line & "' " & _
                " and department = '' and down_time_start between convert(char(15), dateadd(dd, -1, getdate()), 101) + ' 16:59' and convert(char(15), getdate(), 101) + ' 02:30' order by crtd_datetime"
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

    End Sub

    Public Sub CargaTpoMuertoSistemas()
        Dim RepositoryE, RepositoryM As New DevExpress.XtraEditors.Repository.RepositoryItemLookUpEdit
        Dim turno As String = DeterminaTurno()
        Dim ds, ds_depto As New DataSet
        If turno = "1" Then

            sql = "select  '' Estacion, '' as Motivo, isnull(down_time, 0) as TpoMuerto, convert(char(25), down_time_start, 120)as HoraInicio, convert(char(25), down_time_end, 120)as HoraFin FROM ERP_AAIDS_DOWNTIME where line_c = '" & _var_monitor_line & "' " & _
            "and department = '' and down_time_start between convert(char(15), getdate(), 101) + ' 07:00' and convert(char(15), getdate(), 101) + ' 16:59' order by crtd_datetime"
        Else
            If FechaProd.Hour > 16 Then ' segundo turno despues de las 5pm
                sql = "select  '' Estacion, '' as Motivo, isnull(down_time, 0) as TpoMuerto, convert(char(25), down_time_start, 120)as HoraInicio, convert(char(25), down_time_end, 120)as HoraFin FROM ERP_AAIDS_DOWNTIME where line_c = '" & _var_monitor_line & "' " & _
                " and department = '' and down_time_start between convert(char(15), getdate(), 101) + ' 16:59' and convert(char(15), dateadd(dd, 1, getdate()), 101) + ' 02:30' order by crtd_datetime"
            Else 'segundo turno al dia siguiente 1 o 2 am
                sql = "select '' Estacion,  '' as Motivo, isnull(down_time, 0) as TpoMuerto, convert(char(25), down_time_start, 120)as HoraInicio, convert(char(25), down_time_end, 120)as HoraFin FROM ERP_AAIDS_DOWNTIME where line_c = '" & _var_monitor_line & "' " & _
                " and department = '' and down_time_start between convert(char(15), dateadd(dd, -1, getdate()), 101) + ' 16:59' and convert(char(15), getdate(), 101) + ' 02:30' order by crtd_datetime"
            End If
        End If



        ds = Consulta_Datos(sql, conexionERP)
        GridControl1.DataSource = Nothing
        GridControl1.DataSource = ds.Tables(0)
        sql = " SP_AAIDS_DOWNTIME_DEPARTMENT_ASSIGN_IS "
        ds_depto = Consulta_Datos(sql, conexionERP)
        RepositoryM.DisplayMember = "Motivo"
        RepositoryM.ValueMember = "Motivo"
        RepositoryM.DataSource = ds_depto.Tables(0)
        GridView1.Columns(1).ColumnEdit = RepositoryM


    End Sub

    Private Sub Btn_aceptar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Btn_aceptar.Click
        Dim turno As String = DeterminaTurno()
        Dim instr_sql As String
        Try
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
                If GridView1.GetRowCellValue(i, "Motivo").ToString.Trim.Length <> 0  Then
                    if GridView1.GetRowCellValue(i, "Estacion").ToString.Trim.Length <> 0  then
                        sql = "update ERP_AAIDS_DOWNTIME set department = '" & GridView1.GetRowCellValue(i, "Motivo").ToString.Split("-").GetValue(0).ToString.Trim & "', " & _
                            "reason_1 = '" & GridView1.GetRowCellValue(i, "Motivo").ToString.Split("-").GetValue(1).ToString.Trim & "',employee_id = '" & OpNumb & "', Estacion = '" & GridView1.GetRowCellValue(i, "Estacion").ToString.Trim & "'  where line_c = '" & _var_monitor_line & "' " & _
                            "and rtrim(ltrim(department)) = '' and down_time = " & GridView1.GetRowCellValue(i, "TpoMuerto").ToString.Trim & " " & instr_sql
                    Executa_Query(sql, conexionERP)
                        else
                        DevExpress.XtraEditors.XtraMessageBox.Show("Seleccione la estacion", "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)

                        end if
                End If
            Next i
            Close()
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btn_asing_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_asing.Click
        Try
            GridControl1.DataSource = Nothing
            OpNumb = 0

            If btn_asing.Text = "Asignar TM Sistemas" Then
                Panel1.BackColor = Color.Orange
                btn_asing.Text = "Asignar TM General"
                Btn_aceptar.Enabled = False
                te_codigo.Visible = True
                Label1.Visible = True
                Timer1.Enabled = True
                CargaTpoMuertoSistemas()
            Else
                btn_asing.Text = "Asignar TM Sistemas"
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
        Try
            If e.KeyChar = Chr(13) Then
                sql = "SP_AAIDS_DOWNTIME_DEPARTMENT_IS_OPERATOR '" & te_codigo.Text & "'"
                If Existe_Dato(sql, conexionERP) Then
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
End Class