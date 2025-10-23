Public Class aaids_templates_ckecklist
    Dim sql, NombreOperador, _AccionSeg As String
    Dim fx_asistencia As fx_asistencia = New fx_asistencia

    Public Sub AgregaPunto(ByVal secuencia As Int16, ByVal descripcion As String)
        Try
            sql = "insert into ERP_AAIDS_TEMPLATES_MST values ( '" & secuencia & "','" & descripcion & "')"
            Executa_Query(sql, conexionERP)
        Catch ex As Exception
            Throw New Exception(ex.Message)
        End Try
    End Sub

    Public Sub EliminaPunto(ByVal secuencia As Int16)
        Try
            sql = "delete from ERP_AAIDS_TEMPLATES_MST  where   orden = '" & secuencia & "'  "

            Executa_Query(sql, conexionERP)
        Catch ex As Exception
            Throw New Exception(ex.Message)
        End Try
    End Sub


    Public Sub CargaPuntosT()
        Dim ds As DataSet
        Try
            sql = "SELECT Orden, Punto FROM ERP_AAIDS_TEMPLATES_MST"
            ds = Consulta_Datos(sql, conexionERP)
            gc_pt.DataSource = ds.Tables(0)
        Catch ex As Exception
            Throw New Exception(ex.Message)

        End Try
    End Sub

    Private Sub CargaOpciones(ByVal LuArea As DevExpress.XtraEditors.LookUpEdit)
        Dim ds As DataSet
        Try
            sql = "select Opcion from [dbo].[ERP_AAIDS_TEMPLATES_OPCIONES] order by opcion"
            ds = Consulta_Datos(sql, conexionERP)
            LuArea.Properties.DataSource = ds.Tables(0)
            LuArea.Properties.DisplayMember = "Opcion"
            LuArea.Properties.ValueMember = "Opcion"
        Catch ex As Exception
            Throw New Exception(ex.Message)

        End Try
    End Sub

    Public Function CargaHistorialPuntosTemplates(ByVal area As String, ByVal fecha As DateTime, ByVal Fecha2 As DateTime) As DataSet
        Dim sql As String
        Dim ds As New DataSet

        Try
            If area = "Todas" Then
                area = ""
            End If
            sql = "[SP_AAIDS_REPORTE_PUNTOS_TEMPLATES_POR_AREA] '" & area & "%','" & fecha & "','" & Fecha2 & "'"

            ds = Consulta_Datos(sql, conexionERP)
            Return ds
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

            sql = "[SP_AAIDS_CARGA_LAYOUT_TEMPLATES] '" & area & "','" & FECHA & "','" & TURNO & "','" & FechaSemana & "'"
            ds = Consulta_Datos(sql, conexionERP)
            Return ds
        Catch ex As Exception
            Throw New Exception(ex.Message)
        End Try
    End Function


    Public Sub CargaLayOutNew()
        Dim ds As New DataSet
        Dim loc_x, loc_y As Int64
        Dim panel As New DevExpress.XtraEditors.PanelControl
        Dim cntxMenu As New ContextMenuStrip
        Dim AunFaltan As Boolean
        '  Dim picture As New System.Windows.Forms.PictureBox
        Dim label As New DevExpress.XtraEditors.LabelControl
        Dim PnlR2 As New System.Windows.Forms.Panel
        Dim PnlR3 As New System.Windows.Forms.Panel
        Try
            AunFaltan = False
            pan_Formacion.Controls.Clear()


            Panel_contenedor.Controls.Add(GroupControl2)
            Panel_contenedor.Controls.Add(LabelControl1)
            Panel_contenedor.Controls.Add(LabelControl2)
            Panel_contenedor.Controls.Add(rg_turno)
            Panel_contenedor.Controls.Add(btn_consulta)
            Panel_contenedor.Controls.Add(de_FechaMst)
            Panel_contenedor.Controls.Add(TextEdit1)
            TextEdit1.Text = "Control de revisiones de tableros " & _var_monitor_line
            ds = CargaLayOutChecklist(_var_monitor_line, de_FechaMst.DateTime.ToShortDateString, rg_turno.SelectedIndex + 1, de_FechaMst.Text)
            If ds.Tables(0).Rows.Count > 0 Then
                For i = 0 To ds.Tables(0).Rows.Count - 1
                    panel = New DevExpress.XtraEditors.PanelControl
                    ' picture = New System.Windows.Forms.PictureBox
                    label = New DevExpress.XtraEditors.LabelControl
                    PnlR2 = New System.Windows.Forms.Panel
                    PnlR3 = New System.Windows.Forms.Panel

                    loc_x = Convert.ToInt64(ds.Tables(0).Rows(i)("coordenada").ToString.Split(",").GetValue(0))
                    loc_y = Convert.ToInt64(ds.Tables(0).Rows(i)("coordenada").ToString.Split(",").GetValue(1))
                    panel.Name = "panel_" & ds.Tables(0).Rows(i)("estacion").ToString.Trim
                    panel.Width = 50
                    panel.Height = 70
                    '  panel.ContextMenuStrip = ContextMenuStrip1
                    panel.LookAndFeel.UseDefaultLookAndFeel = False
                    panel.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Office2003
                    panel.Location = New Point(loc_x, loc_y)


                    Select Case ds.Tables(0).Rows(i)("Realizado")
                        Case -1
                            panel.BackColor = Color.Silver
                            AunFaltan = True
                        Case 0
                            If ds.Tables(0).Rows(i)("Rango") = "A" Then
                                panel.BackColor = Color.OrangeRed
                            Else
                                panel.BackColor = Color.Yellow
                            End If

                        Case 1
                            panel.BackColor = Color.Red

                        Case 2
                            panel.BackColor = Color.DodgerBlue
                        Case 3
                            panel.BackColor = Color.LimeGreen
                    End Select

                    label.Name = "label_" & ds.Tables(0).Rows(i)("estacion").ToString.Trim
                    label.Text = ds.Tables(0).Rows(i)("estacion").ToString.Trim
                    label.Font = New Font("Arial", 6, FontStyle.Bold)
                    If ds.Tables(0).Rows(i)("Realizado") = 2 Then
                        label.ForeColor = Color.White
                    End If
                    label.Location = New Point(0, 0)
                    panel.Controls.Add(label)

                    AddHandler panel.DoubleClick, AddressOf Panel_DoubleClick

                    PnlR2.Name = "PnlR2_" & ds.Tables(0).Rows(i)("estacion").ToString.Trim
                    PnlR2.Width = 20
                    PnlR2.Height = 20
                    PnlR2.BorderStyle = Windows.Forms.BorderStyle.FixedSingle
                    PnlR2.BackColor = Color.Aquamarine
                    PnlR2.Location = New Point(0, 50)

                    PnlR3.Name = "PnlR3_" & ds.Tables(0).Rows(i)("estacion").ToString.Trim
                    PnlR3.Width = 20
                    PnlR3.Height = 20
                    PnlR3.BorderStyle = Windows.Forms.BorderStyle.FixedSingle
                    PnlR3.BackColor = Color.Fuchsia
                    PnlR3.Location = New Point(30, 50)

                    If ds.Tables(0).Rows(i)("R2").ToString = "1" Then
                        panel.Controls.Add(PnlR2)

                    End If
                    If ds.Tables(0).Rows(i)("R3").ToString = "1" Then
                        panel.Controls.Add(PnlR3)
                    End If

                    pan_Formacion.Controls.Add(panel)
                Next i

                If AunFaltan Then
                    TextEdit1.BackColor = Color.Red
                    TextEdit1.Text = "Revisiones de tableros *Faltan registros"
                Else
                    TextEdit1.BackColor = Color.Gold
                    TextEdit1.Text = "Revisiones de tableros - Registro Completo"

                End If
            End If
        Catch ex As Exception
            Throw New Exception(ex.Message)
        End Try
    End Sub

    Public Sub Panel_DoubleClick(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs)


        Dim picture As DevExpress.XtraEditors.PanelControl = DirectCast(sender, DevExpress.XtraEditors.PanelControl)
        Dim estacion As String = picture.Name.Split("_").GetValue(1)
        ''Dim ds As DataSet
        Try

            Dim frmtab As New aaids_templates_registro
            frmtab.NoTab = estacion
            If de_FechaMst.DateTime.Year = Today.Year And de_FechaMst.DateTime.Month = Today.Month Then
                frmtab.Mesactual = True
            Else
                frmtab.Mesactual = False
            End If
            frmtab.FechaConsulta = de_FechaMst.DateTime
            frmtab.Turno = DeterminaTurno()
            frmtab.ShowDialog()
            btn_consulta_Click(Nothing, Nothing)




        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub



    Private Sub CargaMatrizPuntos(ByVal punto As String)
        Dim ds As DataSet
        Try
            sql = "select * from erp_aaids_templates_rangos where punto = '" & punto & "'"
            ds = Consulta_Datos(sql, conexionERP)
            gc_mtx.DataSource = ds.Tables(0)
            gv_mtx.BestFitColumns()
        Catch ex As Exception
            Throw New Exception(ex.Message)
        End Try
    End Sub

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





    Public Sub CargaPuntos(ByVal ds As DataSet, ByRef PnlContenedor As Panel)

        Dim LabelPunto, LabelCondicion As New Label

        Dim loc_x, loc_y, cont_check As Int32
        Dim _renglones As Int16 = 10
        PnlContenedor.Controls.Clear()
        Try

            loc_x = 30
            loc_y = 40
            cont_check = 1

            For i = 0 To ds.Tables(0).Rows.Count - 1
                LabelPunto = New Label
                LabelPunto.Text = ds.Tables(0).Rows(i)("Orden").ToString.Trim & " - " & ds.Tables(0).Rows(i)("Punto").ToString.Trim
                LabelPunto.Width = 300
                LabelPunto.Height = 39
                LabelPunto.Font = New Font("Arial", 17)
                LabelPunto.AccessibleName = ds.Tables(0).Rows(i)("Punto").ToString.Trim
                LabelPunto.Location = New Point(loc_x, loc_y)


                LabelCondicion = New Label
                LabelCondicion.Width = 500
                LabelCondicion.Height = 39
                LabelCondicion.Font = New Font("Arial", 17, FontStyle.Bold)
                LabelCondicion.Text = ds.Tables(0).Rows(i)("Condicion").ToString.Trim
                If LabelCondicion.Text = "OK" Then
                    LabelCondicion.BackColor = Color.LimeGreen
                Else
                    LabelCondicion.BackColor = Color.OrangeRed
                End If

                LabelCondicion.Location = New Point(loc_x + 400, loc_y)

                PnlContenedor.Controls.Add(LabelPunto)
                PnlContenedor.Controls.Add(LabelCondicion)
                loc_y += 40
                cont_check += 1
                If cont_check > _renglones Then
                    loc_x += 510
                    loc_y = 40
                    cont_check = 1
                End If
            Next i
        Catch ex As Exception
            MessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Public Function DeterminaTurnoChecklist() As String
        Dim turno_aux As String

        sql = "select case when getdate() between convert(char(15), getdate(), 101) + ' 06:30' and convert(char(15), getdate(), 101) + '16:40' then 1 else 2 end"
        turno_aux = Consulta_Dato(sql, conexionERP)

        DeterminaTurnoChecklist = turno_aux
    End Function

    Public Sub CargaLineas()
        Dim ds As DataSet
        Try
            Dim _LineasDisp = Configuration.ConfigurationManager.AppSettings("aaids_monitor_available_lines")
            sql = "select distinct line_gacs Linea,Name Nombre from ERP_CTRL_XREF_AAIDS where   line_gacs in ('" & _LineasDisp.Replace(";", "','") & "')"
            ds = Consulta_Datos(sql, conexionERP)

            lu_linea.Properties.DataSource = ds.Tables(0)
            lu_linea.Properties.DisplayMember = "Linea"
        Catch ex As Exception
            Throw New Exception(ex.Message)
        End Try

    End Sub



    Public Sub CargaTiposMylar()
        Dim ds As DataSet
        Try

            sql = "Select imagen TipoMylar from ERP_AAIDS_Templates_mst_Imagenes"
            ds = Consulta_Datos(sql, conexionERP)

            lu_emylar.Properties.DataSource = ds.Tables(0)
            lu_emylar.Properties.DisplayMember = "TipoMylar"
        Catch ex As Exception
            Throw New Exception(ex.Message)
        End Try

    End Sub



    '.'.'.'.'.'.'.'.'.'.'.'.'.'.'.'.'.'.'.'.'.'.'.'.'.'.'.'.'.'.'.'.'.'.'.'.'.'.'.'.'.'.'.'.'.'.'.'.'.'.'.'.'.'.'.'.'.'.'.'.'.'.'.'.'.'.'.'.'.'.'.'.'

    Private Sub aaids_templates_ckecklist_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Dim ds As DataSet
        Try
            de_FechaMst.Text = Today
            btn_consulta_Click(Nothing, Nothing)
            fx_asistencia.CargaAreas(lu_area)
            de_fecha.Text = Today
            de_fecha2.Text = Today
            CargaOpciones(lu_condicion)
            Me.WindowState = FormWindowState.Maximized
            Timer1.Enabled = True
            CargaLineas()
            CargaTiposMylar()
            
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try

    End Sub

    Private Sub btn_dGuardar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_dGuardar.Click
        Dim ds As DataSet
        Try
            If lu_area.Text <> "" Then
                ds = CargaHistorialPuntosTemplates(lu_area.Text.Trim, de_fecha.Text & " 07:00", de_fecha2.DateTime.AddDays(1).ToShortDateString & " 07:00")
                gc_rpt.DataSource = ds.Tables(0)
                gv_rpt.Columns("Rango").Visible = False

                gv_rpt.BeginSort()
                gv_rpt.Columns(0).GroupIndex = gv_rpt.SortInfo.GroupCount
                gv_rpt.EndSort()
                gv_rpt.ExpandAllGroups()
                gv_rpt.BestFitColumns()
            End If
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btn_agr_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_agr.Click
        Try
            If te_cDescr.Text.Trim <> "" Then
                Dim Sec As Int16
                Sec = gv_pt.RowCount + 1
                AgregaPunto(Sec, te_cDescr.Text)
                gct_htal.Enabled = False

                CargaPuntosT()
                te_cDescr.Text = ""
            Else
                DevExpress.XtraEditors.XtraMessageBox.Show("Capture el punto", "ERP", MessageBoxButtons.OK, MessageBoxIcon.Warning)

            End If

        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btn_qui_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_qui.Click
        Try
            If DevExpress.XtraEditors.XtraMessageBox.Show("Se eliminara el ultimo punto. Desea  Continuar?", "ERP", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
                Dim Sec As Int16
                Sec = gv_pt.RowCount
                EliminaPunto(Sec)
                CargaPuntosT()
                te_cDescr.Text = ""
            End If

        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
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

            Dim Sql = "select * from    ERP_AAIDS_TEMPLATES_PERMISOS where no_reloj =   '" & noreloj & "' and PERMISOS = 'Admin'"
            Return Existe_Dato(Sql, conexionERP)
        Catch ex As Exception
            Throw New Exception(ex.Message)
        End Try
    End Function


    Private Sub te_claveAdmin_KeyPress(ByVal sender As System.Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles te_claveAdmin.KeyPress
        If e.KeyChar = Chr(13) Then

            If ValidaClaveAdmin(te_claveAdmin.Text) Then
                XtraTabControl2.Enabled = True
                CargaPuntosT()
                fx_asistencia.CargaDptos(lu_aDpto)

            End If
            te_claveAdmin.Text = ""
        End If
    End Sub

    Private Sub btn_consulta_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_consulta.Click
        Try
            CargaLayOutNew()
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)

        End Try
    End Sub

    Private Sub gv_pt_DoubleClick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles gv_pt.DoubleClick
        Try
            lbl_punto.Text = gv_pt.GetRowCellValue(gv_pt.FocusedRowHandle, "Punto").ToString
            CargaMatrizPuntos(lbl_punto.Text)
            CargaListaHtales(lbl_punto.Text)
            gct_htal.Enabled = True
            lu_condicion.Focus()
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnAdd_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnAdd.Click
        Try
            If lbl_punto.Text <> "" Then
                If lu_condicion.Text.Trim <> "" Then
                    If te_rango.Text <> "" Then
                        sql = "delete from erp_aaids_templates_rangos where punto = '" & lbl_punto.Text.Trim & "' and opcion  = '" & lu_condicion.Text.Trim & "' "
                        Executa_Query(sql, conexionERP)
                        sql = "insert into  erp_aaids_templates_rangos values ('" & lbl_punto.Text.Trim & "','" & lu_condicion.Text.Trim & "','" & te_rango.Text.Trim & "')"
                        Executa_Query(sql, conexionERP)
                        lu_condicion.EditValue = ""
                        te_rango.Text = ""
                        CargaMatrizPuntos(lbl_punto.Text)
                    Else
                        DevExpress.XtraEditors.XtraMessageBox.Show("Capture el rango", "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    End If
                Else
                    DevExpress.XtraEditors.XtraMessageBox.Show("Seleccione la condicion", "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                End If
            Else
                DevExpress.XtraEditors.XtraMessageBox.Show("Seleccione un punto", "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            End If
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnDel_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnDel.Click
        Dim puntoSel, OpcionSel As String
        Try
            puntoSel = gv_mtx.GetRowCellValue(gv_mtx.FocusedRowHandle, "Punto")
            OpcionSel = gv_mtx.GetRowCellValue(gv_mtx.FocusedRowHandle, "Opcion")
            If DevExpress.XtraEditors.XtraMessageBox.Show("Desea eliminar el rango seleccionado?", "AAIDS", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = Windows.Forms.DialogResult.Yes Then
                sql = "delete from erp_aaids_templates_rangos where punto = '" & puntoSel & "' and opcion  = '" & OpcionSel & "' "
                Executa_Query(sql, conexionERP)

                CargaMatrizPuntos(lbl_punto.Text)
            End If


        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub


    Private Sub btn_export_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_export.Click
        Dim nombreArchivo As String
        Try
            nombreArchivo = My.Computer.FileSystem.SpecialDirectories.Desktop & "\rpt_PuntosTemplates.xls"
            gv_rpt.ExportToXls(nombreArchivo)
            If System.IO.File.Exists(nombreArchivo) Then
                System.Diagnostics.Process.Start(nombreArchivo)
            Else
                DevExpress.XtraEditors.XtraMessageBox.Show("Ocurrio un error al generar el archivo." & vbCrLf & nombreArchivo, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End If
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btn_cancel_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)


    End Sub



    Private Sub btn_save_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)

    End Sub

    Public Sub AgregaUsuarioTemplates(ByVal area As String, ByVal usuario As String, ByVal departamento As String, ByVal permisos As String)
        Dim sql As String


        Try
            sql = "delete from   ERP_AAIDS_TEMPLATES_PERMISOS where  no_reloj = '" & usuario & "'  and permisos = '" & permisos & "' "
            Executa_Query(sql, conexionERP)

            sql = "insert into   ERP_AAIDS_TEMPLATES_PERMISOS values ('" & usuario & "' ,'" & te_aNombre.Text & "' , '" & permisos & "' )  "
            Executa_Query(sql, conexionERP)

        Catch ex As Exception
            Throw New Exception(ex.Message)
        End Try
    End Sub


    Private Sub SimpleButton4_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles SimpleButton4.Click
        Try

            If lu_aDpto.Text.Trim <> "" Then
                If te_aNombre.Text.Trim <> "" Then
                    AgregaUsuarioTemplates("All", te_aNoEmpleado.Text, lu_aDpto.Text, RadioGroup1.EditValue)
                    DevExpress.XtraEditors.XtraMessageBox.Show("Usuario registrado", "ERP", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    te_aNoEmpleado.Text = ""
                    te_aNombre.Text = ""
                    lu_aDpto_EditValueChanged(Nothing, Nothing)
                End If
            End If

        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "ERP", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btn_uEliminar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_uEliminar.Click
        Dim USUARIO, PERMISO, AREA As String
        Try
            If DevExpress.XtraEditors.XtraMessageBox.Show("Desea Eliminar el usuario seleccionado?", "SAPC", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
                PERMISO = gv_usu.GetRowCellValue(gv_usu.FocusedRowHandle, "Permisos")
                USUARIO = gv_usu.GetRowCellValue(gv_usu.FocusedRowHandle, "Nombre")

                sql = "delete   from   ERP_AAIDS_TEMPLATES_PERMISOS where Permisos = '" & PERMISO & _
                         "' and No_reloj in (select cb_codigo from erp_aaids_colabora where prettyname = '" & USUARIO & "') "
                Executa_Query(sql, conexionERP)
                DevExpress.XtraEditors.XtraMessageBox.Show("Permiso de usuario eliminado", "SAPC", MessageBoxButtons.OK, MessageBoxIcon.Information)
                lu_aDpto_EditValueChanged(Nothing, Nothing)
            End If
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "SAPC", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub lu_aDpto_EditValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles lu_aDpto.EditValueChanged
        Try
            Dim DS As DataSet
            Dim sql = " SP_AAIDS_CONSULTA_PERMISOS_TEMPLATES '" & lu_area.Text.Trim & "'  "

            DS = Consulta_Datos(sql, conexionERP)
            gc_usu.DataSource = DS.Tables(0)
            gv_usu.BestFitColumns()
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)

        End Try
    End Sub

    Private Sub te_aNoEmpleado_KeyPress(ByVal sender As System.Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles te_aNoEmpleado.KeyPress
        Try
            sql = "SELECT PRETTYNAME FROM ERP_AAIDS_COLABORA WHERE CB_CODIGO ='" & te_aNoEmpleado.Text & "'"
            te_aNombre.Text = Consulta_Dato(sql, conexionERP)
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub describir_toolstrip_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles describir_toolstrip.Click
        Try
            If gv_rpt.GetRowCellValue(gv_rpt.FocusedRowHandle, "Problema") = "" Then
                lbl_daccion.Text = "Descripcion del problema"
                Carga_ComboDX(cbx_Ubicacion, "select Nombre from ERP_AAIDS_TEMPLATES_HTAL_MST where opcion ='" & gv_rpt.GetRowCellValue(gv_rpt.FocusedRowHandle, "Punto") & "'", conexionERP)
                pnl_descripciones.Visible = True
                lbl_dFecha.Text = gv_rpt.GetRowCellValue(gv_rpt.FocusedRowHandle, "Fecha")
                lbl_dTurno.Text = gv_rpt.GetRowCellValue(gv_rpt.FocusedRowHandle, "No")

                lbl_dLinea.Text = gv_rpt.GetRowCellValue(gv_rpt.FocusedRowHandle, "Linea")
                lbl_dEstacion.Text = gv_rpt.GetRowCellValue(gv_rpt.FocusedRowHandle, "Tablero")
                lbl_dPunto.Text = gv_rpt.GetRowCellValue(gv_rpt.FocusedRowHandle, "Punto") & "-" & gv_rpt.GetRowCellValue(gv_rpt.FocusedRowHandle, "Condicion")
                cbx_Ubicacion.Enabled = True

                te_dContram.Enabled = False
                dt_dfecha.Enabled = False
                te_dDetalle.Enabled = True

                _AccionSeg = "DESCRIBE"
            End If

        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub contramedidas_toolstrip_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles contramedidas_toolstrip.Click
        Try
            If gv_rpt.GetRowCellValue(gv_rpt.FocusedRowHandle, "Problema") <> "" And gv_rpt.GetRowCellValue(gv_rpt.FocusedRowHandle, "Contramedida") = "" Then
                lbl_daccion.Text = "Registrar contramedida"
                pnl_descripciones.Visible = True
                lbl_dFecha.Text = gv_rpt.GetRowCellValue(gv_rpt.FocusedRowHandle, "Fecha")
                cbx_Ubicacion.Text = gv_rpt.GetRowCellValue(gv_rpt.FocusedRowHandle, "Hta")
                lbl_dLinea.Text = gv_rpt.GetRowCellValue(gv_rpt.FocusedRowHandle, "Linea")
                lbl_dEstacion.Text = gv_rpt.GetRowCellValue(gv_rpt.FocusedRowHandle, "Tablero")
                lbl_dPunto.Text = gv_rpt.GetRowCellValue(gv_rpt.FocusedRowHandle, "Punto") & "-" & gv_rpt.GetRowCellValue(gv_rpt.FocusedRowHandle, "Condicion")
                te_dDetalle.Text = gv_rpt.GetRowCellValue(gv_rpt.FocusedRowHandle, "Problema")
                cbx_Ubicacion.Enabled = False
                te_dAntes.Text = gv_rpt.GetRowCellValue(gv_rpt.FocusedRowHandle, "ArnesAntes")
                lbl_dTurno.Text = gv_rpt.GetRowCellValue(gv_rpt.FocusedRowHandle, "No")
                te_dDespues.Text = gv_rpt.GetRowCellValue(gv_rpt.FocusedRowHandle, "ArnesDespues")

                te_dContram.Enabled = True
                te_dDetalle.Enabled = False
                dt_dfecha.Enabled = True

                _AccionSeg = "CONTRAMEDIDA"
            End If
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub Corregido_toolstrip_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Corregido_toolstrip.Click
        Try
            If gv_rpt.GetRowCellValue(gv_rpt.FocusedRowHandle, "Problema").ToString <> "" And gv_rpt.GetRowCellValue(gv_rpt.FocusedRowHandle, "Contramedida").ToString <> "" And gv_rpt.GetRowCellValue(gv_rpt.FocusedRowHandle, "Fecha_Corrige").ToString = "" Then
                lbl_daccion.Text = "Contramedida aplicada"
                pnl_descripciones.Visible = True
                lbl_dFecha.Text = gv_rpt.GetRowCellValue(gv_rpt.FocusedRowHandle, "Fecha")
                lbl_dTurno.Text = gv_rpt.GetRowCellValue(gv_rpt.FocusedRowHandle, "No")
                cbx_Ubicacion.Text = gv_rpt.GetRowCellValue(gv_rpt.FocusedRowHandle, "Hta")
                te_dAntes.Text = gv_rpt.GetRowCellValue(gv_rpt.FocusedRowHandle, "ArnesAntes")
                te_dDespues.Text = gv_rpt.GetRowCellValue(gv_rpt.FocusedRowHandle, "ArnesDespues")

                lbl_dLinea.Text = gv_rpt.GetRowCellValue(gv_rpt.FocusedRowHandle, "Linea")
                lbl_dEstacion.Text = gv_rpt.GetRowCellValue(gv_rpt.FocusedRowHandle, "Tablero")
                lbl_dPunto.Text = gv_rpt.GetRowCellValue(gv_rpt.FocusedRowHandle, "Punto") & "-" & gv_rpt.GetRowCellValue(gv_rpt.FocusedRowHandle, "Condicion")
                te_dDetalle.Text = gv_rpt.GetRowCellValue(gv_rpt.FocusedRowHandle, "Problema")
                te_dContram.Text = gv_rpt.GetRowCellValue(gv_rpt.FocusedRowHandle, "Contramedida")
                dt_dfecha.Text = gv_rpt.GetRowCellValue(gv_rpt.FocusedRowHandle, "Fecha_Contram")
                cbx_Ubicacion.Enabled = False

                te_dContram.Enabled = False
                te_dDetalle.Enabled = False
                dt_dfecha.Enabled = False

                _AccionSeg = "APLICADA"
            End If
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub auditor_toolstrip_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles auditor_toolstrip.Click
        Try
            If gv_rpt.GetRowCellValue(gv_rpt.FocusedRowHandle, "Fecha_Corrige").ToString <> "" And gv_rpt.GetRowCellValue(gv_rpt.FocusedRowHandle, "Fecha_Auditor").ToString = "" Then
                lbl_daccion.Text = "Liberacion por Auditor"
                pnl_descripciones.Visible = True
                cbx_Ubicacion.Text = gv_rpt.GetRowCellValue(gv_rpt.FocusedRowHandle, "Hta")
                lbl_dLinea.Text = gv_rpt.GetRowCellValue(gv_rpt.FocusedRowHandle, "Linea")
                lbl_dFecha.Text = gv_rpt.GetRowCellValue(gv_rpt.FocusedRowHandle, "Fecha")
                lbl_dTurno.Text = gv_rpt.GetRowCellValue(gv_rpt.FocusedRowHandle, "No")
                cbx_Ubicacion.Enabled = False
                te_dAntes.Text = gv_rpt.GetRowCellValue(gv_rpt.FocusedRowHandle, "ArnesAntes")
                te_dDespues.Text = gv_rpt.GetRowCellValue(gv_rpt.FocusedRowHandle, "ArnesDespues")

                lbl_dEstacion.Text = gv_rpt.GetRowCellValue(gv_rpt.FocusedRowHandle, "Tablero")
                lbl_dPunto.Text = gv_rpt.GetRowCellValue(gv_rpt.FocusedRowHandle, "Punto") & "-" & gv_rpt.GetRowCellValue(gv_rpt.FocusedRowHandle, "Condicion")
                te_dDetalle.Text = gv_rpt.GetRowCellValue(gv_rpt.FocusedRowHandle, "Problema")
                te_dContram.Text = gv_rpt.GetRowCellValue(gv_rpt.FocusedRowHandle, "Contramedida")
                dt_dfecha.Text = gv_rpt.GetRowCellValue(gv_rpt.FocusedRowHandle, "Fecha_Contram").ToString
                lbl_dCorrec.Text = gv_rpt.GetRowCellValue(gv_rpt.FocusedRowHandle, "Fecha_Corrige").ToString

                te_dContram.Enabled = False
                te_dDetalle.Enabled = False
                dt_dfecha.Enabled = False

                _AccionSeg = "AUDITOR"
            End If
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub Ingenieria_toolstrip_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Ingenieria_toolstrip.Click
        Try
            If gv_rpt.GetRowCellValue(gv_rpt.FocusedRowHandle, "Fecha_Auditor").ToString <> "" And gv_rpt.GetRowCellValue(gv_rpt.FocusedRowHandle, "Fecha_Ingenieria").ToString = "" Then
                lbl_daccion.Text = "Liberacion por SV Ingenieria"
                pnl_descripciones.Visible = True
                cbx_Ubicacion.Text = gv_rpt.GetRowCellValue(gv_rpt.FocusedRowHandle, "Hta")
                lbl_dFecha.Text = gv_rpt.GetRowCellValue(gv_rpt.FocusedRowHandle, "Fecha")
                lbl_dTurno.Text = gv_rpt.GetRowCellValue(gv_rpt.FocusedRowHandle, "No")
                cbx_Ubicacion.Enabled = False
                te_dAntes.Text = gv_rpt.GetRowCellValue(gv_rpt.FocusedRowHandle, "ArnesAntes")
                te_dDespues.Text = gv_rpt.GetRowCellValue(gv_rpt.FocusedRowHandle, "ArnesDespues")

                lbl_dLinea.Text = gv_rpt.GetRowCellValue(gv_rpt.FocusedRowHandle, "Linea")
                lbl_dEstacion.Text = gv_rpt.GetRowCellValue(gv_rpt.FocusedRowHandle, "Tablero")
                lbl_dPunto.Text = gv_rpt.GetRowCellValue(gv_rpt.FocusedRowHandle, "Punto") & "-" & gv_rpt.GetRowCellValue(gv_rpt.FocusedRowHandle, "Condicion")
                te_dDetalle.Text = gv_rpt.GetRowCellValue(gv_rpt.FocusedRowHandle, "Problema")
                te_dContram.Text = gv_rpt.GetRowCellValue(gv_rpt.FocusedRowHandle, "Contramedida")
                dt_dfecha.Text = gv_rpt.GetRowCellValue(gv_rpt.FocusedRowHandle, "Fecha_Contram").ToString
                lbl_dCorrec.Text = gv_rpt.GetRowCellValue(gv_rpt.FocusedRowHandle, "Fecha_Corrige").ToString
                lbl_dAudit.Text = gv_rpt.GetRowCellValue(gv_rpt.FocusedRowHandle, "Fecha_Auditor").ToString

                te_dContram.Enabled = False
                te_dDetalle.Enabled = False
                dt_dfecha.Enabled = False

                _AccionSeg = "INGENIERIA"
            End If
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub aseguranza_toolstrip_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles aseguranza_toolstrip.Click
        Try
            If gv_rpt.GetRowCellValue(gv_rpt.FocusedRowHandle, "Fecha_Ingenieria").ToString <> "" And gv_rpt.GetRowCellValue(gv_rpt.FocusedRowHandle, "Fecha_Aseguranza").ToString = "" Then
                lbl_daccion.Text = "Liberacion por SV Aseguranza"
                pnl_descripciones.Visible = True
                lbl_dFecha.Text = gv_rpt.GetRowCellValue(gv_rpt.FocusedRowHandle, "Fecha")
                cbx_Ubicacion.Text = gv_rpt.GetRowCellValue(gv_rpt.FocusedRowHandle, "Hta")
                lbl_dTurno.Text = gv_rpt.GetRowCellValue(gv_rpt.FocusedRowHandle, "No")
                cbx_Ubicacion.Enabled = False
                te_dAntes.Text = gv_rpt.GetRowCellValue(gv_rpt.FocusedRowHandle, "ArnesAntes")
                te_dDespues.Text = gv_rpt.GetRowCellValue(gv_rpt.FocusedRowHandle, "ArnesDespues")

                lbl_dLinea.Text = gv_rpt.GetRowCellValue(gv_rpt.FocusedRowHandle, "Linea")
                lbl_dEstacion.Text = gv_rpt.GetRowCellValue(gv_rpt.FocusedRowHandle, "Tablero")
                lbl_dPunto.Text = gv_rpt.GetRowCellValue(gv_rpt.FocusedRowHandle, "Punto") & "-" & gv_rpt.GetRowCellValue(gv_rpt.FocusedRowHandle, "Condicion")
                te_dDetalle.Text = gv_rpt.GetRowCellValue(gv_rpt.FocusedRowHandle, "Problema")
                te_dContram.Text = gv_rpt.GetRowCellValue(gv_rpt.FocusedRowHandle, "Contramedida")
                dt_dfecha.Text = gv_rpt.GetRowCellValue(gv_rpt.FocusedRowHandle, "Fecha_Contram")
                lbl_dCorrec.Text = gv_rpt.GetRowCellValue(gv_rpt.FocusedRowHandle, "Fecha_Corrige").ToString
                lbl_dAudit.Text = gv_rpt.GetRowCellValue(gv_rpt.FocusedRowHandle, "Fecha_Auditor").ToString
                lbl_dIng.Text = gv_rpt.GetRowCellValue(gv_rpt.FocusedRowHandle, "Fecha_Ingenieria").ToString

                te_dContram.Enabled = False
                te_dDetalle.Enabled = False
                dt_dfecha.Enabled = False

                _AccionSeg = "ASEGURANZA"
            End If
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub EliminarContramedidasToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles EliminarContramedidasToolStripMenuItem.Click
        Try
            If gv_rpt.GetRowCellValue(gv_rpt.FocusedRowHandle, "Fecha_Aseguranza").ToString = "" And gv_rpt.GetRowCellValue(gv_rpt.FocusedRowHandle, "Contramedida").ToString <> "" Then
                lbl_daccion.Text = "Eliminar Contramedida"
                pnl_descripciones.Visible = True
                lbl_dFecha.Text = gv_rpt.GetRowCellValue(gv_rpt.FocusedRowHandle, "Fecha")
                cbx_Ubicacion.Text = gv_rpt.GetRowCellValue(gv_rpt.FocusedRowHandle, "Hta")
                lbl_dTurno.Text = gv_rpt.GetRowCellValue(gv_rpt.FocusedRowHandle, "No")
                cbx_Ubicacion.Enabled = False
                te_dAntes.Text = gv_rpt.GetRowCellValue(gv_rpt.FocusedRowHandle, "ArnesAntes")
                te_dDespues.Text = gv_rpt.GetRowCellValue(gv_rpt.FocusedRowHandle, "ArnesDespues")


                lbl_dLinea.Text = gv_rpt.GetRowCellValue(gv_rpt.FocusedRowHandle, "Linea")
                lbl_dEstacion.Text = gv_rpt.GetRowCellValue(gv_rpt.FocusedRowHandle, "Tablero")
                lbl_dPunto.Text = gv_rpt.GetRowCellValue(gv_rpt.FocusedRowHandle, "Punto") & "-" & gv_rpt.GetRowCellValue(gv_rpt.FocusedRowHandle, "Condicion")
                te_dDetalle.Text = gv_rpt.GetRowCellValue(gv_rpt.FocusedRowHandle, "Problema")
                te_dContram.Text = gv_rpt.GetRowCellValue(gv_rpt.FocusedRowHandle, "Contramedida")
                dt_dfecha.Text = gv_rpt.GetRowCellValue(gv_rpt.FocusedRowHandle, "Fecha_Contram")

                te_dContram.Enabled = False
                te_dDetalle.Enabled = False
                dt_dfecha.Enabled = False

                _AccionSeg = "ELIMINA"
            End If
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btn_dCancel_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_dCancel.Click
        pnl_descripciones.Visible = False
        te_dDetalle.Text = ""
        te_dContram.Text = ""
        lbl_dCorrec.Text = ""
        lbl_dAseg.Text = ""
        lbl_dAudit.Text = ""
        lbl_dIng.Text = ""
        lbl_dPunto.Text = ""
        lbl_dEstacion.Text = ""
        cbx_Ubicacion.Text = ""
        te_dAntes.Text = ""
        te_dDespues.Text = ""
        lbl_dLinea.Text = ""
        te_guarda.Text = ""
        lbl_daccion.Text = ""
    End Sub



    Private Sub te_guarda_KeyPress(ByVal sender As System.Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles te_guarda.KeyPress
        If e.KeyChar = Chr(13) Then
            Try
                te_guarda.Text = te_guarda.Text.ToUpper.Replace("A", "")
                If IsNumeric(te_guarda.Text) Then
                    te_guarda.Text = Convert.ToInt64(te_guarda.Text)
                Else
                    DevExpress.XtraEditors.XtraMessageBox.Show("Clave incorrecta", "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    Exit Sub
                End If
                If te_guarda.Text.Trim <> "" Then
                    Select Case _AccionSeg

                        Case "DESCRIBE"
                            sql = "select * from ERP_AAIDS_TEMPLATES_PERMISOS where Permisos = 'Descripcion' and No_reloj = '" & te_guarda.Text & "'"
                            If Existe_Dato(sql, conexionERP) Then
                                If te_dDetalle.Text <> "" Then
                                    If cbx_Ubicacion.Text <> "" Then
                                        sql = "UPDATE ERP_AAIDS_TEMPLATES_DTL SET DESCRIPCION ='" & te_dDetalle.Text & "',herramienta = '" & cbx_Ubicacion.Text & "' WHERE LINEA = '" & lbl_dLinea.Text & _
                                        "' and convert(varchar(10), fecha,101) = convert(varchar(10), '" & lbl_dFecha.Text & "',101) and secuencia = '" & _
                                        lbl_dTurno.Text & "' AND TABLERO = '" & lbl_dEstacion.Text.Trim & "' AND PUNTO = '" & lbl_dPunto.Text.Split("-")(0) & _
                                        "' AND DESCRIPCION = '' "
                                        Executa_Query(sql, conexionERP)
                                    Else
                                        DevExpress.XtraEditors.XtraMessageBox.Show("Seleccione el herramental dañado", "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                                        Exit Sub
                                    End If
                                Else
                                    DevExpress.XtraEditors.XtraMessageBox.Show("Capture el detalle del problema", "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                                    Exit Sub
                                End If
                            Else
                                DevExpress.XtraEditors.XtraMessageBox.Show("Usuario no tiene permisos para realizar esta accion", "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                                Exit Sub
                            End If
                        Case "ARNESES"
                            sql = "select * from ERP_AAIDS_TEMPLATES_PERMISOS where   No_reloj = '" & te_guarda.Text & "'"
                            If Existe_Dato(sql, conexionERP) Then
                                If te_dAntes.Text <> "" Then
                                    If te_dAntes.Text.Trim.Length = 13 Then
                                        If te_dDespues.Text.Trim <> "" Then
                                            If te_dDespues.Text.Trim.Length = 13 Then
                                                sql = "UPDATE ERP_AAIDS_TEMPLATES_DTL SET ArnesAntes='" & te_dAntes.Text & "', Arnesdespues  ='" & te_dDespues.Text & _
                                        "'  WHERE LINEA = '" & lbl_dLinea.Text & _
                                            "'  and convert(varchar(10), fecha,101) = convert(varchar(10), '" & lbl_dFecha.Text & "',101)  and secuencia = '" & _
                                            lbl_dTurno.Text & "'  AND TABLERO = '" & lbl_dEstacion.Text.Trim & "' AND PUNTO = '" & _
                                            lbl_dPunto.Text.Split("-")(0) & "' AND DESCRIPCION = '" & te_dDetalle.Text & "' "
                                                Executa_Query(sql, conexionERP)
                                            Else
                                                DevExpress.XtraEditors.XtraMessageBox.Show("Serial arnes despues incorrecto", "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Warning)

                                                Exit Sub
                                            End If

                                        Else
                                            sql = "UPDATE ERP_AAIDS_TEMPLATES_DTL SET ArnesAntes='" & te_dAntes.Text & "'     WHERE LINEA = '" & lbl_dLinea.Text & _
                                                "'  and convert(varchar(10), fecha,101) = convert(varchar(10), '" & lbl_dFecha.Text & "',101)  and secuencia = '" & _
                                                lbl_dTurno.Text & "'  AND TABLERO = '" & lbl_dEstacion.Text.Trim & "' AND PUNTO = '" & _
                                                lbl_dPunto.Text.Split("-")(0) & "' AND DESCRIPCION = '" & te_dDetalle.Text & "' "
                                            Executa_Query(sql, conexionERP)
                                        End If
                                    Else
                                        DevExpress.XtraEditors.XtraMessageBox.Show("Serial arnes antes incorrecto", "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                                        Exit Sub
                                    End If
                                End If
                            Else
                                DevExpress.XtraEditors.XtraMessageBox.Show("Usuario no tiene permisos para realizar esta accion", "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                                Exit Sub
                            End If
                        Case "CONTRAMEDIDA"
                            sql = "select * from ERP_AAIDS_TEMPLATES_PERMISOS where Permisos = 'Contramedidas' and No_reloj = '" & te_guarda.Text & "'"
                            If Existe_Dato(sql, conexionERP) Then
                                If te_dContram.Text <> "" Then
                                    sql = "UPDATE ERP_AAIDS_TEMPLATES_DTL SET tecnico_resp='" & te_guarda.Text & "', CONTRAMEDIDA ='" & te_dContram.Text & _
                                    "', CONTRA_FECHA ='" & dt_dfecha.Text & "' ,ArnesAntes='" & te_dAntes.Text & "', Arnesdespues  ='" & te_dDespues.Text & _
                                        "' WHERE LINEA = '" & lbl_dLinea.Text & _
                                        "'  and convert(varchar(10), fecha,101) = convert(varchar(10), '" & lbl_dFecha.Text & "',101)  and secuencia = '" & _
                                        lbl_dTurno.Text & "'  AND TABLERO = '" & lbl_dEstacion.Text.Trim & "' AND PUNTO = '" & _
                                        lbl_dPunto.Text.Split("-")(0) & "' AND DESCRIPCION = '" & te_dDetalle.Text & "' "
                                    Executa_Query(sql, conexionERP)
                                End If
                            Else
                                DevExpress.XtraEditors.XtraMessageBox.Show("Usuario no tiene permisos para realizar esta accion", "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                                Exit Sub
                            End If
                        Case "APLICADA"
                            sql = "select * from ERP_AAIDS_TEMPLATES_PERMISOS where Permisos = 'Contramedidas' and No_reloj = '" & te_guarda.Text & "'"
                            If Existe_Dato(sql, conexionERP) Then
                                If te_dContram.Text <> "" Then
                                    sql = "UPDATE ERP_AAIDS_TEMPLATES_DTL SET CONTRA_corrige =getdate(),ArnesAntes='" & te_dAntes.Text & "', Arnesdespues  ='" & te_dDespues.Text & _
                                        "'  WHERE LINEA = '" & lbl_dLinea.Text & _
                                        "'  and convert(varchar(10), fecha,101) = convert(varchar(10), '" & lbl_dFecha.Text & "',101)  and secuencia = '" & _
                                        lbl_dTurno.Text & "' and contra_corrige IS NULL AND TABLERO = '" & lbl_dEstacion.Text.Trim & "' AND PUNTO = '" & _
                                        lbl_dPunto.Text.Split("-")(0) & "' AND DESCRIPCION = '" & te_dDetalle.Text & "' "
                                    Executa_Query(sql, conexionERP)
                                End If
                            Else
                                DevExpress.XtraEditors.XtraMessageBox.Show("Usuario no tiene permisos para realizar esta accion", "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                                Exit Sub
                            End If
                        Case "AUDITOR"
                            sql = "select * from ERP_AAIDS_TEMPLATES_PERMISOS where Permisos = 'Aseguranza' and No_reloj = '" & te_guarda.Text & "'"
                            If Existe_Dato(sql, conexionERP) Then
                                sql = "UPDATE ERP_AAIDS_TEMPLATES_DTL SET libera_aseg = '" & te_guarda.Text & "', aseg_fecha =getdate() WHERE LINEA = '" & _
                                lbl_dLinea.Text & "'  and convert(varchar(10), fecha,101) = convert(varchar(10), '" & lbl_dFecha.Text & _
                                "',101)  and secuencia = '" & lbl_dTurno.Text & "'   AND TABLERO = '" & lbl_dEstacion.Text.Trim & "' AND PUNTO = '" & _
                                lbl_dPunto.Text.Split("-")(0) & "' AND DESCRIPCION = '" & te_dDetalle.Text & "' "
                                Executa_Query(sql, conexionERP)
                            Else
                                DevExpress.XtraEditors.XtraMessageBox.Show("Usuario no tiene permisos para realizar esta accion", "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                                Exit Sub
                            End If
                        Case "INGENIERIA"
                            sql = "select * from ERP_AAIDS_TEMPLATES_PERMISOS where Permisos = 'SV_Ingenieria'  and No_reloj = '" & te_guarda.Text & "'"
                            If Existe_Dato(sql, conexionERP) Then
                                sql = "UPDATE ERP_AAIDS_TEMPLATES_DTL SET libera_ing = '" & te_guarda.Text & "', ing_fecha =getdate() WHERE LINEA = '" & _
                                lbl_dLinea.Text & "'  and convert(varchar(10), fecha,101) = convert(varchar(10), '" & lbl_dFecha.Text & _
                                "',101)  and secuencia = '" & lbl_dTurno.Text & "'  AND TABLERO = '" & lbl_dEstacion.Text.Trim & "' AND PUNTO = '" & _
                                lbl_dPunto.Text.Split("-")(0) & "' AND DESCRIPCION = '" & te_dDetalle.Text & "' "
                                Executa_Query(sql, conexionERP)
                            Else
                                DevExpress.XtraEditors.XtraMessageBox.Show("Usuario no tiene permisos para realizar esta accion", "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                                Exit Sub
                            End If
                        Case "ASEGURANZA"
                            sql = "select * from ERP_AAIDS_TEMPLATES_PERMISOS where Permisos = 'SV_Aseguranza' and No_reloj = '" & te_guarda.Text & "'"
                            If Existe_Dato(sql, conexionERP) Then
                                sql = "UPDATE ERP_AAIDS_TEMPLATES_DTL SET libera_qa = '" & te_guarda.Text & "', qa_fecha =getdate() WHERE LINEA = '" & _
                                lbl_dLinea.Text & "'  and convert(varchar(10), fecha,101) = convert(varchar(10), '" & lbl_dFecha.Text & _
                                "',101)  and secuencia = '" & lbl_dTurno.Text & "'  AND TABLERO = '" & lbl_dEstacion.Text.Trim & "' AND PUNTO = '" & _
                                lbl_dPunto.Text.Split("-")(0) & "' AND DESCRIPCION = '" & te_dDetalle.Text & "' "
                                Executa_Query(sql, conexionERP)
                            Else
                                DevExpress.XtraEditors.XtraMessageBox.Show("Usuario no tiene permisos para realizar esta accion", "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                                Exit Sub
                            End If
                        Case "ELIMINA"
                            sql = "select * from ERP_AAIDS_TEMPLATES_PERMISOS where Permisos = 'Elimina' and No_reloj = '" & te_guarda.Text & "'"
                            If Existe_Dato(sql, conexionERP) Then
                                sql = "UPDATE ERP_AAIDS_TEMPLATES_DTL SET libera_aseg = 0, aseg_fecha =NULL,libera_qa=0, QA_FECHA =NULL, CONTRAMEDIdA = '',CONTRA_FECHA =NULL,CONTRA_CORRIGE = NULL,LIBERA_ING =0,ING_FECHA = NULL " & _
                                " WHERE LINEA = '" & lbl_dLinea.Text & _
                                "'  and convert(varchar(10), fecha,101) = convert(varchar(10), '" & lbl_dFecha.Text & "',101)  and secuencia = '" & lbl_dTurno.Text & _
                                "'  AND TABLERO = '" & lbl_dEstacion.Text.Trim & "' AND PUNTO = '" & lbl_dPunto.Text.Split("-")(0) & "' AND DESCRIPCION = '" & _
                                te_dDetalle.Text & "' "
                                Executa_Query(sql, conexionERP)
                            Else
                                DevExpress.XtraEditors.XtraMessageBox.Show("Usuario no tiene permisos para realizar esta accion", "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                                Exit Sub
                            End If
                    End Select
                    btn_dGuardar_Click(Nothing, Nothing)
                    btn_dCancel_Click(Nothing, Nothing)
                End If
            Catch ex As Exception
                DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End If
    End Sub

    Private Sub Timer1_Tick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Timer1.Tick
        'te_noreloj.Text = ""
        te_guarda.Text = ""
    End Sub

    Private Sub aaids_templates_ckecklist_FormClosed(ByVal sender As System.Object, ByVal e As System.Windows.Forms.FormClosedEventArgs) Handles MyBase.FormClosed
        Timer1.Enabled = False

    End Sub

    Private Sub CargaListaHtales(ByVal Punto As String)
        Dim ds As DataSet
        Try
            sql = ("select Nombre from ERP_AAIDS_TEMPLATES_HTAL_MST where opcion = '" & Punto & "'")
            ds = Consulta_Datos(sql, conexionERP)
            gc_htal.DataSource = ds.Tables(0)

        Catch ex As Exception
            Throw New Exception(ex.Message)
        End Try
    End Sub

    Private Sub btn_hadd_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_hadd.Click
        Try
            sql = "delete from ERP_AAIDS_TEMPLATES_HTAL_MST where opcion = '" & lbl_punto.Text & "' and nombre = '" & te_htal_nw.Text.ToUpper & "' "
            Executa_Query(sql, conexionERP)
            sql = "insert into  ERP_AAIDS_TEMPLATES_HTAL_MST values ('" & lbl_punto.Text & "','" & te_htal_nw.Text.ToUpper & "') "
            Executa_Query(sql, conexionERP)
            CargaListaHtales(lbl_punto.Text)
            te_htal_nw.Text = ""
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btn_hdel_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_hdel.Click
        Dim nombresel As String
        Try
            nombresel = gv_htal.GetRowCellValue(gv_htal.FocusedRowHandle, "Nombre")
            sql = "delete from ERP_AAIDS_TEMPLATES_HTAL_MST where opcion = '" & lbl_punto.Text & "' and nombre = '" & nombresel & "' "
            Executa_Query(sql, conexionERP)
            CargaListaHtales(lbl_punto.Text)

        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub RegistrarArnesesToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles RegistrarArnesesToolStripMenuItem.Click
        Try
            If gv_rpt.GetRowCellValue(gv_rpt.FocusedRowHandle, "Problema").ToString <> "" Then
                lbl_daccion.Text = "Registro de arneses"
                pnl_descripciones.Visible = True
                lbl_dFecha.Text = gv_rpt.GetRowCellValue(gv_rpt.FocusedRowHandle, "Fecha")
                lbl_dTurno.Text = gv_rpt.GetRowCellValue(gv_rpt.FocusedRowHandle, "No")
                cbx_Ubicacion.Text = gv_rpt.GetRowCellValue(gv_rpt.FocusedRowHandle, "Hta")
                cbx_Ubicacion.Enabled = False
                te_dAntes.Text = gv_rpt.GetRowCellValue(gv_rpt.FocusedRowHandle, "ArnesAntes").ToString
                te_dDespues.Text = gv_rpt.GetRowCellValue(gv_rpt.FocusedRowHandle, "ArnesDespues").ToString


                lbl_dLinea.Text = gv_rpt.GetRowCellValue(gv_rpt.FocusedRowHandle, "Linea").ToString
                lbl_dEstacion.Text = gv_rpt.GetRowCellValue(gv_rpt.FocusedRowHandle, "Tablero").ToString
                lbl_dPunto.Text = gv_rpt.GetRowCellValue(gv_rpt.FocusedRowHandle, "Punto") & "-" & gv_rpt.GetRowCellValue(gv_rpt.FocusedRowHandle, "Condicion")
                te_dDetalle.Text = gv_rpt.GetRowCellValue(gv_rpt.FocusedRowHandle, "Problema").ToString
                te_dContram.Text = gv_rpt.GetRowCellValue(gv_rpt.FocusedRowHandle, "Contramedida").ToString
                dt_dfecha.Text = gv_rpt.GetRowCellValue(gv_rpt.FocusedRowHandle, "Fecha_Contram").ToString

                te_dContram.Enabled = False
                te_dDetalle.Enabled = False
                dt_dfecha.Enabled = False

                _AccionSeg = "ARNESES"
            End If
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub lu_linea_EditValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles lu_linea.EditValueChanged
        Dim ds, ds2 As DataSet
        Try
            sql = "   select distinct station Estacion from ERP_AAIDS_Checklist_layout where line = '" & lu_linea.Text.Trim & "' "
            ds = Consulta_Datos(sql, conexionERP)
            lu_eestacion.Properties.DataSource = ds.Tables(0)
            lu_eestacion.Properties.DisplayMember = "Estacion"

            sql = "select Linea, Estacion, imagen TipoMylar from ERP_AAIDS_TEMPLATES_estaciones   where linea = '" & lu_linea.Text.Trim & "'"
            ds2 = Consulta_Datos(sql, conexionERP)
            gces.DataSource = ds2.Tables(0)

        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub SimpleButton2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles SimpleButton2.Click
        Dim rutaLinea, rutaImg As String
        Try
            If teArchivo.Text.Trim <> "" Then
                rutaLinea = Application.StartupPath & "\Images\" & lu_linea.Text.Trim
                rutaImg = rutaLinea & "\" & lu_emylar.Text.Trim & ".png"
                'valida si existe carpeta de la linea
                If Not My.Computer.FileSystem.DirectoryExists(rutaLinea) Then
                    IO.Directory.CreateDirectory(rutaLinea)
                End If
                'valida si existe la imagen del mylar
                If IO.File.Exists(rutaImg) Then
                    IO.File.Delete(rutaImg)
                End If
                'guarda nueva imagen en base de datos
                IO.File.Copy(teArchivo.Text, rutaImg)
            End If
            If lu_eestacion.Text = "" Then
                Exit Sub
            End If
            'registra estacion en base de datos
            sql = "delete from ERP_AAIDS_TEMPLATES_estaciones where linea = '" & lu_linea.Text.Trim & "' and estacion ='" & lu_eestacion.Text.Trim & "'"
            Executa_Query(sql, conexionERP)
            sql = "insert into  ERP_AAIDS_TEMPLATES_estaciones values(  '" & lu_eestacion.Text.Trim & "','" & lu_emylar.Text.Trim & "', '" & lu_linea.Text.Trim & "')"
            Executa_Query(sql, conexionERP)

            teArchivo.Text = ""
            pbx.Image = Nothing

            lu_linea_EditValueChanged(Nothing, Nothing)
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub teArchivo_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles teArchivo.Click
        Dim dialog As New OpenFileDialog
        Try
            dialog.Filter = "PNG files (*.PNG)|*.png"
            If dialog.ShowDialog() = System.Windows.Forms.DialogResult.OK Then
                teArchivo.Text = dialog.FileName
                pbx.BackgroundImage = Image.FromFile(dialog.FileName)

                pbx.BackgroundImageLayout = ImageLayout.Stretch
            End If
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub SimpleButton1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles SimpleButton1.Click
        Dim EstacionSel, LineaSel As String
        Try
            EstacionSel = gves.GetRowCellValue(gves.FocusedRowHandle, "Estacion").ToString.Trim
            LineaSel = gves.GetRowCellValue(gves.FocusedRowHandle, "Linea")
            If DevExpress.XtraEditors.XtraMessageBox.Show("Desea eliminar la estacion seleccionada? " & vbCrLf & EstacionSel, "AAIDS", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = Windows.Forms.DialogResult.Yes Then
                sql = "delete from ERP_AAIDS_TEMPLATES_estaciones where linea = '" & LineaSel & "' and estacion ='" & EstacionSel & "'"
                Executa_Query(sql, conexionERP)
                teArchivo.Text = ""
                pbx.Image = Nothing

                lu_linea_EditValueChanged(Nothing, Nothing)
            End If

        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub
End Class