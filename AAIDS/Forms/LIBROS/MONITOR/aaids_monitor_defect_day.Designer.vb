<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class aaids_monitor_defect_day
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
        Me.SplitContainer1 = New System.Windows.Forms.SplitContainer
        Me.lbl_dfdia = New System.Windows.Forms.Label
        Me.Label1 = New System.Windows.Forms.Label
        Me.lb_SDefectos = New System.Windows.Forms.Label
        Me.Label3 = New System.Windows.Forms.Label
        Me.Label2 = New System.Windows.Forms.Label
        Me.tim_defect = New System.Windows.Forms.Timer(Me.components)
        Me.tim_fotos = New System.Windows.Forms.Timer(Me.components)
        Me.SplitContainer1.Panel1.SuspendLayout()
        Me.SplitContainer1.Panel2.SuspendLayout()
        Me.SplitContainer1.SuspendLayout()
        Me.SuspendLayout()
        '
        'SplitContainer1
        '
        Me.SplitContainer1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.SplitContainer1.Location = New System.Drawing.Point(0, 0)
        Me.SplitContainer1.Name = "SplitContainer1"
        '
        'SplitContainer1.Panel1
        '
        Me.SplitContainer1.Panel1.BackColor = System.Drawing.Color.Red
        Me.SplitContainer1.Panel1.Controls.Add(Me.lbl_dfdia)
        Me.SplitContainer1.Panel1.Controls.Add(Me.Label1)
        '
        'SplitContainer1.Panel2
        '
        Me.SplitContainer1.Panel2.BackColor = System.Drawing.Color.ForestGreen
        Me.SplitContainer1.Panel2.Controls.Add(Me.lb_SDefectos)
        Me.SplitContainer1.Panel2.Controls.Add(Me.Label3)
        Me.SplitContainer1.Panel2.Controls.Add(Me.Label2)
        Me.SplitContainer1.Size = New System.Drawing.Size(1293, 704)
        Me.SplitContainer1.SplitterDistance = 632
        Me.SplitContainer1.TabIndex = 0
        '
        'lbl_dfdia
        '
        Me.lbl_dfdia.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.lbl_dfdia.AutoSize = True
        Me.lbl_dfdia.Font = New System.Drawing.Font("Tahoma", 369.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbl_dfdia.ForeColor = System.Drawing.Color.White
        Me.lbl_dfdia.Location = New System.Drawing.Point(-72, 96)
        Me.lbl_dfdia.Name = "lbl_dfdia"
        Me.lbl_dfdia.Size = New System.Drawing.Size(877, 595)
        Me.lbl_dfdia.TabIndex = 4
        Me.lbl_dfdia.Text = "00"
        '
        'Label1
        '
        Me.Label1.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Tahoma", 55.0!, System.Drawing.FontStyle.Bold)
        Me.Label1.ForeColor = System.Drawing.Color.White
        Me.Label1.Location = New System.Drawing.Point(-33, 0)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(758, 89)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "DEFECTOS DEL DIA"
        '
        'lb_SDefectos
        '
        Me.lb_SDefectos.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.lb_SDefectos.AutoSize = True
        Me.lb_SDefectos.Font = New System.Drawing.Font("Tahoma", 369.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lb_SDefectos.ForeColor = System.Drawing.Color.White
        Me.lb_SDefectos.Location = New System.Drawing.Point(-28, 102)
        Me.lb_SDefectos.Name = "lb_SDefectos"
        Me.lb_SDefectos.Size = New System.Drawing.Size(877, 595)
        Me.lb_SDefectos.TabIndex = 3
        Me.lb_SDefectos.Text = "00"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(84, 152)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(0, 13)
        Me.Label3.TabIndex = 2
        '
        'Label2
        '
        Me.Label2.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Tahoma", 55.0!, System.Drawing.FontStyle.Bold)
        Me.Label2.ForeColor = System.Drawing.Color.White
        Me.Label2.Location = New System.Drawing.Point(-47, 0)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(801, 89)
        Me.Label2.TabIndex = 1
        Me.Label2.Text = "DIAS SIN DEFECTOS"
        '
        'tim_defect
        '
        Me.tim_defect.Enabled = True
        Me.tim_defect.Interval = 300000
        '
        'tim_fotos
        '
        Me.tim_fotos.Enabled = True
        Me.tim_fotos.Interval = 360000
        '
        'aaids_monitor_defect_day
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1293, 704)
        Me.Controls.Add(Me.SplitContainer1)
        Me.Name = "aaids_monitor_defect_day"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "AAIDS- Defectos "
        Me.WindowState = System.Windows.Forms.FormWindowState.Maximized
        Me.SplitContainer1.Panel1.ResumeLayout(False)
        Me.SplitContainer1.Panel1.PerformLayout()
        Me.SplitContainer1.Panel2.ResumeLayout(False)
        Me.SplitContainer1.Panel2.PerformLayout()
        Me.SplitContainer1.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents SplitContainer1 As System.Windows.Forms.SplitContainer
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents lb_SDefectos As System.Windows.Forms.Label
    Friend WithEvents lbl_dfdia As System.Windows.Forms.Label
    Friend WithEvents tim_defect As System.Windows.Forms.Timer
    Friend WithEvents tim_fotos As System.Windows.Forms.Timer
End Class
