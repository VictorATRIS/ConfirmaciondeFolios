Public Class aaids_monitor_checklist_layout

    Dim sql, _Cod_Linea_Sel, _Nombre_linea As String

    Dim ren, _Turno_Act As Int16
    'Declaramos variables
    Private dragging As Boolean
    Private posicionX, posicionY As Integer
    Dim Seleccionado, SeleccionadoRojo As Boolean
    Dim NoRelojSeleccionado As String
    Dim _FechaServer As DateTime

    Sub New(ByVal LineaSel As String)

        InitializeComponent() 'es necesario que lleve esta linea

        _Cod_Linea_Sel = LineaSel
    End Sub

    '**********************************************************************************************************************************
  

    Private Sub AgregarIcono(ByVal Estacion As String, ByVal Columna As Int16)

        'esacion
        Dim Esta As Label = New Label
        Esta.Text = Estacion
        Esta.Name = Estacion
        Esta.ForeColor = Color.DarkBlue
        Esta.Font = New Font("Tahoma", 6, FontStyle.Bold)
        Esta.SetBounds(0, 0, 120, 15)

        Dim Pn1 As Panel = New Panel
        Pn1.BackColor = Color.WhiteSmoke
        Pn1.SetBounds(Columna, ren, 50, 60)
        Pn1.Name = Estacion.Trim
        AddHandler Pn1.Click, AddressOf Me.MovePanel
        AddHandler Pn1.DoubleClick, AddressOf Me.FreeMovePanel

        If Columna = 135 Then
            ren = ren + 75
        End If

        Pn1.Controls.Add(Esta)
        pan_Listado.Controls.Add(Pn1)

    End Sub

    Private Sub InsertarEstacion(ByVal Estacion As String, ByVal NoReloj As String, ByVal PosX As Int16, ByVal PosY As Int16)
        Dim Nomb As Label = New Label
        Nomb.Text = Estacion
        Nomb.Name = Estacion.Trim
        Nomb.Font = New Font("Tahoma", 6, FontStyle.Regular)
        Nomb.SetBounds(0, 17, 110, 15)

        Dim NoRel As Label = New Label
        NoRel.Text = NoReloj
        NoRel.Name = Estacion.Trim
        NoRel.Font = New Font("Tahoma", 7, FontStyle.Bold)
        NoRel.SetBounds(2, 2, 110, 15)


        Dim Pn1 As Panel = New Panel

        If NoReloj = "" Then
            Pn1.BackColor = Color.Yellow
        Else
            Pn1.BackColor = Color.LightSTEELBLUE
        End If

        Pn1.SetBounds(PosX, PosY, 50, 60)
        Pn1.Name = Estacion.Trim
        Pn1.BorderStyle = BorderStyle.FixedSingle
        AddHandler Pn1.Click, AddressOf Me.ReturnPanel
        AddHandler Pn1.DoubleClick, AddressOf Me.FreePanel

        Pn1.Controls.Add(Nomb)
        Pn1.Controls.Add(NoRel)
        pan_Formacion.Controls.Add(Pn1)

    End Sub

    Private Sub MuestraEstaciones()
        sql = "select estacion from ERP_AAIDS_Checklist_Estaciones where estacion not in(select station from ERP_AAIDS_Checklist_layout where Line = '" & _
        _Cod_Linea_Sel & "' and shift = '" & _Turno_Act & "' ) "

        Dim Column = 5
        ren = 5

        Dim ds As DataSet

        ds = Consulta_Datos(sql, conexionERP)
        For i = 0 To ds.Tables(0).Rows.Count - 1
            AgregarIcono(ds.Tables(0).Rows(i)("estacion").ToString.Trim, Column)
            Column = Column + 65
            If Column = 200 Then
                Column = 5
            End If

        Next

    End Sub


    Private Sub CargaFormacion()
        sql = "select  A.Station, a.PosX, A.PosY,''   Operator_no   from ERP_AAIDS_Checklist_layout A WHERE line = '" & _Cod_Linea_Sel & "'  and shift = '" & _Turno_Act & "'  "

        pan_Formacion.Controls.Clear()
        Dim ds As DataSet
        ds = Consulta_Datos(sql, conexionERP)
        For i = 0 To ds.Tables(0).Rows.Count - 1
            InsertarEstacion(ds.Tables(0).Rows(i)("Station").ToString, ds.Tables(0).Rows(i)("Operator_no").ToString, ds.Tables(0).Rows(i)("PosX").ToString, ds.Tables(0).Rows(i)("PosY").ToString)


        Next

    End Sub

    Private Sub MovePanel(ByVal sender As System.Object, ByVal e As System.EventArgs)
        If Not Seleccionado Then
            Dim PanelX As Panel = DirectCast(sender, Panel)
            Seleccionado = True
            NoRelojSeleccionado = PanelX.Name
            PanelX.BackColor = Color.PaleGreen
            ' MessageBox.Show("Selecciono la estacion " & NoRelojSeleccionado)
        End If
    End Sub

    Private Sub ReturnPanel(ByVal sender As System.Object, ByVal e As System.EventArgs)
        If Not SeleccionadoRojo Then
            Dim PanelX As Panel = DirectCast(sender, Panel)
            SeleccionadoRojo = True
            NoRelojSeleccionado = PanelX.Name
            PanelX.BackColor = Color.OrangeRed
            ' MessageBox.Show("Selecciono la estacion " & NoRelojSeleccionado)
        End If
    End Sub

    Private Sub FreeMovePanel(ByVal sender As System.Object, ByVal e As System.EventArgs)
        If Seleccionado Then
            Dim PanelX As Panel = DirectCast(sender, Panel)
            Seleccionado = False
            NoRelojSeleccionado = ""
            PanelX.BackColor = Color.WhiteSmoke
            ' MessageBox.Show("Selecciono la estacion " & NoRelojSeleccionado)
        End If
    End Sub

    Private Sub FreePanel(ByVal sender As System.Object, ByVal e As System.EventArgs)
        If SeleccionadoRojo Then
            Dim PanelX As Panel = DirectCast(sender, Panel)
            SeleccionadoRojo = False
            NoRelojSeleccionado = ""
            PanelX.BackColor = Color.LightSteelBlue
            ' MessageBox.Show("Selecciono la estacion " & NoRelojSeleccionado)
        End If
    End Sub

    Public Sub ConsultaNombreLinea()
        Dim ds As New DataSet
        sql = "select name from ERP_CTRL_XREF_AAIDS where line_gacs = '" & _var_production_line & "'"
        ds = Consulta_Datos(sql, conexionERP)
        If ds.Tables(0).Rows.Count > 0 Then
            _Nombre_linea = ds.Tables(0).Rows(0)(0).ToString.Trim
        Else
            DevExpress.XtraEditors.XtraMessageBox.Show("No existe linea cargada en XREF", "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Application.Exit()
        End If
    End Sub
    '**********************************************************************************************************************************


    Private Sub aaids_monitor_checklist_layout_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Try

            _FechaServer = Consulta_Dato("select getdate()", conexionERP)
            If _FechaServer.Hour >= 6 Then
                If _FechaServer.Hour < 17 Then
                    _Turno_Act = 1
                Else
                    _Turno_Act = 2
                End If
            End If

            Text = "Administrar LayOut Checklist Linea: " & _Cod_Linea_Sel & ", Turno " & _Turno_Act
            '  gc_Form.Text = "Linea: " & _Cod_Linea_Sel & " - " & _var_monitor_line_nm
            MuestraEstaciones()
            CargaFormacion()
        Catch ex As Exception
            Cursor = Cursors.Default
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btn_Contraer_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_Contraer.Click

        pan_Listado.Visible = False
        btn_Contraer.Visible = False
    End Sub

    

    Private Sub SimpleButton2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles SimpleButton2.Click
        If SeleccionadoRojo Then
            sql = " delete from   ERP_AAIDS_Checklist_layout where line = '" & _Cod_Linea_Sel & "' and station = '" & NoRelojSeleccionado.Trim & "'  and shift = '" & _Turno_Act & "'  "
            Executa_Query(sql, conexionERP)
            SeleccionadoRojo = False
            pan_Listado.Controls.Clear()
            MuestraEstaciones()
            CargaFormacion()
        End If
    End Sub

    Private Sub pan_Formacion_MouseClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles pan_Formacion.MouseClick
        If Seleccionado Then
            ' MessageBox.Show("Posicion X:" & e.X & ", Y:" & e.Y)
            sql = "insert into ERP_AAIDS_Checklist_layout values ('" & _Cod_Linea_Sel & "','" & NoRelojSeleccionado & "','" & _Turno_Act & "', '" & e.X & "','" & e.Y & "')"
            Executa_Query(sql, conexionERP)
            Seleccionado = False
            pan_Listado.Controls.Clear()
            MuestraEstaciones()
            CargaFormacion()
        End If
    End Sub

    Private Sub btn_Mostrar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_Mostrar.Click
        Try
            If Not pan_Listado.Visible Then 'expandir

                pan_Listado.Visible = True
                btn_Contraer.Visible = True
            End If
        Catch ex As Exception
            Cursor = Cursors.Default
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub
End Class