<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class uc_menu_picas
    Inherits DevExpress.XtraEditors.XtraUserControl

    'UserControl overrides dispose to clean up the component list.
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(uc_menu_picas))
        Me.pnl = New System.Windows.Forms.Panel
        Me.Panel_manual = New System.Windows.Forms.Panel
        Me.btn_aceptar = New DevExpress.XtraEditors.SimpleButton
        Me.btn_Cancelar = New DevExpress.XtraEditors.SimpleButton
        Me.tb_Pica = New DevExpress.XtraEditors.LookUpEdit
        Me.lbl_nombre = New DevExpress.XtraEditors.LabelControl
        Me.LabelControl8 = New DevExpress.XtraEditors.LabelControl
        Me.LabelControl4 = New DevExpress.XtraEditors.LabelControl
        Me.SimpleButton5 = New DevExpress.XtraEditors.SimpleButton
        Me.LabelControl7 = New DevExpress.XtraEditors.LabelControl
        Me.SimpleButton4 = New DevExpress.XtraEditors.SimpleButton
        Me.LabelControl6 = New DevExpress.XtraEditors.LabelControl
        Me.SimpleButton3 = New DevExpress.XtraEditors.SimpleButton
        Me.LabelControl5 = New DevExpress.XtraEditors.LabelControl
        Me.LabelControl1 = New DevExpress.XtraEditors.LabelControl
        Me.pnl.SuspendLayout()
        Me.Panel_manual.SuspendLayout()
        CType(Me.tb_Pica.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'pnl
        '
        Me.pnl.BackColor = System.Drawing.Color.SeaGreen
        Me.pnl.Controls.Add(Me.Panel_manual)
        Me.pnl.Controls.Add(Me.SimpleButton5)
        Me.pnl.Controls.Add(Me.LabelControl7)
        Me.pnl.Controls.Add(Me.SimpleButton4)
        Me.pnl.Controls.Add(Me.LabelControl6)
        Me.pnl.Controls.Add(Me.SimpleButton3)
        Me.pnl.Controls.Add(Me.LabelControl5)
        Me.pnl.Controls.Add(Me.LabelControl1)
        Me.pnl.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnl.Location = New System.Drawing.Point(0, 0)
        Me.pnl.Name = "pnl"
        Me.pnl.Size = New System.Drawing.Size(1221, 719)
        Me.pnl.TabIndex = 5
        '
        'Panel_manual
        '
        Me.Panel_manual.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.Panel_manual.BackColor = System.Drawing.Color.WhiteSmoke
        Me.Panel_manual.Controls.Add(Me.btn_aceptar)
        Me.Panel_manual.Controls.Add(Me.btn_Cancelar)
        Me.Panel_manual.Controls.Add(Me.tb_Pica)
        Me.Panel_manual.Controls.Add(Me.lbl_nombre)
        Me.Panel_manual.Controls.Add(Me.LabelControl8)
        Me.Panel_manual.Controls.Add(Me.LabelControl4)
        Me.Panel_manual.Location = New System.Drawing.Point(335, 176)
        Me.Panel_manual.Name = "Panel_manual"
        Me.Panel_manual.Size = New System.Drawing.Size(557, 313)
        Me.Panel_manual.TabIndex = 159
        Me.Panel_manual.Visible = False
        '
        'btn_aceptar
        '
        Me.btn_aceptar.Appearance.BackColor = System.Drawing.Color.White
        Me.btn_aceptar.Appearance.BackColor2 = System.Drawing.Color.White
        Me.btn_aceptar.Appearance.BorderColor = System.Drawing.Color.SeaGreen
        Me.btn_aceptar.Appearance.Font = New System.Drawing.Font("Tahoma", 10.25!)
        Me.btn_aceptar.Appearance.ForeColor = System.Drawing.Color.Black
        Me.btn_aceptar.Appearance.Options.UseBackColor = True
        Me.btn_aceptar.Appearance.Options.UseBorderColor = True
        Me.btn_aceptar.Appearance.Options.UseFont = True
        Me.btn_aceptar.Appearance.Options.UseForeColor = True
        Me.btn_aceptar.ButtonStyle = DevExpress.XtraEditors.Controls.BorderStyles.Style3D
        Me.btn_aceptar.Location = New System.Drawing.Point(150, 199)
        Me.btn_aceptar.Name = "btn_aceptar"
        Me.btn_aceptar.Size = New System.Drawing.Size(112, 30)
        Me.btn_aceptar.TabIndex = 175
        Me.btn_aceptar.Text = "Aceptar"
        '
        'btn_Cancelar
        '
        Me.btn_Cancelar.Appearance.BackColor = System.Drawing.Color.White
        Me.btn_Cancelar.Appearance.BackColor2 = System.Drawing.Color.White
        Me.btn_Cancelar.Appearance.BorderColor = System.Drawing.Color.Red
        Me.btn_Cancelar.Appearance.Font = New System.Drawing.Font("Tahoma", 10.25!)
        Me.btn_Cancelar.Appearance.ForeColor = System.Drawing.Color.Black
        Me.btn_Cancelar.Appearance.Options.UseBackColor = True
        Me.btn_Cancelar.Appearance.Options.UseBorderColor = True
        Me.btn_Cancelar.Appearance.Options.UseFont = True
        Me.btn_Cancelar.Appearance.Options.UseForeColor = True
        Me.btn_Cancelar.ButtonStyle = DevExpress.XtraEditors.Controls.BorderStyles.Style3D
        Me.btn_Cancelar.Location = New System.Drawing.Point(331, 199)
        Me.btn_Cancelar.Name = "btn_Cancelar"
        Me.btn_Cancelar.Size = New System.Drawing.Size(112, 30)
        Me.btn_Cancelar.TabIndex = 174
        Me.btn_Cancelar.Text = "Cancelar"
        '
        'tb_Pica
        '
        Me.tb_Pica.Location = New System.Drawing.Point(277, 109)
        Me.tb_Pica.Margin = New System.Windows.Forms.Padding(2, 3, 2, 3)
        Me.tb_Pica.Name = "tb_Pica"
        Me.tb_Pica.Properties.Appearance.Options.UseTextOptions = True
        Me.tb_Pica.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center
        Me.tb_Pica.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.tb_Pica.Properties.NullText = ""
        Me.tb_Pica.Size = New System.Drawing.Size(176, 20)
        Me.tb_Pica.TabIndex = 173
        '
        'lbl_nombre
        '
        Me.lbl_nombre.Appearance.Font = New System.Drawing.Font("Tahoma", 11.25!)
        Me.lbl_nombre.Appearance.Options.UseFont = True
        Me.lbl_nombre.Location = New System.Drawing.Point(406, 101)
        Me.lbl_nombre.Name = "lbl_nombre"
        Me.lbl_nombre.Size = New System.Drawing.Size(0, 18)
        Me.lbl_nombre.TabIndex = 172
        '
        'LabelControl8
        '
        Me.LabelControl8.Appearance.Font = New System.Drawing.Font("Tahoma", 11.25!)
        Me.LabelControl8.Appearance.Options.UseFont = True
        Me.LabelControl8.Location = New System.Drawing.Point(135, 111)
        Me.LabelControl8.Name = "LabelControl8"
        Me.LabelControl8.Size = New System.Drawing.Size(130, 18)
        Me.LabelControl8.TabIndex = 171
        Me.LabelControl8.Text = "Seleccione una pica:"
        '
        'LabelControl4
        '
        Me.LabelControl4.Appearance.Font = New System.Drawing.Font("Tahoma", 21.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl4.Appearance.Options.UseFont = True
        Me.LabelControl4.Location = New System.Drawing.Point(150, 25)
        Me.LabelControl4.Name = "LabelControl4"
        Me.LabelControl4.Size = New System.Drawing.Size(266, 35)
        Me.LabelControl4.TabIndex = 159
        Me.LabelControl4.Text = "Manuales de picas"
        '
        'SimpleButton5
        '
        Me.SimpleButton5.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.SimpleButton5.Appearance.BackColor = System.Drawing.Color.White
        Me.SimpleButton5.Appearance.BackColor2 = System.Drawing.Color.White
        Me.SimpleButton5.Appearance.BorderColor = System.Drawing.Color.White
        Me.SimpleButton5.Appearance.Font = New System.Drawing.Font("Tahoma", 11.25!)
        Me.SimpleButton5.Appearance.ForeColor = System.Drawing.Color.White
        Me.SimpleButton5.Appearance.Options.UseBackColor = True
        Me.SimpleButton5.Appearance.Options.UseBorderColor = True
        Me.SimpleButton5.Appearance.Options.UseFont = True
        Me.SimpleButton5.Appearance.Options.UseForeColor = True
        Me.SimpleButton5.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.SimpleButton5.ButtonStyle = DevExpress.XtraEditors.Controls.BorderStyles.Simple
        Me.SimpleButton5.Image = CType(resources.GetObject("SimpleButton5.Image"), System.Drawing.Image)
        Me.SimpleButton5.ImageLocation = DevExpress.XtraEditors.ImageLocation.TopCenter
        Me.SimpleButton5.Location = New System.Drawing.Point(862, 242)
        Me.SimpleButton5.Name = "SimpleButton5"
        Me.SimpleButton5.Size = New System.Drawing.Size(301, 225)
        Me.SimpleButton5.TabIndex = 127
        '
        'LabelControl7
        '
        Me.LabelControl7.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.LabelControl7.Appearance.BackColor = System.Drawing.Color.MidnightBlue
        Me.LabelControl7.Appearance.Font = New System.Drawing.Font("Tahoma", 18.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl7.Appearance.ForeColor = System.Drawing.Color.White
        Me.LabelControl7.Appearance.Options.UseBackColor = True
        Me.LabelControl7.Appearance.Options.UseFont = True
        Me.LabelControl7.Appearance.Options.UseForeColor = True
        Me.LabelControl7.Appearance.Options.UseTextOptions = True
        Me.LabelControl7.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center
        Me.LabelControl7.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None
        Me.LabelControl7.Location = New System.Drawing.Point(862, 206)
        Me.LabelControl7.Name = "LabelControl7"
        Me.LabelControl7.Size = New System.Drawing.Size(301, 30)
        Me.LabelControl7.TabIndex = 126
        Me.LabelControl7.Text = "ANORMALIDADES"
        '
        'SimpleButton4
        '
        Me.SimpleButton4.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.SimpleButton4.Appearance.BackColor = System.Drawing.Color.White
        Me.SimpleButton4.Appearance.BackColor2 = System.Drawing.Color.White
        Me.SimpleButton4.Appearance.BorderColor = System.Drawing.Color.White
        Me.SimpleButton4.Appearance.Font = New System.Drawing.Font("Tahoma", 11.25!)
        Me.SimpleButton4.Appearance.ForeColor = System.Drawing.Color.White
        Me.SimpleButton4.Appearance.Options.UseBackColor = True
        Me.SimpleButton4.Appearance.Options.UseBorderColor = True
        Me.SimpleButton4.Appearance.Options.UseFont = True
        Me.SimpleButton4.Appearance.Options.UseForeColor = True
        Me.SimpleButton4.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.SimpleButton4.ButtonStyle = DevExpress.XtraEditors.Controls.BorderStyles.Simple
        Me.SimpleButton4.Image = CType(resources.GetObject("SimpleButton4.Image"), System.Drawing.Image)
        Me.SimpleButton4.ImageLocation = DevExpress.XtraEditors.ImageLocation.MiddleCenter
        Me.SimpleButton4.Location = New System.Drawing.Point(415, 242)
        Me.SimpleButton4.Name = "SimpleButton4"
        Me.SimpleButton4.Size = New System.Drawing.Size(427, 225)
        Me.SimpleButton4.TabIndex = 125
        '
        'LabelControl6
        '
        Me.LabelControl6.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.LabelControl6.Appearance.BackColor = System.Drawing.Color.MidnightBlue
        Me.LabelControl6.Appearance.Font = New System.Drawing.Font("Tahoma", 18.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl6.Appearance.ForeColor = System.Drawing.Color.White
        Me.LabelControl6.Appearance.Options.UseBackColor = True
        Me.LabelControl6.Appearance.Options.UseFont = True
        Me.LabelControl6.Appearance.Options.UseForeColor = True
        Me.LabelControl6.Appearance.Options.UseTextOptions = True
        Me.LabelControl6.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center
        Me.LabelControl6.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None
        Me.LabelControl6.Location = New System.Drawing.Point(415, 206)
        Me.LabelControl6.Name = "LabelControl6"
        Me.LabelControl6.Size = New System.Drawing.Size(427, 30)
        Me.LabelControl6.TabIndex = 124
        Me.LabelControl6.Text = "ESTANDAR PARA USO DE PICAS"
        '
        'SimpleButton3
        '
        Me.SimpleButton3.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.SimpleButton3.Appearance.BackColor = System.Drawing.Color.White
        Me.SimpleButton3.Appearance.BackColor2 = System.Drawing.Color.White
        Me.SimpleButton3.Appearance.BorderColor = System.Drawing.Color.White
        Me.SimpleButton3.Appearance.Font = New System.Drawing.Font("Tahoma", 11.25!)
        Me.SimpleButton3.Appearance.ForeColor = System.Drawing.Color.White
        Me.SimpleButton3.Appearance.Options.UseBackColor = True
        Me.SimpleButton3.Appearance.Options.UseBorderColor = True
        Me.SimpleButton3.Appearance.Options.UseFont = True
        Me.SimpleButton3.Appearance.Options.UseForeColor = True
        Me.SimpleButton3.BackgroundImage = CType(resources.GetObject("SimpleButton3.BackgroundImage"), System.Drawing.Image)
        Me.SimpleButton3.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.SimpleButton3.ButtonStyle = DevExpress.XtraEditors.Controls.BorderStyles.Simple
        Me.SimpleButton3.Image = CType(resources.GetObject("SimpleButton3.Image"), System.Drawing.Image)
        Me.SimpleButton3.ImageLocation = DevExpress.XtraEditors.ImageLocation.MiddleCenter
        Me.SimpleButton3.Location = New System.Drawing.Point(55, 242)
        Me.SimpleButton3.Name = "SimpleButton3"
        Me.SimpleButton3.Size = New System.Drawing.Size(338, 225)
        Me.SimpleButton3.TabIndex = 123
        '
        'LabelControl5
        '
        Me.LabelControl5.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.LabelControl5.Appearance.BackColor = System.Drawing.Color.MidnightBlue
        Me.LabelControl5.Appearance.Font = New System.Drawing.Font("Tahoma", 18.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl5.Appearance.ForeColor = System.Drawing.Color.White
        Me.LabelControl5.Appearance.Options.UseBackColor = True
        Me.LabelControl5.Appearance.Options.UseFont = True
        Me.LabelControl5.Appearance.Options.UseForeColor = True
        Me.LabelControl5.Appearance.Options.UseTextOptions = True
        Me.LabelControl5.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center
        Me.LabelControl5.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None
        Me.LabelControl5.Location = New System.Drawing.Point(55, 206)
        Me.LabelControl5.Name = "LabelControl5"
        Me.LabelControl5.Size = New System.Drawing.Size(338, 30)
        Me.LabelControl5.TabIndex = 122
        Me.LabelControl5.Text = "MANUAL "
        '
        'LabelControl1
        '
        Me.LabelControl1.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.LabelControl1.Appearance.BackColor = System.Drawing.Color.SeaGreen
        Me.LabelControl1.Appearance.Font = New System.Drawing.Font("Bookman Old Style", 36.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl1.Appearance.ForeColor = System.Drawing.Color.Black
        Me.LabelControl1.Appearance.Options.UseBackColor = True
        Me.LabelControl1.Appearance.Options.UseFont = True
        Me.LabelControl1.Appearance.Options.UseForeColor = True
        Me.LabelControl1.LineColor = System.Drawing.Color.Transparent
        Me.LabelControl1.Location = New System.Drawing.Point(374, 27)
        Me.LabelControl1.Name = "LabelControl1"
        Me.LabelControl1.Size = New System.Drawing.Size(476, 56)
        Me.LabelControl1.TabIndex = 114
        Me.LabelControl1.Text = "MANUAL DE PICAS"
        '
        'uc_menu_picas
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.Controls.Add(Me.pnl)
        Me.Name = "uc_menu_picas"
        Me.Size = New System.Drawing.Size(1221, 719)
        Me.pnl.ResumeLayout(False)
        Me.pnl.PerformLayout()
        Me.Panel_manual.ResumeLayout(False)
        Me.Panel_manual.PerformLayout()
        CType(Me.tb_Pica.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents pnl As System.Windows.Forms.Panel
    Friend WithEvents SimpleButton5 As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents LabelControl7 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents SimpleButton4 As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents LabelControl6 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents SimpleButton3 As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents LabelControl5 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents LabelControl1 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents Panel_manual As System.Windows.Forms.Panel
    Friend WithEvents LabelControl4 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents tb_Pica As DevExpress.XtraEditors.LookUpEdit
    Friend WithEvents lbl_nombre As DevExpress.XtraEditors.LabelControl
    Friend WithEvents LabelControl8 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents btn_aceptar As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents btn_Cancelar As DevExpress.XtraEditors.SimpleButton

End Class
