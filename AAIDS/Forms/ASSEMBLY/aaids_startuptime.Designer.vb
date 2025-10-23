<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class aaids_startuptime
    Inherits System.Windows.Forms.Form

    'Form reemplaza a Dispose para limpiar la lista de componentes.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Requerido por el Diseñador de Windows Forms
    Private components As System.ComponentModel.IContainer

    'NOTA: el Diseñador de Windows Forms necesita el siguiente procedimiento
    'Se puede modificar usando el Diseñador de Windows Forms.  
    'No lo modifique con el editor de código.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container
        Dim XyDiagram1 As DevExpress.XtraCharts.XYDiagram = New DevExpress.XtraCharts.XYDiagram
        Dim RectangleGradientFillOptions1 As DevExpress.XtraCharts.RectangleGradientFillOptions = New DevExpress.XtraCharts.RectangleGradientFillOptions
        Dim Series1 As DevExpress.XtraCharts.Series = New DevExpress.XtraCharts.Series
        Dim SideBySideBarSeriesLabel1 As DevExpress.XtraCharts.SideBySideBarSeriesLabel = New DevExpress.XtraCharts.SideBySideBarSeriesLabel
        Dim OverlappingOptions1 As DevExpress.XtraCharts.OverlappingOptions = New DevExpress.XtraCharts.OverlappingOptions
        Dim PointOptions1 As DevExpress.XtraCharts.PointOptions = New DevExpress.XtraCharts.PointOptions
        Dim SideBySideBarSeriesLabel2 As DevExpress.XtraCharts.SideBySideBarSeriesLabel = New DevExpress.XtraCharts.SideBySideBarSeriesLabel
        Dim ChartTitle1 As DevExpress.XtraCharts.ChartTitle = New DevExpress.XtraCharts.ChartTitle
        Me.ChartControl1 = New DevExpress.XtraCharts.ChartControl
        Me.Timer_startup = New System.Windows.Forms.Timer(Me.components)
        CType(Me.ChartControl1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(XyDiagram1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Series1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(SideBySideBarSeriesLabel1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(OverlappingOptions1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(SideBySideBarSeriesLabel2, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'ChartControl1
        '
        XyDiagram1.AxisX.Label.Angle = 15
        XyDiagram1.AxisX.Label.Antialiasing = True
        XyDiagram1.AxisX.Range.Auto = False
        XyDiagram1.AxisX.Range.MaxValueSerializable = "Max"
        XyDiagram1.AxisX.Range.MinValueSerializable = "Min"
        XyDiagram1.AxisX.Range.ScrollingRange.SideMarginsEnabled = True
        XyDiagram1.AxisX.Range.SideMarginsEnabled = True
        XyDiagram1.AxisX.VisibleInPanesSerializable = "-1"
        XyDiagram1.AxisY.Color = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer))
        XyDiagram1.AxisY.DateTimeGridAlignment = DevExpress.XtraCharts.DateTimeMeasurementUnit.Minute
        XyDiagram1.AxisY.DateTimeMeasureUnit = DevExpress.XtraCharts.DateTimeMeasurementUnit.Minute
        XyDiagram1.AxisY.DateTimeOptions.Format = DevExpress.XtraCharts.DateTimeFormat.ShortTime
        XyDiagram1.AxisY.GridSpacingAuto = False
        XyDiagram1.AxisY.Label.Visible = False
        XyDiagram1.AxisY.MinorCount = 1
        XyDiagram1.AxisY.Range.ScrollingRange.Auto = False
        XyDiagram1.AxisY.Range.ScrollingRange.MaxValueSerializable = "12/07/2010 08:00:00.000"
        XyDiagram1.AxisY.Range.ScrollingRange.MinValueInternal = -1.2
        XyDiagram1.AxisY.Range.ScrollingRange.SideMarginsEnabled = True
        XyDiagram1.AxisY.Range.SideMarginsEnabled = True
        XyDiagram1.AxisY.Visible = False
        XyDiagram1.AxisY.VisibleInPanesSerializable = "-1"
        XyDiagram1.DefaultPane.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        XyDiagram1.PaneDistance = 5
        Me.ChartControl1.Diagram = XyDiagram1
        Me.ChartControl1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.ChartControl1.FillStyle.FillMode = DevExpress.XtraCharts.FillMode.Gradient
        RectangleGradientFillOptions1.Color2 = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.ChartControl1.FillStyle.Options = RectangleGradientFillOptions1
        Me.ChartControl1.Legend.MaxHorizontalPercentage = 40
        Me.ChartControl1.Legend.Visible = False
        Me.ChartControl1.Location = New System.Drawing.Point(0, 0)
        Me.ChartControl1.Name = "ChartControl1"
        SideBySideBarSeriesLabel1.LineVisible = True
        OverlappingOptions1.ResolveOverlapping = True
        SideBySideBarSeriesLabel1.OverlappingOptions = OverlappingOptions1
        SideBySideBarSeriesLabel1.OverlappingOptionsTypeName = "OverlappingOptions"
        Series1.Label = SideBySideBarSeriesLabel1
        Series1.Name = "StartUp"
        PointOptions1.ValueDateTimeOptions.Format = DevExpress.XtraCharts.DateTimeFormat.ShortTime
        Series1.PointOptions = PointOptions1
        Series1.ValueScaleType = DevExpress.XtraCharts.ScaleType.DateTime
        Me.ChartControl1.SeriesSerializable = New DevExpress.XtraCharts.Series() {Series1}
        SideBySideBarSeriesLabel2.LineVisible = True
        SideBySideBarSeriesLabel2.OverlappingOptionsTypeName = "OverlappingOptions"
        Me.ChartControl1.SeriesTemplate.Label = SideBySideBarSeriesLabel2
        Me.ChartControl1.Size = New System.Drawing.Size(1161, 715)
        Me.ChartControl1.TabIndex = 0
        ChartTitle1.Text = "StartUpTime"
        Me.ChartControl1.Titles.AddRange(New DevExpress.XtraCharts.ChartTitle() {ChartTitle1})
        '
        'Timer_startup
        '
        Me.Timer_startup.Interval = 30000
        '
        'aaids_startuptime
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1161, 715)
        Me.ControlBox = False
        Me.Controls.Add(Me.ChartControl1)
        Me.Name = "aaids_startuptime"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        CType(XyDiagram1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(OverlappingOptions1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(SideBySideBarSeriesLabel1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Series1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(SideBySideBarSeriesLabel2, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ChartControl1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents ChartControl1 As DevExpress.XtraCharts.ChartControl
    Friend WithEvents Timer_startup As System.Windows.Forms.Timer
End Class
