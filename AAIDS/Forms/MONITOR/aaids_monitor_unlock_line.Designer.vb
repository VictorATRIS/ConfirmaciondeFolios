<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class aaids_monitor_unlock_line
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(aaids_monitor_unlock_line))
        Me.LabelControl_titulo = New DevExpress.XtraEditors.LabelControl
        Me.LabelControl1 = New DevExpress.XtraEditors.LabelControl
        Me.LabelControl2 = New DevExpress.XtraEditors.LabelControl
        Me.lbl_dfct = New DevExpress.XtraEditors.LabelControl
        Me.lbl_pts_Cambio = New DevExpress.XtraEditors.LabelControl
        Me.LabelControl5 = New DevExpress.XtraEditors.LabelControl
        Me.lu_linea = New DevExpress.XtraEditors.LookUpEdit
        Me.SimpleButton2 = New DevExpress.XtraEditors.SimpleButton
        Me.LBL_BLOQ = New DevExpress.XtraEditors.LabelControl
        Me.lbl_Tiempos = New DevExpress.XtraEditors.LabelControl
        Me.LabelControl4 = New DevExpress.XtraEditors.LabelControl
        Me.lbl_Fecha = New DevExpress.XtraEditors.LabelControl
        Me.lbl_tarjetas = New DevExpress.XtraEditors.LabelControl
        Me.LabelControl6 = New DevExpress.XtraEditors.LabelControl
        Me.lbl_cheklist = New DevExpress.XtraEditors.LabelControl
        Me.LabelControl7 = New DevExpress.XtraEditors.LabelControl
        Me.lbl_ttlTarjetas = New DevExpress.XtraEditors.LabelControl
        Me.lbl_inserciones = New DevExpress.XtraEditors.LabelControl
        Me.LabelControl8 = New DevExpress.XtraEditors.LabelControl
        Me.lbl_encintes = New DevExpress.XtraEditors.LabelControl
        Me.LabelControl9 = New DevExpress.XtraEditors.LabelControl
        Me.lbl_rojos_dtl = New DevExpress.XtraEditors.LabelControl
        Me.lbl_rojos = New DevExpress.XtraEditors.LabelControl
        Me.btn_Actualizar = New DevExpress.XtraEditors.SimpleButton
        Me.SimpleButton1 = New DevExpress.XtraEditors.SimpleButton
        Me.te_pass = New DevExpress.XtraEditors.TextEdit
        Me.lbl_descAnalisis = New DevExpress.XtraEditors.LabelControl
        Me.lbl_analisisPend = New DevExpress.XtraEditors.LabelControl
        CType(Me.lu_linea.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.te_pass.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'LabelControl_titulo
        '
        Me.LabelControl_titulo.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom), System.Windows.Forms.AnchorStyles)
        Me.LabelControl_titulo.Appearance.Font = New System.Drawing.Font("Tahoma", 26.0!, System.Drawing.FontStyle.Bold)
        Me.LabelControl_titulo.Appearance.Options.UseFont = True
        Me.LabelControl_titulo.Appearance.Options.UseTextOptions = True
        Me.LabelControl_titulo.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center
        Me.LabelControl_titulo.Appearance.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Top
        Me.LabelControl_titulo.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None
        Me.LabelControl_titulo.Location = New System.Drawing.Point(3, 1)
        Me.LabelControl_titulo.Name = "LabelControl_titulo"
        Me.LabelControl_titulo.Size = New System.Drawing.Size(886, 76)
        Me.LabelControl_titulo.TabIndex = 1
        Me.LabelControl_titulo.Text = "Modulo para desbloqueo de linea"
        '
        'LabelControl1
        '
        Me.LabelControl1.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom), System.Windows.Forms.AnchorStyles)
        Me.LabelControl1.Appearance.Font = New System.Drawing.Font("Tahoma", 20.0!, System.Drawing.FontStyle.Bold)
        Me.LabelControl1.Appearance.Options.UseFont = True
        Me.LabelControl1.Appearance.Options.UseTextOptions = True
        Me.LabelControl1.Appearance.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Top
        Me.LabelControl1.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None
        Me.LabelControl1.Location = New System.Drawing.Point(15, 179)
        Me.LabelControl1.Name = "LabelControl1"
        Me.LabelControl1.Size = New System.Drawing.Size(469, 37)
        Me.LabelControl1.TabIndex = 2
        Me.LabelControl1.Text = "Defectos pendientes de contestar:"
        '
        'LabelControl2
        '
        Me.LabelControl2.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom), System.Windows.Forms.AnchorStyles)
        Me.LabelControl2.Appearance.Font = New System.Drawing.Font("Tahoma", 20.0!, System.Drawing.FontStyle.Bold)
        Me.LabelControl2.Appearance.Options.UseFont = True
        Me.LabelControl2.Appearance.Options.UseTextOptions = True
        Me.LabelControl2.Appearance.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Top
        Me.LabelControl2.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None
        Me.LabelControl2.Location = New System.Drawing.Point(15, 223)
        Me.LabelControl2.Name = "LabelControl2"
        Me.LabelControl2.Size = New System.Drawing.Size(582, 38)
        Me.LabelControl2.TabIndex = 3
        Me.LabelControl2.Text = "Puntos de cambio pendientes de registrar:"
        '
        'lbl_dfct
        '
        Me.lbl_dfct.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom), System.Windows.Forms.AnchorStyles)
        Me.lbl_dfct.Appearance.Font = New System.Drawing.Font("Tahoma", 28.0!, System.Drawing.FontStyle.Bold)
        Me.lbl_dfct.Appearance.ForeColor = System.Drawing.Color.Black
        Me.lbl_dfct.Appearance.Options.UseFont = True
        Me.lbl_dfct.Appearance.Options.UseForeColor = True
        Me.lbl_dfct.Appearance.Options.UseTextOptions = True
        Me.lbl_dfct.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center
        Me.lbl_dfct.Appearance.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Top
        Me.lbl_dfct.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None
        Me.lbl_dfct.Location = New System.Drawing.Point(715, 169)
        Me.lbl_dfct.Name = "lbl_dfct"
        Me.lbl_dfct.Size = New System.Drawing.Size(80, 40)
        Me.lbl_dfct.TabIndex = 4
        Me.lbl_dfct.Text = "0"
        '
        'lbl_pts_Cambio
        '
        Me.lbl_pts_Cambio.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom), System.Windows.Forms.AnchorStyles)
        Me.lbl_pts_Cambio.Appearance.Font = New System.Drawing.Font("Tahoma", 28.0!, System.Drawing.FontStyle.Bold)
        Me.lbl_pts_Cambio.Appearance.ForeColor = System.Drawing.Color.Black
        Me.lbl_pts_Cambio.Appearance.Options.UseFont = True
        Me.lbl_pts_Cambio.Appearance.Options.UseForeColor = True
        Me.lbl_pts_Cambio.Appearance.Options.UseTextOptions = True
        Me.lbl_pts_Cambio.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center
        Me.lbl_pts_Cambio.Appearance.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Top
        Me.lbl_pts_Cambio.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None
        Me.lbl_pts_Cambio.Location = New System.Drawing.Point(715, 213)
        Me.lbl_pts_Cambio.Name = "lbl_pts_Cambio"
        Me.lbl_pts_Cambio.Size = New System.Drawing.Size(80, 40)
        Me.lbl_pts_Cambio.TabIndex = 5
        Me.lbl_pts_Cambio.Text = "0"
        '
        'LabelControl5
        '
        Me.LabelControl5.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom), System.Windows.Forms.AnchorStyles)
        Me.LabelControl5.Appearance.Font = New System.Drawing.Font("Tahoma", 20.0!, System.Drawing.FontStyle.Bold)
        Me.LabelControl5.Appearance.Options.UseFont = True
        Me.LabelControl5.Appearance.Options.UseTextOptions = True
        Me.LabelControl5.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center
        Me.LabelControl5.Appearance.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Top
        Me.LabelControl5.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None
        Me.LabelControl5.Location = New System.Drawing.Point(15, 60)
        Me.LabelControl5.Name = "LabelControl5"
        Me.LabelControl5.Size = New System.Drawing.Size(89, 63)
        Me.LabelControl5.TabIndex = 11
        Me.LabelControl5.Text = "Linea:"
        '
        'lu_linea
        '
        Me.lu_linea.Location = New System.Drawing.Point(122, 57)
        Me.lu_linea.Name = "lu_linea"
        Me.lu_linea.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 20.0!)
        Me.lu_linea.Properties.Appearance.Options.UseFont = True
        Me.lu_linea.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.lu_linea.Properties.DropDownRows = 15
        Me.lu_linea.Properties.NullText = ""
        Me.lu_linea.Size = New System.Drawing.Size(611, 39)
        Me.lu_linea.TabIndex = 12
        '
        'SimpleButton2
        '
        Me.SimpleButton2.Appearance.Font = New System.Drawing.Font("Tahoma", 14.25!)
        Me.SimpleButton2.Appearance.Options.UseFont = True
        Me.SimpleButton2.Location = New System.Drawing.Point(739, 57)
        Me.SimpleButton2.Name = "SimpleButton2"
        Me.SimpleButton2.Size = New System.Drawing.Size(90, 38)
        Me.SimpleButton2.TabIndex = 13
        Me.SimpleButton2.Text = "Cambiar"
        '
        'LBL_BLOQ
        '
        Me.LBL_BLOQ.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom), System.Windows.Forms.AnchorStyles)
        Me.LBL_BLOQ.Appearance.Font = New System.Drawing.Font("Tahoma", 20.0!, System.Drawing.FontStyle.Bold)
        Me.LBL_BLOQ.Appearance.ForeColor = System.Drawing.Color.Red
        Me.LBL_BLOQ.Appearance.Options.UseFont = True
        Me.LBL_BLOQ.Appearance.Options.UseForeColor = True
        Me.LBL_BLOQ.Appearance.Options.UseTextOptions = True
        Me.LBL_BLOQ.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center
        Me.LBL_BLOQ.Appearance.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Top
        Me.LBL_BLOQ.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None
        Me.LBL_BLOQ.Location = New System.Drawing.Point(15, 101)
        Me.LBL_BLOQ.Name = "LBL_BLOQ"
        Me.LBL_BLOQ.Size = New System.Drawing.Size(860, 72)
        Me.LBL_BLOQ.TabIndex = 14
        Me.LBL_BLOQ.Text = "*Linea bloqueada por puntos de cambio, defectos o tiempo " & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "muerto sin asignar, me" & _
            "todos o tarjetas "
        Me.LBL_BLOQ.Visible = False
        '
        'lbl_Tiempos
        '
        Me.lbl_Tiempos.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom), System.Windows.Forms.AnchorStyles)
        Me.lbl_Tiempos.Appearance.Font = New System.Drawing.Font("Tahoma", 28.0!, System.Drawing.FontStyle.Bold)
        Me.lbl_Tiempos.Appearance.ForeColor = System.Drawing.Color.Black
        Me.lbl_Tiempos.Appearance.Options.UseFont = True
        Me.lbl_Tiempos.Appearance.Options.UseForeColor = True
        Me.lbl_Tiempos.Appearance.Options.UseTextOptions = True
        Me.lbl_Tiempos.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center
        Me.lbl_Tiempos.Appearance.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Top
        Me.lbl_Tiempos.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None
        Me.lbl_Tiempos.Location = New System.Drawing.Point(715, 258)
        Me.lbl_Tiempos.Name = "lbl_Tiempos"
        Me.lbl_Tiempos.Size = New System.Drawing.Size(80, 40)
        Me.lbl_Tiempos.TabIndex = 16
        Me.lbl_Tiempos.Text = "0"
        '
        'LabelControl4
        '
        Me.LabelControl4.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom), System.Windows.Forms.AnchorStyles)
        Me.LabelControl4.Appearance.Font = New System.Drawing.Font("Tahoma", 20.0!, System.Drawing.FontStyle.Bold)
        Me.LabelControl4.Appearance.Options.UseFont = True
        Me.LabelControl4.Appearance.Options.UseTextOptions = True
        Me.LabelControl4.Appearance.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Top
        Me.LabelControl4.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None
        Me.LabelControl4.Location = New System.Drawing.Point(15, 268)
        Me.LabelControl4.Name = "LabelControl4"
        Me.LabelControl4.Size = New System.Drawing.Size(582, 36)
        Me.LabelControl4.TabIndex = 15
        Me.LabelControl4.Text = "Tiempos muertos sin asignar:"
        '
        'lbl_Fecha
        '
        Me.lbl_Fecha.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom), System.Windows.Forms.AnchorStyles)
        Me.lbl_Fecha.Appearance.Font = New System.Drawing.Font("Tahoma", 12.0!, System.Drawing.FontStyle.Bold)
        Me.lbl_Fecha.Appearance.Options.UseFont = True
        Me.lbl_Fecha.Appearance.Options.UseTextOptions = True
        Me.lbl_Fecha.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center
        Me.lbl_Fecha.Appearance.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Top
        Me.lbl_Fecha.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None
        Me.lbl_Fecha.Location = New System.Drawing.Point(3, 629)
        Me.lbl_Fecha.Name = "lbl_Fecha"
        Me.lbl_Fecha.Size = New System.Drawing.Size(304, 50)
        Me.lbl_Fecha.TabIndex = 17
        Me.lbl_Fecha.Text = "Fecha prod: 09/22/2025"
        '
        'lbl_tarjetas
        '
        Me.lbl_tarjetas.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom), System.Windows.Forms.AnchorStyles)
        Me.lbl_tarjetas.Appearance.Font = New System.Drawing.Font("Tahoma", 28.0!, System.Drawing.FontStyle.Bold)
        Me.lbl_tarjetas.Appearance.ForeColor = System.Drawing.Color.Black
        Me.lbl_tarjetas.Appearance.Options.UseFont = True
        Me.lbl_tarjetas.Appearance.Options.UseForeColor = True
        Me.lbl_tarjetas.Appearance.Options.UseTextOptions = True
        Me.lbl_tarjetas.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center
        Me.lbl_tarjetas.Appearance.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Top
        Me.lbl_tarjetas.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None
        Me.lbl_tarjetas.Location = New System.Drawing.Point(715, 345)
        Me.lbl_tarjetas.Name = "lbl_tarjetas"
        Me.lbl_tarjetas.Size = New System.Drawing.Size(80, 40)
        Me.lbl_tarjetas.TabIndex = 19
        Me.lbl_tarjetas.Text = "0"
        '
        'LabelControl6
        '
        Me.LabelControl6.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom), System.Windows.Forms.AnchorStyles)
        Me.LabelControl6.Appearance.Font = New System.Drawing.Font("Tahoma", 20.0!, System.Drawing.FontStyle.Bold)
        Me.LabelControl6.Appearance.Options.UseFont = True
        Me.LabelControl6.Appearance.Options.UseTextOptions = True
        Me.LabelControl6.Appearance.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Top
        Me.LabelControl6.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None
        Me.LabelControl6.Location = New System.Drawing.Point(15, 311)
        Me.LabelControl6.Name = "LabelControl6"
        Me.LabelControl6.Size = New System.Drawing.Size(582, 115)
        Me.LabelControl6.TabIndex = 18
        Me.LabelControl6.Text = "Personal sin practica terminales WP/050"
        '
        'lbl_cheklist
        '
        Me.lbl_cheklist.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom), System.Windows.Forms.AnchorStyles)
        Me.lbl_cheklist.Appearance.Font = New System.Drawing.Font("Tahoma", 28.0!, System.Drawing.FontStyle.Bold)
        Me.lbl_cheklist.Appearance.ForeColor = System.Drawing.Color.Black
        Me.lbl_cheklist.Appearance.Options.UseFont = True
        Me.lbl_cheklist.Appearance.Options.UseForeColor = True
        Me.lbl_cheklist.Appearance.Options.UseTextOptions = True
        Me.lbl_cheklist.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center
        Me.lbl_cheklist.Appearance.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Top
        Me.lbl_cheklist.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None
        Me.lbl_cheklist.Location = New System.Drawing.Point(715, 301)
        Me.lbl_cheklist.Name = "lbl_cheklist"
        Me.lbl_cheklist.Size = New System.Drawing.Size(80, 40)
        Me.lbl_cheklist.TabIndex = 21
        Me.lbl_cheklist.Text = "0"
        '
        'LabelControl7
        '
        Me.LabelControl7.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom), System.Windows.Forms.AnchorStyles)
        Me.LabelControl7.Appearance.Font = New System.Drawing.Font("Tahoma", 20.0!, System.Drawing.FontStyle.Bold)
        Me.LabelControl7.Appearance.Options.UseFont = True
        Me.LabelControl7.Appearance.Options.UseTextOptions = True
        Me.LabelControl7.Appearance.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Top
        Me.LabelControl7.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None
        Me.LabelControl7.Location = New System.Drawing.Point(15, 311)
        Me.LabelControl7.Name = "LabelControl7"
        Me.LabelControl7.Size = New System.Drawing.Size(582, 37)
        Me.LabelControl7.TabIndex = 20
        Me.LabelControl7.Text = "Checklist pendientes de registrar:" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10)
        '
        'lbl_ttlTarjetas
        '
        Me.lbl_ttlTarjetas.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom), System.Windows.Forms.AnchorStyles)
        Me.lbl_ttlTarjetas.Appearance.Font = New System.Drawing.Font("Tahoma", 20.0!, System.Drawing.FontStyle.Bold)
        Me.lbl_ttlTarjetas.Appearance.Options.UseFont = True
        Me.lbl_ttlTarjetas.Appearance.Options.UseTextOptions = True
        Me.lbl_ttlTarjetas.Appearance.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Top
        Me.lbl_ttlTarjetas.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None
        Me.lbl_ttlTarjetas.Location = New System.Drawing.Point(15, 355)
        Me.lbl_ttlTarjetas.Name = "lbl_ttlTarjetas"
        Me.lbl_ttlTarjetas.Size = New System.Drawing.Size(582, 42)
        Me.lbl_ttlTarjetas.TabIndex = 22
        Me.lbl_ttlTarjetas.Text = "Tarjetas de rechazo sin liberar:"
        '
        'lbl_inserciones
        '
        Me.lbl_inserciones.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom), System.Windows.Forms.AnchorStyles)
        Me.lbl_inserciones.Appearance.Font = New System.Drawing.Font("Tahoma", 28.0!, System.Drawing.FontStyle.Bold)
        Me.lbl_inserciones.Appearance.ForeColor = System.Drawing.Color.Black
        Me.lbl_inserciones.Appearance.Options.UseFont = True
        Me.lbl_inserciones.Appearance.Options.UseForeColor = True
        Me.lbl_inserciones.Appearance.Options.UseTextOptions = True
        Me.lbl_inserciones.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center
        Me.lbl_inserciones.Appearance.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Top
        Me.lbl_inserciones.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None
        Me.lbl_inserciones.Location = New System.Drawing.Point(715, 391)
        Me.lbl_inserciones.Name = "lbl_inserciones"
        Me.lbl_inserciones.Size = New System.Drawing.Size(80, 40)
        Me.lbl_inserciones.TabIndex = 19
        Me.lbl_inserciones.Text = "0"
        '
        'LabelControl8
        '
        Me.LabelControl8.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom), System.Windows.Forms.AnchorStyles)
        Me.LabelControl8.Appearance.Font = New System.Drawing.Font("Tahoma", 20.0!, System.Drawing.FontStyle.Bold)
        Me.LabelControl8.Appearance.Options.UseFont = True
        Me.LabelControl8.Appearance.Options.UseTextOptions = True
        Me.LabelControl8.Appearance.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Top
        Me.LabelControl8.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None
        Me.LabelControl8.Location = New System.Drawing.Point(15, 401)
        Me.LabelControl8.Name = "LabelControl8"
        Me.LabelControl8.Size = New System.Drawing.Size(582, 42)
        Me.LabelControl8.TabIndex = 22
        Me.LabelControl8.Text = "Inserciones pendientes:"
        '
        'lbl_encintes
        '
        Me.lbl_encintes.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom), System.Windows.Forms.AnchorStyles)
        Me.lbl_encintes.Appearance.Font = New System.Drawing.Font("Tahoma", 28.0!, System.Drawing.FontStyle.Bold)
        Me.lbl_encintes.Appearance.ForeColor = System.Drawing.Color.Black
        Me.lbl_encintes.Appearance.Options.UseFont = True
        Me.lbl_encintes.Appearance.Options.UseForeColor = True
        Me.lbl_encintes.Appearance.Options.UseTextOptions = True
        Me.lbl_encintes.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center
        Me.lbl_encintes.Appearance.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Top
        Me.lbl_encintes.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None
        Me.lbl_encintes.Location = New System.Drawing.Point(715, 440)
        Me.lbl_encintes.Name = "lbl_encintes"
        Me.lbl_encintes.Size = New System.Drawing.Size(80, 40)
        Me.lbl_encintes.TabIndex = 19
        Me.lbl_encintes.Text = "0"
        '
        'LabelControl9
        '
        Me.LabelControl9.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom), System.Windows.Forms.AnchorStyles)
        Me.LabelControl9.Appearance.Font = New System.Drawing.Font("Tahoma", 20.0!, System.Drawing.FontStyle.Bold)
        Me.LabelControl9.Appearance.Options.UseFont = True
        Me.LabelControl9.Appearance.Options.UseTextOptions = True
        Me.LabelControl9.Appearance.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Top
        Me.LabelControl9.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None
        Me.LabelControl9.Location = New System.Drawing.Point(15, 450)
        Me.LabelControl9.Name = "LabelControl9"
        Me.LabelControl9.Size = New System.Drawing.Size(582, 42)
        Me.LabelControl9.TabIndex = 22
        Me.LabelControl9.Text = "Encintes pendientes:"
        '
        'lbl_rojos_dtl
        '
        Me.lbl_rojos_dtl.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom), System.Windows.Forms.AnchorStyles)
        Me.lbl_rojos_dtl.Appearance.Font = New System.Drawing.Font("Tahoma", 20.0!, System.Drawing.FontStyle.Bold)
        Me.lbl_rojos_dtl.Appearance.Options.UseFont = True
        Me.lbl_rojos_dtl.Appearance.Options.UseTextOptions = True
        Me.lbl_rojos_dtl.Appearance.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Top
        Me.lbl_rojos_dtl.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None
        Me.lbl_rojos_dtl.Location = New System.Drawing.Point(15, 495)
        Me.lbl_rojos_dtl.Name = "lbl_rojos_dtl"
        Me.lbl_rojos_dtl.Size = New System.Drawing.Size(610, 42)
        Me.lbl_rojos_dtl.TabIndex = 42
        Me.lbl_rojos_dtl.Text = "Contramedidas incumplimiento produccion:"
        '
        'lbl_rojos
        '
        Me.lbl_rojos.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom), System.Windows.Forms.AnchorStyles)
        Me.lbl_rojos.Appearance.Font = New System.Drawing.Font("Tahoma", 28.0!, System.Drawing.FontStyle.Bold)
        Me.lbl_rojos.Appearance.ForeColor = System.Drawing.Color.Black
        Me.lbl_rojos.Appearance.Options.UseFont = True
        Me.lbl_rojos.Appearance.Options.UseForeColor = True
        Me.lbl_rojos.Appearance.Options.UseTextOptions = True
        Me.lbl_rojos.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center
        Me.lbl_rojos.Appearance.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Top
        Me.lbl_rojos.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None
        Me.lbl_rojos.Location = New System.Drawing.Point(715, 485)
        Me.lbl_rojos.Name = "lbl_rojos"
        Me.lbl_rojos.Size = New System.Drawing.Size(80, 40)
        Me.lbl_rojos.TabIndex = 41
        Me.lbl_rojos.Text = "0"
        '
        'btn_Actualizar
        '
        Me.btn_Actualizar.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.btn_Actualizar.Image = CType(resources.GetObject("btn_Actualizar.Image"), System.Drawing.Image)
        Me.btn_Actualizar.Location = New System.Drawing.Point(838, 57)
        Me.btn_Actualizar.Name = "btn_Actualizar"
        Me.btn_Actualizar.Size = New System.Drawing.Size(42, 38)
        Me.btn_Actualizar.TabIndex = 40
        '
        'SimpleButton1
        '
        Me.SimpleButton1.Appearance.Font = New System.Drawing.Font("Tahoma", 16.25!)
        Me.SimpleButton1.Appearance.Options.UseFont = True
        Me.SimpleButton1.Image = CType(resources.GetObject("SimpleButton1.Image"), System.Drawing.Image)
        Me.SimpleButton1.Location = New System.Drawing.Point(625, 614)
        Me.SimpleButton1.Name = "SimpleButton1"
        Me.SimpleButton1.Size = New System.Drawing.Size(251, 44)
        Me.SimpleButton1.TabIndex = 6
        Me.SimpleButton1.Text = "Desbloquear linea"
        '
        'te_pass
        '
        Me.te_pass.Location = New System.Drawing.Point(459, 626)
        Me.te_pass.Name = "te_pass"
        Me.te_pass.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.te_pass.Properties.Appearance.Options.UseFont = True
        Me.te_pass.Properties.PasswordChar = Global.Microsoft.VisualBasic.ChrW(42)
        Me.te_pass.Size = New System.Drawing.Size(160, 29)
        Me.te_pass.TabIndex = 43
        Me.te_pass.ToolTip = "Clave IS"
        Me.te_pass.Visible = False
        '
        'lbl_descAnalisis
        '
        Me.lbl_descAnalisis.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom), System.Windows.Forms.AnchorStyles)
        Me.lbl_descAnalisis.Appearance.Font = New System.Drawing.Font("Tahoma", 20.0!, System.Drawing.FontStyle.Bold)
        Me.lbl_descAnalisis.Appearance.Options.UseFont = True
        Me.lbl_descAnalisis.Appearance.Options.UseTextOptions = True
        Me.lbl_descAnalisis.Appearance.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Top
        Me.lbl_descAnalisis.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None
        Me.lbl_descAnalisis.Location = New System.Drawing.Point(15, 543)
        Me.lbl_descAnalisis.Name = "lbl_descAnalisis"
        Me.lbl_descAnalisis.Size = New System.Drawing.Size(694, 42)
        Me.lbl_descAnalisis.TabIndex = 45
        Me.lbl_descAnalisis.Text = "Analisis de incumplimiento Tiempo Muerto/IPD:"
        '
        'lbl_analisisPend
        '
        Me.lbl_analisisPend.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom), System.Windows.Forms.AnchorStyles)
        Me.lbl_analisisPend.Appearance.Font = New System.Drawing.Font("Tahoma", 28.0!, System.Drawing.FontStyle.Bold)
        Me.lbl_analisisPend.Appearance.ForeColor = System.Drawing.Color.Black
        Me.lbl_analisisPend.Appearance.Options.UseFont = True
        Me.lbl_analisisPend.Appearance.Options.UseForeColor = True
        Me.lbl_analisisPend.Appearance.Options.UseTextOptions = True
        Me.lbl_analisisPend.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center
        Me.lbl_analisisPend.Appearance.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Top
        Me.lbl_analisisPend.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None
        Me.lbl_analisisPend.Location = New System.Drawing.Point(715, 533)
        Me.lbl_analisisPend.Name = "lbl_analisisPend"
        Me.lbl_analisisPend.Size = New System.Drawing.Size(80, 40)
        Me.lbl_analisisPend.TabIndex = 44
        Me.lbl_analisisPend.Text = "0"
        '
        'aaids_monitor_unlock_line
        '
        Me.Appearance.BackColor = System.Drawing.SystemColors.Info
        Me.Appearance.Options.UseBackColor = True
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(890, 670)
        Me.Controls.Add(Me.lbl_descAnalisis)
        Me.Controls.Add(Me.lbl_analisisPend)
        Me.Controls.Add(Me.te_pass)
        Me.Controls.Add(Me.lbl_rojos_dtl)
        Me.Controls.Add(Me.lbl_rojos)
        Me.Controls.Add(Me.LabelControl9)
        Me.Controls.Add(Me.LabelControl8)
        Me.Controls.Add(Me.lbl_ttlTarjetas)
        Me.Controls.Add(Me.lbl_encintes)
        Me.Controls.Add(Me.lbl_cheklist)
        Me.Controls.Add(Me.lbl_inserciones)
        Me.Controls.Add(Me.LabelControl7)
        Me.Controls.Add(Me.lbl_tarjetas)
        Me.Controls.Add(Me.LabelControl6)
        Me.Controls.Add(Me.lbl_Tiempos)
        Me.Controls.Add(Me.LabelControl4)
        Me.Controls.Add(Me.lbl_pts_Cambio)
        Me.Controls.Add(Me.lbl_dfct)
        Me.Controls.Add(Me.LabelControl2)
        Me.Controls.Add(Me.LabelControl1)
        Me.Controls.Add(Me.btn_Actualizar)
        Me.Controls.Add(Me.lbl_Fecha)
        Me.Controls.Add(Me.LBL_BLOQ)
        Me.Controls.Add(Me.SimpleButton2)
        Me.Controls.Add(Me.lu_linea)
        Me.Controls.Add(Me.LabelControl5)
        Me.Controls.Add(Me.SimpleButton1)
        Me.Controls.Add(Me.LabelControl_titulo)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "aaids_monitor_unlock_line"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "AAIDS - Desbloquear linea"
        CType(Me.lu_linea.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.te_pass.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents LabelControl_titulo As DevExpress.XtraEditors.LabelControl
    Friend WithEvents LabelControl1 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents LabelControl2 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents lbl_dfct As DevExpress.XtraEditors.LabelControl
    Friend WithEvents lbl_pts_Cambio As DevExpress.XtraEditors.LabelControl
    Friend WithEvents SimpleButton1 As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents LabelControl5 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents lu_linea As DevExpress.XtraEditors.LookUpEdit
    Friend WithEvents SimpleButton2 As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents LBL_BLOQ As DevExpress.XtraEditors.LabelControl
    Friend WithEvents lbl_Tiempos As DevExpress.XtraEditors.LabelControl
    Friend WithEvents LabelControl4 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents lbl_Fecha As DevExpress.XtraEditors.LabelControl
    Friend WithEvents lbl_tarjetas As DevExpress.XtraEditors.LabelControl
    Friend WithEvents LabelControl6 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents lbl_cheklist As DevExpress.XtraEditors.LabelControl
    Friend WithEvents LabelControl7 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents lbl_ttlTarjetas As DevExpress.XtraEditors.LabelControl
    Friend WithEvents lbl_inserciones As DevExpress.XtraEditors.LabelControl
    Friend WithEvents LabelControl8 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents lbl_encintes As DevExpress.XtraEditors.LabelControl
    Friend WithEvents LabelControl9 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents btn_Actualizar As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents lbl_rojos_dtl As DevExpress.XtraEditors.LabelControl
    Friend WithEvents lbl_rojos As DevExpress.XtraEditors.LabelControl
    Friend WithEvents te_pass As DevExpress.XtraEditors.TextEdit
    Friend WithEvents lbl_descAnalisis As DevExpress.XtraEditors.LabelControl
    Friend WithEvents lbl_analisisPend As DevExpress.XtraEditors.LabelControl
End Class
