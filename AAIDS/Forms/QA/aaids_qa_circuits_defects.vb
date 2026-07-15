Public Class aaids_qa_circuits_defects
    Dim sql As String
    Dim kanbanSel, tadifSel As String

    Private Sub CargaClasificaciones()
        Dim ds As DataSet
        Try
            sql = "Select Clasification Clasificacion  from ERP_AAIDS_QA_CIRCUITS_DEFECT_CLASIF_MST "

            ds = Consulta_Datos(sql, conexionERP)
            lu_clasif.Properties.DataSource = ds.Tables(0)
            lu_clasif.Properties.DisplayMember = "Clasificacion"
            lu_clasif.Properties.ValueMember = "Clasificacion"

        Catch ex As Exception
            Throw New Exception(ex.Message)
        End Try
    End Sub

    Private Sub ConsultaRegistrosDia(ByVal fecha As DateTime)
        Dim ds As DataSet
        Try
            If de_fecha.Text <> "" Then
                sql = "Select station Estacion,shift Turno,Kanban,Tadif_No,Qty,clasification Tipo,convert(varchar(19),crtd_Datetime,120) FechaRegistro from ERP_AAIDS_QA_CIRCUITS_DEFECT where line_c='" & _var_monitor_line & "' and crtd_datetime between '" & fecha & "' and '" & fecha.AddDays(1) & "'"

                ds = Consulta_Datos(sql, conexionERP)
                gc_a.DataSource = ds.Tables(0)
                gv_a.BestFitColumns()
            End If


        Catch ex As Exception
            Throw New Exception(ex.Message)
        End Try
    End Sub

    Private Sub btn_guardar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_guardar.Click
        Dim turno As Int16
        Try
            If Now.Hour > 5 And Now.Hour < 17 Then
                turno = 1
            Else
                turno = 2
            End If
            If te_cant.Text = "" Then
                DevExpress.XtraEditors.XtraMessageBox.Show("Capture la cantidad", "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                te_cant.Focus()
                Exit Sub
            End If
            If Not IsNumeric(te_cant.Text) Then
                DevExpress.XtraEditors.XtraMessageBox.Show("Solo valores numericos", "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                te_cant.Focus()
                Exit Sub
            End If
            sql = "select * from ERP_AAIDS_QA_CIRCUITS_DEFECT where kanban ='" & te_tadif.Text.Substring(0, 8) & "' and tadif_no ='" & Convert.ToInt16(te_tadif.Text.Substring(8, 3)) & "'  "
            'If Not Existe_Dato(sql, conexionERP) Then
            If DxValidationProvider1.Validate Then
                sql = "insert into ERP_AAIDS_QA_CIRCUITS_DEFECT values ('" & _var_monitor_line & "','" & te_estacion.Text & "','" & _
                 turno & "','" & te_tadif.Text.Substring(0, 8) & "','" & Convert.ToInt16(te_tadif.Text.Substring(8, 3)) & "','" & te_cant.Text & "','" & lu_clasif.Text.Trim & "',getdate()) "
                Executa_Query(sql, conexionERP)
                te_estacion.Text = ""
                te_tadif.Text = ""
                te_cant.Text = ""
                lu_clasif.EditValue = Nothing
                ConsultaRegistrosDia(de_fecha.Text)
                te_estacion.Focus()
            End If
            'Else
            '   DevExpress.XtraEditors.XtraMessageBox.Show("Ya se habia registrado este tadif", "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            'End If
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub aaids_qa_circuits_defects_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Try
            de_fecha.Text = Today
            CargaClasificaciones()
            te_linea.Text = _var_monitor_line

            Panel1.Visible = False
            Panel1.Dock = DockStyle.Fill
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub te_estacion_KeyPress(ByVal sender As System.Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles te_estacion.KeyPress
        Try
            If e.KeyChar = Chr(13) Then
                te_tadif.Focus()
            End If
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub te_tadif_KeyPress(ByVal sender As System.Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles te_tadif.KeyPress
        Try
            If e.KeyChar = Chr(13) Then
                If te_tadif.Text.Length = 14 Then
                    If IsNumeric(te_cant.Text = te_tadif.Text.Substring(11)) Then
                        te_cant.Text = Convert.ToInt16(te_tadif.Text.Substring(11))
                    Else
                        DevExpress.XtraEditors.XtraMessageBox.Show("Tadif incorrecto, favor de verificar", "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    End If
                    lu_clasif.Focus()
                Else
                    DevExpress.XtraEditors.XtraMessageBox.Show("Tadif incorrecto, favor de verificar", "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                End If
            End If
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub lu_clasif_KeyPress(ByVal sender As System.Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles lu_clasif.KeyPress
        Try
            If e.KeyChar = Chr(13) Then

                btn_guardar_Click(Nothing, Nothing)
            
            End If
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub de_fecha_EditValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles de_fecha.EditValueChanged
        Try
            If de_fecha.Text <> "" Then
                ConsultaRegistrosDia(de_fecha.Text)
            End If
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub BorrarRegistroToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BorrarRegistroToolStripMenuItem.Click
        Try
            kanbanSel = gv_a.GetRowCellValue(gv_a.FocusedRowHandle, "Kanban")
            tadifSel = gv_a.GetRowCellValue(gv_a.FocusedRowHandle, "Tadif_No")
            Panel1.Visible = True
            te_constrasena.Focus()
            Timer1.Enabled = True
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub TextEdit1_KeyPress(ByVal sender As System.Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles te_constrasena.KeyPress
        If e.KeyChar = Chr(13) Then
            Try
                If IsNumeric(te_constrasena.Text.ToUpper.Replace("A", "")) Then
                    sql = "select * from  ERP_AAIDS_USERS where User_Level =0 and Pass = '" & Convert.ToInt64(te_constrasena.Text.ToUpper.Replace("A", "")) & "'"
                    If Existe_Dato(sql, conexionERP) Then
                        sql = "DELETE from ERP_AAIDS_QA_CIRCUITS_DEFECT where kanban ='" & kanbanSel & "' and tadif_no ='" & tadifSel & "'  "

                        Executa_Query(sql, conexionERP)
                        ConsultaRegistrosDia(de_fecha.Text)
                    Else
                        DevExpress.XtraEditors.XtraMessageBox.Show("Usuario incorrecto", "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    End If
                Else
                    DevExpress.XtraEditors.XtraMessageBox.Show("No de reloj invalido", "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Warning)

                End If
                Timer1.Enabled = False

                Panel1.Visible = False
                kanbanSel = ""
                tadifSel = ""
                te_constrasena.Text = ""
            Catch ex As Exception
                DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End If

    End Sub

    Private Sub Timer1_Tick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Timer1.Tick
        Try
            te_constrasena.Text = ""
        Catch ex As Exception

        End Try

    End Sub

    Private Sub aaids_qa_circuits_defects_FormClosing(ByVal sender As System.Object, ByVal e As System.Windows.Forms.FormClosingEventArgs) Handles MyBase.FormClosing
        Timer1.Enabled = False

    End Sub
End Class