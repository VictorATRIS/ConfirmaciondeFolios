<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class aaids_monitor_defects
    Inherits DevExpress.XtraEditors.XtraForm

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        If disposing AndAlso components IsNot Nothing Then
            components.Dispose()
        End If
        MyBase.Dispose(disposing)
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Dim XyDiagram8 As DevExpress.XtraCharts.XYDiagram = New DevExpress.XtraCharts.XYDiagram
        Dim RectangleGradientFillOptions8 As DevExpress.XtraCharts.RectangleGradientFillOptions = New DevExpress.XtraCharts.RectangleGradientFillOptions
        Dim Series8 As DevExpress.XtraCharts.Series = New DevExpress.XtraCharts.Series
        Dim SideBySideBarSeriesLabel15 As DevExpress.XtraCharts.SideBySideBarSeriesLabel = New DevExpress.XtraCharts.SideBySideBarSeriesLabel
        Dim SideBySideBarSeriesLabel16 As DevExpress.XtraCharts.SideBySideBarSeriesLabel = New DevExpress.XtraCharts.SideBySideBarSeriesLabel
        Dim ChartTitle8 As DevExpress.XtraCharts.ChartTitle = New DevExpress.XtraCharts.ChartTitle
        Me.GroupControl1 = New DevExpress.XtraEditors.GroupControl
        Me.Btn_consultar = New DevExpress.XtraEditors.SimpleButton
        Me.Lbl_dias_tna = New DevExpress.XtraEditors.LabelControl
        Me.LabelControl5 = New DevExpress.XtraEditors.LabelControl
        Me.Lbl_tot_defectos = New DevExpress.XtraEditors.LabelControl
        Me.LabelControl4 = New DevExpress.XtraEditors.LabelControl
        Me.Date_final = New DevExpress.XtraEditors.DateEdit
        Me.Date_inicial = New DevExpress.XtraEditors.DateEdit
        Me.LabelControl2 = New DevExpress.XtraEditors.LabelControl
        Me.LabelControl1 = New DevExpress.XtraEditors.LabelControl
        Me.GridControl1 = New DevExpress.XtraGrid.GridControl
        Me.GridView1 = New DevExpress.XtraGrid.Views.Grid.GridView
        Me.XtraTabControl1 = New DevExpress.XtraTab.XtraTabControl
        Me.XtraTabPage1 = New DevExpress.XtraTab.XtraTabPage
        Me.XtraTabPage2 = New DevExpress.XtraTab.XtraTabPage
        Me.ChartControl1 = New DevExpress.XtraCharts.ChartControl
        Me.GroupControl2 = New DevExpress.XtraEditors.GroupControl
        Me.CB_año = New DevExpress.XtraEditors.ComboBoxEdit
        Me.Btn_grafico_consultar = New DevExpress.XtraEditors.SimpleButton
        Me.LabelControl10 = New DevExpress.XtraEditors.LabelControl
        CType(Me.GroupControl1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupControl1.SuspendLayout()
        CType(Me.Date_final.Properties.VistaTimeProperties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Date_final.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Date_inicial.Properties.VistaTimeProperties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Date_inicial.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.GridControl1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.GridView1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.XtraTabControl1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.XtraTabControl1.SuspendLayout()
        Me.XtraTabPage1.SuspendLayout()
        Me.XtraTabPage2.SuspendLayout()
        CType(Me.ChartControl1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(XyDiagram8, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Series8, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(SideBySideBarSeriesLabel15, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(SideBySideBarSeriesLabel16, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.GroupControl2, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupControl2.SuspendLayout()
        CType(Me.CB_año.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'GroupControl1
        '
        Me.GroupControl1.Controls.Add(Me.Btn_consultar)
        Me.GroupControl1.Controls.Add(Me.Lbl_dias_tna)
        Me.GroupControl1.Controls.Add(Me.LabelControl5)
        Me.GroupControl1.Controls.Add(Me.Lbl_tot_defectos)
        Me.GroupControl1.Controls.Add(Me.LabelControl4)
        Me.GroupControl1.Controls.Add(Me.Date_final)
        Me.GroupControl1.Controls.Add(Me.Date_inicial)
        Me.GroupControl1.Controls.Add(Me.LabelControl2)
        Me.GroupControl1.Controls.Add(Me.LabelControl1)
        Me.GroupControl1.Dock = System.Windows.Forms.DockStyle.Top
        Me.GroupControl1.Location = New System.Drawing.Point(0, 0)
        Me.GroupControl1.Name = "GroupControl1"
        Me.GroupControl1.Size = New System.Drawing.Size(1231, 75)
        Me.GroupControl1.TabIndex = 1
        Me.GroupControl1.Text = "Opciones de Consulta"
        '
        'Btn_consultar
        '
        Me.Btn_consultar.Location = New System.Drawing.Point(635, 36)
        Me.Btn_consultar.Name = "Btn_consultar"
        Me.Btn_consultar.Size = New System.Drawing.Size(87, 23)
        Me.Btn_consultar.TabIndex = 10
        Me.Btn_consultar.Text = "Consultar"
        '
        'Lbl_dias_tna
        '
        Me.Lbl_dias_tna.Appearance.Font = New System.Drawing.Font("Tahoma", 28.0!, System.Drawing.FontStyle.Bold)
        Me.Lbl_dias_tna.Appearance.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.Lbl_dias_tna.Appearance.Options.UseFont = True
        Me.Lbl_dias_tna.Appearance.Options.UseForeColor = True
        Me.Lbl_dias_tna.Location = New System.Drawing.Point(988, 29)
        Me.Lbl_dias_tna.Name = "Lbl_dias_tna"
        Me.Lbl_dias_tna.Size = New System.Drawing.Size(48, 45)
        Me.Lbl_dias_tna.TabIndex = 9
        Me.Lbl_dias_tna.Text = "00"
        '
        'LabelControl5
        '
        Me.LabelControl5.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Bold)
        Me.LabelControl5.Appearance.Options.UseFont = True
        Me.LabelControl5.Location = New System.Drawing.Point(911, 42)
        Me.LabelControl5.Name = "LabelControl5"
        Me.LabelControl5.Size = New System.Drawing.Size(71, 13)
        Me.LabelControl5.TabIndex = 8
        Me.LabelControl5.Text = "Dias sin TNA:"
        '
        'Lbl_tot_defectos
        '
        Me.Lbl_tot_defectos.Appearance.Font = New System.Drawing.Font("Tahoma", 28.0!, System.Drawing.FontStyle.Bold)
        Me.Lbl_tot_defectos.Appearance.ForeColor = System.Drawing.Color.Red
        Me.Lbl_tot_defectos.Appearance.Options.UseFont = True
        Me.Lbl_tot_defectos.Appearance.Options.UseForeColor = True
        Me.Lbl_tot_defectos.Location = New System.Drawing.Point(823, 29)
        Me.Lbl_tot_defectos.Name = "Lbl_tot_defectos"
        Me.Lbl_tot_defectos.Size = New System.Drawing.Size(48, 45)
        Me.Lbl_tot_defectos.TabIndex = 7
        Me.Lbl_tot_defectos.Text = "00"
        '
        'LabelControl4
        '
        Me.LabelControl4.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Bold)
        Me.LabelControl4.Appearance.Options.UseFont = True
        Me.LabelControl4.Location = New System.Drawing.Point(732, 44)
        Me.LabelControl4.Name = "LabelControl4"
        Me.LabelControl4.Size = New System.Drawing.Size(85, 13)
        Me.LabelControl4.TabIndex = 6
        Me.LabelControl4.Text = "Total Defectos:"
        '
        'Date_final
        '
        Me.Date_final.EditValue = Nothing
        Me.Date_final.Location = New System.Drawing.Point(279, 33)
        Me.Date_final.Name = "Date_final"
        Me.Date_final.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.Date_final.Properties.VistaTimeProperties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton})
        Me.Date_final.Size = New System.Drawing.Size(108, 20)
        Me.Date_final.TabIndex = 3
        '
        'Date_inicial
        '
        Me.Date_inicial.EditValue = Nothing
        Me.Date_inicial.Location = New System.Drawing.Point(84, 33)
        Me.Date_inicial.Name = "Date_inicial"
        Me.Date_inicial.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.Date_inicial.Properties.VistaTimeProperties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton})
        Me.Date_inicial.Size = New System.Drawing.Size(108, 20)
        Me.Date_inicial.TabIndex = 2
        '
        'LabelControl2
        '
        Me.LabelControl2.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Bold)
        Me.LabelControl2.Appearance.Options.UseFont = True
        Me.LabelControl2.Location = New System.Drawing.Point(208, 36)
        Me.LabelControl2.Name = "LabelControl2"
        Me.LabelControl2.Size = New System.Drawing.Size(65, 13)
        Me.LabelControl2.TabIndex = 1
        Me.LabelControl2.Text = "Fecha Final:"
        '
        'LabelControl1
        '
        Me.LabelControl1.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Bold)
        Me.LabelControl1.Appearance.Options.UseFont = True
        Me.LabelControl1.Location = New System.Drawing.Point(5, 36)
        Me.LabelControl1.Name = "LabelControl1"
        Me.LabelControl1.Size = New System.Drawing.Size(73, 13)
        Me.LabelControl1.TabIndex = 0
        Me.LabelControl1.Text = "Fecha Inicial:"
        '
        'GridControl1
        '
        Me.GridControl1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.GridControl1.Location = New System.Drawing.Point(0, 75)
        Me.GridControl1.MainView = Me.GridView1
        Me.GridControl1.Name = "GridControl1"
        Me.GridControl1.Size = New System.Drawing.Size(1231, 517)
        Me.GridControl1.TabIndex = 2
        Me.GridControl1.ViewCollection.AddRange(New DevExpress.XtraGrid.Views.Base.BaseView() {Me.GridView1})
        '
        'GridView1
        '
        Me.GridView1.Appearance.Row.Font = New System.Drawing.Font("Tahoma", 13.0!)
        Me.GridView1.Appearance.Row.ForeColor = System.Drawing.Color.Blue
        Me.GridView1.Appearance.Row.Options.UseFont = True
        Me.GridView1.Appearance.Row.Options.UseForeColor = True
        Me.GridView1.GridControl = Me.GridControl1
        Me.GridView1.Name = "GridView1"
        Me.GridView1.OptionsSelection.MultiSelect = True
        Me.GridView1.OptionsView.ShowGroupPanel = False
        Me.GridView1.RowHeight = 90
        '
        'XtraTabControl1
        '
        Me.XtraTabControl1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.XtraTabControl1.Location = New System.Drawing.Point(0, 0)
        Me.XtraTabControl1.Name = "XtraTabControl1"
        Me.XtraTabControl1.SelectedTabPage = Me.XtraTabPage1
        Me.XtraTabControl1.Size = New System.Drawing.Size(1240, 623)
        Me.XtraTabControl1.TabIndex = 3
        Me.XtraTabControl1.TabPages.AddRange(New DevExpress.XtraTab.XtraTabPage() {Me.XtraTabPage1, Me.XtraTabPage2})
        '
        'XtraTabPage1
        '
        Me.XtraTabPage1.Controls.Add(Me.GridControl1)
        Me.XtraTabPage1.Controls.Add(Me.GroupControl1)
        Me.XtraTabPage1.Name = "XtraTabPage1"
        Me.XtraTabPage1.Size = New System.Drawing.Size(1231, 592)
        Me.XtraTabPage1.Text = "Tabla de Defectos"
        '
        'XtraTabPage2
        '
        Me.XtraTabPage2.Controls.Add(Me.ChartControl1)
        Me.XtraTabPage2.Controls.Add(Me.GroupControl2)
        Me.XtraTabPage2.Name = "XtraTabPage2"
        Me.XtraTabPage2.Size = New System.Drawing.Size(1231, 592)
        Me.XtraTabPage2.Text = "Grafico de Defectos"
        '
        'ChartControl1
        '
        XyDiagram8.AxisX.Label.Staggered = True
        XyDiagram8.AxisX.Range.ScrollingRange.SideMarginsEnabled = True
        XyDiagram8.AxisX.Range.SideMarginsEnabled = True
        XyDiagram8.AxisX.Tickmarks.MinorVisible = False
        XyDiagram8.AxisX.VisibleInPanesSerializable = "-1"
        XyDiagram8.AxisY.Range.ScrollingRange.SideMarginsEnabled = True
        XyDiagram8.AxisY.Range.SideMarginsEnabled = True
        XyDiagram8.AxisY.Tickmarks.MinorVisible = False
        XyDiagram8.AxisY.VisibleInPanesSerializable = "-1"
        Me.ChartControl1.Diagram = XyDiagram8
        Me.ChartControl1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.ChartControl1.FillStyle.FillMode = DevExpress.XtraCharts.FillMode.Gradient
        RectangleGradientFillOptions8.Color2 = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.ChartControl1.FillStyle.Options = RectangleGradientFillOptions8
        Me.ChartControl1.Legend.AlignmentHorizontal = DevExpress.XtraCharts.LegendAlignmentHorizontal.Right
        Me.ChartControl1.Location = New System.Drawing.Point(0, 65)
        Me.ChartControl1.Name = "ChartControl1"
        Me.ChartControl1.PaletteName = "Palette 1"
        Me.ChartControl1.PaletteRepository.Add("Palette 1", New DevExpress.XtraCharts.Palette("Palette 1", DevExpress.XtraCharts.PaletteScaleMode.Repeat, New DevExpress.XtraCharts.PaletteEntry() {New DevExpress.XtraCharts.PaletteEntry(System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(255, Byte), Integer)), System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(255, Byte), Integer)))}))
        SideBySideBarSeriesLabel15.LineVisible = True
        SideBySideBarSeriesLabel15.OverlappingOptionsTypeName = "OverlappingOptions"
        Series8.Label = SideBySideBarSeriesLabel15
        Series8.Name = "Defectos"
        Me.ChartControl1.SeriesSerializable = New DevExpress.XtraCharts.Series() {Series8}
        SideBySideBarSeriesLabel16.LineVisible = True
        SideBySideBarSeriesLabel16.OverlappingOptionsTypeName = "OverlappingOptions"
        Me.ChartControl1.SeriesTemplate.Label = SideBySideBarSeriesLabel16
        Me.ChartControl1.Size = New System.Drawing.Size(1231, 527)
        Me.ChartControl1.TabIndex = 3
        ChartTitle8.Text = "Grafico de Defectos"
        Me.ChartControl1.Titles.AddRange(New DevExpress.XtraCharts.ChartTitle() {ChartTitle8})
        '
        'GroupControl2
        '
        Me.GroupControl2.Controls.Add(Me.CB_año)
        Me.GroupControl2.Controls.Add(Me.Btn_grafico_consultar)
        Me.GroupControl2.Controls.Add(Me.LabelControl10)
        Me.GroupControl2.Dock = System.Windows.Forms.DockStyle.Top
        Me.GroupControl2.Location = New System.Drawing.Point(0, 0)
        Me.GroupControl2.Name = "GroupControl2"
        Me.GroupControl2.Size = New System.Drawing.Size(1231, 65)
        Me.GroupControl2.TabIndex = 2
        Me.GroupControl2.Text = "Opciones de Consulta"
        '
        'CB_año
        '
        Me.CB_año.Location = New System.Drawing.Point(354, 26)
        Me.CB_año.Name = "CB_año"
        Me.CB_año.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.CB_año.Properties.Items.AddRange(New Object() {"2011", "2012", "2013", "2014"})
        Me.CB_año.Size = New System.Drawing.Size(77, 20)
        Me.CB_año.TabIndex = 11
        '
        'Btn_grafico_consultar
        '
        Me.Btn_grafico_consultar.Location = New System.Drawing.Point(454, 23)
        Me.Btn_grafico_consultar.Name = "Btn_grafico_consultar"
        Me.Btn_grafico_consultar.Size = New System.Drawing.Size(93, 23)
        Me.Btn_grafico_consultar.TabIndex = 10
        Me.Btn_grafico_consultar.Text = "Consultar"
        '
        'LabelControl10
        '
        Me.LabelControl10.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Bold)
        Me.LabelControl10.Appearance.Options.UseFont = True
        Me.LabelControl10.Location = New System.Drawing.Point(323, 29)
        Me.LabelControl10.Name = "LabelControl10"
        Me.LabelControl10.Size = New System.Drawing.Size(25, 13)
        Me.LabelControl10.TabIndex = 0
        Me.LabelControl10.Text = "Año:"
        '
        'aaids_monitor_defects
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1240, 623)
        Me.Controls.Add(Me.XtraTabControl1)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D
        Me.Name = "aaids_monitor_defects"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "AAIDS"
        Me.WindowState = System.Windows.Forms.FormWindowState.Maximized
        CType(Me.GroupControl1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupControl1.ResumeLayout(False)
        Me.GroupControl1.PerformLayout()
        CType(Me.Date_final.Properties.VistaTimeProperties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Date_final.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Date_inicial.Properties.VistaTimeProperties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Date_inicial.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.GridControl1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.GridView1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.XtraTabControl1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.XtraTabControl1.ResumeLayout(False)
        Me.XtraTabPage1.ResumeLayout(False)
        Me.XtraTabPage2.ResumeLayout(False)
        CType(XyDiagram8, System.ComponentModel.ISupportInitialize).EndInit()
        CType(SideBySideBarSeriesLabel15, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Series8, System.ComponentModel.ISupportInitialize).EndInit()
        CType(SideBySideBarSeriesLabel16, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ChartControl1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.GroupControl2, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupControl2.ResumeLayout(False)
        Me.GroupControl2.PerformLayout()
        CType(Me.CB_año.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents GroupControl1 As DevExpress.XtraEditors.GroupControl
    Friend WithEvents Btn_consultar As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents Lbl_dias_tna As DevExpress.XtraEditors.LabelControl
    Friend WithEvents LabelControl5 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents Lbl_tot_defectos As DevExpress.XtraEditors.LabelControl
    Friend WithEvents LabelControl4 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents Date_final As DevExpress.XtraEditors.DateEdit
    Friend WithEvents Date_inicial As DevExpress.XtraEditors.DateEdit
    Friend WithEvents LabelControl2 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents LabelControl1 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents GridControl1 As DevExpress.XtraGrid.GridControl
    Friend WithEvents GridView1 As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents XtraTabControl1 As DevExpress.XtraTab.XtraTabControl
    Friend WithEvents XtraTabPage1 As DevExpress.XtraTab.XtraTabPage
    Friend WithEvents XtraTabPage2 As DevExpress.XtraTab.XtraTabPage
    Friend WithEvents ChartControl1 As DevExpress.XtraCharts.ChartControl
    Friend WithEvents GroupControl2 As DevExpress.XtraEditors.GroupControl
    Friend WithEvents Btn_grafico_consultar As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents LabelControl10 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents CB_año As DevExpress.XtraEditors.ComboBoxEdit
End Class
