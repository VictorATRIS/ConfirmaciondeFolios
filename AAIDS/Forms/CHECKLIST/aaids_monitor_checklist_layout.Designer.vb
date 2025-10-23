<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class aaids_monitor_checklist_layout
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(aaids_monitor_checklist_layout))
        Me.pan_Listado = New System.Windows.Forms.Panel
        Me.btn_Contraer = New DevExpress.XtraEditors.SimpleButton
        Me.SimpleButton2 = New DevExpress.XtraEditors.SimpleButton
        Me.pan_Formacion = New System.Windows.Forms.Panel
        Me.btn_Mostrar = New DevExpress.XtraEditors.SimpleButton
        Me.SuspendLayout()
        '
        'pan_Listado
        '
        Me.pan_Listado.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
                    Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.pan_Listado.AutoScroll = True
        Me.pan_Listado.BackColor = System.Drawing.Color.Gold
        Me.pan_Listado.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.pan_Listado.Location = New System.Drawing.Point(3, 85)
        Me.pan_Listado.Name = "pan_Listado"
        Me.pan_Listado.Size = New System.Drawing.Size(218, 628)
        Me.pan_Listado.TabIndex = 20
        Me.pan_Listado.Visible = False
        '
        'btn_Contraer
        '
        Me.btn_Contraer.Image = CType(resources.GetObject("btn_Contraer.Image"), System.Drawing.Image)
        Me.btn_Contraer.Location = New System.Drawing.Point(3, 1)
        Me.btn_Contraer.Name = "btn_Contraer"
        Me.btn_Contraer.Size = New System.Drawing.Size(38, 38)
        Me.btn_Contraer.TabIndex = 23
        Me.btn_Contraer.Visible = False
        '
        'SimpleButton2
        '
        Me.SimpleButton2.Image = CType(resources.GetObject("SimpleButton2.Image"), System.Drawing.Image)
        Me.SimpleButton2.Location = New System.Drawing.Point(3, 41)
        Me.SimpleButton2.Name = "SimpleButton2"
        Me.SimpleButton2.Size = New System.Drawing.Size(38, 38)
        Me.SimpleButton2.TabIndex = 22
        Me.SimpleButton2.ToolTip = "Quitar estacion"
        Me.SimpleButton2.ToolTipIconType = DevExpress.Utils.ToolTipIconType.Asterics
        '
        'pan_Formacion
        '
        Me.pan_Formacion.Anchor = System.Windows.Forms.AnchorStyles.Right
        Me.pan_Formacion.BackgroundImage = CType(resources.GetObject("pan_Formacion.BackgroundImage"), System.Drawing.Image)
        Me.pan_Formacion.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.pan_Formacion.Location = New System.Drawing.Point(44, -2)
        Me.pan_Formacion.Name = "pan_Formacion"
        Me.pan_Formacion.Size = New System.Drawing.Size(1298, 716)
        Me.pan_Formacion.TabIndex = 19
        '
        'btn_Mostrar
        '
        Me.btn_Mostrar.Image = CType(resources.GetObject("btn_Mostrar.Image"), System.Drawing.Image)
        Me.btn_Mostrar.Location = New System.Drawing.Point(3, 1)
        Me.btn_Mostrar.Name = "btn_Mostrar"
        Me.btn_Mostrar.Size = New System.Drawing.Size(38, 38)
        Me.btn_Mostrar.TabIndex = 24
        '
        'aaids_monitor_checklist_layout
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1344, 712)
        Me.Controls.Add(Me.SimpleButton2)
        Me.Controls.Add(Me.pan_Listado)
        Me.Controls.Add(Me.pan_Formacion)
        Me.Controls.Add(Me.btn_Contraer)
        Me.Controls.Add(Me.btn_Mostrar)
        Me.Name = "aaids_monitor_checklist_layout"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "LayOut Checklist"
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents btn_Contraer As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents SimpleButton2 As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents pan_Listado As System.Windows.Forms.Panel
    Friend WithEvents pan_Formacion As System.Windows.Forms.Panel
    Friend WithEvents btn_Mostrar As DevExpress.XtraEditors.SimpleButton
End Class
