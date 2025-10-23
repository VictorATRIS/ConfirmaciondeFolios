Imports System.IO

Public Class frm_operator_details

    Private Function CalculaEdad(ByVal f_nac As DateTime) As String
        Dim edad, meses As Int16
        edad = DateDiff("yyyy", f_nac, Now)
        meses = Convert.ToInt16(DateDiff("m", f_nac, Now) Mod 12)
        If f_nac.Month > Now.Month Then
            edad = edad - 1
        End If
        If edad < 0 Then
            Return meses & " meses"
        Else
            Return edad.ToString & " años, " & meses & " meses"
        End If

    End Function

    Public Sub ConsultaHstrPuntos()
        Dim ds As DataSet
        Try
            sql = "SELECT * FROM ERP_AAIDS_CHANGE_POINTS_CERTIF WHERE Operator_no = '" & lbl_noReloj.Text.Trim & "'"
            ds = Consulta_Datos(sql, conexionERP)
            If ds.Tables(0).Rows.Count > 0 Then
                gc_defectos.DataSource = ds.Tables(0)
                gv_defectos.Columns("Shift").SummaryItem.SummaryType = DevExpress.Data.SummaryItemType.Count
                gv_defectos.Columns("Shift").SummaryItem.DisplayFormat = "Total: {0}"
            End If
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Public Sub ConsultaInfoOperador()
        Dim ds As DataSet
        Try
            sql = "select prettyname from erp_aaids_colabora where cb_Codigo = '" & var_operator_num & "'"
            lbl_nom.Text = Consulta_Dato(sql, conexionERP)
            lbl_noReloj.Text = var_operator_num.Trim
            lbl_linea.Text = var_operator_line.Trim

            sql = ""

            sql = "SP_AAIDS_CONSULTA_IMG_TRESS '" & lbl_noReloj.Text.Trim & "'"
            ds = Consulta_Datos(sql, conexionERP)
            If ds.Tables(0).Rows.Count > 0 Then
                'Consulta informacion del empleado
                Dim img_byte() As Byte = ds.Tables(0).Rows(0)("im_blob")
                Dim img_stm As New MemoryStream(img_byte)
                PB_empleado.Image = Image.FromStream(img_stm)
                PB_empleado.SizeMode = PictureBoxSizeMode.StretchImage

                lbl_antPlanta.Text = CalculaEdad(ds.Tables(0).Rows(0)("cb_fec_ing").ToString.Trim)
            End If
            sql = "select convert(varchar ,min(date),101) date from ERP_AAIDS_ATTEND where operator = '" & lbl_noReloj.Text & "' and line_c = '" & var_operator_line.Trim & "'"
            If Consulta_Dato(sql, conexionERP) <> "" Then
                lbl_antLinea.Text = CalculaEdad(Consulta_Dato(sql, conexionERP))
            Else
                lbl_antLinea.Text = "No se encontro"
            End If
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Public Sub consultaCertificaciones()
        Dim ds As DataSet
        Try
            sql = "SP_AAIDS_CONSULTA_CERTIF '" & lbl_noReloj.Text.Trim & "'"
            ds = Consulta_Datos(sql, conexionERP)
            If ds.Tables(0).Rows.Count > 0 Then
                gc_certif.DataSource = ds.Tables(0)
            End If
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Public Sub ConsultaDefectos()
        Dim ds As DataSet
        Try
            sql = "Select line_c, product_no, defect_nm, defect_datetime from OTHERS_DEFECT_RECORD where operator_no = '" & lbl_noReloj.Text & "' "
            ds = Consulta_Datos(sql, conexionERP)
            If ds.Tables(0).Rows.Count > 0 Then
                gc_defectos.DataSource = ds.Tables(0)
                gv_defectos.GroupFooterShowMode = DevExpress.XtraGrid.Views.Grid.GroupFooterShowMode.VisibleIfExpanded
                'gv_defectos.Columns("defect_nm").SummaryItem.DisplayFormat = "Total:"
                gv_defectos.Columns("defect_datetime").SummaryItem.SummaryType = DevExpress.Data.SummaryItemType.Count
                gv_defectos.Columns("defect_datetime").SummaryItem.DisplayFormat = "Total defectos: {0}"

            End If
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub frm_operator_details_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Try
            ConsultaInfoOperador()
            consultaCertificaciones()
            If var_tipo_entrd = "Defectos" Then
                ConsultaDefectos()
            ElseIf var_tipo_entrd = "PtsCambio" Then
                ConsultaHstrPuntos()
                GroupControl1.Text = "Historial Puntos de cambio"
            Else
                Exit Sub
            End If
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub LabelControl3_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles LabelControl3.Click
        Try
            Me.Close()
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    'Private Sub gv_defectos_CustomDrawFooter(ByVal sender As System.Object, ByVal e As DevExpress.XtraGrid.Views.Base.RowObjectCustomDrawEventArgs) Handles gv_defectos.CustomDrawFooter
    '    Dim stringFormat As StringFormat = New StringFormat()
    '    stringFormat.Alignment = StringAlignment.Near
    '    stringFormat.LineAlignment = StringAlignment.Center
    '    Dim rect = e.Bounds
    '    rect.X += 10
    '    e.DefaultDraw()
    '    e.Cache.DrawString("Total:", e.Appearance.GetFont(), e.Appearance.GetForeBrush(e.Cache), rect, stringFormat)
    '    e.Handled = True
    'End Sub
End Class