<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class aaids_production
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
        Dim XyDiagram18 As DevExpress.XtraCharts.XYDiagram = New DevExpress.XtraCharts.XYDiagram
        Dim Series52 As DevExpress.XtraCharts.Series = New DevExpress.XtraCharts.Series
        Dim RangeBarSeriesLabel69 As DevExpress.XtraCharts.RangeBarSeriesLabel = New DevExpress.XtraCharts.RangeBarSeriesLabel
        Dim OverlappedRangeBarSeriesView69 As DevExpress.XtraCharts.OverlappedRangeBarSeriesView = New DevExpress.XtraCharts.OverlappedRangeBarSeriesView
        Dim Series53 As DevExpress.XtraCharts.Series = New DevExpress.XtraCharts.Series
        Dim RangeBarSeriesLabel70 As DevExpress.XtraCharts.RangeBarSeriesLabel = New DevExpress.XtraCharts.RangeBarSeriesLabel
        Dim OverlappedRangeBarSeriesView70 As DevExpress.XtraCharts.OverlappedRangeBarSeriesView = New DevExpress.XtraCharts.OverlappedRangeBarSeriesView
        Dim Series54 As DevExpress.XtraCharts.Series = New DevExpress.XtraCharts.Series
        Dim RangeBarSeriesLabel71 As DevExpress.XtraCharts.RangeBarSeriesLabel = New DevExpress.XtraCharts.RangeBarSeriesLabel
        Dim OverlappedRangeBarSeriesView71 As DevExpress.XtraCharts.OverlappedRangeBarSeriesView = New DevExpress.XtraCharts.OverlappedRangeBarSeriesView
        Dim RangeBarSeriesLabel72 As DevExpress.XtraCharts.RangeBarSeriesLabel = New DevExpress.XtraCharts.RangeBarSeriesLabel
        Dim OverlappedRangeBarSeriesView72 As DevExpress.XtraCharts.OverlappedRangeBarSeriesView = New DevExpress.XtraCharts.OverlappedRangeBarSeriesView
        Dim ChartTitle18 As DevExpress.XtraCharts.ChartTitle = New DevExpress.XtraCharts.ChartTitle
        Me.Timer_produccion = New System.Windows.Forms.Timer(Me.components)
        Me.ChartControl2 = New DevExpress.XtraCharts.ChartControl
        Me.Label3 = New System.Windows.Forms.Label
        Me.Label2 = New System.Windows.Forms.Label
        Me.Date_produccion = New DevExpress.XtraEditors.DateEdit
        Me.Label1 = New System.Windows.Forms.Label
        Me.CB_turno = New DevExpress.XtraEditors.ComboBoxEdit
        Me.CB_planta = New DevExpress.XtraEditors.ComboBoxEdit
        Me.Btn_aceptar = New DevExpress.XtraEditors.SimpleButton
        Me.Label4 = New System.Windows.Forms.Label
        Me.LookUp_area = New DevExpress.XtraEditors.LookUpEdit
        Me.Timer1 = New System.Windows.Forms.Timer(Me.components)
        Me.PnlTM = New System.Windows.Forms.Panel
        Me.lbl_tiempo = New System.Windows.Forms.Label
        Me.Label8 = New System.Windows.Forms.Label
        Me.lbl_Linea = New System.Windows.Forms.Label
        Me.Label6 = New System.Windows.Forms.Label
        Me.Label5 = New System.Windows.Forms.Label
        Me.Timer2 = New System.Windows.Forms.Timer(Me.components)
        CType(Me.ChartControl2, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(XyDiagram18, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Series52, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(RangeBarSeriesLabel69, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(OverlappedRangeBarSeriesView69, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Series53, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(RangeBarSeriesLabel70, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(OverlappedRangeBarSeriesView70, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Series54, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(RangeBarSeriesLabel71, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(OverlappedRangeBarSeriesView71, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(RangeBarSeriesLabel72, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(OverlappedRangeBarSeriesView72, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Date_produccion.Properties.VistaTimeProperties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Date_produccion.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.CB_turno.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.CB_planta.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.LookUp_area.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.PnlTM.SuspendLayout()
        Me.SuspendLayout()
        '
        'Timer_produccion
        '
        Me.Timer_produccion.Interval = 30000
        '
        'ChartControl2
        '
        XyDiagram18.AxisX.Label.Staggered = True
        XyDiagram18.AxisX.Range.ScrollingRange.SideMarginsEnabled = True
        XyDiagram18.AxisX.Range.SideMarginsEnabled = True
        XyDiagram18.AxisX.Tickmarks.MinorVisible = False
        XyDiagram18.AxisX.VisibleInPanesSerializable = "-1"
        XyDiagram18.AxisY.Range.ScrollingRange.SideMarginsEnabled = True
        XyDiagram18.AxisY.Range.SideMarginsEnabled = True
        XyDiagram18.AxisY.Tickmarks.MinorVisible = False
        XyDiagram18.AxisY.VisibleInPanesSerializable = "-1"
        Me.ChartControl2.Diagram = XyDiagram18
        Me.ChartControl2.Dock = System.Windows.Forms.DockStyle.Fill
        Me.ChartControl2.Legend.AlignmentHorizontal = DevExpress.XtraCharts.LegendAlignmentHorizontal.Right
        Me.ChartControl2.Location = New System.Drawing.Point(0, 0)
        Me.ChartControl2.Name = "ChartControl2"
        Me.ChartControl2.PaletteName = "Palette 1"
        Me.ChartControl2.PaletteRepository.Add("Palette 1", New DevExpress.XtraCharts.Palette("Palette 1", DevExpress.XtraCharts.PaletteScaleMode.Repeat, New DevExpress.XtraCharts.PaletteEntry() {New DevExpress.XtraCharts.PaletteEntry(System.Drawing.Color.Lime, System.Drawing.Color.Lime), New DevExpress.XtraCharts.PaletteEntry(System.Drawing.Color.FromArgb(CType(CType(221, Byte), Integer), CType(CType(111, Byte), Integer), CType(CType(0, Byte), Integer)), System.Drawing.Color.FromArgb(CType(CType(221, Byte), Integer), CType(CType(111, Byte), Integer), CType(CType(0, Byte), Integer))), New DevExpress.XtraCharts.PaletteEntry(System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(255, Byte), Integer)), System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(255, Byte), Integer)))}))
        RangeBarSeriesLabel69.OverlappingOptionsTypeName = "OverlappingOptions"
        RangeBarSeriesLabel69.Visible = False
        Series52.Label = RangeBarSeriesLabel69
        Series52.Name = "%Tot"
        Series52.View = OverlappedRangeBarSeriesView69
        RangeBarSeriesLabel70.Kind = DevExpress.XtraCharts.RangeBarLabelKind.MaxValueLabel
        RangeBarSeriesLabel70.OverlappingOptionsTypeName = "OverlappingOptions"
        RangeBarSeriesLabel70.Visible = False
        Series53.Label = RangeBarSeriesLabel70
        Series53.Name = "% Meta"
        Series53.View = OverlappedRangeBarSeriesView70
        RangeBarSeriesLabel71.Antialiasing = True
        RangeBarSeriesLabel71.Font = New System.Drawing.Font("Tahoma", 11.0!)
        RangeBarSeriesLabel71.Indent = 7
        RangeBarSeriesLabel71.Kind = DevExpress.XtraCharts.RangeBarLabelKind.MaxValueLabel
        RangeBarSeriesLabel71.OverlappingOptionsTypeName = "OverlappingOptions"
        Series54.Label = RangeBarSeriesLabel71
        Series54.Name = "% Real"
        OverlappedRangeBarSeriesView71.MaxValueMarker.Size = 8
        OverlappedRangeBarSeriesView71.MaxValueMarker.Visible = True
        Series54.View = OverlappedRangeBarSeriesView71
        Me.ChartControl2.SeriesSerializable = New DevExpress.XtraCharts.Series() {Series52, Series53, Series54}
        RangeBarSeriesLabel72.OverlappingOptionsTypeName = "OverlappingOptions"
        Me.ChartControl2.SeriesTemplate.Label = RangeBarSeriesLabel72
        Me.ChartControl2.SeriesTemplate.View = OverlappedRangeBarSeriesView72
        Me.ChartControl2.Size = New System.Drawing.Size(1282, 596)
        Me.ChartControl2.TabIndex = 9
        ChartTitle18.Alignment = System.Drawing.StringAlignment.Far
        ChartTitle18.Text = "Grafica de Produccion"
        Me.ChartControl2.Titles.AddRange(New DevExpress.XtraCharts.ChartTitle() {ChartTitle18})
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.BackColor = System.Drawing.Color.White
        Me.Label3.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.Location = New System.Drawing.Point(41, 18)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(47, 13)
        Me.Label3.TabIndex = 15
        Me.Label3.Text = "Planta:"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.BackColor = System.Drawing.Color.White
        Me.Label2.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.Location = New System.Drawing.Point(359, 18)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(44, 13)
        Me.Label2.TabIndex = 13
        Me.Label2.Text = "Turno:"
        '
        'Date_produccion
        '
        Me.Date_produccion.EditValue = Nothing
        Me.Date_produccion.Location = New System.Drawing.Point(223, 15)
        Me.Date_produccion.Name = "Date_produccion"
        Me.Date_produccion.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.Date_produccion.Properties.VistaTimeProperties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton})
        Me.Date_produccion.Size = New System.Drawing.Size(120, 20)
        Me.Date_produccion.TabIndex = 12
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.BackColor = System.Drawing.Color.White
        Me.Label1.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(181, 18)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(46, 13)
        Me.Label1.TabIndex = 10
        Me.Label1.Text = "Fecha:"
        '
        'CB_turno
        '
        Me.CB_turno.EditValue = "1"
        Me.CB_turno.Location = New System.Drawing.Point(402, 15)
        Me.CB_turno.Name = "CB_turno"
        Me.CB_turno.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.CB_turno.Properties.Items.AddRange(New Object() {"1", "2"})
        Me.CB_turno.Size = New System.Drawing.Size(62, 20)
        Me.CB_turno.TabIndex = 16
        '
        'CB_planta
        '
        Me.CB_planta.EditValue = "SAU"
        Me.CB_planta.Location = New System.Drawing.Point(94, 15)
        Me.CB_planta.Name = "CB_planta"
        Me.CB_planta.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.CB_planta.Properties.Items.AddRange(New Object() {"SAU", "CME", "FIM", "MAZ", "SNP", "JBO"})
        Me.CB_planta.Size = New System.Drawing.Size(81, 20)
        Me.CB_planta.TabIndex = 17
        '
        'Btn_aceptar
        '
        Me.Btn_aceptar.Location = New System.Drawing.Point(649, 12)
        Me.Btn_aceptar.Name = "Btn_aceptar"
        Me.Btn_aceptar.Size = New System.Drawing.Size(75, 23)
        Me.Btn_aceptar.TabIndex = 18
        Me.Btn_aceptar.Text = "Consultar"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.BackColor = System.Drawing.Color.White
        Me.Label4.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label4.Location = New System.Drawing.Point(492, 18)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(37, 13)
        Me.Label4.TabIndex = 19
        Me.Label4.Text = "Area:"
        '
        'LookUp_area
        '
        Me.LookUp_area.Location = New System.Drawing.Point(526, 15)
        Me.LookUp_area.Name = "LookUp_area"
        Me.LookUp_area.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.LookUp_area.Properties.NullText = ""
        Me.LookUp_area.Size = New System.Drawing.Size(93, 20)
        Me.LookUp_area.TabIndex = 20
        '
        'Timer1
        '
        Me.Timer1.Interval = 60000
        '
        'PnlTM
        '
        Me.PnlTM.BackColor = System.Drawing.Color.Black
        Me.PnlTM.Controls.Add(Me.lbl_tiempo)
        Me.PnlTM.Controls.Add(Me.Label8)
        Me.PnlTM.Controls.Add(Me.lbl_Linea)
        Me.PnlTM.Controls.Add(Me.Label6)
        Me.PnlTM.Controls.Add(Me.Label5)
        Me.PnlTM.Dock = System.Windows.Forms.DockStyle.Fill
        Me.PnlTM.Location = New System.Drawing.Point(0, 0)
        Me.PnlTM.Name = "PnlTM"
        Me.PnlTM.Size = New System.Drawing.Size(1282, 596)
        Me.PnlTM.TabIndex = 21
        Me.PnlTM.Visible = False
        '
        'lbl_tiempo
        '
        Me.lbl_tiempo.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lbl_tiempo.AutoSize = True
        Me.lbl_tiempo.Font = New System.Drawing.Font("Microsoft Sans Serif", 42.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbl_tiempo.ForeColor = System.Drawing.Color.White
        Me.lbl_tiempo.Location = New System.Drawing.Point(1086, 164)
        Me.lbl_tiempo.Name = "lbl_tiempo"
        Me.lbl_tiempo.Size = New System.Drawing.Size(205, 64)
        Me.lbl_tiempo.TabIndex = 4
        Me.lbl_tiempo.Text = "000.00"
        Me.lbl_tiempo.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'Label8
        '
        Me.Label8.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Label8.AutoSize = True
        Me.Label8.Font = New System.Drawing.Font("Microsoft Sans Serif", 43.0!, System.Drawing.FontStyle.Bold)
        Me.Label8.ForeColor = System.Drawing.Color.Yellow
        Me.Label8.Location = New System.Drawing.Point(986, 93)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(296, 67)
        Me.Label8.TabIndex = 3
        Me.Label8.Text = "Mins (TM)"
        '
        'lbl_Linea
        '
        Me.lbl_Linea.AutoSize = True
        Me.lbl_Linea.Font = New System.Drawing.Font("Microsoft Sans Serif", 42.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbl_Linea.ForeColor = System.Drawing.Color.White
        Me.lbl_Linea.Location = New System.Drawing.Point(12, 164)
        Me.lbl_Linea.Name = "lbl_Linea"
        Me.lbl_Linea.Size = New System.Drawing.Size(590, 64)
        Me.lbl_Linea.TabIndex = 2
        Me.lbl_Linea.Text = "Tiempo muerto actual"
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Font = New System.Drawing.Font("Microsoft Sans Serif", 43.0!, System.Drawing.FontStyle.Bold)
        Me.Label6.ForeColor = System.Drawing.Color.Yellow
        Me.Label6.Location = New System.Drawing.Point(12, 93)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(175, 67)
        Me.Label6.TabIndex = 1
        Me.Label6.Text = "Linea"
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.BackColor = System.Drawing.Color.Blue
        Me.Label5.Font = New System.Drawing.Font("Microsoft Sans Serif", 49.0!, System.Drawing.FontStyle.Bold)
        Me.Label5.ForeColor = System.Drawing.Color.White
        Me.Label5.Location = New System.Drawing.Point(10, 9)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(690, 75)
        Me.Label5.TabIndex = 0
        Me.Label5.Text = "Tiempo muerto actual"
        '
        'Timer2
        '
        Me.Timer2.Interval = 15000
        '
        'aaids_production
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(247, Byte), Integer), CType(CType(245, Byte), Integer), CType(CType(241, Byte), Integer))
        Me.ClientSize = New System.Drawing.Size(1282, 596)
        Me.Controls.Add(Me.PnlTM)
        Me.Controls.Add(Me.LookUp_area)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.Btn_aceptar)
        Me.Controls.Add(Me.CB_planta)
        Me.Controls.Add(Me.CB_turno)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.Date_produccion)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.ChartControl2)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D
        Me.KeyPreview = True
        Me.Name = "aaids_production"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "AAIDS"
        Me.WindowState = System.Windows.Forms.FormWindowState.Maximized
        CType(XyDiagram18, System.ComponentModel.ISupportInitialize).EndInit()
        CType(RangeBarSeriesLabel69, System.ComponentModel.ISupportInitialize).EndInit()
        CType(OverlappedRangeBarSeriesView69, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Series52, System.ComponentModel.ISupportInitialize).EndInit()
        CType(RangeBarSeriesLabel70, System.ComponentModel.ISupportInitialize).EndInit()
        CType(OverlappedRangeBarSeriesView70, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Series53, System.ComponentModel.ISupportInitialize).EndInit()
        CType(RangeBarSeriesLabel71, System.ComponentModel.ISupportInitialize).EndInit()
        CType(OverlappedRangeBarSeriesView71, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Series54, System.ComponentModel.ISupportInitialize).EndInit()
        CType(RangeBarSeriesLabel72, System.ComponentModel.ISupportInitialize).EndInit()
        CType(OverlappedRangeBarSeriesView72, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ChartControl2, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Date_produccion.Properties.VistaTimeProperties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Date_produccion.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.CB_turno.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.CB_planta.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.LookUp_area.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        Me.PnlTM.ResumeLayout(False)
        Me.PnlTM.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents Timer_produccion As System.Windows.Forms.Timer
    Friend WithEvents ChartControl2 As DevExpress.XtraCharts.ChartControl
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents Date_produccion As DevExpress.XtraEditors.DateEdit
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents CB_turno As DevExpress.XtraEditors.ComboBoxEdit
    Friend WithEvents Btn_aceptar As DevExpress.XtraEditors.SimpleButton
    Public WithEvents CB_planta As DevExpress.XtraEditors.ComboBoxEdit
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents LookUp_area As DevExpress.XtraEditors.LookUpEdit
    Friend WithEvents Timer1 As System.Windows.Forms.Timer
    Friend WithEvents PnlTM As System.Windows.Forms.Panel
    Friend WithEvents Label6 As System.Windows.Forms.Label
    Friend WithEvents Label5 As System.Windows.Forms.Label
    Friend WithEvents lbl_tiempo As System.Windows.Forms.Label
    Friend WithEvents Label8 As System.Windows.Forms.Label
    Friend WithEvents lbl_Linea As System.Windows.Forms.Label
    Friend WithEvents Timer2 As System.Windows.Forms.Timer
End Class
