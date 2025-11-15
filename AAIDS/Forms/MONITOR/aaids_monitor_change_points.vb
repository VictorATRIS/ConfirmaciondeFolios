Public Class aaids_monitor_change_points
    Dim _Cod_Linea_Sel, sql As String
    Dim Fecha_hoy As DateTime
    Dim Station, _Turno As String

    Sub New(ByVal Estacion As String, ByVal LineaSel As String)

        InitializeComponent() 'es necesario que lleve esta linea
        Station = Estacion
        _Cod_Linea_Sel = LineaSel
    End Sub


    Private Sub Carga_Foto(ByRef cb_codigo As String)
        Try
            sql = "select im_blob from erp_aaids_imagen where im_blob is not null and cb_codigo='" & cb_codigo & "'"
            Dim bits As Byte() = Consulta_Foto(sql, conexionERP)
            If bits Is Nothing Then
                pb_foto.Image = Nothing
            Else
                Dim memorybits As New System.IO.MemoryStream(bits)
                Dim bitmap As New Bitmap(memorybits)
                pb_foto.Image = bitmap
                pb_foto.SizeMode = PictureBoxSizeMode.Zoom
            End If
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub Datos_Operador()
        Dim ds As DataSet
        sql = "select A.*, B.ID_CERTIF from ERP_AAIDS_OPERATORS A LEFT JOIN ERP_AAIDS_STATIONS B ON A.STATION = B.STATION " & _
        "where Operator_no = '" & _var_monitor_ChangeP & "' and line  = '" & _Cod_Linea_Sel & "' and A.STATION = '" & Station & "' "

        ds = Consulta_Datos(sql, conexionERP)
        If ds.Tables(0).Rows.Count > 0 Then
            lbl_Estacion.Text = ds.Tables(0).Rows(0)("Station")
            Lbl_nombre.Text = ds.Tables(0).Rows(0)("Operator_nm")
            lbl_idCertif.Text = ds.Tables(0).Rows(0)("ID_CERTIF").ToString 'ID_CERTIF
        Else
            Close()
        End If
    End Sub

    Private Function Punto_Cambio_Valido(ByVal noReloj) As Boolean
        Dim ds As DataSet
        sql = "select Prettyname from   ERP_AAIDS_colabora where cb_codigo = '" & noReloj & "'"
        ds = Consulta_Datos(sql, conexionERP)

        If ds.Tables(0).Rows.Count > 0 Then 'si existe en la tabla
            lbl_nNombre.Text = ds.Tables(0).Rows(0)("Prettyname")
            lbl_nEstacion.Text = lbl_Estacion.Text

            Carga_Foto(noReloj) 'consulta la foto del operador para verificar

            Valida_certificacion(lbl_nEstacion.Text.Trim) 'metodo que valida si la estacion requiere o no certificacion y en caso de que si si el operador tiene la certificacion
            Return True
        Else
            lbl_nNombre.Text = ""
            lbl_nEstacion.Text = lbl_Estacion.Text
            TB_reloj.Text = ""
            pb_foto.Image = Nothing
            Timergafete.Enabled = True
            DevExpress.XtraEditors.XtraMessageBox.Show("Operador no existe en la base de datos. Favor de verificar", "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return False
        End If

    End Function

    Private Sub Valida_certificacion(ByVal Estacion As String)
        'valida que no tenga asistencia en el dia 
        sql = " select * from ERP_AAIDS_ATTEND  where DATE = '" & Fecha_hoy.ToShortDateString & "' and Operator = '" & TB_reloj.Text.Trim & "'"
        If Existe_Dato(sql, conexionERP) Then ' si no ha pasado asistencia hoy
            If DevExpress.XtraEditors.XtraMessageBox.Show("Operador ya tiene asistencia el dia de hoy. Desea eliminar la asistencia anterior para poder realizar el punto de cambio ?", "AAIDS", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = Windows.Forms.DialogResult.Yes Then

                sql = " DELETE FROM  ERP_AAIDS_ATTEND where   " & _
                  " DATE = '" & Fecha_hoy.ToShortDateString & "' and Operator = '" & TB_reloj.Text.Trim & "'" & _
                  " and Operator not in (select Operator_no from ERP_AAIDS_OPERATORS where Station like 'utilit%')"
                Executa_Query(sql, conexionERP)
            Else
                lbl_nNombre.Text = ""
                lbl_nEstacion.Text = lbl_Estacion.Text
                TB_reloj.Text = ""
                pb_foto.Image = Nothing
                btn_Aceptar.Enabled = False
                Timergafete.Enabled = True
                Exit Sub
            End If

        End If


        sql = "select * from ERP_AAIDS_CHANGE_POINTS_CERTIF where operator_no = '" & TB_reloj.Text.Trim & "' and date = '" & Fecha_hoy.ToShortDateString & "'  "
        If Not Existe_Dato(sql, conexionERP) Then 'si es punto de cambio hoy

            If lbl_idCertif.Text = "" Then 'si la estacion no requiere certificacion
                btn_Aceptar.Enabled = True 'es un operador valido

            Else 'entra en esta validacion si la estacion requiere certificacion
                sql = "SP_AAIDS_VALIDA_OPERADOR_CERTIFICADO '" & lbl_idCertif.Text & "', '" & TB_reloj.Text.Trim & "'"
                Dim ds As DataSet
                ds = Consulta_Datos(sql, conexionERP)
                If ds.Tables(0).Rows.Count > 0 Then
                    btn_Aceptar.Enabled = True
                    btn_Aceptar.Focus()
                Else
                    lbl_nNombre.Text = ""
                    lbl_nEstacion.Text = lbl_Estacion.Text
                    TB_reloj.Text = ""
                    pb_foto.Image = Nothing
                    Timergafete.Enabled = True
                    DevExpress.XtraEditors.XtraMessageBox.Show("Operador no esta certificado para esta estacion", "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    btn_Aceptar.Enabled = False
                End If
            End If
        Else
            Dim OperEstacion As String
            sql = "select Operator_no from ERP_AAIDS_OPERATORS where Line = '" & _Cod_Linea_Sel & "' and Shift ='" & DeterminaTurno() & "' and Station = '" & Estacion & "'"
            OperEstacion = Consulta_Dato(sql, conexionERP)

            'sql = "select Operator_ant from ERP_AAIDS_CHANGE_POINTS_CERTIF where line = '" & _Cod_Linea_Sel & "'  and DATE  = '" & _
            'Fecha_hoy.ToShortDateString & "' and Operator_no = '" & TB_reloj.Text & "'"

            'OperEstacionDoble = Consulta_Dato(sql, conexionERP)

            'If (OperEstacion <> OperEstacionDoble) Then

            sql = "select * from ERP_AAIDS_CHANGE_POINTS_CERTIF where Operator_ant = '" & OperEstacion & "' AND  DATE  = '" & _
            Fecha_hoy.ToShortDateString & "' and Operator_no = '" & TB_reloj.Text & "'"

            If Not Existe_Dato(sql, conexionERP) Then
                lbl_nNombre.Text = ""
                lbl_nEstacion.Text = lbl_Estacion.Text
                TB_reloj.Text = ""
                pb_foto.Image = Nothing
                Timergafete.Enabled = True
                DevExpress.XtraEditors.XtraMessageBox.Show("Operador ya esta capturado como punto de cambio el dia de hoy", "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
                btn_Aceptar.Enabled = False
            Else
                If lbl_idCertif.Text = "" Then 'si la estacion no requiere certificacion
                    btn_Aceptar.Enabled = True 'es un operador valido
                    btn_Aceptar.Focus()
                Else 'entra en esta validacion si la estacion requiere certificacion
                    sql = "SP_AAIDS_VALIDA_OPERADOR_CERTIFICADO '" & lbl_idCertif.Text & "', '" & TB_reloj.Text.Trim & "'"
                    Dim ds As DataSet
                    ds = Consulta_Datos(sql, conexionERP)
                    If ds.Tables(0).Rows.Count > 0 Then
                        btn_Aceptar.Enabled = True
                        btn_Aceptar.Focus()
                    Else
                        lbl_nNombre.Text = ""
                        lbl_nEstacion.Text = lbl_Estacion.Text
                        TB_reloj.Text = ""
                        pb_foto.Image = Nothing
                        Timergafete.Enabled = True
                        DevExpress.XtraEditors.XtraMessageBox.Show("Operador no esta certificado para esta estacion", "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
                        btn_Aceptar.Enabled = False
                    End If
                End If
            End If




        End If



    End Sub

    Public Function FormatoGafete(ByVal Noreloj As String) As Int64
        Dim cb_codigo As Int64
        If IsNumeric(Noreloj) Then
            cb_codigo = Noreloj
        Else
            Noreloj = Noreloj.ToUpper.Replace("A", "")
            If IsNumeric(Noreloj) Then
                cb_codigo = Noreloj
            Else
                cb_codigo = -1
            End If
        End If
        Return cb_codigo
    End Function

    Private Sub Consulta_punto_dCambio()
        sql = "select A.*, B.Operator_nm AS Nombre from ERP_AAIDS_CHANGE_POINTS_CERTIF A" & _
        " LEFT JOIN ERP_AAIDS_OPERATORS B ON A.Operator_ant = B.Operator_no AND A.Station = B.Station" & _
         " where A.line = '" & _Cod_Linea_Sel & "' and date = '" & Fecha_hoy.ToShortDateString & "' " & _
         " and A.STATION = '" & Station & "' AND  operator_ant = '" & lbl_Noreloj.Text.Trim & "'"

        Dim dsc As DataSet

        dsc = Consulta_Datos(sql, conexionERP)
        If dsc.Tables(0).Rows.Count > 0 Then
            Dim Mensaje As String
            Mensaje = "Fecha: " & dsc.Tables(0).Rows(0)("Date") & vbCrLf & _
                    "Estacion: " & dsc.Tables(0).Rows(0)("Station") & vbCrLf & _
                    "Operador de titular:   " & dsc.Tables(0).Rows(0)("Operator_ant") & " - " & dsc.Tables(0).Rows(0)("Nombre") & vbCrLf & _
                    "Operador de cambio: " & dsc.Tables(0).Rows(0)("Operator_no") & " - " & dsc.Tables(0).Rows(0)("Operator_nm")
            DevExpress.XtraEditors.XtraMessageBox.Show(Mensaje, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Close()
        End If

    End Sub


    Private Sub aaids_monitor_change_points_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Try

            lbl_Noreloj.Text = _var_monitor_ChangeP
            Fecha_hoy = Consulta_Dato("select getdate()", conexionERP)
             Datos_Operador()
            Consulta_punto_dCambio()
            Timergafete.Enabled = True
            hora1.value = now
            hora2.value = now.addhours(1)

            if now.hour < 6 or  now.hour >16 then
                _turno =2
            else
                if now.hour = 16 and now.minute > 40 then
                    _turno =2
                    else
_turno =1
                End If
                
            End If
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub
     
    Private Sub SimpleButton1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles SimpleButton1.Click
        Close()
    End Sub

    Private Sub btn_Aceptar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_Aceptar.Click
        Dim Turno_Operador As Int16
        Try
            If hora2.Value < hora1.Value Then
                DevExpress.XtraEditors.XtraMessageBox.Show("Favor de confirmar las horas", "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Exit Sub
            End If

            If te_comments.Text = "" Then
                DevExpress.XtraEditors.XtraMessageBox.Show("Capture el comentario", "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                te_comments.Focus()
                Exit Sub
            End If

            If DevExpress.XtraEditors.XtraMessageBox.Show("Desea agregar este operador como punto de cambio para la estacion de: " & _
                                                          lbl_Estacion.Text, "AAIDS", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = Windows.Forms.DialogResult.Yes Then

                If te_ClaveQA.Visible Then
                    'INSERTA REGISTRO DE VALIDACION DE QA
                    sql = "insert into ERP_AAIDS_CHANGE_POINTS_QA_RELEASE values ('" & _Cod_Linea_Sel & "','" & Fecha_hoy.ToShortDateString & "','" & _
                      TB_reloj.Text & "','" & lbl_nNombre.Text & "','" & lbl_Estacion.Text.Trim & "','" & lbl_qa_nombre.Text & "' )"
                    Executa_Query(sql, conexionERP)
                End If
                btn_Aceptar.Enabled = False


                sql = "insert into [ERP_AAIDS_CHANGE_POINTS_TEMP] values ('" & _Cod_Linea_Sel & "','" & lbl_Estacion.Text.Trim & "','" & _Turno & "','" & _
             hora1.Value & "','" & hora2.Value & "','" & lbl_Noreloj.Text & "','" & TB_reloj.Text & "','" & lbl_nNombre.Text & "','" & te_comments.Text & "' )"

                Executa_Query(sql, conexionERP)
                'INSERTA REGISTRO PARA VERIFICACION DE FLECHAS
                sql = "insert into ERP_AAIDS_CHANGE_POINTS_ARROWS_CHK_DTL values ('" & _Cod_Linea_Sel & "','" & lbl_Estacion.Text.Trim & "-tmp','" & _Turno & "','" & _
               Fecha_hoy.ToShortDateString & "','','','','',NULL,'','','',NULL,'','','',NULL)"
                Executa_Query(sql, conexionERP)




                If Fecha_hoy.Hour > 6 And Fecha_hoy.Hour < 17 Then
                    Turno_Operador = 1
                Else
                    Turno_Operador = 2
                End If

                sql = "SELECT * FROM [ERP_AAIDS_STATIONS_CHANGEPOINT_VISUAL] WHERE LINE_C = '" & _Cod_Linea_Sel & "' AND SHIFT = '" & Turno_Operador & "' AND STATION = '" & lbl_Estacion.Text.Trim & "' "
                If Existe_Dato(sql, conexionERP) Then
                    Dim FRMcRITICA As New frm_critica
                    FRMcRITICA._TipoVisualizacion = "PTO_C"
                    FRMcRITICA._Estacion = lbl_Estacion.Text.Trim
                    FRMcRITICA._Turno = Turno_Operador
                    FRMcRITICA.ShowDialog()
                End If


                '  DevExpress.XtraEditors.XtraMessageBox.Show("Informacion almacenada correctamente", "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Close()

            End If

        Catch ex As Exception

            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub TB_reloj_KeyPress(ByVal sender As System.Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles TB_reloj.KeyPress
         Try
            If TB_reloj.Text <> "" Then
                If e.KeyChar = Chr(13) Then
                    Timergafete.Enabled = False
                    TB_reloj.Text = FormatoGafete(TB_reloj.Text)

                    If TB_reloj.Text = "-1" Then
                        DevExpress.XtraEditors.XtraMessageBox.Show("No. de reloj incorrecto", "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
                        TB_reloj.Text = ""
                        Exit Sub
                    End If

                    If Not Punto_Cambio_Valido(TB_reloj.Text) Then
                        Exit Sub
                    End If
                    sql = "SELECT * FROM ERP_AAIDS_ATTEND WHERE DATE > DATEADD(DAY,-21,GETDATE()) AND Operator = '" & TB_reloj.Text.Trim & "' AND STATION LIKE '" & lbl_Estacion.Text.Trim.Substring(0, lbl_Estacion.Text.Trim.Length - 1) & "%'"
                    If Not Existe_Dato(sql, conexionERP) Then
                        sql = "SELECT * FROM ERP_AAIDS_CHANGE_POINTS_CERTIF  WHERE DATE > DATEADD(DAY,-21,GETDATE()) AND Operator_no = '" & TB_reloj.Text.Trim & "' AND STATION LIKE '" & lbl_Estacion.Text.Trim.Substring(0, lbl_Estacion.Text.Trim.Length - 1) & "%'"
                        If Not Existe_Dato(sql, conexionERP) Then
                            DevExpress.XtraEditors.XtraMessageBox.Show("Operador no tiene practica en esta estacion en los ultimos  dias", "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
                            btn_Aceptar.Enabled = False
                            te_ClaveQA.Visible = True
                            lbl_qa.Visible = True
                            te_ClaveQA.Focus()
                            Exit Sub
                        End If
                    End If


                End If
                If e.KeyChar = Chr(27) Then
                    te_ClaveQA.Visible = False
                    lbl_qa.Visible = False
                    TB_reloj.Text = ""
                    lbl_nNombre.Text = ""
                    pb_foto.Image = Nothing
                End If
            End If
        Catch ex As Exception
            TB_reloj.Text = ""
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub te_ClaveQA_KeyPress(ByVal sender As System.Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles te_ClaveQA.KeyPress
         Dim ds As DataSet
        Try
            If e.KeyChar = Chr(13) Then
                If te_ClaveQA.Text.Substring(0, 1) = "0" And te_ClaveQA.Text.ToUpper.Substring(te_ClaveQA.Text.Length - 1, 1) = "A" Then
                    te_ClaveQA.Text = te_ClaveQA.Text.ToUpper().Replace("A", "")
                    te_ClaveQA.Text = Convert.ToInt64(te_ClaveQA.Text)
                End If

                sql = "select * from ERP_AAIDS_USERS where pass = '" & te_ClaveQA.Text.Trim & "' and user_level in( 2,0)"
                ds = Consulta_Datos(sql, conexionERP)
                If ds.Tables(0).Rows.Count > 0 Then
                    lbl_qa_nombre.Text = ds.Tables(0).Rows(0)("User_Name")
                    btn_Aceptar.Enabled = True
                Else
                    DevExpress.XtraEditors.XtraMessageBox.Show("Clave incorrecta", "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    te_ClaveQA.Text = ""
                    lbl_qa_nombre.Text = ""
                End If
            End If

        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub Timergafete_Tick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Timergafete.Tick
        TB_reloj.Text = ""
        te_ClaveQA.Text = ""
    End Sub
End Class