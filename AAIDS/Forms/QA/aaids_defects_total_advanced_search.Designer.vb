<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class aaids_defects_total_advanced_search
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
        Me.XtraTabControl2 = New DevExpress.XtraTab.XtraTabControl
        Me.Tpage_consulta_linea = New DevExpress.XtraTab.XtraTabPage
        Me.CB_consultas_linea_planta = New DevExpress.XtraEditors.ComboBoxEdit
        Me.LabelControl1 = New DevExpress.XtraEditors.LabelControl
        Me.CB_consultas_linea = New DevExpress.XtraEditors.ComboBoxEdit
        Me.Date_consultas_linea_fin = New DevExpress.XtraEditors.DateEdit
        Me.LabelControl2 = New DevExpress.XtraEditors.LabelControl
        Me.CB_consultas_turno = New DevExpress.XtraEditors.ComboBoxEdit
        Me.LabelControl19 = New DevExpress.XtraEditors.LabelControl
        Me.Date_consultas_linea_inicio = New DevExpress.XtraEditors.DateEdit
        Me.LabelControl18 = New DevExpress.XtraEditors.LabelControl
        Me.LabelControl17 = New DevExpress.XtraEditors.LabelControl
        Me.TPage_consulta_arnes = New DevExpress.XtraTab.XtraTabPage
        Me.CB_consultas_arnes_planta = New DevExpress.XtraEditors.ComboBoxEdit
        Me.LabelControl4 = New DevExpress.XtraEditors.LabelControl
        Me.TB_consultas_arnes = New DevExpress.XtraEditors.TextEdit
        Me.LabelControl13 = New DevExpress.XtraEditors.LabelControl
        Me.TPage_consulta_defecto = New DevExpress.XtraTab.XtraTabPage
        Me.CB_consultas_defecto_planta = New DevExpress.XtraEditors.ComboBoxEdit
        Me.LabelControl3 = New DevExpress.XtraEditors.LabelControl
        Me.CB_consultas_defecto = New DevExpress.XtraEditors.LookUpEdit
        Me.LabelControl33 = New DevExpress.XtraEditors.LabelControl
        Me.Date_consultas_defecto_ffin = New DevExpress.XtraEditors.DateEdit
        Me.LabelControl20 = New DevExpress.XtraEditors.LabelControl
        Me.Date_consultas_defecto_finicio = New DevExpress.XtraEditors.DateEdit
        Me.LabelControl27 = New DevExpress.XtraEditors.LabelControl
        Me.TPage_consulta_operador = New DevExpress.XtraTab.XtraTabPage
        Me.CB_consultas_operador_planta = New DevExpress.XtraEditors.ComboBoxEdit
        Me.LabelControl5 = New DevExpress.XtraEditors.LabelControl
        Me.TB_consultas_operador = New DevExpress.XtraEditors.TextEdit
        Me.LabelControl6 = New DevExpress.XtraEditors.LabelControl
        Me.Btn_consultar = New DevExpress.XtraEditors.SimpleButton
        Me.Grid_consultas = New DevExpress.XtraGrid.GridControl
        Me.GridView_consultas = New DevExpress.XtraGrid.Views.Grid.GridView
        Me.GridView2 = New DevExpress.XtraGrid.Views.Grid.GridView
        Me.Btn_exportar = New DevExpress.XtraEditors.SimpleButton
        CType(Me.XtraTabControl2, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.XtraTabControl2.SuspendLayout()
        Me.Tpage_consulta_linea.SuspendLayout()
        CType(Me.CB_consultas_linea_planta.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.CB_consultas_linea.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Date_consultas_linea_fin.Properties.VistaTimeProperties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Date_consultas_linea_fin.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.CB_consultas_turno.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Date_consultas_linea_inicio.Properties.VistaTimeProperties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Date_consultas_linea_inicio.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.TPage_consulta_arnes.SuspendLayout()
        CType(Me.CB_consultas_arnes_planta.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TB_consultas_arnes.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.TPage_consulta_defecto.SuspendLayout()
        CType(Me.CB_consultas_defecto_planta.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.CB_consultas_defecto.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Date_consultas_defecto_ffin.Properties.VistaTimeProperties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Date_consultas_defecto_ffin.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Date_consultas_defecto_finicio.Properties.VistaTimeProperties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Date_consultas_defecto_finicio.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.TPage_consulta_operador.SuspendLayout()
        CType(Me.CB_consultas_operador_planta.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TB_consultas_operador.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Grid_consultas, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.GridView_consultas, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.GridView2, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'XtraTabControl2
        '
        Me.XtraTabControl2.Dock = System.Windows.Forms.DockStyle.Top
        Me.XtraTabControl2.Location = New System.Drawing.Point(0, 0)
        Me.XtraTabControl2.Margin = New System.Windows.Forms.Padding(2, 3, 2, 3)
        Me.XtraTabControl2.Name = "XtraTabControl2"
        Me.XtraTabControl2.SelectedTabPage = Me.Tpage_consulta_linea
        Me.XtraTabControl2.Size = New System.Drawing.Size(844, 153)
        Me.XtraTabControl2.TabIndex = 3
        Me.XtraTabControl2.TabPages.AddRange(New DevExpress.XtraTab.XtraTabPage() {Me.Tpage_consulta_linea, Me.TPage_consulta_arnes, Me.TPage_consulta_defecto, Me.TPage_consulta_operador})
        '
        'Tpage_consulta_linea
        '
        Me.Tpage_consulta_linea.Controls.Add(Me.CB_consultas_linea_planta)
        Me.Tpage_consulta_linea.Controls.Add(Me.LabelControl1)
        Me.Tpage_consulta_linea.Controls.Add(Me.CB_consultas_linea)
        Me.Tpage_consulta_linea.Controls.Add(Me.Date_consultas_linea_fin)
        Me.Tpage_consulta_linea.Controls.Add(Me.LabelControl2)
        Me.Tpage_consulta_linea.Controls.Add(Me.CB_consultas_turno)
        Me.Tpage_consulta_linea.Controls.Add(Me.LabelControl19)
        Me.Tpage_consulta_linea.Controls.Add(Me.Date_consultas_linea_inicio)
        Me.Tpage_consulta_linea.Controls.Add(Me.LabelControl18)
        Me.Tpage_consulta_linea.Controls.Add(Me.LabelControl17)
        Me.Tpage_consulta_linea.Margin = New System.Windows.Forms.Padding(2, 3, 2, 3)
        Me.Tpage_consulta_linea.Name = "Tpage_consulta_linea"
        Me.Tpage_consulta_linea.Size = New System.Drawing.Size(835, 122)
        Me.Tpage_consulta_linea.Text = "Por linea"
        '
        'CB_consultas_linea_planta
        '
        Me.CB_consultas_linea_planta.EditValue = "SAU"
        Me.CB_consultas_linea_planta.Location = New System.Drawing.Point(279, 68)
        Me.CB_consultas_linea_planta.Name = "CB_consultas_linea_planta"
        Me.CB_consultas_linea_planta.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.CB_consultas_linea_planta.Properties.Items.AddRange(New Object() {"SAU", "MAZ", "CUE", "FIM", "SNP", "TEP"})
        Me.CB_consultas_linea_planta.Size = New System.Drawing.Size(82, 20)
        Me.CB_consultas_linea_planta.TabIndex = 24
        '
        'LabelControl1
        '
        Me.LabelControl1.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Bold)
        Me.LabelControl1.Appearance.Options.UseFont = True
        Me.LabelControl1.Location = New System.Drawing.Point(235, 71)
        Me.LabelControl1.Margin = New System.Windows.Forms.Padding(2, 3, 2, 3)
        Me.LabelControl1.Name = "LabelControl1"
        Me.LabelControl1.Size = New System.Drawing.Size(39, 13)
        Me.LabelControl1.TabIndex = 23
        Me.LabelControl1.Text = "Planta:"
        '
        'CB_consultas_linea
        '
        Me.CB_consultas_linea.Location = New System.Drawing.Point(48, 22)
        Me.CB_consultas_linea.Margin = New System.Windows.Forms.Padding(2, 3, 2, 3)
        Me.CB_consultas_linea.Name = "CB_consultas_linea"
        Me.CB_consultas_linea.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.CB_consultas_linea.Size = New System.Drawing.Size(278, 20)
        Me.CB_consultas_linea.TabIndex = 22
        '
        'Date_consultas_linea_fin
        '
        Me.Date_consultas_linea_fin.EditValue = Nothing
        Me.Date_consultas_linea_fin.Location = New System.Drawing.Point(635, 22)
        Me.Date_consultas_linea_fin.Margin = New System.Windows.Forms.Padding(2, 3, 2, 3)
        Me.Date_consultas_linea_fin.Name = "Date_consultas_linea_fin"
        Me.Date_consultas_linea_fin.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.Date_consultas_linea_fin.Properties.VistaDisplayMode = DevExpress.Utils.DefaultBoolean.[True]
        Me.Date_consultas_linea_fin.Properties.VistaTimeProperties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton})
        Me.Date_consultas_linea_fin.Size = New System.Drawing.Size(156, 20)
        Me.Date_consultas_linea_fin.TabIndex = 21
        '
        'LabelControl2
        '
        Me.LabelControl2.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Bold)
        Me.LabelControl2.Appearance.Options.UseFont = True
        Me.LabelControl2.Location = New System.Drawing.Point(598, 25)
        Me.LabelControl2.Margin = New System.Windows.Forms.Padding(2, 3, 2, 3)
        Me.LabelControl2.Name = "LabelControl2"
        Me.LabelControl2.Size = New System.Drawing.Size(31, 13)
        Me.LabelControl2.TabIndex = 20
        Me.LabelControl2.Text = "F. Fin:"
        '
        'CB_consultas_turno
        '
        Me.CB_consultas_turno.EditValue = "1"
        Me.CB_consultas_turno.Location = New System.Drawing.Point(48, 68)
        Me.CB_consultas_turno.Margin = New System.Windows.Forms.Padding(2, 3, 2, 3)
        Me.CB_consultas_turno.Name = "CB_consultas_turno"
        Me.CB_consultas_turno.Properties.Appearance.Options.UseTextOptions = True
        Me.CB_consultas_turno.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center
        Me.CB_consultas_turno.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.CB_consultas_turno.Properties.Items.AddRange(New Object() {"1", "2", "Ambos"})
        Me.CB_consultas_turno.Size = New System.Drawing.Size(100, 20)
        Me.CB_consultas_turno.TabIndex = 19
        '
        'LabelControl19
        '
        Me.LabelControl19.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Bold)
        Me.LabelControl19.Appearance.Options.UseFont = True
        Me.LabelControl19.Location = New System.Drawing.Point(6, 71)
        Me.LabelControl19.Margin = New System.Windows.Forms.Padding(2, 3, 2, 3)
        Me.LabelControl19.Name = "LabelControl19"
        Me.LabelControl19.Size = New System.Drawing.Size(36, 13)
        Me.LabelControl19.TabIndex = 18
        Me.LabelControl19.Text = "Turno:"
        '
        'Date_consultas_linea_inicio
        '
        Me.Date_consultas_linea_inicio.EditValue = Nothing
        Me.Date_consultas_linea_inicio.Location = New System.Drawing.Point(400, 22)
        Me.Date_consultas_linea_inicio.Margin = New System.Windows.Forms.Padding(2, 3, 2, 3)
        Me.Date_consultas_linea_inicio.Name = "Date_consultas_linea_inicio"
        Me.Date_consultas_linea_inicio.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.Date_consultas_linea_inicio.Properties.VistaDisplayMode = DevExpress.Utils.DefaultBoolean.[True]
        Me.Date_consultas_linea_inicio.Properties.VistaTimeProperties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton})
        Me.Date_consultas_linea_inicio.Size = New System.Drawing.Size(156, 20)
        Me.Date_consultas_linea_inicio.TabIndex = 17
        '
        'LabelControl18
        '
        Me.LabelControl18.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Bold)
        Me.LabelControl18.Appearance.Options.UseFont = True
        Me.LabelControl18.Location = New System.Drawing.Point(348, 25)
        Me.LabelControl18.Margin = New System.Windows.Forms.Padding(2, 3, 2, 3)
        Me.LabelControl18.Name = "LabelControl18"
        Me.LabelControl18.Size = New System.Drawing.Size(46, 13)
        Me.LabelControl18.TabIndex = 16
        Me.LabelControl18.Text = "F. Inicio:"
        '
        'LabelControl17
        '
        Me.LabelControl17.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Bold)
        Me.LabelControl17.Appearance.Options.UseFont = True
        Me.LabelControl17.Location = New System.Drawing.Point(6, 25)
        Me.LabelControl17.Margin = New System.Windows.Forms.Padding(2, 3, 2, 3)
        Me.LabelControl17.Name = "LabelControl17"
        Me.LabelControl17.Size = New System.Drawing.Size(33, 13)
        Me.LabelControl17.TabIndex = 14
        Me.LabelControl17.Text = "Linea:"
        '
        'TPage_consulta_arnes
        '
        Me.TPage_consulta_arnes.Controls.Add(Me.CB_consultas_arnes_planta)
        Me.TPage_consulta_arnes.Controls.Add(Me.LabelControl4)
        Me.TPage_consulta_arnes.Controls.Add(Me.TB_consultas_arnes)
        Me.TPage_consulta_arnes.Controls.Add(Me.LabelControl13)
        Me.TPage_consulta_arnes.Margin = New System.Windows.Forms.Padding(2, 3, 2, 3)
        Me.TPage_consulta_arnes.Name = "TPage_consulta_arnes"
        Me.TPage_consulta_arnes.Size = New System.Drawing.Size(835, 122)
        Me.TPage_consulta_arnes.Text = "Por arnes"
        '
        'CB_consultas_arnes_planta
        '
        Me.CB_consultas_arnes_planta.EditValue = "SAU"
        Me.CB_consultas_arnes_planta.Location = New System.Drawing.Point(271, 43)
        Me.CB_consultas_arnes_planta.Name = "CB_consultas_arnes_planta"
        Me.CB_consultas_arnes_planta.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.CB_consultas_arnes_planta.Properties.Items.AddRange(New Object() {"SAU", "MAZ", "CUE", "FIM", "SNP", "TEP"})
        Me.CB_consultas_arnes_planta.Size = New System.Drawing.Size(82, 20)
        Me.CB_consultas_arnes_planta.TabIndex = 26
        '
        'LabelControl4
        '
        Me.LabelControl4.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Bold)
        Me.LabelControl4.Appearance.Options.UseFont = True
        Me.LabelControl4.Location = New System.Drawing.Point(227, 46)
        Me.LabelControl4.Margin = New System.Windows.Forms.Padding(2, 3, 2, 3)
        Me.LabelControl4.Name = "LabelControl4"
        Me.LabelControl4.Size = New System.Drawing.Size(39, 13)
        Me.LabelControl4.TabIndex = 25
        Me.LabelControl4.Text = "Planta:"
        '
        'TB_consultas_arnes
        '
        Me.TB_consultas_arnes.Location = New System.Drawing.Point(452, 43)
        Me.TB_consultas_arnes.Margin = New System.Windows.Forms.Padding(2, 3, 2, 3)
        Me.TB_consultas_arnes.Name = "TB_consultas_arnes"
        Me.TB_consultas_arnes.Size = New System.Drawing.Size(180, 20)
        Me.TB_consultas_arnes.TabIndex = 1
        '
        'LabelControl13
        '
        Me.LabelControl13.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Bold)
        Me.LabelControl13.Appearance.Options.UseFont = True
        Me.LabelControl13.Location = New System.Drawing.Point(395, 46)
        Me.LabelControl13.Margin = New System.Windows.Forms.Padding(2, 3, 2, 3)
        Me.LabelControl13.Name = "LabelControl13"
        Me.LabelControl13.Size = New System.Drawing.Size(36, 13)
        Me.LabelControl13.TabIndex = 0
        Me.LabelControl13.Text = "Arnes:"
        '
        'TPage_consulta_defecto
        '
        Me.TPage_consulta_defecto.Controls.Add(Me.CB_consultas_defecto_planta)
        Me.TPage_consulta_defecto.Controls.Add(Me.LabelControl3)
        Me.TPage_consulta_defecto.Controls.Add(Me.CB_consultas_defecto)
        Me.TPage_consulta_defecto.Controls.Add(Me.LabelControl33)
        Me.TPage_consulta_defecto.Controls.Add(Me.Date_consultas_defecto_ffin)
        Me.TPage_consulta_defecto.Controls.Add(Me.LabelControl20)
        Me.TPage_consulta_defecto.Controls.Add(Me.Date_consultas_defecto_finicio)
        Me.TPage_consulta_defecto.Controls.Add(Me.LabelControl27)
        Me.TPage_consulta_defecto.Margin = New System.Windows.Forms.Padding(2, 3, 2, 3)
        Me.TPage_consulta_defecto.Name = "TPage_consulta_defecto"
        Me.TPage_consulta_defecto.Size = New System.Drawing.Size(835, 122)
        Me.TPage_consulta_defecto.Text = "Por Defecto"
        '
        'CB_consultas_defecto_planta
        '
        Me.CB_consultas_defecto_planta.EditValue = "SAU"
        Me.CB_consultas_defecto_planta.Location = New System.Drawing.Point(73, 81)
        Me.CB_consultas_defecto_planta.Name = "CB_consultas_defecto_planta"
        Me.CB_consultas_defecto_planta.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.CB_consultas_defecto_planta.Properties.Items.AddRange(New Object() {"SAU", "MAZ", "CUE", "FIM", "SNP", "TEP"})
        Me.CB_consultas_defecto_planta.Size = New System.Drawing.Size(82, 20)
        Me.CB_consultas_defecto_planta.TabIndex = 31
        '
        'LabelControl3
        '
        Me.LabelControl3.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Bold)
        Me.LabelControl3.Appearance.Options.UseFont = True
        Me.LabelControl3.Location = New System.Drawing.Point(28, 84)
        Me.LabelControl3.Margin = New System.Windows.Forms.Padding(2, 3, 2, 3)
        Me.LabelControl3.Name = "LabelControl3"
        Me.LabelControl3.Size = New System.Drawing.Size(39, 13)
        Me.LabelControl3.TabIndex = 30
        Me.LabelControl3.Text = "Planta:"
        '
        'CB_consultas_defecto
        '
        Me.CB_consultas_defecto.Location = New System.Drawing.Point(73, 38)
        Me.CB_consultas_defecto.Margin = New System.Windows.Forms.Padding(2, 3, 2, 3)
        Me.CB_consultas_defecto.Name = "CB_consultas_defecto"
        Me.CB_consultas_defecto.Properties.Appearance.Options.UseTextOptions = True
        Me.CB_consultas_defecto.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center
        Me.CB_consultas_defecto.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.CB_consultas_defecto.Size = New System.Drawing.Size(176, 20)
        Me.CB_consultas_defecto.TabIndex = 29
        '
        'LabelControl33
        '
        Me.LabelControl33.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Bold)
        Me.LabelControl33.Appearance.Options.UseFont = True
        Me.LabelControl33.Location = New System.Drawing.Point(20, 41)
        Me.LabelControl33.Margin = New System.Windows.Forms.Padding(2, 3, 2, 3)
        Me.LabelControl33.Name = "LabelControl33"
        Me.LabelControl33.Size = New System.Drawing.Size(47, 13)
        Me.LabelControl33.TabIndex = 28
        Me.LabelControl33.Text = "Defecto:"
        '
        'Date_consultas_defecto_ffin
        '
        Me.Date_consultas_defecto_ffin.EditValue = Nothing
        Me.Date_consultas_defecto_ffin.Location = New System.Drawing.Point(638, 38)
        Me.Date_consultas_defecto_ffin.Margin = New System.Windows.Forms.Padding(2, 3, 2, 3)
        Me.Date_consultas_defecto_ffin.Name = "Date_consultas_defecto_ffin"
        Me.Date_consultas_defecto_ffin.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.Date_consultas_defecto_ffin.Properties.VistaDisplayMode = DevExpress.Utils.DefaultBoolean.[True]
        Me.Date_consultas_defecto_ffin.Properties.VistaTimeProperties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton})
        Me.Date_consultas_defecto_ffin.Size = New System.Drawing.Size(156, 20)
        Me.Date_consultas_defecto_ffin.TabIndex = 27
        '
        'LabelControl20
        '
        Me.LabelControl20.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Bold)
        Me.LabelControl20.Appearance.Options.UseFont = True
        Me.LabelControl20.Location = New System.Drawing.Point(598, 41)
        Me.LabelControl20.Margin = New System.Windows.Forms.Padding(2, 3, 2, 3)
        Me.LabelControl20.Name = "LabelControl20"
        Me.LabelControl20.Size = New System.Drawing.Size(31, 13)
        Me.LabelControl20.TabIndex = 26
        Me.LabelControl20.Text = "F. Fin:"
        '
        'Date_consultas_defecto_finicio
        '
        Me.Date_consultas_defecto_finicio.EditValue = Nothing
        Me.Date_consultas_defecto_finicio.Location = New System.Drawing.Point(354, 38)
        Me.Date_consultas_defecto_finicio.Margin = New System.Windows.Forms.Padding(2, 3, 2, 3)
        Me.Date_consultas_defecto_finicio.Name = "Date_consultas_defecto_finicio"
        Me.Date_consultas_defecto_finicio.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.Date_consultas_defecto_finicio.Properties.VistaDisplayMode = DevExpress.Utils.DefaultBoolean.[True]
        Me.Date_consultas_defecto_finicio.Properties.VistaTimeProperties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton})
        Me.Date_consultas_defecto_finicio.Size = New System.Drawing.Size(156, 20)
        Me.Date_consultas_defecto_finicio.TabIndex = 25
        '
        'LabelControl27
        '
        Me.LabelControl27.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Bold)
        Me.LabelControl27.Appearance.Options.UseFont = True
        Me.LabelControl27.Location = New System.Drawing.Point(301, 41)
        Me.LabelControl27.Margin = New System.Windows.Forms.Padding(2, 3, 2, 3)
        Me.LabelControl27.Name = "LabelControl27"
        Me.LabelControl27.Size = New System.Drawing.Size(46, 13)
        Me.LabelControl27.TabIndex = 24
        Me.LabelControl27.Text = "F. Inicio:"
        '
        'TPage_consulta_operador
        '
        Me.TPage_consulta_operador.Controls.Add(Me.CB_consultas_operador_planta)
        Me.TPage_consulta_operador.Controls.Add(Me.LabelControl5)
        Me.TPage_consulta_operador.Controls.Add(Me.TB_consultas_operador)
        Me.TPage_consulta_operador.Controls.Add(Me.LabelControl6)
        Me.TPage_consulta_operador.Name = "TPage_consulta_operador"
        Me.TPage_consulta_operador.Size = New System.Drawing.Size(835, 122)
        Me.TPage_consulta_operador.Text = "Por Operador"
        '
        'CB_consultas_operador_planta
        '
        Me.CB_consultas_operador_planta.EditValue = "SAU"
        Me.CB_consultas_operador_planta.Location = New System.Drawing.Point(289, 41)
        Me.CB_consultas_operador_planta.Name = "CB_consultas_operador_planta"
        Me.CB_consultas_operador_planta.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.CB_consultas_operador_planta.Properties.Items.AddRange(New Object() {"SAU", "MAZ", "CUE", "FIM", "SNP", "TEP"})
        Me.CB_consultas_operador_planta.Size = New System.Drawing.Size(82, 20)
        Me.CB_consultas_operador_planta.TabIndex = 28
        '
        'LabelControl5
        '
        Me.LabelControl5.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Bold)
        Me.LabelControl5.Appearance.Options.UseFont = True
        Me.LabelControl5.Location = New System.Drawing.Point(245, 44)
        Me.LabelControl5.Margin = New System.Windows.Forms.Padding(2, 3, 2, 3)
        Me.LabelControl5.Name = "LabelControl5"
        Me.LabelControl5.Size = New System.Drawing.Size(39, 13)
        Me.LabelControl5.TabIndex = 27
        Me.LabelControl5.Text = "Planta:"
        '
        'TB_consultas_operador
        '
        Me.TB_consultas_operador.Location = New System.Drawing.Point(475, 41)
        Me.TB_consultas_operador.Margin = New System.Windows.Forms.Padding(2, 3, 2, 3)
        Me.TB_consultas_operador.Name = "TB_consultas_operador"
        Me.TB_consultas_operador.Size = New System.Drawing.Size(110, 20)
        Me.TB_consultas_operador.TabIndex = 3
        '
        'LabelControl6
        '
        Me.LabelControl6.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Bold)
        Me.LabelControl6.Appearance.Options.UseFont = True
        Me.LabelControl6.Location = New System.Drawing.Point(415, 44)
        Me.LabelControl6.Margin = New System.Windows.Forms.Padding(2, 3, 2, 3)
        Me.LabelControl6.Name = "LabelControl6"
        Me.LabelControl6.Size = New System.Drawing.Size(56, 13)
        Me.LabelControl6.TabIndex = 2
        Me.LabelControl6.Text = "Operador:"
        '
        'Btn_consultar
        '
        Me.Btn_consultar.Location = New System.Drawing.Point(255, 409)
        Me.Btn_consultar.Name = "Btn_consultar"
        Me.Btn_consultar.Size = New System.Drawing.Size(142, 36)
        Me.Btn_consultar.TabIndex = 4
        Me.Btn_consultar.Text = "Consultar"
        '
        'Grid_consultas
        '
        Me.Grid_consultas.EmbeddedNavigator.Margin = New System.Windows.Forms.Padding(2, 3, 2, 3)
        Me.Grid_consultas.Location = New System.Drawing.Point(0, 152)
        Me.Grid_consultas.MainView = Me.GridView_consultas
        Me.Grid_consultas.Margin = New System.Windows.Forms.Padding(2, 3, 2, 3)
        Me.Grid_consultas.Name = "Grid_consultas"
        Me.Grid_consultas.Size = New System.Drawing.Size(844, 251)
        Me.Grid_consultas.TabIndex = 5
        Me.Grid_consultas.ViewCollection.AddRange(New DevExpress.XtraGrid.Views.Base.BaseView() {Me.GridView_consultas, Me.GridView2})
        '
        'GridView_consultas
        '
        Me.GridView_consultas.GridControl = Me.Grid_consultas
        Me.GridView_consultas.Name = "GridView_consultas"
        Me.GridView_consultas.OptionsBehavior.Editable = False
        Me.GridView_consultas.OptionsSelection.MultiSelect = True
        Me.GridView_consultas.OptionsView.EnableAppearanceEvenRow = True
        Me.GridView_consultas.OptionsView.ShowGroupPanel = False
        Me.GridView_consultas.PaintStyleName = "Office2003"
        '
        'GridView2
        '
        Me.GridView2.GridControl = Me.Grid_consultas
        Me.GridView2.Name = "GridView2"
        '
        'Btn_exportar
        '
        Me.Btn_exportar.Location = New System.Drawing.Point(455, 409)
        Me.Btn_exportar.Margin = New System.Windows.Forms.Padding(2, 3, 2, 3)
        Me.Btn_exportar.Name = "Btn_exportar"
        Me.Btn_exportar.Size = New System.Drawing.Size(152, 34)
        Me.Btn_exportar.TabIndex = 9
        Me.Btn_exportar.Text = "Exportar"
        '
        'aaids_defects_total_advanced_search
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(844, 449)
        Me.Controls.Add(Me.Btn_exportar)
        Me.Controls.Add(Me.Grid_consultas)
        Me.Controls.Add(Me.Btn_consultar)
        Me.Controls.Add(Me.XtraTabControl2)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "aaids_defects_total_advanced_search"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Busqueda Avanzada"
        CType(Me.XtraTabControl2, System.ComponentModel.ISupportInitialize).EndInit()
        Me.XtraTabControl2.ResumeLayout(False)
        Me.Tpage_consulta_linea.ResumeLayout(False)
        Me.Tpage_consulta_linea.PerformLayout()
        CType(Me.CB_consultas_linea_planta.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.CB_consultas_linea.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Date_consultas_linea_fin.Properties.VistaTimeProperties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Date_consultas_linea_fin.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.CB_consultas_turno.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Date_consultas_linea_inicio.Properties.VistaTimeProperties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Date_consultas_linea_inicio.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        Me.TPage_consulta_arnes.ResumeLayout(False)
        Me.TPage_consulta_arnes.PerformLayout()
        CType(Me.CB_consultas_arnes_planta.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TB_consultas_arnes.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        Me.TPage_consulta_defecto.ResumeLayout(False)
        Me.TPage_consulta_defecto.PerformLayout()
        CType(Me.CB_consultas_defecto_planta.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.CB_consultas_defecto.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Date_consultas_defecto_ffin.Properties.VistaTimeProperties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Date_consultas_defecto_ffin.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Date_consultas_defecto_finicio.Properties.VistaTimeProperties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Date_consultas_defecto_finicio.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        Me.TPage_consulta_operador.ResumeLayout(False)
        Me.TPage_consulta_operador.PerformLayout()
        CType(Me.CB_consultas_operador_planta.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TB_consultas_operador.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Grid_consultas, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.GridView_consultas, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.GridView2, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents XtraTabControl2 As DevExpress.XtraTab.XtraTabControl
    Friend WithEvents Tpage_consulta_linea As DevExpress.XtraTab.XtraTabPage
    Friend WithEvents CB_consultas_linea As DevExpress.XtraEditors.ComboBoxEdit
    Friend WithEvents Date_consultas_linea_fin As DevExpress.XtraEditors.DateEdit
    Friend WithEvents LabelControl2 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents CB_consultas_turno As DevExpress.XtraEditors.ComboBoxEdit
    Friend WithEvents LabelControl19 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents Date_consultas_linea_inicio As DevExpress.XtraEditors.DateEdit
    Friend WithEvents LabelControl18 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents LabelControl17 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents TPage_consulta_arnes As DevExpress.XtraTab.XtraTabPage
    Friend WithEvents TB_consultas_arnes As DevExpress.XtraEditors.TextEdit
    Friend WithEvents LabelControl13 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents TPage_consulta_defecto As DevExpress.XtraTab.XtraTabPage
    Friend WithEvents CB_consultas_defecto As DevExpress.XtraEditors.LookUpEdit
    Friend WithEvents LabelControl33 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents Date_consultas_defecto_ffin As DevExpress.XtraEditors.DateEdit
    Friend WithEvents LabelControl20 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents Date_consultas_defecto_finicio As DevExpress.XtraEditors.DateEdit
    Friend WithEvents LabelControl27 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents TPage_consulta_operador As DevExpress.XtraTab.XtraTabPage
    Friend WithEvents TB_consultas_operador As DevExpress.XtraEditors.TextEdit
    Friend WithEvents LabelControl6 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents Btn_consultar As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents Grid_consultas As DevExpress.XtraGrid.GridControl
    Friend WithEvents GridView_consultas As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents GridView2 As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents Btn_exportar As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents CB_consultas_linea_planta As DevExpress.XtraEditors.ComboBoxEdit
    Friend WithEvents LabelControl1 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents CB_consultas_defecto_planta As DevExpress.XtraEditors.ComboBoxEdit
    Friend WithEvents LabelControl3 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents CB_consultas_arnes_planta As DevExpress.XtraEditors.ComboBoxEdit
    Friend WithEvents LabelControl4 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents CB_consultas_operador_planta As DevExpress.XtraEditors.ComboBoxEdit
    Friend WithEvents LabelControl5 As DevExpress.XtraEditors.LabelControl
End Class
