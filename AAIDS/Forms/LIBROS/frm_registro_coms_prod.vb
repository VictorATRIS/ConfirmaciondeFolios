Public Class frm_registro_coms_prod 
    Private Sub btn_carga_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_carga.Click
        Try
            If var_graphic_comment = "Productivity" Then
                sql = "SELECT Line_c, Productivity, Prod_date, Comment FROM ERP_AAIDS_PRODUCTIVITY_COMMENTS WHERE Line_c = '" & var_folio_formt & "' AND day(Prod_date)  = day('" & lbl_date.Text & "')"
                If Existe_Dato(sql, conexionERP) Then
                    If DevExpress.XtraEditors.XtraMessageBox.Show("Comentario ya registrado, Desea corregir?", "Confirmacion", MessageBoxButtons.YesNo, MessageBoxIcon.Information) = DialogResult.Yes Then
                        sql = "DELETE FROM ERP_AAIDS_PRODUCTIVITY_COMMENTS WHERE Line_c = '" & var_folio_formt & "' AND day(Prod_date)  = day('" & lbl_date.Text & "')"
                        Executa_Query(sql, conexionERP)
                        sql = "INSERT INTO ERP_AAIDS_PRODUCTIVITY_COMMENTS VALUES('" & _var_monitor_line & "','" & lbl_prod.Text & "', '" & lbl_date.Text & "', '" & RichTextBox1.Text & "', getdate())"
                        Executa_Query(sql, conexionERP)
                        DevExpress.XtraEditors.XtraMessageBox.Show("Actualizacion Exitosa", "ERP", MessageBoxButtons.OK, MessageBoxIcon.Information)
                        Me.Close()
                    End If
                Else
                    sql = "INSERT INTO ERP_AAIDS_PRODUCTIVITY_COMMENTS VALUES('" & _var_monitor_line & "','" & lbl_prod.Text & "', '" & lbl_date.Text & "', '" & RichTextBox1.Text & "', getdate())"
                    Executa_Query(sql, conexionERP)
                    DevExpress.XtraEditors.XtraMessageBox.Show("Registro correcto", "ERP", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    Dim frm As New aaids_monitor_tv
                    frm.MuestraProductividad()
                    Me.Close()
                End If

            ElseIf var_graphic_comment = "Production" Then
                sql = "SELECT Line_c, Production, Prod_date, Comment FROM ERP_AAIDS_PRODUCTION_COMMENTS WHERE Line_c = '" & var_folio_formt & "' AND day(Prod_date)  = day('" & lbl_date.Text & "')"
                If Existe_Dato(sql, conexionERP) Then
                    If DevExpress.XtraEditors.XtraMessageBox.Show("Comentario ya registrado, Desea corregir?", "Confirmacion", MessageBoxButtons.YesNo, MessageBoxIcon.Information) = DialogResult.Yes Then
                        sql = "DELETE FROM ERP_AAIDS_PRODUCTION_COMMENTS WHERE Line_c = '" & var_folio_formt & "' AND day(Prod_date)  = day('" & lbl_date.Text & "')"
                        Executa_Query(sql, conexionERP)
                        sql = "INSERT INTO ERP_AAIDS_PRODUCTION_COMMENTS VALUES('" & _var_monitor_line & "','" & lbl_prod.Text & "', '" & lbl_date.Text & "', '" & RichTextBox1.Text & "', getdate())"
                        Executa_Query(sql, conexionERP)
                        DevExpress.XtraEditors.XtraMessageBox.Show("Actualizacion Exitosa", "ERP", MessageBoxButtons.OK, MessageBoxIcon.Information)
                        Me.Close()
                    End If
                Else
                    sql = "INSERT INTO ERP_AAIDS_PRODUCTION_COMMENTS VALUES('" & _var_monitor_line & "','" & lbl_prod.Text & "', '" & lbl_date.Text & "', '" & RichTextBox1.Text & "', getdate())"
                    Executa_Query(sql, conexionERP)
                    DevExpress.XtraEditors.XtraMessageBox.Show("Registro correcto", "ERP", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    Dim frm As New aaids_monitor_tv
                    frm.MuestraProductividad()
                    Me.Close()
                End If

            ElseIf var_graphic_comment = "TM" Then
                sql = "SELECT Line_c, Down_time, Prod_date, Comment FROM ERP_AAIDS_DOWN_TIME_COMMENTS WHERE Line_c = '" & var_folio_formt & "' AND day(Prod_date)  = day('" & lbl_date.Text & "')"
                If Existe_Dato(sql, conexionERP) Then
                    If DevExpress.XtraEditors.XtraMessageBox.Show("Comentario ya registrado, Desea corregir?", "Confirmacion", MessageBoxButtons.YesNo, MessageBoxIcon.Information) = DialogResult.Yes Then
                        sql = "DELETE FROM ERP_AAIDS_DOWN_TIME_COMMENTS WHERE Line_c = '" & var_folio_formt & "' AND day(Prod_date)  = day('" & lbl_date.Text & "')"
                        Executa_Query(sql, conexionERP)
                        sql = "INSERT INTO ERP_AAIDS_DOWN_TIME_COMMENTS VALUES('" & _var_monitor_line & "','" & lbl_prod.Text & "', '" & lbl_date.Text & "', '" & RichTextBox1.Text & "', getdate())"
                        Executa_Query(sql, conexionERP)
                        DevExpress.XtraEditors.XtraMessageBox.Show("Actualizacion Exitosa", "ERP", MessageBoxButtons.OK, MessageBoxIcon.Information)
                        Me.Close()
                    End If
                Else
                    sql = "INSERT INTO ERP_AAIDS_DOWN_TIME_COMMENTS VALUES('" & _var_monitor_line & "','" & lbl_prod.Text & "', '" & lbl_date.Text & "', '" & RichTextBox1.Text & "', getdate())"
                    Executa_Query(sql, conexionERP)
                    DevExpress.XtraEditors.XtraMessageBox.Show("Registro correcto", "ERP", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    Dim frm As New aaids_monitor_tv
                    frm.MuestraProductividad()
                    Me.Close()
                End If

            ElseIf var_graphic_comment = "Defects" Then
                sql = "SELECT Line_c, Defects, Prod_date, Comment FROM ERP_AAIDS_DEFECTS_COMMENTS WHERE Line_c = '" & var_folio_formt & "' AND day(Prod_date)  = day('" & lbl_date.Text & "')"
                If Existe_Dato(sql, conexionERP) Then
                    If DevExpress.XtraEditors.XtraMessageBox.Show("Comentario ya registrado, Desea corregir?", "Confirmacion", MessageBoxButtons.YesNo, MessageBoxIcon.Information) = DialogResult.Yes Then
                        sql = "DELETE FROM ERP_AAIDS_DEFECTS_COMMENTS WHERE Line_c = '" & var_folio_formt & "' AND day(Prod_date)  = day('" & lbl_date.Text & "')"
                        Executa_Query(sql, conexionERP)
                        sql = "INSERT INTO ERP_AAIDS_DEFECTS_COMMENTS VALUES('" & _var_monitor_line & "','" & lbl_prod.Text & "', '" & lbl_date.Text & "', '" & RichTextBox1.Text & "', getdate())"
                        Executa_Query(sql, conexionERP)
                        DevExpress.XtraEditors.XtraMessageBox.Show("Actualizacion Exitosa", "ERP", MessageBoxButtons.OK, MessageBoxIcon.Information)
                        Me.Close()
                    End If
                Else
                    sql = "INSERT INTO ERP_AAIDS_DEFECTS_COMMENTS VALUES('" & _var_monitor_line & "','" & lbl_prod.Text & "', '" & lbl_date.Text & "', '" & RichTextBox1.Text & "', getdate())"
                    Executa_Query(sql, conexionERP)
                    DevExpress.XtraEditors.XtraMessageBox.Show("Registro correcto", "ERP", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    Dim frm As New aaids_monitor_tv
                    frm.MuestraProductividad()
                    Me.Close()
                End If
            End If
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "CAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub LabelControl2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles LabelControl2.Click
        Try
            Me.Close()
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "CAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub
End Class