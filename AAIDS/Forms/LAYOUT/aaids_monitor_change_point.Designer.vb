<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class aaids_monitor_change_point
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
        Me.LabelControl11 = New DevExpress.XtraEditors.LabelControl
        Me.lbl_nombreetto = New DevExpress.XtraEditors.LabelControl
        Me.te_NoRelojEtto = New System.Windows.Forms.TextBox
        Me.lbl_NombreRev = New DevExpress.XtraEditors.LabelControl
        Me.te_revisado = New DevExpress.XtraEditors.TextEdit
        Me.btn_guardarMMM = New DevExpress.XtraEditors.SimpleButton
        Me.de_fechaApli = New DevExpress.XtraEditors.DateEdit
        Me.LabelControl10 = New DevExpress.XtraEditors.LabelControl
        Me.LabelControl8 = New DevExpress.XtraEditors.LabelControl
        Me.te_acciones = New System.Windows.Forms.TextBox
        Me.LabelControl7 = New DevExpress.XtraEditors.LabelControl
        Me.te_Contenido = New System.Windows.Forms.TextBox
        Me.LabelControl1 = New DevExpress.XtraEditors.LabelControl
        Me.chk_en = New DevExpress.XtraEditors.CheckEdit
        Me.chk_ma = New DevExpress.XtraEditors.CheckEdit
        Me.chk_me = New DevExpress.XtraEditors.CheckEdit
        Me.chk_eq = New DevExpress.XtraEditors.CheckEdit
        Me.GroupControl3 = New DevExpress.XtraEditors.GroupControl
        Me.lbl_qa_nombre = New DevExpress.XtraEditors.LabelControl
        Me.LabelControl6 = New DevExpress.XtraEditors.LabelControl
        Me.lbl_qa = New DevExpress.XtraEditors.LabelControl
        Me.te_ClaveQA = New System.Windows.Forms.TextBox
        Me.pb_foto = New System.Windows.Forms.PictureBox
        Me.btn_Aceptar = New DevExpress.XtraEditors.SimpleButton
        Me.TB_reloj = New System.Windows.Forms.TextBox
        Me.LabelControl4 = New DevExpress.XtraEditors.LabelControl
        Me.LabelControl5 = New DevExpress.XtraEditors.LabelControl
        Me.lbl_nEstacion = New DevExpress.XtraEditors.LabelControl
        Me.lbl_nNombre = New DevExpress.XtraEditors.LabelControl
        Me.LabelControl9 = New DevExpress.XtraEditors.LabelControl
        Me.SimpleButton1 = New DevExpress.XtraEditors.SimpleButton
        Me.GroupControl2 = New DevExpress.XtraEditors.GroupControl
        Me.SimpleButton2 = New DevExpress.XtraEditors.SimpleButton
        Me.lbl_idCertif = New DevExpress.XtraEditors.LabelControl
        Me.LabelControl2 = New DevExpress.XtraEditors.LabelControl
        Me.LabelControl3 = New DevExpress.XtraEditors.LabelControl
        Me.lbl_Estacion = New DevExpress.XtraEditors.LabelControl
        Me.lbl_Noreloj = New DevExpress.XtraEditors.LabelControl
        Me.Lbl_nombre = New DevExpress.XtraEditors.LabelControl
        Me.LabelControl13 = New DevExpress.XtraEditors.LabelControl
        Me.Timergafete = New System.Windows.Forms.Timer(Me.components)
        CType(Me.GroupControl1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupControl1.SuspendLayout()
        CType(Me.te_revisado.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.de_fechaApli.Properties.VistaTimeProperties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.de_fechaApli.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.chk_en.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.chk_ma.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.chk_me.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.chk_eq.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.GroupControl3, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupControl3.SuspendLayout()
        CType(Me.pb_foto, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.GroupControl2, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupControl2.SuspendLayout()
        Me.SuspendLayout()
        '
        'GroupControl1
        '
        Me.GroupControl1.AppearanceCaption.Font = New System.Drawing.Font("Tahoma", 12.25!)
        Me.GroupControl1.AppearanceCaption.Options.UseFont = True
        Me.GroupControl1.Controls.Add(Me.LabelControl11)
        Me.GroupControl1.Controls.Add(Me.lbl_nombreetto)
        Me.GroupControl1.Controls.Add(Me.te_NoRelojEtto)
        Me.GroupControl1.Controls.Add(Me.lbl_NombreRev)
        Me.GroupControl1.Controls.Add(Me.te_revisado)
        Me.GroupControl1.Controls.Add(Me.btn_guardarMMM)
        Me.GroupControl1.Controls.Add(Me.de_fechaApli)
        Me.GroupControl1.Controls.Add(Me.LabelControl10)
        Me.GroupControl1.Controls.Add(Me.LabelControl8)
        Me.GroupControl1.Controls.Add(Me.te_acciones)
        Me.GroupControl1.Controls.Add(Me.LabelControl7)
        Me.GroupControl1.Controls.Add(Me.te_Contenido)
        Me.GroupControl1.Controls.Add(Me.LabelControl1)
        Me.GroupControl1.Controls.Add(Me.chk_en)
        Me.GroupControl1.Controls.Add(Me.chk_ma)
        Me.GroupControl1.Controls.Add(Me.chk_me)
        Me.GroupControl1.Controls.Add(Me.chk_eq)
        Me.GroupControl1.Location = New System.Drawing.Point(5, 266)
        Me.GroupControl1.Name = "GroupControl1"
        Me.GroupControl1.Size = New System.Drawing.Size(774, 239)
        Me.GroupControl1.TabIndex = 0
        Me.GroupControl1.Text = "Punto de cambio de Equipo, Material, Metodo o Entrenamiento"
        '
        'LabelControl11
        '
        Me.LabelControl11.Appearance.Font = New System.Drawing.Font("Tahoma", 10.25!)
        Me.LabelControl11.Appearance.Options.UseFont = True
        Me.LabelControl11.Location = New System.Drawing.Point(601, 71)
        Me.LabelControl11.Name = "LabelControl11"
        Me.LabelControl11.Size = New System.Drawing.Size(92, 17)
        Me.LabelControl11.TabIndex = 54
        Me.LabelControl11.Text = "Operador etto:"
        '
        'lbl_nombreetto
        '
        Me.lbl_nombreetto.Location = New System.Drawing.Point(565, 125)
        Me.lbl_nombreetto.Name = "lbl_nombreetto"
        Me.lbl_nombreetto.Size = New System.Drawing.Size(0, 13)
        Me.lbl_nombreetto.TabIndex = 53
        '
        'te_NoRelojEtto
        '
        Me.te_NoRelojEtto.Font = New System.Drawing.Font("Tahoma", 11.0!)
        Me.te_NoRelojEtto.Location = New System.Drawing.Point(601, 94)
        Me.te_NoRelojEtto.Name = "te_NoRelojEtto"
        Me.te_NoRelojEtto.Size = New System.Drawing.Size(118, 25)
        Me.te_NoRelojEtto.TabIndex = 52
        '
        'lbl_NombreRev
        '
        Me.lbl_NombreRev.Appearance.Font = New System.Drawing.Font("Tahoma", 10.25!)
        Me.lbl_NombreRev.Appearance.Options.UseFont = True
        Me.lbl_NombreRev.Location = New System.Drawing.Point(351, 206)
        Me.lbl_NombreRev.Name = "lbl_NombreRev"
        Me.lbl_NombreRev.Size = New System.Drawing.Size(4, 17)
        Me.lbl_NombreRev.TabIndex = 51
        Me.lbl_NombreRev.Text = " "
        '
        'te_revisado
        '
        Me.te_revisado.Location = New System.Drawing.Point(241, 202)
        Me.te_revisado.Name = "te_revisado"
        Me.te_revisado.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 11.25!)
        Me.te_revisado.Properties.Appearance.Options.UseFont = True
        Me.te_revisado.Properties.Mask.EditMask = "d"
        Me.te_revisado.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric
        Me.te_revisado.Size = New System.Drawing.Size(104, 25)
        Me.te_revisado.TabIndex = 50
        '
        'btn_guardarMMM
        '
        Me.btn_guardarMMM.Appearance.Font = New System.Drawing.Font("Tahoma", 12.25!)
        Me.btn_guardarMMM.Appearance.Options.UseFont = True
        Me.btn_guardarMMM.Enabled = False
        Me.btn_guardarMMM.Location = New System.Drawing.Point(601, 194)
        Me.btn_guardarMMM.Name = "btn_guardarMMM"
        Me.btn_guardarMMM.Size = New System.Drawing.Size(144, 33)
        Me.btn_guardarMMM.TabIndex = 49
        Me.btn_guardarMMM.Text = "Guardar"
        '
        'de_fechaApli
        '
        Me.de_fechaApli.EditValue = Nothing
        Me.de_fechaApli.Location = New System.Drawing.Point(26, 202)
        Me.de_fechaApli.Name = "de_fechaApli"
        Me.de_fechaApli.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 11.25!)
        Me.de_fechaApli.Properties.Appearance.Options.UseFont = True
        Me.de_fechaApli.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.de_fechaApli.Properties.VistaTimeProperties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton})
        Me.de_fechaApli.Size = New System.Drawing.Size(160, 25)
        Me.de_fechaApli.TabIndex = 48
        '
        'LabelControl10
        '
        Me.LabelControl10.Appearance.Font = New System.Drawing.Font("Tahoma", 10.25!)
        Me.LabelControl10.Appearance.Options.UseFont = True
        Me.LabelControl10.Location = New System.Drawing.Point(26, 179)
        Me.LabelControl10.Name = "LabelControl10"
        Me.LabelControl10.Size = New System.Drawing.Size(122, 17)
        Me.LabelControl10.TabIndex = 47
        Me.LabelControl10.Text = "Fecha de aplicacion:"
        '
        'LabelControl8
        '
        Me.LabelControl8.Appearance.Font = New System.Drawing.Font("Tahoma", 10.25!)
        Me.LabelControl8.Appearance.Options.UseFont = True
        Me.LabelControl8.Location = New System.Drawing.Point(243, 179)
        Me.LabelControl8.Name = "LabelControl8"
        Me.LabelControl8.Size = New System.Drawing.Size(85, 17)
        Me.LabelControl8.TabIndex = 45
        Me.LabelControl8.Text = "Revisado por:"
        '
        'te_acciones
        '
        Me.te_acciones.Font = New System.Drawing.Font("Tahoma", 11.0!)
        Me.te_acciones.Location = New System.Drawing.Point(26, 148)
        Me.te_acciones.Name = "te_acciones"
        Me.te_acciones.Size = New System.Drawing.Size(509, 25)
        Me.te_acciones.TabIndex = 44
        '
        'LabelControl7
        '
        Me.LabelControl7.Appearance.Font = New System.Drawing.Font("Tahoma", 10.25!)
        Me.LabelControl7.Appearance.Options.UseFont = True
        Me.LabelControl7.Location = New System.Drawing.Point(26, 125)
        Me.LabelControl7.Name = "LabelControl7"
        Me.LabelControl7.Size = New System.Drawing.Size(145, 17)
        Me.LabelControl7.TabIndex = 43
        Me.LabelControl7.Text = "Acciones de reparacion:"
        '
        'te_Contenido
        '
        Me.te_Contenido.Font = New System.Drawing.Font("Tahoma", 11.0!)
        Me.te_Contenido.Location = New System.Drawing.Point(26, 94)
        Me.te_Contenido.Name = "te_Contenido"
        Me.te_Contenido.Size = New System.Drawing.Size(509, 25)
        Me.te_Contenido.TabIndex = 42
        '
        'LabelControl1
        '
        Me.LabelControl1.Appearance.Font = New System.Drawing.Font("Tahoma", 10.25!)
        Me.LabelControl1.Appearance.Options.UseFont = True
        Me.LabelControl1.Location = New System.Drawing.Point(26, 71)
        Me.LabelControl1.Name = "LabelControl1"
        Me.LabelControl1.Size = New System.Drawing.Size(137, 17)
        Me.LabelControl1.TabIndex = 37
        Me.LabelControl1.Text = "Contenido del cambio:"
        '
        'chk_en
        '
        Me.chk_en.Location = New System.Drawing.Point(599, 40)
        Me.chk_en.Name = "chk_en"
        Me.chk_en.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 10.25!)
        Me.chk_en.Properties.Appearance.Options.UseFont = True
        Me.chk_en.Properties.Caption = "Entrenamiento"
        Me.chk_en.Size = New System.Drawing.Size(140, 22)
        Me.chk_en.TabIndex = 3
        '
        'chk_ma
        '
        Me.chk_ma.Location = New System.Drawing.Point(239, 40)
        Me.chk_ma.Name = "chk_ma"
        Me.chk_ma.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 10.25!)
        Me.chk_ma.Properties.Appearance.Options.UseFont = True
        Me.chk_ma.Properties.Caption = "Material"
        Me.chk_ma.Size = New System.Drawing.Size(106, 22)
        Me.chk_ma.TabIndex = 2
        '
        'chk_me
        '
        Me.chk_me.Location = New System.Drawing.Point(419, 40)
        Me.chk_me.Name = "chk_me"
        Me.chk_me.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 10.25!)
        Me.chk_me.Properties.Appearance.Options.UseFont = True
        Me.chk_me.Properties.Caption = "Metodo"
        Me.chk_me.Size = New System.Drawing.Size(116, 22)
        Me.chk_me.TabIndex = 1
        '
        'chk_eq
        '
        Me.chk_eq.Location = New System.Drawing.Point(25, 40)
        Me.chk_eq.Name = "chk_eq"
        Me.chk_eq.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 10.25!)
        Me.chk_eq.Properties.Appearance.Options.UseFont = True
        Me.chk_eq.Properties.Caption = "Equipo"
        Me.chk_eq.Size = New System.Drawing.Size(90, 22)
        Me.chk_eq.TabIndex = 0
        '
        'GroupControl3
        '
        Me.GroupControl3.AppearanceCaption.Font = New System.Drawing.Font("Tahoma", 11.25!)
        Me.GroupControl3.AppearanceCaption.Options.UseFont = True
        Me.GroupControl3.Controls.Add(Me.lbl_qa_nombre)
        Me.GroupControl3.Controls.Add(Me.LabelControl6)
        Me.GroupControl3.Controls.Add(Me.lbl_qa)
        Me.GroupControl3.Controls.Add(Me.te_ClaveQA)
        Me.GroupControl3.Controls.Add(Me.pb_foto)
        Me.GroupControl3.Controls.Add(Me.btn_Aceptar)
        Me.GroupControl3.Controls.Add(Me.TB_reloj)
        Me.GroupControl3.Controls.Add(Me.LabelControl4)
        Me.GroupControl3.Controls.Add(Me.LabelControl5)
        Me.GroupControl3.Controls.Add(Me.lbl_nEstacion)
        Me.GroupControl3.Controls.Add(Me.lbl_nNombre)
        Me.GroupControl3.Controls.Add(Me.LabelControl9)
        Me.GroupControl3.Controls.Add(Me.SimpleButton1)
        Me.GroupControl3.Location = New System.Drawing.Point(5, 88)
        Me.GroupControl3.Name = "GroupControl3"
        Me.GroupControl3.Size = New System.Drawing.Size(760, 169)
        Me.GroupControl3.TabIndex = 41
        Me.GroupControl3.Text = "Informacion del operador de cambio"
        '
        'lbl_qa_nombre
        '
        Me.lbl_qa_nombre.Appearance.Font = New System.Drawing.Font("Tahoma", 12.0!)
        Me.lbl_qa_nombre.Appearance.Options.UseFont = True
        Me.lbl_qa_nombre.Location = New System.Drawing.Point(335, 87)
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
        Me.LabelControl6.Location = New System.Drawing.Point(147, 116)
        Me.LabelControl6.Name = "LabelControl6"
        Me.LabelControl6.Size = New System.Drawing.Size(5, 19)
        Me.LabelControl6.TabIndex = 48
        Me.LabelControl6.Text = " "
        '
        'lbl_qa
        '
        Me.lbl_qa.Appearance.Font = New System.Drawing.Font("Tahoma", 12.0!)
        Me.lbl_qa.Appearance.Options.UseFont = True
        Me.lbl_qa.Location = New System.Drawing.Point(21, 86)
        Me.lbl_qa.Name = "lbl_qa"
        Me.lbl_qa.Size = New System.Drawing.Size(72, 19)
        Me.lbl_qa.TabIndex = 47
        Me.lbl_qa.Text = "Clave QA:"
        Me.lbl_qa.Visible = False
        '
        'te_ClaveQA
        '
        Me.te_ClaveQA.Font = New System.Drawing.Font("Tahoma", 14.0!)
        Me.te_ClaveQA.Location = New System.Drawing.Point(147, 80)
        Me.te_ClaveQA.Name = "te_ClaveQA"
        Me.te_ClaveQA.PasswordChar = Global.Microsoft.VisualBasic.ChrW(42)
        Me.te_ClaveQA.Size = New System.Drawing.Size(166, 30)
        Me.te_ClaveQA.TabIndex = 46
        Me.te_ClaveQA.Visible = False
        '
        'pb_foto
        '
        Me.pb_foto.Location = New System.Drawing.Point(619, 25)
        Me.pb_foto.Name = "pb_foto"
        Me.pb_foto.Size = New System.Drawing.Size(135, 140)
        Me.pb_foto.TabIndex = 44
        Me.pb_foto.TabStop = False
        '
        'btn_Aceptar
        '
        Me.btn_Aceptar.Appearance.Font = New System.Drawing.Font("Tahoma", 12.25!)
        Me.btn_Aceptar.Appearance.Options.UseFont = True
        Me.btn_Aceptar.Enabled = False
        Me.btn_Aceptar.Location = New System.Drawing.Point(265, 131)
        Me.btn_Aceptar.Name = "btn_Aceptar"
        Me.btn_Aceptar.Size = New System.Drawing.Size(144, 33)
        Me.btn_Aceptar.TabIndex = 43
        Me.btn_Aceptar.Text = "Registrar"
        '
        'TB_reloj
        '
        Me.TB_reloj.Font = New System.Drawing.Font("Tahoma", 14.0!)
        Me.TB_reloj.Location = New System.Drawing.Point(147, 34)
        Me.TB_reloj.Name = "TB_reloj"
        Me.TB_reloj.Size = New System.Drawing.Size(166, 30)
        Me.TB_reloj.TabIndex = 41
        '
        'LabelControl4
        '
        Me.LabelControl4.Appearance.Font = New System.Drawing.Font("Tahoma", 12.0!)
        Me.LabelControl4.Appearance.Options.UseFont = True
        Me.LabelControl4.Location = New System.Drawing.Point(335, 40)
        Me.LabelControl4.Name = "LabelControl4"
        Me.LabelControl4.Size = New System.Drawing.Size(64, 19)
        Me.LabelControl4.TabIndex = 40
        Me.LabelControl4.Text = "Estacion:"
        Me.LabelControl4.Visible = False
        '
        'LabelControl5
        '
        Me.LabelControl5.Appearance.Font = New System.Drawing.Font("Tahoma", 12.0!)
        Me.LabelControl5.Appearance.Options.UseFont = True
        Me.LabelControl5.Location = New System.Drawing.Point(346, 40)
        Me.LabelControl5.Name = "LabelControl5"
        Me.LabelControl5.Size = New System.Drawing.Size(63, 19)
        Me.LabelControl5.TabIndex = 39
        Me.LabelControl5.Text = "Nombre:"
        '
        'lbl_nEstacion
        '
        Me.lbl_nEstacion.Appearance.Font = New System.Drawing.Font("Tahoma", 12.0!)
        Me.lbl_nEstacion.Appearance.Options.UseFont = True
        Me.lbl_nEstacion.Location = New System.Drawing.Point(335, 86)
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
        Me.lbl_nNombre.Location = New System.Drawing.Point(338, 86)
        Me.lbl_nNombre.Name = "lbl_nNombre"
        Me.lbl_nNombre.Size = New System.Drawing.Size(5, 19)
        Me.lbl_nNombre.TabIndex = 37
        Me.lbl_nNombre.Text = " "
        '
        'LabelControl9
        '
        Me.LabelControl9.Appearance.Font = New System.Drawing.Font("Tahoma", 12.0!)
        Me.LabelControl9.Appearance.Options.UseFont = True
        Me.LabelControl9.Location = New System.Drawing.Point(23, 41)
        Me.LabelControl9.Name = "LabelControl9"
        Me.LabelControl9.Size = New System.Drawing.Size(90, 19)
        Me.LabelControl9.TabIndex = 36
        Me.LabelControl9.Text = "No. de reloj:"
        '
        'SimpleButton1
        '
        Me.SimpleButton1.Appearance.Font = New System.Drawing.Font("Tahoma", 12.25!)
        Me.SimpleButton1.Appearance.Options.UseFont = True
        Me.SimpleButton1.Location = New System.Drawing.Point(432, 132)
        Me.SimpleButton1.Name = "SimpleButton1"
        Me.SimpleButton1.Size = New System.Drawing.Size(144, 33)
        Me.SimpleButton1.TabIndex = 45
        Me.SimpleButton1.Text = "Cancelar"
        '
        'GroupControl2
        '
        Me.GroupControl2.Appearance.Font = New System.Drawing.Font("Tahoma", 11.25!)
        Me.GroupControl2.Appearance.Options.UseFont = True
        Me.GroupControl2.AppearanceCaption.Font = New System.Drawing.Font("Tahoma", 12.25!)
        Me.GroupControl2.AppearanceCaption.Options.UseFont = True
        Me.GroupControl2.Controls.Add(Me.SimpleButton2)
        Me.GroupControl2.Controls.Add(Me.GroupControl3)
        Me.GroupControl2.Controls.Add(Me.lbl_idCertif)
        Me.GroupControl2.Controls.Add(Me.LabelControl2)
        Me.GroupControl2.Controls.Add(Me.LabelControl3)
        Me.GroupControl2.Controls.Add(Me.lbl_Estacion)
        Me.GroupControl2.Controls.Add(Me.lbl_Noreloj)
        Me.GroupControl2.Controls.Add(Me.Lbl_nombre)
        Me.GroupControl2.Controls.Add(Me.LabelControl13)
        Me.GroupControl2.Location = New System.Drawing.Point(5, 3)
        Me.GroupControl2.Name = "GroupControl2"
        Me.GroupControl2.Size = New System.Drawing.Size(774, 260)
        Me.GroupControl2.TabIndex = 39
        Me.GroupControl2.Text = "Informacion del operador titular "
        '
        'SimpleButton2
        '
        Me.SimpleButton2.Appearance.Font = New System.Drawing.Font("Tahoma", 12.25!)
        Me.SimpleButton2.Appearance.Options.UseFont = True
        Me.SimpleButton2.Location = New System.Drawing.Point(603, 58)
        Me.SimpleButton2.Name = "SimpleButton2"
        Me.SimpleButton2.Size = New System.Drawing.Size(162, 28)
        Me.SimpleButton2.TabIndex = 50
        Me.SimpleButton2.Text = "Matriz flexibilidad"
        '
        'lbl_idCertif
        '
        Me.lbl_idCertif.Appearance.Font = New System.Drawing.Font("Tahoma", 12.0!)
        Me.lbl_idCertif.Appearance.Options.UseFont = True
        Me.lbl_idCertif.Location = New System.Drawing.Point(427, 64)
        Me.lbl_idCertif.Name = "lbl_idCertif"
        Me.lbl_idCertif.Size = New System.Drawing.Size(9, 19)
        Me.lbl_idCertif.TabIndex = 41
        Me.lbl_idCertif.Text = "0"
        Me.lbl_idCertif.Visible = False
        '
        'LabelControl2
        '
        Me.LabelControl2.Appearance.Font = New System.Drawing.Font("Tahoma", 12.0!)
        Me.LabelControl2.Appearance.Options.UseFont = True
        Me.LabelControl2.Location = New System.Drawing.Point(427, 32)
        Me.LabelControl2.Name = "LabelControl2"
        Me.LabelControl2.Size = New System.Drawing.Size(64, 19)
        Me.LabelControl2.TabIndex = 40
        Me.LabelControl2.Text = "Estacion:"
        '
        'LabelControl3
        '
        Me.LabelControl3.Appearance.Font = New System.Drawing.Font("Tahoma", 12.0!)
        Me.LabelControl3.Appearance.Options.UseFont = True
        Me.LabelControl3.Location = New System.Drawing.Point(26, 64)
        Me.LabelControl3.Name = "LabelControl3"
        Me.LabelControl3.Size = New System.Drawing.Size(63, 19)
        Me.LabelControl3.TabIndex = 39
        Me.LabelControl3.Text = "Nombre:"
        '
        'lbl_Estacion
        '
        Me.lbl_Estacion.Appearance.Font = New System.Drawing.Font("Tahoma", 25.0!)
        Me.lbl_Estacion.Appearance.Options.UseFont = True
        Me.lbl_Estacion.Location = New System.Drawing.Point(525, 20)
        Me.lbl_Estacion.Name = "lbl_Estacion"
        Me.lbl_Estacion.Size = New System.Drawing.Size(10, 40)
        Me.lbl_Estacion.TabIndex = 38
        Me.lbl_Estacion.Text = " "
        '
        'lbl_Noreloj
        '
        Me.lbl_Noreloj.Appearance.Font = New System.Drawing.Font("Tahoma", 12.0!)
        Me.lbl_Noreloj.Appearance.Options.UseFont = True
        Me.lbl_Noreloj.Location = New System.Drawing.Point(152, 32)
        Me.lbl_Noreloj.Name = "lbl_Noreloj"
        Me.lbl_Noreloj.Size = New System.Drawing.Size(36, 19)
        Me.lbl_Noreloj.TabIndex = 37
        Me.lbl_Noreloj.Text = "0000"
        '
        'Lbl_nombre
        '
        Me.Lbl_nombre.Appearance.Font = New System.Drawing.Font("Tahoma", 12.0!)
        Me.Lbl_nombre.Appearance.Options.UseFont = True
        Me.Lbl_nombre.Location = New System.Drawing.Point(152, 64)
        Me.Lbl_nombre.Name = "Lbl_nombre"
        Me.Lbl_nombre.Size = New System.Drawing.Size(5, 19)
        Me.Lbl_nombre.TabIndex = 37
        Me.Lbl_nombre.Text = " "
        '
        'LabelControl13
        '
        Me.LabelControl13.Appearance.Font = New System.Drawing.Font("Tahoma", 12.0!)
        Me.LabelControl13.Appearance.Options.UseFont = True
        Me.LabelControl13.Location = New System.Drawing.Point(26, 32)
        Me.LabelControl13.Name = "LabelControl13"
        Me.LabelControl13.Size = New System.Drawing.Size(90, 19)
        Me.LabelControl13.TabIndex = 36
        Me.LabelControl13.Text = "No. de reloj:"
        '
        'Timergafete
        '
        Me.Timergafete.Interval = 650
        '
        'aaids_monitor_change_point
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(784, 506)
        Me.Controls.Add(Me.GroupControl1)
        Me.Controls.Add(Me.GroupControl2)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "aaids_monitor_change_point"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "AAIDS - Punto de cambio"
        CType(Me.GroupControl1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupControl1.ResumeLayout(False)
        Me.GroupControl1.PerformLayout()
        CType(Me.te_revisado.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.de_fechaApli.Properties.VistaTimeProperties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.de_fechaApli.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.chk_en.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.chk_ma.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.chk_me.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.chk_eq.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.GroupControl3, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupControl3.ResumeLayout(False)
        Me.GroupControl3.PerformLayout()
        CType(Me.pb_foto, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.GroupControl2, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupControl2.ResumeLayout(False)
        Me.GroupControl2.PerformLayout()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents GroupControl1 As DevExpress.XtraEditors.GroupControl
    Friend WithEvents lbl_Estacion As DevExpress.XtraEditors.LabelControl
    Friend WithEvents Lbl_nombre As DevExpress.XtraEditors.LabelControl
    Friend WithEvents LabelControl13 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents GroupControl2 As DevExpress.XtraEditors.GroupControl
    Friend WithEvents LabelControl2 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents LabelControl3 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents lbl_Noreloj As DevExpress.XtraEditors.LabelControl
    Friend WithEvents GroupControl3 As DevExpress.XtraEditors.GroupControl
    Friend WithEvents LabelControl4 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents LabelControl5 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents lbl_nEstacion As DevExpress.XtraEditors.LabelControl
    Friend WithEvents lbl_nNombre As DevExpress.XtraEditors.LabelControl
    Friend WithEvents LabelControl9 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents btn_Aceptar As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents TB_reloj As System.Windows.Forms.TextBox
    Friend WithEvents lbl_idCertif As DevExpress.XtraEditors.LabelControl
    Friend WithEvents pb_foto As System.Windows.Forms.PictureBox
    Friend WithEvents Timergafete As System.Windows.Forms.Timer
    Friend WithEvents SimpleButton1 As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents te_ClaveQA As System.Windows.Forms.TextBox
    Friend WithEvents lbl_qa_nombre As DevExpress.XtraEditors.LabelControl
    Friend WithEvents LabelControl6 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents chk_eq As DevExpress.XtraEditors.CheckEdit
    Friend WithEvents chk_en As DevExpress.XtraEditors.CheckEdit
    Friend WithEvents chk_ma As DevExpress.XtraEditors.CheckEdit
    Friend WithEvents chk_me As DevExpress.XtraEditors.CheckEdit
    Friend WithEvents btn_guardarMMM As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents de_fechaApli As DevExpress.XtraEditors.DateEdit
    Friend WithEvents LabelControl10 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents LabelControl8 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents te_acciones As System.Windows.Forms.TextBox
    Friend WithEvents LabelControl7 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents te_Contenido As System.Windows.Forms.TextBox
    Friend WithEvents LabelControl1 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents te_revisado As DevExpress.XtraEditors.TextEdit
    Friend WithEvents lbl_NombreRev As DevExpress.XtraEditors.LabelControl
    Friend WithEvents te_NoRelojEtto As System.Windows.Forms.TextBox
    Friend WithEvents lbl_nombreetto As DevExpress.XtraEditors.LabelControl
    Friend WithEvents LabelControl11 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents lbl_qa As DevExpress.XtraEditors.LabelControl
    Friend WithEvents SimpleButton2 As DevExpress.XtraEditors.SimpleButton
End Class
