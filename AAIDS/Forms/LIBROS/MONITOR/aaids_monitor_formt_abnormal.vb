Imports System.IO
Imports Microsoft.Office.Interop
Imports Microsoft.Office.Interop.Excel

Public Class aaids_monitor_formt_abnormal
    Public Sub CrearArchivoSoporte(ByVal Folio As String)
        'Dim _excel As New System.Windows.Forms.Application
        Dim _excel As New Application
        Cursor = Cursors.WaitCursor
        'Dim fol, area, linea As String
        Try
            Dim Nombre_Excel = Folio.Trim & ".pdf"
            Dim _wBook As Workbook = _excel.Workbooks.Open(String.Format("{0}\Formatos\E GS03P ATR SAU-2.xls", Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly.Location)))
            Dim _sheet As Worksheet = DirectCast(_wBook.Worksheets("Formato"), Worksheet)
            Dim ds As DataSet
            sql = "select * from  OTHERS_ABNORMALITIES_RECORD where Folio = '" & Folio & "'"
            ds = Consulta_Datos(sql, conexionERP)
            _sheet.Range("D5").FormulaR1C1 = cb_planta.Text '----Planta
            System.Threading.Thread.Sleep(10000)
            _sheet.Range("R3").FormulaR1C1 = ds.Tables(0).Rows(0)("Folio").ToString.Trim '----Folio
            _sheet.Range("I5").FormulaR1C1 = ds.Tables(0).Rows(0)("Area").ToString.Trim '----Area
            _sheet.Range("Q5").FormulaR1C1 = ds.Tables(0).Rows(0)("Linea").ToString.Trim '----Linea

            _sheet.Range("E7").FormulaR1C1 = Today() '----Fecha
            _sheet.Range("E8").FormulaR1C1 = Now() '----Hora

            _sheet.Range("E9").FormulaR1C1 = txt_proceso.Text.Trim '----Proceso
            _sheet.Range("E10").FormulaR1C1 = txt_equipo.Text.Trim '----Equipo
            _sheet.Range("E11").FormulaR1C1 = txt_nombre.Text.Trim '----Nombre
            _sheet.Range("E12").FormulaR1C1 = txt_cant.Text.Trim '----Cantidad


            _sheet.Range("E13").FormulaR1C1 = txt_reportado.Text.Trim '----Reportado Por
            _sheet.Range("E11").FormulaR1C1 = txt_nombre.Text.Trim '----Nombre
            _sheet.Range("I8").FormulaR1C1 = rtb_detalles.Text.Trim '----Detalles de las Condiciones


            '-----------------------------------CHECKBOX IMPACTA PRODUCTO
            If rg_Impct.SelectedIndex = 0 Then
                _sheet.CheckBox1.Value = True
            Else
                _sheet.CheckBox2.Value = True
                _sheet.Range("K14").FormulaR1C1 = txt_condiciones.Text.Trim '----Condiciones
            End If

            '-----------------------------------CHECKBOX PROBLEMAS
            If rg_Prob.SelectedIndex = 0 Then
                _sheet.CheckBox3.Value = True
            Else
                _sheet.CheckBox4.Value = True
                _sheet.Range("K15").FormulaR1C1 = txt_probDetail.Text.Trim '----Detalles
            End If

            '-----------------------------------CHECKBOX JUICIO
            If rg_Juicio.SelectedIndex = 0 Then
                _sheet.CheckBox5.Value = True
                GroupControl1.Enabled = True
                GroupControl2.Enabled = True
            Else
                _sheet.CheckBox6.Value = True
                _sheet.Range("U17").FormulaR1C1 = txt_prsLib.Text.Trim '----Persona que libero
                GroupControl1.Enabled = False
                GroupControl2.Enabled = False
            End If


            '-----------------------------------CONFIRMACION DEL PRODUCTO HASTA LA INVESTIGACION DE LAS CAUSAS-------------------------------------------------------------------------------------------------------------------------------
            '-----------------------------------CHECKBOX CONFIRMACION ULTIMOS PRODUCTOS
            If rg_confProd.SelectedIndex = 0 Then
                _sheet.CheckBox7.Value = True
            Else
                _sheet.CheckBox8.Value = True
                _sheet.Range("R19").FormulaR1C1 = txt_ultprodPorque.Text.Trim '----Confirmacion del porque
            End If

            '-----------------------------------CHECKBOX PRODUCTOS SIMILARES
            If rg_ProdSim.SelectedIndex = 0 Then
                _sheet.CheckBox9.Value = True
            Else
                _sheet.CheckBox10.Value = True
            End If

            '-----------------------------------CHECKBOX PROCESOS SIMILARES
            If rg_ProcSim.SelectedIndex = 0 Then
                _sheet.CheckBox11.Value = True
            Else
                _sheet.CheckBox12.Value = True
                _sheet.Range("Q21").FormulaR1C1 = txt_nomProcs.Text.Trim '----Nombre del proceso
            End If

            '-----------------------------------CHECKBOX RANGOS SOSPECHOSOS
            If rg_IdRangSos.SelectedIndex = 0 Then
                _sheet.CheckBox13.Value = True
            Else
                _sheet.CheckBox14.Value = True
                _sheet.Range("P22").FormulaR1C1 = txt_rangPorq.Text.Trim '----Rango sospechosos PORQUE
            End If

            '-----------------------------------CHECKBOX IDENTIFICACION DE PRODUCTOS DEFECTUOSOS
            If rg_IdProdDef.SelectedIndex = 0 Then
                _sheet.CheckBox15.Value = True
            Else
                _sheet.CheckBox16.Value = True
                _sheet.Range("P23").FormulaR1C1 = txt_prodPorq.Text.Trim '----Producto defectuoso PORQUE
            End If

            '-----------------------------------CHECKBOX SEGREGACION DE PRODUCTOS ANORMALES
            If rg_SegProdAn.SelectedIndex = 0 Then
                _sheet.CheckBox18.Value = True
            Else
                _sheet.CheckBox20.Value = True
                _sheet.Range("V24").FormulaR1C1 = dtp_anormDate.Text.Trim '----Segregacion Fecha
            End If

            '-----------------------------------CHECKBOX NOTIFICACION DE EL PROBLEMA
            If rg_notiProb.SelectedIndex = 0 Then
                _sheet.CheckBox19.Value = True
            Else
                _sheet.CheckBox20.Value = True
            End If
            _sheet.Range("R25").FormulaR1C1 = txt_depNoti.Text.Trim '----Departamento notificado
            _sheet.Range("I26").FormulaR1C1 = txt_perNoti.Text.Trim '----Persona notificado
            _sheet.Range("Q26").FormulaR1C1 = dtp_fechaNoti.Text.Trim '----Fecha notificacion
            _sheet.Range("V26").FormulaR1C1 = dtp_prom.Text.Trim '----Fecha promesa

            _sheet.Shapes.Range("Rectangle 4").TextFrame.Characters.Text = rtb_inv1.Text.Trim
            '_sheet.Shapes.Range("Rectangle 4").Fill.ForeColor.ObjectThemeColor = msoThemeColorText1
            _sheet.Shapes.Range("Rectangle 5").TextFrame.Characters.Text = rtb_inv2.Text.Trim
            _sheet.Shapes.Range("Rectangle 6").TextFrame.Characters.Text = rtb_inv3.Text.Trim
            _sheet.Shapes.Range("Rectangle 7").TextFrame.Characters.Text = rtb_inv4.Text.Trim
            _sheet.Shapes.Range("Rectangle 8").TextFrame.Characters.Text = rtb_inv5.Text.Trim

            _sheet.Range("C39").FormulaR1C1 = rtb_contramedida.Text.Trim '----Contramedida
            _sheet.Range("S41").FormulaR1C1 = txt_confAv.Text.Trim '----Confirmacion Avances
            _sheet.Range("S37").FormulaR1C1 = txt_impDept.Text.Trim '----Implementado
            _sheet.Range("V42").FormulaR1C1 = txt_conf.Text.Trim '----Confirmado
            _sheet.Range("V40").FormulaR1C1 = txt_confTerm.Text.Trim '----Confirmacion Terminacion

            _sheet.Range("K43").FormulaR1C1 = dtp_fechaReinicio.Text.Trim '----Fecha Reinicio
            _sheet.Range("P43").FormulaR1C1 = Now() 'dtp_fechaReinicio.Text.Trim '----Hora Reinicio
            _sheet.Range("U43").FormulaR1C1 = txt_indcPor.Text.Trim '----Indicado Por

            '-----------------------------------CHECKBOX CONDICIONES ANORMALES
            If rg_CondAn.SelectedIndex = 0 Then
                _sheet.CheckBox21.Value = True
            ElseIf rg_CondAn.SelectedIndex = 1 Then
                _sheet.CheckBox22.Value = True
            Else
                _sheet.CheckBox23.Value = True
                _sheet.Range("W44").FormulaR1C1 = txt_ctrlEsp.Text.Trim '----Control Especial
            End If
            '-----------------------------------CHECKBOX CONTROL ESPECIAL
            If rg_CtrlEsp.SelectedIndex = 0 Then
                _sheet.CheckBox24.Value = True
            Else
                _sheet.CheckBox25.Value = True
                _sheet.Range("Q45").FormulaR1C1 = txt_crtlEspMet.Text.Trim
            End If
            _sheet.Range("X45").FormulaR1C1 = dpt_crtlFecha.Text.Trim '----Control Especial Fecha
            _sheet.Range("I46").FormulaR1C1 = txt_periodoConf.Text.Trim '----Periodo Confirmacion
            _sheet.Range("S46").FormulaR1C1 = txt_cantProd.Text.Trim '----Cantidad Confirmacion



            '-----------------------------------CHECKBOX RESULTADO DE LA CONFIRMACION
            If rg_ResInf.SelectedIndex = 0 Then
                _sheet.CheckBox26.Value = True
            ElseIf rg_ResInf.SelectedIndex = 1 Then
                _sheet.CheckBox27.Value = True
            Else
                _sheet.CheckBox28.Value = True
            End If
            _sheet.Range("L49").FormulaR1C1 = txt_prodConf.Text.Trim '----Productos Confirmados

            '-----------------------------------CHECKBOX IDENTIFICACION DE PRODUCTOS DEFECTUOSOS
            If rg_IdProdDe.SelectedIndex = 0 Then
                _sheet.CheckBox29.Value = True
            ElseIf rg_IdProdDe.SelectedIndex = 1 Then
                _sheet.CheckBox32.Value = True
            Else
                _sheet.CheckBox35.Value = True
                _sheet.Range("S50").FormulaR1C1 = txt_idProdDef.Text.Trim '----Productos Defectuoso Incompleto
            End If

            '-----------------------------------CHECKBOX SEGREGACION DE PRODUCTOS ANORMALES
            If rg_SegProdAm.SelectedIndex = 0 Then
                _sheet.CheckBox30.Value = True
            ElseIf rg_IdProdDe.SelectedIndex = 1 Then
                _sheet.CheckBox33.Value = True
            Else
                _sheet.CheckBox36.Value = True
                _sheet.Range("S51").FormulaR1C1 = txt_IdProdAn.Text.Trim '----Segregacion De Productos Anormales Incompleto
            End If

            '-----------------------------------CHECKBOX EXPLICACION PERSONA DETECTA
            If rg_SegProdAm.SelectedIndex = 0 Then
                _sheet.CheckBox31.Value = True
            ElseIf rg_IdProdDe.SelectedIndex = 1 Then
                _sheet.CheckBox34.Value = True
            Else
                _sheet.CheckBox37.Value = True
                _sheet.Range("S52").FormulaR1C1 = txt_IdProdAn.Text.Trim '----Explicacion Persona Detecta Incompleto
            End If


            '-----------------------------------CHECKBOX CONFIRMACION FECHA
            If rg_fechaConf.SelectedIndex = 0 Then
                _sheet.CheckBox38.Value = True
            Else
                _sheet.CheckBox39.Value = True
            End If
            _sheet.Range("B59").FormulaR1C1 = rtb_FechaDetalles.Text.Trim '----Detalles Fecha Confirmacion

            '-----------------------------------CHECKBOX CONFIRMACION QA
            If rg_fechaConf.SelectedIndex = 0 Then
                _sheet.CheckBox40.Value = True
            Else
                _sheet.CheckBox41.Value = True
            End If
            _sheet.Range("M59").FormulaR1C1 = rtb_ConfQADetalles.Text.Trim '----Detalles QA Confirmacion



            If File.Exists(My.Computer.FileSystem.SpecialDirectories.MyDocuments & "\" & Nombre_Excel) Then
                File.Delete(My.Computer.FileSystem.SpecialDirectories.MyDocuments & "\" & Nombre_Excel)
            End If

            _excel.Workbooks.Item(1).Saved = True
            '  _excel.Workbooks.Item(1).SaveAs(My.Computer.FileSystem.SpecialDirectories.MyDocuments & "\" & Nombre_Excel)
            _excel.Workbooks.Item(1).ExportAsFixedFormat(XlFixedFormatType.xlTypePDF, My.Computer.FileSystem.SpecialDirectories.MyDocuments & _
            "\" & Nombre_Excel, Excel.XlFixedFormatQuality.xlQualityMinimum, True, False, 1, 4, False, )

            If Not _excel Is Nothing Then
                _excel.Quit()
                _excel = Nothing
            End If
            If DevExpress.XtraEditors.XtraMessageBox.Show("Archivo correctamente generado en " & My.Computer.FileSystem.SpecialDirectories.MyDocuments & "\" & Nombre_Excel & vbCrLf & "¿Desea abrirlo?", "AAIDS", MessageBoxButtons.YesNo, MessageBoxIcon.Information) = System.Windows.Forms.DialogResult.Yes Then
                System.Diagnostics.Process.Start(My.Computer.FileSystem.SpecialDirectories.MyDocuments & "\" & Nombre_Excel)
            End If
            Cursor = Cursors.Default
        Catch ex As Exception
            Cursor = Cursors.Default
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btn_registrar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_registrar.Click
        Try
            CrearArchivoSoporte(var_folio_formt)
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub rg_Juicio_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles rg_Juicio.SelectedIndexChanged
        If rg_Juicio.SelectedIndex = 0 Then
            GroupControl1.Enabled = True
            GroupControl2.Enabled = True
            txt_prsLib.Enabled = False
        Else
            GroupControl1.Enabled = False
            GroupControl2.Enabled = False
            txt_prsLib.Enabled = True
        End If
    End Sub

    Private Sub rg_Impct_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles rg_Impct.SelectedIndexChanged
        Try
            If rg_Impct.SelectedIndex = 0 Then
                txt_condiciones.Enabled = False
            Else
                txt_condiciones.Enabled = True
            End If
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub rg_Prob_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles rg_Prob.SelectedIndexChanged
        Try
            If rg_Prob.SelectedIndex = 0 Then
                txt_probDetail.Enabled = False
            Else
                txt_probDetail.Enabled = True
            End If
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub rg_confProd_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles rg_confProd.SelectedIndexChanged
        Try
            If rg_confProd.SelectedIndex = 0 Then
                txt_ultprodPorque.Enabled = False
            Else
                txt_ultprodPorque.Enabled = True
            End If
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub rg_ProcSim_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles rg_ProcSim.SelectedIndexChanged
        Try
            If rg_ProcSim.SelectedIndex = 0 Then
                txt_nomProcs.Enabled = False
            Else
                txt_nomProcs.Enabled = True
            End If
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub rg_IdRangSos_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles rg_IdRangSos.SelectedIndexChanged
        Try
            If rg_IdRangSos.SelectedIndex = 0 Then
                txt_rangPorq.Enabled = False
            Else
                txt_rangPorq.Enabled = True
            End If
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub rg_IdProdDef_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles rg_IdProdDef.SelectedIndexChanged
        Try
            If rg_IdProdDef.SelectedIndex = 0 Then
                txt_prodPorq.Enabled = False
            Else
                txt_prodPorq.Enabled = True
            End If
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub rg_SegProdAn_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles rg_SegProdAn.SelectedIndexChanged
        Try
            If rg_SegProdAn.SelectedIndex = 0 Then
                dtp_anormDate.Enabled = False
            Else
                dtp_anormDate.Enabled = True
            End If
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub rg_notiProb_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles rg_notiProb.SelectedIndexChanged
        Try
            If rg_notiProb.SelectedIndex = 0 Then
                txt_depNoti.Enabled = False
            Else
                txt_depNoti.Enabled = True
            End If
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub rg_CondAn_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles rg_CondAn.SelectedIndexChanged
        Try
            If rg_CondAn.SelectedIndex = 0 Or rg_CondAn.SelectedIndex = 1 Then
                txt_ctrlEsp.Enabled = False
            Else
                txt_ctrlEsp.Enabled = True
            End If
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub rg_CtrlEsp_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles rg_CtrlEsp.SelectedIndexChanged
        Try
            If rg_CtrlEsp.SelectedIndex = 0 Then
                txt_crtlEspMet.Enabled = False
            Else
                txt_crtlEspMet.Enabled = True
            End If
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub rg_IdProdDe_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles rg_IdProdDe.SelectedIndexChanged
        Try
            If rg_IdProdDe.SelectedIndex = 0 Or rg_IdProdDe.SelectedIndex = 1 Then
                txt_idProdDef.Enabled = False
            Else
                txt_idProdDef.Enabled = True
            End If
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub rg_SegProdAm_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles rg_SegProdAm.SelectedIndexChanged
        Try
            If rg_SegProdAm.SelectedIndex = 0 Or rg_SegProdAm.SelectedIndex = 1 Then
                txt_IdProdAn.Enabled = False
            Else
                txt_IdProdAn.Enabled = True
            End If
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub rg_ExPersDec_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles rg_ExPersDec.SelectedIndexChanged
        Try
            If rg_ExPersDec.SelectedIndex = 0 Or rg_ExPersDec.SelectedIndex = 1 Then
                txt_ExPersDetc.Enabled = False
            Else
                txt_ExPersDetc.Enabled = True
            End If
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub


End Class