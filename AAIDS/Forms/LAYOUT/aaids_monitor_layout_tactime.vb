Public Class aaids_monitor_layout_tactime 
    Private DX, DY As Integer
    Const HitTestDelta As Integer = 3
    Dim dragging As Boolean = False
    Dim oldShapePosition As Point
    Private isClicked As Boolean = False
    Private mousePos As New Point
    Dim mouseDownX As Integer 'Mouse position based on ShapeContainer 
    Dim mouseDownY As Integer
    Dim oldStartPoint As Point
    Dim oldEndPoint As Point
    Dim dragStartPoint As Boolean = False
    Dim dragEndPoint As Boolean = False
    Dim area As String

    Public Sub InsertaLayout(ByVal area As String, ByVal estacion As String, ByVal loc As String)
        Dim sql As String
        Try
            sql = "insert into ERP_AAIDS_LAYOUT_TACTIME values('" & _var_monitor_line & "', '" & estacion & "','" & loc & "')"
            Executa_Query(sql, conexionERP)
        Catch ex As Exception
            Throw New Exception(ex.Message)
        End Try
    End Sub

    Public Sub EliminaEstacion(ByVal area As String, ByVal estacion As String)
        Dim sql As String
        Try
            sql = "delete ERP_AAIDS_LAYOUT_TACTIME where area = '" & _var_monitor_line & "' and estacion = '" & estacion & "'"
            Executa_Query(sql, conexionERP)
        Catch ex As Exception
            Throw New Exception(ex.Message)
        End Try
    End Sub

    Public Sub ActualizaInformacionPanel(ByVal area As String, ByVal estacion As String, ByVal loc As String)
        Dim sql As String
        Try
            sql = "update ERP_AAIDS_LAYOUT_TACTIME set Coordenada = '" & loc & "' where area = '" & _var_monitor_line & "' and estacion = '" & estacion & "'"
            Executa_Query(sql, conexionERP)
        Catch ex As Exception
            Throw New Exception(ex.Message)
        End Try
    End Sub

    Public Sub cargaComponentes(ByVal panel1 As Panel)
        Dim sql As String
        Dim ds As New DataSet
        Dim button As New DevExpress.XtraEditors.SimpleButton
        Dim label As New DevExpress.XtraEditors.LabelControl
        Dim loc_x As Int64 = 55
        Dim loc_y As Int64 = 10
        Dim loc_xl As Int64 = 44
        Dim loc_yl As Int64 = 30
        Try
            sql = "SELECT DISTINCT STATION AS Estacion FROM ERP_AAIDS_OPERATORS WHERE LINE = '" & _var_monitor_line & "'"
            ds = Consulta_Datos(sql, conexionERP)
            pnl_estaciones.Controls.Clear()
            If ds.Tables(0).Rows.Count > 0 Then
                For i = 0 To ds.Tables(0).Rows.Count - 1
                    button = New DevExpress.XtraEditors.SimpleButton
                    button.Name = ds.Tables(0).Rows(i)("Estacion").ToString.Trim
                    button.Text = ds.Tables(0).Rows(i)("Estacion").ToString.Trim
                    button.Width = 100
                    button.Height = 25
                    button.Location = New System.Drawing.Point(loc_x, loc_y)
                    loc_y += 35
                    pnl_estaciones.Controls.Add(button)
                    AddHandler button.Click, AddressOf button_click
                Next i
                'label = New DevExpress.XtraEditors.LabelControl
                'label.Text = "Estaciones"
                'label.Width = 95
                'label.Height = 19
                'label.ForeColor = Color.Blue
                'button.Location = New System.Drawing.Point(loc_x, loc_y)
                'pnl_estaciones.Controls.Add(label)

            End If
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub Panel_MouseMove(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs)
        Dim Dpanel As DevExpress.XtraEditors.PanelControl = DirectCast(sender, DevExpress.XtraEditors.PanelControl)

        If isClicked = True Then
            Dpanel.Location = New Point(Dpanel.Location.X + e.X - mousePos.X, Dpanel.Location.Y + e.Y - mousePos.Y)
        End If
    End Sub

    Public Sub Panel_MouseUp(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs)
        isClicked = False
        Me.Cursor = Cursors.Default
    End Sub

    Public Sub Panel_click(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs)
        'Dim Dpanel As DevExpress.XtraEditors.PanelControl = DirectCast(sender, DevExpress.XtraEditors.PanelControl)
    End Sub

    Public Sub Panel_MouseDown(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs)
        'Dim Dcont As ShapeContainer = DirectCast(sender, ShapeContainer)
        Dim Dpanel As DevExpress.XtraEditors.PanelControl = DirectCast(sender, DevExpress.XtraEditors.PanelControl)
        Try
            'If (Dpanel.HitTest(MousePosition.X, MousePosition.Y)) Then
            isClicked = True
            mousePos = New Point(e.X, e.Y)
            Me.Cursor = Cursors.SizeAll
            'End If
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Public Sub cargaLayout()
        Try
            Dim ds, dsaux As New DataSet
            Dim loc_x, loc_y As Int64
            Dim panel As New DevExpress.XtraEditors.PanelControl
            Dim label As New DevExpress.XtraEditors.LabelControl
            Dim labelTC As New DevExpress.XtraEditors.LabelControl
            Dim labelMT As New DevExpress.XtraEditors.LabelControl
            Dim meta, tc As String
            Try
                pnl_contenedor.Controls.Clear()
                sql = "select * from ERP_AAIDS_LAYOUT_TACTIME where area = '" & _var_monitor_line & "'"
                ds = Consulta_Datos(sql, conexionERP)
                If ds.Tables(0).Rows.Count > 0 Then
                    For i = 0 To ds.Tables(0).Rows.Count - 1
                        panel = New DevExpress.XtraEditors.PanelControl
                        label = New DevExpress.XtraEditors.LabelControl
                        labelTC = New DevExpress.XtraEditors.LabelControl
                        labelMT = New DevExpress.XtraEditors.LabelControl
                        loc_x = Convert.ToInt64(ds.Tables(0).Rows(i)("coordenada").ToString.Split(",").GetValue(0))
                        loc_y = Convert.ToInt64(ds.Tables(0).Rows(i)("coordenada").ToString.Split(",").GetValue(1))
                        panel.Name = "panel_" & ds.Tables(0).Rows(i)("estacion").ToString.Trim
                        panel.Width = 70
                        panel.Height = 70
                        panel.BackColor = Color.Beige
                        panel.ContextMenuStrip = ContextMenuStrip1
                        panel.Location = New Point(loc_x, loc_y)
                        panel.LookAndFeel.UseDefaultLookAndFeel = False
                        panel.LookAndFeel.UseWindowsXPTheme = True
                        panel.BackColor = Color.WhiteSmoke


                        If pnl_estaciones.Visible = True Then

                            AddHandler panel.MouseDown, AddressOf Panel_MouseDown
                            AddHandler panel.MouseMove, AddressOf Panel_MouseMove
                            AddHandler panel.MouseUp, AddressOf Panel_MouseUp
                            AddHandler panel.Click, AddressOf Panel_click
                        End If

                        label.Name = "label_" & ds.Tables(0).Rows(i)("estacion").ToString.Trim
                        label.Text = ds.Tables(0).Rows(i)("estacion").ToString.Trim.ToUpper
                        label.Location = New Point(1, 0)
                        panel.Controls.Add(label)

                        If pnl_estaciones.Visible = False Then
                            If label.Text.Contains("BK") Or label.Text.Contains("SUB") Then
                                sql = "[SP_OTHERS_TIMING_DynaLINEA] '" & _var_monitor_line & "', '" & label.Text & "'"
                            Else
                                sql = "[SP_OTHERS_TIMING_gacsESATIONES] '" & _var_monitor_line & "', '" & label.Text & "'"
                            End If
                            dsaux = Consulta_Datos(sql, conexionERP)
                            If dsaux.Tables(0).Rows.Count > 0 Then
                                labelTC.Name = "label_" & dsaux.Tables(0).Rows(0)("TiempoCiclo").ToString.Trim
                                labelTC.Text = "TC:" & dsaux.Tables(0).Rows(0)("TiempoCiclo").ToString.Trim.ToUpper
                                tc = dsaux.Tables(0).Rows(0)("TiempoCiclo").ToString.Trim.ToUpper
                                labelTC.Location = New Point(20, 40)
                                panel.Controls.Add(labelTC)

                                labelMT.Name = "label_" & dsaux.Tables(0).Rows(0)("Meta").ToString.Trim
                                labelMT.Text = "Meta:" & dsaux.Tables(0).Rows(0)("Meta").ToString.Trim.ToUpper
                                labelMT.Location = New Point(15, 50)
                                meta = dsaux.Tables(0).Rows(0)("Meta").ToString.Trim.ToUpper
                                If meta <> "0" Then
                                    If CInt(tc) > CInt(meta) Then
                                        panel.BackColor = Color.LightCoral
                                    Else
                                        panel.BackColor = Color.LightGreen
                                    End If
                                    panel.Controls.Add(labelMT)
                                End If
                            End If
                        End If
                        pnl_contenedor.Controls.Add(panel)
                    Next i
                End If
                pnl_contenedor.SendToBack()
            Catch ex As Exception
                Throw New Exception(ex.Message)
            End Try
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub aaids_monitor_layout_tactime_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Try

            Me.Text = "Layout TacTime - Linea " & _var_monitor_line
            CargaImagen()
            cargaComponentes(pnl_estaciones)
            cargaLayout()
            SimpleButton1.BringToFront()
            Timer1.Start()
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Public Sub button_click(ByVal sender As System.Object, ByVal e As System.Windows.Forms.MouseEventArgs)
        Dim Dbutton As DevExpress.XtraEditors.SimpleButton = DirectCast(sender, DevExpress.XtraEditors.SimpleButton)
        Dim panel As New DevExpress.XtraEditors.PanelControl
        Dim picture As New DevExpress.XtraEditors.PictureEdit
        Dim label As New DevExpress.XtraEditors.LabelControl
        Try
            panel.Name = "panel_" & Dbutton.Name
            panel.Width = 70
            panel.Height = 70
            panel.BackColor = Color.Beige
            panel.ContextMenuStrip = ContextMenuStrip1
            panel.Location = New Point(800, 100)
            pnl_contenedor.Controls.Add(panel)
            AddHandler panel.MouseDown, AddressOf Panel_MouseDown
            AddHandler panel.MouseMove, AddressOf Panel_MouseMove
            AddHandler panel.MouseUp, AddressOf Panel_MouseUp
            AddHandler panel.Click, AddressOf Panel_click

            'picture.Name = "picture_" & Dbutton.Name
            'picture.Width = 80
            'picture.Height = 60
            'panel.Controls.Add(picture)

            label.Name = "label_" & Dbutton.Name
            label.Text = Dbutton.Name
            label.Location = New Point(25, 0)
            panel.Controls.Add(label)

            InsertaLayout(area, Dbutton.Name, "800,100")

            cargaComponentes(pnl_estaciones)
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "SAPC", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub CargaImagen()
        Dim ruta As String
        Try

            ruta = Application.StartupPath & "\Images\Imagenes\" & _var_monitor_line.Trim & "\layout.png"
            If IO.File.Exists(ruta) Then
                pnl_contenedor.BackgroundImage = Image.FromFile(ruta)
                pnl_contenedor.BackgroundImageLayout = ImageLayout.Stretch
            Else
                DevExpress.XtraEditors.XtraMessageBox.Show("No se cargo el layout", "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Me.Close()
            End If
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub EliminaEstacionToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles EliminaEstacionToolStripMenuItem.Click
        Dim myItem As ToolStripMenuItem = CType(sender, ToolStripMenuItem)
        Dim cms As ContextMenuStrip = CType(myItem.Owner, ContextMenuStrip)
        Try
            If DevExpress.XtraEditors.XtraMessageBox.Show("Desea eliminar la estacion " & cms.SourceControl.Name, "AAIDS", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = Windows.Forms.DialogResult.Yes Then
                EliminaEstacion(area, cms.SourceControl.Name.Split("_").GetValue(1))
                pnl_contenedor.Controls.Clear()
                cargaComponentes(pnl_estaciones)
                cargaLayout()
            End If
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btn_guardar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_guardar.Click
        Try
            Dim ctrl As Control
            For Each ctrl In pnl_contenedor.Controls
                If ctrl.Name.StartsWith("panel") Then
                    Dim panel As DevExpress.XtraEditors.PanelControl = DirectCast(ctrl, DevExpress.XtraEditors.PanelControl)
                    ActualizaInformacionPanel(area, panel.Name.ToString.Split("_").GetValue(1), panel.Location.X & "," & panel.Location.Y)
                End If
            Next
            cargaComponentes(pnl_contenedor)
            DevExpress.XtraEditors.XtraMessageBox.Show("Estaciones actualizadas", "SAPC", MessageBoxButtons.OK, MessageBoxIcon.Information)
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "SAPC", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    'Private Sub aaids_monitor_layout_tactime_KeyDown(ByVal sender As System.Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles MyBase.KeyDown
    '    Try
    '        Select e.KeyCode
    '            Case Keys.F2
    '                If pnl_estaciones.Visible = True Then
    '                    btn_guardar.Visible = False
    '                    pnl_estaciones.Visible = False
    '                    Label1.Visible = False
    '                Else
    '                    btn_guardar.Visible = True
    '                    pnl_estaciones.Visible = True
    '                    Label1.Visible = True
    '                End If
    '        End Select
    '    Catch ex As Exception
    '        DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "SAPC", MessageBoxButtons.OK, MessageBoxIcon.Error)
    '    End Try
    'End Sub

    'Private Sub Timer1_Tick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Timer1.Tick
    '    Try
    '        Me.Focus()
    '    Catch ex As Exception
    '        DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "SAPC", MessageBoxButtons.OK, MessageBoxIcon.Error)
    '    End Try
    'End Sub

    Private Sub SimpleButton1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles SimpleButton1.Click
        Try
            If pnl_estaciones.Visible = True Then
                btn_guardar.Visible = False
                pnl_estaciones.Visible = False
                Label1.Visible = False
            Else
                btn_guardar.Visible = True
                pnl_estaciones.Visible = True
                Label1.Visible = True
            End If
            cargaLayout()
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "SAPC", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub Timer1_Tick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Timer1.Tick
        Try
            If pnl_estaciones.Visible = False Then
                cargaLayout()
            End If
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "SAPC", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub aaids_monitor_layout_tactime_FormClosed(ByVal sender As System.Object, ByVal e As System.Windows.Forms.FormClosedEventArgs) Handles MyBase.FormClosed
        Application.Exit()
    End Sub
End Class