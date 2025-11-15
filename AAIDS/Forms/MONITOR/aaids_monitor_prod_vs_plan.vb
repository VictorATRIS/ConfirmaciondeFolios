Imports DevExpress.XtraCharts
Imports System
Imports System.Collections.Generic
Imports System.ComponentModel
Imports System.Data
Imports System.Drawing
Imports System.Text
Imports System.Windows.Forms
Imports DevExpress.Xpo
Imports DevExpress.Utils.Menu
Imports DevExpress.XtraGrid.Views.Grid.ViewInfo
Imports DevExpress.XtraEditors

Public Class aaids_monitor_prod_vs_plan
    Private comments As Dictionary(Of CommentCoordinates, String)
    Dim bandedView As New DevExpress.XtraGrid.Views.BandedGrid.BandedGridView()
    Dim fecha_actual As Date
    Private Sub aaids_monitor_prod_vs_plan_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Try
            'comments = New Dictionary(Of CommentCoordinates, String)()
            AddHandler bandedView.ShowGridMenu, AddressOf bandedV_ShowGrid
            AddHandler bandedView.CustomDrawCell, AddressOf bandedV_CustomDrawCell

              AddHandler GV_RPT.ShowGridMenu, AddressOf gv_ShowGrid
            ' AddHandler GV_RPT.CustomDrawCell, AddressOf bandedV_CustomDrawCell

            fecha_actual = Consulta_Dato("select convert(char(10), getdate(), 101)", conexionERP)
            Date_plan_ini.DateTime = New DateTime(fecha_actual.Year, fecha_actual.Month, 1)
            Date_plan_fin.DateTime = (Date_plan_ini.DateTime.AddMonths(1)).AddDays(-1)

           
            rg_tipo.SelectedIndex = 0

            'Dim fecha_actual As Date = Consulta_Dato("select convert(char(10), getdate(), 101)", conexionERP)
            'Date_plan_ini.DateTime = fecha_actual.AddDays(-5)
            ''Date_plan_fin.DateTime = DateSerial(Year(Date_plan_ini.DateTime), Month(Date_plan_ini.DateTime) + 1, 0)
            'Date_plan_fin.DateTime = fecha_actual.AddDays(4)
            'Btn_plan_consultar_Click(sender, e)
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub XtraTabControl1_SelectedPageChanged(ByVal sender As System.Object, ByVal e As DevExpress.XtraTab.TabPageChangedEventArgs) Handles XtraTabControl1.SelectedPageChanged
        Select Case XtraTabControl1.SelectedTabPageIndex
            Case 0
                WindowState = FormWindowState.Maximized
            Case 1

        End Select
    End Sub

    Private Sub Btn_plan_consultar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Btn_plan_consultar.Click
        Dim revision As String = Consulta_Dato("select revision from erp_ctrl_plan_rev where active = '1'", conexionERP)
        Dim ds As New DataSet
        Dim total_col, tot_noparte_plan, tot_noparte_real As Int32
        GridControl6.Visible = True


        Dim no_col As Int32 = 1
        Try
            Cursor = Cursors.WaitCursor
            bandedView.Dispose()
            bandedView = New DevExpress.XtraGrid.Views.BandedGrid.BandedGridView()
            'GridControl6.DataSource = Nothing
            'BandedGridView1.Columns.Clear()

            comments = New Dictionary(Of CommentCoordinates, String)()
            AddHandler bandedView.ShowGridMenu, AddressOf bandedV_ShowGrid
            AddHandler bandedView.CustomDrawCell, AddressOf bandedV_CustomDrawCell

            'Se crea el evento para el rowcellstyle del grid
            AddHandler bandedView.RowCellStyle, AddressOf BandedRowCellStyle
            If rg_tipo.SelectedIndex = 0 Then 'consulta global
                sql = "SP_AAIDS_MONITOR_PLAN_SHIFT '" & revision & "','" & _var_monitor_line & "','" & Date_plan_ini.DateTime.ToShortDateString & "','" & Date_plan_fin.DateTime.ToShortDateString & "','0'"
            Else
                sql = "SP_AAIDS_MONITOR_PLAN_SHIFT '" & revision & "','" & _var_monitor_line & "','" & Date_plan_ini.DateTime.ToShortDateString & "','" & Date_plan_fin.DateTime.ToShortDateString & "','" & CB_plan_turno.Text.Trim & "'"
            End If
            'If CB_plan_turno.Text = "1" Or CB_plan_turno.Text = "2" Then
            '    sql = "SP_AAIDS_MONITOR_PLAN_SHIFT '" & revision & "','" & _var_monitor_line & "','" & Date_plan_ini.DateTime.ToShortDateString & "','" & Date_plan_fin.DateTime.ToShortDateString & "','" & CB_plan_turno.Text.Trim & "'"
            'Else
            '    sql = "SP_AAIDS_MONITOR_PLAN_TOT '" & revision & "','" & _var_monitor_line & "','" & Date_plan_ini.DateTime.ToShortDateString & "','" & Date_plan_fin.DateTime.ToShortDateString & "'"
            'End If
            ds = Consulta_Datos(sql, conexionERP)
            For i = 0 To ds.Tables(0).Columns.Count - 1
                If i > 1 Then
                    SetGridBand(bandedView, ds.Tables(0).Columns(i).Caption.Split("-").GetValue(0), New String(3) {"QtyPlan" & no_col, "QtyReal" & no_col, "AcumDia" & no_col, "AcumGlobal" & no_col})
                    no_col += 1
                    i += 3
                Else
                    If i = 0 Then

                        Dim gridBand = New DevExpress.XtraGrid.Views.BandedGrid.GridBand()
                        gridBand.Fixed = DevExpress.XtraGrid.Columns.FixedStyle.Left
                        bandedView.Bands.Add(gridBand)
                        Dim nrOfColumns As Integer = 1
                        Dim bandedColumns As DevExpress.XtraGrid.Views.BandedGrid.BandedGridColumn() = New DevExpress.XtraGrid.Views.BandedGrid.BandedGridColumn(nrOfColumns - 1) {}

                        bandedColumns(0) = DirectCast(bandedView.Columns.AddField("Product_no"), DevExpress.XtraGrid.Views.BandedGrid.BandedGridColumn)
                        bandedColumns(0).Caption = "Product_no"
                        bandedColumns(0).OwnerBand = gridBand
                        bandedColumns(0).Visible = True
                    Else
                        Dim gridBand = New DevExpress.XtraGrid.Views.BandedGrid.GridBand()
                        gridBand.Fixed = DevExpress.XtraGrid.Columns.FixedStyle.Left
                        bandedView.Bands.Add(gridBand)
                        Dim nrOfColumns As Integer = 2
                        Dim bandedColumns As DevExpress.XtraGrid.Views.BandedGrid.BandedGridColumn() = New DevExpress.XtraGrid.Views.BandedGrid.BandedGridColumn(nrOfColumns - 1) {}


                        bandedColumns(1) = DirectCast(bandedView.Columns.AddField("BackOrder"), DevExpress.XtraGrid.Views.BandedGrid.BandedGridColumn)
                        bandedColumns(1).Caption = "BackOrder"
                        bandedColumns(1).OwnerBand = gridBand
                        bandedColumns(1).Visible = True
                    End If



                End If
            Next i

            AgregaColTot(bandedView)
            'Se edita el grid
            bandedView.Columns(0).Fixed = DevExpress.XtraGrid.Columns.FixedStyle.Left
            GridControl6.MainView = bandedView
            GridControl6.DataSource = GetDataTable(ds) 
            bandedView.Appearance.Row.Font = New Font("Arial", 12, FontStyle.Bold)
            bandedView.RowHeight = 35
            bandedView.OptionsBehavior.Editable = False
            bandedView.OptionsSelection.MultiSelectMode = DevExpress.XtraGrid.Views.Grid.GridMultiSelectMode.CellSelect
            bandedView.OptionsView.ShowGroupPanel = False
            bandedView.SetRowCellValue(bandedView.RowCount - 2, bandedView.Columns(0), "Total:")
            bandedView.Columns(0).AppearanceCell.BackColor = Color.LightGray
            bandedView.OptionsView.ColumnAutoWidth = False
            bandedView.OptionsCustomization.AllowSort = False
            bandedView.OptionsCustomization.AllowFilter = False
            'Ajusta tamano de las columnas
            For i = 0 To bandedView.Columns.Count - 1
                If i = 0 Then
                    bandedView.Columns(i).Width = 200
                Else
                    bandedView.Columns(i).Width = 65
                End If
            Next i

            'Saco totales por numero de parte tanto de plan como real
            tot_noparte_plan = 0
            tot_noparte_real = 0
            Dim FechaFin, FechaHoy As DateTime
            FechaFin = Date_plan_fin.DateTime.ToShortDateString
            FechaHoy = Now.ToShortDateString
            Dim diasDif As Int16
            diasDif = DateDiff(DateInterval.Day, FechaHoy, FechaFin) + 1


            For i = 0 To bandedView.RowCount - 3
                For j = 2 To bandedView.Columns.Count - 4
                   
                    Select Case bandedView.Columns(j).Caption
                        Case "QtyPlan"
                            If j < bandedView.Columns.Count - (4 + (diasDif * 4)) Then
                                tot_noparte_plan += Convert.ToInt32(bandedView.GetRowCellValue(i, bandedView.Columns(j)))
                            End If
                        Case "QtyReal"
                            tot_noparte_real += Convert.ToInt32(bandedView.GetRowCellValue(i, bandedView.Columns(j)))
                    End Select
                Next j
                bandedView.SetRowCellValue(i, bandedView.Columns(bandedView.Columns.Count - 3), tot_noparte_plan)
                bandedView.SetRowCellValue(i, bandedView.Columns(bandedView.Columns.Count - 2), tot_noparte_real)
                tot_noparte_plan = 0
                tot_noparte_real = 0
            Next i
            'Muestra el total por dia y cambia el backcolor
            Dim cont As Int32 = 1

            For i = 2 To bandedView.Columns.Count - 2
                For j = 0 To bandedView.RowCount - 3
                    total_col += Convert.ToInt32(bandedView.GetRowCellValue(j, bandedView.Columns(i)))
                Next j
                bandedView.SetRowCellValue(bandedView.RowCount - 2, bandedView.Columns(i), total_col)
                total_col = 0

                Select Case cont
                    Case 1, 2, 3
                        'bandedView.Columns(i).AppearanceCell.BackColor = Color.LightGreen
                    Case 4, 5, 6
                        'bandedView.Columns(i).AppearanceCell.BackColor = Color.LightBlue
                End Select
                cont += 1
                If cont > 6 Then
                    cont = 1
                End If
                'Select Case bandedView.Columns(i).Caption
                '    Case "Plan"
                '        bandedView.Columns(i).AppearanceCell.BackColor = Color.LightGreen
                '    Case "Real"
                '        bandedView.Columns(i).AppearanceCell.BackColor = Color.LightBlue
                '    Case "Acum"
                '        bandedView.Columns(i).AppearanceCell.BackColor = Color.LightCyan
                'End Select
            Next i
            Dim plan As Int32 = 0
            Dim real As Int32 = 0
            Dim acumDia As Int32 = 0
            Dim acumGl As Int32 = 0
            cont = 1
            'For i = 0 To bandedView.RowCount - 3
            '    For j = 1 To bandedView.Columns.Count - 2
            '        Select Case cont
            '            Case 1
            '                plan = Convert.ToInt32(bandedView.GetRowCellValue(i, bandedView.Columns(j)))
            '            Case 2
            '                real = Convert.ToInt32(bandedView.GetRowCellValue(i, bandedView.Columns(j)))
            '            Case 3
            '                acum = Convert.ToInt32(bandedView.GetRowCellValue(i, bandedView.Columns(j)))
            '        End Select
            '        If plan > real Then
            '            bandedView.Columns(j).AppearanceCell.BackColor = Color.Red

            '        End If
            '        If acum < 0 Then
            '            bandedView.Columns(j).AppearanceCell.BackColor = Color.Red
            '        End If
            '        cont += 1
            '        If cont > 3 Then
            '            cont = 1
            '        End If
            '    Next j
            'Next i


            'Cambia backcolor de los totales
            bandedView.Columns(bandedView.Columns.Count - 3).AppearanceCell.BackColor = Color.LightSkyBlue
            bandedView.Columns(bandedView.Columns.Count - 2).AppearanceCell.BackColor = Color.LightSkyBlue
            bandedView.Columns(bandedView.Columns.Count - 1).AppearanceCell.BackColor = Color.LightSkyBlue


            'calcula adherencia
            Dim cant_plan As Int32 = 0
            Dim cant_real As Int32 = 0
            Dim adherencia_acum As Long = 0
            Dim adherencia As Long = 0
            Dim cont_adherencia As Int16 = 0
            Dim cont_noprod As Int16 = 0

            For i = 0 To bandedView.RowCount - 2
                cant_plan = bandedView.GetRowCellValue(i, bandedView.Columns(bandedView.Columns.Count - 3))
                cant_real = bandedView.GetRowCellValue(i, bandedView.Columns(bandedView.Columns.Count - 2))
                'Cumplio con el plan
                If cant_plan > 0 And cant_plan = cant_real Then
                    adherencia = 100
                    cont_adherencia += 1
                End If
                'Quedo abajo en el plan pero produjo algo
                If cant_plan > cant_real And cant_real > 0 Then
                    adherencia = (cant_real / cant_plan) * 100
                    cont_adherencia += 1
                End If
                'Para numeros de parte no programados y que producen piezas, adherencia es 0
                If cant_real > 0 And cant_plan = 0 Then
                    adherencia = 0
                    cont_adherencia += 1
                End If
                'Cuando hay plan y hacen 0 piezas, adherencia = 0
                If cant_plan > 0 And cant_real = 0 Then
                    adherencia = 0
                    cont_adherencia += 1
                End If
                'Cuando producen demas pero el excedente es menor a lo planeado
                If cant_plan > 0 And cant_real > cant_plan And cant_real - cant_plan < cant_plan Then
                    adherencia = ((cant_plan - (cant_real - cant_plan)) / cant_plan) * 100
                    cont_adherencia += 1
                End If
                'Cuando producen demas pero el excedente es mayor a lo planeado, adherencia = 0
                If cant_plan > 0 And cant_real > cant_plan And cant_real - cant_plan > cant_plan Then
                    adherencia = 0
                    cont_adherencia += 1
                End If
                'Cuando producen demas y el excedente es exactamente igual al plan (cuando hacen exactamente el doble), Adherencia = 0
                If cant_plan > 0 And cant_real > cant_plan And cant_real - cant_plan = cant_plan Then
                    adherencia = 0
                    cont_adherencia += 1
                End If
                bandedView.SetRowCellValue(i, bandedView.Columns(bandedView.Columns.Count - 1), adherencia & "%")
                If i = bandedView.RowCount - 2 Then
                    Lbl_adherencia.Text = "Adherencia: " & FormatNumber(adherencia) & "%"
                End If

                adherencia_acum += adherencia
                'If cont_adherencia > 0 Then
                '    bandedView.SetRowCellValue(bandedView.RowCount - 1, bandedView.Columns(i), FormatNumber(adherencia / cont_adherencia, 1) & "%")
                '    adherencia_acum += (adherencia / cont_adherencia)
                'Else
                '    bandedView.SetRowCellValue(bandedView.RowCount - 1, bandedView.Columns(i), "0%")
                '    cont_noprod += 1
                'End If
                adherencia = 0
            Next i
            ' Lbl_adherencia.Text = "Adherencia: " & FormatNumber(adherencia_acum / cont_adherencia) & "%"
            CargaComentarios()
            Cursor = Cursors.Default
        Catch ex As Exception
            Cursor = Cursors.Default
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    'Agrega las columnas de plan, real y acum
    Private Sub SetGridBand(ByVal bandedView As DevExpress.XtraGrid.Views.BandedGrid.BandedGridView, ByVal gridBandCaption As String, ByVal columnNames As String())
        Dim gridBand = New DevExpress.XtraGrid.Views.BandedGrid.GridBand()
        gridBand.Caption = gridBandCaption.Substring(4, 2) & "/" & gridBandCaption.Substring(6, 2) & "/" & gridBandCaption.Substring(0, 4)
        gridBand.AppearanceHeader.Options.UseTextOptions = True
        gridBand.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center

        Dim nrOfColumns As Integer = columnNames.Length
        Dim bandedColumns As DevExpress.XtraGrid.Views.BandedGrid.BandedGridColumn() = New DevExpress.XtraGrid.Views.BandedGrid.BandedGridColumn(nrOfColumns - 1) {}
        For i As Integer = 0 To nrOfColumns - 1
            bandedColumns(i) = DirectCast(bandedView.Columns.AddField(columnNames(i)), DevExpress.XtraGrid.Views.BandedGrid.BandedGridColumn)
            bandedColumns(i).Name = gridBandCaption.Substring(4, 2) & gridBandCaption.Substring(6, 2) & gridBandCaption.Substring(0, 4) & columnNames(i).Substring(0, 4)
            bandedColumns(i).Caption = columnNames(i).Substring(0, 7)
            bandedColumns(i).OwnerBand = gridBand
            bandedColumns(i).Visible = True
        Next
    End Sub

    'Agrega las columnas de totales
    Public Sub AgregaColTot(ByVal bandedView As DevExpress.XtraGrid.Views.BandedGrid.BandedGridView)
        Dim gridBand = New DevExpress.XtraGrid.Views.BandedGrid.GridBand()
        gridBand.Caption = "Totales"
        gridBand.AppearanceHeader.Options.UseTextOptions = True
        gridBand.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center
        gridBand.Fixed = DevExpress.XtraGrid.Columns.FixedStyle.Right
        Dim nrOfColumns As Integer = 3
        Dim bandedColumns As DevExpress.XtraGrid.Views.BandedGrid.BandedGridColumn() = New DevExpress.XtraGrid.Views.BandedGrid.BandedGridColumn(nrOfColumns - 1) {}

        bandedColumns(0) = DirectCast(bandedView.Columns.AddField("TotalPlan"), DevExpress.XtraGrid.Views.BandedGrid.BandedGridColumn)
        bandedColumns(0).Caption = "TotalPlan"
        bandedColumns(0).OwnerBand = gridBand
        bandedColumns(0).Visible = True

        bandedColumns(1) = DirectCast(bandedView.Columns.AddField("TotalReal"), DevExpress.XtraGrid.Views.BandedGrid.BandedGridColumn)
        bandedColumns(1).Caption = "TotalReal"
        bandedColumns(1).OwnerBand = gridBand
        bandedColumns(1).Visible = True

        bandedColumns(2) = DirectCast(bandedView.Columns.AddField("Adherencia"), DevExpress.XtraGrid.Views.BandedGrid.BandedGridColumn)
        bandedColumns(2).Caption = "Adherencia"
        bandedColumns(2).OwnerBand = gridBand
        bandedColumns(2).Visible = True
    End Sub

    'Aqui se crea el datatable con el cual se llena el grid
    'Los datos del dt se llenan del dataset
    'Las columnas deben de ser las mismas que tendra el grid y con el mismo nombre
    Private Function GetDataTable(ByVal dataS As DataSet) As DataTable
        Dim dt As New DataTable()
        Dim cont_col As Int16 = 1
        'Creo las columnas para el dataset
        For i = 0 To dataS.Tables(0).Columns.Count - 1
            If i < 2 Then
                dt.Columns.Add(dataS.Tables(0).Columns(i).Caption, Type.GetType("System.String"))
            Else
                
                dt.Columns.Add("QtyPlan" & cont_col, Type.GetType("System.String"))
                dt.Columns.Add("QtyReal" & cont_col, Type.GetType("System.String"))
                dt.Columns.Add("AcumDia" & cont_col, Type.GetType("System.String"))
                dt.Columns.Add("AcumGlobal" & cont_col, Type.GetType("System.String"))
                i += 1
                cont_col += 1

            End If
        Next i
        dt.Columns.Add("TotalPlan", Type.GetType("System.String"))
        dt.Columns.Add("TotalReal", Type.GetType("System.String"))
        dt.Columns.Add("Adherencia", Type.GetType("System.String"))
        Dim dato As String
        For i = 0 To dataS.Tables(0).Rows.Count - 1
            Dim workRow As DataRow = dt.NewRow()
            For j = 0 To dataS.Tables(0).Columns.Count + 2
                If j <= dataS.Tables(0).Columns.Count - 1 Then
                    dato = dataS.Tables(0).Rows(i)(j).ToString.Trim
                    workRow(j) = dato
                Else
                    workRow(j) = "0"
                End If
            Next j
            dt.Rows.Add(workRow)
        Next i
        'Agrego 2 registros en blanco para los totales
        For i = 0 To 1
            Dim workRow As DataRow = dt.NewRow()
            For j = 0 To dataS.Tables(0).Columns.Count - 1
                workRow(j) = ""
            Next j
            dt.Rows.Add(workRow)
        Next i
        Return dt
    End Function

    Public Sub MuestraAdherencia()
        Dim ds As New DataSet
        Dim fecha_actual As Date = Consulta_Dato("select convert(char(10), getdate(), 101)", conexionERP)
        Dim fecha_ini As Date = fecha_actual.Year & "/" & CB_adhe_mes.SelectedIndex + 1 & "/01"
        Dim fecha_fin As Date = DateSerial(Year(fecha_ini), Month(fecha_ini) + 1, 0)

        sql = "SP_AAIDS_MONITOR_ADHERENCE '" & _var_monitor_line & "','" & fecha_ini & "','" & fecha_fin & "'"
        ds = Consulta_Datos(sql, conexionERP)
        ChartControl2.DataSource = Nothing
        ChartControl2.DataSource = ds.Tables(0)
        ChartControl2.Series(0).ArgumentScaleType = ScaleType.Qualitative
        ChartControl2.Series(0).ArgumentDataMember = "No_Parte"
        ChartControl2.Series(0).ValueScaleType = ScaleType.Numerical
        ChartControl2.Series(0).ValueDataMembers.AddRange(New String() {"Adherencia"})
    End Sub

    Private Sub Btn_adhe_consultar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Btn_adhe_consultar.Click
        Try
            Cursor = Cursors.WaitCursor
            MuestraAdherencia()
            Cursor = Cursors.Default
        Catch ex As Exception
            Cursor = Cursors.Default
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Public Sub BandedRowCellStyle(ByVal sender As System.Object, ByVal e As DevExpress.XtraGrid.Views.Grid.RowCellStyleEventArgs)
        Dim workRow As DataRowView
        Try
            If e.RowHandle < GridControl6.MainView.RowCount - 2 Then
                if   e.Column.ColumnHandle > 2 And e.Column.Caption <> "TotalPlan" And e.Column.Caption <> "TotalReal" _
                    And e.Column.Caption <> "Adherencia" Then
               workRow = GridControl6.MainView.GetRow(e.RowHandle)
                if e.Column.Caption = "QtyReal" then
                    If Convert.ToInt32(workRow(e.Column.ColumnHandle - 1)) > 0 And Convert.ToInt32(workRow(e.Column.ColumnHandle)) = 0 Then
                        e.Appearance.ForeColor = Color.Red
                    End If
                    else                     
                        If Convert.ToInt32(e.CellValue) < 0 Then
                            e.Appearance.ForeColor = Color.Red
                        End If
                    
                End If
            end if
               End If  

