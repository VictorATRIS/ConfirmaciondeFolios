<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class aaids_templates_registro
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
        Dim ConditionValidationRule1 As DevExpress.XtraEditors.DXErrorProvider.ConditionValidationRule = New DevExpress.XtraEditors.DXErrorProvider.ConditionValidationRule
        Me.P1 = New System.Windows.Forms.Panel
        Me.GroupControl4 = New DevExpress.XtraEditors.GroupControl
        Me.lbl_nombre = New System.Windows.Forms.Label
        Me.Label1 = New System.Windows.Forms.Label
        Me.te_noreloj = New DevExpress.XtraEditors.TextEdit
        Me.btn_save = New DevExpress.XtraEditors.SimpleButton
        Me.pnlCont = New System.Windows.Forms.Panel
        Me.cbx_Ubicacion = New DevExpress.XtraEditors.ComboBoxEdit
        Me.LabelControl3 = New DevExpress.XtraEditors.LabelControl
        Me.lu_cond = New DevExpress.XtraEditors.LookUpEdit
        Me.lu_hta = New DevExpress.XtraEditors.LookUpEdit
        Me.te_descr = New DevExpress.XtraEditors.TextEdit
        Me.LabelControl2 = New DevExpress.XtraEditors.LabelControl
        Me.LabelControl1 = New DevExpress.XtraEditors.LabelControl
        Me.LabelControl32 = New DevExpress.XtraEditors.LabelControl
        Me.lbl_tab = New DevExpress.XtraEditors.LabelControl
        Me.LabelControl7 = New DevExpress.XtraEditors.LabelControl
        Me.lblTablero = New DevExpress.XtraEditors.LabelControl
        Me.btn_limpia = New DevExpress.XtraEditors.SimpleButton
        Me.btn_guarda = New DevExpress.XtraEditors.SimpleButton
        Me.lbl_tab2 = New DevExpress.XtraEditors.LabelControl
        Me.DxValidationProvider1 = New DevExpress.XtraEditors.DXErrorProvider.DXValidationProvider(Me.components)
        CType(Me.GroupControl4, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupControl4.SuspendLayout()
        CType(Me.te_noreloj.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.pnlCont.SuspendLayout()
        CType(Me.cbx_Ubicacion.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.lu_cond.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.lu_hta.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.te_descr.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DxValidationProvider1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'P1
        '
        Me.P1.BackColor = System.Drawing.Color.White
        Me.P1.Location = New System.Drawing.Point(1, 81)
        Me.P1.Name = "P1"
        Me.P1.Size = New System.Drawing.Size(1348, 646)
        Me.P1.TabIndex = 0
        '
        'GroupControl4
        '
        Me.GroupControl4.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.GroupControl4.Appearance.Font = New System.Drawing.Font("Tahoma", 18.25!)
        Me.GroupControl4.Appearance.Options.UseFont = True
        Me.GroupControl4.AppearanceCaption.Font = New System.Drawing.Font("Tahoma", 12.25!)
        Me.GroupControl4.AppearanceCaption.Options.UseFont = True
        Me.GroupControl4.Controls.Add(Me.lbl_nombre)
        Me.GroupControl4.Controls.Add(Me.Label1)
        Me.GroupControl4.Controls.Add(Me.te_noreloj)
        Me.GroupControl4.Location = New System.Drawing.Point(6, 9)
        Me.GroupControl4.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Style3D
        Me.GroupControl4.LookAndFeel.UseDefaultLookAndFeel = False
        Me.GroupControl4.Name = "GroupControl4"
        Me.GroupControl4.Size = New System.Drawing.Size(540, 66)
        Me.GroupControl4.TabIndex = 7
        Me.GroupControl4.Text = "Datos empleado"
        '
        'lbl_nombre
        '
        Me.lbl_nombre.AutoSize = True
        Me.lbl_nombre.Font = New System.Drawing.Font("Tahoma", 10.25!)
        Me.lbl_nombre.Location = New System.Drawing.Point(208, 35)
        Me.lbl_nombre.Name = "lbl_nombre"
        Me.lbl_nombre.Size = New System.Drawing.Size(0, 17)
        Me.lbl_nombre.TabIndex = 1
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Tahoma", 10.25!)
        Me.Label1.Location = New System.Drawing.Point(6, 35)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(60, 17)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "No reloj:"
        '
        'te_noreloj
        '
        Me.te_noreloj.Location = New System.Drawing.Point(72, 32)
        Me.te_noreloj.Name = "te_noreloj"
        Me.te_noreloj.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 10.25!)
        Me.te_noreloj.Properties.Appearance.Options.UseFont = True
        Me.te_noreloj.Size = New System.Drawing.Size(103, 23)
        Me.te_noreloj.TabIndex = 0
        '
        'btn_save
        '
        Me.btn_save.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.btn_save.Appearance.Font = New System.Drawing.Font("Tahoma", 12.25!)
        Me.btn_save.Appearance.Options.UseFont = True
        Me.btn_save.Location = New System.Drawing.Point(1218, 29)
        Me.btn_save.Name = "btn_save"
        Me.btn_save.Size = New System.Drawing.Size(120, 30)
        Me.btn_save.TabIndex = 8
        Me.btn_save.Text = "Terminar"
        '
        'pnlCont
        '
        Me.pnlCont.BackColor = System.Drawing.Color.Beige
        Me.pnlCont.Controls.Add(Me.cbx_Ubicacion)
        Me.pnlCont.Controls.Add(Me.LabelControl3)
        Me.pnlCont.Controls.Add(Me.lu_cond)
        Me.pnlCont.Controls.Add(Me.lu_hta)
        Me.pnlCont.Controls.Add(Me.te_descr)
        Me.pnlCont.Controls.Add(Me.LabelControl2)
        Me.pnlCont.Controls.Add(Me.LabelControl1)
        Me.pnlCont.Controls.Add(Me.LabelControl32)
        Me.pnlCont.Controls.Add(Me.lbl_tab)
        Me.pnlCont.Controls.Add(Me.LabelControl7)
        Me.pnlCont.Controls.Add(Me.lblTablero)
        Me.pnlCont.Controls.Add(Me.btn_limpia)
        Me.pnlCont.Controls.Add(Me.btn_guarda)
        Me.pnlCont.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlCont.Location = New System.Drawing.Point(0, 0)
        Me.pnlCont.Name = "pnlCont"
        Me.pnlCont.Size = New System.Drawing.Size(1350, 729)
        Me.pnlCont.TabIndex = 10
        Me.pnlCont.Visible = False
        '
        'cbx_Ubicacion
        '
        Me.cbx_Ubicacion.Location = New System.Drawing.Point(498, 318)
        Me.cbx_Ubicacion.Name = "cbx_Ubicacion"
        Me.cbx_Ubicacion.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 17.25!)
        Me.cbx_Ubicacion.Properties.Appearance.Options.UseFont = True
        Me.cbx_Ubicacion.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.cbx_Ubicacion.Size = New System.Drawing.Size(265, 34)
        Me.cbx_Ubicacion.TabIndex = 83
        ConditionValidationRule1.ConditionOperator = DevExpress.XtraEditors.DXErrorProvider.ConditionOperator.IsNotBlank
        ConditionValidationRule1.ErrorText = "Capture la ubicacion"
        Me.DxValidationProvider1.SetValidationRule(Me.cbx_Ubicacion, ConditionValidationRule1)
        '
        'LabelControl3
        '
        Me.LabelControl3.Appearance.Font = New System.Drawing.Font("Tahoma", 17.25!)
        Me.LabelControl3.Appearance.Options.UseFont = True
        Me.LabelControl3.Location = New System.Drawing.Point(356, 321)
        Me.LabelControl3.Name = "LabelControl3"
        Me.LabelControl3.Size = New System.Drawing.Size(105, 28)
        Me.LabelControl3.TabIndex = 82
        Me.LabelControl3.Text = "Ubicacion:"
        '
        'lu_cond
        '
        Me.lu_cond.Location = New System.Drawing.Point(498, 398)
        Me.lu_cond.Name = "lu_cond"
        Me.lu_cond.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 17.25!)
        Me.lu_cond.Properties.Appearance.Options.UseFont = True
        Me.lu_cond.Properties.BestFitMode = DevExpress.XtraEditors.Controls.BestFitMode.BestFitResizePopup
        Me.lu_cond.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.lu_cond.Properties.NullText = ""
        Me.lu_cond.Size = New System.Drawing.Size(265, 34)
        Me.lu_cond.TabIndex = 81
        '
        'lu_hta
        '
        Me.lu_hta.Location = New System.Drawing.Point(498, 242)
        Me.lu_hta.Name = "lu_hta"
        Me.lu_hta.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 17.25!)
        Me.lu_hta.Properties.Appearance.Options.UseFont = True
        Me.lu_hta.Properties.BestFitMode = DevExpress.XtraEditors.Controls.BestFitMode.BestFitResizePopup
        Me.lu_hta.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.lu_hta.Properties.NullText = ""
        Me.lu_hta.Size = New System.Drawing.Size(265, 34)
        Me.lu_hta.TabIndex = 80
        '
        'te_descr
        '
        Me.te_descr.Location = New System.Drawing.Point(498, 478)
        Me.te_descr.Name = "te_descr"
        Me.te_descr.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 17.25!)
        Me.te_descr.Properties.Appearance.Options.UseFont = True
        Me.te_descr.Size = New System.Drawing.Size(534, 34)
        Me.te_descr.TabIndex = 79
        '
        'LabelControl2
        '
        Me.LabelControl2.Appearance.Font = New System.Drawing.Font("Tahoma", 17.25!)
        Me.LabelControl2.Appearance.Options.UseFont = True
        Me.LabelControl2.Location = New System.Drawing.Point(356, 481)
        Me.LabelControl2.Name = "LabelControl2"
        Me.LabelControl2.Size = New System.Drawing.Size(124, 28)
        Me.LabelControl2.TabIndex = 78
        Me.LabelControl2.Text = "Descripcion:"
        '
        'LabelControl1
        '
        Me.LabelControl1.Appearance.Font = New System.Drawing.Font("Tahoma", 17.25!)
        Me.LabelControl1.Appearance.Options.UseFont = True
        Me.LabelControl1.Location = New System.Drawing.Point(356, 401)
        Me.LabelControl1.Name = "LabelControl1"
        Me.LabelControl1.Size = New System.Drawing.Size(106, 28)
        Me.LabelControl1.TabIndex = 76
        Me.LabelControl1.Text = "Condicion:"
        '
        'LabelControl32
        '
        Me.LabelControl32.Appearance.Font = New System.Drawing.Font("Tahoma", 17.25!)
        Me.LabelControl32.Appearance.Options.UseFont = True
        Me.LabelControl32.Location = New System.Drawing.Point(356, 245)
        Me.LabelControl32.Name = "LabelControl32"
        Me.LabelControl32.Size = New System.Drawing.Size(133, 28)
        Me.LabelControl32.TabIndex = 74
        Me.LabelControl32.Text = "Herramienta:"
        '
        'lbl_tab
        '
        Me.lbl_tab.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.lbl_tab.Appearance.Font = New System.Drawing.Font("Tahoma", 18.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbl_tab.Appearance.Options.UseFont = True
        Me.lbl_tab.Location = New System.Drawing.Point(579, 29)
        Me.lbl_tab.Name = "lbl_tab"
        Me.lbl_tab.Size = New System.Drawing.Size(220, 29)
        Me.lbl_tab.TabIndex = 8
        Me.lbl_tab.Text = "Puntos de revision"
        '
        'LabelControl7
        '
        Me.LabelControl7.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.LabelControl7.Appearance.Font = New System.Drawing.Font("Tahoma", 18.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl7.Appearance.Options.UseFont = True
        Me.LabelControl7.Location = New System.Drawing.Point(356, 163)
        Me.LabelControl7.Name = "LabelControl7"
        Me.LabelControl7.Size = New System.Drawing.Size(272, 29)
        Me.LabelControl7.TabIndex = 7
        Me.LabelControl7.Text = "Capture la informacion"
        '
        'lblTablero
        '
        Me.lblTablero.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.lblTablero.Appearance.Font = New System.Drawing.Font("Tahoma", 28.0!, System.Drawing.FontStyle.Bold)
        Me.lblTablero.Appearance.ForeColor = System.Drawing.Color.DarkBlue
        Me.lblTablero.Appearance.Options.UseFont = True
        Me.lblTablero.Appearance.Options.UseForeColor = True
        Me.lblTablero.Location = New System.Drawing.Point(412, 17)
        Me.lblTablero.Name = "lblTablero"
        Me.lblTablero.Size = New System.Drawing.Size(11, 45)
        Me.lblTablero.TabIndex = 5
        Me.lblTablero.Text = " "
        '
        'btn_limpia
        '
        Me.btn_limpia.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.btn_limpia.Appearance.Font = New System.Drawing.Font("Tahoma", 16.25!)
        Me.btn_limpia.Appearance.Options.UseFont = True
        Me.btn_limpia.Location = New System.Drawing.Point(755, 618)
        Me.btn_limpia.Name = "btn_limpia"
        Me.btn_limpia.Size = New System.Drawing.Size(160, 50)
        Me.btn_limpia.TabIndex = 3
        Me.btn_limpia.Text = "Cancelar"
        '
        'btn_guarda
        '
        Me.btn_guarda.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.btn_guarda.Appearance.Font = New System.Drawing.Font("Tahoma", 16.25!)
        Me.btn_guarda.Appearance.Options.UseFont = True
        Me.btn_guarda.Enabled = False
        Me.btn_guarda.Location = New System.Drawing.Point(548, 618)
        Me.btn_guarda.Name = "btn_guarda"
        Me.btn_guarda.Size = New System.Drawing.Size(160, 50)
        Me.btn_guarda.TabIndex = 2
        Me.btn_guarda.Text = "Registrar"
        '
        'lbl_tab2
        '
        Me.lbl_tab2.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.lbl_tab2.Appearance.Font = New System.Drawing.Font("Tahoma", 18.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbl_tab2.Appearance.Options.UseFont = True
        Me.lbl_tab2.Location = New System.Drawing.Point(727, 12)
        Me.lbl_tab2.Name = "lbl_tab2"
        Me.lbl_tab2.Size = New System.Drawing.Size(220, 29)
        Me.lbl_tab2.TabIndex = 11
        Me.lbl_tab2.Text = "Puntos de revision"
        '
        'aaids_templates_registro
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1350, 729)
        Me.Controls.Add(Me.pnlCont)
        Me.Controls.Add(Me.btn_save)
        Me.Controls.Add(Me.GroupControl4)
        Me.Controls.Add(Me.P1)
        Me.Controls.Add(Me.lbl_tab2)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "aaids_templates_registro"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "AAIDS - Registro templates"
        CType(Me.GroupControl4, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupControl4.ResumeLayout(False)
        Me.GroupControl4.PerformLayout()
        CType(Me.te_noreloj.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        Me.pnlCont.ResumeLayout(False)
        Me.pnlCont.PerformLayout()
        CType(Me.cbx_Ubicacion.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.lu_cond.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.lu_hta.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.te_descr.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DxValidationProvider1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents P1 As System.Windows.Forms.Panel
    Friend WithEvents GroupControl4 As DevExpress.XtraEditors.GroupControl
    Friend WithEvents te_noreloj As DevExpress.XtraEditors.TextEdit
    Friend WithEvents lbl_nombre As System.Windows.Forms.Label
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents btn_save As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents pnlCont As System.Windows.Forms.Panel
    Friend WithEvents lbl_tab As DevExpress.XtraEditors.LabelControl
    Friend WithEvents LabelControl7 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents lblTablero As DevExpress.XtraEditors.LabelControl
    Friend WithEvents btn_limpia As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents btn_guarda As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents lbl_tab2 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents te_descr As DevExpress.XtraEditors.TextEdit
    Friend WithEvents LabelControl2 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents LabelControl1 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents LabelControl32 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents DxValidationProvider1 As DevExpress.XtraEditors.DXErrorProvider.DXValidationProvider
    Friend WithEvents lu_cond As DevExpress.XtraEditors.LookUpEdit
    Friend WithEvents lu_hta As DevExpress.XtraEditors.LookUpEdit
    Friend WithEvents cbx_Ubicacion As DevExpress.XtraEditors.ComboBoxEdit
    Friend WithEvents LabelControl3 As DevExpress.XtraEditors.LabelControl
End Class
