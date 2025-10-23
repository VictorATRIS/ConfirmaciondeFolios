<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class aaids_monitor_puntos_checklist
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
        Me.GroupControl1 = New DevExpress.XtraEditors.GroupControl
        Me.LabelControl6 = New DevExpress.XtraEditors.LabelControl
        Me.LabelControl5 = New DevExpress.XtraEditors.LabelControl
        Me.Panel1 = New System.Windows.Forms.Panel
        Me.lbl_area = New DevExpress.XtraEditors.LabelControl
        Me.SimpleButton1 = New DevExpress.XtraEditors.SimpleButton
        Me.te_mq = New DevExpress.XtraEditors.TextEdit
        Me.LabelControl1 = New DevExpress.XtraEditors.LabelControl
        Me.te_revision = New DevExpress.XtraEditors.TextEdit
        Me.Panel2 = New System.Windows.Forms.Panel
        Me.te_asistencia = New DevExpress.XtraEditors.TextEdit
        Me.LabelControl3 = New DevExpress.XtraEditors.LabelControl
        Me.lbl_norev = New DevExpress.XtraEditors.LabelControl
        Me.LabelControl2 = New DevExpress.XtraEditors.LabelControl
        Me.Timer1 = New System.Windows.Forms.Timer(Me.components)
        Me.lbl_fecha = New DevExpress.XtraEditors.LabelControl
        Me.LabelControl4 = New DevExpress.XtraEditors.LabelControl
        Me.btn_notrabaja = New DevExpress.XtraEditors.SimpleButton
        CType(Me.GroupControl1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupControl1.SuspendLayout()
        CType(Me.te_mq.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.te_revision.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel2.SuspendLayout()
        CType(Me.te_asistencia.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'GroupControl1
        '
        Me.GroupControl1.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom), System.Windows.Forms.AnchorStyles)
        Me.GroupControl1.AppearanceCaption.Font = New System.Drawing.Font("Tahoma", 14.0!)
        Me.GroupControl1.AppearanceCaption.Options.UseFont = True
        Me.GroupControl1.Controls.Add(Me.LabelControl6)
        Me.GroupControl1.Controls.Add(Me.LabelControl5)
        Me.GroupControl1.Controls.Add(Me.Panel1)
        Me.GroupControl1.Location = New System.Drawing.Point(12, 76)
        Me.GroupControl1.Name = "GroupControl1"
        Me.GroupControl1.Size = New System.Drawing.Size(1160, 567)
        Me.GroupControl1.TabIndex = 3
        Me.GroupControl1.Text = "PUNTOS DE REVISION DIARIA"
        '
        'LabelControl6
        '
        Me.LabelControl6.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.LabelControl6.Appearance.Font = New System.Drawing.Font("Tahoma", 16.8!, System.Drawing.FontStyle.Bold)
        Me.LabelControl6.Appearance.Options.UseFont = True
        Me.LabelControl6.Location = New System.Drawing.Point(904, 0)
        Me.LabelControl6.Name = "LabelControl6"
        Me.LabelControl6.Size = New System.Drawing.Size(131, 27)
        Me.LabelControl6.TabIndex = 13
        Me.LabelControl6.Text = "Descripcion"
        '
        'LabelControl5
        '
        Me.LabelControl5.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.LabelControl5.Appearance.Font = New System.Drawing.Font("Tahoma", 16.8!, System.Drawing.FontStyle.Bold)
        Me.LabelControl5.Appearance.Options.UseFont = True
        Me.LabelControl5.Location = New System.Drawing.Point(693, 0)
        Me.LabelControl5.Name = "LabelControl5"
        Me.LabelControl5.Size = New System.Drawing.Size(160, 27)
        Me.LabelControl5.TabIndex = 12
        Me.LabelControl5.Text = "Departamento"
        '
        'Panel1
        '
        Me.Panel1.AutoScroll = True
        Me.Panel1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Panel1.Location = New System.Drawing.Point(2, 29)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(1156, 536)
        Me.Panel1.TabIndex = 0
        '
        'lbl_area
        '
        Me.lbl_area.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.lbl_area.Appearance.Font = New System.Drawing.Font("Tahoma", 26.8!, System.Drawing.FontStyle.Bold)
        Me.lbl_area.Appearance.Options.UseFont = True
        Me.lbl_area.Location = New System.Drawing.Point(86, 23)
        Me.lbl_area.Name = "lbl_area"
        Me.lbl_area.Size = New System.Drawing.Size(254, 43)
        Me.lbl_area.TabIndex = 4
        Me.lbl_area.Text = "LabelControl1"
        '
        'SimpleButton1
        '
        Me.SimpleButton1.Anchor = System.Windows.Forms.AnchorStyles.Bottom
        Me.SimpleButton1.Appearance.Font = New System.Drawing.Font("Tahoma", 14.0!)
        Me.SimpleButton1.Appearance.Options.UseFont = True
        Me.SimpleButton1.Location = New System.Drawing.Point(961, 649)
        Me.SimpleButton1.Name = "SimpleButton1"
        Me.SimpleButton1.Size = New System.Drawing.Size(209, 50)
        Me.SimpleButton1.TabIndex = 5
        Me.SimpleButton1.Text = "Guardar"
        '
        'te_mq
        '
        Me.te_mq.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.te_mq.Location = New System.Drawing.Point(858, 19)
        Me.te_mq.Name = "te_mq"
        Me.te_mq.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 25.25!)
        Me.te_mq.Properties.Appearance.Options.UseFont = True
        Me.te_mq.Size = New System.Drawing.Size(312, 47)
        Me.te_mq.TabIndex = 0
        '
        'LabelControl1
        '
        Me.LabelControl1.Anchor = System.Windows.Forms.AnchorStyles.Bottom
        Me.LabelControl1.Appearance.Font = New System.Drawing.Font("Tahoma", 16.8!, System.Drawing.FontStyle.Bold)
        Me.LabelControl1.Appearance.Options.UseFont = True
        Me.LabelControl1.Location = New System.Drawing.Point(21, 661)
        Me.LabelControl1.Name = "LabelControl1"
        Me.LabelControl1.Size = New System.Drawing.Size(103, 27)
        Me.LabelControl1.TabIndex = 7
        Me.LabelControl1.Text = "Revision:"
        '
        'te_revision
        '
        Me.te_revision.Anchor = System.Windows.Forms.AnchorStyles.Bottom
        Me.te_revision.Enabled = False
        Me.te_revision.Location = New System.Drawing.Point(165, 658)
        Me.te_revision.Name = "te_revision"
        Me.te_revision.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 15.8!)
        Me.te_revision.Properties.Appearance.Options.UseFont = True
        Me.te_revision.Properties.Appearance.Options.UseTextOptions = True
        Me.te_revision.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center
        Me.te_revision.Properties.AppearanceDisabled.BackColor = System.Drawing.Color.White
        Me.te_revision.Properties.AppearanceDisabled.Options.UseBackColor = True
        Me.te_revision.Properties.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.te_revision.Size = New System.Drawing.Size(120, 32)
        Me.te_revision.TabIndex = 6
        '
        'Panel2
        '
        Me.Panel2.Controls.Add(Me.te_asistencia)
        Me.Panel2.Controls.Add(Me.LabelControl3)
        Me.Panel2.Controls.Add(Me.lbl_norev)
        Me.Panel2.Controls.Add(Me.LabelControl2)
        Me.Panel2.Location = New System.Drawing.Point(0, 0)
        Me.Panel2.Name = "Panel2"
        Me.Panel2.Size = New System.Drawing.Size(1184, 711)
        Me.Panel2.TabIndex = 8
        '
        'te_asistencia
        '
        Me.te_asistencia.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.te_asistencia.Location = New System.Drawing.Point(488, 407)
        Me.te_asistencia.Name = "te_asistencia"
        Me.te_asistencia.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 20.8!)
        Me.te_asistencia.Properties.Appearance.Options.UseFont = True
        Me.te_asistencia.Properties.Appearance.Options.UseTextOptions = True
        Me.te_asistencia.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center
        Me.te_asistencia.Properties.PasswordChar = Global.Microsoft.VisualBasic.ChrW(42)
        Me.te_asistencia.Size = New System.Drawing.Size(308, 40)
        Me.te_asistencia.TabIndex = 12
        '
        'LabelControl3
        '
        Me.LabelControl3.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.LabelControl3.Appearance.Font = New System.Drawing.Font("Tahoma", 16.8!, System.Drawing.FontStyle.Bold)
        Me.LabelControl3.Appearance.Options.UseFont = True
        Me.LabelControl3.Location = New System.Drawing.Point(488, 339)
        Me.LabelControl3.Name = "LabelControl3"
        Me.LabelControl3.Size = New System.Drawing.Size(280, 27)
        Me.LabelControl3.TabIndex = 11
        Me.LabelControl3.Text = "para registrar revisiones:"
        '
        'lbl_norev
        '
        Me.lbl_norev.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.lbl_norev.Appearance.Font = New System.Drawing.Font("Tahoma", 36.8!, System.Drawing.FontStyle.Bold)
        Me.lbl_norev.Appearance.ForeColor = System.Drawing.Color.Blue
        Me.lbl_norev.Appearance.Options.UseFont = True
        Me.lbl_norev.Appearance.Options.UseForeColor = True
        Me.lbl_norev.Location = New System.Drawing.Point(86, 72)
        Me.lbl_norev.Name = "lbl_norev"
        Me.lbl_norev.Size = New System.Drawing.Size(283, 59)
        Me.lbl_norev.TabIndex = 10
        Me.lbl_norev.Text = "2a Revision"
        '
        'LabelControl2
        '
        Me.LabelControl2.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.LabelControl2.Appearance.Font = New System.Drawing.Font("Tahoma", 16.8!, System.Drawing.FontStyle.Bold)
        Me.LabelControl2.Appearance.Options.UseFont = True
        Me.LabelControl2.Location = New System.Drawing.Point(488, 279)
        Me.LabelControl2.Name = "LabelControl2"
        Me.LabelControl2.Size = New System.Drawing.Size(308, 27)
        Me.LabelControl2.TabIndex = 9
        Me.LabelControl2.Text = "Favor de intruducir su clave"
        '
        'Timer1
        '
        Me.Timer1.Interval = 1000
        '
        'lbl_fecha
        '
        Me.lbl_fecha.Anchor = System.Windows.Forms.AnchorStyles.Bottom
        Me.lbl_fecha.Appearance.Font = New System.Drawing.Font("Tahoma", 17.8!, System.Drawing.FontStyle.Bold)
        Me.lbl_fecha.Appearance.Options.UseFont = True
        Me.lbl_fecha.Location = New System.Drawing.Point(476, 658)
        Me.lbl_fecha.Name = "lbl_fecha"
        Me.lbl_fecha.Size = New System.Drawing.Size(110, 29)
        Me.lbl_fecha.TabIndex = 9
        Me.lbl_fecha.Text = "Revision:"
        '
        'LabelControl4
        '
        Me.LabelControl4.Anchor = System.Windows.Forms.AnchorStyles.Bottom
        Me.LabelControl4.Appearance.Font = New System.Drawing.Font("Tahoma", 16.8!, System.Drawing.FontStyle.Bold)
        Me.LabelControl4.Appearance.Options.UseFont = True
        Me.LabelControl4.Location = New System.Drawing.Point(388, 660)
        Me.LabelControl4.Name = "LabelControl4"
        Me.LabelControl4.Size = New System.Drawing.Size(73, 27)
        Me.LabelControl4.TabIndex = 10
        Me.LabelControl4.Text = "Fecha:"
        '
        'btn_notrabaja
        '
        Me.btn_notrabaja.Anchor = System.Windows.Forms.AnchorStyles.Bottom
        Me.btn_notrabaja.Appearance.Font = New System.Drawing.Font("Tahoma", 14.0!)
        Me.btn_notrabaja.Appearance.Options.UseFont = True
        Me.btn_notrabaja.Location = New System.Drawing.Point(743, 649)
        Me.btn_notrabaja.Name = "btn_notrabaja"
        Me.btn_notrabaja.Size = New System.Drawing.Size(209, 50)
        Me.btn_notrabaja.TabIndex = 11
        Me.btn_notrabaja.Text = "No trabajo"
        '
        'aaids_monitor_puntos_checklist
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1184, 711)
        Me.Controls.Add(Me.Panel2)
        Me.Controls.Add(Me.btn_notrabaja)
        Me.Controls.Add(Me.LabelControl4)
        Me.Controls.Add(Me.lbl_fecha)
        Me.Controls.Add(Me.LabelControl1)
        Me.Controls.Add(Me.te_revision)
        Me.Controls.Add(Me.te_mq)
        Me.Controls.Add(Me.SimpleButton1)
        Me.Controls.Add(Me.lbl_area)
        Me.Controls.Add(Me.GroupControl1)
        Me.Name = "aaids_monitor_puntos_checklist"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Registrar puntos"
        Me.WindowState = System.Windows.Forms.FormWindowState.Maximized
        CType(Me.GroupControl1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupControl1.ResumeLayout(False)
        Me.GroupControl1.PerformLayout()
        CType(Me.te_mq.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.te_revision.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel2.ResumeLayout(False)
        Me.Panel2.PerformLayout()
        CType(Me.te_asistencia.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents GroupControl1 As DevExpress.XtraEditors.GroupControl
    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Friend WithEvents lbl_area As DevExpress.XtraEditors.LabelControl
    Friend WithEvents SimpleButton1 As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents te_mq As DevExpress.XtraEditors.TextEdit
    Friend WithEvents LabelControl1 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents te_revision As DevExpress.XtraEditors.TextEdit
    Friend WithEvents Panel2 As System.Windows.Forms.Panel
    Friend WithEvents LabelControl3 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents lbl_norev As DevExpress.XtraEditors.LabelControl
    Friend WithEvents LabelControl2 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents te_asistencia As DevExpress.XtraEditors.TextEdit
    Friend WithEvents Timer1 As System.Windows.Forms.Timer
    Friend WithEvents lbl_fecha As DevExpress.XtraEditors.LabelControl
    Friend WithEvents LabelControl4 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents btn_notrabaja As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents LabelControl6 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents LabelControl5 As DevExpress.XtraEditors.LabelControl
End Class
