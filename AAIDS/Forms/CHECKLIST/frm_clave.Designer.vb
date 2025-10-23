<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frm_clave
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
        Me.lbl_tipo = New DevExpress.XtraEditors.LabelControl
        Me.lu_dpto = New DevExpress.XtraEditors.LookUpEdit
        Me.dt_fecha = New System.Windows.Forms.DateTimePicker
        Me.te_text = New DevExpress.XtraEditors.MemoEdit
        Me.LabelControl1 = New DevExpress.XtraEditors.LabelControl
        Me.lbl_resp = New DevExpress.XtraEditors.LabelControl
        Me.TextEdit1 = New DevExpress.XtraEditors.TextEdit
        Me.Timer1 = New System.Windows.Forms.Timer(Me.components)
        Me.PanelContramedida = New System.Windows.Forms.Panel
        Me.Label2 = New System.Windows.Forms.Label
        Me.te_cc = New DevExpress.XtraEditors.TextEdit
        Me.Label1 = New System.Windows.Forms.Label
        CType(Me.lu_dpto.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.te_text.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TextEdit1.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.PanelContramedida.SuspendLayout()
        CType(Me.te_cc.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'lbl_tipo
        '
        Me.lbl_tipo.Appearance.Font = New System.Drawing.Font("Tahoma", 12.25!)
        Me.lbl_tipo.Appearance.Options.UseFont = True
        Me.lbl_tipo.Location = New System.Drawing.Point(12, 22)
        Me.lbl_tipo.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.lbl_tipo.Name = "lbl_tipo"
        Me.lbl_tipo.Size = New System.Drawing.Size(112, 19)
        Me.lbl_tipo.TabIndex = 41
        Me.lbl_tipo.Text = "Contramedidas:"
        '
        'lu_dpto
        '
        Me.lu_dpto.Location = New System.Drawing.Point(143, 121)
        Me.lu_dpto.Margin = New System.Windows.Forms.Padding(1)
        Me.lu_dpto.Name = "lu_dpto"
        Me.lu_dpto.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 12.0!)
        Me.lu_dpto.Properties.Appearance.Options.UseFont = True
        Me.lu_dpto.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.lu_dpto.Properties.NullText = ""
        Me.lu_dpto.Size = New System.Drawing.Size(237, 26)
        Me.lu_dpto.TabIndex = 1
        '
        'dt_fecha
        '
        Me.dt_fecha.CalendarFont = New System.Drawing.Font("Tahoma", 12.0!)
        Me.dt_fecha.CustomFormat = "dd/MMM/yyyy hh:mm"
        Me.dt_fecha.Font = New System.Drawing.Font("Tahoma", 12.8!)
        Me.dt_fecha.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.dt_fecha.Location = New System.Drawing.Point(143, 119)
        Me.dt_fecha.Name = "dt_fecha"
        Me.dt_fecha.Size = New System.Drawing.Size(237, 28)
        Me.dt_fecha.TabIndex = 45
        '
        'te_text
        '
        Me.te_text.Location = New System.Drawing.Point(12, 48)
        Me.te_text.Name = "te_text"
        Me.te_text.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 12.25!)
        Me.te_text.Properties.Appearance.Options.UseFont = True
        Me.te_text.Properties.MaxLength = 50
        Me.te_text.Size = New System.Drawing.Size(370, 57)
        Me.te_text.TabIndex = 0
        '
        'LabelControl1
        '
        Me.LabelControl1.Appearance.Font = New System.Drawing.Font("Tahoma", 12.25!)
        Me.LabelControl1.Appearance.Options.UseFont = True
        Me.LabelControl1.Location = New System.Drawing.Point(12, 126)
        Me.LabelControl1.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.LabelControl1.Name = "LabelControl1"
        Me.LabelControl1.Size = New System.Drawing.Size(112, 19)
        Me.LabelControl1.TabIndex = 48
        Me.LabelControl1.Text = "Fecha promesa:"
        '
        'lbl_resp
        '
        Me.lbl_resp.Appearance.Font = New System.Drawing.Font("Tahoma", 12.25!)
        Me.lbl_resp.Appearance.Options.UseFont = True
        Me.lbl_resp.Location = New System.Drawing.Point(12, 182)
        Me.lbl_resp.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.lbl_resp.Name = "lbl_resp"
        Me.lbl_resp.Size = New System.Drawing.Size(44, 19)
        Me.lbl_resp.TabIndex = 47
        Me.lbl_resp.Text = "Clave:"
        '
        'TextEdit1
        '
        Me.TextEdit1.Location = New System.Drawing.Point(143, 175)
        Me.TextEdit1.Name = "TextEdit1"
        Me.TextEdit1.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 12.25!)
        Me.TextEdit1.Properties.Appearance.Options.UseFont = True
        Me.TextEdit1.Properties.PasswordChar = Global.Microsoft.VisualBasic.ChrW(42)
        Me.TextEdit1.Size = New System.Drawing.Size(236, 26)
        Me.TextEdit1.TabIndex = 2
        '
        'Timer1
        '
        Me.Timer1.Interval = 500
        '
        'PanelContramedida
        '
        Me.PanelContramedida.BackColor = System.Drawing.Color.Gainsboro
        Me.PanelContramedida.Controls.Add(Me.Label2)
        Me.PanelContramedida.Controls.Add(Me.te_cc)
        Me.PanelContramedida.Controls.Add(Me.Label1)
        Me.PanelContramedida.Dock = System.Windows.Forms.DockStyle.Fill
        Me.PanelContramedida.Location = New System.Drawing.Point(0, 0)
        Me.PanelContramedida.Name = "PanelContramedida"
        Me.PanelContramedida.Size = New System.Drawing.Size(392, 219)
        Me.PanelContramedida.TabIndex = 49
        Me.PanelContramedida.Visible = False
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Tahoma", 12.25!)
        Me.Label2.Location = New System.Drawing.Point(31, 84)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(258, 21)
        Me.Label2.TabIndex = 2
        Me.Label2.Text = "Escanee su gafete para continuar"
        '
        'te_cc
        '
        Me.te_cc.Location = New System.Drawing.Point(106, 116)
        Me.te_cc.Name = "te_cc"
        Me.te_cc.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 12.25!)
        Me.te_cc.Properties.Appearance.Options.UseFont = True
        Me.te_cc.Properties.PasswordChar = Global.Microsoft.VisualBasic.ChrW(42)
        Me.te_cc.Size = New System.Drawing.Size(199, 26)
        Me.te_cc.TabIndex = 1
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.BackColor = System.Drawing.Color.Black
        Me.Label1.Font = New System.Drawing.Font("Tahoma", 12.25!)
        Me.Label1.ForeColor = System.Drawing.Color.White
        Me.Label1.Location = New System.Drawing.Point(3, 0)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(205, 21)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "Captura de contramedidas"
        '
        'frm_clave
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(392, 219)
        Me.Controls.Add(Me.TextEdit1)
        Me.Controls.Add(Me.LabelControl1)
        Me.Controls.Add(Me.lbl_resp)
        Me.Controls.Add(Me.te_text)
        Me.Controls.Add(Me.lu_dpto)
        Me.Controls.Add(Me.dt_fecha)
        Me.Controls.Add(Me.lbl_tipo)
        Me.Controls.Add(Me.PanelContramedida)
        Me.Name = "frm_clave"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Detalle"
        CType(Me.lu_dpto.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.te_text.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TextEdit1.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        Me.PanelContramedida.ResumeLayout(False)
        Me.PanelContramedida.PerformLayout()
        CType(Me.te_cc.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents lbl_tipo As DevExpress.XtraEditors.LabelControl
    Friend WithEvents lu_dpto As DevExpress.XtraEditors.LookUpEdit
    Friend WithEvents dt_fecha As System.Windows.Forms.DateTimePicker
    Friend WithEvents te_text As DevExpress.XtraEditors.MemoEdit
    Friend WithEvents LabelControl1 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents lbl_resp As DevExpress.XtraEditors.LabelControl
    Friend WithEvents TextEdit1 As DevExpress.XtraEditors.TextEdit
    Friend WithEvents Timer1 As System.Windows.Forms.Timer
    Friend WithEvents PanelContramedida As System.Windows.Forms.Panel
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents te_cc As DevExpress.XtraEditors.TextEdit
End Class
