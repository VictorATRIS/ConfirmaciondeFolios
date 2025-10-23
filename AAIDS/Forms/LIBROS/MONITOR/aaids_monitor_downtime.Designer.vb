<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class aaids_monitor_downtime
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
        Me.components = New System.ComponentModel.Container
        Me.Timer_reloj = New System.Windows.Forms.Timer(Me.components)
        Me.GroupControl1 = New DevExpress.XtraEditors.GroupControl
        Me.Lbl_nombre1 = New System.Windows.Forms.Label
        Me.TB_depto1 = New System.Windows.Forms.TextBox
        Me.Label1 = New System.Windows.Forms.Label
        Me.GaugeControl1 = New DevExpress.XtraGauges.Win.GaugeControl
        Me.DigitalGauge1 = New DevExpress.XtraGauges.Win.Gauges.Digital.DigitalGauge
        Me.DigitalBackgroundLayerComponent1 = New DevExpress.XtraGauges.Win.Gauges.Digital.DigitalBackgroundLayerComponent
        Me.Btn_tpo_muerto_working = New System.Windows.Forms.Button
        Me.GroupBox1 = New System.Windows.Forms.GroupBox
        Me.Timer_flash = New System.Windows.Forms.Timer(Me.components)
        Me.Timer_inicia_segundo = New System.Windows.Forms.Timer(Me.components)
        Me.SerialPort1 = New System.IO.Ports.SerialPort(Me.components)
        Me.Timer1 = New System.Windows.Forms.Timer(Me.components)
        Me.lbl_lineMst = New System.Windows.Forms.Label
        Me.TimerClose = New System.Windows.Forms.Timer(Me.components)
        CType(Me.GroupControl1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupControl1.SuspendLayout()
        CType(Me.DigitalGauge1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DigitalBackgroundLayerComponent1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupBox1.SuspendLayout()
        Me.SuspendLayout()
        '
        'Timer_reloj
        '
        Me.Timer_reloj.Interval = 1000
        '
        'GroupControl1
        '
        Me.GroupControl1.AppearanceCaption.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Bold)
        Me.GroupControl1.AppearanceCaption.ForeColor = System.Drawing.Color.White
        Me.GroupControl1.AppearanceCaption.Options.UseFont = True
        Me.GroupControl1.AppearanceCaption.Options.UseForeColor = True
        Me.GroupControl1.Controls.Add(Me.Lbl_nombre1)
        Me.GroupControl1.Controls.Add(Me.TB_depto1)
        Me.GroupControl1.Location = New System.Drawing.Point(340, 447)
        Me.GroupControl1.Name = "GroupControl1"
        Me.GroupControl1.Size = New System.Drawing.Size(301, 81)
        Me.GroupControl1.TabIndex = 11
        Me.GroupControl1.Text = "Departamento 1"
        '
        'Lbl_nombre1
        '
        Me.Lbl_nombre1.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Lbl_nombre1.Location = New System.Drawing.Point(5, 56)
        Me.Lbl_nombre1.Name = "Lbl_nombre1"
        Me.Lbl_nombre1.Size = New System.Drawing.Size(291, 23)
        Me.Lbl_nombre1.TabIndex = 1
        Me.Lbl_nombre1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'TB_depto1
        '
        Me.TB_depto1.Enabled = False
        Me.TB_depto1.Location = New System.Drawing.Point(81, 23)
        Me.TB_depto1.Name = "TB_depto1"
        Me.TB_depto1.Size = New System.Drawing.Size(140, 21)
        Me.TB_depto1.TabIndex = 0
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Tahoma", 35.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(110, 61)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(403, 57)
        Me.Label1.TabIndex = 9
        Me.Label1.Text = "0197 - 24020 TR8"
        Me.Label1.Visible = False
        '
        'GaugeControl1
        '
        Me.GaugeControl1.BackColor = System.Drawing.Color.Transparent
        Me.GaugeControl1.Gauges.AddRange(New DevExpress.XtraGauges.Base.IGauge() {Me.DigitalGauge1})
        Me.GaugeControl1.Location = New System.Drawing.Point(271, 233)
        Me.GaugeControl1.Name = "GaugeControl1"
        Me.GaugeControl1.Size = New System.Drawing.Size(441, 188)
        Me.GaugeControl1.TabIndex = 13
        '
        'DigitalGauge1
        '
        Me.DigitalGauge1.AppearanceOff.ContentBrush = New DevExpress.XtraGauges.Core.Drawing.SolidBrushObject("Color:#34000000")
        Me.DigitalGauge1.AppearanceOn.ContentBrush = New DevExpress.XtraGauges.Core.Drawing.SolidBrushObject("Color:Black")
        Me.DigitalGauge1.BackgroundLayers.AddRange(New DevExpress.XtraGauges.Win.Gauges.Digital.DigitalBackgroundLayerComponent() {Me.DigitalBackgroundLayerComponent1})
        Me.DigitalGauge1.Bounds = New System.Drawing.Rectangle(6, 6, 429, 176)
        Me.DigitalGauge1.DigitCount = 5
        Me.DigitalGauge1.Name = "dGauge1"
        Me.DigitalGauge1.Text = "00,000"
        '
        'DigitalBackgroundLayerComponent1
        '
        Me.DigitalBackgroundLayerComponent1.BottomRight = New DevExpress.XtraGauges.Core.Base.PointF2D(259.8125!, 99.9625!)
        Me.DigitalBackgroundLayerComponent1.Name = "bg1"
        Me.DigitalBackgroundLayerComponent1.ShapeType = DevExpress.XtraGauges.Core.Model.DigitalBackgroundShapeSetType.Style4
        Me.DigitalBackgroundLayerComponent1.TopLeft = New DevExpress.XtraGauges.Core.Base.PointF2D(20.0!, 0.0!)
        Me.DigitalBackgroundLayerComponent1.ZOrder = 1000
        '
        'Btn_tpo_muerto_working
        '
        Me.Btn_tpo_muerto_working.BackgroundImage = Global.AAIDS.My.Resources.Resources.Symbol_Construction
        Me.Btn_tpo_muerto_working.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.Btn_tpo_muerto_working.Location = New System.Drawing.Point(174, 20)
        Me.Btn_tpo_muerto_working.Name = "Btn_tpo_muerto_working"
        Me.Btn_tpo_muerto_working.Size = New System.Drawing.Size(106, 86)
        Me.Btn_tpo_muerto_working.TabIndex = 2
        Me.Btn_tpo_muerto_working.UseVisualStyleBackColor = True
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.Btn_tpo_muerto_working)
        Me.GroupBox1.Location = New System.Drawing.Point(271, 115)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(441, 112)
        Me.GroupBox1.TabIndex = 10
        Me.GroupBox1.TabStop = False
        '
        'Timer_flash
        '
        Me.Timer_flash.Interval = 500
        '
        'Timer_inicia_segundo
        '
        Me.Timer_inicia_segundo.Interval = 1000
        '
        'Timer1
        '
        Me.Timer1.Interval = 650
        '
        'lbl_lineMst
        '
        Me.lbl_lineMst.AutoSize = True
        Me.lbl_lineMst.Font = New System.Drawing.Font("Tahoma", 39.0!, System.Drawing.FontStyle.Bold)
        Me.lbl_lineMst.Location = New System.Drawing.Point(2, 3)
        Me.lbl_lineMst.Name = "lbl_lineMst"
        Me.lbl_lineMst.Size = New System.Drawing.Size(725, 63)
        Me.lbl_lineMst.TabIndex = 14
        Me.lbl_lineMst.Text = "Captura de Tiempo Muerto"
        '
        'TimerClose
        '
        Me.TimerClose.Interval = 120000
        '
        'aaids_monitor_downtime
        '
        Me.Appearance.BackColor = System.Drawing.SystemColors.ButtonFace
        Me.Appearance.Options.UseBackColor = True
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(974, 549)
        Me.ControlBox = False
        Me.Controls.Add(Me.lbl_lineMst)
        Me.Controls.Add(Me.GaugeControl1)
        Me.Controls.Add(Me.GroupControl1)
        Me.Controls.Add(Me.GroupBox1)
        Me.Controls.Add(Me.Label1)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "aaids_monitor_downtime"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "AAIDS - TIEMPO MUERTO"
        CType(Me.GroupControl1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupControl1.ResumeLayout(False)
        Me.GroupControl1.PerformLayout()
        CType(Me.DigitalGauge1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DigitalBackgroundLayerComponent1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupBox1.ResumeLayout(False)
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents Timer_reloj As System.Windows.Forms.Timer
    Friend WithEvents GroupControl1 As DevExpress.XtraEditors.GroupControl
    Friend WithEvents Lbl_nombre1 As System.Windows.Forms.Label
    Friend WithEvents TB_depto1 As System.Windows.Forms.TextBox
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents GaugeControl1 As DevExpress.XtraGauges.Win.GaugeControl
    Friend WithEvents DigitalGauge1 As DevExpress.XtraGauges.Win.Gauges.Digital.DigitalGauge
    Private WithEvents DigitalBackgroundLayerComponent1 As DevExpress.XtraGauges.Win.Gauges.Digital.DigitalBackgroundLayerComponent
    Friend WithEvents Btn_tpo_muerto_working As System.Windows.Forms.Button
    Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
    Friend WithEvents Timer_flash As System.Windows.Forms.Timer
    Friend WithEvents Timer_inicia_segundo As System.Windows.Forms.Timer
    Friend WithEvents SerialPort1 As System.IO.Ports.SerialPort
    Friend WithEvents Timer1 As System.Windows.Forms.Timer
    Friend WithEvents lbl_lineMst As System.Windows.Forms.Label
    Friend WithEvents TimerClose As System.Windows.Forms.Timer
End Class
