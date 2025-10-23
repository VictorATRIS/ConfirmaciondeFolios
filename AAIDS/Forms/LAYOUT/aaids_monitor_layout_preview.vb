Imports System.Configuration

Public Class aaids_monitor_layout_preview
    Dim _Cod_Linea_Sel, _ConexionERP As String
    Dim _Turno_Act As Int16
    Dim _Fecha_hoy As DateTime

    Sub New(ByVal LineaSel As String)

        InitializeComponent() 'es necesario que lleve esta linea

        _Cod_Linea_Sel = LineaSel
    End Sub

    Private Sub InsertarEstacionLayout(ByVal Estacion As String, ByVal NReloj As String, ByVal PosX As Int16, ByVal PosY As Int16, ByVal Asistio As String, ByVal Foto As Byte(), ByVal PtoCambio As Int16)
        Try
            ' Dim NoImagen As Image
            Dim Nomb As Label = New Label
            Nomb.Text = Estacion
            Nomb.Name = NReloj
            Nomb.Font = New Font("Arial", 6, FontStyle.Bold)
            Nomb.SetBounds(0, 0, 120, 10)
            Dim Icon As PictureBox = New PictureBox
            ' If Not (Foto) Is Nothing Then
            If Foto.Length > 0 Then
                Dim bits As Byte() = Foto

                Dim memorybits As New System.IO.MemoryStream(bits)
                Dim bitmap As New Bitmap(memorybits)
                bitmap = New Bitmap(bitmap, bitmap.Width * 0.25, bitmap.Height * 0.25)
                Icon.Image = bitmap
                Icon.SizeMode = PictureBoxSizeMode.Zoom
                Icon.SetBounds(0, 12, 50, 50)

            End If
            '  End If
            Icon.Name = NReloj.Trim & "-" & Estacion.Trim
            AddHandler Icon.DoubleClick, AddressOf Me.Dobleclick_Foto


            Dim Pn1 As Panel = New Panel
            If Asistio = "" Then
                Pn1.BackColor = Color.Yellow
            Else
                If PtoCambio = 1 Then
                    Pn1.BackColor = Color.PaleGreen
                Else
                    Pn1.BackColor = Color.LightBlue

                End If
            End If

            Pn1.SetBounds(PosX, PosY, 50, 60)
            Pn1.Name = NReloj
            Pn1.BorderStyle = BorderStyle.FixedSingle

            Pn1.Controls.Add(Nomb)
            Pn1.Controls.Add(Icon)
            pan_Formacion.Controls.Add(Pn1)
        Catch ex As Exception
            Throw New Exception(ex.Message)
        End Try
    End Sub

    Public Sub DeterminaTurno()
        Try
            Dim turno_aux As String
            Dim Sql = "select case when getdate() between convert(char(15), getdate(), 101) + ' 07:00' and convert(char(15), getdate(), 101) + '16:59' then 1 else 2 end"
            turno_aux = Consulta_Dato(Sql, conexionERP)
            If turno_aux = "2" Then
                Sql = "select case when getdate() between convert(char(15), getdate(), 101) + ' 00:00' and convert(char(15), getdate(), 101) + '06:49' then 3 else 2 end"
                turno_aux = Consulta_Dato(Sql, conexionERP)
            End If
            _Turno_Act = turno_aux
        Catch ex As Exception
            Throw New Exception(ex.Message)
        End Try
    End Sub



    Private Sub CargaLayout()
        Try

            If de_fecha.DateTime.ToShortDateString = _Fecha_hoy.ToShortDateString Then
             
                sql = "SP_AAIDS_OPERATORS_LAYOUT   '" & _Cod_Linea_Sel & "','" & rg_turno.SelectedIndex + 1 & "','" & de_fecha.DateTime.ToShortDateString & "'"
                pan_Formacion.Visible = False
                pan_Formacion.Controls.Clear()
                Dim ds As DataSet
                ds = Consulta_Datos(sql, conexionERP)


                For i = 0 To ds.Tables(0).Rows.Count - 1
                    If Not ds.Tables(0).Rows(i)("PosX").ToString = "0" Then
                        If ds.Tables(0).Rows(i)("Fecha2").ToString <> "" Then 'punto de cambio

                            InsertarEstacionLayout(ds.Tables(0).Rows(i)("Estacion").ToString, ds.Tables(0).Rows(i)("No_Reloj").ToString, ds.Tables(0).Rows(i)("PosX").ToString, ds.Tables(0).Rows(i)("PosY").ToString, ds.Tables(0).Rows(i)("Fecha2").ToString, ds.Tables(0).Rows(i)("Foto"), 1)

                        Else
                            If Not ds.Tables(0).Rows(i)("Foto") Is Nothing Then
                                InsertarEstacionLayout(ds.Tables(0).Rows(i)("Estacion").ToString, ds.Tables(0).Rows(i)("No_Reloj").ToString, ds.Tables(0).Rows(i)("PosX").ToString, ds.Tables(0).Rows(i)("PosY").ToString, ds.Tables(0).Rows(i)("Fecha").ToString, ds.Tables(0).Rows(i)("Foto"), 0)
                            Else
                                InsertarEstacionLayout(ds.Tables(0).Rows(i)("Estacion").ToString, ds.Tables(0).Rows(i)("No_Reloj").ToString, ds.Tables(0).Rows(i)("PosX").ToString, ds.Tables(0).Rows(i)("PosY").ToString, ds.Tables(0).Rows(i)("Fecha").ToString, Nothing, 0)
                            End If
                        End If
                    End If
                Next
            Else

                sql = "SP_AAIDS_OPERATORS_LAYOUT_HISTORY '" & _Cod_Linea_Sel & "','" & de_fecha.DateTime.ToShortDateString & "','" & rg_turno.SelectedIndex + 1 & "'"

                '  sql = "select  * from erp_aaids_layout_lines_sys  where line = '" & _Linea & "'   AND shift=" & _Turno_Act
                pan_Formacion.Visible = False
                pan_Formacion.Controls.Clear()
                Dim ds As DataSet
                ds = Consulta_Datos(sql, conexionERP)
                ' GridControl1.DataSource = ds.Tables(0)

                For i = 0 To ds.Tables(0).Rows.Count - 1
                    If Not ds.Tables(0).Rows(i)("PosX").ToString = "0" Then
                        If ds.Tables(0).Rows(i)("Fecha").ToString <> "" Then 'punto de cambio

                            InsertarEstacionLayout(ds.Tables(0).Rows(i)("Estacion").ToString, ds.Tables(0).Rows(i)("No_Reloj").ToString, ds.Tables(0).Rows(i)("PosX").ToString, ds.Tables(0).Rows(i)("PosY").ToString, ds.Tables(0).Rows(i)("Fecha").ToString, ds.Tables(0).Rows(i)("FotoPC"), 1)

                        Else
                            If Not ds.Tables(0).Rows(i)("Foto") Is Nothing Then
                                InsertarEstacionLayout(ds.Tables(0).Rows(i)("Estacion").ToString, ds.Tables(0).Rows(i)("No_Reloj").ToString, ds.Tables(0).Rows(i)("PosX").ToString, ds.Tables(0).Rows(i)("PosY").ToString, ds.Tables(0).Rows(i)("Date").ToString, ds.Tables(0).Rows(i)("Foto"), 0)
                            Else
                                InsertarEstacionLayout(ds.Tables(0).Rows(i)("Estacion").ToString, ds.Tables(0).Rows(i)("No_Reloj").ToString, ds.Tables(0).Rows(i)("PosX").ToString, ds.Tables(0).Rows(i)("PosY").ToString, ds.Tables(0).Rows(i)("Date").ToString, Nothing, 0)
                            End If
                        End If
                    End If
                Next

            End If

           
            'For i = 0 To ds.Tables(0).Rows.Count - 1
            '    If ds.Tables(0).Rows(i)("PosX").ToString = "0" Then
            '    Else
            '        If ds.Tables(0).Rows(i)("Fecha").ToString <> "" Then
            '            If Not IsDBNull(ds.Tables(0).Rows(i)("FotoPC")) Then
            '                InsertarEstacionLayout(ds.Tables(0).Rows(i)("Estacion").ToString, ds.Tables(0).Rows(i)("No_Reloj").ToString, ds.Tables(0).Rows(i)("PosX").ToString, ds.Tables(0).Rows(i)("PosY").ToString, ds.Tables(0).Rows(i)("Fecha").ToString, ds.Tables(0).Rows(i)("FotoPC"), 1)
            '            Else
            '                InsertarEstacionLayout(ds.Tables(0).Rows(i)("Estacion").ToString, ds.Tables(0).Rows(i)("No_Reloj").ToString, ds.Tables(0).Rows(i)("PosX").ToString, ds.Tables(0).Rows(i)("PosY").ToString, ds.Tables(0).Rows(i)("Fecha").ToString, ds.Tables(0).Rows(i)("Foto"), 1)
            '            End If
            '        Else
            '            InsertarEstacionLayout(ds.Tables(0).Rows(i)("Estacion").ToString, ds.Tables(0).Rows(i)("No_Reloj").ToString, ds.Tables(0).Rows(i)("PosX").ToString, ds.Tables(0).Rows(i)("PosY").ToString, ds.Tables(0).Rows(i)("date").ToString, ds.Tables(0).Rows(i)("Foto"), 0)
            '        End If
            '    End If
            'Next
            pan_Formacion.Visible = True
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub aaids_monitor_layout_preview_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Try
            DevExpress.LookAndFeel.UserLookAndFeel.Default.SetSkinStyle("Blue")

            _Fecha_hoy = Consulta_Dato("select getdate()", conexionERP)
            de_fecha.DateTime = _Fecha_hoy.ToShortDateString
             

            DeterminaTurno()
            rg_turno.SelectedIndex = _Turno_Act - 1
            CargaLayout()
            Timer1.Enabled = True
            SimpleButton1.Focus()
            '    Text = "Asistencia de la linea - " & _Nombre_linea
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try

    End Sub

    Private Sub aaids_monitor_layout_preview_FormClosed(ByVal sender As System.Object, ByVal e As System.Windows.Forms.FormClosedEventArgs) Handles MyBase.FormClosed
        Timer1.Enabled = False
    End Sub

    Private Sub Timer1_Tick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Timer1.Tick
        DeterminaTurno()
        CargaLayout()
    End Sub

    Private Sub aaids_monitor_layout_preview_KeyPress(ByVal sender As System.Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles MyBase.KeyPress
        Try
            If e.KeyChar = Chr(27) Then
                Close()
            End If
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub SimpleButton1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles SimpleButton1.Click
        Try
            DeterminaTurno()
            CargaLayout()
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub SimpleButton1_KeyDown(ByVal sender As System.Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles SimpleButton1.KeyDown
        If e.KeyCode = Keys.F5 Then
            DeterminaTurno()
            CargaLayout()
        End If
    End Sub

    Private Sub SimpleButton2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        Me.WindowState = FormWindowState.Minimized
    End Sub

    Private Sub Dobleclick_Foto(ByVal sender As System.Object, ByVal e As System.EventArgs)
        Try
            Dim PictureBoxX As PictureBox = DirectCast(sender, PictureBox)

            Dim NoRelojSeleccionado = PictureBoxX.Name.Split("-")(0)
            Dim Estacion_sel = PictureBoxX.Name.Split("-")(1)
            Dim dsc As DataSet
            _var_monitor_ChangeP = NoRelojSeleccionado


            sql = "select A.*, B.Operator_nm AS Nombre from ERP_AAIDS_CHANGE_POINTS_CERTIF A" & _
           " LEFT JOIN ERP_AAIDS_OPERATORS B ON A.Operator_ant = B.Operator_no AND A.Station = B.Station" & _
            " where A.line = '" & _Cod_Linea_Sel & "' and date = '" & de_fecha.DateTime.ToShortDateString & "' " & _
            " and A.STATION = '" & Estacion_sel & "' "
            Dim Mensaje As String

            dsc = Consulta_Datos(sql, conexionERP)
            If dsc.Tables(0).Rows.Count > 0 Then

                Mensaje = "Fecha: " & dsc.Tables(0).Rows(0)("Date") & vbCrLf & _
                        "Estacion: " & dsc.Tables(0).Rows(0)("Station") & vbCrLf & _
                        "Operador de titular:   " & dsc.Tables(0).Rows(0)("Operator_ant") & " - " & dsc.Tables(0).Rows(0)("Nombre") & vbCrLf & _
                        "Operador de cambio: " & dsc.Tables(0).Rows(0)("Operator_no") & " - " & dsc.Tables(0).Rows(0)("Operator_nm")
                DevExpress.XtraEditors.XtraMessageBox.Show(Mensaje, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Else
                sql = "Select 'Operador: ' +CONVERT(varchar(10), Operator) + ';Estacion: ' + rtrim(Station)   from ERP_AAIDS_ATTEND where Operator = '" & _var_monitor_ChangeP & _
            "' and date = '" & de_fecha.DateTime.ToShortDateString & "'"
                Mensaje = Consulta_Dato(sql, conexionERP)
                Mensaje = "Fecha: " & de_fecha.DateTime.ToShortDateString & vbCrLf & Mensaje.Split(";")(0) & vbCrLf & Mensaje.Split(";")(1)
                DevExpress.XtraEditors.XtraMessageBox.Show(Mensaje, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Information)
            End If


        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub


End Class