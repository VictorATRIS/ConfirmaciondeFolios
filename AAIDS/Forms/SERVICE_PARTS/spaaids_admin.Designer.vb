<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class spaaids_admin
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
        Me.XtraTabControl1 = New DevExpress.XtraTab.XtraTabControl
        Me.XtraTabPage1 = New DevExpress.XtraTab.XtraTabPage
        Me.GroupControl2 = New DevExpress.XtraEditors.GroupControl
        Me.gc_plan = New DevExpress.XtraGrid.GridControl
        Me.ContextMenuStrip1 = New System.Windows.Forms.ContextMenuStrip(Me.components)
        Me.ExportarAExcelToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem
        Me.gv_plan = New DevExpress.XtraGrid.Views.Grid.GridView
        Me.GroupControl1 = New DevExpress.XtraEditors.GroupControl
        Me.gc_nw = New DevExpress.XtraGrid.GridControl
        Me.gv_nw = New DevExpress.XtraGrid.Views.Grid.GridView
        Me.SimpleButton1 = New DevExpress.XtraEditors.SimpleButton
        Me.LabelControl14 = New DevExpress.XtraEditors.LabelControl
        Me.BE_PDF = New DevExpress.XtraEditors.ButtonEdit
        Me.XtraTabPage2 = New DevExpress.XtraTab.XtraTabPage
        Me.GroupControl3 = New DevExpress.XtraEditors.GroupControl
        Me.gcImport = New DevExpress.XtraGrid.GridControl
        Me.gvImport = New DevExpress.XtraGrid.Views.Grid.GridView
        Me.LabelControl4 = New DevExpress.XtraEditors.LabelControl
        Me.btn_Import = New DevExpress.XtraEditors.SimpleButton
        Me.ButtonEdit1 = New DevExpress.XtraEditors.ButtonEdit
        Me.te_woSPN = New DevExpress.XtraEditors.TextEdit
        Me.de_woFEcha = New DevExpress.XtraEditors.DateEdit
        Me.te_woWO = New DevExpress.XtraEditors.TextEdit
        Me.LabelControl3 = New DevExpress.XtraEditors.LabelControl
        Me.btn_Quita = New DevExpress.XtraEditors.SimpleButton
        Me.btn_Agrega = New DevExpress.XtraEditors.SimpleButton
        Me.LabelControl2 = New DevExpress.XtraEditors.LabelControl
        Me.gcWO = New DevExpress.XtraGrid.GridControl
        Me.gvWO = New DevExpress.XtraGrid.Views.Grid.GridView
        Me.LabelControl1 = New DevExpress.XtraEditors.LabelControl
        Me.SaveFileDialog1 = New System.Windows.Forms.SaveFileDialog
        CType(Me.XtraTabControl1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.XtraTabControl1.SuspendLayout()
        Me.XtraTabPage1.SuspendLayout()
        CType(Me.GroupControl2, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupControl2.SuspendLayout()
        CType(Me.gc_plan, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.ContextMenuStrip1.SuspendLayout()
        CType(Me.gv_plan, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.GroupControl1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupControl1.SuspendLayout()
        CType(Me.gc_nw, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.gv_nw, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.BE_PDF.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.XtraTabPage2.SuspendLayout()
        CType(Me.GroupControl3, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupControl3.SuspendLayout()
        CType(Me.gcImport, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.gvImport, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ButtonEdit1.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.te_woSPN.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.de_woFEcha.Properties.VistaTimeProperties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.de_woFEcha.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.te_woWO.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.gcWO, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.gvWO, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'XtraTabControl1
        '
        Me.XtraTabControl1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.XtraTabControl1.Location = New System.Drawing.Point(0, 0)
        Me.XtraTabControl1.Name = "XtraTabControl1"
        Me.XtraTabControl1.SelectedTabPage = Me.XtraTabPage1
        Me.XtraTabControl1.Size = New System.Drawing.Size(1184, 761)
        Me.XtraTabControl1.TabIndex = 0
        Me.XtraTabControl1.TabPages.AddRange(New DevExpress.XtraTab.XtraTabPage() {Me.XtraTabPage1, Me.XtraTabPage2})
        '
        'XtraTabPage1
        '
        Me.XtraTabPage1.Controls.Add(Me.GroupControl2)
        Me.XtraTabPage1.Controls.Add(Me.GroupControl1)
        Me.XtraTabPage1.Name = "XtraTabPage1"
        Me.XtraTabPage1.Size = New System.Drawing.Size(1175, 730)
        Me.XtraTabPage1.Text = "Plan de Produccion"
        '
        'GroupControl2
        '
        Me.GroupControl2.AppearanceCaption.Font = New System.Drawing.Font("Tahoma", 10.25!)
        Me.GroupControl2.AppearanceCaption.Options.UseFont = True
        Me.GroupControl2.Controls.Add(Me.gc_plan)
        Me.GroupControl2.Location = New System.Drawing.Point(3, 334)
        Me.GroupControl2.Name = "GroupControl2"
        Me.GroupControl2.Size = New System.Drawing.Size(1169, 393)
        Me.GroupControl2.TabIndex = 94
        Me.GroupControl2.Text = "Plan Actual"
        '
        'gc_plan
        '
        Me.gc_plan.ContextMenuStrip = Me.ContextMenuStrip1
        Me.gc_plan.Dock = System.Windows.Forms.DockStyle.Fill
        Me.gc_plan.Location = New System.Drawing.Point(2, 23)
        Me.gc_plan.MainView = Me.gv_plan
        Me.gc_plan.Name = "gc_plan"
        Me.gc_plan.Size = New System.Drawing.Size(1165, 368)
        Me.gc_plan.TabIndex = 11
        Me.gc_plan.ViewCollection.AddRange(New DevExpress.XtraGrid.Views.Base.BaseView() {Me.gv_plan})
        '
        'ContextMenuStrip1
        '
        Me.ContextMenuStrip1.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.ExportarAExcelToolStripMenuItem})
        Me.ContextMenuStrip1.Name = "ContextMenuStrip1"
        Me.ContextMenuStrip1.Size = New System.Drawing.Size(158, 26)
        '
        'ExportarAExcelToolStripMenuItem
        '
        Me.ExportarAExcelToolStripMenuItem.Name = "ExportarAExcelToolStripMenuItem"
        Me.ExportarAExcelToolStripMenuItem.Size = New System.Drawing.Size(157, 22)
        Me.ExportarAExcelToolStripMenuItem.Text = "Exportar a Excel"
        '
        'gv_plan
        '
        Me.gv_plan.Appearance.GroupPanel.Font = New System.Drawing.Font("Tahoma", 8.2!)
        Me.gv_plan.Appearance.GroupPanel.Options.UseFont = True
        Me.gv_plan.Appearance.Row.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Bold)
        Me.gv_plan.Appearance.Row.Options.UseFont = True
        Me.gv_plan.GridControl = Me.gc_plan
        Me.gv_plan.Name = "gv_plan"
        Me.gv_plan.OptionsBehavior.Editable = False
        Me.gv_plan.OptionsView.ShowAutoFilterRow = True
        Me.gv_plan.OptionsView.ShowGroupPanel = False
        '
        'GroupControl1
        '
        Me.GroupControl1.Appearance.Font = New System.Drawing.Font("Tahoma", 10.25!)
        Me.GroupControl1.Appearance.Options.UseFont = True
        Me.GroupControl1.AppearanceCaption.Font = New System.Drawing.Font("Tahoma", 10.25!)
        Me.GroupControl1.AppearanceCaption.Options.UseFont = True
        Me.GroupControl1.Controls.Add(Me.gc_nw)
        Me.GroupControl1.Controls.Add(Me.SimpleButton1)
        Me.GroupControl1.Controls.Add(Me.LabelControl14)
        Me.GroupControl1.Controls.Add(Me.BE_PDF)
        Me.GroupControl1.Location = New System.Drawing.Point(3, 3)
        Me.GroupControl1.Name = "GroupControl1"
        Me.GroupControl1.Size = New System.Drawing.Size(1169, 325)
        Me.GroupControl1.TabIndex = 93
        Me.GroupControl1.Text = "Cargar nuevo plan"
        '
        'gc_nw
        '
        Me.gc_nw.ContextMenuStrip = Me.ContextMenuStrip1
        Me.gc_nw.Location = New System.Drawing.Point(2, 55)
        Me.gc_nw.MainView = Me.gv_nw
        Me.gc_nw.Name = "gc_nw"
        Me.gc_nw.Size = New System.Drawing.Size(1165, 265)
        Me.gc_nw.TabIndex = 95
        Me.gc_nw.ViewCollection.AddRange(New DevExpress.XtraGrid.Views.Base.BaseView() {Me.gv_nw})
        '
        'gv_nw
        '
        Me.gv_nw.Appearance.GroupPanel.Font = New System.Drawing.Font("Tahoma", 8.2!)
        Me.gv_nw.Appearance.GroupPanel.Options.UseFont = True
        Me.gv_nw.Appearance.Row.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Bold)
        Me.gv_nw.Appearance.Row.Options.UseFont = True
        Me.gv_nw.GridControl = Me.gc_nw
        Me.gv_nw.Name = "gv_nw"
        Me.gv_nw.OptionsBehavior.Editable = False
        Me.gv_nw.OptionsView.ShowAutoFilterRow = True
        Me.gv_nw.OptionsView.ShowGroupPanel = False
        '
        'SimpleButton1
        '
        Me.SimpleButton1.Appearance.Font = New System.Drawing.Font("Tahoma", 10.25!)
        Me.SimpleButton1.Appearance.Options.UseFont = True
        Me.SimpleButton1.Location = New System.Drawing.Point(1006, 26)
        Me.SimpleButton1.Name = "SimpleButton1"
        Me.SimpleButton1.Size = New System.Drawing.Size(128, 23)
        Me.SimpleButton1.TabIndex = 94
        Me.SimpleButton1.Text = "Actualizar"
        '
        'LabelControl14
        '
        Me.LabelControl14.Appearance.Font = New System.Drawing.Font("Tahoma", 10.25!)
        Me.LabelControl14.Appearance.Options.UseFont = True
        Me.LabelControl14.Location = New System.Drawing.Point(6, 29)
        Me.LabelControl14.Name = "LabelControl14"
        Me.LabelControl14.Size = New System.Drawing.Size(246, 17)
        Me.LabelControl14.TabIndex = 93
        Me.LabelControl14.Text = "Seleccione el archivo para el nuevo plan:"
        '
        'BE_PDF
        '
        Me.BE_PDF.Location = New System.Drawing.Point(257, 26)
        Me.BE_PDF.Name = "BE_PDF"
        Me.BE_PDF.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 10.25!)
        Me.BE_PDF.Properties.Appearance.Options.UseFont = True
        Me.BE_PDF.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton})
        Me.BE_PDF.Size = New System.Drawing.Size(581, 23)
        Me.BE_PDF.TabIndex = 92
        '
        'XtraTabPage2
        '
        Me.XtraTabPage2.Controls.Add(Me.GroupControl3)
        Me.XtraTabPage2.Name = "XtraTabPage2"
        Me.XtraTabPage2.Size = New System.Drawing.Size(1175, 730)
        Me.XtraTabPage2.Text = "Carga seriales WO"
        '
        'GroupControl3
        '
        Me.GroupControl3.Appearance.Font = New System.Drawing.Font("Tahoma", 10.25!)
        Me.GroupControl3.Appearance.Options.UseFont = True
        Me.GroupControl3.AppearanceCaption.Font = New System.Drawing.Font("Tahoma", 10.25!)
        Me.GroupControl3.AppearanceCaption.Options.UseFont = True
        Me.GroupControl3.Controls.Add(Me.gcImport)
        Me.GroupControl3.Controls.Add(Me.LabelControl4)
        Me.GroupControl3.Controls.Add(Me.btn_Import)
        Me.GroupControl3.Controls.Add(Me.ButtonEdit1)
        Me.GroupControl3.Controls.Add(Me.te_woSPN)
        Me.GroupControl3.Controls.Add(Me.de_woFEcha)
        Me.GroupControl3.Controls.Add(Me.te_woWO)
        Me.GroupControl3.Controls.Add(Me.LabelControl3)
        Me.GroupControl3.Controls.Add(Me.btn_Quita)
        Me.GroupControl3.Controls.Add(Me.btn_Agrega)
        Me.GroupControl3.Controls.Add(Me.LabelControl2)
        Me.GroupControl3.Controls.Add(Me.gcWO)
        Me.GroupControl3.Controls.Add(Me.LabelControl1)
        Me.GroupControl3.Dock = System.Windows.Forms.DockStyle.Fill
        Me.GroupControl3.Location = New System.Drawing.Point(0, 0)
        Me.GroupControl3.Name = "GroupControl3"
        Me.GroupControl3.Size = New System.Drawing.Size(1175, 730)
        Me.GroupControl3.TabIndex = 94
        Me.GroupControl3.Text = "Cargar datos WO"
        '
        'gcImport
        '
        Me.gcImport.ContextMenuStrip = Me.ContextMenuStrip1
        Me.gcImport.Location = New System.Drawing.Point(5, 144)
        Me.gcImport.MainView = Me.gvImport
        Me.gcImport.Name = "gcImport"
        Me.gcImport.Size = New System.Drawing.Size(576, 581)
        Me.gcImport.TabIndex = 106
        Me.gcImport.ViewCollection.AddRange(New DevExpress.XtraGrid.Views.Base.BaseView() {Me.gvImport})
        '
        'gvImport
        '
        Me.gvImport.Appearance.GroupPanel.Font = New System.Drawing.Font("Tahoma", 8.2!)
        Me.gvImport.Appearance.GroupPanel.Options.UseFont = True
        Me.gvImport.Appearance.Row.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Bold)
        Me.gvImport.Appearance.Row.Options.UseFont = True
        Me.gvImport.GridControl = Me.gcImport
        Me.gvImport.Name = "gvImport"
        Me.gvImport.OptionsBehavior.Editable = False
        Me.gvImport.OptionsView.ShowAutoFilterRow = True
        Me.gvImport.OptionsView.ShowGroupPanel = False
        '
        'LabelControl4
        '
        Me.LabelControl4.Appearance.Font = New System.Drawing.Font("Tahoma", 11.25!)
        Me.LabelControl4.Appearance.Options.UseFont = True
        Me.LabelControl4.Location = New System.Drawing.Point(9, 38)
        Me.LabelControl4.Name = "LabelControl4"
        Me.LabelControl4.Size = New System.Drawing.Size(75, 18)
        Me.LabelControl4.TabIndex = 105
        Me.LabelControl4.Text = "Plantilla WO"
        '
        'btn_Import
        '
        Me.btn_Import.Appearance.Font = New System.Drawing.Font("Tahoma", 10.25!)
        Me.btn_Import.Appearance.Options.UseFont = True
        Me.btn_Import.Location = New System.Drawing.Point(453, 107)
        Me.btn_Import.Name = "btn_Import"
        Me.btn_Import.Size = New System.Drawing.Size(128, 30)
        Me.btn_Import.TabIndex = 104
        Me.btn_Import.Text = "Importar"
        '
        'ButtonEdit1
        '
        Me.ButtonEdit1.Location = New System.Drawing.Point(107, 36)
        Me.ButtonEdit1.Name = "ButtonEdit1"
        Me.ButtonEdit1.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 10.25!)
        Me.ButtonEdit1.Properties.Appearance.Options.UseFont = True
        Me.ButtonEdit1.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton})
        Me.ButtonEdit1.Size = New System.Drawing.Size(474, 23)
        Me.ButtonEdit1.TabIndex = 103
        '
        'te_woSPN
        '
        Me.te_woSPN.Location = New System.Drawing.Point(717, 73)
        Me.te_woSPN.Name = "te_woSPN"
        Me.te_woSPN.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 11.25!)
        Me.te_woSPN.Properties.Appearance.Options.UseFont = True
        Me.te_woSPN.Properties.MaxLength = 4
        Me.te_woSPN.Size = New System.Drawing.Size(107, 25)
        Me.te_woSPN.TabIndex = 102
        '
        'de_woFEcha
        '
        Me.de_woFEcha.EditValue = Nothing
        Me.de_woFEcha.Location = New System.Drawing.Point(1016, 73)
        Me.de_woFEcha.Name = "de_woFEcha"
        Me.de_woFEcha.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 11.25!)
        Me.de_woFEcha.Properties.Appearance.Options.UseFont = True
        Me.de_woFEcha.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.de_woFEcha.Properties.VistaTimeProperties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton})
        Me.de_woFEcha.Size = New System.Drawing.Size(127, 25)
        Me.de_woFEcha.TabIndex = 101
        '
        'te_woWO
        '
        Me.te_woWO.Location = New System.Drawing.Point(717, 35)
        Me.te_woWO.Name = "te_woWO"
        Me.te_woWO.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 11.25!)
        Me.te_woWO.Properties.Appearance.Options.UseFont = True
        Me.te_woWO.Size = New System.Drawing.Size(168, 25)
        Me.te_woWO.TabIndex = 100
        '
        'LabelControl3
        '
        Me.LabelControl3.Appearance.Font = New System.Drawing.Font("Tahoma", 11.25!)
        Me.LabelControl3.Appearance.Options.UseFont = True
        Me.LabelControl3.Location = New System.Drawing.Point(918, 76)
        Me.LabelControl3.Name = "LabelControl3"
        Me.LabelControl3.Size = New System.Drawing.Size(75, 18)
        Me.LabelControl3.TabIndex = 99
        Me.LabelControl3.Text = "Fecha plan:"
        '
        'btn_Quita
        '
        Me.btn_Quita.Appearance.Font = New System.Drawing.Font("Tahoma", 10.25!)
        Me.btn_Quita.Appearance.Options.UseFont = True
        Me.btn_Quita.Location = New System.Drawing.Point(1015, 107)
        Me.btn_Quita.Name = "btn_Quita"
        Me.btn_Quita.Size = New System.Drawing.Size(128, 30)
        Me.btn_Quita.TabIndex = 98
        Me.btn_Quita.Text = "Quitar"
        '
        'btn_Agrega
        '
        Me.btn_Agrega.Appearance.Font = New System.Drawing.Font("Tahoma", 10.25!)
        Me.btn_Agrega.Appearance.Options.UseFont = True
        Me.btn_Agrega.Location = New System.Drawing.Point(865, 107)
        Me.btn_Agrega.Name = "btn_Agrega"
        Me.btn_Agrega.Size = New System.Drawing.Size(128, 30)
        Me.btn_Agrega.TabIndex = 97
        Me.btn_Agrega.Text = "Agregar"
        '
        'LabelControl2
        '
        Me.LabelControl2.Appearance.Font = New System.Drawing.Font("Tahoma", 11.25!)
        Me.LabelControl2.Appearance.Options.UseFont = True
        Me.LabelControl2.Location = New System.Drawing.Point(615, 75)
        Me.LabelControl2.Name = "LabelControl2"
        Me.LabelControl2.Size = New System.Drawing.Size(91, 18)
        Me.LabelControl2.TabIndex = 96
        Me.LabelControl2.Text = "Short part no:"
        '
        'gcWO
        '
        Me.gcWO.ContextMenuStrip = Me.ContextMenuStrip1
        Me.gcWO.Location = New System.Drawing.Point(593, 143)
        Me.gcWO.MainView = Me.gvWO
        Me.gcWO.Name = "gcWO"
        Me.gcWO.Size = New System.Drawing.Size(576, 581)
        Me.gcWO.TabIndex = 95
        Me.gcWO.ViewCollection.AddRange(New DevExpress.XtraGrid.Views.Base.BaseView() {Me.gvWO})
        '
        'gvWO
        '
        Me.gvWO.Appearance.GroupPanel.Font = New System.Drawing.Font("Tahoma", 8.2!)
        Me.gvWO.Appearance.GroupPanel.Options.UseFont = True
        Me.gvWO.Appearance.Row.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Bold)
        Me.gvWO.Appearance.Row.Options.UseFont = True
        Me.gvWO.GridControl = Me.gcWO
        Me.gvWO.Name = "gvWO"
        Me.gvWO.OptionsBehavior.Editable = False
        Me.gvWO.OptionsView.ShowAutoFilterRow = True
        Me.gvWO.OptionsView.ShowGroupPanel = False
        '
        'LabelControl1
        '
        Me.LabelControl1.Appearance.Font = New System.Drawing.Font("Tahoma", 11.25!)
        Me.LabelControl1.Appearance.Options.UseFont = True
        Me.LabelControl1.Location = New System.Drawing.Point(615, 37)
        Me.LabelControl1.Name = "LabelControl1"
        Me.LabelControl1.Size = New System.Drawing.Size(30, 18)
        Me.LabelControl1.TabIndex = 93
        Me.LabelControl1.Text = "WO:"
        '
        'spaaids_admin
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1184, 761)
        Me.Controls.Add(Me.XtraTabControl1)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "spaaids_admin"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "SP AAIDS - Administracion"
        CType(Me.XtraTabControl1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.XtraTabControl1.ResumeLayout(False)
        Me.XtraTabPage1.ResumeLayout(False)
        CType(Me.GroupControl2, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupControl2.ResumeLayout(False)
        CType(Me.gc_plan, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ContextMenuStrip1.ResumeLayout(False)
        CType(Me.gv_plan, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.GroupControl1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupControl1.ResumeLayout(False)
        Me.GroupControl1.PerformLayout()
        CType(Me.gc_nw, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.gv_nw, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.BE_PDF.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        Me.XtraTabPage2.ResumeLayout(False)
        CType(Me.GroupControl3, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupControl3.ResumeLayout(False)
        Me.GroupControl3.PerformLayout()
        CType(Me.gcImport, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.gvImport, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ButtonEdit1.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.te_woSPN.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.de_woFEcha.Properties.VistaTimeProperties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.de_woFEcha.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.te_woWO.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.gcWO, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.gvWO, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents XtraTabControl1 As DevExpress.XtraTab.XtraTabControl
    Friend WithEvents XtraTabPage1 As DevExpress.XtraTab.XtraTabPage
    Friend WithEvents SaveFileDialog1 As System.Windows.Forms.SaveFileDialog
    Friend WithEvents BE_PDF As DevExpress.XtraEditors.ButtonEdit
    Friend WithEvents GroupControl1 As DevExpress.XtraEditors.GroupControl
    Friend WithEvents GroupControl2 As DevExpress.XtraEditors.GroupControl
    Friend WithEvents gc_plan As DevExpress.XtraGrid.GridControl
    Friend WithEvents ContextMenuStrip1 As System.Windows.Forms.ContextMenuStrip
    Friend WithEvents ExportarAExcelToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents gv_plan As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents SimpleButton1 As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents LabelControl14 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents gc_nw As DevExpress.XtraGrid.GridControl
    Friend WithEvents gv_nw As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents XtraTabPage2 As DevExpress.XtraTab.XtraTabPage
    Friend WithEvents GroupControl3 As DevExpress.XtraEditors.GroupControl
    Friend WithEvents gcWO As DevExpress.XtraGrid.GridControl
    Friend WithEvents gvWO As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents LabelControl1 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents te_woSPN As DevExpress.XtraEditors.TextEdit
    Friend WithEvents de_woFEcha As DevExpress.XtraEditors.DateEdit
    Friend WithEvents te_woWO As DevExpress.XtraEditors.TextEdit
    Friend WithEvents LabelControl3 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents btn_Quita As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents btn_Agrega As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents LabelControl2 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents LabelControl4 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents btn_Import As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents ButtonEdit1 As DevExpress.XtraEditors.ButtonEdit
    Friend WithEvents gcImport As DevExpress.XtraGrid.GridControl
    Friend WithEvents gvImport As DevExpress.XtraGrid.Views.Grid.GridView
End Class
