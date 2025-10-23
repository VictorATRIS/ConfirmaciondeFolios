<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class aaids_monitor_layout_line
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(aaids_monitor_layout_line))
        Me.Label1 = New System.Windows.Forms.Label
        Me.pan_Listado = New System.Windows.Forms.Panel
        Me.btn_Contraer = New DevExpress.XtraEditors.SimpleButton
        Me.btn_Mostrar = New DevExpress.XtraEditors.SimpleButton
        Me.SimpleButton2 = New DevExpress.XtraEditors.SimpleButton
        Me.SimpleButton1 = New DevExpress.XtraEditors.SimpleButton
        Me.pan_Formacion = New System.Windows.Forms.Panel
        Me.SuspendLayout()
        '
        'Label1
        '
        Me.Label1.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Tahoma", 15.25!)
        Me.Label1.Location = New System.Drawing.Point(-45, 9)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(46, 25)
        Me.Label1.TabIndex = 14
        Me.Label1.Text = "Est."
        '
        'pan_Listado
        '
        Me.pan_Listado.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.pan_Listado.AutoScroll = True
        Me.pan_Listado.BackColor = System.Drawing.Color.LightSlateGray
        Me.pan_Listado.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.pan_Listado.Location = New System.Drawing.Point(4, 120)
        Me.pan_Listado.Name = "pan_Listado"
        Me.pan_Listado.Size = New System.Drawing.Size(218, 593)
        Me.pan_Listado.TabIndex = 13
        Me.pan_Listado.Visible = False
        '
        'btn_Contraer
        '
        Me.btn_Contraer.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.btn_Contraer.Image = CType(resources.GetObject("btn_Contraer.Image"), System.Drawing.Image)
        Me.btn_Contraer.Location = New System.Drawing.Point(3, 1)
        Me.btn_Contraer.Name = "btn_Contraer"
        Me.btn_Contraer.Size = New System.Drawing.Size(38, 38)
        Me.btn_Contraer.TabIndex = 18
        Me.btn_Contraer.Visible = False
        '
        'btn_Mostrar
        '
        Me.btn_Mostrar.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.btn_Mostrar.Image = CType(resources.GetObject("btn_Mostrar.Image"), System.Drawing.Image)
        Me.btn_Mostrar.Location = New System.Drawing.Point(4, 2)
        Me.btn_Mostrar.Name = "btn_Mostrar"
        Me.btn_Mostrar.Size = New System.Drawing.Size(38, 38)
        Me.btn_Mostrar.TabIndex = 17
        '
        'SimpleButton2
        '
        Me.SimpleButton2.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.SimpleButton2.Image = CType(resources.GetObject("SimpleButton2.Image"), System.Drawing.Image)
        Me.SimpleButton2.Location = New System.Drawing.Point(4, 79)
        Me.SimpleButton2.Name = "SimpleButton2"
        Me.SimpleButton2.Size = New System.Drawing.Size(38, 38)
        Me.SimpleButton2.TabIndex = 16
        Me.SimpleButton2.ToolTip = "Quitar estacion"
        Me.SimpleButton2.ToolTipIconType = DevExpress.Utils.ToolTipIconType.Asterics
        '
        'SimpleButton1
        '
        Me.SimpleButton1.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.SimpleButton1.Image = CType(resources.GetObject("SimpleButton1.Image"), System.Drawing.Image)
        Me.SimpleButton1.Location = New System.Drawing.Point(4, 40)
        Me.SimpleButton1.Name = "SimpleButton1"
        Me.SimpleButton1.Size = New System.Drawing.Size(38, 38)
        Me.SimpleButton1.TabIndex = 15
        Me.SimpleButton1.ToolTip = "Vista previa"
        Me.SimpleButton1.ToolTipIconType = DevExpress.Utils.ToolTipIconType.Asterics
        '
        'pan_Formacion
        '
        Me.pan_Formacion.BackgroundImage = CType(resources.GetObject("pan_Formacion.BackgroundImage"), System.Drawing.Image)
        Me.pan_Formacion.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.pan_Formacion.Location = New System.Drawing.Point(45, -2)
        Me.pan_Formacion.Name = "pan_Formacion"
        Me.pan_Formacion.Size = New System.Drawing.Size(1298, 716)
        Me.pan_Formacion.TabIndex = 7
        '
        'aaids_monitor_layout_line
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1344, 712)
        Me.Controls.Add(Me.btn_Contraer)
        Me.Controls.Add(Me.btn_Mostrar)
        Me.Controls.Add(Me.SimpleButton2)
        Me.Controls.Add(Me.SimpleButton1)
        Me.Controls.Add(Me.pan_Listado)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.pan_Formacion)
        Me.DoubleBuffered = True
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "aaids_monitor_layout_line"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "AAIDS - Layout"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents SimpleButton2 As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents SimpleButton1 As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents pan_Formacion As System.Windows.Forms.Panel
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents btn_Mostrar As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents pan_Listado As System.Windows.Forms.Panel
    Friend WithEvents btn_Contraer As DevExpress.XtraEditors.SimpleButton
End Class
