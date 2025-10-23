Imports System.IO

Public Class aaids_monitor_checklist

    Dim fx_asistencia As fx_asistencia = New fx_asistencia
    Dim area As String

    Public Sub Picture_DoubleClick(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs)
        Dim picture As System.Windows.Forms.PictureBox = DirectCast(sender, System.Windows.Forms.PictureBox)
        Dim estacion As String = picture.Name.Split("_").GetValue(1)
        Dim forma As New aaids_monitor_puntos_checklist
        Dim no_reloj, nombre As String
        Try
            no_reloj = fx_asistencia.ObtieneEmpleado(estacion, area, rg_turno.SelectedIndex + 1)
            If no_reloj.Trim = "" Then
                nombre = 0
                no_reloj = 0
            Else
                nombre = no_reloj.Split(",").GetValue(1) & "," & no_reloj.Split(",").GetValue(2)
                no_reloj = no_reloj.Split(",").GetValue(0)
            End If

            If Not fx_asistencia.ValidaChecklistDuplicado(estacion, de_FechaMst.Text, "1", DeterminaTurno) Then
                Exit Sub
            End If

            forma.NoReloj = no_reloj
            forma.Tipo = 1
            forma._EstacionReg = estacion
            forma._FechaReg = de_FechaMst.Text
            forma._TUrnoReg = rg_turno.SelectedIndex + 1
            forma.ShowDialog()
            te_asistencia.Text = ""


            CargaLayOutNew()


        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Public Sub Panel_DoubleClick(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs)
        Dim picture As DevExpress.XtraEditors.PanelControl = DirectCast(sender, DevExpress.XtraEditors.PanelControl)
        Dim estacion As String = picture.Name.Split("_").GetValue(1)
        Dim forma As New aaids_monitor_puntos_checklist
        Dim no_reloj, nombre As String
        Try
            no_reloj = fx_asistencia.ObtieneEmpleado(estacion, area, rg_turno.SelectedIndex + 1)
            If no_reloj.Trim = "" Then
                nombre = 0
                no_reloj = 0
            Else
                nombre = no_reloj.Split(",").GetValue(1) & "," & no_reloj.Split(",").GetValue(2)
                no_reloj = no_reloj.Split(",").GetValue(0)
            End If

            If Not fx_asistencia.ValidaChecklistDuplicado(estacion, de_FechaMst.Text, "1", Determina_Turno_IM) Then
                Exit Sub
            End If

            forma.NoReloj = no_reloj
            forma.Tipo = 1
            _RevisionActual = 1
            forma._EstacionReg = estacion
            forma._FechaReg = de_FechaMst.Text
            forma._TUrnoReg = rg_turno.SelectedIndex + 1
            forma.ShowDialog()
            te_asistencia.Text = ""


            CargaLayOutNew()


        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub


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
            aunfaltan = false
            pan_Formacion.Controls.Clear()
            Panel_contenedor.Controls.Add(GroupControl1)

            Panel_contenedor.Controls.Add(GroupControl2)
            Panel_contenedor.Controls.Add(LabelControl1)
            Panel_contenedor.Controls.Add(LabelControl2)
            Panel_contenedor.Controls.Add(rg_turno)
            Panel_contenedor.Controls.Add(btn_consulta)
            Panel_contenedor.Controls.Add(de_FechaMst)
            Panel_contenedor.Controls.Add(txt_Encabezado)
            txt_Encabezado.Text = "Puntos de revision diaria " & area
            ds = fx_asistencia.CargaLayOutChecklist(_var_monitor_line, de_FechaMst.DateTime.ToShortDateString, rg_turno.SelectedIndex + 1, de_FechaMst.Text)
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

                    label.Name = "label_" & ds.Tables(0).Rows(i)("estacion").ToString.Trim
                    label.Text = ds.Tables(0).Rows(i)("estacion").ToString.Trim
                    label.Font = New Font("Arial", 6, FontStyle.Bold)
                    If ds.Tables(0).Rows(i)("Realizado") = 2 Then
                        label.ForeColor = Color.White
                    End If
                    label.Location = New Point(0, 0)
                    panel.Controls.Add(label)

                    Select Case ds.Tables(0).Rows(i)("Realizado")
                        Case -1
                            panel.BackColor = Color.Silver
                            AunFaltan = True
                        Case 0
                            If ds.Tables(0).Rows(i)("Rango") = 0 Then
                                panel.BackColor = Color.Yellow
                            Else
                                panel.BackColor = Color.Red
                            End If
                        Case -10
                            panel.BackColor = Color.Teal
                        Case 1
                            panel.BackColor = Color.Red

                        Case 2
                            panel.BackColor = Color.DodgerBlue
                        Case 3
                            panel.BackColor = Color.LimeGreen
                    End Select

                    'picture.Name = "picture_" & ds.Tables(0).Rows(i)("estacion").ToString.Trim
                    'picture.Width = 48
                    'picture.Height = 58
                    'picture.Location = New Point(1, 10)
                    'picture.SizeMode = PictureBoxSizeMode.Zoom
                    'picture.BackgroundImageLayout = ImageLayout.Stretch
                    'If IsDBNull(ds.Tables(0).Rows(i)("im_blob")) And IsDBNull(ds.Tables(0).Rows(i)("Foto_Remplazo")) Then
                    '    picture.Image = Nothing
                    'Else
                    '    Dim Bitmap As Bitmap
                    '    If IsDBNull(ds.Tables(0).Rows(i)("Reloj_remplazo")) Then
                    '        Dim img_byte() As Byte = ds.Tables(0).Rows(i)("im_blob")

                    '        Dim img_stm As New MemoryStream(img_byte)
                    '        Bitmap = Image.FromStream(img_stm)
                    '        Bitmap = New Bitmap(Bitmap, Bitmap.Width * 0.15, Bitmap.Height * 0.15)


                    '    Else
                    '        Dim img_byte() As Byte = ds.Tables(0).Rows(i)("Foto_Remplazo")
                    '        Dim img_stm As New MemoryStream(img_byte)
                    '        Bitmap = Image.FromStream(img_stm)
                    '        Bitmap = New Bitmap(Bitmap, Bitmap.Width * 0.15, Bitmap.Height * 0.15)


                    '    End If
                    '    picture.Image = Bitmap
                    'End If


                    AddHandler panel.DoubleClick, AddressOf Panel_DoubleClick
                    '  panel.Controls.Add(picture)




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

                If aunfaltan Then
                    txt_Encabezado.backcolor = color.red
                    txt_Encabezado.Text = "Puntos de revision diaria *Faltan registros Checklist"
                Else
                    txt_Encabezado.backcolor = color.gold
                    txt_Encabezado.Text = "Puntos de revision diaria - Registro Completo"

                End If
            End If
        Catch ex As Exception
            Throw New Exception(ex.Message)
        End Try
    End Sub


    Private Sub te_asistencia_KeyPress(ByVal sender As System.Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles te_asistencia.KeyPress
        Try
            If e.KeyChar = Chr(13) Then
                If te_asistencia.Text.StartsWith("0") And te_asistencia.Text.ToUpper.EndsWith("A") Then
                    de_FechaMst.Text = Now.ToShortDateString
                    If te_asistencia.Text.Substring(te_asistencia.Text.Length - 1, 1) = "A" Then
                        te_asistencia.Text = te_asistencia.Text.Substring(0, te_asistencia.Text.Length - 1)
                    End If
                    te_asistencia.Text = te_asistencia.Text.ToUpper.Replace("A", "")
                    If IsNumeric(te_asistencia.Text) = False Then
                        DevExpress.XtraEditors.XtraMessageBox.Show("Formato incorrecto de empleado", "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
                        te_asistencia.Text = ""
                        Exit Sub
                    End If
                    te_asistencia.Text = Convert.ToInt64(te_asistencia.Text)
                    Dim frm_Puntos As New aaids_monitor_puntos_checklist
                    frm_Puntos.NoReloj = te_asistencia.Text
                    frm_Puntos._FechaReg = de_FechaMst.Text
                    frm_Puntos._TUrnoReg = rg_turno.SelectedIndex + 1
                    frm_Puntos.Tipo = 0
                    _RevisionActual = 1
                    frm_Puntos.ShowDialog()
                    te_asistencia.Text = ""
                    CargaLayOutNew()

                Else
                    DevExpress.XtraEditors.XtraMessageBox.Show("Favor de escanear el gafete", "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    te_asistencia.Text = ""
                End If
            End If
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub SimpleButton1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)

    End Sub

    Private Sub aaids_monitor_checklist_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Try
            de_fecha.Text = Now.ToShortDateString
            de_fecha2.Text = Now.ToShortDateString
            de_stFecha2.Text = Now.ToShortDateString
            de_stFecha.Text = Now.ToShortDateString
            de_FechaMst.Text = Now.ToShortDateString
            DE_PTFECHA1.TEXT =Now.ToShortDateString
            de_ptFecha2.Text = Now.ToShortDateString
            fx_asistencia.CargaAreas(lu_area)
            fx_asistencia.CargaAreas(lu_RareaS)
            fx_asistencia.CargaAreas(lu_PTLINEA)
            fx_asistencia.Cargatipo_checklist(lu_cArea)
            fx_asistencia.CargaDptos(lu_aDpto)
            lu_area.EditValue = "Todas"
            lu_RareaS.EditValue = "Todas"
            lu_PTLINEA.EditValue = "Todas"
            DE_RFECHA.TEXT = TODAY
            If Now.Hour > 6 Then
                If Now.Hour < 17 Then
                    If Now.Hour = 16 Then
                        If Now.Minute > 30 Then
                            rg_turno.SelectedIndex = 1
                        Else
                            rg_turno.SelectedIndex = 0
                        End If
                    Else
                        rg_turno.SelectedIndex = 0
                    End If
                End If
            Else
                rg_turno.SelectedIndex = 1
            End If
            SimpleButton1_Click(Nothing, Nothing)
            CargaLayOutNew()
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)

        End Try

    End Sub

    Private Sub btn_dGuardar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_dGuardar.Click
        Dim ds As DataSet
        Try
            If lu_area.Text <> "" Then
                ds = fx_asistencia.CargaHistorialPuntosChecklist(lu_area.Text.Trim, de_fecha.Text & " 07:00", de_fecha2.DateTime.AddDays(1).ToShortDateString & " 07:00")
                gc_rpt.DataSource = ds.Tables(0)
                gv_rpt.Columns("Pto").Visible = False
                gv_rpt.Columns("Rango").Visible = False

                gv_rpt.BeginSort()
                gv_rpt.Columns(0).GroupIndex = gv_rpt.SortInfo.GroupCount
                gv_rpt.EndSort()
                gv_rpt.ExpandAllGroups()
                gv_rpt.BestFitColumns()
               ' SimpleButton2.Enabled = False
            End If
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub SimpleButton2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles SimpleButton2.Click
        Dim nombreArchivo As String
        Try
            nombreArchivo = My.Computer.FileSystem.SpecialDirectories.Desktop & "\rpt_PtosChecklistAAIDS.xls"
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

     
    Private Sub DescribirProblemaToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DescribirProblemaToolStripMenuItem.Click
         Dim datoyaexiste As String
        Try
            datoyaexiste = gv_rpt.GetRowCellValue(gv_rpt.FocusedRowHandle, "Problema")
            If Not datoyaexiste = "" Then
                Exit Sub
            End If
            Dim FormaNw As New frm_clave
            FormaNw._TipoReg = 0
            FormaNw._MQ = gv_rpt.GetRowCellValue(gv_rpt.FocusedRowHandle, "Estacion")
            FormaNw._Fecha = gv_rpt.GetRowCellValue(gv_rpt.FocusedRowHandle, "Fecha")
            FormaNw._Turno = gv_rpt.GetRowCellValue(gv_rpt.FocusedRowHandle, "Turno")
            FormaNw._Punto = gv_rpt.GetRowCellValue(gv_rpt.FocusedRowHandle, "Pto")
            FormaNw._Area = gv_rpt.GetRowCellValue(gv_rpt.FocusedRowHandle, "Area")
            FormaNw._Revision = gv_rpt.GetRowCellValue(gv_rpt.FocusedRowHandle, "Revision")
            FormaNw.ShowDialog()
            btn_dGuardar_Click(Nothing, Nothing)
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)

        End Try
    End Sub

    Private Sub CapturarContramedidasToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CapturarContramedidasToolStripMenuItem.Click
 Dim datoyaexiste As String
        Try
            datoyaexiste = gv_rpt.GetRowCellValue(gv_rpt.FocusedRowHandle, "Problema").ToString
            If datoyaexiste = "" Then
                Exit Sub
            End If
            datoyaexiste = gv_rpt.GetRowCellValue(gv_rpt.FocusedRowHandle, "Fecha_Contram").ToString
            If Not datoyaexiste = "" Then
                Exit Sub
            End If


            Dim FormaNw As New frm_clave
            FormaNw._TipoReg = 1
            FormaNw._MQ = gv_rpt.GetRowCellValue(gv_rpt.FocusedRowHandle, "Estacion")
            FormaNw._Fecha = gv_rpt.GetRowCellValue(gv_rpt.FocusedRowHandle, "Fecha")
            FormaNw._Turno = gv_rpt.GetRowCellValue(gv_rpt.FocusedRowHandle, "Turno")
            FormaNw._Punto = gv_rpt.GetRowCellValue(gv_rpt.FocusedRowHandle, "Pto")
            FormaNw._Area = gv_rpt.GetRowCellValue(gv_rpt.FocusedRowHandle, "Area")
            FormaNw._Revision = gv_rpt.GetRowCellValue(gv_rpt.FocusedRowHandle, "Revision")

            FormaNw.ShowDialog()
            btn_dGuardar_Click(Nothing, Nothing)
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)

        End Try
    End Sub

    Private Sub PuntoCorregidoToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles PuntoCorregidoToolStripMenuItem.Click
         Dim datoyaexiste As String
        Try
            datoyaexiste = gv_rpt.GetRowCellValue(gv_rpt.FocusedRowHandle, "Fecha_Contram").ToString
            If datoyaexiste = "" Then
                Exit Sub
            End If
            datoyaexiste = gv_rpt.GetRowCellValue(gv_rpt.FocusedRowHandle, "Fecha_Corrige").ToString
            If Not datoyaexiste = "" Then
                Exit Sub
            End If

            Dim FormaNw As New frm_clave
            FormaNw._TipoReg = 3
            FormaNw._MQ = gv_rpt.GetRowCellValue(gv_rpt.FocusedRowHandle, "Estacion")
            FormaNw._Fecha = gv_rpt.GetRowCellValue(gv_rpt.FocusedRowHandle, "Fecha")
            FormaNw._Turno = gv_rpt.GetRowCellValue(gv_rpt.FocusedRowHandle, "Turno")
            FormaNw._Punto = gv_rpt.GetRowCellValue(gv_rpt.FocusedRowHandle, "Pto")
            FormaNw._Area = gv_rpt.GetRowCellValue(gv_rpt.FocusedRowHandle, "Area")
            FormaNw._Revision = gv_rpt.GetRowCellValue(gv_rpt.FocusedRowHandle, "Revision")

            FormaNw.ShowDialog()
            btn_dGuardar_Click(Nothing, Nothing)
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)

        End Try
    End Sub

    Private Sub LiberarToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles LiberarToolStripMenuItem.Click
         Dim datoyaexiste As String
        Try
            datoyaexiste = gv_rpt.GetRowCellValue(gv_rpt.FocusedRowHandle, "Fecha_libera").ToString
            If Not datoyaexiste = "" Then
                Exit Sub
            End If

            datoyaexiste = gv_rpt.GetRowCellValue(gv_rpt.FocusedRowHandle, "Fecha_Corrige").ToString
            If datoyaexiste = "" Then
                DevExpress.XtraEditors.XtraMessageBox.Show("Sin fecha correccion, no podra liberar", "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Warning)

                Exit Sub
            End If

            Dim FormaNw As New frm_clave
            FormaNw._TipoReg = 2
            FormaNw._MQ = gv_rpt.GetRowCellValue(gv_rpt.FocusedRowHandle, "Estacion")
            FormaNw._Fecha = gv_rpt.GetRowCellValue(gv_rpt.FocusedRowHandle, "Fecha")
            FormaNw._Turno = gv_rpt.GetRowCellValue(gv_rpt.FocusedRowHandle, "Turno")
            FormaNw._Punto = gv_rpt.GetRowCellValue(gv_rpt.FocusedRowHandle, "Pto")
            FormaNw._Area = gv_rpt.GetRowCellValue(gv_rpt.FocusedRowHandle, "Area")
            FormaNw._Revision = gv_rpt.GetRowCellValue(gv_rpt.FocusedRowHandle, "Revision")

            FormaNw.ShowDialog()
            btn_dGuardar_Click(Nothing, Nothing)
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)

        End Try
    End Sub

    Private Sub EliminarToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles EliminarToolStripMenuItem.Click
        Try
            

            Dim FormaNw As New frm_clave
            FormaNw._TipoReg = 4
            FormaNw._MQ = gv_rpt.GetRowCellValue(gv_rpt.FocusedRowHandle, "Estacion")
            FormaNw._Fecha = gv_rpt.GetRowCellValue(gv_rpt.FocusedRowHandle, "Fecha")
            FormaNw._Turno = gv_rpt.GetRowCellValue(gv_rpt.FocusedRowHandle, "Turno")
            FormaNw._Punto = gv_rpt.GetRowCellValue(gv_rpt.FocusedRowHandle, "Pto")
            FormaNw._Area = gv_rpt.GetRowCellValue(gv_rpt.FocusedRowHandle, "Area")
            FormaNw._Revision = gv_rpt.GetRowCellValue(gv_rpt.FocusedRowHandle, "Revision")

            FormaNw.ShowDialog()
            btn_dGuardar_Click(Nothing, Nothing)
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)

        End Try
    End Sub

    Private Sub gv_rpt_RowStyle(ByVal sender As System.Object, ByVal e As DevExpress.XtraGrid.Views.Grid.RowStyleEventArgs) Handles gv_rpt.RowStyle
        ' Try
        '    If e.RowHandle < 0 Then
        '        Exit Sub
        '    End If
        '    If gv_rpt.GetRowCellValue(e.RowHandle, "Rango") = 1 Then
        '        e.Appearance.BackColor = Color.Red

        '    End If
        'Catch ex As Exception
        '    DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "ERP", MessageBoxButtons.OK, MessageBoxIcon.Error)
        'End Try
    End Sub

    Private Sub te_claveAdmin_KeyPress(ByVal sender As System.Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles te_claveAdmin.KeyPress
        If e.KeyChar = Chr(13) Then

            If fx_asistencia.ValidaClaveAdmin(te_claveAdmin.Text) Then
                XtraTabControl2.Enabled = True
                fx_asistencia.CargaAreas(lu_eArea)
            End If
            te_claveAdmin.Text = ""
        End If
    End Sub

    Private Sub SimpleButton4_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles SimpleButton4.Click
         Try
            
                    If lu_aDpto.Text.Trim <> "" Then
                        If te_aNombre.Text.Trim <> "" Then
                            fx_asistencia.AgregaUsuarioChecklist("All", te_aNoEmpleado.Text, lu_aDpto.Text, RadioGroup1.EditValue)
                            DevExpress.XtraEditors.XtraMessageBox.Show("Usuario registrado", "ERP", MessageBoxButtons.OK, MessageBoxIcon.Information)
                            te_aNoEmpleado.Text = ""
                            te_aNombre.Text = ""
                        lu_aDpto_EditValueChanged(nothing, nothing)
                        End If
                    End If
           
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "ERP", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btn_agr_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_agr.Click
        Try
            If lu_cArea.Text.Trim <> "" Then
                If te_cDescr.Text.Trim <> "" Then
                    Dim Sec As Int16
                    Sec = gv_a.RowCount + 1
                    fx_asistencia.AgregaPunto(Sec, lu_cArea.Text, te_cDescr.Text, rg_cTipo.SelectedIndex)
                    lu_cArea_EditValueChanged(Nothing, Nothing)
                    te_cDescr.Text = ""
                Else
                    DevExpress.XtraEditors.XtraMessageBox.Show("Capture el punto", "ERP", MessageBoxButtons.OK, MessageBoxIcon.Warning)

                End If
            Else
                DevExpress.XtraEditors.XtraMessageBox.Show("Seleccione el area", "ERP", MessageBoxButtons.OK, MessageBoxIcon.Warning)

            End If
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "ERP", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btn_qui_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_qui.Click
        Try
            If lu_cArea.Text.Trim <> "" Then
                If DevExpress.XtraEditors.XtraMessageBox.Show("Se eliminara el ultimo punto. Desea  Continuar?", "ERP", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
                    Dim Sec As Int16
                    Sec = gv_a.RowCount
                    fx_asistencia.EliminaPunto(Sec, lu_cArea.Text, te_cDescr.Text, rg_cTipo.SelectedIndex)
                    lu_cArea_EditValueChanged(Nothing, Nothing)
                    te_cDescr.Text = ""
                End If
            Else
                DevExpress.XtraEditors.XtraMessageBox.Show("Seleccione el area", "ERP", MessageBoxButtons.OK, MessageBoxIcon.Warning)

            End If
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "ERP", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub lu_cArea_EditValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles lu_cArea.EditValueChanged
         Try
            Dim ds As DataSet
            fx_asistencia.ConsultaPuntos(lu_cArea.Text.Trim, ds)
            gc_a.DataSource = ds.Tables(0)

        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "ERP", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub te_aNoEmpleado_KeyPress(ByVal sender As System.Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles te_aNoEmpleado.KeyPress
        If e.KeyChar = Chr(13) Then
            Try
                fx_asistencia.ConsultaNombreEstacion(te_aNoEmpleado.Text, te_aNombre.Text, "")
            Catch ex As Exception
                DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "ERP", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End If

    End Sub

    Private Sub XtraTabControl1_SelectedPageChanged(ByVal sender As System.Object, ByVal e As DevExpress.XtraTab.TabPageChangedEventArgs) Handles XtraTabControl1.SelectedPageChanged
        XtraTabControl2.Enabled = False
    End Sub

    Private Sub SimpleButton3_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles SimpleButton3.Click
        Dim formal As New aaids_monitor_checklist_layout(_var_monitor_line)
        formal.Show()

    End Sub

    Private Sub EliminarContramedidasToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles EliminarContramedidasToolStripMenuItem.Click
        Try


            Dim FormaNw As New frm_clave
            FormaNw._TipoReg = 6
            FormaNw._MQ = gv_rpt.GetRowCellValue(gv_rpt.FocusedRowHandle, "Estacion")
            FormaNw._Fecha = gv_rpt.GetRowCellValue(gv_rpt.FocusedRowHandle, "Fecha")
            FormaNw._Turno = gv_rpt.GetRowCellValue(gv_rpt.FocusedRowHandle, "Turno")
            FormaNw._Punto = gv_rpt.GetRowCellValue(gv_rpt.FocusedRowHandle, "Pto")
            FormaNw._Area = gv_rpt.GetRowCellValue(gv_rpt.FocusedRowHandle, "Area")
            FormaNw._Revision = gv_rpt.GetRowCellValue(gv_rpt.FocusedRowHandle, "Revision")

           FormaNw.ShowDialog()
          btn_dGuardar_Click(Nothing, Nothing)
           Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)

        End Try
    End Sub

    Private Sub CorregirDescripcionToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CorregirDescripcionToolStripMenuItem.Click
        Try


            Dim FormaNw As New frm_clave
            FormaNw._TipoReg = 5
            FormaNw._MQ = gv_rpt.GetRowCellValue(gv_rpt.FocusedRowHandle, "Estacion")
            FormaNw._Fecha = gv_rpt.GetRowCellValue(gv_rpt.FocusedRowHandle, "Fecha")
            FormaNw._Turno = gv_rpt.GetRowCellValue(gv_rpt.FocusedRowHandle, "Turno")
            FormaNw._Punto = gv_rpt.GetRowCellValue(gv_rpt.FocusedRowHandle, "Pto")
            FormaNw._Area = gv_rpt.GetRowCellValue(gv_rpt.FocusedRowHandle, "Area")
            FormaNw._Revision = gv_rpt.GetRowCellValue(gv_rpt.FocusedRowHandle, "Revision")

            FormaNw.ShowDialog()
            btn_dGuardar_Click(Nothing, Nothing)

        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)

        End Try
    End Sub

    Private Sub btn_sGuardar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_sGuardar.Click
        If DxValidationProvider1.Validate Then
            If gv_est.RowCount < 1 Then

                fx_asistencia.AgregaNuevaEstacion(lu_eArea.Text.Trim, te_eEstacion.Text.Trim, lu_eTipo.Text.Trim)
                DevExpress.XtraEditors.XtraMessageBox.Show("Estacion Agregada", "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Information)
                lu_eArea_EditValueChanged(Nothing, Nothing)
            Else
                If DevExpress.XtraEditors.XtraMessageBox.Show("Desea actualizar los datos de la estacion", "AAIDS", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
                    fx_asistencia.AgregaNuevaEstacion(lu_eArea.Text.Trim, te_eEstacion.Text.Trim, lu_eTipo.Text.Trim)
                    DevExpress.XtraEditors.XtraMessageBox.Show("Estacion Actualizada", "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    lu_eArea_EditValueChanged(Nothing, Nothing)
                End If

            End If
        End If
    End Sub

    Private Sub lu_eArea_EditValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles lu_eArea.EditValueChanged
        Try
            fx_asistencia.CargaTiposPorArea(lu_eArea.Text.Trim, lu_eTipo)
            fx_asistencia.ConsultaEstacionesPorArea(lu_eArea.Text.Trim, "", gc_est)
            gv_est.BestFitColumns()
            te_eEstacion.Text = ""
            lu_eTipo.Text = ""
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)

        End Try
    End Sub

     Public Sub ConsultaPuntosCambioMMM(FechaReg As DateTime, Fecha2 As DateTime, area As String )
        Dim sql As String
        dim ds as dataset

        Try
            sql = "SP_AAIDS_REPORTE_PUNTOS_DE_CAMBIO_POR_AREA_MMM '" & LU_PTLINEA.TEXT.TRIM & "', '" & FechaReg.ToShortDateString & "', '" & Fecha2.ToShortDateString & "' "
            ds = Consulta_Datos(sql, conexionerp)
            gc_ptrpt.datasource = ds.tables(0)
            gv_ptrpt.bestfitcolumns
        Catch ex As Exception
            Throw New Exception(ex.Message)
        End Try
    End Sub

    Private Sub Button3_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_consulta.Click
        Try
            CargaLayOutNew()
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)

        End Try
    End Sub

    Private Sub btn_r2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_r2.Click
        Try
            _RevisionActual = 2
            Dim frm_Puntos As New aaids_monitor_puntos_checklist
            frm_Puntos.NoReloj = "0"
            frm_Puntos._FechaReg = de_FechaMst.Text
            frm_Puntos._TUrnoReg = rg_turno.SelectedIndex + 1
            frm_Puntos.Tipo = 0

            frm_Puntos.ShowDialog()
            te_asistencia.Text = ""
            CargaLayOutNew()
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btn_r3_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_r3.Click
        Try
            _RevisionActual = 3
            Dim frm_Puntos As New aaids_monitor_puntos_checklist
            frm_Puntos.NoReloj = "0"
            frm_Puntos._FechaReg = de_FechaMst.Text
            frm_Puntos._TUrnoReg = rg_turno.SelectedIndex + 1
            frm_Puntos.Tipo = 0

            frm_Puntos.ShowDialog()
            te_asistencia.Text = ""
            CargaLayOutNew()
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btn_rConsulta_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_rConsulta.Click
        Dim fecharptsemana As DateTime
        Dim AREA_sELECCION As String

        Try
            Select Case de_rFecha.DateTime.DayOfWeek
                Case DayOfWeek.Monday
                    fecharptsemana = de_rFecha.Text
                Case DayOfWeek.Tuesday
                    fecharptsemana = de_rFecha.DateTime.AddDays(-1)
                Case DayOfWeek.Wednesday
                    fecharptsemana = de_rFecha.DateTime.AddDays(-2)
                Case DayOfWeek.Thursday
                    fecharptsemana = de_rFecha.DateTime.AddDays(-3)
                Case DayOfWeek.Friday
                    fecharptsemana = de_rFecha.DateTime.AddDays(-4)
                Case DayOfWeek.Saturday
                    fecharptsemana = de_rFecha.DateTime.AddDays(-5)
                Case DayOfWeek.Sunday
                    fecharptsemana = de_rFecha.DateTime.AddDays(-6)
            End Select

            If lu_rAreas.Text.Trim.ToUpper = "TODAS" Then
                AREA_sELECCION = ""
            Else
                AREA_sELECCION = lu_rAreas.Text.Trim
            End If
            Dim ds As DataSet
            Dim sql = "SP_AAIDS_REPORTE_REVISIONES_CHECKLIST_POR_AREA '" & AREA_sELECCION & "%','" & fecharptsemana & "','" & de_rFecha.Text & "'"
            ds = Consulta_Datos(sql, conexionERP)
            gc_rptRev.DataSource = ds.Tables(0)
            gv_rptRev.BestFitColumns()

        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btn_rExporta_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_rExporta.Click
          Try
            Dim nombreRpt As String
            nombreRpt = My.Computer.FileSystem.SpecialDirectories.Desktop & "\RptRevisionesChecklistAAIDS.xlsx"
            gc_rptRev.ExportToXls(nombreRpt)
            Process.Start(nombreRpt)
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub lu_aDpto_EditValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles lu_aDpto.EditValueChanged
        Try
            Dim DS As DataSet 
            Dim sql = " SP_AAIDS_CONSULTA_PERMISOS_CHECKLIST '" & lu_area.Text.Trim & "'  "

            ds =  Consulta_Datos(sql, conexionerp)
            gc_usu.DataSource = DS.Tables(0)
            gv_usu.BestFitColumns()
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)

        End Try
    End Sub

    Private Sub btn_ptConsulta_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_ptConsulta.Click
        Try
            ConsultaPuntosCambioMMM(de_ptFecha1.DateTime.ToShortDateString & " 07:00", de_ptFecha2.DateTime.AddDays(1).ToShortDateString & " 07:00", lu_ptLinea.Text.Trim)
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)

        End Try
    End Sub

    Private Sub te_eEstacion_EditValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles te_eEstacion.EditValueChanged
        try 
            fx_asistencia.ConsultaEstacionesPorArea(lu_eArea.Text.Trim, te_eEstacion.text, gc_est)
            gv_est.BestFitColumns()
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)

        End Try
    End Sub

    Private Sub RetroalimentacionToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles RetroalimentacionToolStripMenuItem.Click
        If gv_rpt.GetRowCellValue(gv_rpt.FocusedRowHandle, "Revision") > 1 Then
            Try


                Dim FormaNw As New frm_clave
                FormaNw._TipoReg = 7
                FormaNw._MQ = gv_rpt.GetRowCellValue(gv_rpt.FocusedRowHandle, "Estacion")
                FormaNw._Fecha = gv_rpt.GetRowCellValue(gv_rpt.FocusedRowHandle, "Fecha")
                FormaNw._Turno = gv_rpt.GetRowCellValue(gv_rpt.FocusedRowHandle, "Turno")
                FormaNw._Punto = gv_rpt.GetRowCellValue(gv_rpt.FocusedRowHandle, "Punto")
                FormaNw._Area = gv_rpt.GetRowCellValue(gv_rpt.FocusedRowHandle, "Area")
                FormaNw._Revision = gv_rpt.GetRowCellValue(gv_rpt.FocusedRowHandle, "Revision")

                FormaNw.ShowDialog()
                btn_dGuardar_Click(Nothing, Nothing)
            Catch ex As Exception
                DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "SAPC", MessageBoxButtons.OK, MessageBoxIcon.Error)

            End Try
        End If
    End Sub

    Private Sub gv_rpt_RowCellStyle(ByVal sender As System.Object, ByVal e As DevExpress.XtraGrid.Views.Grid.RowCellStyleEventArgs) Handles gv_rpt.RowCellStyle


        Try
            If e.RowHandle < 0 Then
                Exit Sub
            End If

            If e.Column.ColumnHandle >= 6 And e.Column.ColumnHandle <= 9 Then
                If gv_rpt.GetRowCellValue(e.RowHandle, "Rango") = 1 Then
                    e.Appearance.BackColor = Color.Red
                Else
                    If gv_rpt.GetRowCellValue(e.RowHandle, "Estatus") = "NG" Then
                        If gv_rpt.GetRowCellValue(e.RowHandle, "Contramedida").ToString = "" Then
                            e.Appearance.BackColor = Color.Orange
                        Else
                            e.Appearance.BackColor = Color.Yellow
                        End If
                    Else
                        If gv_rpt.GetRowCellValue(e.RowHandle, "Estatus") = "OK" Then
                            e.Appearance.BackColor = Color.LightGreen
                        Else
                            e.Appearance.BackColor = Color.Yellow
                        End If

                    End If
                End If
            Else
                If gv_rpt.GetRowCellValue(e.RowHandle, "Estatus") = "NG" Then
                    If gv_rpt.GetRowCellValue(e.RowHandle, "Contramedida").ToString = "" Then
                        e.Appearance.BackColor = Color.Orange
                    Else
                        e.Appearance.BackColor = Color.Yellow
                    End If
                Else
                    If gv_rpt.GetRowCellValue(e.RowHandle, "Estatus") = "OK" Then
                        e.Appearance.BackColor = Color.LightGreen
                    Else
                        e.Appearance.BackColor = Color.Yellow
                    End If

                End If

            End If


        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "SAPC", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

     '

    Private Sub btn_uEliminar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_uEliminar.Click
