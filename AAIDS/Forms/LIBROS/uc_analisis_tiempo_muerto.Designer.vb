<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class uc_analisis_tiempo_muerto
    Inherits System.Windows.Forms.UserControl

    'UserControl reemplaza a Dispose para limpiar la lista de componentes.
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

    'Requerido por el Diseñador de Windows Forms
    Private components As System.ComponentModel.IContainer

    'NOTA: el Diseñador de Windows Forms necesita el siguiente procedimiento
    'Se puede modificar usando el Diseñador de Windows Forms.  
    'No lo modifique con el editor de código.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container
        Me.XtraTabControl1 = New DevExpress.XtraTab.XtraTabControl
        Me.XtraTabPage1 = New DevExpress.XtraTab.XtraTabPage
        Me.GroupControl1 = New DevExpress.XtraEditors.GroupControl
        Me.gc_dtl = New DevExpress.XtraGrid.GridControl
        Me.ContextMenuStrip1 = New System.Windows.Forms.ContextMenuStrip(Me.components)
        Me.GenerarFolioToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem
        Me.gv_dtl = New DevExpress.XtraGrid.Views.Grid.GridView
        Me.GridView6 = New DevExpress.XtraGrid.Views.Grid.GridView
        Me.GridView7 = New DevExpress.XtraGrid.Views.Grid.GridView
        Me.cb_turno = New DevExpress.XtraEditors.ComboBoxEdit
        Me.LabelControl11 = New DevExpress.XtraEditors.LabelControl
        Me.LabelControl12 = New DevExpress.XtraEditors.LabelControl
        Me.dtp_fecha = New DevExpress.XtraEditors.DateEdit
        Me.gc_analisisTM = New DevExpress.XtraGrid.GridControl
        Me.gv_analisisTM = New DevExpress.XtraGrid.Views.Grid.GridView
        Me.GridView2 = New DevExpress.XtraGrid.Views.Grid.GridView
        Me.GridView1 = New DevExpress.XtraGrid.Views.Grid.GridView
        Me.GroupControl2 = New DevExpress.XtraEditors.GroupControl
        Me.btn_registrar = New DevExpress.XtraEditors.SimpleButton
        Me.fechaini = New DevExpress.XtraEditors.DateEdit
        Me.te_contramedida = New DevExpress.XtraEditors.TextEdit
        Me.te_analisis = New DevExpress.XtraEditors.TextEdit
        Me.te_motivo = New DevExpress.XtraEditors.TextEdit
        Me.te_linea = New DevExpress.XtraEditors.TextEdit
        Me.LabelControl6 = New DevExpress.XtraEditors.LabelControl
        Me.LabelControl4 = New DevExpress.XtraEditors.LabelControl
        Me.LabelControl3 = New DevExpress.XtraEditors.LabelControl
        Me.LabelControl5 = New DevExpress.XtraEditors.LabelControl
        Me.LabelControl8 = New DevExpress.XtraEditors.LabelControl
        Me.XtraTabPage2 = New DevExpress.XtraTab.XtraTabPage
        Me.lu_linea = New DevExpress.XtraEditors.LookUpEdit
        Me.SimpleButton1 = New DevExpress.XtraEditors.SimpleButton
        Me.LabelControl9 = New DevExpress.XtraEditors.LabelControl
        Me.de2 = New DevExpress.XtraEditors.DateEdit
        Me.LabelControl10 = New DevExpress.XtraEditors.LabelControl
        Me.de1 = New DevExpress.XtraEditors.DateEdit
        Me.LabelControl7 = New DevExpress.XtraEditors.LabelControl
        Me.btn_consultar = New DevExpress.XtraEditors.SimpleButton
        Me.gc_tm = New DevExpress.XtraGrid.GridControl
        Me.gv_tm = New DevExpress.XtraGrid.Views.Grid.GridView
        Me.GridView4 = New DevExpress.XtraGrid.Views.Grid.GridView
        Me.GridView5 = New DevExpress.XtraGrid.Views.Grid.GridView
        CType(Me.XtraTabControl1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.XtraTabControl1.SuspendLayout()
        Me.XtraTabPage1.SuspendLayout()
        CType(Me.GroupControl1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupControl1.SuspendLayout()
        CType(Me.gc_dtl, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.ContextMenuStrip1.SuspendLayout()
        CType(Me.gv_dtl, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.GridView6, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.GridView7, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.cb_turno.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dtp_fecha.Properties.VistaTimeProperties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dtp_fecha.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.gc_analisisTM, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.gv_analisisTM, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.GridView2, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.GridView1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.GroupControl2, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupControl2.SuspendLayout()
        CType(Me.fechaini.Properties.VistaTimeProperties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.fechaini.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.te_contramedida.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.te_analisis.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.te_motivo.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.te_linea.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.XtraTabPage2.SuspendLayout()
        CType(Me.lu_linea.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.de2.Properties.VistaTimeProperties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.de2.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.de1.Properties.VistaTimeProperties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.de1.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.gc_tm, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.gv_tm, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.GridView4, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.GridView5, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'XtraTabControl1
        '
        Me.XtraTabControl1.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
                    Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.XtraTabControl1.Location = New System.Drawing.Point(0, 0)
        Me.XtraTabControl1.Name = "XtraTabControl1"
        Me.XtraTabControl1.SelectedTabPage = Me.XtraTabPage1
        Me.XtraTabControl1.Size = New System.Drawing.Size(1257, 733)
        Me.XtraTabControl1.TabIndex = 14
        Me.XtraTabControl1.TabPages.AddRange(New DevExpress.XtraTab.XtraTabPage() {Me.XtraTabPage1, Me.XtraTabPage2})
        '
        'XtraTabPage1
        '
        Me.XtraTabPage1.Controls.Add(Me.GroupControl1)
        Me.XtraTabPage1.Name = "XtraTabPage1"
        Me.XtraTabPage1.Size = New System.Drawing.Size(1248, 702)
        Me.XtraTabPage1.Text = "Analisis de Tiempo Muerto"
        '
        'GroupControl1
        '
        Me.GroupControl1.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
                    Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.GroupControl1.Controls.Add(Me.gc_dtl)
        Me.GroupControl1.Controls.Add(Me.cb_turno)
        Me.GroupControl1.Controls.Add(Me.LabelControl11)
        Me.GroupControl1.Controls.Add(Me.LabelControl12)
        Me.GroupControl1.Controls.Add(Me.dtp_fecha)
        Me.GroupControl1.Controls.Add(Me.gc_analisisTM)
        Me.GroupControl1.Controls.Add(Me.GroupControl2)
        Me.GroupControl1.Location = New System.Drawing.Point(0, 0)
        Me.GroupControl1.Name = "GroupControl1"
        Me.GroupControl1.Size = New System.Drawing.Size(1248, 702)
        Me.GroupControl1.TabIndex = 15
        Me.GroupControl1.Text = "Consulta TM"
        '
        'gc_dtl
        '
        Me.gc_dtl.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.gc_dtl.ContextMenuStrip = Me.ContextMenuStrip1
        Me.gc_dtl.Location = New System.Drawing.Point(3, 147)
        Me.gc_dtl.MainView = Me.gv_dtl
        Me.gc_dtl.Name = "gc_dtl"
        Me.gc_dtl.Size = New System.Drawing.Size(1242, 385)
        Me.gc_dtl.TabIndex = 139
        Me.gc_dtl.ViewCollection.AddRange(New DevExpress.XtraGrid.Views.Base.BaseView() {Me.gv_dtl, Me.GridView6, Me.GridView7})
        '
        'ContextMenuStrip1
        '
        Me.ContextMenuStrip1.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.GenerarFolioToolStripMenuItem})
        Me.ContextMenuStrip1.Name = "ContextMenuStrip1"
        Me.ContextMenuStrip1.Size = New System.Drawing.Size(158, 26)
        '
        'GenerarFolioToolStripMenuItem
        '
        Me.GenerarFolioToolStripMenuItem.Name = "GenerarFolioToolStripMenuItem"
        Me.GenerarFolioToolStripMenuItem.Size = New System.Drawing.Size(157, 22)
        Me.GenerarFolioToolStripMenuItem.Text = "Realizar Analisis"
        '
        'gv_dtl
        '
        Me.gv_dtl.GridControl = Me.gc_dtl
        Me.gv_dtl.Name = "gv_dtl"
        Me.gv_dtl.OptionsBehavior.Editable = False
        Me.gv_dtl.OptionsSelection.MultiSelect = True
        Me.gv_dtl.OptionsView.ShowGroupPanel = False
        '
        'GridView6
        '
        Me.GridView6.GridControl = Me.gc_dtl
        Me.GridView6.Name = "GridView6"
        '
        'GridView7
        '
        Me.GridView7.GridControl = Me.gc_dtl
        Me.GridView7.Name = "GridView7"
        '
        'cb_turno
        '
        Me.cb_turno.EditValue = ""
        Me.cb_turno.Location = New System.Drawing.Point(286, 28)
        Me.cb_turno.Name = "cb_turno"
        Me.cb_turno.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cb_turno.Properties.Appearance.Options.UseFont = True
        Me.cb_turno.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.cb_turno.Properties.Items.AddRange(New Object() {"1", "2"})
        Me.cb_turno.Size = New System.Drawing.Size(71, 25)
        Me.cb_turno.TabIndex = 138
        '
        'LabelControl11
        '
        Me.LabelControl11.Appearance.Font = New System.Drawing.Font("Tahoma", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl11.Appearance.Options.UseFont = True
        Me.LabelControl11.Location = New System.Drawing.Point(236, 31)
        Me.LabelControl11.Name = "LabelControl11"
        Me.LabelControl11.Size = New System.Drawing.Size(44, 18)
        Me.LabelControl11.TabIndex = 137
        Me.LabelControl11.Text = "Turno:"
        '
        'LabelControl12
        '
        Me.LabelControl12.Appearance.Font = New System.Drawing.Font("Tahoma", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl12.Appearance.Options.UseFont = True
        Me.LabelControl12.Location = New System.Drawing.Point(7, 31)
        Me.LabelControl12.Name = "LabelControl12"
        Me.LabelControl12.Size = New System.Drawing.Size(44, 18)
        Me.LabelControl12.TabIndex = 136
        Me.LabelControl12.Text = "Fecha:"
        '
        'dtp_fecha
        '
        Me.dtp_fecha.EditValue = Nothing
        Me.dtp_fecha.Location = New System.Drawing.Point(57, 28)
        Me.dtp_fecha.Name = "dtp_fecha"
        Me.dtp_fecha.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 11.0!)
        Me.dtp_fecha.Properties.Appearance.Options.UseFont = True
        Me.dtp_fecha.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.dtp_fecha.Properties.VistaTimeProperties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton})
        Me.dtp_fecha.Size = New System.Drawing.Size(157, 24)
        Me.dtp_fecha.TabIndex = 135
        '
        'gc_analisisTM
        '
        Me.gc_analisisTM.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.gc_analisisTM.Location = New System.Drawing.Point(3, 57)
        Me.gc_analisisTM.MainView = Me.gv_analisisTM
        Me.gc_analisisTM.Name = "gc_analisisTM"
        Me.gc_analisisTM.Size = New System.Drawing.Size(1242, 89)
        Me.gc_analisisTM.TabIndex = 2
        Me.gc_analisisTM.ViewCollection.AddRange(New DevExpress.XtraGrid.Views.Base.BaseView() {Me.gv_analisisTM, Me.GridView2, Me.GridView1})
        '
        'gv_analisisTM
        '
        Me.gv_analisisTM.GridControl = Me.gc_analisisTM
        Me.gv_analisisTM.Name = "gv_analisisTM"
        Me.gv_analisisTM.OptionsBehavior.Editable = False
        Me.gv_analisisTM.OptionsSelection.MultiSelect = True
        Me.gv_analisisTM.OptionsView.ShowGroupPanel = False
        '
        'GridView2
        '
        Me.GridView2.GridControl = Me.gc_analisisTM
        Me.GridView2.Name = "GridView2"
        '
        'GridView1
        '
        Me.GridView1.GridControl = Me.gc_analisisTM
        Me.GridView1.Name = "GridView1"
        '
        'GroupControl2
        '
        Me.GroupControl2.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.GroupControl2.Controls.Add(Me.btn_registrar)
        Me.GroupControl2.Controls.Add(Me.fechaini)
        Me.GroupControl2.Controls.Add(Me.te_contramedida)
        Me.GroupControl2.Controls.Add(Me.te_analisis)
        Me.GroupControl2.Controls.Add(Me.te_motivo)
        Me.GroupControl2.Controls.Add(Me.te_linea)
        Me.GroupControl2.Controls.Add(Me.LabelControl6)
        Me.GroupControl2.Controls.Add(Me.LabelControl4)
        Me.GroupControl2.Controls.Add(Me.LabelControl3)
        Me.GroupControl2.Controls.Add(Me.LabelControl5)
        Me.GroupControl2.Controls.Add(Me.LabelControl8)
        Me.GroupControl2.Enabled = False
        Me.GroupControl2.Location = New System.Drawing.Point(0, 529)
        Me.GroupControl2.Name = "GroupControl2"
        Me.GroupControl2.Size = New System.Drawing.Size(1254, 176)
        Me.GroupControl2.TabIndex = 14
        Me.GroupControl2.Text = "Registro de analisis de tiempo muerto"
        '
        'btn_registrar
        '
        Me.btn_registrar.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btn_registrar.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btn_registrar.Appearance.Options.UseFont = True
        Me.btn_registrar.Location = New System.Drawing.Point(1064, 124)
        Me.btn_registrar.Name = "btn_registrar"
        Me.btn_registrar.Size = New System.Drawing.Size(131, 34)
        Me.btn_registrar.TabIndex = 4
        Me.btn_registrar.Text = "Registrar"
        '
        'fechaini
        '
        Me.fechaini.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.fechaini.EditValue = Nothing
        Me.fechaini.Location = New System.Drawing.Point(397, 103)
        Me.fechaini.Name = "fechaini"
        Me.fechaini.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 11.0!)
        Me.fechaini.Properties.Appearance.Options.UseFont = True
        Me.fechaini.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.fechaini.Properties.Mask.EditMask = "G"
        Me.fechaini.Properties.VistaTimeProperties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton})
        Me.fechaini.Size = New System.Drawing.Size(158, 24)
        Me.fechaini.TabIndex = 113
        '
        'te_contramedida
        '
        Me.te_contramedida.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.te_contramedida.Location = New System.Drawing.Point(703, 120)
        Me.te_contramedida.Name = "te_contramedida"
        Me.te_contramedida.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 12.25!)
        Me.te_contramedida.Properties.Appearance.Options.UseFont = True
        Me.te_contramedida.Properties.MaxLength = 50
        Me.te_contramedida.Size = New System.Drawing.Size(303, 26)
        Me.te_contramedida.TabIndex = 55
        '
        'te_analisis
        '
        Me.te_analisis.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.te_analisis.Location = New System.Drawing.Point(703, 87)
        Me.te_analisis.Name = "te_analisis"
        Me.te_analisis.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 12.25!)
        Me.te_analisis.Properties.Appearance.Options.UseFont = True
        Me.te_analisis.Properties.MaxLength = 50
        Me.te_analisis.Size = New System.Drawing.Size(303, 26)
        Me.te_analisis.TabIndex = 54
        '
        'te_motivo
        '
        Me.te_motivo.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.te_motivo.Location = New System.Drawing.Point(703, 54)
        Me.te_motivo.Name = "te_motivo"
        Me.te_motivo.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 12.25!)
        Me.te_motivo.Properties.Appearance.Options.UseFont = True
        Me.te_motivo.Properties.MaxLength = 50
        Me.te_motivo.Size = New System.Drawing.Size(303, 26)
        Me.te_motivo.TabIndex = 53
        '
        'te_linea
        '
        Me.te_linea.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.te_linea.Location = New System.Drawing.Point(397, 69)
        Me.te_linea.Name = "te_linea"
        Me.te_linea.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 12.25!)
        Me.te_linea.Properties.Appearance.Options.UseFont = True
        Me.te_linea.Properties.MaxLength = 50
        Me.te_linea.Size = New System.Drawing.Size(158, 26)
        Me.te_linea.TabIndex = 51
        '
        'LabelControl6
        '
        Me.LabelControl6.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.LabelControl6.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl6.Appearance.Options.UseFont = True
        Me.LabelControl6.Location = New System.Drawing.Point(602, 124)
        Me.LabelControl6.Name = "LabelControl6"
        Me.LabelControl6.Size = New System.Drawing.Size(95, 16)
        Me.LabelControl6.TabIndex = 18
        Me.LabelControl6.Text = "Contramedida:"
        '
        'LabelControl4
        '
        Me.LabelControl4.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.LabelControl4.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl4.Appearance.Options.UseFont = True
        Me.LabelControl4.Location = New System.Drawing.Point(643, 93)
        Me.LabelControl4.Name = "LabelControl4"
        Me.LabelControl4.Size = New System.Drawing.Size(54, 16)
        Me.LabelControl4.TabIndex = 17
        Me.LabelControl4.Text = "Analisis:"
        '
        'LabelControl3
        '
        Me.LabelControl3.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.LabelControl3.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl3.Appearance.Options.UseFont = True
        Me.LabelControl3.Location = New System.Drawing.Point(648, 60)
        Me.LabelControl3.Name = "LabelControl3"
        Me.LabelControl3.Size = New System.Drawing.Size(49, 16)
        Me.LabelControl3.TabIndex = 16
        Me.LabelControl3.Text = "Motivo:"
        '
        'LabelControl5
        '
        Me.LabelControl5.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.LabelControl5.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl5.Appearance.Options.UseFont = True
        Me.LabelControl5.Location = New System.Drawing.Point(352, 75)
        Me.LabelControl5.Name = "LabelControl5"
        Me.LabelControl5.Size = New System.Drawing.Size(39, 16)
        Me.LabelControl5.TabIndex = 13
        Me.LabelControl5.Text = "Linea:"
        '
        'LabelControl8
        '
        Me.LabelControl8.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.LabelControl8.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl8.Appearance.Options.UseFont = True
        Me.LabelControl8.Location = New System.Drawing.Point(349, 105)
        Me.LabelControl8.Name = "LabelControl8"
        Me.LabelControl8.Size = New System.Drawing.Size(42, 16)
        Me.LabelControl8.TabIndex = 5
        Me.LabelControl8.Text = "Fecha:"
        '
        'XtraTabPage2
        '
        Me.XtraTabPage2.Controls.Add(Me.lu_linea)
        Me.XtraTabPage2.Controls.Add(Me.SimpleButton1)
        Me.XtraTabPage2.Controls.Add(Me.LabelControl9)
        Me.XtraTabPage2.Controls.Add(Me.de2)
        Me.XtraTabPage2.Controls.Add(Me.LabelControl10)
        Me.XtraTabPage2.Controls.Add(Me.de1)
        Me.XtraTabPage2.Controls.Add(Me.LabelControl7)
        Me.XtraTabPage2.Controls.Add(Me.btn_consultar)
        Me.XtraTabPage2.Controls.Add(Me.gc_tm)
        Me.XtraTabPage2.Name = "XtraTabPage2"
        Me.XtraTabPage2.Size = New System.Drawing.Size(1248, 702)
        Me.XtraTabPage2.Text = "Consulta"
        '
        'lu_linea
        '
        Me.lu_linea.Location = New System.Drawing.Point(60, 9)
        Me.lu_linea.Name = "lu_linea"
        Me.lu_linea.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lu_linea.Properties.Appearance.Options.UseFont = True
        Me.lu_linea.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.lu_linea.Properties.NullText = ""
        Me.lu_linea.Size = New System.Drawing.Size(239, 25)
        Me.lu_linea.TabIndex = 149
        '
        'SimpleButton1
        '
        Me.SimpleButton1.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.SimpleButton1.Location = New System.Drawing.Point(1108, 3)
        Me.SimpleButton1.Name = "SimpleButton1"
        Me.SimpleButton1.Size = New System.Drawing.Size(131, 34)
        Me.SimpleButton1.TabIndex = 135
        Me.SimpleButton1.Text = "Exportar Excel"
        '
        'LabelControl9
        '
        Me.LabelControl9.Appearance.Font = New System.Drawing.Font("Tahoma", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl9.Appearance.Options.UseFont = True
        Me.LabelControl9.Location = New System.Drawing.Point(586, 11)
        Me.LabelControl9.Name = "LabelControl9"
        Me.LabelControl9.Size = New System.Drawing.Size(74, 18)
        Me.LabelControl9.TabIndex = 134
        Me.LabelControl9.Text = "Fecha final:"
        '
        'de2
        '
        Me.de2.EditValue = Nothing
        Me.de2.Location = New System.Drawing.Point(666, 9)
        Me.de2.Name = "de2"
        Me.de2.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 11.0!)
        Me.de2.Properties.Appearance.Options.UseFont = True
        Me.de2.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.de2.Properties.VistaTimeProperties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton})
        Me.de2.Size = New System.Drawing.Size(176, 24)
        Me.de2.TabIndex = 133
        '
        'LabelControl10
        '
        Me.LabelControl10.Appearance.Font = New System.Drawing.Font("Tahoma", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl10.Appearance.Options.UseFont = True
        Me.LabelControl10.Location = New System.Drawing.Point(316, 12)
        Me.LabelControl10.Name = "LabelControl10"
        Me.LabelControl10.Size = New System.Drawing.Size(80, 18)
        Me.LabelControl10.TabIndex = 132
        Me.LabelControl10.Text = "Fecha inicial:"
        '
        'de1
        '
        Me.de1.EditValue = Nothing
        Me.de1.Location = New System.Drawing.Point(402, 8)
        Me.de1.Name = "de1"
        Me.de1.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 11.0!)
        Me.de1.Properties.Appearance.Options.UseFont = True
        Me.de1.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.de1.Properties.VistaTimeProperties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton})
        Me.de1.Size = New System.Drawing.Size(157, 24)
        Me.de1.TabIndex = 131
        '
        'LabelControl7
        '
        Me.LabelControl7.Appearance.Font = New System.Drawing.Font("Tahoma", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl7.Appearance.Options.UseFont = True
        Me.LabelControl7.Location = New System.Drawing.Point(16, 12)
        Me.LabelControl7.Name = "LabelControl7"
        Me.LabelControl7.Size = New System.Drawing.Size(38, 18)
        Me.LabelControl7.TabIndex = 52
        Me.LabelControl7.Text = "Linea:"
        '
        'btn_consultar
        '
        Me.btn_consultar.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btn_consultar.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btn_consultar.Appearance.Options.UseFont = True
        Me.btn_consultar.Location = New System.Drawing.Point(971, 3)
        Me.btn_consultar.Name = "btn_consultar"
        Me.btn_consultar.Size = New System.Drawing.Size(131, 34)
        Me.btn_consultar.TabIndex = 5
        Me.btn_consultar.Text = "Consultar"
        '
        'gc_tm
        '
        Me.gc_tm.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.gc_tm.Location = New System.Drawing.Point(0, 51)
        Me.gc_tm.MainView = Me.gv_tm
        Me.gc_tm.Name = "gc_tm"
        Me.gc_tm.Size = New System.Drawing.Size(1248, 651)
        Me.gc_tm.TabIndex = 3
        Me.gc_tm.ViewCollection.AddRange(New DevExpress.XtraGrid.Views.Base.BaseView() {Me.gv_tm, Me.GridView4, Me.GridView5})
        '
        'gv_tm
        '
        Me.gv_tm.GridControl = Me.gc_tm
        Me.gv_tm.Name = "gv_tm"
        Me.gv_tm.OptionsBehavior.Editable = False
        Me.gv_tm.OptionsCustomization.AllowGroup = False
        Me.gv_tm.OptionsSelection.MultiSelect = True
        Me.gv_tm.OptionsSelection.MultiSelectMode = DevExpress.XtraGrid.Views.Grid.GridMultiSelectMode.CellSelect
        Me.gv_tm.OptionsView.ShowGroupPanel = False
        '
        'GridView4
        '
        Me.GridView4.GridControl = Me.gc_tm
        Me.GridView4.Name = "GridView4"
        '
        'GridView5
        '
        Me.GridView5.GridControl = Me.gc_tm
        Me.GridView5.Name = "GridView5"
        '
        'uc_analisis_tiempo_muerto
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.AutoSize = True
        Me.Controls.Add(Me.XtraTabControl1)
        Me.Name = "uc_analisis_tiempo_muerto"
        Me.Size = New System.Drawing.Size(1260, 736)
        CType(Me.XtraTabControl1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.XtraTabControl1.ResumeLayout(False)
        Me.XtraTabPage1.ResumeLayout(False)
        CType(Me.GroupControl1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupControl1.ResumeLayout(False)
        Me.GroupControl1.PerformLayout()
        CType(Me.gc_dtl, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ContextMenuStrip1.ResumeLayout(False)
        CType(Me.gv_dtl, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.GridView6, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.GridView7, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.cb_turno.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dtp_fecha.Properties.VistaTimeProperties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dtp_fecha.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.gc_analisisTM, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.gv_analisisTM, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.GridView2, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.GridView1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.GroupControl2, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupControl2.ResumeLayout(False)
        Me.GroupControl2.PerformLayout()
        CType(Me.fechaini.Properties.VistaTimeProperties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.fechaini.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.te_contramedida.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.te_analisis.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.te_motivo.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.te_linea.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        Me.XtraTabPage2.ResumeLayout(False)
        Me.XtraTabPage2.PerformLayout()
        CType(Me.lu_linea.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.de2.Properties.VistaTimeProperties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.de2.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.de1.Properties.VistaTimeProperties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.de1.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.gc_tm, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.gv_tm, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.GridView4, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.GridView5, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents XtraTabControl1 As DevExpress.XtraTab.XtraTabControl
    Friend WithEvents XtraTabPage1 As DevExpress.XtraTab.XtraTabPage
    Friend WithEvents gc_analisisTM As DevExpress.XtraGrid.GridControl
    Friend WithEvents gv_analisisTM As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents GridView2 As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents GroupControl2 As DevExpress.XtraEditors.GroupControl
    Friend WithEvents LabelControl3 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents LabelControl5 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents LabelControl8 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents btn_registrar As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents XtraTabPage2 As DevExpress.XtraTab.XtraTabPage
    Friend WithEvents GridView1 As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents LabelControl4 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents te_analisis As DevExpress.XtraEditors.TextEdit
    Friend WithEvents te_motivo As DevExpress.XtraEditors.TextEdit
    Friend WithEvents te_linea As DevExpress.XtraEditors.TextEdit
    Friend WithEvents fechaini As DevExpress.XtraEditors.DateEdit
    Friend WithEvents gc_tm As DevExpress.XtraGrid.GridControl
    Friend WithEvents gv_tm As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents GridView4 As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents GridView5 As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents btn_consultar As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents LabelControl7 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents LabelControl9 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents de2 As DevExpress.XtraEditors.DateEdit
    Friend WithEvents LabelControl10 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents de1 As DevExpress.XtraEditors.DateEdit
    Friend WithEvents SimpleButton1 As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents GroupControl1 As DevExpress.XtraEditors.GroupControl
    Friend WithEvents LabelControl12 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents dtp_fecha As DevExpress.XtraEditors.DateEdit
    Friend WithEvents cb_turno As DevExpress.XtraEditors.ComboBoxEdit
    Friend WithEvents LabelControl11 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents gc_dtl As DevExpress.XtraGrid.GridControl
    Friend WithEvents gv_dtl As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents GridView6 As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents GridView7 As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents ContextMenuStrip1 As System.Windows.Forms.ContextMenuStrip
    Friend WithEvents GenerarFolioToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents te_contramedida As DevExpress.XtraEditors.TextEdit
    Friend WithEvents LabelControl6 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents lu_linea As DevExpress.XtraEditors.LookUpEdit

End Class
