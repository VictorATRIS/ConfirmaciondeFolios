Public Class aaids_monitor_confirm_folios
    Dim sql, folio As String

    Public Sub llenalookup()
        Dim ds As DataSet
        Try
            sql = " select 'Jaula' as Ubicacion union select 'Flujo' as Ubicacion union select 'Gancho de rechazo' as Ubicacion"
            'ds = Consulta_Datos(sql, conexionERP)
            lu_ubi.Properties.DataSource = Consulta_Datos(sql, conexionERP).Tables(0)
            lu_ubi.Properties.DisplayMember = "Ubicacion"
            lu_ubi.Properties.ValueMember = "Ubicacion"
            'lu_ubi
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Public Sub validaUsuario()
        Try
            sql = "SELECT PRETTYNAME FROM ERP_AAIDS_COLABORA WHERE CB_CODIGO = '" & txt_Nreloj.Text & "'"
            If Existe_Dato(sql, conexionERP) Then
                lbl_nombre.Text = Consulta_Dato(sql, conexionERP)
                txt_folio.Enabled = True
                txt_folio.Focus()
            Else
                DevExpress.XtraEditors.XtraMessageBox.Show("Usuario no existe", "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
                txt_Nreloj.Focus()
                txt_Nreloj.Text = ""
            End If
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Public Sub ConsultaPendientes()
        Dim ds As DataSet
        Try
            sql = "[SP_AAIDS_FOLIOS_PENDIENTES]"
            ds = Consulta_Datos(sql, conexionERP)
            gv_folios.Columns.Clear()
            gc_folios.DataSource = ds.Tables(0)
            gv_folios.BestFitColumns()
            gv_folios.GroupFooterShowMode = DevExpress.XtraGrid.Views.Grid.GroupFooterShowMode.VisibleIfExpanded
            'gv_defectos.Columns("defect_nm").SummaryItem.DisplayFormat = "Total:"
            gv_folios.Columns("Status").SummaryItem.SummaryType = DevExpress.Data.SummaryItemType.Count
            gv_folios.Columns("Status").SummaryItem.DisplayFormat = "Cant: {0}"
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub aaids_monitor_confirm_folios_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Try
            llenalookup()
            Timer1.Start()
            ConsultaPendientes()
            txt_Nreloj.Focus()
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btn_consulta_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_consulta.Click
        Try
            ConsultaPendientes()
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub txt_folio_KeyPress(ByVal sender As System.Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txt_folio.KeyPress
        Try
            If e.KeyChar = Chr(13) Then
                If txt_Nreloj.Text <> "" And lbl_nombre.Text <> "" Then
                    folio = txt_folio.Text.Trim
                    sql = "select Folio from others_defect_record where Folio = '" & txt_folio.Text.Trim & "' and Type = 'R'  AND Prodlbl_new <> '' and Release_datetime is not null "
                    If Existe_Dato(sql, conexionERP) Then
                        sql = "select * from OTHERS_DEFECT_CONFIRMA_FOLIOS where folio = '" & folio & "'"
                        If Existe_Dato(sql, conexionERP) = False Then
                            sql = "INSERT INTO OTHERS_DEFECT_CONFIRMA_FOLIOS VALUES ('" & txt_folio.Text.Trim & "', '" & txt_Nreloj.Text.Trim & "', GetDate())"
                            Executa_Query(sql, conexionERP)
                            txt_folio.Text = ""
                            ConsultaPendientes()
                            DevExpress.XtraEditors.XtraMessageBox.Show("Folio Confirmado", "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Information)
                        Else
                            DevExpress.XtraEditors.XtraMessageBox.Show("Folio ya confirmado", "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                        End If
                    Else
                        DevExpress.XtraEditors.XtraMessageBox.Show("Folio no liberado", "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    End If
                Else
                    DevExpress.XtraEditors.XtraMessageBox.Show("Folio no existe", "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
                End If
            End If
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub Timer1_Tick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Timer1.Tick
        Try
            'ConsultaPendientes()
            txt_folio.Text = ""
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub txt_Nreloj_KeyPress(ByVal sender As System.Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txt_Nreloj.KeyPress
        Try
            If e.KeyChar = Chr(13) Then
                If txt_Nreloj.Text.Substring(0, 1) = "0" And txt_Nreloj.Text.ToUpper.Substring(txt_Nreloj.Text.Length - 1, 1) = "A" Then
                    txt_Nreloj.Text = txt_Nreloj.Text.ToUpper().Replace("A", "")
                    txt_Nreloj.Text = Convert.ToInt64(txt_Nreloj.Text)
                End If
                validaUsuario()
            End If
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub AsignarUbicacionToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles AsignarUbicacionToolStripMenuItem.Click
        Try
            If gv_folios.RowCount > 0 Then
                Dim rowslct = gv_folios.FocusedRowHandle()
                If rowslct >= 0 Then
                    folio = gv_folios.GetRowCellValue(rowslct, "Folio").ToString.Trim
                    sql = "select Folio from others_defect_record where Folio = '" & folio.Trim & "' and Type = 'R' and Release_datetime is null "
                    If Existe_Dato(sql, conexionERP) Then
                        If DevExpress.XtraEditors.XtraMessageBox.Show("Folio no liberado, desea agregar ubicacion?", "Confirmacion", MessageBoxButtons.YesNo, MessageBoxIcon.Information) = DialogResult.Yes Then
                            sql = "select * from OTHERS_DEFECT_UBICACION_FOLIOS where folio = '" & folio & "'"
                            If Existe_Dato(sql, conexionERP) Then
                                DevExpress.XtraEditors.XtraMessageBox.Show("Folio ya contiene ubicacion", "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Information)
                            Else
                                lu_ubi.Visible = True
                                LabelControl3.Visible = True
                                LabelControl1.Visible = False
                                LabelControl2.Visible = False
                                txt_Nreloj.Visible = False
                                txt_folio.Visible = False
                                lu_ubi.Focus()
                            End If
                        End If
                    Else
                        DevExpress.XtraEditors.XtraMessageBox.Show("Folio ya liberado", "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    End If
                End If
            End If
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub lu_linea_EditValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles lu_ubi.EditValueChanged

    End Sub

    Private Sub lu_ubi_KeyPress(ByVal sender As System.Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles lu_ubi.KeyPress
        Try
            If e.KeyChar = Chr(13) Then
                If lu_ubi.Text.Trim <> "" Then
                    sql = "INSERT INTO OTHERS_DEFECT_UBICACION_FOLIOS VALUES ('" & folio & "', '" & lu_ubi.Text.Trim & "', getdate())"
                    Executa_Query(sql, conexionERP)
                    lu_ubi.Visible = False
                    LabelControl3.Visible = False
                    LabelControl1.Visible = True
                    LabelControl2.Visible = True
                    txt_Nreloj.Visible = True
                    txt_folio.Visible = True
                    txt_folio.Focus()
                    DevExpress.XtraEditors.XtraMessageBox.Show("Ubicacion agregada", "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    ConsultaPendientes()
                Else
                    DevExpress.XtraEditors.XtraMessageBox.Show("Inserte ubicacion", "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Information)
                End If
            End If
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub txt_Nreloj_EditValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txt_Nreloj.EditValueChanged
        txt_folio.Enabled = False
        lbl_nombre.Text = ""
    End Sub
End Class