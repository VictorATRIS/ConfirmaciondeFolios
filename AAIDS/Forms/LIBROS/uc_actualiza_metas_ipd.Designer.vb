<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class uc_actualiza_metas_ipd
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
        Me.btn_carga = New DevExpress.XtraEditors.SimpleButton
        Me.LabelControl1 = New DevExpress.XtraEditors.LabelControl
        Me.LabelControl2 = New DevExpress.XtraEditors.LabelControl
        Me.Txt_pwd = New System.Windows.Forms.TextBox
        Me.XtraTabControl1 = New DevExpress.XtraTab.XtraTabControl
        Me.XtraTabPage1 = New DevExpress.XtraTab.XtraTabPage
        Me.gc_metas = New DevExpress.XtraGrid.GridControl
        Me.gv_metas = New DevExpress.XtraGrid.Views.Grid.GridView
        Me.GridView4 = New DevExpress.XtraGrid.Views.Grid.GridView
        Me.GridView5 = New DevExpress.XtraGrid.Views.Grid.GridView
        Me.GridView1 = New DevExpress.XtraGrid.Views.Grid.GridView
        Me.XtraTabPage2 = New DevExpress.XtraTab.XtraTabPage
        Me.cb_turno = New DevExpress.XtraEditors.ComboBoxEdit
        Me.LabelControl11 = New DevExpress.XtraEditors.LabelControl
        Me.cb_linea = New DevExpress.XtraEditors.ComboBoxEdit
        Me.chk_sem5 = New System.Windows.Forms.CheckBox
        Me.LabelControl10 = New DevExpress.XtraEditors.LabelControl
        Me.txt_sem3 = New DevExpress.XtraEditors.TextEdit
        Me.btn_registrar = New DevExpress.XtraEditors.SimpleButton
        Me.LabelControl9 = New DevExpress.XtraEditors.LabelControl
        Me.LabelControl7 = New DevExpress.XtraEditors.LabelControl
        Me.txt_totMes = New DevExpress.XtraEditors.TextEdit
        Me.LabelControl6 = New DevExpress.XtraEditors.LabelControl
        Me.txt_sem5 = New DevExpress.XtraEditors.TextEdit
        Me.LabelControl5 = New DevExpress.XtraEditors.LabelControl
        Me.txt_sem4 = New DevExpress.XtraEditors.TextEdit
        Me.LabelControl4 = New DevExpress.XtraEditors.LabelControl
        Me.txt_sem2 = New DevExpress.XtraEditors.TextEdit
        Me.dtp_mes = New DevExpress.XtraEditors.DateEdit
        Me.LabelControl3 = New DevExpress.XtraEditors.LabelControl
        Me.txt_sem1 = New DevExpress.XtraEditors.TextEdit
        Me.LabelControl8 = New DevExpress.XtraEditors.LabelControl
        Me.XtraTabPage3 = New DevExpress.XtraTab.XtraTabPage
        Me.DataGridView1 = New System.Windows.Forms.DataGridView
        Me.gpc_abnormal = New DevExpress.XtraEditors.GroupControl
        CType(Me.XtraTabControl1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.XtraTabControl1.SuspendLayout()
        Me.XtraTabPage1.SuspendLayout()
        CType(Me.gc_metas, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.gv_metas, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.GridView4, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.GridView5, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.GridView1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.XtraTabPage2.SuspendLayout()
        CType(Me.cb_turno.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.cb_linea.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txt_sem3.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txt_totMes.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txt_sem5.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txt_sem4.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txt_sem2.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dtp_mes.Properties.VistaTimeProperties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dtp_mes.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txt_sem1.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.XtraTabPage3.SuspendLayout()
        CType(Me.DataGridView1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.gpc_abnormal, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.gpc_abnormal.SuspendLayout()
        Me.SuspendLayout()
        '
        'btn_carga
        '
        Me.btn_carga.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.btn_carga.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btn_carga.Appearance.Options.UseFont = True
        Me.btn_carga.Enabled = False
        Me.btn_carga.Location = New System.Drawing.Point(730, 23)
        Me.btn_carga.Name = "btn_carga"
        Me.btn_carga.Size = New System.Drawing.Size(123, 30)
        Me.btn_carga.TabIndex = 121
        Me.btn_carga.Text = "Cargar Archivo"
        '
        'LabelControl1
        '
        Me.LabelControl1.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.LabelControl1.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl1.Appearance.Options.UseFont = True
        Me.LabelControl1.Location = New System.Drawing.Point(116, 29)
        Me.LabelControl1.Name = "LabelControl1"
        Me.LabelControl1.Size = New System.Drawing.Size(53, 16)
        Me.LabelControl1.TabIndex = 140
        Me.LabelControl1.Text = "Usuario:"
        '
        'LabelControl2
        '
        Me.LabelControl2.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.LabelControl2.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl2.Appearance.Options.UseFont = True
        Me.LabelControl2.Location = New System.Drawing.Point(281, 29)
        Me.LabelControl2.Name = "LabelControl2"
        Me.LabelControl2.Size = New System.Drawing.Size(0, 16)
        Me.LabelControl2.TabIndex = 142
        '
        'Txt_pwd
        '
        Me.Txt_pwd.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.Txt_pwd.Font = New System.Drawing.Font("Tahoma", 13.0!)
        Me.Txt_pwd.Location = New System.Drawing.Point(177, 23)
        Me.Txt_pwd.Name = "Txt_pwd"
        Me.Txt_pwd.Size = New System.Drawing.Size(98, 28)
        Me.Txt_pwd.TabIndex = 143
        Me.Txt_pwd.UseSystemPasswordChar = True
        '
        'XtraTabControl1
        '
        Me.XtraTabControl1.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
                    Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.XtraTabControl1.Enabled = False
        Me.XtraTabControl1.Location = New System.Drawing.Point(0, 56)
        Me.XtraTabControl1.Name = "XtraTabControl1"
        Me.XtraTabControl1.SelectedTabPage = Me.XtraTabPage1
        Me.XtraTabControl1.Size = New System.Drawing.Size(968, 596)
        Me.XtraTabControl1.TabIndex = 144
        Me.XtraTabControl1.TabPages.AddRange(New DevExpress.XtraTab.XtraTabPage() {Me.XtraTabPage1, Me.XtraTabPage2, Me.XtraTabPage3})
        '
        'XtraTabPage1
        '
        Me.XtraTabPage1.Controls.Add(Me.gc_metas)
        Me.XtraTabPage1.Name = "XtraTabPage1"
        Me.XtraTabPage1.Size = New System.Drawing.Size(959, 565)
        Me.XtraTabPage1.Text = "Metas"
        '
        'gc_metas
        '
        Me.gc_metas.Dock = System.Windows.Forms.DockStyle.Fill
        Me.gc_metas.Location = New System.Drawing.Point(0, 0)
        Me.gc_metas.MainView = Me.gv_metas
        Me.gc_metas.Name = "gc_metas"
        Me.gc_metas.Size = New System.Drawing.Size(959, 565)
        Me.gc_metas.TabIndex = 123
        Me.gc_metas.ViewCollection.AddRange(New DevExpress.XtraGrid.Views.Base.BaseView() {Me.gv_metas, Me.GridView4, Me.GridView5, Me.GridView1})
        '
        'gv_metas
        '
        Me.gv_metas.GridControl = Me.gc_metas
        Me.gv_metas.Name = "gv_metas"
        Me.gv_metas.OptionsBehavior.Editable = False
        Me.gv_metas.OptionsCustomization.AllowGroup = False
        Me.gv_metas.OptionsSelection.MultiSelect = True
        Me.gv_metas.OptionsView.ShowAutoFilterRow = True
        Me.gv_metas.OptionsView.ShowGroupPanel = False
        '
        'GridView4
        '
        Me.GridView4.GridControl = Me.gc_metas
        Me.GridView4.Name = "GridView4"
        '
        'GridView5
        '
        Me.GridView5.GridControl = Me.gc_metas
        Me.GridView5.Name = "GridView5"
        '
        'GridView1
        '
        Me.GridView1.GridControl = Me.gc_metas
        Me.GridView1.Name = "GridView1"
        '
        'XtraTabPage2
        '
        Me.XtraTabPage2.Controls.Add(Me.cb_turno)
        Me.XtraTabPage2.Controls.Add(Me.LabelControl11)
        Me.XtraTabPage2.Controls.Add(Me.cb_linea)
        Me.XtraTabPage2.Controls.Add(Me.chk_sem5)
        Me.XtraTabPage2.Controls.Add(Me.LabelControl10)
        Me.XtraTabPage2.Controls.Add(Me.txt_sem3)
        Me.XtraTabPage2.Controls.Add(Me.btn_registrar)
        Me.XtraTabPage2.Controls.Add(Me.LabelControl9)
        Me.XtraTabPage2.Controls.Add(Me.LabelControl7)
        Me.XtraTabPage2.Controls.Add(Me.txt_totMes)
        Me.XtraTabPage2.Controls.Add(Me.LabelControl6)
        Me.XtraTabPage2.Controls.Add(Me.txt_sem5)
        Me.XtraTabPage2.Controls.Add(Me.LabelControl5)
        Me.XtraTabPage2.Controls.Add(Me.txt_sem4)
        Me.XtraTabPage2.Controls.Add(Me.LabelControl4)
        Me.XtraTabPage2.Controls.Add(Me.txt_sem2)
        Me.XtraTabPage2.Controls.Add(Me.dtp_mes)
        Me.XtraTabPage2.Controls.Add(Me.LabelControl3)
        Me.XtraTabPage2.Controls.Add(Me.txt_sem1)
        Me.XtraTabPage2.Controls.Add(Me.LabelControl8)
        Me.XtraTabPage2.Name = "XtraTabPage2"
        Me.XtraTabPage2.Size = New System.Drawing.Size(959, 565)
        Me.XtraTabPage2.Text = "Registro manual"
        '
        'cb_turno
        '
        Me.cb_turno.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.cb_turno.EditValue = ""
        Me.cb_turno.Location = New System.Drawing.Point(90, 223)
        Me.cb_turno.Name = "cb_turno"
        Me.cb_turno.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cb_turno.Properties.Appearance.Options.UseFont = True
        Me.cb_turno.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.cb_turno.Properties.Items.AddRange(New Object() {"1", "2"})
        Me.cb_turno.Size = New System.Drawing.Size(78, 25)
        Me.cb_turno.TabIndex = 148
        '
        'LabelControl11
        '
        Me.LabelControl11.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.LabelControl11.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl11.Appearance.Options.UseFont = True
        Me.LabelControl11.Location = New System.Drawing.Point(42, 228)
        Me.LabelControl11.Name = "LabelControl11"
        Me.LabelControl11.Size = New System.Drawing.Size(42, 16)
        Me.LabelControl11.TabIndex = 147
        Me.LabelControl11.Text = "Turno:"
        '
        'cb_linea
        '
        Me.cb_linea.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.cb_linea.EditValue = ""
        Me.cb_linea.Location = New System.Drawing.Point(89, 184)
        Me.cb_linea.Name = "cb_linea"
        Me.cb_linea.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cb_linea.Properties.Appearance.Options.UseFont = True
        Me.cb_linea.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.cb_linea.Size = New System.Drawing.Size(141, 25)
        Me.cb_linea.TabIndex = 139
        '
        'chk_sem5
        '
        Me.chk_sem5.AutoSize = True
        Me.chk_sem5.Location = New System.Drawing.Point(603, 105)
        Me.chk_sem5.Name = "chk_sem5"
        Me.chk_sem5.Size = New System.Drawing.Size(113, 17)
        Me.chk_sem5.TabIndex = 135
        Me.chk_sem5.Text = "¿Aplica semana 5?"
        Me.chk_sem5.UseVisualStyleBackColor = True
        '
        'LabelControl10
        '
        Me.LabelControl10.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.LabelControl10.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl10.Appearance.Options.UseFont = True
        Me.LabelControl10.Location = New System.Drawing.Point(288, 232)
        Me.LabelControl10.Name = "LabelControl10"
        Me.LabelControl10.Size = New System.Drawing.Size(64, 16)
        Me.LabelControl10.TabIndex = 133
        Me.LabelControl10.Text = "Semana3:"
        '
        'txt_sem3
        '
        Me.txt_sem3.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.txt_sem3.Location = New System.Drawing.Point(358, 226)
        Me.txt_sem3.Name = "txt_sem3"
        Me.txt_sem3.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 12.25!)
        Me.txt_sem3.Properties.Appearance.Options.UseFont = True
        Me.txt_sem3.Properties.MaxLength = 50
        Me.txt_sem3.Size = New System.Drawing.Size(141, 26)
        Me.txt_sem3.TabIndex = 134
        '
        'btn_registrar
        '
        Me.btn_registrar.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.btn_registrar.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btn_registrar.Appearance.Options.UseFont = True
        Me.btn_registrar.Location = New System.Drawing.Point(623, 299)
        Me.btn_registrar.Name = "btn_registrar"
        Me.btn_registrar.Size = New System.Drawing.Size(123, 30)
        Me.btn_registrar.TabIndex = 132
        Me.btn_registrar.Text = "Registrar"
        '
        'LabelControl9
        '
        Me.LabelControl9.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.LabelControl9.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl9.Appearance.Options.UseFont = True
        Me.LabelControl9.Location = New System.Drawing.Point(44, 188)
        Me.LabelControl9.Name = "LabelControl9"
        Me.LabelControl9.Size = New System.Drawing.Size(39, 16)
        Me.LabelControl9.TabIndex = 130
        Me.LabelControl9.Text = "Linea:"
        '
        'LabelControl7
        '
        Me.LabelControl7.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.LabelControl7.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl7.Appearance.Options.UseFont = True
        Me.LabelControl7.Location = New System.Drawing.Point(531, 232)
        Me.LabelControl7.Name = "LabelControl7"
        Me.LabelControl7.Size = New System.Drawing.Size(67, 16)
        Me.LabelControl7.TabIndex = 128
        Me.LabelControl7.Text = "Total Mes:"
        '
        'txt_totMes
        '
        Me.txt_totMes.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.txt_totMes.Location = New System.Drawing.Point(605, 226)
        Me.txt_totMes.Name = "txt_totMes"
        Me.txt_totMes.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 12.25!)
        Me.txt_totMes.Properties.Appearance.Options.UseFont = True
        Me.txt_totMes.Properties.MaxLength = 50
        Me.txt_totMes.Size = New System.Drawing.Size(141, 26)
        Me.txt_totMes.TabIndex = 129
        '
        'LabelControl6
        '
        Me.LabelControl6.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.LabelControl6.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl6.Appearance.Options.UseFont = True
        Me.LabelControl6.Location = New System.Drawing.Point(535, 188)
        Me.LabelControl6.Name = "LabelControl6"
        Me.LabelControl6.Size = New System.Drawing.Size(64, 16)
        Me.LabelControl6.TabIndex = 126
        Me.LabelControl6.Text = "Semana5:"
        '
        'txt_sem5
        '
        Me.txt_sem5.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.txt_sem5.Enabled = False
        Me.txt_sem5.Location = New System.Drawing.Point(605, 178)
        Me.txt_sem5.Name = "txt_sem5"
        Me.txt_sem5.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 12.25!)
        Me.txt_sem5.Properties.Appearance.Options.UseFont = True
        Me.txt_sem5.Properties.MaxLength = 50
        Me.txt_sem5.Size = New System.Drawing.Size(141, 26)
        Me.txt_sem5.TabIndex = 127
        '
        'LabelControl5
        '
        Me.LabelControl5.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.LabelControl5.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl5.Appearance.Options.UseFont = True
        Me.LabelControl5.Location = New System.Drawing.Point(535, 148)
        Me.LabelControl5.Name = "LabelControl5"
        Me.LabelControl5.Size = New System.Drawing.Size(64, 16)
        Me.LabelControl5.TabIndex = 124
        Me.LabelControl5.Text = "Semana4:"
        '
        'txt_sem4
        '
        Me.txt_sem4.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.txt_sem4.Location = New System.Drawing.Point(605, 142)
        Me.txt_sem4.Name = "txt_sem4"
        Me.txt_sem4.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 12.25!)
        Me.txt_sem4.Properties.Appearance.Options.UseFont = True
        Me.txt_sem4.Properties.MaxLength = 50
        Me.txt_sem4.Size = New System.Drawing.Size(141, 26)
        Me.txt_sem4.TabIndex = 125
        '
        'LabelControl4
        '
        Me.LabelControl4.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.LabelControl4.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl4.Appearance.Options.UseFont = True
        Me.LabelControl4.Location = New System.Drawing.Point(288, 188)
        Me.LabelControl4.Name = "LabelControl4"
        Me.LabelControl4.Size = New System.Drawing.Size(64, 16)
        Me.LabelControl4.TabIndex = 122
        Me.LabelControl4.Text = "Semana2:"
        '
        'txt_sem2
        '
        Me.txt_sem2.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.txt_sem2.Location = New System.Drawing.Point(358, 184)
        Me.txt_sem2.Name = "txt_sem2"
        Me.txt_sem2.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 12.25!)
        Me.txt_sem2.Properties.Appearance.Options.UseFont = True
        Me.txt_sem2.Properties.MaxLength = 50
        Me.txt_sem2.Size = New System.Drawing.Size(141, 26)
        Me.txt_sem2.TabIndex = 123
        '
        'dtp_mes
        '
        Me.dtp_mes.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.dtp_mes.EditValue = Nothing
        Me.dtp_mes.Location = New System.Drawing.Point(89, 143)
        Me.dtp_mes.Name = "dtp_mes"
        Me.dtp_mes.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 11.0!)
        Me.dtp_mes.Properties.Appearance.Options.UseFont = True
        Me.dtp_mes.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.dtp_mes.Properties.Mask.EditMask = "G"
        Me.dtp_mes.Properties.VistaTimeProperties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton})
        Me.dtp_mes.Size = New System.Drawing.Size(141, 24)
        Me.dtp_mes.TabIndex = 120
        '
        'LabelControl3
        '
        Me.LabelControl3.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.LabelControl3.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl3.Appearance.Options.UseFont = True
        Me.LabelControl3.Location = New System.Drawing.Point(288, 148)
        Me.LabelControl3.Name = "LabelControl3"
        Me.LabelControl3.Size = New System.Drawing.Size(64, 16)
        Me.LabelControl3.TabIndex = 119
        Me.LabelControl3.Text = "Semana1:"
        '
        'txt_sem1
        '
        Me.txt_sem1.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.txt_sem1.Location = New System.Drawing.Point(358, 142)
        Me.txt_sem1.Name = "txt_sem1"
        Me.txt_sem1.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 12.25!)
        Me.txt_sem1.Properties.Appearance.Options.UseFont = True
        Me.txt_sem1.Properties.MaxLength = 50
        Me.txt_sem1.Size = New System.Drawing.Size(141, 26)
        Me.txt_sem1.TabIndex = 121
        '
        'LabelControl8
        '
        Me.LabelControl8.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.LabelControl8.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl8.Appearance.Options.UseFont = True
        Me.LabelControl8.Location = New System.Drawing.Point(52, 148)
        Me.LabelControl8.Name = "LabelControl8"
        Me.LabelControl8.Size = New System.Drawing.Size(31, 16)
        Me.LabelControl8.TabIndex = 118
        Me.LabelControl8.Text = "Mes:"
        '
        'XtraTabPage3
        '
        Me.XtraTabPage3.Controls.Add(Me.DataGridView1)
        Me.XtraTabPage3.Name = "XtraTabPage3"
        Me.XtraTabPage3.Size = New System.Drawing.Size(959, 565)
        Me.XtraTabPage3.Text = "Cargar metas"
        '
        'DataGridView1
        '
        Me.DataGridView1.ClipboardCopyMode = System.Windows.Forms.DataGridViewClipboardCopyMode.EnableWithoutHeaderText
        Me.DataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.DataGridView1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.DataGridView1.Location = New System.Drawing.Point(0, 0)
        Me.DataGridView1.Name = "DataGridView1"
        Me.DataGridView1.Size = New System.Drawing.Size(959, 565)
        Me.DataGridView1.TabIndex = 0
        '
        'gpc_abnormal
        '
        Me.gpc_abnormal.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
                    Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.gpc_abnormal.Controls.Add(Me.XtraTabControl1)
        Me.gpc_abnormal.Controls.Add(Me.Txt_pwd)
        Me.gpc_abnormal.Controls.Add(Me.LabelControl2)
        Me.gpc_abnormal.Controls.Add(Me.LabelControl1)
        Me.gpc_abnormal.Controls.Add(Me.btn_carga)
        Me.gpc_abnormal.Location = New System.Drawing.Point(32, 0)
        Me.gpc_abnormal.Name = "gpc_abnormal"
        Me.gpc_abnormal.Size = New System.Drawing.Size(968, 652)
        Me.gpc_abnormal.TabIndex = 16
        Me.gpc_abnormal.Text = "Registro metas IPD"
        '
        'uc_actualiza_metas_ipd
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.Controls.Add(Me.gpc_abnormal)
        Me.Name = "uc_actualiza_metas_ipd"
        Me.Size = New System.Drawing.Size(1034, 655)
        CType(Me.XtraTabControl1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.XtraTabControl1.ResumeLayout(False)
        Me.XtraTabPage1.ResumeLayout(False)
        CType(Me.gc_metas, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.gv_metas, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.GridView4, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.GridView5, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.GridView1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.XtraTabPage2.ResumeLayout(False)
        Me.XtraTabPage2.PerformLayout()
        CType(Me.cb_turno.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.cb_linea.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txt_sem3.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txt_totMes.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txt_sem5.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txt_sem4.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txt_sem2.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dtp_mes.Properties.VistaTimeProperties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dtp_mes.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txt_sem1.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        Me.XtraTabPage3.ResumeLayout(False)
        CType(Me.DataGridView1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.gpc_abnormal, System.ComponentModel.ISupportInitialize).EndInit()
        Me.gpc_abnormal.ResumeLayout(False)
        Me.gpc_abnormal.PerformLayout()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents btn_carga As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents LabelControl1 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents LabelControl2 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents Txt_pwd As System.Windows.Forms.TextBox
    Friend WithEvents XtraTabControl1 As DevExpress.XtraTab.XtraTabControl
    Friend WithEvents XtraTabPage1 As DevExpress.XtraTab.XtraTabPage
    Friend WithEvents gc_metas As DevExpress.XtraGrid.GridControl
    Friend WithEvents gv_metas As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents GridView4 As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents GridView5 As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents XtraTabPage2 As DevExpress.XtraTab.XtraTabPage
    Friend WithEvents cb_turno As DevExpress.XtraEditors.ComboBoxEdit
    Friend WithEvents LabelControl11 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents cb_linea As DevExpress.XtraEditors.ComboBoxEdit
    Friend WithEvents chk_sem5 As System.Windows.Forms.CheckBox
    Friend WithEvents LabelControl10 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents txt_sem3 As DevExpress.XtraEditors.TextEdit
    Friend WithEvents btn_registrar As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents LabelControl9 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents LabelControl7 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents txt_totMes As DevExpress.XtraEditors.TextEdit
    Friend WithEvents LabelControl6 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents txt_sem5 As DevExpress.XtraEditors.TextEdit
    Friend WithEvents LabelControl5 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents txt_sem4 As DevExpress.XtraEditors.TextEdit
    Friend WithEvents LabelControl4 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents txt_sem2 As DevExpress.XtraEditors.TextEdit
    Friend WithEvents dtp_mes As DevExpress.XtraEditors.DateEdit
    Friend WithEvents LabelControl3 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents txt_sem1 As DevExpress.XtraEditors.TextEdit
    Friend WithEvents LabelControl8 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents GridView1 As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents gpc_abnormal As DevExpress.XtraEditors.GroupControl
    Friend WithEvents XtraTabPage3 As DevExpress.XtraTab.XtraTabPage
    Friend WithEvents DataGridView1 As System.Windows.Forms.DataGridView

End Class
