<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class aaids_qa_estaciones_criticas
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(aaids_qa_estaciones_criticas))
        Me.luEstacion = New DevExpress.XtraEditors.LookUpEdit
        Me.LabelControl26 = New DevExpress.XtraEditors.LabelControl
        Me.LabelControl1 = New DevExpress.XtraEditors.LabelControl
        Me.pb_pph = New System.Windows.Forms.PictureBox
        Me.pb_yk = New System.Windows.Forms.PictureBox
        Me.pb_cc = New System.Windows.Forms.PictureBox
        Me.pb_pc = New System.Windows.Forms.PictureBox
        Me.pbx = New System.Windows.Forms.PictureBox
        Me.LabelControl2 = New DevExpress.XtraEditors.LabelControl
        Me.teArchivo = New DevExpress.XtraEditors.ButtonEdit
        Me.btnAdd = New DevExpress.XtraEditors.SimpleButton
        Me.BtnQuit = New DevExpress.XtraEditors.SimpleButton
        Me.pb_064 = New System.Windows.Forms.PictureBox
        Me.luTipo = New DevExpress.XtraEditors.LookUpEdit
        CType(Me.luEstacion.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.pb_pph, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.pb_yk, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.pb_cc, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.pb_pc, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.pbx, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.teArchivo.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.pb_064, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.luTipo.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'luEstacion
        '
        Me.luEstacion.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.luEstacion.Location = New System.Drawing.Point(67, 9)
        Me.luEstacion.Name = "luEstacion"
        Me.luEstacion.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 11.0!)
        Me.luEstacion.Properties.Appearance.Options.UseFont = True
        Me.luEstacion.Properties.BestFitMode = DevExpress.XtraEditors.Controls.BestFitMode.BestFitResizePopup
        Me.luEstacion.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.luEstacion.Properties.NullText = ""
        Me.luEstacion.Size = New System.Drawing.Size(189, 24)
        Me.luEstacion.TabIndex = 25
        '
        'LabelControl26
        '
        Me.LabelControl26.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.LabelControl26.Appearance.Font = New System.Drawing.Font("Tahoma", 11.0!)
        Me.LabelControl26.Appearance.Options.UseFont = True
        Me.LabelControl26.Location = New System.Drawing.Point(3, 12)
        Me.LabelControl26.Name = "LabelControl26"
        Me.LabelControl26.Size = New System.Drawing.Size(58, 18)
        Me.LabelControl26.TabIndex = 24
        Me.LabelControl26.Text = "Estacion:"
        '
        'LabelControl1
        '
        Me.LabelControl1.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.LabelControl1.Appearance.Font = New System.Drawing.Font("Tahoma", 11.0!)
        Me.LabelControl1.Appearance.Options.UseFont = True
        Me.LabelControl1.Location = New System.Drawing.Point(520, 12)
        Me.LabelControl1.Name = "LabelControl1"
        Me.LabelControl1.Size = New System.Drawing.Size(33, 18)
        Me.LabelControl1.TabIndex = 27
        Me.LabelControl1.Text = "Tipo:"
        '
        'pb_pph
        '
        Me.pb_pph.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.pb_pph.BackgroundImage = CType(resources.GetObject("pb_pph.BackgroundImage"), System.Drawing.Image)
        Me.pb_pph.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom
        Me.pb_pph.Location = New System.Drawing.Point(408, 6)
        Me.pb_pph.Name = "pb_pph"
        Me.pb_pph.Size = New System.Drawing.Size(49, 35)
        Me.pb_pph.TabIndex = 32
        Me.pb_pph.TabStop = False
        Me.pb_pph.Visible = False
        '
        'pb_yk
        '
        Me.pb_yk.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.pb_yk.BackgroundImage = CType(resources.GetObject("pb_yk.BackgroundImage"), System.Drawing.Image)
        Me.pb_yk.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom
        Me.pb_yk.Location = New System.Drawing.Point(357, 6)
        Me.pb_yk.Name = "pb_yk"
        Me.pb_yk.Size = New System.Drawing.Size(49, 35)
        Me.pb_yk.TabIndex = 31
        Me.pb_yk.TabStop = False
        Me.pb_yk.Visible = False
        '
        'pb_cc
        '
        Me.pb_cc.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.pb_cc.BackgroundImage = CType(resources.GetObject("pb_cc.BackgroundImage"), System.Drawing.Image)
        Me.pb_cc.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom
        Me.pb_cc.Location = New System.Drawing.Point(307, 6)
        Me.pb_cc.Name = "pb_cc"
        Me.pb_cc.Size = New System.Drawing.Size(49, 35)
        Me.pb_cc.TabIndex = 30
        Me.pb_cc.TabStop = False
        Me.pb_cc.Visible = False
        '
        'pb_pc
        '
        Me.pb_pc.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.pb_pc.BackgroundImage = CType(resources.GetObject("pb_pc.BackgroundImage"), System.Drawing.Image)
        Me.pb_pc.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom
        Me.pb_pc.Location = New System.Drawing.Point(257, 6)
        Me.pb_pc.Name = "pb_pc"
        Me.pb_pc.Size = New System.Drawing.Size(49, 35)
        Me.pb_pc.TabIndex = 29
        Me.pb_pc.TabStop = False
        Me.pb_pc.Visible = False
        '
        'pbx
        '
        Me.pbx.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
                    Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.pbx.BackColor = System.Drawing.Color.White
        Me.pbx.Location = New System.Drawing.Point(1, 47)
        Me.pbx.Name = "pbx"
        Me.pbx.Size = New System.Drawing.Size(1371, 728)
        Me.pbx.TabIndex = 26
        Me.pbx.TabStop = False
        '
        'LabelControl2
        '
        Me.LabelControl2.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.LabelControl2.Appearance.Font = New System.Drawing.Font("Tahoma", 11.0!)
        Me.LabelControl2.Appearance.Options.UseFont = True
        Me.LabelControl2.Location = New System.Drawing.Point(834, 12)
        Me.LabelControl2.Name = "LabelControl2"
        Me.LabelControl2.Size = New System.Drawing.Size(41, 18)
        Me.LabelControl2.TabIndex = 33
        Me.LabelControl2.Text = "Visual:"
        '
        'teArchivo
        '
        Me.teArchivo.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.teArchivo.Location = New System.Drawing.Point(881, 9)
        Me.teArchivo.Name = "teArchivo"
        Me.teArchivo.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 11.0!)
        Me.teArchivo.Properties.Appearance.Options.UseFont = True
        Me.teArchivo.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton})
        Me.teArchivo.Size = New System.Drawing.Size(229, 24)
        Me.teArchivo.TabIndex = 59
        '
        'btnAdd
        '
        Me.btnAdd.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.btnAdd.Appearance.Font = New System.Drawing.Font("Tahoma", 10.25!)
        Me.btnAdd.Appearance.Options.UseFont = True
        Me.btnAdd.Location = New System.Drawing.Point(1131, 6)
        Me.btnAdd.Name = "btnAdd"
        Me.btnAdd.Size = New System.Drawing.Size(112, 30)
        Me.btnAdd.TabIndex = 61
        Me.btnAdd.Text = "Agregar"
        '
        'BtnQuit
        '
        Me.BtnQuit.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.BtnQuit.Appearance.Font = New System.Drawing.Font("Tahoma", 10.25!)
        Me.BtnQuit.Appearance.Options.UseFont = True
        Me.BtnQuit.Location = New System.Drawing.Point(1249, 6)
        Me.BtnQuit.Name = "BtnQuit"
        Me.BtnQuit.Size = New System.Drawing.Size(112, 30)
        Me.BtnQuit.TabIndex = 62
        Me.BtnQuit.Text = "Quitar"
        '
        'pb_064
        '
        Me.pb_064.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.pb_064.BackgroundImage = CType(resources.GetObject("pb_064.BackgroundImage"), System.Drawing.Image)
        Me.pb_064.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom
        Me.pb_064.Location = New System.Drawing.Point(459, 6)
        Me.pb_064.Name = "pb_064"
        Me.pb_064.Size = New System.Drawing.Size(49, 35)
        Me.pb_064.TabIndex = 63
        Me.pb_064.TabStop = False
        Me.pb_064.Visible = False
        '
        'luTipo
        '
        Me.luTipo.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.luTipo.Location = New System.Drawing.Point(559, 9)
        Me.luTipo.Name = "luTipo"
        Me.luTipo.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 11.0!)
        Me.luTipo.Properties.Appearance.Options.UseFont = True
        Me.luTipo.Properties.BestFitMode = DevExpress.XtraEditors.Controls.BestFitMode.BestFitResizePopup
        Me.luTipo.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.luTipo.Properties.NullText = ""
        Me.luTipo.Size = New System.Drawing.Size(269, 24)
        Me.luTipo.TabIndex = 64
        '
        'aaids_qa_estaciones_criticas
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1373, 776)
        Me.Controls.Add(Me.luTipo)
        Me.Controls.Add(Me.pb_064)
        Me.Controls.Add(Me.BtnQuit)
        Me.Controls.Add(Me.btnAdd)
        Me.Controls.Add(Me.teArchivo)
        Me.Controls.Add(Me.LabelControl2)
        Me.Controls.Add(Me.pb_pph)
        Me.Controls.Add(Me.pb_yk)
        Me.Controls.Add(Me.pb_cc)
        Me.Controls.Add(Me.pb_pc)
        Me.Controls.Add(Me.LabelControl1)
        Me.Controls.Add(Me.pbx)
        Me.Controls.Add(Me.luEstacion)
        Me.Controls.Add(Me.LabelControl26)
        Me.Name = "aaids_qa_estaciones_criticas"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Administrar estaciones criticas"
        Me.WindowState = System.Windows.Forms.FormWindowState.Maximized
        CType(Me.luEstacion.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.pb_pph, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.pb_yk, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.pb_cc, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.pb_pc, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.pbx, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.teArchivo.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.pb_064, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.luTipo.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents luEstacion As DevExpress.XtraEditors.LookUpEdit
    Friend WithEvents LabelControl26 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents pbx As System.Windows.Forms.PictureBox
    Friend WithEvents LabelControl1 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents pb_pph As System.Windows.Forms.PictureBox
    Friend WithEvents pb_yk As System.Windows.Forms.PictureBox
    Friend WithEvents pb_cc As System.Windows.Forms.PictureBox
    Friend WithEvents pb_pc As System.Windows.Forms.PictureBox
    Friend WithEvents LabelControl2 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents teArchivo As DevExpress.XtraEditors.ButtonEdit
    Friend WithEvents btnAdd As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents BtnQuit As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents pb_064 As System.Windows.Forms.PictureBox
    Friend WithEvents luTipo As DevExpress.XtraEditors.LookUpEdit
End Class
