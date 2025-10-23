<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class aaids_monitor_change_points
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
        Me.GroupControl2 = New DevExpress.XtraEditors.GroupControl
        Me.GroupControl3 = New DevExpress.XtraEditors.GroupControl
        Me.te_comments = New System.Windows.Forms.TextBox
        Me.LabelControl1 = New DevExpress.XtraEditors.LabelControl
        Me.LabelControl14 = New DevExpress.XtraEditors.LabelControl
        Me.LabelControl12 = New DevExpress.XtraEditors.LabelControl
        Me.hora2 = New System.Windows.Forms.DateTimePicker
        Me.hora1 = New System.Windows.Forms.DateTimePicker
        Me.lbl_qa_nombre = New DevExpress.XtraEditors.LabelControl
        Me.LabelControl6 = New DevExpress.XtraEditors.LabelControl
        Me.lbl_qa = New DevExpress.XtraEditors.LabelControl
        Me.te_ClaveQA = New System.Windows.Forms.TextBox
        Me.pb_foto = New System.Windows.Forms.PictureBox
        Me.btn_Aceptar = New DevExpress.XtraEditors.SimpleButton
        Me.TB_reloj = New System.Windows.Forms.TextBox
        Me.lbl_nEstacion = New DevExpress.XtraEditors.LabelControl
        Me.lbl_nNombre = New DevExpress.XtraEditors.LabelControl
        Me.LabelControl9 = New DevExpress.XtraEditors.LabelControl
        Me.SimpleButton1 = New DevExpress.XtraEditors.SimpleButton
        Me.Panel1 = New System.Windows.Forms.Panel
        Me.LabelControl2 = New DevExpress.XtraEditors.LabelControl
        Me.lbl_idCertif = New DevExpress.XtraEditors.LabelControl
        Me.LabelControl13 = New DevExpress.XtraEditors.LabelControl
        Me.Lbl_nombre = New DevExpress.XtraEditors.LabelControl
        Me.LabelControl3 = New DevExpress.XtraEditors.LabelControl
        Me.lbl_Noreloj = New DevExpress.XtraEditors.LabelControl
        Me.lbl_Estacion = New DevExpress.XtraEditors.LabelControl
        Me.Timergafete = New System.Windows.Forms.Timer(Me.components)
        CType(Me.GroupControl2, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupControl2.SuspendLayout()
        CType(Me.GroupControl3, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupControl3.SuspendLayout()
        CType(Me.pb_foto, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel1.SuspendLayout()
        Me.SuspendLayout()
        '
        'GroupControl2
        '
        Me.GroupControl2.Appearance.Font = New System.Drawing.Font("Tahoma", 11.25!)
        Me.GroupControl2.Appearance.Options.UseFont = True
        Me.GroupControl2.AppearanceCaption.Font = New System.Drawing.Font("Tahoma", 12.25!)
        Me.GroupControl2.AppearanceCaption.Options.UseFont = True
        Me.GroupControl2.Controls.Add(Me.GroupControl3)
        Me.GroupControl2.Controls.Add(Me.Panel1)
        Me.GroupControl2.Dock = System.Windows.Forms.DockStyle.Fill
        Me.GroupControl2.Location = New System.Drawing.Point(0, 0)
        Me.GroupControl2.Name = "GroupControl2"
        Me.GroupControl2.Size = New System.Drawing.Size(787, 375)
        Me.GroupControl2.TabIndex = 40
        Me.GroupControl2.Text = "Registro de puntos de cambio temporales"
        '
        'GroupControl3
        '
        Me.GroupControl3.AppearanceCaption.Font = New System.Drawing.Font("Tahoma", 11.25!)
        Me.GroupControl3.AppearanceCaption.Options.UseFont = True
        Me.GroupControl3.Controls.Add(Me.te_comments)
        Me.GroupControl3.Controls.Add(Me.LabelControl1)
        Me.GroupControl3.Controls.Add(Me.LabelControl14)
        Me.GroupControl3.Controls.Add(Me.LabelControl12)
        Me.GroupControl3.Controls.Add(Me.hora2)
        Me.GroupControl3.Controls.Add(Me.hora1)
        Me.GroupControl3.Controls.Add(Me.lbl_qa_nombre)
        Me.GroupControl3.Controls.Add(Me.LabelControl6)
        Me.GroupControl3.Controls.Add(Me.lbl_qa)
        Me.GroupControl3.Controls.Add(Me.te_ClaveQA)
        Me.GroupControl3.Controls.Add(Me.pb_foto)
        Me.GroupControl3.Controls.Add(Me.btn_Aceptar)
        Me.GroupControl3.Controls.Add(Me.TB_reloj)
        Me.GroupControl3.Controls.Add(Me.lbl_nEstacion)
        Me.GroupControl3.Controls.Add(Me.lbl_nNombre)
        Me.GroupControl3.Controls.Add(Me.LabelControl9)
        Me.GroupControl3.Controls.Add(Me.SimpleButton1)
        Me.GroupControl3.Location = New System.Drawing.Point(15, 103)
        Me.GroupControl3.Name = "GroupControl3"
        Me.GroupControl3.Size = New System.Drawing.Size(760, 260)
        Me.GroupControl3.TabIndex = 41
        Me.GroupControl3.Text = "Informacion del operador de cambio"
        '
        'te_comments
        '
        Me.te_comments.Font = New System.Drawing.Font("Tahoma", 14.0!)
        Me.te_comments.Location = New System.Drawing.Point(147, 213)
        Me.te_comments.MaxLength = 100
        Me.te_comments.Name = "te_comments"
        Me.te_comments.Size = New System.Drawing.Size(440, 30)
        Me.te_comments.TabIndex = 61
        '
        'LabelControl1
        '
        Me.LabelControl1.Appearance.Font = New System.Drawing.Font("Tahoma", 12.0!)
        Me.LabelControl1.Appearance.Options.UseFont = True
        Me.LabelControl1.Location = New System.Drawing.Point(23, 219)
        Me.LabelControl1.Name = "LabelControl1"
        Me.LabelControl1.Size = New System.Drawing.Size(95, 19)
        Me.LabelControl1.TabIndex = 60
        Me.LabelControl1.Text = "Comentarios:"
        '
        'LabelControl14
        '
        Me.LabelControl14.Appearance.Font = New System.Drawing.Font("Tahoma", 12.0!)
        Me.LabelControl14.Appearance.Options.UseFont = True
        Me.LabelControl14.Location = New System.Drawing.Point(23, 174)
        Me.LabelControl14.Name = "LabelControl14"
        Me.LabelControl14.Size = New System.Drawing.Size(45, 19)
        Me.LabelControl14.TabIndex = 59
        Me.LabelControl14.Text = "Hasta:"
        '
        'LabelControl12
        '
        Me.LabelControl12.Appearance.Font = New System.Drawing.Font("Tahoma", 12.0!)
        Me.LabelControl12.Appearance.Options.UseFont = True
        Me.LabelControl12.Location = New System.Drawing.Point(23, 134)
        Me.LabelControl12.Name = "LabelControl12"
        Me.LabelControl12.Size = New System.Drawing.Size(49, 19)
        Me.LabelControl12.TabIndex = 58
        Me.LabelControl12.Text = "Desde:"
        '
        'hora2
        '
        Me.hora2.CustomFormat = "HH:mm tt"
        Me.hora2.Font = New System.Drawing.Font("Tahoma", 12.0!)
        Me.hora2.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.hora2.Location = New System.Drawing.Point(147, 168)
        Me.hora2.Name = "hora2"
        Me.hora2.Size = New System.Drawing.Size(128, 27)
        Me.hora2.TabIndex = 57
        '
        'hora1
        '
        Me.hora1.CustomFormat = "HH:mm tt"
        Me.hora1.Font = New System.Drawing.Font("Tahoma", 12.0!)
        Me.hora1.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.hora1.Location = New System.Drawing.Point(147, 128)
        Me.hora1.Name = "hora1"
        Me.hora1.Size = New System.Drawing.Size(128, 27)
        Me.hora1.TabIndex = 56
        '
        'lbl_qa_nombre
        '
        Me.lbl_qa_nombre.Appearance.Font = New System.Drawing.Font("Tahoma", 12.0!)
        Me.lbl_qa_nombre.Appearance.Options.UseFont = True
        Me.lbl_qa_nombre.Location = New System.Drawing.Point(319, 89)
        Me.lbl_qa_nombre.Name = "lbl_qa_nombre"
        Me.lbl_qa_nombre.Size = New System.Drawing.Size(5, 19)
        Me.lbl_qa_nombre.TabIndex = 49
        Me.lbl_qa_nombre.Text = " "
        Me.lbl_qa_nombre.Visible = False
        '
        'LabelControl6
        '
        Me.LabelControl6.Appearance.Font = New System.Drawing.Font("Tahoma", 12.0!)
        Me.LabelControl6.Appearance.Options.UseFont = True
        Me.LabelControl6.Location = New System.Drawing.Point(147, 119)
        Me.LabelControl6.Name = "LabelControl6"
        Me.LabelControl6.Size = New System.Drawing.Size(5, 19)
        Me.LabelControl6.TabIndex = 48
        Me.LabelControl6.Text = " "
        '
        'lbl_qa
        '
        Me.lbl_qa.Appearance.Font = New System.Drawing.Font("Tahoma", 12.0!)
        Me.lbl_qa.Appearance.Options.UseFont = True
        Me.lbl_qa.Location = New System.Drawing.Point(23, 89)
        Me.lbl_qa.Name = "lbl_qa"
        Me.lbl_qa.Size = New System.Drawing.Size(72, 19)
        Me.lbl_qa.TabIndex = 47
        Me.lbl_qa.Text = "Clave QA:"
        Me.lbl_qa.Visible = False
        '
        'te_ClaveQA
        '
        Me.te_ClaveQA.Font = New System.Drawing.Font("Tahoma", 14.0!)
        Me.te_ClaveQA.Location = New System.Drawing.Point(147, 83)
        Me.te_ClaveQA.MaxLength = 10
        Me.te_ClaveQA.Name = "te_ClaveQA"
        Me.te_ClaveQA.PasswordChar = Global.Microsoft.VisualBasic.ChrW(42)
        Me.te_ClaveQA.Size = New System.Drawing.Size(166, 30)
        Me.te_ClaveQA.TabIndex = 46
        Me.te_ClaveQA.Visible = False
        '
        'pb_foto
        '
        Me.pb_foto.Location = New System.Drawing.Point(611, 25)
        Me.pb_foto.Name = "pb_foto"
        Me.pb_foto.Size = New System.Drawing.Size(143, 148)
        Me.pb_foto.TabIndex = 44
        Me.pb_foto.TabStop = False
        '
        'btn_Aceptar
        '
        Me.btn_Aceptar.Appearance.Font = New System.Drawing.Font("Tahoma", 12.25!)
        Me.btn_Aceptar.Appearance.Options.UseFont = True
        Me.btn_Aceptar.Enabled = False
        Me.btn_Aceptar.Location = New System.Drawing.Point(611, 183)
        Me.btn_Aceptar.Name = "btn_Aceptar"
        Me.btn_Aceptar.Size = New System.Drawing.Size(143, 33)
        Me.btn_Aceptar.TabIndex = 43
        Me.btn_Aceptar.Text = "Registrar"
        '
        'TB_reloj
        '
        Me.TB_reloj.Font = New System.Drawing.Font("Tahoma", 14.0!)
        Me.TB_reloj.Location = New System.Drawing.Point(147, 41)
        Me.TB_reloj.MaxLength = 10
        Me.TB_reloj.Name = "TB_reloj"
        Me.TB_reloj.Size = New System.Drawing.Size(166, 30)
        Me.TB_reloj.TabIndex = 41
        '
        'lbl_nEstacion
        '
        Me.lbl_nEstacion.Appearance.Font = New System.Drawing.Font("Tahoma", 12.0!)
        Me.lbl_nEstacion.Appearance.Options.UseFont = True
        Me.lbl_nEstacion.Location = New System.Drawing.Point(316, 47)
        Me.lbl_nEstacion.Name = "lbl_nEstacion"
        Me.lbl_nEstacion.Size = New System.Drawing.Size(5, 19)
        Me.lbl_nEstacion.TabIndex = 38
        Me.lbl_nEstacion.Text = " "
        Me.lbl_nEstacion.Visible = False
        '
        'lbl_nNombre
        '
        Me.lbl_nNombre.Appearance.Font = New System.Drawing.Font("Tahoma", 12.0!)
        Me.lbl_nNombre.Appearance.Options.UseFont = True
        Me.lbl_nNombre.Location = New System.Drawing.Point(319, 47)
        Me.lbl_nNombre.Name = "lbl_nNombre"
        Me.lbl_nNombre.Size = New System.Drawing.Size(5, 19)
        Me.lbl_nNombre.TabIndex = 37
        Me.lbl_nNombre.Text = " "
        '
        'LabelControl9
        '
        Me.LabelControl9.Appearance.Font = New System.Drawing.Font("Tahoma", 12.0!)
        Me.LabelControl9.Appearance.Options.UseFont = True
        Me.LabelControl9.Location = New System.Drawing.Point(23, 47)
        Me.LabelControl9.Name = "LabelControl9"
        Me.LabelControl9.Size = New System.Drawing.Size(90, 19)
        Me.LabelControl9.TabIndex = 36
        Me.LabelControl9.Text = "No. de reloj:"
        '
        'SimpleButton1
        '
        Me.SimpleButton1.Appearance.Font = New System.Drawing.Font("Tahoma", 12.25!)
        Me.SimpleButton1.Appearance.Options.UseFont = True
        Me.SimpleButton1.Location = New System.Drawing.Point(611, 222)
        Me.SimpleButton1.Name = "SimpleButton1"
        Me.SimpleButton1.Size = New System.Drawing.Size(143, 33)
        Me.SimpleButton1.TabIndex = 45
        Me.SimpleButton1.Text = "Cancelar"
        '
        'Panel1
        '
        Me.Panel1.BackColor = System.Drawing.Color.DarkSeaGreen
        Me.Panel1.Controls.Add(Me.LabelControl2)
        Me.Panel1.Controls.Add(Me.lbl_idCertif)
        Me.Panel1.Controls.Add(Me.LabelControl13)
        Me.Panel1.Controls.Add(Me.Lbl_nombre)
        Me.Panel1.Controls.Add(Me.LabelControl3)
        Me.Panel1.Controls.Add(Me.lbl_Noreloj)
        Me.Panel1.Controls.Add(Me.lbl_Estacion)
        Me.Panel1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Panel1.Location = New System.Drawing.Point(2, 26)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(783, 347)
        Me.Panel1.TabIndex = 42
        '
        'LabelControl2
        '
        Me.LabelControl2.Appearance.Font = New System.Drawing.Font("Tahoma", 12.0!)
        Me.LabelControl2.Appearance.ForeColor = System.Drawing.Color.Black
        Me.LabelControl2.Appearance.Options.UseFont = True
        Me.LabelControl2.Appearance.Options.UseForeColor = True
        Me.LabelControl2.Location = New System.Drawing.Point(437, 13)
        Me.LabelControl2.Name = "LabelControl2"
        Me.LabelControl2.Size = New System.Drawing.Size(64, 19)
        Me.LabelControl2.TabIndex = 40
        Me.LabelControl2.Text = "Estacion:"
        '
        'lbl_idCertif
        '
        Me.lbl_idCertif.Appearance.Font = New System.Drawing.Font("Tahoma", 12.0!)
        Me.lbl_idCertif.Appearance.ForeColor = System.Drawing.Color.Black
        Me.lbl_idCertif.Appearance.Options.UseFont = True
        Me.lbl_idCertif.Appearance.Options.UseForeColor = True
        Me.lbl_idCertif.Location = New System.Drawing.Point(437, 46)
        Me.lbl_idCertif.Name = "lbl_idCertif"
        Me.lbl_idCertif.Size = New System.Drawing.Size(9, 19)
        Me.lbl_idCertif.TabIndex = 41
        Me.lbl_idCertif.Text = "0"
        Me.lbl_idCertif.Visible = False
        '
        'LabelControl13
        '
        Me.LabelControl13.Appearance.Font = New System.Drawing.Font("Tahoma", 12.0!)
        Me.LabelControl13.Appearance.ForeColor = System.Drawing.Color.Black
        Me.LabelControl13.Appearance.Options.UseFont = True
        Me.LabelControl13.Appearance.Options.UseForeColor = True
        Me.LabelControl13.Location = New System.Drawing.Point(36, 13)
        Me.LabelControl13.Name = "LabelControl13"
        Me.LabelControl13.Size = New System.Drawing.Size(90, 19)
        Me.LabelControl13.TabIndex = 36
        Me.LabelControl13.Text = "No. de reloj:"
        '
        'Lbl_nombre
        '
        Me.Lbl_nombre.Appearance.Font = New System.Drawing.Font("Tahoma", 12.0!)
        Me.Lbl_nombre.Appearance.ForeColor = System.Drawing.Color.Black
        Me.Lbl_nombre.Appearance.Options.UseFont = True
        Me.Lbl_nombre.Appearance.Options.UseForeColor = True
        Me.Lbl_nombre.Location = New System.Drawing.Point(162, 46)
        Me.Lbl_nombre.Name = "Lbl_nombre"
        Me.Lbl_nombre.Size = New System.Drawing.Size(5, 19)
        Me.Lbl_nombre.TabIndex = 37
        Me.Lbl_nombre.Text = " "
        '
        'LabelControl3
        '
        Me.LabelControl3.Appearance.Font = New System.Drawing.Font("Tahoma", 12.0!)
        Me.LabelControl3.Appearance.ForeColor = System.Drawing.Color.Black
        Me.LabelControl3.Appearance.Options.UseFont = True
        Me.LabelControl3.Appearance.Options.UseForeColor = True
        Me.LabelControl3.Location = New System.Drawing.Point(36, 46)
        Me.LabelControl3.Name = "LabelControl3"
        Me.LabelControl3.Size = New System.Drawing.Size(63, 19)
        Me.LabelControl3.TabIndex = 39
        Me.LabelControl3.Text = "Nombre:"
        '
        'lbl_Noreloj
        '
        Me.lbl_Noreloj.Appearance.Font = New System.Drawing.Font("Tahoma", 12.0!)
        Me.lbl_Noreloj.Appearance.ForeColor = System.Drawing.Color.Black
        Me.lbl_Noreloj.Appearance.Options.UseFont = True
        Me.lbl_Noreloj.Appearance.Options.UseForeColor = True
        Me.lbl_Noreloj.Location = New System.Drawing.Point(162, 13)
        Me.lbl_Noreloj.Name = "lbl_Noreloj"
        Me.lbl_Noreloj.Size = New System.Drawing.Size(36, 19)
        Me.lbl_Noreloj.TabIndex = 37
        Me.lbl_Noreloj.Text = "0000"
        '
        'lbl_Estacion
        '
        Me.lbl_Estacion.Appearance.Font = New System.Drawing.Font("Tahoma", 25.0!)
        Me.lbl_Estacion.Appearance.ForeColor = System.Drawing.Color.Black
        Me.lbl_Estacion.Appearance.Options.UseFont = True
        Me.lbl_Estacion.Appearance.Options.UseForeColor = True
        Me.lbl_Estacion.Location = New System.Drawing.Point(535, 1)
        Me.lbl_Estacion.Name = "lbl_Estacion"
        Me.lbl_Estacion.Size = New System.Drawing.Size(10, 40)
        Me.lbl_Estacion.TabIndex = 38
        Me.lbl_Estacion.Text = " "
        '
        'Timergafete
        '
        Me.Timergafete.Interval = 650
        '
        'aaids_monitor_change_points
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(787, 375)
        Me.Controls.Add(Me.GroupControl2)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "aaids_monitor_change_points"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "AAIDS"
        CType(Me.GroupControl2, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupControl2.ResumeLayout(False)
        CType(Me.GroupControl3, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupControl3.ResumeLayout(False)
        Me.GroupControl3.PerformLayout()
        CType(Me.pb_foto, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel1.ResumeLayout(False)
        Me.Panel1.PerformLayout()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents GroupControl2 As DevExpress.XtraEditors.GroupControl
    Friend WithEvents GroupControl3 As DevExpress.XtraEditors.GroupControl
    Friend WithEvents LabelControl14 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents LabelControl12 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents hora2 As System.Windows.Forms.DateTimePicker
    Friend WithEvents hora1 As System.Windows.Forms.DateTimePicker
    Friend WithEvents lbl_qa_nombre As DevExpress.XtraEditors.LabelControl
    Friend WithEvents LabelControl6 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents lbl_qa As DevExpress.XtraEditors.LabelControl
    Friend WithEvents te_ClaveQA As System.Windows.Forms.TextBox
    Friend WithEvents pb_foto As System.Windows.Forms.PictureBox
    Friend WithEvents btn_Aceptar As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents TB_reloj As System.Windows.Forms.TextBox
    Friend WithEvents lbl_nEstacion As DevExpress.XtraEditors.LabelControl
    Friend WithEvents lbl_nNombre As DevExpress.XtraEditors.LabelControl
    Friend WithEvents LabelControl9 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents SimpleButton1 As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents lbl_idCertif As DevExpress.XtraEditors.LabelControl
    Friend WithEvents LabelControl2 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents LabelControl3 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents lbl_Estacion As DevExpress.XtraEditors.LabelControl
    Friend WithEvents lbl_Noreloj As DevExpress.XtraEditors.LabelControl
    Friend WithEvents Lbl_nombre As DevExpress.XtraEditors.LabelControl
    Friend WithEvents LabelControl13 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents Timergafete As System.Windows.Forms.Timer
    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Friend WithEvents te_comments As System.Windows.Forms.TextBox
    Friend WithEvents LabelControl1 As DevExpress.XtraEditors.LabelControl
End Class