Dim USUARIO, PERMISO, AREA As String
        Try
            If DevExpress.XtraEditors.XtraMessageBox.Show("Desea Eliminar el usuario seleccionado?", "SAPC", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
                 PERMISO = gv_usu.GetRowCellValue(gv_usu.FocusedRowHandle, "Permisos")
                USUARIO = gv_usu.GetRowCellValue(gv_usu.FocusedRowHandle, "Nombre")

                sql = "delete   from  ERP_AAIDS_Checklist_permisos where Permisos = '" & PERMISO & _
                 "' and No_reloj in (select cb_codigo from erp_aaids_colabora where prettyname = '" & USUARIO & "') "
                executa_query(sql, conexionERP)
                DevExpress.XtraEditors.XtraMessageBox.Show("Permiso de usuario eliminado", "SAPC", MessageBoxButtons.OK, MessageBoxIcon.Information)
               lu_aDpto_EditValueChanged(Nothing,nothing)
            End If
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "SAPC", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btn_stConsulta_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_stConsulta.Click
        Dim ds As New DataSet

        Try

            ' sql = "SP_AAIDS_CHECKLIST_PENDIENTES   '" & de_stFecha.Text & "','" & rg_stTurno.SelectedIndex + 1 & "'"
            sql = "[SP_AAIDS_CHECKLIST_PENDIENTES_FECHAS]   '" & de_stFecha.Text & "','" & de_stFecha2.DateTime.AddDays(1).ToShortDateString & "','" & rg_stTurno.SelectedIndex + 1 & "'"

            ds = Consulta_Datos(sql, conexionERP)
            gc_st.DataSource = ds.Tables(0)
            gv_st.BestFitColumns()
        Catch ex As Exception
            Throw New Exception(ex.Message)
        End Try
    End Sub

    Private Sub btn_stExporta_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_stExporta.Click
        Dim nombreArchivo As String
        Try
            nombreArchivo = My.Computer.FileSystem.SpecialDirectories.Desktop & "\AAIDS-RptChecklistFaltantes.xls"
            gc_st.ExportToXls(nombreArchivo)
            System.Diagnostics.Process.Start(nombreArchivo)
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub EliminarPuntoDeCambioToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles EliminarPuntoDeCambioToolStripMenuItem.Click
        Dim Linea, Estacion, Fecha As String
        Dim Renglon As Int16
        Try
            Renglon = gv_ptRpt.FocusedRowHandle
            Linea = gv_ptRpt.GetRowCellValue(Renglon, "Area").ToString.Trim
            Estacion = gv_ptRpt.GetRowCellValue(Renglon, "Estacion").ToString.Trim
            Fecha = gv_ptRpt.GetRowCellValue(Renglon, "FechaRegistro")

            If DevExpress.XtraEditors.XtraMessageBox.Show("¿Desea remover todo el contenido del punto de cambio?", "AAIDS", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = Windows.Forms.DialogResult.Yes Then
                sql = " delete from  erp_aaids_checklist_PuntosCambioMMM where area ='" & Linea & "'   and estacion = '" & Estacion & _
                "'   and  fecha  = '" & Fecha & "' "
                Executa_Query(sql, conexionERP)

                ConsultaPuntosCambioMMM(de_ptFecha1.DateTime.ToShortDateString & " 07:00", de_ptFecha2.DateTime.AddDays(1).ToShortDateString & " 07:00", lu_ptLinea.Text.Trim)

            End If
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub CancelarContramedidasToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CancelarContramedidasToolStripMenuItem.Click
        Dim datoyaexiste As String
        Try
            datoyaexiste = gv_rpt.GetRowCellValue(gv_rpt.FocusedRowHandle, "Fecha_libera").ToString
            If Not datoyaexiste = "" Then
                '  Exit Sub
            End If

            datoyaexiste = gv_rpt.GetRowCellValue(gv_rpt.FocusedRowHandle, "Fecha_Corrige").ToString
            If datoyaexiste = "" Then
                DevExpress.XtraEditors.XtraMessageBox.Show("Sin fecha correccion, no podra rechazar", "SAPC", MessageBoxButtons.OK, MessageBoxIcon.Warning)

                Exit Sub
            End If

            Dim FormaNw As New frm_clave
            FormaNw._TipoReg = 8
            FormaNw._MQ = gv_rpt.GetRowCellValue(gv_rpt.FocusedRowHandle, "Estacion")
            FormaNw._Fecha = gv_rpt.GetRowCellValue(gv_rpt.FocusedRowHandle, "Fecha")
            FormaNw._Turno = gv_rpt.GetRowCellValue(gv_rpt.FocusedRowHandle, "Turno")
            FormaNw._Punto = gv_rpt.GetRowCellValue(gv_rpt.FocusedRowHandle, "Pto")
            FormaNw._Area = gv_rpt.GetRowCellValue(gv_rpt.FocusedRowHandle, "Area")
            FormaNw._Revision = gv_rpt.GetRowCellValue(gv_rpt.FocusedRowHandle, "Rev")

            FormaNw.ShowDialog()
            SimpleButton1_Click(Nothing, Nothing)
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "SAPC", MessageBoxButtons.OK, MessageBoxIcon.Error)

        End Try
    End Sub
End Class
