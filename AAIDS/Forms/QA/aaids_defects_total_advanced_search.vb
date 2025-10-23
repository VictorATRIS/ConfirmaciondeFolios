Imports Microsoft.Office.Interop.Excel
Imports System.IO
Imports System.Text
Imports System.Reflection

Public Class aaids_defects_total_advanced_search
    Dim conexionPlanta, conexionGACSPlanta As String

    Private Sub aaids_defects_total_advanced_search_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Try
            conexionPlanta = Configuration.ConfigurationManager.ConnectionStrings("ERP_cnn").ConnectionString
            conexionGACSPlanta = Configuration.ConfigurationManager.ConnectionStrings("GACS_cnn").ConnectionString
            CargaLineas()
            CargaDefectos()
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Public Sub CargaLineas()
        Dim ds As New DataSet
        Cursor = Cursors.WaitCursor
        CB_consultas_linea.Properties.Items.Clear()
        sql = "select rtrim(ltrim(line_c)) + ' - ' + rtrim(ltrim(line_nm))as Linea from line_mst where 	line_c in( " & _
            "select line_c from stkin_res where upd_dt between dateadd(dd, -20, getdate()) and getdate()) order by line_c"
        ds = Consulta_Datos(sql, conexionGACSPlanta)
        CB_consultas_linea.Properties.Items.Add("TODAS")
        For i = 0 To ds.Tables(0).Rows.Count - 1
            CB_consultas_linea.Properties.Items.Add(ds.Tables(0).Rows(i)(0).ToString.Trim)
        Next i
        Cursor = Cursors.Default
    End Sub

    Public Sub CargaDefectos()
        Dim ds As New DataSet
        Dim defecto As String
        If Configuration.ConfigurationManager.AppSettings("aaids_defects_source") = "1" Then
            sql = "select rtrim(ltrim(defect_nm))as Tipo_Defecto from OTHERS_DEFECT_DESCRIPTION order by defect_nm"
            ds = Consulta_Datos(sql, conexionERP)
        Else
            sql = "select rtrim(ltrim(defect_nm))as Tipo_Defecto from defect_mst order by defect_nm "
            ds = Consulta_Datos(sql, conexionGACS)
        End If
        defecto = ds.Tables(0).Rows(0)(0).ToString.Trim
        CB_consultas_defecto.Properties.DisplayMember = "Tipo_Defecto"
        CB_consultas_defecto.Properties.ValueMember = "Tipo_Defecto"
        CB_consultas_defecto.Properties.DataSource = ds.Tables(0)
        CB_consultas_defecto.EditValue = defecto
    End Sub

    Private Sub Btn_consultar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Btn_consultar.Click
        Dim ds As New DataSet
        Try
            Grid_consultas.DataSource = Nothing
            GridView_consultas.Columns.Clear()
            Select Case XtraTabControl2.SelectedTabPageIndex
                Case 0 ' Por linea
                    Select Case CB_consultas_turno.Text.Trim
                        Case "1"
                            sql = "SP_OTHERS_DEFECT_CONSULTAS_PORLINEA '" & CB_consultas_linea.Text.Split("-").GetValue(0) & "','" & Date_consultas_linea_inicio.DateTime.ToShortDateString & "','" & _
                                Date_consultas_linea_fin.DateTime.ToShortDateString & "','1'"
                        Case "2"
                            sql = "SP_OTHERS_DEFECT_CONSULTAS_PORLINEA '" & CB_consultas_linea.Text.Split("-").GetValue(0) & "','" & Date_consultas_linea_inicio.DateTime.ToShortDateString & "','" & _
                                Date_consultas_linea_fin.DateTime.ToShortDateString & "','2'"
                        Case "Ambos"
                            sql = "SP_OTHERS_DEFECT_CONSULTAS_PORLINEA '" & CB_consultas_linea.Text.Split("-").GetValue(0) & "','" & Date_consultas_linea_inicio.DateTime.ToShortDateString & "','" & _
                                Date_consultas_linea_fin.DateTime.ToShortDateString & "','A'"
                    End Select
                    ds = Consulta_Datos(sql, conexionPlanta)
                    Grid_consultas.DataSource = ds.Tables(0)
                Case 1
                    sql = "SP_OTHERS_DEFECT_CONSULTAS_PORARNES '" & TB_consultas_arnes.Text & "'"
                    ds = Consulta_Datos(sql, conexionPlanta)
                    If ds.Tables(0).Rows.Count > 0 Then
                        Grid_consultas.DataSource = ds.Tables(0)
                    Else
                        DevExpress.XtraEditors.XtraMessageBox.Show("No se encontraron registros para este arnes", "Captura de Rechazos", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    End If
                Case 2
                    sql = "SP_OTHERS_DEFECT_CONSULTAS_PORDEFECTO '" & CB_consultas_defecto.Text.Trim & "','" & Date_consultas_defecto_finicio.DateTime.ToShortDateString & "','" & Date_consultas_defecto_ffin.DateTime.ToShortDateString & "'"
                    ds = Consulta_Datos(sql, conexionPlanta)
                    If ds.Tables(0).Rows.Count > 0 Then
                        Grid_consultas.DataSource = ds.Tables(0)
                    Else
                        DevExpress.XtraEditors.XtraMessageBox.Show("No se encontraron registros para este tipo de defecto", "Captura de Rechazos", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    End If
                Case 3
                    sql = "SP_OTHERS_DEFECT_CONSULTAS_POROPERADOR '" & TB_consultas_operador.Text & "'"
                    ds = Consulta_Datos(sql, conexionPlanta)
                    If ds.Tables(0).Rows.Count > 0 Then
                        Grid_consultas.DataSource = ds.Tables(0)
                    Else
                        DevExpress.XtraEditors.XtraMessageBox.Show("No se encontraron registros para este numero de operador", "Captura de Rechazos", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    End If
            End Select
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub Btn_exportar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Btn_exportar.Click
        Dim _excel As New Application
        Dim _wBook As Workbook = _excel.Workbooks.Add(Missing.Value)
        Dim _sheet As Worksheet = DirectCast(_wBook.Worksheets.Add(Missing.Value, Missing.Value, Missing.Value, Missing.Value), Worksheet)

        _sheet.Cells(1, 1) = "Arnes"
        _sheet.Cells(1, 2) = "Linea"
        _sheet.Cells(1, 3) = "NoParte"
        _sheet.Cells(1, 4) = "Defecto"
        _sheet.Cells(1, 5) = "Folio"
        _sheet.Cells(1, 6) = "Conector"
        _sheet.Cells(1, 7) = "Cable1"
        _sheet.Cells(1, 8) = "Cable2"
        _sheet.Cells(1, 9) = "Estacion"
        _sheet.Cells(1, 10) = "EtiqNueva"
        _sheet.Cells(1, 11) = "Tipo"
        _sheet.Cells(1, 12) = "FDefecto"
        Try
            'MessageBox.Show(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments))
            For i = 0 To GridView_consultas.RowCount - 1
                _sheet.Cells(i + 2, 1) = GridView_consultas.GetRowCellValue(i, "Arnes").ToString
                _sheet.Cells(i + 2, 2) = GridView_consultas.GetRowCellValue(i, "Linea").ToString
                _sheet.Cells(i + 2, 3) = GridView_consultas.GetRowCellValue(i, "NoParte").ToString
                _sheet.Cells(i + 2, 4) = GridView_consultas.GetRowCellValue(i, "Defecto").ToString
                _sheet.Cells(i + 2, 5) = GridView_consultas.GetRowCellValue(i, "Folio").ToString
                _sheet.Cells(i + 2, 6) = GridView_consultas.GetRowCellValue(i, "Conector").ToString
                _sheet.Cells(i + 2, 7) = GridView_consultas.GetRowCellValue(i, "Cable1").ToString
                _sheet.Cells(i + 2, 8) = GridView_consultas.GetRowCellValue(i, "Cable2").ToString
                _sheet.Cells(i + 2, 9) = GridView_consultas.GetRowCellValue(i, "Estacion").ToString
                _sheet.Cells(i + 2, 10) = GridView_consultas.GetRowCellValue(i, "EtiquetaNva").ToString
                _sheet.Cells(i + 2, 11) = GridView_consultas.GetRowCellValue(i, "Tipo").ToString
                _sheet.Cells(i + 2, 12) = GridView_consultas.GetRowCellValue(i, "FechaDefecto").ToString
            Next i
            _excel.Visible = True
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "Captura de Rechazos", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub CB_planta_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CB_consultas_linea_planta.SelectedIndexChanged
        Select Case CB_consultas_linea_planta.Text
            Case "SAU"
                conexionPlanta = Configuration.ConfigurationManager.ConnectionStrings("ERP_cnn").ConnectionString
                conexionGACSPlanta = Configuration.ConfigurationManager.ConnectionStrings("GACS_cnn").ConnectionString
            Case "CUE"
                conexionPlanta = Configuration.ConfigurationManager.ConnectionStrings("CUE_ERP_cnn").ConnectionString
                conexionGACSPlanta = Configuration.ConfigurationManager.ConnectionStrings("CUE_GACS_cnn").ConnectionString
            Case "MAZ"
                conexionPlanta = Configuration.ConfigurationManager.ConnectionStrings("MAZ_ERP_cnn").ConnectionString
                conexionGACSPlanta = Configuration.ConfigurationManager.ConnectionStrings("MAZ_GACS_cnn").ConnectionString
            Case "FIM"
                conexionPlanta = Configuration.ConfigurationManager.ConnectionStrings("FIM_ERP_cnn").ConnectionString
                conexionGACSPlanta = Configuration.ConfigurationManager.ConnectionStrings("FIM_GACS_cnn").ConnectionString
            Case "SNP"
                conexionPlanta = Configuration.ConfigurationManager.ConnectionStrings("SNP_ERP_cnn").ConnectionString
                conexionGACSPlanta = Configuration.ConfigurationManager.ConnectionStrings("SNP_GACS_cnn").ConnectionString
            Case "TEP"
                conexionPlanta = Configuration.ConfigurationManager.ConnectionStrings("TEP_ERP_cnn").ConnectionString
                conexionGACSPlanta = Configuration.ConfigurationManager.ConnectionStrings("TEP_GACS_cnn").ConnectionString
        End Select
        CargaLineas()
    End Sub

    Private Sub CB_consultas_defecto_planta_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CB_consultas_defecto_planta.SelectedIndexChanged
        Select Case CB_consultas_defecto_planta.Text
            Case "SAU"
                conexionPlanta = Configuration.ConfigurationManager.ConnectionStrings("ERP_cnn").ConnectionString
                conexionGACSPlanta = Configuration.ConfigurationManager.ConnectionStrings("GACS_cnn").ConnectionString
            Case "CUE"
                conexionPlanta = Configuration.ConfigurationManager.ConnectionStrings("CUE_ERP_cnn").ConnectionString
                conexionGACSPlanta = Configuration.ConfigurationManager.ConnectionStrings("CUE_GACS_cnn").ConnectionString
            Case "MAZ"
                conexionPlanta = Configuration.ConfigurationManager.ConnectionStrings("MAZ_ERP_cnn").ConnectionString
                conexionGACSPlanta = Configuration.ConfigurationManager.ConnectionStrings("MAZ_GACS_cnn").ConnectionString
            Case "FIM"
                conexionPlanta = Configuration.ConfigurationManager.ConnectionStrings("FIM_ERP_cnn").ConnectionString
                conexionGACSPlanta = Configuration.ConfigurationManager.ConnectionStrings("FIM_GACS_cnn").ConnectionString
            Case "SNP"
                conexionPlanta = Configuration.ConfigurationManager.ConnectionStrings("SNP_ERP_cnn").ConnectionString
                conexionGACSPlanta = Configuration.ConfigurationManager.ConnectionStrings("SNP_GACS_cnn").ConnectionString
        End Select
    End Sub

    Private Sub CB_consultas_arnes_planta_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CB_consultas_arnes_planta.SelectedIndexChanged
        Select Case CB_consultas_arnes_planta.Text
            Case "SAU"
                conexionPlanta = Configuration.ConfigurationManager.ConnectionStrings("ERP_cnn").ConnectionString
                conexionGACSPlanta = Configuration.ConfigurationManager.ConnectionStrings("GACS_cnn").ConnectionString
            Case "CUE"
                conexionPlanta = Configuration.ConfigurationManager.ConnectionStrings("CUE_ERP_cnn").ConnectionString
                conexionGACSPlanta = Configuration.ConfigurationManager.ConnectionStrings("CUE_GACS_cnn").ConnectionString
            Case "MAZ"
                conexionPlanta = Configuration.ConfigurationManager.ConnectionStrings("MAZ_ERP_cnn").ConnectionString
                conexionGACSPlanta = Configuration.ConfigurationManager.ConnectionStrings("MAZ_GACS_cnn").ConnectionString
            Case "FIM"
                conexionPlanta = Configuration.ConfigurationManager.ConnectionStrings("FIM_ERP_cnn").ConnectionString
                conexionGACSPlanta = Configuration.ConfigurationManager.ConnectionStrings("FIM_GACS_cnn").ConnectionString
            Case "SNP"
                conexionPlanta = Configuration.ConfigurationManager.ConnectionStrings("SNP_ERP_cnn").ConnectionString
                conexionGACSPlanta = Configuration.ConfigurationManager.ConnectionStrings("SNP_GACS_cnn").ConnectionString
        End Select
    End Sub

    Private Sub CB_consultas_operador_planta_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CB_consultas_operador_planta.SelectedIndexChanged
        Select Case CB_consultas_operador_planta.Text
            Case "SAU"
                conexionPlanta = Configuration.ConfigurationManager.ConnectionStrings("ERP_cnn").ConnectionString
                conexionGACSPlanta = Configuration.ConfigurationManager.ConnectionStrings("GACS_cnn").ConnectionString
            Case "CUE"
                conexionPlanta = Configuration.ConfigurationManager.ConnectionStrings("CUE_ERP_cnn").ConnectionString
                conexionGACSPlanta = Configuration.ConfigurationManager.ConnectionStrings("CUE_GACS_cnn").ConnectionString
            Case "MAZ"
                conexionPlanta = Configuration.ConfigurationManager.ConnectionStrings("MAZ_ERP_cnn").ConnectionString
                conexionGACSPlanta = Configuration.ConfigurationManager.ConnectionStrings("MAZ_GACS_cnn").ConnectionString
            Case "FIM"
                conexionPlanta = Configuration.ConfigurationManager.ConnectionStrings("FIM_ERP_cnn").ConnectionString
                conexionGACSPlanta = Configuration.ConfigurationManager.ConnectionStrings("FIM_GACS_cnn").ConnectionString
            Case "SNP"
                conexionPlanta = Configuration.ConfigurationManager.ConnectionStrings("SNP_ERP_cnn").ConnectionString
                conexionGACSPlanta = Configuration.ConfigurationManager.ConnectionStrings("SNP_GACS_cnn").ConnectionString
        End Select
    End Sub
End Class