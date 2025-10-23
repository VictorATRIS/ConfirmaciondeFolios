<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class aaids_monitor_picas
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
        Me.Timer1 = New System.Windows.Forms.Timer(Me.components)
        Me.Timer_prod = New System.Windows.Forms.Timer(Me.components)
        Me.SerialPort1 = New System.IO.Ports.SerialPort(Me.components)
        Me.BarManager2 = New DevExpress.XtraBars.BarManager(Me.components)
        Me.Bar2 = New DevExpress.XtraBars.Bar
        Me.BarSubItem1 = New DevExpress.XtraBars.BarSubItem
        Me.BarButtonItem8 = New DevExpress.XtraBars.BarButtonItem
        Me.BarDockControl1 = New DevExpress.XtraBars.BarDockControl
        Me.BarDockControl2 = New DevExpress.XtraBars.BarDockControl
        Me.BarDockControl3 = New DevExpress.XtraBars.BarDockControl
        Me.BarDockControl4 = New DevExpress.XtraBars.BarDockControl
        Me.pnl = New System.Windows.Forms.Panel
        Me.Panel1 = New System.Windows.Forms.Panel
        Me.XtraTabControl1 = New DevExpress.XtraTab.XtraTabControl
        Me.XtraTabPage1 = New DevExpress.XtraTab.XtraTabPage
        Me.tb_Pica = New DevExpress.XtraEditors.LookUpEdit
        Me.btn_guardarManual = New DevExpress.XtraEditors.SimpleButton
        Me.teArchivoManual = New DevExpress.XtraEditors.ButtonEdit
        Me.LabelControl3 = New DevExpress.XtraEditors.LabelControl
        Me.lbl_nombre = New DevExpress.XtraEditors.LabelControl
        Me.LabelControl2 = New DevExpress.XtraEditors.LabelControl
        Me.LabelControl1 = New DevExpress.XtraEditors.LabelControl
        Me.XtraTabPage2 = New DevExpress.XtraTab.XtraTabPage
        Me.btn_guardarEstandar = New DevExpress.XtraEditors.SimpleButton
        Me.teArchivoEstandar = New DevExpress.XtraEditors.ButtonEdit
        Me.LabelControl6 = New DevExpress.XtraEditors.LabelControl
        Me.LabelControl9 = New DevExpress.XtraEditors.LabelControl
        Me.XtraTabPage3 = New DevExpress.XtraTab.XtraTabPage
        Me.btnGuardarAnormalidad = New DevExpress.XtraEditors.SimpleButton
        Me.teArchivoAnormalidad = New DevExpress.XtraEditors.ButtonEdit
        Me.LabelControl11 = New DevExpress.XtraEditors.LabelControl
        Me.LabelControl13 = New DevExpress.XtraEditors.LabelControl
        Me.btn_Cancelar = New DevExpress.XtraEditors.SimpleButton
        Me.Panel_pass = New System.Windows.Forms.Panel
        Me.LabelControl4 = New DevExpress.XtraEditors.LabelControl
        Me.SimpleButton1 = New DevExpress.XtraEditors.SimpleButton
        Me.LabelControl5 = New DevExpress.XtraEditors.LabelControl
        Me.LabelControl7 = New DevExpress.XtraEditors.LabelControl
        Me.TB_reloj = New System.Windows.Forms.TextBox
        CType(Me.BarManager2, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.pnl.SuspendLayout()
        Me.Panel1.SuspendLayout()
        CType(Me.XtraTabControl1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.XtraTabControl1.SuspendLayout()
        Me.XtraTabPage1.SuspendLayout()
        CType(Me.tb_Pica.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.teArchivoManual.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.XtraTabPage2.SuspendLayout()
        CType(Me.teArchivoEstandar.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.XtraTabPage3.SuspendLayout()
        CType(Me.teArchivoAnormalidad.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel_pass.SuspendLayout()
        Me.SuspendLayout()
        '
        'Timer1
        '
        Me.Timer1.Enabled = True
        Me.Timer1.Interval = 5000
        '
        'Timer_prod
        '
        Me.Timer_prod.Enabled = True
        Me.Timer_prod.Interval = 1800000
        '
        'BarManager2
        '
        Me.BarManager2.Bars.AddRange(New DevExpress.XtraBars.Bar() {Me.Bar2})
        Me.BarManager2.DockControls.Add(Me.BarDockControl1)
        Me.BarManager2.DockControls.Add(Me.BarDockControl2)
        Me.BarManager2.DockControls.Add(Me.BarDockControl3)
        Me.BarManager2.DockControls.Add(Me.BarDockControl4)
        Me.BarManager2.Form = Me
        Me.BarManager2.Items.AddRange(New DevExpress.XtraBars.BarItem() {Me.BarSubItem1, Me.BarButtonItem8})
        Me.BarManager2.MainMenu = Me.Bar2
        Me.BarManager2.MaxItemId = 21
        '
        'Bar2
        '
        Me.Bar2.BarName = "Main menu"
        Me.Bar2.DockCol = 0
        Me.Bar2.DockRow = 0
        Me.Bar2.DockStyle = DevExpress.XtraBars.BarDockStyle.Top
        Me.Bar2.FloatLocation = New System.Drawing.Point(-52, 147)
        Me.Bar2.LinksPersistInfo.AddRange(New DevExpress.XtraBars.LinkPersistInfo() {New DevExpress.XtraBars.LinkPersistInfo(Me.BarSubItem1)})
        Me.Bar2.OptionsBar.MultiLine = True
        Me.Bar2.OptionsBar.UseWholeRow = True
        Me.Bar2.Text = "Main menu"
        '
        'BarSubItem1
        '
        Me.BarSubItem1.Caption = "Administracion"
        Me.BarSubItem1.Id = 7
        Me.BarSubItem1.LinksPersistInfo.AddRange(New DevExpress.XtraBars.LinkPersistInfo() {New DevExpress.XtraBars.LinkPersistInfo(Me.BarButtonItem8)})
        Me.BarSubItem1.Name = "BarSubItem1"
        '
        'BarButtonItem8
        '
        Me.BarButtonItem8.Caption = "Administrador de Manuales"
        Me.BarButtonItem8.Id = 20
        Me.BarButtonItem8.Name = "BarButtonItem8"
        '
        'pnl
        '
        Me.pnl.BackColor = System.Drawing.Color.SeaGreen
        Me.pnl.Controls.Add(Me.Panel1)
        Me.pnl.Controls.Add(Me.Panel_pass)
        Me.pnl.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnl.Location = New System.Drawing.Point(0, 24)
        Me.pnl.Name = "pnl"
        Me.pnl.Size = New System.Drawing.Size(1207, 723)
        Me.pnl.TabIndex = 4
        '
        'Panel1
        '
        Me.Panel1.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.Panel1.BackColor = System.Drawing.Color.WhiteSmoke
        Me.Panel1.Controls.Add(Me.XtraTabControl1)
        Me.Panel1.Controls.Add(Me.btn_Cancelar)
        Me.Panel1.Location = New System.Drawing.Point(208, 75)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(840, 425)
        Me.Panel1.TabIndex = 5
        '
        'XtraTabControl1
        '
        Me.XtraTabControl1.AccessibleDescription = ""
        Me.XtraTabControl1.Location = New System.Drawing.Point(6, 41)
        Me.XtraTabControl1.Name = "XtraTabControl1"
        Me.XtraTabControl1.SelectedTabPage = Me.XtraTabPage1
        Me.XtraTabControl1.Size = New System.Drawing.Size(831, 384)
        Me.XtraTabControl1.TabIndex = 163
        Me.XtraTabControl1.TabPages.AddRange(New DevExpress.XtraTab.XtraTabPage() {Me.XtraTabPage1, Me.XtraTabPage2, Me.XtraTabPage3})
        '
        'XtraTabPage1
        '
        Me.XtraTabPage1.Controls.Add(Me.tb_Pica)
        Me.XtraTabPage1.Controls.Add(Me.btn_guardarManual)
        Me.XtraTabPage1.Controls.Add(Me.teArchivoManual)
        Me.XtraTabPage1.Controls.Add(Me.LabelControl3)
        Me.XtraTabPage1.Controls.Add(Me.lbl_nombre)
        Me.XtraTabPage1.Controls.Add(Me.LabelControl2)
        Me.XtraTabPage1.Controls.Add(Me.LabelControl1)
        Me.XtraTabPage1.Name = "XtraTabPage1"
        Me.XtraTabPage1.Size = New System.Drawing.Size(822, 353)
        Me.XtraTabPage1.Text = "Manual picas"
        '
        'tb_Pica
        '
        Me.tb_Pica.Location = New System.Drawing.Point(276, 145)
        Me.tb_Pica.Margin = New System.Windows.Forms.Padding(2, 3, 2, 3)
        Me.tb_Pica.Name = "tb_Pica"
        Me.tb_Pica.Properties.Appearance.Options.UseTextOptions = True
        Me.tb_Pica.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center
        Me.tb_Pica.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.tb_Pica.Properties.NullText = ""
        Me.tb_Pica.Size = New System.Drawing.Size(176, 20)
        Me.tb_Pica.TabIndex = 170
        '
        'btn_guardarManual
        '
        Me.btn_guardarManual.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.btn_guardarManual.Appearance.Font = New System.Drawing.Font("Tahoma", 10.25!)
        Me.btn_guardarManual.Appearance.Options.UseFont = True
        Me.btn_guardarManual.Location = New System.Drawing.Point(374, 268)
        Me.btn_guardarManual.Name = "btn_guardarManual"
        Me.btn_guardarManual.Size = New System.Drawing.Size(112, 30)
        Me.btn_guardarManual.TabIndex = 168
        Me.btn_guardarManual.Text = "Guardar"
        '
        'teArchivoManual
        '
        Me.teArchivoManual.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.teArchivoManual.Location = New System.Drawing.Point(275, 194)
        Me.teArchivoManual.Name = "teArchivoManual"
        Me.teArchivoManual.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 11.0!)
        Me.teArchivoManual.Properties.Appearance.Options.UseFont = True
        Me.teArchivoManual.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton})
        Me.teArchivoManual.Size = New System.Drawing.Size(297, 24)
        Me.teArchivoManual.TabIndex = 167
        '
        'LabelControl3
        '
        Me.LabelControl3.Appearance.Font = New System.Drawing.Font("Tahoma", 21.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl3.Appearance.Options.UseFont = True
        Me.LabelControl3.Location = New System.Drawing.Point(147, 62)
        Me.LabelControl3.Name = "LabelControl3"
        Me.LabelControl3.Size = New System.Drawing.Size(530, 35)
        Me.LabelControl3.TabIndex = 166
        Me.LabelControl3.Text = "Administrador de manuales de picas"
        '
        'lbl_nombre
        '
        Me.lbl_nombre.Appearance.Font = New System.Drawing.Font("Tahoma", 11.25!)
        Me.lbl_nombre.Appearance.Options.UseFont = True
        Me.lbl_nombre.Location = New System.Drawing.Point(405, 137)
        Me.lbl_nombre.Name = "lbl_nombre"
        Me.lbl_nombre.Size = New System.Drawing.Size(0, 18)
        Me.lbl_nombre.TabIndex = 165
        '
        'LabelControl2
        '
        Me.LabelControl2.Appearance.Font = New System.Drawing.Font("Tahoma", 11.25!)
        Me.LabelControl2.Appearance.Options.UseFont = True
        Me.LabelControl2.Location = New System.Drawing.Point(220, 197)
        Me.LabelControl2.Name = "LabelControl2"
        Me.LabelControl2.Size = New System.Drawing.Size(52, 18)
        Me.LabelControl2.TabIndex = 164
        Me.LabelControl2.Text = "Archivo:"
        '
        'LabelControl1
        '
        Me.LabelControl1.Appearance.Font = New System.Drawing.Font("Tahoma", 11.25!)
        Me.LabelControl1.Appearance.Options.UseFont = True
        Me.LabelControl1.Location = New System.Drawing.Point(220, 148)
        Me.LabelControl1.Name = "LabelControl1"
        Me.LabelControl1.Size = New System.Drawing.Size(35, 18)
        Me.LabelControl1.TabIndex = 163
        Me.LabelControl1.Text = "Pica: "
        '
        'XtraTabPage2
        '
        Me.XtraTabPage2.Controls.Add(Me.btn_guardarEstandar)
        Me.XtraTabPage2.Controls.Add(Me.teArchivoEstandar)
        Me.XtraTabPage2.Controls.Add(Me.LabelControl6)
        Me.XtraTabPage2.Controls.Add(Me.LabelControl9)
        Me.XtraTabPage2.Name = "XtraTabPage2"
        Me.XtraTabPage2.Size = New System.Drawing.Size(822, 353)
        Me.XtraTabPage2.Text = "Estandar"
        '
        'btn_guardarEstandar
        '
        Me.btn_guardarEstandar.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.btn_guardarEstandar.Appearance.Font = New System.Drawing.Font("Tahoma", 10.25!)
        Me.btn_guardarEstandar.Appearance.Options.UseFont = True
        Me.btn_guardarEstandar.Location = New System.Drawing.Point(385, 241)
        Me.btn_guardarEstandar.Name = "btn_guardarEstandar"
        Me.btn_guardarEstandar.Size = New System.Drawing.Size(112, 30)
        Me.btn_guardarEstandar.TabIndex = 176
        Me.btn_guardarEstandar.Text = "Guardar"
        '
        'teArchivoEstandar
        '
        Me.teArchivoEstandar.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.teArchivoEstandar.Location = New System.Drawing.Point(293, 161)
        Me.teArchivoEstandar.Name = "teArchivoEstandar"
        Me.teArchivoEstandar.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 11.0!)
        Me.teArchivoEstandar.Properties.Appearance.Options.UseFont = True
        Me.teArchivoEstandar.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton})
        Me.teArchivoEstandar.Size = New System.Drawing.Size(297, 24)
        Me.teArchivoEstandar.TabIndex = 175
        '
        'LabelControl6
        '
        Me.LabelControl6.Appearance.Font = New System.Drawing.Font("Tahoma", 21.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl6.Appearance.Options.UseFont = True
        Me.LabelControl6.Location = New System.Drawing.Point(147, 62)
        Me.LabelControl6.Name = "LabelControl6"
        Me.LabelControl6.Size = New System.Drawing.Size(517, 35)
        Me.LabelControl6.TabIndex = 174
        Me.LabelControl6.Text = "Administrador de estandar de picas"
        '
        'LabelControl9
        '
        Me.LabelControl9.Appearance.Font = New System.Drawing.Font("Tahoma", 11.25!)
        Me.LabelControl9.Appearance.Options.UseFont = True
        Me.LabelControl9.Location = New System.Drawing.Point(165, 164)
        Me.LabelControl9.Name = "LabelControl9"
        Me.LabelControl9.Size = New System.Drawing.Size(122, 18)
        Me.LabelControl9.TabIndex = 172
        Me.LabelControl9.Text = "Seleccione archivo:"
        '
        'XtraTabPage3
        '
        Me.XtraTabPage3.Controls.Add(Me.btnGuardarAnormalidad)
        Me.XtraTabPage3.Controls.Add(Me.teArchivoAnormalidad)
        Me.XtraTabPage3.Controls.Add(Me.LabelControl11)
        Me.XtraTabPage3.Controls.Add(Me.LabelControl13)
        Me.XtraTabPage3.Name = "XtraTabPage3"
        Me.XtraTabPage3.Size = New System.Drawing.Size(822, 353)
        Me.XtraTabPage3.Text = "Anormalidades"
        '
        'btnGuardarAnormalidad
        '
        Me.btnGuardarAnormalidad.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.btnGuardarAnormalidad.Appearance.Font = New System.Drawing.Font("Tahoma", 10.25!)
        Me.btnGuardarAnormalidad.Appearance.Options.UseFont = True
        Me.btnGuardarAnormalidad.Location = New System.Drawing.Point(371, 252)
        Me.btnGuardarAnormalidad.Name = "btnGuardarAnormalidad"
        Me.btnGuardarAnormalidad.Size = New System.Drawing.Size(112, 30)
        Me.btnGuardarAnormalidad.TabIndex = 184
        Me.btnGuardarAnormalidad.Text = "Guardar"
        '
        'teArchivoAnormalidad
        '
        Me.teArchivoAnormalidad.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.teArchivoAnormalidad.Location = New System.Drawing.Point(279, 172)
        Me.teArchivoAnormalidad.Name = "teArchivoAnormalidad"
        Me.teArchivoAnormalidad.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 11.0!)
        Me.teArchivoAnormalidad.Properties.Appearance.Options.UseFont = True
        Me.teArchivoAnormalidad.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton})
        Me.teArchivoAnormalidad.Size = New System.Drawing.Size(297, 24)
        Me.teArchivoAnormalidad.TabIndex = 183
        '
        'LabelControl11
        '
        Me.LabelControl11.Appearance.Font = New System.Drawing.Font("Tahoma", 21.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl11.Appearance.Options.UseFont = True
        Me.LabelControl11.Location = New System.Drawing.Point(134, 62)
        Me.LabelControl11.Name = "LabelControl11"
        Me.LabelControl11.Size = New System.Drawing.Size(604, 35)
        Me.LabelControl11.TabIndex = 182
        Me.LabelControl11.Text = "Administrador de anormalidades de picas"
        '
        'LabelControl13
        '
        Me.LabelControl13.Appearance.Font = New System.Drawing.Font("Tahoma", 11.25!)
        Me.LabelControl13.Appearance.Options.UseFont = True
        Me.LabelControl13.Location = New System.Drawing.Point(152, 175)
        Me.LabelControl13.Name = "LabelControl13"
        Me.LabelControl13.Size = New System.Drawing.Size(122, 18)
        Me.LabelControl13.TabIndex = 180
        Me.LabelControl13.Text = "Seleccione archvio:"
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
        Me.btn_Cancelar.Location = New System.Drawing.Point(719, 11)
        Me.btn_Cancelar.Name = "btn_Cancelar"
        Me.btn_Cancelar.Size = New System.Drawing.Size(112, 30)
        Me.btn_Cancelar.TabIndex = 169
        Me.btn_Cancelar.Text = "Cancelar"
        '
        'Panel_pass
        '
        Me.Panel_pass.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.Panel_pass.BackColor = System.Drawing.Color.WhiteSmoke
        Me.Panel_pass.Controls.Add(Me.LabelControl4)
        Me.Panel_pass.Controls.Add(Me.SimpleButton1)
        Me.Panel_pass.Controls.Add(Me.LabelControl5)
        Me.Panel_pass.Controls.Add(Me.LabelControl7)
        Me.Panel_pass.Controls.Add(Me.TB_reloj)
        Me.Panel_pass.Location = New System.Drawing.Point(369, 56)
        Me.Panel_pass.Name = "Panel_pass"
        Me.Panel_pass.Size = New System.Drawing.Size(557, 313)
        Me.Panel_pass.TabIndex = 158
        '
        'LabelControl4
        '
        Me.LabelControl4.Appearance.Font = New System.Drawing.Font("Tahoma", 21.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl4.Appearance.Options.UseFont = True
        Me.LabelControl4.Location = New System.Drawing.Point(15, 19)
        Me.LabelControl4.Name = "LabelControl4"
        Me.LabelControl4.Size = New System.Drawing.Size(530, 35)
        Me.LabelControl4.TabIndex = 159
        Me.LabelControl4.Text = "Administrador de manuales de picas"
        '
        'SimpleButton1
        '
        Me.SimpleButton1.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.SimpleButton1.Appearance.Font = New System.Drawing.Font("Tahoma", 10.25!)
        Me.SimpleButton1.Appearance.Options.UseFont = True
        Me.SimpleButton1.Location = New System.Drawing.Point(223, 164)
        Me.SimpleButton1.Name = "SimpleButton1"
        Me.SimpleButton1.Size = New System.Drawing.Size(112, 30)
        Me.SimpleButton1.TabIndex = 157
        Me.SimpleButton1.Text = "Cancelar"
        '
        'LabelControl5
        '
        Me.LabelControl5.Appearance.Font = New System.Drawing.Font("Tahoma", 11.25!)
        Me.LabelControl5.Appearance.Options.UseFont = True
        Me.LabelControl5.Location = New System.Drawing.Point(335, 94)
        Me.LabelControl5.Name = "LabelControl5"
        Me.LabelControl5.Size = New System.Drawing.Size(0, 18)
        Me.LabelControl5.TabIndex = 152
        '
        'LabelControl7
        '
        Me.LabelControl7.Appearance.Font = New System.Drawing.Font("Tahoma", 11.25!)
        Me.LabelControl7.Appearance.Options.UseFont = True
        Me.LabelControl7.Location = New System.Drawing.Point(152, 105)
        Me.LabelControl7.Name = "LabelControl7"
        Me.LabelControl7.Size = New System.Drawing.Size(74, 18)
        Me.LabelControl7.TabIndex = 148
        Me.LabelControl7.Text = "Contraseña"
        '
        'TB_reloj
        '
        Me.TB_reloj.Font = New System.Drawing.Font("Tahoma", 14.0!)
        Me.TB_reloj.Location = New System.Drawing.Point(258, 93)
        Me.TB_reloj.MaxLength = 10
        Me.TB_reloj.Name = "TB_reloj"
        Me.TB_reloj.Size = New System.Drawing.Size(166, 30)
        Me.TB_reloj.TabIndex = 158
        Me.TB_reloj.UseSystemPasswordChar = True
        '
        'aaids_monitor_picas
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1207, 747)
        Me.Controls.Add(Me.pnl)
        Me.Controls.Add(Me.BarDockControl3)
        Me.Controls.Add(Me.BarDockControl4)
        Me.Controls.Add(Me.BarDockControl2)
        Me.Controls.Add(Me.BarDockControl1)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D
        Me.KeyPreview = True
        Me.Name = "aaids_monitor_picas"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "AAIDS"
        Me.WindowState = System.Windows.Forms.FormWindowState.Maximized
        CType(Me.BarManager2, System.ComponentModel.ISupportInitialize).EndInit()
        Me.pnl.ResumeLayout(False)
        Me.Panel1.ResumeLayout(False)
        CType(Me.XtraTabControl1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.XtraTabControl1.ResumeLayout(False)
        Me.XtraTabPage1.ResumeLayout(False)
        Me.XtraTabPage1.PerformLayout()
        CType(Me.tb_Pica.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.teArchivoManual.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        Me.XtraTabPage2.ResumeLayout(False)
        Me.XtraTabPage2.PerformLayout()
        CType(Me.teArchivoEstandar.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        Me.XtraTabPage3.ResumeLayout(False)
        Me.XtraTabPage3.PerformLayout()
        CType(Me.teArchivoAnormalidad.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel_pass.ResumeLayout(False)
        Me.Panel_pass.PerformLayout()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents Timer1 As System.Windows.Forms.Timer
    Friend WithEvents Timer_prod As System.Windows.Forms.Timer
    Friend WithEvents SerialPort1 As System.IO.Ports.SerialPort
    Friend WithEvents BarManager2 As DevExpress.XtraBars.BarManager
    Friend WithEvents Bar2 As DevExpress.XtraBars.Bar
    Friend WithEvents BarDockControl1 As DevExpress.XtraBars.BarDockControl
    Friend WithEvents BarDockControl2 As DevExpress.XtraBars.BarDockControl
    Friend WithEvents BarDockControl3 As DevExpress.XtraBars.BarDockControl
    Friend WithEvents BarDockControl4 As DevExpress.XtraBars.BarDockControl
    Friend WithEvents BarSubItem1 As DevExpress.XtraBars.BarSubItem
    Friend WithEvents pnl As System.Windows.Forms.Panel
    Friend WithEvents BarButtonItem8 As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Friend WithEvents Panel_pass As System.Windows.Forms.Panel
    Friend WithEvents SimpleButton1 As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents LabelControl5 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents LabelControl7 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents TB_reloj As System.Windows.Forms.TextBox
    Friend WithEvents LabelControl4 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents XtraTabControl1 As DevExpress.XtraTab.XtraTabControl
    Friend WithEvents XtraTabPage1 As DevExpress.XtraTab.XtraTabPage
    Friend WithEvents XtraTabPage2 As DevExpress.XtraTab.XtraTabPage
    Friend WithEvents tb_Pica As DevExpress.XtraEditors.LookUpEdit
    Friend WithEvents btn_Cancelar As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents btn_guardarManual As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents teArchivoManual As DevExpress.XtraEditors.ButtonEdit
    Friend WithEvents LabelControl3 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents lbl_nombre As DevExpress.XtraEditors.LabelControl
    Friend WithEvents LabelControl2 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents LabelControl1 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents XtraTabPage3 As DevExpress.XtraTab.XtraTabPage
    Friend WithEvents btn_guardarEstandar As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents teArchivoEstandar As DevExpress.XtraEditors.ButtonEdit
    Friend WithEvents LabelControl6 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents LabelControl9 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents btnGuardarAnormalidad As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents teArchivoAnormalidad As DevExpress.XtraEditors.ButtonEdit
    Friend WithEvents LabelControl11 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents LabelControl13 As DevExpress.XtraEditors.LabelControl
End Class
