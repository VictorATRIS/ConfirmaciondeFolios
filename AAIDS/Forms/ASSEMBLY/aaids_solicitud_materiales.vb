Public Class aaids_solicitud_materiales
    Dim sql As String

    Private Sub ConsultarSolicitudes(LINEA AS STRING)
        Dim ds As DataSet
        Try
            LINEA = LINEA.Split("-")(0)
            sql = "select  Linea,Estacion, Tipo, Codigo, NoParte, Descripcion, convert(varchar(16), FechaSolicitud,120) FechaSolicitud from [ERP_MAT_ENS_SOLICITUDES_DTL] where linea like '" & LINEA & "%' and  FechaEntrega is null"
            ds = Consulta_Datos(sql, conexionERP)
            gc_rpt.DataSource = ds.Tables(0)
            gv_rpt.columns("Linea").visible = false
            gv_rpt.BestFitColumns()
        Catch ex As Exception
            Throw New Exception(ex.Message)
        End Try
    End Sub

    Private Sub CargaLineas()
        Dim ds As DataSet
        Try
            sql = "select DISTINCT rtrim(Linea) +'-'+ name Linea from [ERP_MAT_ENS_SOLICITUDES_mst] A LEFT JOIN ERP_CTRL_XREF_AAIDS B ON A.LINEA = B.LINE_GACS "
            ds = Consulta_Datos(sql, conexionERP)

            lu_linea.Properties.DataSource = ds.Tables(0)
            lu_linea.Properties.DisplayMember = "Linea"
            lu_linea.Properties.ValueMember = "Linea"
        Catch ex As Exception
            Throw New Exception(ex.Message)
        End Try
    End Sub

    Private Sub CargaMateriales(ByVal Linea As String, estacion as string)
        Dim ds As DataSet
        Try
            Linea = Linea.Split("-")(0)
 sql = "select    Tipo, Codigo, NoParte, Descripcion  from [ERP_MAT_ENS_SOLICITUDES_mst]  where linea = '" & linea & "' and estacion  = '" & estacion & "'  "
            ds = Consulta_Datos(sql, conexionERP)

            lu_circuito.Properties.DataSource = ds.Tables(0)
            lu_circuito.Properties.DisplayMember = "Codigo"
            lu_circuito.Properties.ValueMember = "Codigo"
        Catch ex As Exception
            Throw New Exception(ex.Message)
        End Try
    End Sub

      Private Sub CargaEstaciones(ByVal Linea As String)
        Dim ds As DataSet
        Try
             LINEA = LINEA.Split("-")(0)

            sql = "select   distinct Estacion  from [ERP_MAT_ENS_SOLICITUDES_mst] where linea = '" & linea & "'  "
            ds = Consulta_Datos(sql, conexionERP)

            lu_estacion.Properties.DataSource = ds.Tables(0)
            lu_estacion.Properties.DisplayMember = "Estacion"
            lu_estacion.Properties.ValueMember = "Estacion"
        Catch ex As Exception
            Throw New Exception(ex.Message)
        End Try
    End Sub


    Private Sub aaids_solicitud_materiales_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Try
            ConsultarSolicitudes("%")
            CargaLineas()
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    
     
    Private Sub TB_reloj_KeyPress(ByVal sender As System.Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles TB_reloj.KeyPress
        If e.KeyChar = Chr(27) Then
            lbl_nombre.Text = ""
            btn_Aceptar.Enabled = False
            TB_reloj.Text = ""
            lu_circuito.EditValue = ""
        End If
        If e.KeyChar = Chr(13) Then
            Try
                Dim NoReloj As Int64
                TB_reloj.Text = TB_reloj.Text.ToUpper.Replace("A", "")
                NoReloj = Convert.ToInt64(TB_reloj.Text)
                TB_reloj.Text = NoReloj
                sql = "select prettyname from erp_aaids_colabora where cb_codigo = '" & TB_reloj.Text & "'"

                lbl_nombre.Text = Consulta_Dato(sql, conexionERP)
                If lbl_nombre.Text.Trim = "" Then
                    TB_reloj.Text = ""
                    DevExpress.XtraEditors.XtraMessageBox.Show("No reloj incorrecto, favor de verificar", "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Else
                    btn_Aceptar.Enabled = True
                    btn_entregar.Enabled = True
                End If
            Catch ex As Exception
                DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End If
    End Sub

    Private Sub SimpleButton1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles SimpleButton1.Click
        TB_reloj.Text = ""
        lbl_nombre.Text = ""
        btn_entregar.Enabled = False



        btn_Aceptar.Enabled = False
        ConsultarSolicitudes(lu_linea.text)
    End Sub

    Private Sub lu_linea_EditValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles lu_linea.EditValueChanged
        Try
            If lu_linea.Text <> "" Then
                ConsultarSolicitudes(lu_linea.text)
                Cargaestaciones(lu_linea.Text)
            End If
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btn_Aceptar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_Aceptar.Click
        Try
            If lbl_nombre.Text <> "" Then
                If lu_linea.Text <> "" Then
                    If lu_circuito.Text <> "" Then

                        sql = "select * from ERP_MAT_ENS_SOLICITUDES_DTL where codigo = '" & lu_circuito.Text.Trim & "' and noparte = '" & lbl_noparte.Text.Trim & "' and linea = '" & lu_linea.Text.Trim & "' and fechaentrega is null "
                        If Existe_Dato(sql, conexionERP) Then
                            DevExpress.XtraEditors.XtraMessageBox.Show("Solicitud ya se habia realizado.", "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                            Exit Sub
                        End If

                        sql = "insert into ERP_MAT_ENS_SOLICITUDES_DTL values ('" & lu_linea.Text.Trim & "','" & LU_ESTACION.TEXT.TRIM & "','" & lbl_tipo.Text & "','" & lu_circuito.Text.Trim & "','" & lbl_noparte.Text & "','" & lbl_desc.Text & "','" & lbl_nombre.Text & "',getdate(),'', NULL ) "
                        Executa_Query(sql, conexionERP)
                        DevExpress.XtraEditors.XtraMessageBox.Show("Solicitud realizada.", "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Information)

                        ConsultarSolicitudes(lu_linea.text)
                        SimpleButton1_Click(Nothing, Nothing)
                    End If
                End If
            End If


        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub lu_circuito_EditValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles lu_circuito.EditValueChanged
        Try

            Dim editor As DevExpress.XtraEditors.LookUpEdit = CType(sender, DevExpress.XtraEditors.LookUpEdit)
            Dim row As DataRowView = CType(editor.Properties.GetDataSourceRowByKeyValue(editor.EditValue), DataRowView)

            Dim tipo As Object = row("Tipo")
            Dim np As Object = row("NoParte")
            Dim desc As Object = row("Descripcion")

            lbl_tipo.Text = tipo
            lbl_noparte.Text = np
            lbl_desc.Text = desc 
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub gv_rpt_DoubleClick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles gv_rpt.DoubleClick
        Dim rng As Int32
        Try
            rng = gv_rpt.FocusedRowHandle

            lu_linea.editvalue = gv_rpt.GetRowCellValue(rng, "Linea").ToString
            lu_estacion.EditValue = gv_rpt.GetRowCellValue(rng, "Estacion").ToString
            threading.thread.sleep(100)
            lu_circuito.text = gv_rpt.GetRowCellValue(rng, "Codigo").ToString.trim
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btn_entregar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_entregar.Click
        Try
            If lbl_nombre.Text <> "" Then
                If lu_linea.Text <> "" Then
                    If lu_circuito.Text <> "" Then
                        If DevExpress.XtraEditors.XtraMessageBox.Show("Desea registrar que se entrego el material?", "AAIDS", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = Windows.Forms.DialogResult.Yes Then
                            sql = "update ERP_MAT_ENS_SOLICITUDES_DTL set usuarioentrega = '" & lbl_nombre.Text & "', fechaentrega = getdate() where codigo = '" & lu_circuito.Text.Trim & "'   and linea = '" & lu_linea.Text.Trim & "' and fechaentrega is null "
                            Executa_Query(sql, conexionERP)

                            ConsultarSolicitudes(lu_linea.text)
                            SimpleButton1_Click(Nothing, Nothing) 
                        End If


                    End If
                End If
            End If


        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub lu_estacion_EditValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles lu_estacion.EditValueChanged
        Try
            If lu_linea.Text <> "" Then
                Cargamateriales (lu_linea.Text, lu_Estacion.text)
            End If
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub
End Class