'If e.Column.ColumnHandle Mod 4 = 0 And e.Column.ColumnHandle > 2 And e.Column.Caption <> "TotalPlan" And e.Column.Caption <> "TotalReal" _
'                    And e.Column.Caption <> "Adherencia" Then

'                    If Convert.ToInt32(e.CellValue) < 0 Then
'                        e.Appearance.ForeColor = Color.Red
'                    End If
'                End If
           
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub
 

    Private Sub bandedV_ShowGrid(ByVal sender As System.Object, ByVal e As DevExpress.XtraGrid.Views.Grid.GridMenuEventArgs) 'Handles bandedView.ShowGridMenu
        If Not e.HitInfo.InRowCell Then
            Return
        End If
        If Not ContainsComment(e.HitInfo.Column.Name, bandedView.GetDataSourceRowIndex(e.HitInfo.RowHandle)) Then
            Dim insertItem As New DXMenuItem("Insert Comment")
            e.Menu.Items.Add(insertItem)
            insertItem.Tag = e.Point
            AddHandler insertItem.Click, AddressOf insertItem_Click
        Else
            Dim editItem As New DXMenuItem("Edit Comment")
            e.Menu.Items.Add(editItem)
            editItem.Tag = e.Point
            AddHandler editItem.Click, AddressOf editItem_Click
        End If
    End Sub

    Private Sub gv_ShowGrid(ByVal sender As System.Object, ByVal e As DevExpress.XtraGrid.Views.Grid.GridMenuEventArgs) 'Handles bandedView.ShowGridMenu
        If Not e.HitInfo.InRowCell Then
            Return
        End If
        If Not ContainsComment(e.HitInfo.Column.Name, GV_RPT.GetDataSourceRowIndex(e.HitInfo.RowHandle)) Then
            Dim insertItem As New DXMenuItem("Insert Comment")
            e.Menu.Items.Add(insertItem)
            insertItem.Tag = e.Point
            AddHandler insertItem.Click, AddressOf insertItem_Click
        Else
            Dim editItem As New DXMenuItem("Edit Comment")
            e.Menu.Items.Add(editItem)
            editItem.Tag = e.Point
            AddHandler editItem.Click, AddressOf editItem_Click
        End If
    End Sub

    Private Sub editItem_Click(ByVal sender As Object, ByVal e As EventArgs)
        Dim comment As String = GetComment(GV_RPT.FocusedColumn.Name, GV_RPT.GetFocusedDataSourceRowIndex())
        ShowPopup(CType(sender, DXMenuItem), comment)
    End Sub

    Private Sub insertItem_Click(ByVal sender As Object, ByVal e As EventArgs)
        ShowPopup(CType(sender, DXMenuItem))
    End Sub
    Private Sub ShowPopup(ByVal item As DXMenuItem)
        popupControlContainer1.ShowPopup(GC_RPT.PointToScreen(CType(item.Tag, Point)))
        memoEdit1.Focus()
    End Sub
    Private Sub ShowPopup(ByVal item As DXMenuItem, ByVal text As String)
        memoEdit1.Text = text
        ShowPopup(item)
    End Sub

    Private Sub popupControlContainer1_CloseUp(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles popupControlContainer1.CloseUp
        ' Dim coordinates As New CommentCoordinates(bandedView.GetFocusedDataSourceRowIndex(), bandedView.FocusedColumn.Name)
        Dim coordinates As New CommentCoordinates(GV_RPT.GetFocusedDataSourceRowIndex(), GV_RPT.FocusedColumn.Name)
        If String.IsNullOrEmpty(memoEdit1.Text) Then
            If comments.ContainsKey(coordinates) Then
                comments.Remove(coordinates)
            End If
        Else
            comments(coordinates) = memoEdit1.Text
            'InsertaComentarioBD(bandedView.FocusedRowHandle, bandedView.FocusedColumn.Name, memoEdit1.Text)
            InsertaComentarioBD(GV_RPT.FocusedRowHandle, GV_RPT.FocusedColumn.Name, memoEdit1.Text)
            memoEdit1.Text = String.Empty
        End If
    End Sub

    Public Sub bandedV_CustomDrawCell(ByVal sender As System.Object, ByVal e As DevExpress.XtraGrid.Views.Base.RowCellCustomDrawEventArgs)
        If ContainsComment(e.Column.Name, bandedView.GetDataSourceRowIndex(e.RowHandle)) Then
            Dim triangle() As Point = { _
             New Point(e.Bounds.Right, e.Bounds.Top), _
             New Point(e.Bounds.Right, e.Bounds.Top + 7), _
             New Point(e.Bounds.Right - 7, e.Bounds.Top) _
            }
            'e.Cache.DrawPolygon(triangle, Color.Green, 2)
            'e.Cache.FillPolygon(triangle, Color.Green)
            e.Graphics.DrawPolygon(New Pen(Color.Green), triangle)
            e.Graphics.FillPolygon(New SolidBrush(Color.Green), triangle)
        End If
    End Sub

    Public Sub gv_CustomDrawCell(ByVal sender As System.Object, ByVal e As DevExpress.XtraGrid.Views.Base.RowCellCustomDrawEventArgs)
        If ContainsComment(e.Column.Name, GV_RPT.GetDataSourceRowIndex(e.RowHandle)) Then
            Dim triangle() As Point = { _
             New Point(e.Bounds.Right, e.Bounds.Top), _
             New Point(e.Bounds.Right, e.Bounds.Top + 7), _
             New Point(e.Bounds.Right - 7, e.Bounds.Top) _
            }
            'e.Cache.DrawPolygon(triangle, Color.Green, 2)
            'e.Cache.FillPolygon(triangle, Color.Green)
            e.Graphics.DrawPolygon(New Pen(Color.Green), triangle)
            e.Graphics.FillPolygon(New SolidBrush(Color.Green), triangle)
        End If
    End Sub

    Private Function ContainsComment(ByVal columnName As String, ByVal rowIndex As Integer) As Boolean
        Return comments.ContainsKey(New CommentCoordinates(rowIndex, columnName))
    End Function

    Private Function GetComment(ByVal columnName As String, ByVal rowIndex As Integer) As String
        Dim coordinates As New CommentCoordinates(rowIndex, columnName)
        If comments.ContainsKey(coordinates) Then
            Return comments(coordinates)
        Else
            Return String.Empty
        End If
    End Function

    Private Sub ToolTipController1_GetActiveObjectInfo(ByVal sender As System.Object, ByVal e As DevExpress.Utils.ToolTipControllerGetActiveObjectInfoEventArgs) Handles ToolTipController1.GetActiveObjectInfo
        If e.Info IsNot Nothing Then
            Return
        End If
        If GridControl6.MainView.RowCount <= 0 Then
            Return
        End If
        Dim columnName As String = String.Empty
        Dim dataSourceRowIndex As Integer = -1, rowHandle As Integer = -1
        If e.SelectedControl Is GridControl6 Then
            '  Dim info As GridHitInfo = bandedView.CalcHitInfo(e.ControlMousePosition)
            'If info.InRowCell Then
            'columnName = info.Column.Name
            ' dataSourceRowIndex = bandedView.GetDataSourceRowIndex(info.RowHandle)
            ' rowHandle = info.RowHandle
            ' End If
        ElseIf TypeOf e.SelectedControl Is BaseEdit AndAlso bandedView.ActiveEditor.Equals(e.SelectedControl) Then
        columnName = bandedView.FocusedColumn.Name
        dataSourceRowIndex = bandedView.GetFocusedDataSourceRowIndex()
        rowHandle = bandedView.FocusedRowHandle
        End If
        If columnName <> String.Empty Then
            'INSTANT VB NOTE: The variable text was renamed since Visual Basic does not handle local variables named the same as class members well:
            Dim text_Renamed As String = GetComment(columnName, dataSourceRowIndex)
            Dim cellKey As String = String.Format("{0}-{1}", rowHandle, columnName)
            e.Info = New DevExpress.Utils.ToolTipControlInfo(cellKey, text_Renamed)
        End If
    End Sub

    Public Sub InsertaComentarioBD(ByVal renglon As Int16, ByVal columna As String, ByVal comentario As String)
        Try
            sql = "select * from ERP_AAIDS_PRODUCTIONPLAN_COMMENTS where line_c = '" & _var_monitor_line & "' and row = " & renglon & " and column_nm = '" & columna & "'"
            If Existe_Dato(sql, conexionERP) Then

            Else
                Dim NoParte as string 
                NoParte = GV_RPT.GetRowCellValue(renglon, GV_RPT.Columns(0))
                Select Case NoParte
                    Case "     PLAN"
                        NoParte = GV_RPT.GetRowCellValue(renglon - 1, GV_RPT.Columns(0))
                    Case "     REAL"
                        NoParte = GV_RPT.GetRowCellValue(renglon - 2, GV_RPT.Columns(0))
                    Case "     BALANCE DIARIO"
                        NoParte = GV_RPT.GetRowCellValue(renglon - 3, GV_RPT.Columns(0))
                    Case "     BALANCE ACUMULADO"
                        NoParte = GV_RPT.GetRowCellValue(renglon - 4, GV_RPT.Columns(0))
                End Select
                sql = "insert into ERP_AAIDS_PRODUCTIONPLAN_COMMENTS values('" & _var_monitor_line & "','" & renglon & "','" & columna & "','" & NoParte & "','" & comentario & "',getdate())"
                Executa_Query(sql, conexionERP)
            End If
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Public Sub CargaComentarios()
        Dim ds As New DataSet
        Try
            sql = "select * from ERP_AAIDS_PRODUCTIONPLAN_COMMENTS where line_c = '" & _var_monitor_line & "'"
            ds = Consulta_Datos(sql, conexionERP)
            If ds.Tables(0).Rows.Count > 0 Then
                For i = 0 To ds.Tables(0).Rows.Count - 1
                    Dim coordinates As New CommentCoordinates(ds.Tables(0).Rows(i)("Row").ToString.Trim, ds.Tables(0).Rows(i)("Column_nm").ToString.Trim)
                    comments(coordinates) = ds.Tables(0).Rows(i)("Comment").ToString.Trim
                Next i
            End If
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    '**********************************************************************************************************************
    Private Function CalculaAdherencia(ByVal cant_plan As Int64, ByVal cant_real As Int64) As Double
        Dim adherencia As Double
        'Cumplio con el plan
        If cant_plan > 0 And cant_plan = cant_real Then
            adherencia = 100 
        End If
        'Quedo abajo en el plan pero produjo algo
        If cant_plan > cant_real And cant_real > 0 Then
            adherencia = (cant_real / cant_plan) * 100 
        End If
        'Para numeros de parte no programados y que producen piezas, adherencia es 0
        If cant_real > 0 And cant_plan = 0 Then
            adherencia = 0 
        End If
        'Cuando hay plan y hacen 0 piezas, adherencia = 0
        If cant_plan > 0 And cant_real = 0 Then
            adherencia = 0 
        End If
        'Cuando producen demas pero el excedente es menor a lo planeado
        If cant_plan > 0 And cant_real > cant_plan And cant_real - cant_plan < cant_plan Then
            adherencia = ((cant_plan - (cant_real - cant_plan)) / cant_plan) * 100
            adherencia = (cant_real / cant_plan) * 100
        End If
        'Cuando producen demas pero el excedente es mayor a lo planeado, adherencia = 0
        If cant_plan > 0 And cant_real > cant_plan And cant_real - cant_plan > cant_plan Then
            ' adherencia = 0
            adherencia = (cant_real / cant_plan) * 100
        End If
        'Cuando producen demas y el excedente es exactamente igual al plan (cuando hacen exactamente el doble), Adherencia = 0
        If cant_plan > 0 And cant_real > cant_plan And cant_real - cant_plan = cant_plan Then
            adherencia = 0
            adherencia = (cant_real / cant_plan) * 100
        End If

        Return adherencia
        
    End Function

    Private Function Llena_Datatable(ByVal ds As DataSet) As DataTable
        'CREA DATATABLE PARA LLENAR
        Dim dt As New DataTable
        Dim FecColumnCount As Int32
        Dim fechaNC As String
        Dim DiasProd As Int16
        Try
            DiasProd = DateDiff(DateInterval.Day, Date_plan_ini.DateTime, Date_plan_fin.DateTime)
            For i = 0 To ds.Tables(0).Columns.Count - 1
                If i < 2 Then
                    dt.Columns.Add(ds.Tables(0).Columns(i).Caption, Type.GetType("System.String"))
                Else
                    fechaNC = ds.Tables(0).Columns(i).Caption.ToString.Split("-")(0)
                    fechaNC = fechaNC.Substring(4, 2) & "/" & fechaNC.Substring(6, 2) & "/" & fechaNC.Substring(0, 4)
                    dt.Columns.Add(fechaNC, Type.GetType("System.String"))
                    FecColumnCount += 1
                    i = i + 3
                End If
            Next i
            'columna total  
            dt.Columns.Add("Totales", Type.GetType("System.String"))
            dt.Columns.Add("Cumpl.", Type.GetType("System.String"))

            For r = 0 To ds.Tables(0).Rows.Count - 1
                Dim workRow As DataRow = dt.NewRow()
                workRow(0) = ds.Tables(0).Rows(r)(0)
                workRow(1) = ds.Tables(0).Rows(r)(1)
                For c = 0 To FecColumnCount - 1
                    workRow(c + 2) = ""
                Next c
                dt.Rows.Add(workRow)

                Dim workRow2 As DataRow = dt.NewRow()
                workRow2(0) = "     PLAN"
                workRow2(1) = ""
                For c = 0 To FecColumnCount - 1
                    workRow2(c + 2) = ds.Tables(0).Rows(r)((c * 4) + 2).ToString

                Next c
                dt.Rows.Add(workRow2)

                Dim workRow3 As DataRow = dt.NewRow()
                workRow3(0) = "     REAL"
                workRow3(1) = ""
                For c = 0 To FecColumnCount - 1
                    workRow3(c + 2) = ds.Tables(0).Rows(r)((c * 4) + 3).ToString

                Next c
                dt.Rows.Add(workRow3)

                Dim workRow4 As DataRow = dt.NewRow()
                workRow4(0) = "     BALANCE DIARIO"
                workRow4(1) = ""
                For c = 0 To FecColumnCount - 1
                    If c < DiasProd Then
                        workRow4(c + 2) = ds.Tables(0).Rows(r)((c * 4) + 4).ToString
                    Else
                        workRow4(c + 2) = 0
                    End If

                Next c
                dt.Rows.Add(workRow4)

                Dim workRow5 As DataRow = dt.NewRow()
                workRow5(0) = "     BALANCE ACUMULADO"
                workRow5(1) = ""
                For c = 0 To FecColumnCount - 1
                    If c < DiasProd Then
                        workRow5(c + 2) = ds.Tables(0).Rows(r)((c * 4) + 5).ToString
                    Else
                        workRow5(c + 2) = 0
                    End If

                Next c
                dt.Rows.Add(workRow5)

            Next r
            Dim workRowTTL As DataRow = dt.NewRow()
            workRowTTL(0) = "TOTAL PLAN DIARIO"
            workRowTTL(1) = ""
            dt.Rows.Add(workRowTTL)

            Dim workRowTp As DataRow = dt.NewRow()
            workRowTp(0) = "TOTAL REAL DIARIO"
            workRowTp(1) = ""
            dt.Rows.Add(workRowTp)

            Dim workRowTdd As DataRow = dt.NewRow()
            workRowTdd(0) = "TOTAL BALANCE DIA"
            workRowTdd(1) = ""
            dt.Rows.Add(workRowTdd)

            Dim workRowTda As DataRow = dt.NewRow()
            workRowTda(0) = "TOTAL BALANCE ACUM"
            workRowTda(1) = ""
            dt.Rows.Add(workRowTda)


            Dim workRowTTD As DataRow = dt.NewRow()
            workRowTTD(0) = "CUMPLIMIENTO DIARIO"
            workRowTTD(1) = ""
            dt.Rows.Add(workRowTTD)

            'Dim workRowTTG As DataRow = dt.NewRow()
            'workRowTTG(0) = "TOTAL ACUM GLOBAL"
            'workRowTTG(1) = ""
            'dt.Rows.Add(workRowTTG)
            Return dt
        Catch ex As Exception
            Throw New Exception(ex.Message)
        End Try
    End Function

    Private Function Agrega_Totales(ByVal dt As DataTable)
        Dim TOTAL_PLAN, TOTAL_REAL, TOTAL_BAL_ACUM, TOTAL_BAL_DIA, TOTAL_P, TOTAL_R, TOTAL_DIARIO, TOTAL_ACUMULADO As Int64
        Dim CUMPLIMIENTO As Int32
        Dim NP_P, NP_R, NP_D, NP_G As Int64
        Dim columna As String
        Try
            'TOTALES RENGLONES 
            For c = 2 To GV_RPT.Columns.Count - 3
                ' TOTAL_DIARIO = 0
                TOTAL_P = 0
                TOTAL_R = 0
                TOTAL_BAL_ACUM = 0
                TOTAL_BAL_DIA = 0
                ' TOTAL_D = 0
                columna = GV_RPT.Columns(c).FieldName
                For r = 1 To GV_RPT.RowCount - 6
                    TOTAL_P += dt.Rows(r)(c)
                    r += 1
                    TOTAL_R += dt.Rows(r)(c)
                    r += 1
                    If columna < fecha_actual Then
                        TOTAL_BAL_DIA += dt.Rows(r)(c)
                    End If

                    r += 1
                    If columna < fecha_actual Then
                        TOTAL_BAL_ACUM += dt.Rows(r)(c)
                    End If
                    r += 1

                Next r

                GV_RPT.SetRowCellValue(GV_RPT.RowCount - 5, GV_RPT.Columns(c), TOTAL_P)
                GV_RPT.SetRowCellValue(GV_RPT.RowCount - 4, GV_RPT.Columns(c), TOTAL_R)
                GV_RPT.SetRowCellValue(GV_RPT.RowCount - 3, GV_RPT.Columns(c), TOTAL_BAL_DIA)
                GV_RPT.SetRowCellValue(GV_RPT.RowCount - 2, GV_RPT.Columns(c), TOTAL_BAL_ACUM)


                If columna < fecha_actual Then
                    TOTAL_PLAN += TOTAL_P
                    TOTAL_REAL += TOTAL_R
                    TOTAL_DIARIO += TOTAL_BAL_DIA
                    TOTAL_ACUMULADO += TOTAL_BAL_ACUM
                End If



                If TOTAL_P = 0 Then
                    GV_RPT.SetRowCellValue(GV_RPT.RowCount - 1, GV_RPT.Columns(c), "0%")

                Else
                    CUMPLIMIENTO = CalculaAdherencia(TOTAL_P, TOTAL_R)

                    GV_RPT.SetRowCellValue(GV_RPT.RowCount - 1, GV_RPT.Columns(c), CUMPLIMIENTO.ToString & "%")
                    '  TOTAL_CUMP += CUMPLIMIENTO
                End If

                ' GV_RPT.SetRowCellValue (GV_RPT.RowCount - 1, GV_RPT.Columns(c), TOTAL_DIARIO)
            Next c

            GV_RPT.SetRowCellValue(GV_RPT.RowCount - 5, GV_RPT.Columns(GV_RPT.Columns.Count - 2), TOTAL_PLAN)
            GV_RPT.SetRowCellValue(GV_RPT.RowCount - 4, GV_RPT.Columns(GV_RPT.Columns.Count - 2), TOTAL_REAL)
            GV_RPT.SetRowCellValue(GV_RPT.RowCount - 3, GV_RPT.Columns(GV_RPT.Columns.Count - 2), TOTAL_DIARIO)
            GV_RPT.SetRowCellValue(GV_RPT.RowCount - 2, GV_RPT.Columns(GV_RPT.Columns.Count - 2), TOTAL_ACUMULADO)

            CUMPLIMIENTO = CalculaAdherencia(TOTAL_PLAN, TOTAL_REAL)

            GV_RPT.SetRowCellValue(GV_RPT.RowCount - 1, GV_RPT.Columns(GV_RPT.Columns.Count - 1), CUMPLIMIENTO.ToString & "%")

            '----------CALCULA TOTALES COLUMNAS -----------------------------------------------------------
            For r = 1 To GV_RPT.RowCount - 6
                NP_P = 0
                NP_R = 0
                NP_D = 0
                NP_G = 0
                For c = 2 To dt.Columns.Count - 3
                    columna = GV_RPT.Columns(c).FieldName
                    If columna < fecha_actual Then
                        NP_P += dt.Rows(r)(c)
                        NP_D = dt.Rows(r + 2)(c)
                        NP_G = dt.Rows(r + 3)(c)
                    End If

                    NP_R += dt.Rows(r + 1)(c)


                Next c
                ' If NP_P = 0 Then
                ' CUMPLIMIENTO = 0
                ' Else
                CUMPLIMIENTO = CalculaAdherencia(NP_P, NP_R)
                ' End If


                GV_RPT.SetRowCellValue(r - 1, GV_RPT.Columns(GV_RPT.Columns.Count - 1), CUMPLIMIENTO.ToString & "%")
                GV_RPT.SetRowCellValue(r, GV_RPT.Columns(GV_RPT.Columns.Count - 2), NP_P)
                GV_RPT.SetRowCellValue(r + 1, GV_RPT.Columns(GV_RPT.Columns.Count - 2), NP_R)
                GV_RPT.SetRowCellValue(r + 2, GV_RPT.Columns(GV_RPT.Columns.Count - 2), NP_D)
                GV_RPT.SetRowCellValue(r + 3, GV_RPT.Columns(GV_RPT.Columns.Count - 2), NP_G)
                r += 4
            Next r
            'For C = 0 To GV_RPT.Columns.Count - 2
            '    For R = 1 To GV_RPT.RowCount - 1
            '        TOTAL_NOPARTE += ds.Tables(0).Rows(R)(C)
            '    Next R

            'Next C

        Catch ex As Exception
            Throw New Exception(ex.Message)
        End Try
    End Function

    Private Sub SimpleButton1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles SimpleButton1.Click
        Dim revision As String = Consulta_Dato("select revision from erp_ctrl_plan_rev where active = '1'", conexionERP)
        Dim ds As New DataSet
        Try
            Cursor = Cursors.WaitCursor
            GC_RPT.DataSource = Nothing
            GV_RPT.Columns.Clear()
            GridControl6.Visible = False
        '       GV_RPT.Dispose()
            '   GV_RPT = New DevExpress.XtraGrid.Views.grid.gridview()


            comments = New Dictionary(Of CommentCoordinates, String)()
          '  AddHandler GV_RPT.ShowGridMenu, AddressOf gv_ShowGrid
            AddHandler GV_RPT.CustomDrawCell, AddressOf gv_CustomDrawCell

            'Se crea el evento para el rowcellstyle del grid
            ' AddHandler GV_RPT.RowCellStyle, AddressOf BandedRowCellStyle

            If rg_tipo.SelectedIndex = 0 Then 'consulta global
                sql = "SP_AAIDS_MONITOR_PLAN_SHIFT '" & revision & "','" & _var_monitor_line & "','" & Date_plan_ini.DateTime.ToShortDateString & "','" & Date_plan_fin.DateTime.ToShortDateString & "','0'"
            Else
                sql = "SP_AAIDS_MONITOR_PLAN_SHIFT '" & revision & "','" & _var_monitor_line & "','" & Date_plan_ini.DateTime.ToShortDateString & "','" & Date_plan_fin.DateTime.ToShortDateString & "','" & CB_plan_turno.Text.Trim & "'"
            End If
            ds = Consulta_Datos(sql, conexionERP) 'CONSULTA LOS DATOS 



            Dim dt As DataTable
            dt = Llena_Datatable(ds)



            GC_RPT.DataSource = dt
            GV_RPT.Columns(0).Fixed = DevExpress.XtraGrid.Columns.FixedStyle.Left
            GV_RPT.Columns(1).Fixed = DevExpress.XtraGrid.Columns.FixedStyle.Left
            GV_RPT.Columns(GV_RPT.Columns.Count - 1).Fixed = DevExpress.XtraGrid.Columns.FixedStyle.Right
            GV_RPT.Columns(GV_RPT.Columns.Count - 2).Fixed = DevExpress.XtraGrid.Columns.FixedStyle.Right

            GV_RPT.Columns(0).AppearanceCell.BackColor = Color.LightGray
            GV_RPT.Columns(1).AppearanceCell.BackColor = Color.LightGray

            GV_RPT.Columns(GV_RPT.Columns.Count - 1).AppearanceCell.BackColor = Color.LightBlue
            GV_RPT.Columns(GV_RPT.Columns.Count - 2).AppearanceCell.BackColor = Color.LightBlue
            Agrega_Totales(dt)
             
            GV_RPT.BestFitColumns()

            Lbl_adherencia.Text = "Cumplimiento: " & GV_RPT.GetRowCellValue(GV_RPT.RowCount - 1, GV_RPT.Columns(GV_RPT.Columns.Count - 1))
            CargaComentarios()
            Cursor = Cursors.Default

        Catch ex As Exception
            Cursor = Cursors.Default
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub GV_RPT_RowCellStyle(ByVal sender As System.Object, ByVal e As DevExpress.XtraGrid.Views.Grid.RowCellStyleEventArgs) Handles GV_RPT.RowCellStyle
        Try
            Dim current_view As DevExpress.XtraGrid.Views.Grid.GridView
            current_view = sender
            If e.Column.ColumnHandle > 1 And e.Column.ColumnHandle < GV_RPT.Columns.Count - 2 Then
                If current_view.Columns(e.Column.ColumnHandle).Name.ToString.Replace("col", "") < fecha_actual Then

                    If e.RowHandle > 1 Then
                        If current_view.GetRowCellValue(e.RowHandle, "Product_no") = "     REAL" Then
                            If e.CellValue = 0 And current_view.GetRowCellValue(e.RowHandle - 1, GV_RPT.Columns(e.Column.ColumnHandle)) > 0 Then
                                e.Appearance.BackColor = Color.Gold


                            End If
                        End If
                    End If

                    If e.CellValue.ToString <> "" And e.RowHandle < GV_RPT.RowCount - 1 Then
                        If Convert.ToInt32(e.CellValue) < 0 Then
                            e.Appearance.ForeColor = Color.Red
                        End If
                    End If
                End If
            End If



        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try

    End Sub

    Private Sub GV_RPT_RowStyle(ByVal sender As System.Object, ByVal e As DevExpress.XtraGrid.Views.Grid.RowStyleEventArgs) Handles GV_RPT.RowStyle
        If e.RowHandle > GV_RPT.RowCount - 6 Then
            e.Appearance.BackColor = Color.LightBlue
        End If
    End Sub
End Class

Public Structure CommentCoordinates
    Public Sub New(ByVal rowIndex As Integer, ByVal columnName As String)
        Me.RowIndex = rowIndex
        Me.ColumnName = columnName
    End Sub
    Public RowIndex As Integer
    Public ColumnName As String
End Structure