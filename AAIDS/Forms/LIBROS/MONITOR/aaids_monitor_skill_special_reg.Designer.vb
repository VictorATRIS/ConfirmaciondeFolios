<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class aaids_monitor_skill_special_reg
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
        Me.GroupControl1 = New DevExpress.XtraEditors.GroupControl
        Me.btn_consulta = New DevExpress.XtraEditors.SimpleButton
        Me.LabelControl8 = New DevExpress.XtraEditors.LabelControl
        Me.te_otro = New DevExpress.XtraEditors.TextEdit
        Me.lbl_fech = New DevExpress.XtraEditors.LabelControl
        Me.lbl_esta = New DevExpress.XtraEditors.LabelControl
        Me.lbl_oper = New DevExpress.XtraEditors.LabelControl
        Me.lbl_prac = New DevExpress.XtraEditors.LabelControl
        Me.rg_moti = New DevExpress.XtraEditors.RadioGroup
        Me.LabelControl3 = New DevExpress.XtraEditors.LabelControl
        Me.LabelControl2 = New DevExpress.XtraEditors.LabelControl
        Me.LabelControl1 = New DevExpress.XtraEditors.LabelControl
        Me.LabelControl20 = New DevExpress.XtraEditors.LabelControl
        CType(Me.GroupControl1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupControl1.SuspendLayout()
        CType(Me.te_otro.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.rg_moti.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'GroupControl1
        '
        Me.GroupControl1.Controls.Add(Me.btn_consulta)
        Me.GroupControl1.Controls.Add(Me.LabelControl8)
        Me.GroupControl1.Controls.Add(Me.te_otro)
        Me.GroupControl1.Controls.Add(Me.lbl_fech)
        Me.GroupControl1.Controls.Add(Me.lbl_esta)
        Me.GroupControl1.Controls.Add(Me.lbl_oper)
        Me.GroupControl1.Controls.Add(Me.lbl_prac)
        Me.GroupControl1.Controls.Add(Me.rg_moti)
        Me.GroupControl1.Controls.Add(Me.LabelControl3)
        Me.GroupControl1.Controls.Add(Me.LabelControl2)
        Me.GroupControl1.Controls.Add(Me.LabelControl1)
        Me.GroupControl1.Controls.Add(Me.LabelControl20)
        Me.GroupControl1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.GroupControl1.Location = New System.Drawing.Point(0, 0)
        Me.GroupControl1.Name = "GroupControl1"
        Me.GroupControl1.Size = New System.Drawing.Size(539, 340)
        Me.GroupControl1.TabIndex = 0
        Me.GroupControl1.Text = "Registro especial"
        '
        'btn_consulta
        '
        Me.btn_consulta.Appearance.Font = New System.Drawing.Font("Tahoma", 11.25!)
        Me.btn_consulta.Appearance.Options.UseFont = True
        Me.btn_consulta.Location = New System.Drawing.Point(379, 180)
        Me.btn_consulta.Name = "btn_consulta"
        Me.btn_consulta.Size = New System.Drawing.Size(123, 37)
        Me.btn_consulta.TabIndex = 52
        Me.btn_consulta.Text = "Guardar"
        '
        'LabelControl8
        '
        Me.LabelControl8.Appearance.Font = New System.Drawing.Font("Tahoma", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl8.Appearance.Options.UseFont = True
        Me.LabelControl8.Location = New System.Drawing.Point(12, 234)
        Me.LabelControl8.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.LabelControl8.Name = "LabelControl8"
        Me.LabelControl8.Size = New System.Drawing.Size(61, 19)
        Me.LabelControl8.TabIndex = 51
        Me.LabelControl8.Text = "Motivo:"
        '
        'te_otro
        '
        Me.te_otro.Enabled = False
        Me.te_otro.Location = New System.Drawing.Point(358, 292)
        Me.te_otro.Name = "te_otro"
        Me.te_otro.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 12.25!)
        Me.te_otro.Properties.Appearance.Options.UseFont = True
        Me.te_otro.Properties.MaxLength = 50
        Me.te_otro.Size = New System.Drawing.Size(158, 26)
        Me.te_otro.TabIndex = 50
        '
        'lbl_fech
        '
        Me.lbl_fech.Appearance.Font = New System.Drawing.Font("Tahoma", 12.25!)
        Me.lbl_fech.Appearance.Options.UseFont = True
        Me.lbl_fech.Location = New System.Drawing.Point(104, 180)
        Me.lbl_fech.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.lbl_fech.Name = "lbl_fech"
        Me.lbl_fech.Size = New System.Drawing.Size(60, 19)
        Me.lbl_fech.TabIndex = 49
        Me.lbl_fech.Text = "Practica:"
        '
        'lbl_esta
        '
        Me.lbl_esta.Appearance.Font = New System.Drawing.Font("Tahoma", 12.25!)
        Me.lbl_esta.Appearance.Options.UseFont = True
        Me.lbl_esta.Location = New System.Drawing.Point(104, 132)
        Me.lbl_esta.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.lbl_esta.Name = "lbl_esta"
        Me.lbl_esta.Size = New System.Drawing.Size(60, 19)
        Me.lbl_esta.TabIndex = 48
        Me.lbl_esta.Text = "Practica:"
        '
        'lbl_oper
        '
        Me.lbl_oper.Appearance.Font = New System.Drawing.Font("Tahoma", 12.25!)
        Me.lbl_oper.Appearance.Options.UseFont = True
        Me.lbl_oper.Location = New System.Drawing.Point(104, 83)
        Me.lbl_oper.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.lbl_oper.Name = "lbl_oper"
        Me.lbl_oper.Size = New System.Drawing.Size(60, 19)
        Me.lbl_oper.TabIndex = 47
        Me.lbl_oper.Text = "Practica:"
        '
        'lbl_prac
        '
        Me.lbl_prac.Appearance.Font = New System.Drawing.Font("Tahoma", 12.25!)
        Me.lbl_prac.Appearance.Options.UseFont = True
        Me.lbl_prac.Location = New System.Drawing.Point(104, 42)
        Me.lbl_prac.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.lbl_prac.Name = "lbl_prac"
        Me.lbl_prac.Size = New System.Drawing.Size(5, 19)
        Me.lbl_prac.TabIndex = 46
        Me.lbl_prac.Text = " "
        '
        'rg_moti
        '
        Me.rg_moti.EditValue = "Falta"
        Me.rg_moti.Location = New System.Drawing.Point(12, 249)
        Me.rg_moti.Name = "rg_moti"
        Me.rg_moti.Properties.Appearance.BackColor = System.Drawing.Color.Transparent
        Me.rg_moti.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 12.25!)
        Me.rg_moti.Properties.Appearance.Options.UseBackColor = True
        Me.rg_moti.Properties.Appearance.Options.UseFont = True
        Me.rg_moti.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder
        Me.rg_moti.Properties.Items.AddRange(New DevExpress.XtraEditors.Controls.RadioGroupItem() {New DevExpress.XtraEditors.Controls.RadioGroupItem("Falta", "Falta"), New DevExpress.XtraEditors.Controls.RadioGroupItem("Incapacidad", "Incapacidad"), New DevExpress.XtraEditors.Controls.RadioGroupItem("Permiso", "Permiso"), New DevExpress.XtraEditors.Controls.RadioGroupItem("Otro", "Otro")})
        Me.rg_moti.Size = New System.Drawing.Size(515, 79)
        Me.rg_moti.TabIndex = 45
        '
        'LabelControl3
        '
        Me.LabelControl3.Appearance.Font = New System.Drawing.Font("Tahoma", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl3.Appearance.Options.UseFont = True
        Me.LabelControl3.Location = New System.Drawing.Point(12, 180)
        Me.LabelControl3.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.LabelControl3.Name = "LabelControl3"
        Me.LabelControl3.Size = New System.Drawing.Size(53, 19)
        Me.LabelControl3.TabIndex = 44
        Me.LabelControl3.Text = "Fecha:"
        '
        'LabelControl2
        '
        Me.LabelControl2.Appearance.Font = New System.Drawing.Font("Tahoma", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl2.Appearance.Options.UseFont = True
        Me.LabelControl2.Location = New System.Drawing.Point(12, 132)
        Me.LabelControl2.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.LabelControl2.Name = "LabelControl2"
        Me.LabelControl2.Size = New System.Drawing.Size(74, 19)
        Me.LabelControl2.TabIndex = 43
        Me.LabelControl2.Text = "Estacion:"
        '
        'LabelControl1
        '
        Me.LabelControl1.Appearance.Font = New System.Drawing.Font("Tahoma", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl1.Appearance.Options.UseFont = True
        Me.LabelControl1.Location = New System.Drawing.Point(12, 83)
        Me.LabelControl1.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.LabelControl1.Name = "LabelControl1"
        Me.LabelControl1.Size = New System.Drawing.Size(82, 19)
        Me.LabelControl1.TabIndex = 42
        Me.LabelControl1.Text = "Operador:"
        '
        'LabelControl20
        '
        Me.LabelControl20.Appearance.Font = New System.Drawing.Font("Tahoma", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl20.Appearance.Options.UseFont = True
        Me.LabelControl20.Location = New System.Drawing.Point(12, 42)
        Me.LabelControl20.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.LabelControl20.Name = "LabelControl20"
        Me.LabelControl20.Size = New System.Drawing.Size(72, 19)
        Me.LabelControl20.TabIndex = 41
        Me.LabelControl20.Text = "Practica:"
        '
        'aaids_monitor_skill_special_reg
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(539, 340)
        Me.Controls.Add(Me.GroupControl1)
        Me.Name = "aaids_monitor_skill_special_reg"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "AAIDS - Practicas entrenamiento"
        CType(Me.GroupControl1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupControl1.ResumeLayout(False)
        Me.GroupControl1.PerformLayout()
        CType(Me.te_otro.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.rg_moti.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents GroupControl1 As DevExpress.XtraEditors.GroupControl
    Friend WithEvents rg_moti As DevExpress.XtraEditors.RadioGroup
    Friend WithEvents LabelControl3 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents LabelControl2 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents LabelControl1 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents LabelControl20 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents LabelControl8 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents te_otro As DevExpress.XtraEditors.TextEdit
    Friend WithEvents lbl_fech As DevExpress.XtraEditors.LabelControl
    Friend WithEvents lbl_esta As DevExpress.XtraEditors.LabelControl
    Friend WithEvents lbl_oper As DevExpress.XtraEditors.LabelControl
    Friend WithEvents lbl_prac As DevExpress.XtraEditors.LabelControl
    Friend WithEvents btn_consulta As DevExpress.XtraEditors.SimpleButton
End Class
