<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class aaids_monitor_skill_practices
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
        Me.lu_practica = New DevExpress.XtraEditors.LookUpEdit
        Me.LabelControl20 = New DevExpress.XtraEditors.LabelControl
        Me.LabelControl1 = New DevExpress.XtraEditors.LabelControl
        Me.LabelControl2 = New DevExpress.XtraEditors.LabelControl
        Me.lbl_turno = New DevExpress.XtraEditors.LabelControl
        Me.lbl_fecha = New DevExpress.XtraEditors.LabelControl
        Me.gc_rpt = New DevExpress.XtraGrid.GridControl
        Me.ContextMenuStrip1 = New System.Windows.Forms.ContextMenuStrip(Me.components)
        Me.RegistroEspecialToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem
        Me.gv_rpt = New DevExpress.XtraGrid.Views.Grid.GridView
        Me.te_reloj = New System.Windows.Forms.TextBox
        Me.LabelControl3 = New DevExpress.XtraEditors.LabelControl
        Me.lbl_frecuencia = New DevExpress.XtraEditors.LabelControl
        Me.XtraTabControl1 = New DevExpress.XtraTab.XtraTabControl
        Me.XtraTabPage2 = New DevExpress.XtraTab.XtraTabPage
        Me.lbl_dft = New DevExpress.XtraEditors.LabelControl
        Me.te_dft = New System.Windows.Forms.TextBox
        Me.LabelControl7 = New DevExpress.XtraEditors.LabelControl
        Me.XtraTabPage1 = New DevExpress.XtraTab.XtraTabPage
        Me.chk_listado = New DevExpress.XtraEditors.CheckEdit
        Me.btn_export = New DevExpress.XtraEditors.SimpleButton
        Me.cb_turno = New DevExpress.XtraEditors.ComboBoxEdit
        Me.de_fecha = New DevExpress.XtraEditors.DateEdit
        Me.btn_consulta = New DevExpress.XtraEditors.SimpleButton
        Me.gc_cons = New DevExpress.XtraGrid.GridControl
        Me.gv_cons = New DevExpress.XtraGrid.Views.Grid.GridView
        Me.LabelControl6 = New DevExpress.XtraEditors.LabelControl
        Me.LabelControl5 = New DevExpress.XtraEditors.LabelControl
        Me.LabelControl4 = New DevExpress.XtraEditors.LabelControl
        Me.lu_cPractica = New DevExpress.XtraEditors.LookUpEdit
        CType(Me.lu_practica.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.gc_rpt, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.ContextMenuStrip1.SuspendLayout()
        CType(Me.gv_rpt, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.XtraTabControl1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.XtraTabControl1.SuspendLayout()
        Me.XtraTabPage2.SuspendLayout()
        Me.XtraTabPage1.SuspendLayout()
        CType(Me.chk_listado.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.cb_turno.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.de_fecha.Properties.VistaTimeProperties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.de_fecha.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.gc_cons, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.gv_cons, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.lu_cPractica.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'lu_practica
        '
        Me.lu_practica.Location = New System.Drawing.Point(133, 1)
        Me.lu_practica.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.lu_practica.Name = "lu_practica"
        Me.lu_practica.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 14.25!)
        Me.lu_practica.Properties.Appearance.Options.UseFont = True
        Me.lu_practica.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.lu_practica.Properties.NullText = ""
        Me.lu_practica.Size = New System.Drawing.Size(389, 29)
        Me.lu_practica.TabIndex = 41
        '
        'LabelControl20
        '
        Me.LabelControl20.Appearance.Font = New System.Drawing.Font("Tahoma", 14.25!)
        Me.LabelControl20.Appearance.Options.UseFont = True
        Me.LabelControl20.Location = New System.Drawing.Point(4, 4)
        Me.LabelControl20.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.LabelControl20.Name = "LabelControl20"
        Me.LabelControl20.Size = New System.Drawing.Size(72, 23)
        Me.LabelControl20.TabIndex = 40
        Me.LabelControl20.Text = "Practica:"
        '
        'LabelControl1
        '
        Me.LabelControl1.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.LabelControl1.Appearance.Font = New System.Drawing.Font("Tahoma", 14.25!)
        Me.LabelControl1.Appearance.Options.UseFont = True
        Me.LabelControl1.Location = New System.Drawing.Point(986, 11)
        Me.LabelControl1.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.LabelControl1.Name = "LabelControl1"
        Me.LabelControl1.Size = New System.Drawing.Size(57, 23)
        Me.LabelControl1.TabIndex = 45
        Me.LabelControl1.Text = "Fecha:"
        '
        'LabelControl2
        '
        Me.LabelControl2.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.LabelControl2.Appearance.Font = New System.Drawing.Font("Tahoma", 14.25!)
        Me.LabelControl2.Appearance.Options.UseFont = True
        Me.LabelControl2.Location = New System.Drawing.Point(986, 43)
        Me.LabelControl2.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.LabelControl2.Name = "LabelControl2"
        Me.LabelControl2.Size = New System.Drawing.Size(57, 23)
        Me.LabelControl2.TabIndex = 46
        Me.LabelControl2.Text = "Turno:"
        '
        'lbl_turno
        '
        Me.lbl_turno.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lbl_turno.Appearance.Font = New System.Drawing.Font("Tahoma", 17.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbl_turno.Appearance.Options.UseFont = True
        Me.lbl_turno.Location = New System.Drawing.Point(1049, 39)
        Me.lbl_turno.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.lbl_turno.Name = "lbl_turno"
        Me.lbl_turno.Size = New System.Drawing.Size(142, 28)
        Me.lbl_turno.TabIndex = 48
        Me.lbl_turno.Text = "Descripcion:"
        '
        'lbl_fecha
        '
        Me.lbl_fecha.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lbl_fecha.Appearance.Font = New System.Drawing.Font("Tahoma", 17.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbl_fecha.Appearance.Options.UseFont = True
        Me.lbl_fecha.Location = New System.Drawing.Point(1049, 7)
        Me.lbl_fecha.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.lbl_fecha.Name = "lbl_fecha"
        Me.lbl_fecha.Size = New System.Drawing.Size(142, 28)
        Me.lbl_fecha.TabIndex = 47
        Me.lbl_fecha.Text = "Descripcion:"
        '
        'gc_rpt
        '
        Me.gc_rpt.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
                    Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.gc_rpt.ContextMenuStrip = Me.ContextMenuStrip1
        Me.gc_rpt.Location = New System.Drawing.Point(3, 75)
        Me.gc_rpt.MainView = Me.gv_rpt
        Me.gc_rpt.Name = "gc_rpt"
        Me.gc_rpt.Size = New System.Drawing.Size(1219, 565)
        Me.gc_rpt.TabIndex = 49
        Me.gc_rpt.ViewCollection.AddRange(New DevExpress.XtraGrid.Views.Base.BaseView() {Me.gv_rpt})
        '
        'ContextMenuStrip1
        '
        Me.ContextMenuStrip1.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.RegistroEspecialToolStripMenuItem})
        Me.ContextMenuStrip1.Name = "ContextMenuStrip1"
        Me.ContextMenuStrip1.Size = New System.Drawing.Size(163, 26)
        '
        'RegistroEspecialToolStripMenuItem
        '
        Me.RegistroEspecialToolStripMenuItem.Name = "RegistroEspecialToolStripMenuItem"
        Me.RegistroEspecialToolStripMenuItem.Size = New System.Drawing.Size(162, 22)
        Me.RegistroEspecialToolStripMenuItem.Text = "Registro especial"
        '
        'gv_rpt
        '
        Me.gv_rpt.Appearance.HeaderPanel.Font = New System.Drawing.Font("Tahoma", 10.0!)
        Me.gv_rpt.Appearance.HeaderPanel.Options.UseFont = True
        Me.gv_rpt.Appearance.Row.Font = New System.Drawing.Font("Tahoma", 12.0!)
        Me.gv_rpt.Appearance.Row.Options.UseFont = True
        Me.gv_rpt.GridControl = Me.gc_rpt
        Me.gv_rpt.Name = "gv_rpt"
        Me.gv_rpt.OptionsBehavior.Editable = False
        Me.gv_rpt.OptionsCustomization.AllowFilter = False
        Me.gv_rpt.OptionsCustomization.AllowGroup = False
        Me.gv_rpt.OptionsSelection.MultiSelect = True
        Me.gv_rpt.OptionsSelection.MultiSelectMode = DevExpress.XtraGrid.Views.Grid.GridMultiSelectMode.CellSelect
        Me.gv_rpt.OptionsView.EnableAppearanceEvenRow = True
        Me.gv_rpt.OptionsView.ShowGroupPanel = False
        Me.gv_rpt.RowHeight = 30
        '
        'te_reloj
        '
        Me.te_reloj.BackColor = System.Drawing.Color.White
        Me.te_reloj.Font = New System.Drawing.Font("Tahoma", 18.25!)
        Me.te_reloj.Location = New System.Drawing.Point(731, 14)
        Me.te_reloj.Name = "te_reloj"
        Me.te_reloj.Size = New System.Drawing.Size(184, 37)
        Me.te_reloj.TabIndex = 50
        '
        'LabelControl3
        '
        Me.LabelControl3.Appearance.Font = New System.Drawing.Font("Tahoma", 14.25!)
        Me.LabelControl3.Appearance.Options.UseFont = True
        Me.LabelControl3.Location = New System.Drawing.Point(589, 22)
        Me.LabelControl3.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.LabelControl3.Name = "LabelControl3"
        Me.LabelControl3.Size = New System.Drawing.Size(123, 23)
        Me.LabelControl3.TabIndex = 51
        Me.LabelControl3.Text = "Escan. Gafete:"
        '
        'lbl_frecuencia
        '
        Me.lbl_frecuencia.Appearance.Font = New System.Drawing.Font("Tahoma", 17.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbl_frecuencia.Appearance.Options.UseFont = True
        Me.lbl_frecuencia.Location = New System.Drawing.Point(3, 46)
        Me.lbl_frecuencia.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.lbl_frecuencia.Name = "lbl_frecuencia"
        Me.lbl_frecuencia.Size = New System.Drawing.Size(7, 28)
        Me.lbl_frecuencia.TabIndex = 52
        Me.lbl_frecuencia.Text = " "
        '
        'XtraTabControl1
        '
        Me.XtraTabControl1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.XtraTabControl1.Location = New System.Drawing.Point(0, 0)
        Me.XtraTabControl1.Name = "XtraTabControl1"
        Me.XtraTabControl1.SelectedTabPage = Me.XtraTabPage2
        Me.XtraTabControl1.Size = New System.Drawing.Size(1234, 671)
        Me.XtraTabControl1.TabIndex = 53
        Me.XtraTabControl1.TabPages.AddRange(New DevExpress.XtraTab.XtraTabPage() {Me.XtraTabPage2, Me.XtraTabPage1})
        '
        'XtraTabPage2
        '
        Me.XtraTabPage2.Controls.Add(Me.lbl_dft)
        Me.XtraTabPage2.Controls.Add(Me.te_dft)
        Me.XtraTabPage2.Controls.Add(Me.LabelControl7)
        Me.XtraTabPage2.Controls.Add(Me.gc_rpt)
        Me.XtraTabPage2.Controls.Add(Me.LabelControl3)
        Me.XtraTabPage2.Controls.Add(Me.lbl_frecuencia)
        Me.XtraTabPage2.Controls.Add(Me.te_reloj)
        Me.XtraTabPage2.Controls.Add(Me.LabelControl1)
        Me.XtraTabPage2.Controls.Add(Me.lbl_turno)
        Me.XtraTabPage2.Controls.Add(Me.LabelControl20)
        Me.XtraTabPage2.Controls.Add(Me.LabelControl2)
        Me.XtraTabPage2.Controls.Add(Me.lu_practica)
        Me.XtraTabPage2.Controls.Add(Me.lbl_fecha)
        Me.XtraTabPage2.Name = "XtraTabPage2"
        Me.XtraTabPage2.Size = New System.Drawing.Size(1225, 640)
        Me.XtraTabPage2.Text = "Registro"
        '
        'lbl_dft
        '
        Me.lbl_dft.Appearance.Font = New System.Drawing.Font("Tahoma", 7.25!)
        Me.lbl_dft.Appearance.Options.UseFont = True
        Me.lbl_dft.Location = New System.Drawing.Point(222, 30)
        Me.lbl_dft.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.lbl_dft.Name = "lbl_dft"
        Me.lbl_dft.Size = New System.Drawing.Size(38, 12)
        Me.lbl_dft.TabIndex = 55
        Me.lbl_dft.Text = "Defecto:"
        Me.lbl_dft.Visible = False
        '
        'te_dft
        '
        Me.te_dft.BackColor = System.Drawing.Color.White
        Me.te_dft.Font = New System.Drawing.Font("Tahoma", 14.25!)
        Me.te_dft.Location = New System.Drawing.Point(222, 42)
        Me.te_dft.MaxLength = 45
        Me.te_dft.Name = "te_dft"
        Me.te_dft.Size = New System.Drawing.Size(300, 30)
        Me.te_dft.TabIndex = 54
        Me.te_dft.Visible = False
        '
        'LabelControl7
        '
        Me.LabelControl7.Appearance.Font = New System.Drawing.Font("Tahoma", 7.25!)
        Me.LabelControl7.Appearance.Options.UseFont = True
        Me.LabelControl7.Location = New System.Drawing.Point(4, 30)
        Me.LabelControl7.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.LabelControl7.Name = "LabelControl7"
        Me.LabelControl7.Size = New System.Drawing.Size(53, 12)
        Me.LabelControl7.TabIndex = 53
        Me.LabelControl7.Text = "Frecuencia:"
        '
        'XtraTabPage1
        '
        Me.XtraTabPage1.Controls.Add(Me.chk_listado)
        Me.XtraTabPage1.Controls.Add(Me.btn_export)
        Me.XtraTabPage1.Controls.Add(Me.cb_turno)
        Me.XtraTabPage1.Controls.Add(Me.de_fecha)
        Me.XtraTabPage1.Controls.Add(Me.btn_consulta)
        Me.XtraTabPage1.Controls.Add(Me.gc_cons)
        Me.XtraTabPage1.Controls.Add(Me.LabelControl6)
        Me.XtraTabPage1.Controls.Add(Me.LabelControl5)
        Me.XtraTabPage1.Controls.Add(Me.LabelControl4)
        Me.XtraTabPage1.Controls.Add(Me.lu_cPractica)
        Me.XtraTabPage1.Name = "XtraTabPage1"
        Me.XtraTabPage1.Size = New System.Drawing.Size(1225, 640)
        Me.XtraTabPage1.Text = "Consulta"
        '
        'chk_listado
        '
        Me.chk_listado.Location = New System.Drawing.Point(822, 5)
        Me.chk_listado.Name = "chk_listado"
        Me.chk_listado.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 11.25!)
        Me.chk_listado.Properties.Appearance.Options.UseFont = True
        Me.chk_listado.Properties.Caption = "Consultar listado por linea"
        Me.chk_listado.Size = New System.Drawing.Size(198, 23)
        Me.chk_listado.TabIndex = 56
        '
        'btn_export
        '
        Me.btn_export.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btn_export.Appearance.Font = New System.Drawing.Font("Tahoma", 11.25!)
        Me.btn_export.Appearance.Options.UseFont = True
        Me.btn_export.Location = New System.Drawing.Point(1125, 3)
        Me.btn_export.Name = "btn_export"
        Me.btn_export.Size = New System.Drawing.Size(97, 27)
        Me.btn_export.TabIndex = 54
        Me.btn_export.Text = "Exportar"
        '
        'cb_turno
        '
        Me.cb_turno.EditValue = "1"
        Me.cb_turno.Location = New System.Drawing.Point(738, 4)
        Me.cb_turno.Margin = New System.Windows.Forms.Padding(4)
        Me.cb_turno.Name = "cb_turno"
        Me.cb_turno.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 12.25!)
        Me.cb_turno.Properties.Appearance.Options.UseFont = True
        Me.cb_turno.Properties.Appearance.Options.UseTextOptions = True
        Me.cb_turno.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center
        Me.cb_turno.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.cb_turno.Properties.Items.AddRange(New Object() {"1", "2"})
        Me.cb_turno.Size = New System.Drawing.Size(73, 26)
        Me.cb_turno.TabIndex = 53
        '
        'de_fecha
        '
        Me.de_fecha.EditValue = Nothing
        Me.de_fecha.Location = New System.Drawing.Point(516, 4)
        Me.de_fecha.Name = "de_fecha"
        Me.de_fecha.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 12.25!)
        Me.de_fecha.Properties.Appearance.Options.UseFont = True
        Me.de_fecha.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.de_fecha.Properties.Mask.EditMask = "D"
        Me.de_fecha.Properties.VistaTimeProperties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton})
        Me.de_fecha.Size = New System.Drawing.Size(160, 26)
        Me.de_fecha.TabIndex = 52
        '
        'btn_consulta
        '
        Me.btn_consulta.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btn_consulta.Appearance.Font = New System.Drawing.Font("Tahoma", 11.25!)
        Me.btn_consulta.Appearance.Options.UseFont = True
        Me.btn_consulta.Location = New System.Drawing.Point(1022, 3)
        Me.btn_consulta.Name = "btn_consulta"
        Me.btn_consulta.Size = New System.Drawing.Size(97, 27)
        Me.btn_consulta.TabIndex = 51
        Me.btn_consulta.Text = "Consultar"
        '
        'gc_cons
        '
        Me.gc_cons.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
                    Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.gc_cons.Location = New System.Drawing.Point(3, 38)
        Me.gc_cons.MainView = Me.gv_cons
        Me.gc_cons.Name = "gc_cons"
        Me.gc_cons.Size = New System.Drawing.Size(1219, 602)
        Me.gc_cons.TabIndex = 50
        Me.gc_cons.ViewCollection.AddRange(New DevExpress.XtraGrid.Views.Base.BaseView() {Me.gv_cons})
        '
        'gv_cons
        '
        Me.gv_cons.Appearance.HeaderPanel.Font = New System.Drawing.Font("Tahoma", 10.0!)
        Me.gv_cons.Appearance.HeaderPanel.Options.UseFont = True
        Me.gv_cons.Appearance.Row.Font = New System.Drawing.Font("Tahoma", 12.0!)
        Me.gv_cons.Appearance.Row.Options.UseFont = True
        Me.gv_cons.GridControl = Me.gc_cons
        Me.gv_cons.Name = "gv_cons"
        Me.gv_cons.OptionsBehavior.Editable = False
        Me.gv_cons.OptionsCustomization.AllowFilter = False
        Me.gv_cons.OptionsCustomization.AllowGroup = False
        Me.gv_cons.OptionsSelection.MultiSelect = True
        Me.gv_cons.OptionsSelection.MultiSelectMode = DevExpress.XtraGrid.Views.Grid.GridMultiSelectMode.CellSelect
        Me.gv_cons.OptionsView.EnableAppearanceEvenRow = True
        Me.gv_cons.OptionsView.ShowGroupPanel = False
        Me.gv_cons.RowHeight = 30
        '
        'LabelControl6
        '
        Me.LabelControl6.Appearance.Font = New System.Drawing.Font("Tahoma", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl6.Appearance.Options.UseFont = True
        Me.LabelControl6.Location = New System.Drawing.Point(682, 7)
        Me.LabelControl6.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.LabelControl6.Name = "LabelControl6"
        Me.LabelControl6.Size = New System.Drawing.Size(49, 19)
        Me.LabelControl6.TabIndex = 45
        Me.LabelControl6.Text = "Turno:"
        '
        'LabelControl5
        '
        Me.LabelControl5.Appearance.Font = New System.Drawing.Font("Tahoma", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl5.Appearance.Options.UseFont = True
        Me.LabelControl5.Location = New System.Drawing.Point(464, 7)
        Me.LabelControl5.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.LabelControl5.Name = "LabelControl5"
        Me.LabelControl5.Size = New System.Drawing.Size(46, 19)
        Me.LabelControl5.TabIndex = 44
        Me.LabelControl5.Text = "Fecha:"
        '
        'LabelControl4
        '
        Me.LabelControl4.Appearance.Font = New System.Drawing.Font("Tahoma", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl4.Appearance.Options.UseFont = True
        Me.LabelControl4.Location = New System.Drawing.Point(3, 7)
        Me.LabelControl4.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.LabelControl4.Name = "LabelControl4"
        Me.LabelControl4.Size = New System.Drawing.Size(60, 19)
        Me.LabelControl4.TabIndex = 42
        Me.LabelControl4.Text = "Practica:"
        '
        'lu_cPractica
        '
        Me.lu_cPractica.Location = New System.Drawing.Point(69, 4)
        Me.lu_cPractica.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.lu_cPractica.Name = "lu_cPractica"
        Me.lu_cPractica.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lu_cPractica.Properties.Appearance.Options.UseFont = True
        Me.lu_cPractica.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.lu_cPractica.Properties.NullText = ""
        Me.lu_cPractica.Size = New System.Drawing.Size(389, 26)
        Me.lu_cPractica.TabIndex = 43
        '
        'aaids_monitor_skill_practices
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1234, 671)
        Me.Controls.Add(Me.XtraTabControl1)
        Me.Name = "aaids_monitor_skill_practices"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Registro de practicas Skill"
        Me.WindowState = System.Windows.Forms.FormWindowState.Maximized
        CType(Me.lu_practica.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.gc_rpt, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ContextMenuStrip1.ResumeLayout(False)
        CType(Me.gv_rpt, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.XtraTabControl1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.XtraTabControl1.ResumeLayout(False)
        Me.XtraTabPage2.ResumeLayout(False)
        Me.XtraTabPage2.PerformLayout()
        Me.XtraTabPage1.ResumeLayout(False)
        Me.XtraTabPage1.PerformLayout()
        CType(Me.chk_listado.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.cb_turno.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.de_fecha.Properties.VistaTimeProperties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.de_fecha.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.gc_cons, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.gv_cons, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.lu_cPractica.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents lu_practica As DevExpress.XtraEditors.LookUpEdit
    Friend WithEvents LabelControl20 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents LabelControl1 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents LabelControl2 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents lbl_turno As DevExpress.XtraEditors.LabelControl
    Friend WithEvents lbl_fecha As DevExpress.XtraEditors.LabelControl
    Friend WithEvents gc_rpt As DevExpress.XtraGrid.GridControl
    Friend WithEvents gv_rpt As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents te_reloj As System.Windows.Forms.TextBox
    Friend WithEvents LabelControl3 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents lbl_frecuencia As DevExpress.XtraEditors.LabelControl
    Friend WithEvents XtraTabControl1 As DevExpress.XtraTab.XtraTabControl
    Friend WithEvents XtraTabPage1 As DevExpress.XtraTab.XtraTabPage
    Friend WithEvents XtraTabPage2 As DevExpress.XtraTab.XtraTabPage
    Friend WithEvents btn_consulta As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents gc_cons As DevExpress.XtraGrid.GridControl
    Friend WithEvents gv_cons As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents LabelControl6 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents LabelControl5 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents LabelControl4 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents lu_cPractica As DevExpress.XtraEditors.LookUpEdit
    Friend WithEvents cb_turno As DevExpress.XtraEditors.ComboBoxEdit
    Friend WithEvents de_fecha As DevExpress.XtraEditors.DateEdit
    Friend WithEvents btn_export As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents LabelControl7 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents te_dft As System.Windows.Forms.TextBox
    Friend WithEvents lbl_dft As DevExpress.XtraEditors.LabelControl
    Friend WithEvents ContextMenuStrip1 As System.Windows.Forms.ContextMenuStrip
    Friend WithEvents RegistroEspecialToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents chk_listado As DevExpress.XtraEditors.CheckEdit
End Class
