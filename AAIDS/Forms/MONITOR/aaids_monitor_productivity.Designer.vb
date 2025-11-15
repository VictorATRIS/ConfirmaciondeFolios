<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class aaids_monitor_productivity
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
        Dim PointSeriesLabel15 As DevExpress.XtraCharts.PointSeriesLabel = New DevExpress.XtraCharts.PointSeriesLabel
        Dim PointOverlappingOptions8 As DevExpress.XtraCharts.PointOverlappingOptions = New DevExpress.XtraCharts.PointOverlappingOptions
        Dim PointOptions15 As DevExpress.XtraCharts.PointOptions = New DevExpress.XtraCharts.PointOptions
        Dim PointOptions16 As DevExpress.XtraCharts.PointOptions = New DevExpress.XtraCharts.PointOptions
        Dim LineSeriesView15 As DevExpress.XtraCharts.LineSeriesView = New DevExpress.XtraCharts.LineSeriesView
        Dim PointSeriesLabel16 As DevExpress.XtraCharts.PointSeriesLabel = New DevExpress.XtraCharts.PointSeriesLabel
        Dim LineSeriesView16 As DevExpress.XtraCharts.LineSeriesView = New DevExpress.XtraCharts.LineSeriesView
        Dim ChartTitle8 As DevExpress.XtraCharts.ChartTitle = New DevExpress.XtraCharts.ChartTitle
        Me.GroupControl1 = New DevExpress.XtraEditors.GroupControl
        Me.Btn_consultar = New DevExpress.XtraEditors.SimpleButton
        Me.CB_turno = New DevExpress.XtraEditors.ComboBoxEdit
        Me.LabelControl3 = New DevExpress.XtraEditors.LabelControl
        Me.Date_final = New DevExpress.XtraEditors.DateEdit
        Me.LabelControl2 = New DevExpress.XtraEditors.LabelControl
        Me.Date_inicial = New DevExpress.XtraEditors.DateEdit
        Me.LabelControl1 = New DevExpress.XtraEditors.LabelControl
        Me.ChartControl1 = New DevExpress.XtraCharts.ChartControl
        CType(Me.GroupControl1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupControl1.SuspendLayout()
        CType(Me.CB_turno.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Date_final.Properties.VistaTimeProperties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Date_final.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Date_inicial.Properties.VistaTimeProperties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Date_inicial.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ChartControl1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(XyDiagram8, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Series8, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(PointSeriesLabel15, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(PointOverlappingOptions8, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(LineSeriesView15, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(PointSeriesLabel16, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(LineSeriesView16, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'GroupControl1
        '
        Me.GroupControl1.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.GroupControl1.AppearanceCaption.Font = New System.Drawing.Font("Tahoma", 10.0!)
        Me.GroupControl1.AppearanceCaption.Options.UseFont = True
        Me.GroupControl1.Controls.Add(Me.Btn_consultar)
        Me.GroupControl1.Controls.Add(Me.CB_turno)
        Me.GroupControl1.Controls.Add(Me.LabelControl3)
        Me.GroupControl1.Controls.Add(Me.Date_final)
        Me.GroupControl1.Controls.Add(Me.LabelControl2)
        Me.GroupControl1.Controls.Add(Me.Date_inicial)
        Me.GroupControl1.Controls.Add(Me.LabelControl1)
        Me.GroupControl1.Location = New System.Drawing.Point(1, 1)
        Me.GroupControl1.Name = "GroupControl1"
        Me.GroupControl1.Size = New System.Drawing.Size(1002, 60)
        Me.GroupControl1.TabIndex = 0
        Me.GroupControl1.Text = "Tendencia de Productividad"
        '
        'Btn_consultar
        '
        Me.Btn_consultar.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.Btn_consultar.Location = New System.Drawing.Point(723, 27)
        Me.Btn_consultar.Name = "Btn_consultar"
        Me.Btn_consultar.Size = New System.Drawing.Size(75, 23)
        Me.Btn_consultar.TabIndex = 6
        Me.Btn_consultar.Text = "Consultar"
        '
        'CB_turno
        '
        Me.CB_turno.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.CB_turno.EditValue = "1"
        Me.CB_turno.Location = New System.Drawing.Point(632, 30)
        Me.CB_turno.Name = "CB_turno"
        Me.CB_turno.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.CB_turno.Properties.Items.AddRange(New Object() {"1", "2"})
        Me.CB_turno.Size = New System.Drawing.Size(49, 20)
        Me.CB_turno.TabIndex = 5
        '
        'LabelControl3
        '
        Me.LabelControl3.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.LabelControl3.Location = New System.Drawing.Point(593, 32)
        Me.LabelControl3.Name = "LabelControl3"
        Me.LabelControl3.Size = New System.Drawing.Size(32, 13)
        Me.LabelControl3.TabIndex = 4
        Me.LabelControl3.Text = "Turno:"
        '
        'Date_final
        '
        Me.Date_final.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.Date_final.EditValue = Nothing
        Me.Date_final.Location = New System.Drawing.Point(439, 29)
        Me.Date_final.Name = "Date_final"
        Me.Date_final.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.Date_final.Properties.VistaTimeProperties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton})
        Me.Date_final.Size = New System.Drawing.Size(100, 20)
        Me.Date_final.TabIndex = 3
        '
        'LabelControl2
        '
        Me.LabelControl2.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.LabelControl2.Location = New System.Drawing.Point(377, 33)
        Me.LabelControl2.Name = "LabelControl2"
        Me.LabelControl2.Size = New System.Drawing.Size(56, 13)
        Me.LabelControl2.TabIndex = 2
        Me.LabelControl2.Text = "Fecha final:"
        '
        'Date_inicial
        '
        Me.Date_inicial.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.Date_inicial.EditValue = Nothing
        Me.Date_inicial.Location = New System.Drawing.Point(230, 29)
        Me.Date_inicial.Name = "Date_inicial"
        Me.Date_inicial.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.Date_inicial.Properties.VistaTimeProperties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton})
        Me.Date_inicial.Size = New System.Drawing.Size(100, 20)
        Me.Date_inicial.TabIndex = 1
        '
        'LabelControl1
        '
        Me.LabelControl1.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.LabelControl1.Location = New System.Drawing.Point(163, 33)
        Me.LabelControl1.Name = "LabelControl1"
        Me.LabelControl1.Size = New System.Drawing.Size(61, 13)
        Me.LabelControl1.TabIndex = 0
        Me.LabelControl1.Text = "Fecha inicial:"
        '
        'ChartControl1
        '
        Me.ChartControl1.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
                    Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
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
        Me.ChartControl1.FillStyle.FillMode = DevExpress.XtraCharts.FillMode.Gradient
        RectangleGradientFillOptions8.Color2 = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.ChartControl1.FillStyle.Options = RectangleGradientFillOptions8
        Me.ChartControl1.Legend.AlignmentHorizontal = DevExpress.XtraCharts.LegendAlignmentHorizontal.Right
        Me.ChartControl1.Location = New System.Drawing.Point(1, 57)
        Me.ChartControl1.Name = "ChartControl1"
        Me.ChartControl1.PaletteName = "Palette 1"
        Me.ChartControl1.PaletteRepository.Add("Palette 1", New DevExpress.XtraCharts.Palette("Palette 1", DevExpress.XtraCharts.PaletteScaleMode.Repeat, New DevExpress.XtraCharts.PaletteEntry() {New DevExpress.XtraCharts.PaletteEntry(System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(255, Byte), Integer)), System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(255, Byte), Integer)))}))
        PointSeriesLabel15.LineVisible = True
        PointOverlappingOptions8.Indent = 5
        PointOverlappingOptions8.ResolveOverlapping = True
        PointSeriesLabel15.OverlappingOptions = PointOverlappingOptions8
        PointSeriesLabel15.OverlappingOptionsTypeName = "PointOverlappingOptions"
        Series8.Label = PointSeriesLabel15
        Series8.LegendPointOptions = PointOptions15
        Series8.Name = "Productividad"
        PointOptions16.ValueNumericOptions.Format = DevExpress.XtraCharts.NumericFormat.Number
        PointOptions16.ValueNumericOptions.Precision = 1
        Series8.PointOptions = PointOptions16
        Series8.SynchronizePointOptions = False
        Series8.View = LineSeriesView15
        Me.ChartControl1.SeriesSerializable = New DevExpress.XtraCharts.Series() {Series8}
        PointSeriesLabel16.LineVisible = True
        PointSeriesLabel16.OverlappingOptionsTypeName = "PointOverlappingOptions"
        Me.ChartControl1.SeriesTemplate.Label = PointSeriesLabel16
        Me.ChartControl1.SeriesTemplate.View = LineSeriesView16
        Me.ChartControl1.Size = New System.Drawing.Size(1002, 497)
        Me.ChartControl1.TabIndex = 1
        ChartTitle8.Text = "Productividad"
        Me.ChartControl1.Titles.AddRange(New DevExpress.XtraCharts.ChartTitle() {ChartTitle8})
        '
        'aaids_monitor_productivity
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1004, 554)
        Me.Controls.Add(Me.ChartControl1)
        Me.Controls.Add(Me.GroupControl1)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D
        Me.MaximizeBox = False
        Me.Name = "aaids_monitor_productivity"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "AAIDS"
        Me.WindowState = System.Windows.Forms.FormWindowState.Maximized
        CType(Me.GroupControl1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupControl1.ResumeLayout(False)
        Me.GroupControl1.PerformLayout()
        CType(Me.CB_turno.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Date_final.Properties.VistaTimeProperties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Date_final.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Date_inicial.Properties.VistaTimeProperties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Date_inicial.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(XyDiagram8, System.ComponentModel.ISupportInitialize).EndInit()
        CType(PointOverlappingOptions8, System.ComponentModel.ISupportInitialize).EndInit()
        CType(PointSeriesLabel15, System.ComponentModel.ISupportInitialize).EndInit()
        CType(LineSeriesView15, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Series8, System.ComponentModel.ISupportInitialize).EndInit()
        CType(PointSeriesLabel16, System.ComponentModel.ISupportInitialize).EndInit()
        CType(LineSeriesView16, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ChartControl1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents GroupControl1 As DevExpress.XtraEditors.GroupControl
    Friend WithEvents CB_turno As DevExpress.XtraEditors.ComboBoxEdit
    Friend WithEvents LabelControl3 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents Date_final As DevExpress.XtraEditors.DateEdit
    Friend WithEvents LabelControl2 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents Date_inicial As DevExpress.XtraEditors.DateEdit
    Friend WithEvents LabelControl1 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents Btn_consultar As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents ChartControl1 As DevExpress.XtraCharts.ChartControl
End Class
