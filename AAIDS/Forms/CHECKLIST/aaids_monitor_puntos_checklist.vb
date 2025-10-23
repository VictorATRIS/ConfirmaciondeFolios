Public Class aaids_monitor_puntos_checklist 
    Dim fx_asistencia As fx_asistencia = New fx_asistencia
    Dim area, NombreOperador, Estacion As String
    Public NoReloj, Tipo As Int64
    Public _EstacionReg, _FechaReg, _TUrnoReg As String
    Dim fechaServer As DateTime

    Public Sub Carga_Combo(ByVal combo As Windows.Forms.ComboBox, ByVal strSQL As String)
        Try

            Dim ds As New DataSet

            ds = Consulta_Datos(strSQL, conexionERP)
            ds.Tables(0).TableName = "CargaCombo"
            combo.DisplayMember = ds.Tables(0).Columns(0).ColumnName.ToString
            combo.DataSource = ds.Tables(0)
            combo.Text = ""
        Catch ex As Exception
            Throw New Exception(ex.Message)


        End Try
    End Sub
    Private Sub RGPSelectedChange(ByVal sender As Object, ByVal e As EventArgs)

        Dim rgrp As DevExpress.XtraEditors.RadioGroup = DirectCast(sender, DevExpress.XtraEditors.RadioGroup)
        If rgrp.SelectedIndex = 0 Then
            rgrp.BackColor = Color.LimeGreen
        Else
            If rgrp.SelectedIndex = 1 Then
                rgrp.BackColor = Color.Red
            Else
                rgrp.BackColor = Color.YellowGreen
            End If
        End If

    End Sub
    Private Sub CheckBoxOnClick(ByVal sender As Object, ByVal e As EventArgs)

        Dim cb As CheckBox = DirectCast(sender, CheckBox)
        If cb.Checked Then
            cb.BackColor = Color.LimeGreen
        Else
            cb.BackColor = Color.Red
        End If

    End Sub 

    Public Sub CargaMotivos(ByVal ds As DataSet)
        LabelControl6.Visible = True
        LabelControl5.Visible = True
        Dim rgp As New DevExpress.XtraEditors.RadioGroup
        Dim lblPunto As Label
        Dim loc_x, loc_y, cont_check As Int32
        Dim _renglones As Int16 = 10
        Panel1.Controls.Clear()
        Dim ComboboxOpciones As New ComboBox
        Dim texteditDescripcion As New DevExpress.XtraEditors.TextEdit
        Try

            loc_x = 15
            loc_y = 25
            cont_check = 1

            For i = 0 To ds.Tables(0).Rows.Count - 1
                rgp = New DevExpress.XtraEditors.RadioGroup
                lblPunto = New Label

                lblPunto.AccessibleName = ds.Tables(0).Rows(i)("Secuencia").ToString.Trim
                lblPunto.Text = ds.Tables(0).Rows(i)("Secuencia").ToString.Trim & " - " & ds.Tables(0).Rows(i)("Punto").ToString.Trim
                lblPunto.Font = New Font("Tahoma", 14)
                lblPunto.Width = 430
                lblPunto.Height = 39

                Dim Item1 As New DevExpress.XtraEditors.Controls.RadioGroupItem
                Item1.Description = "OK"
                Item1.Value = "OK"
                Dim item2 As New DevExpress.XtraEditors.Controls.RadioGroupItem
                item2.Description = "NG"
                item2.Value = "NG"
                Dim item3 As New DevExpress.XtraEditors.Controls.RadioGroupItem
                item3.Description = "N/A"
                item3.Value = "NA"

                rgp.Name = ds.Tables(0).Rows(i)("Secuencia").ToString.Trim
                rgp.Font = New Font("Tahoma", 15)
                rgp.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder
                rgp.BackColor = Color.LimeGreen
                rgp.Properties.Columns = 9
                rgp.Properties.Items.Add(Item1)
                rgp.Properties.Items.Add(item2)
                rgp.Properties.Items.Add(item3)
                rgp.Width = 250
                rgp.Height = 39
                rgp.SelectedIndex = 0

                'sql = "select * from   Checklist_dtl2 where area = '" & lbl_area.Text & "' and estacion = '" & te_mq.Text.Trim & "' and punto = '" & ds.Tables(0).Rows(i)("Secuencia").ToString.Trim & "' and fecha <  getdate() and estatus  =0"
                'If ConsultaDato(sql) <> "" Then
                '    lblPend.Visible = True
                '    lblPunto.Text = ds.Tables(0).Rows(i)("Secuencia").ToString.Trim & " - *" & ds.Tables(0).Rows(i)("Punto").ToString.Trim
                '    rgp.AccessibleName = "*" & ds.Tables(0).Rows(i)("Rango").ToString.Trim
                '    rgp.SelectedIndex = 2
                '    rgp.BackColor = Color.Red
                'Else
                '    rgp.AccessibleName = ds.Tables(0).Rows(i)("Rango").ToString.Trim
                '    rgp.SelectedIndex = 0
                'End If

                ComboboxOpciones = New ComboBox
                Carga_Combo(ComboboxOpciones, " select '' Departamento union all select Departamento from ERP_AAIDS_Checklist_departamentos_mst order by Departamento")
                ComboboxOpciones.Width = 160
                ComboboxOpciones.Height = 40
                ComboboxOpciones.Font = New Font("Arial", 15)
                ComboboxOpciones.AccessibleName = ds.Tables(0).Rows(i)("Secuencia").ToString.Trim

                ComboboxOpciones.Location = New Point(loc_x + 690, loc_y)

                texteditDescripcion = New DevExpress.XtraEditors.TextEdit
                texteditDescripcion.Width = 250
                texteditDescripcion.Height = 40
                texteditDescripcion.Font = New Font("Arial", 15)
                texteditDescripcion.AccessibleName = ds.Tables(0).Rows(i)("Secuencia").ToString.Trim

                texteditDescripcion.Location = New Point(loc_x + 860, loc_y)


                AddHandler rgp.SelectedIndexChanged, AddressOf RGPSelectedChange
                lblPunto.Location = New Point(loc_x, loc_y)
                rgp.Location = New Point(loc_x + 430, loc_y)

                Panel1.Controls.Add(texteditDescripcion)
                Panel1.Controls.Add(ComboboxOpciones)
                Panel1.Controls.Add(lblPunto)
                Panel1.Controls.Add(rgp)
                loc_y += 40
                cont_check += 1
                'If cont_check > _renglones Then
                '    loc_x += 710
                '    loc_y = 40
                '    cont_check = 1
                'End If
            Next i
        Catch ex As Exception
            MessageBox.Show(ex.Message, "SAPC", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Public Sub CargaPuntos(ByVal ds As DataSet)

        Dim Label As New Label
        Dim loc_x, loc_y, cont_check As Int32
        Dim _renglones As Int16 = 10
        Panel1.Controls.Clear()
        LabelControl6.Visible = False
        LabelControl5.Visible = False
        Try
            btn_notrabaja.Visible = False
            loc_x = 30
            loc_y = 20
            cont_check = 1

            For i = 0 To ds.Tables(0).Rows.Count - 1
                Label = New Label
                Label.Text = ds.Tables(0).Rows(i)("Secuencia").ToString.Trim & " - " & ds.Tables(0).Rows(i)("Punto").ToString & ": " & ds.Tables(0).Rows(i)("Estatus").ToString.Trim
                Label.Font = New Font("Tahoma", 15)
                Label.Width = 500
                Label.Height = 39

                If Label.Text.Contains(": NO") Then
                    Label.BackColor = Color.Teal
                    Label.Text = "No Trabajo"
                    Label.Location = New Point(loc_x, loc_y)
                    Panel1.Controls.Add(Label)
                    Exit For

                Else

                    If Label.Text.Contains(": OK") Then
                        Label.BackColor = Color.LimeGreen
                    Else
                        If Label.Text.Contains(": NG") Then
                            If ds.Tables(0).Rows(i)("Rango").ToString = 0 Then
                                Label.BackColor = Color.Yellow
                            Else
                                Label.BackColor = Color.Red
                            End If
                        Else
                            If Label.Text.Contains(": NA") Then
                                Label.BackColor = Color.YellowGreen
                            Else
                                Label.BackColor = Color.DodgerBlue
                                Label.ForeColor = Color.White
                            End If
                        End If
                    End If
                End If


                Label.Location = New Point(loc_x, loc_y)
                Panel1.Controls.Add(Label)
                loc_y += 40
                cont_check += 1
               
            Next i
        Catch ex As Exception
            MessageBox.Show(ex.Message, "SAPC", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub


    Public Sub CargaMotivosOLD(ByVal ds As DataSet)

        Dim check_box As New CheckBox
        Dim loc_x, loc_y, cont_check As Int32
        Dim _renglones As Int16 = 10
        Panel1.Controls.Clear()
        Try

            loc_x = 30
            loc_y = 40
            cont_check = 1

            For i = 0 To ds.Tables(0).Rows.Count - 1
                check_box = New CheckBox
                check_box.Text = ds.Tables(0).Rows(i)("Secuencia").ToString.Trim & " - " & ds.Tables(0).Rows(i)("Punto").ToString.Trim
                check_box.Width = 500
                check_box.Height = 39
                check_box.Font = New Font("Arial", 17)
                check_box.AccessibleName = ds.Tables(0).Rows(i)("Rango").ToString.Trim
                check_box.Checked = True

                check_box.BackColor = Color.LimeGreen
                AddHandler check_box.Click, AddressOf CheckBoxOnClick
                check_box.Location = New Point(loc_x, loc_y)
                Panel1.Controls.Add(check_box)
                loc_y += 40
                cont_check += 1
                'If cont_check > _renglones Then
                '    loc_x += 510
                '    loc_y = 40
                '    cont_check = 1
                'End If
            Next i
        Catch ex As Exception
            MessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Public Sub CargaPuntosOLD(ByVal ds As DataSet)

        Dim Label As New Label
        Dim loc_x, loc_y, cont_check As Int32
        Dim _renglones As Int16 = 10
        Panel1.Controls.Clear()
        Try

            loc_x = 30
            loc_y = 20
            cont_check = 1

            For i = 0 To ds.Tables(0).Rows.Count - 1
                Label = New Label
                Label.Text = ds.Tables(0).Rows(i)("Secuencia").ToString.Trim & " - " & ds.Tables(0).Rows(i)("Punto").ToString & ": " & ds.Tables(0).Rows(i)("Estatus").ToString.Trim
                Label.Width = 500
                Label.Height = 39

                If Label.Text.Contains(": OK") Then
                    Label.BackColor = Color.LimeGreen
                Else
                    If Label.Text.Contains(": NG") Then
                        If ds.Tables(0).Rows(i)("Rango").ToString = 0 Then
                            Label.BackColor = Color.Yellow
                        Else
                            Label.BackColor = Color.Red
                        End If
                    Else
                        Label.BackColor = Color.MediumBlue
                        Label.ForeColor = Color.White
                    End If
                End If

                Label.Font = New Font("Arial", 17)
                Label.Location = New Point(loc_x, loc_y)
                Panel1.Controls.Add(Label)
                loc_y += 40
                cont_check += 1
                If cont_check > _renglones Then
                    loc_x += 510
                    loc_y = 20
                    cont_check = 1
                End If
            Next i
        Catch ex As Exception
            MessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub


    Private Sub aaids_monitor_puntos_checklist_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Dim ds As DataSet
        Dim miliseg As Integer
        Try

            If _RevisionActual = 1 Then
                Panel2.Visible = False
            Else
                Timer1.Enabled = True
                If _RevisionActual = 2 Then
                    lbl_norev.Text = "2a Revision"
                Else
                    lbl_norev.Text = "3a Revision"
                End If
            End If
            te_revision.Text = _RevisionActual

            fechaServer = Consulta_Dato("select getdate()", conexionERP)
            miliseg = Consulta_Dato("Select valor from ERP_AAIDS_SETTINGS where parametro = 'ResetTimer'", conexionERP)
            lbl_fecha.Text = fechaServer.ToShortDateString
            te_revision.Text = "1"
            lbl_area.Text = _var_monitor_line
            Timer1.Interval = miliseg
            Timer1.Enabled = True
            If Tipo Then
                ' Panel2.Visible = False

                te_mq.Text = _EstacionReg
                te_mq.Enabled = False
                ds = fx_asistencia.CargaPuntosRegistrados(_EstacionReg, _FechaReg, _TUrnoReg)
                SimpleButton1.Visible = False
                If ds.Tables(0).Rows.Count > 0 Then
                    CargaPuntos(ds)
                    Timer1.Enabled = False
                End If

            Else
                'Panel2.Visible = True
                te_mq.Enabled = True


                ds = fx_asistencia.CargaListadoPuntos(_var_monitor_line)
                If ds.Tables(0).Rows.Count > 0 Then
                    CargaMotivos(ds)
                    Timer1.Enabled = False
                End If
                fx_asistencia.ConsultaNombreEstacion(NoReloj, NombreOperador, Estacion)
                If Not Estacion.Trim = "" Then
                    te_mq.Text = Estacion.Trim
                    VALIDAESTACION(1)
                    SimpleButton1.Focus()
                End If
                te_mq.Focus()
            End If



        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub te_mq_KeyPress(ByVal sender As System.Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles te_mq.KeyPress
        If e.KeyChar = Chr(13) Then
            VALIDAESTACION(1)
        End If
    End Sub
    Private Sub VALIDAESTACION(ByVal TIPO As Int16)
        DIM TIPO_CHECKLIST AS STRING
        TIPO_CHECKLIST = fx_asistencia.ExisteEstacionChecklist(te_mq.Text.Trim) 
        If TIPO_CHECKLIST ="" Then
            MessageBox.Show("No existe checklist de esta estacion " & te_mq.Text, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            te_mq.Text = ""
        Else
            If TIPO = 1 Then
                Dim ds As DataSet
                ds = fx_asistencia.CargaListadoPuntos(TIPO_CHECKLIST)
                If ds.Tables(0).Rows.Count > 0 Then
                    
            Timer1.Enabled = false
                    CargaMotivos(ds)
                End If
            End If

            SimpleButton1.Focus()
        End If
    End Sub

    Public Function DeterminaTurnoChecklist() As String
        Dim turno_aux As String
        Dim sql As String

        sql = "select case when getdate() between convert(char(15), getdate(), 101) + ' 06:30' and convert(char(15), getdate(), 101) + '16:40' then 1 else 2 end"
        turno_aux = Consulta_Dato(sql, conexionERP)

        DeterminaTurnoChecklist = turno_aux
    End Function

    Public Function ExistePuntoCapturado(ByVal estacion As String, ByVal fecha As DateTime, ByVal turno As String, ByVal punto As Int16, ByVal area As String, ByVal revision As String)
        Dim sql As String


        Try
            sql = " SELECT * FROM ERP_AAIDS_Checklist_dtl " & _
                 "  where convert(varchar(10),fecha,101 ) ='" & fecha.ToShortDateString & "' AND REVISION ='" & te_revision.Text & "' and punto ='" & punto & "' and area ='" & area & "' and estacion ='" & estacion & "' and turno ='" & turno & "' and revision = '" & revision & "'"
            Return Existe_Dato(sql, conexionERP)


        Catch ex As Exception
            Throw New Exception(ex.Message)
        End Try
    End Function

    Public Sub EliminaPtoChecklist(ByVal estacion As String, ByVal fecha As DateTime, ByVal turno As String, ByVal punto As Int16, ByVal area As String, ByVal revision As String)
        Dim sql As String


        Try
            sql = "delete from  dbo.ERP_AAIDS_Checklist_dtl  " & _
                "  where convert(varchar(10),fecha,101 ) ='" & fecha.ToShortDateString & "' and punto ='" & punto & "' and area ='" & area & "' and estacion ='" & estacion & "' and turno ='" & turno & "' and revision = '" & revision & "'"
            Executa_Query(sql, conexionERP)

        Catch ex As Exception
            Throw New Exception(ex.Message)
        End Try
    End Sub

    Private Sub SimpleButton1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles SimpleButton1.Click

        'Try
        '    If Panel1.Controls.Count = 0 Then
        '        Exit Sub
        '    End If

        '    Dim bandera As Boolean = False
        '    VALIDAESTACION(0)
        '    Dim punto, rango As String

        '    Dim ctrl As Control = Nothing
        '    If te_mq.Text = "" Then
        '        te_mq.Focus()
        '        MessageBox.Show("Escanee la MQ", "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        '        Exit Sub
        '    End If
        '    If fx_asistencia.ValidaChecklistDuplicado(te_mq.Text, Now.ToShortDateString, te_revision.Text) Then
        '        MessageBox.Show("Ya se habia capturado el checklist de esta estacion", "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        '        Close()
        '        Exit Sub
        '    End If
        '    Dim TipoChecklist As String


        '    For Each ctrl In Panel1.Controls
        '        If TypeOf (ctrl) Is CheckBox Then
        '            Dim check As CheckBox = TryCast(ctrl, CheckBox)
        '            punto = check.Text.Split(" - ")(0)
        '            If Not check.Checked Then
        '                rango = check.AccessibleName
        '                If te_revision.Text > 1 Then
        '                    If Not ExistePuntoCapturado(te_mq.Text.Trim, _FechaReg, DeterminaTurnoChecklist, punto, lbl_area.Text, te_revision.Text) Then
        '                        sql = "INSERT INTO    ERP_AAIDS_Checklist_dtl  values (getdate(),'" & DeterminaTurnoChecklist() & "','" & NoReloj & "','" & NombreOperador.Trim & "','" & lbl_area.Text & _
        '                                                     "','" & te_mq.Text.Trim & "','" & punto & "','" & rango & "','','',0,0,'',NULL,NULL,0,NULL,'" & te_revision.Text & "',0,NULL)"
        '                        Executa_Query(sql, conexionERP)
        '                    End If
        '                Else
        '                    sql = "INSERT INTO    ERP_AAIDS_Checklist_dtl  values (getdate(),'" & DeterminaTurnoChecklist() & "','" & NoReloj & "','" & NombreOperador.Trim & "','" & lbl_area.Text & _
        '                                              "','" & te_mq.Text.Trim & "','" & punto & "','" & rango & "','','',0,0,'',NULL,NULL,0,NULL,'" & te_revision.Text & "',0,NULL)"
        '                    Executa_Query(sql, conexionERP)
        '                End If
        '                bandera = True
        '            Else
        '                If te_revision.Text = "1" Then
        '                    If ExistePuntoCapturado(te_mq.Text.Trim, fechaServer, DeterminaTurnoChecklist, punto, lbl_area.Text, te_revision.Text) Then
        '                        EliminaPtoChecklist(te_mq.Text.Trim, fechaServer, DeterminaTurnoChecklist, punto, lbl_area.Text, "1")
        '                    End If
        '                End If

        '            End If
        '        End If
        '    Next
        '    If bandera = False Then
        '        sql = "INSERT INTO    ERP_AAIDS_Checklist_dtl  values (getdate(),'" & DeterminaTurnoChecklist() & "','" & NoReloj & "','" & NombreOperador.Trim & "','" & lbl_area.Text & _
        '                    "','" & te_mq.Text.Trim & "','1','0','','',3,0,'',NULL,NULL,0,NULL,'" & te_revision.Text & "',0,NULL)"
        '        Executa_Query(sql, conexionERP)
        '    End If

        '    Close()
        'Catch ex As Exception
        '    MessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        'End Try
        Dim EsPasado, titular, DptoSel, DescripcionSel, DescrPunto As String
        Try
            Dim bandera As Boolean = False
            If Panel1.Controls.Count = 0 Then
                Exit Sub
            End If
            VALIDAESTACION(0)
            Dim punto, rango As String

            Dim ctrl As Control = Nothing
            If te_mq.Text = "" Then
                te_mq.Focus()
                MessageBox.Show("Escanee la MQ", "SAPC", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Exit Sub
            End If

            If te_mq.Text = "" Then
                te_mq.Focus()
                MessageBox.Show("Escanee la MQ", "SAPC", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Exit Sub
            End If

            If fx_asistencia.ValidaChecklistDuplicado(te_mq.Text, Now.ToShortDateString, te_revision.Text, _TUrnoReg) Then
                MessageBox.Show("Ya se habia capturado el checklist de esta MQ", "SAPC", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Close()
                Exit Sub
            End If

           
            DescripcionSel = ""
            DptoSel = ""


            For Each ctrl In Panel1.Controls
                If TypeOf (ctrl) Is DevExpress.XtraEditors.RadioGroup Then
                    Dim rgs As DevExpress.XtraEditors.RadioGroup = TryCast(ctrl, DevExpress.XtraEditors.RadioGroup)

                    punto = rgs.Name
                    'If rgs.AccessibleName.ToString.StartsWith("*") Then
                    '    rango = rgs.AccessibleName
                    '    rango = rango.Replace("*", "")
                    '    If rgs.SelectedIndex = 1 Then
                    '        EsPasado = "0"
                    '    Else
                    '        EsPasado = "-3"
                    '    End If

                    'Else
                    '    rango = rgs.AccessibleName
                    '    EsPasado = "0"
                    'End If

                    For Each ctrllbl In Panel1.Controls
                        If TypeOf (ctrllbl) Is Label Then
                            Dim cbx As Label = TryCast(ctrllbl, Label)
                            If cbx.AccessibleName = punto Then
                                DescrPunto = cbx.Text.Split("-")(1)
                                Exit For
                            End If
                        End If
                    Next

                    Select Case rgs.SelectedIndex
                        Case 0  'ok
                            If te_revision.Text = "1" Then
                               
                            End If
                        Case 1  'ng

                            For Each ctrlcb In Panel1.Controls
                                If TypeOf (ctrlcb) Is ComboBox Then
                                    Dim cbx As ComboBox = TryCast(ctrlcb, ComboBox)
                                    If cbx.AccessibleName = punto Then
                                        DptoSel = cbx.Text
                                        Exit For
                                    End If
                                End If
                            Next

                            For Each ctltbx In Panel1.Controls
                                If TypeOf (ctltbx) Is DevExpress.XtraEditors.TextEdit Then
                                    Dim tbx As DevExpress.XtraEditors.TextEdit = TryCast(ctltbx, DevExpress.XtraEditors.TextEdit)
                                    If tbx.AccessibleName = punto Then
                                        DescripcionSel = tbx.Text
                                        Exit For
                                    End If
                                End If
                            Next

                            bandera = True
                            If te_revision.Text > 1 Then
                                If Not ExistePuntoCapturado(te_mq.Text.Trim, _FechaReg, DeterminaTurnoChecklist, punto, lbl_area.Text, te_revision.Text) Then
                                    sql = "INSERT INTO    ERP_AAIDS_Checklist_dtl  values (getdate(),'" & DeterminaTurnoChecklist() & "','" & NoReloj & "','" & NombreOperador.Trim & "','" & lbl_area.Text & _
                                                           "','" & te_mq.Text.Trim & "','" & punto & "','" & rango & "','" & DescripcionSel & "','" & DptoSel & "',0,0,'',NULL,NULL,0,NULL,'" & te_revision.Text & "',0,NULL)"
                                     
                                        Executa_Query(sql, conexionERP)
                                End If
                            Else
                                sql = "INSERT INTO    ERP_AAIDS_Checklist_dtl  values (getdate(),'" & DeterminaTurnoChecklist() & "','" & NoReloj & "','" & NombreOperador.Trim & "','" & lbl_area.Text & _
                                                            "','" & te_mq.Text.Trim & "','" & punto & "','" & rango & "','" & DescripcionSel & "','" & DptoSel & "',0,0,'',NULL,NULL,0,NULL,'" & te_revision.Text & "',0,NULL)"
                                Executa_Query(sql, conexionERP)
                            End If
                        Case 2  'na
                            If te_revision.Text = "1" Then
                                If ExistePuntoCapturado(te_mq.Text.Trim, _FechaReg, DeterminaTurnoChecklist, punto, lbl_area.Text, te_revision.Text) Then
                                    fx_asistencia.EliminaPtoChecklist(te_mq.Text.Trim, _FechaReg, DeterminaTurnoChecklist, punto, "", lbl_area.Text, te_revision.Text)

                                End If
                                
                                sql = "INSERT INTO    ERP_AAIDS_Checklist_dtl  values (getdate(),'" & DeterminaTurnoChecklist() & "','" & NoReloj & "','" & NombreOperador.Trim & "','" & lbl_area.Text & _
                                                            "','" & te_mq.Text.Trim & "','" & punto & "','" & rango & "','','',-5,0,'',NULL,NULL,0,NULL,'" & te_revision.Text & "',0,NULL)"
                                Executa_Query(sql, conexionERP)

                            End If
                    End Select


                End If
            Next

          
            If bandera = False Then
                sql = "INSERT INTO    ERP_AAIDS_Checklist_dtl  values (getdate(),'" & DeterminaTurnoChecklist() & "','" & NoReloj & "','" & NombreOperador.Trim & "','" & lbl_area.Text & _
                            "','" & te_mq.Text.Trim & "','1','0','','',3,0,'',NULL,NULL,0,NULL,'" & te_revision.Text & "',0,NULL)"
                Executa_Query(sql, conexionERP)
            End If

            Close()
        Catch ex As Exception
            MessageBox.Show(ex.Message, "SAPC", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub te_asistencia_KeyPress(ByVal sender As System.Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles te_asistencia.KeyPress
         Try
            If e.KeyChar = Chr(13) Then
                If fx_asistencia.ConsultaClaveRevisiones(te_asistencia.Text, NombreOperador, te_revision.Text, NoReloj) Then
                    te_asistencia.Text = ""
                    te_revision.Text = _RevisionActual
                    Panel2.Visible = False
                    te_mq.Focus()
                Else
                    MessageBox.Show("Usuario incorrecto", "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    te_asistencia.Text = ""
                End If
            End If

        Catch ex As Exception
            MessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)

        End Try
    End Sub

    Private Sub te_mq_Leave(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles te_mq.Leave

    End Sub


    Private Sub Timer1_Tick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Timer1.Tick
        te_mq.Text = ""
    End Sub

    Private Sub aaids_monitor_puntos_checklist_FormClosed(ByVal sender As System.Object, ByVal e As System.Windows.Forms.FormClosedEventArgs) Handles MyBase.FormClosed
        Timer1.Enabled = False
    End Sub

    Private Sub btn_notrabaja_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_notrabaja.Click
        Dim bandera As Boolean = False
        Dim titular As String

        Try
            If Panel1.Controls.Count = 0 Then
                Exit Sub
            End If
            VALIDAESTACION(0)

            If te_mq.Text = "" Then
                te_mq.Focus()
                MessageBox.Show("Escanee la estacion", "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Exit Sub
            End If
            If fx_asistencia.ValidaChecklistDuplicado(te_mq.Text, Now.ToShortDateString, te_revision.Text, DeterminaTurnoChecklist) Then
                MessageBox.Show("Ya se habia capturado el checklist de esta estacion", "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Close()
                Exit Sub
            End If

            sql = "INSERT INTO    ERP_AAIDS_Checklist_dtl  values (getdate(),'" & DeterminaTurnoChecklist() & "','" & NoReloj & "','" & NombreOperador.Trim & "','" & lbl_area.Text & _
                           "','" & te_mq.Text.Trim & "','1','0','','',-10,0,'',NULL,NULL,0,NULL,'" & te_revision.Text & "',0,NULL)"

            Executa_Query(sql, conexionERP)


            Close()
        Catch ex As Exception
            MessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub
End Class