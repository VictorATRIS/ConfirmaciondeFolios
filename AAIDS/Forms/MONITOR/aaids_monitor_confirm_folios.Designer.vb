<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class aaids_monitor_confirm_folios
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
        Me.LabelControl1 = New DevExpress.XtraEditors.LabelControl
        Me.LabelControl2 = New DevExpress.XtraEditors.LabelControl
        Me.gpc_folios_pendientes = New DevExpress.XtraEditors.GroupControl
        Me.gc_folios = New DevExpress.XtraGrid.GridControl
        Me.ContextMenuStrip1 = New System.Windows.Forms.ContextMenuStrip(Me.components)
        Me.AsignarUbicacionToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem
        Me.gv_folios = New DevExpress.XtraGrid.Views.Grid.GridView
        Me.GridView2 = New DevExpress.XtraGrid.Views.Grid.GridView
        Me.GridView1 = New DevExpress.XtraGrid.Views.Grid.GridView
        Me.btn_consulta = New DevExpress.XtraEditors.SimpleButton
        Me.txt_Nreloj = New DevExpress.XtraEditors.TextEdit
        Me.txt_folio = New DevExpress.XtraEditors.TextEdit
        Me.lbl_nombre = New DevExpress.XtraEditors.LabelControl
        Me.LabelControl3 = New DevExpress.XtraEditors.LabelControl
        Me.lu_ubi = New DevExpress.XtraEditors.LookUpEdit
        CType(Me.gpc_folios_pendientes, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.gpc_folios_pendientes.SuspendLayout()
        CType(Me.gc_folios, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.ContextMenuStrip1.SuspendLayout()
        CType(Me.gv_folios, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.GridView2, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.GridView1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txt_Nreloj.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txt_folio.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.lu_ubi.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Timer1
        '
        Me.Timer1.Interval = 1000
        '
        'LabelControl1
        '
        Me.LabelControl1.Appearance.Font = New System.Drawing.Font("Tahoma", 11.25!)
        Me.LabelControl1.Appearance.Options.UseFont = True
        Me.LabelControl1.Location = New System.Drawing.Point(12, 12)
        Me.LabelControl1.Name = "LabelControl1"
        Me.LabelControl1.Size = New System.Drawing.Size(59, 18)
        Me.LabelControl1.TabIndex = 141
        Me.LabelControl1.Text = "No.Reloj:"
        '
        'LabelControl2
        '
        Me.LabelControl2.Appearance.Font = New System.Drawing.Font("Tahoma", 11.25!)
        Me.LabelControl2.Appearance.Options.UseFont = True
        Me.LabelControl2.Location = New System.Drawing.Point(38, 47)
        Me.LabelControl2.Name = "LabelControl2"
        Me.LabelControl2.Size = New System.Drawing.Size(33, 18)
        Me.LabelControl2.TabIndex = 142
        Me.LabelControl2.Text = "Folio:"
        '
        'gpc_folios_pendientes
        '
        Me.gpc_folios_pendientes.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.gpc_folios_pendientes.Controls.Add(Me.gc_folios)
        Me.gpc_folios_pendientes.Location = New System.Drawing.Point(0, 86)
        Me.gpc_folios_pendientes.Name = "gpc_folios_pendientes"
        Me.gpc_folios_pendientes.Size = New System.Drawing.Size(790, 503)
        Me.gpc_folios_pendientes.TabIndex = 143
        Me.gpc_folios_pendientes.Text = "Folios Pendientes"
        '
        'gc_folios
        '
        Me.gc_folios.ContextMenuStrip = Me.ContextMenuStrip1
        Me.gc_folios.Dock = System.Windows.Forms.DockStyle.Fill
        Me.gc_folios.Location = New System.Drawing.Point(2, 20)
        Me.gc_folios.MainView = Me.gv_folios
        Me.gc_folios.Name = "gc_folios"
        Me.gc_folios.Size = New System.Drawing.Size(786, 481)
        Me.gc_folios.TabIndex = 17
        Me.gc_folios.ViewCollection.AddRange(New DevExpress.XtraGrid.Views.Base.BaseView() {Me.gv_folios, Me.GridView2, Me.GridView1})
        '
        'ContextMenuStrip1
        '
        Me.ContextMenuStrip1.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.AsignarUbicacionToolStripMenuItem})
        Me.ContextMenuStrip1.Name = "ContextMenuStrip1"
        Me.ContextMenuStrip1.Size = New System.Drawing.Size(171, 26)
        '
        'AsignarUbicacionToolStripMenuItem
        '
        Me.AsignarUbicacionToolStripMenuItem.Name = "AsignarUbicacionToolStripMenuItem"
        Me.AsignarUbicacionToolStripMenuItem.Size = New System.Drawing.Size(170, 22)
        Me.AsignarUbicacionToolStripMenuItem.Text = "Asignar Ubicacion"
        '
        'gv_folios
        '
        Me.gv_folios.GridControl = Me.gc_folios
        Me.gv_folios.Name = "gv_folios"
        Me.gv_folios.OptionsBehavior.Editable = False
        Me.gv_folios.OptionsCustomization.AllowGroup = False
        Me.gv_folios.OptionsMenu.EnableFooterMenu = False
        Me.gv_folios.OptionsSelection.MultiSelect = True
        Me.gv_folios.OptionsView.ShowAutoFilterRow = True
        Me.gv_folios.OptionsView.ShowFooter = True
        Me.gv_folios.OptionsView.ShowGroupPanel = False
        '
        'GridView2
        '
        Me.GridView2.GridControl = Me.gc_folios
        Me.GridView2.Name = "GridView2"
        '
        'GridView1
        '
        Me.GridView1.GridControl = Me.gc_folios
        Me.GridView1.Name = "GridView1"
        '
        'btn_consulta
        '
        Me.btn_consulta.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.btn_consulta.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btn_consulta.Appearance.Options.UseFont = True
        Me.btn_consulta.Location = New System.Drawing.Point(655, 57)
        Me.btn_consulta.Name = "btn_consulta"
        Me.btn_consulta.Size = New System.Drawing.Size(123, 25)
        Me.btn_consulta.TabIndex = 144
        Me.btn_consulta.Text = "Consultar"
        '
        'txt_Nreloj
        '
        Me.txt_Nreloj.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.txt_Nreloj.Location = New System.Drawing.Point(77, 8)
        Me.txt_Nreloj.Name = "txt_Nreloj"
        Me.txt_Nreloj.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 12.25!)
        Me.txt_Nreloj.Properties.Appearance.Options.UseFont = True
        Me.txt_Nreloj.Properties.MaxLength = 50
        Me.txt_Nreloj.Size = New System.Drawing.Size(112, 26)
        Me.txt_Nreloj.TabIndex = 145
        '
        'txt_folio
        '
        Me.txt_folio.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.txt_folio.Enabled = False
        Me.txt_folio.Location = New System.Drawing.Point(77, 43)
        Me.txt_folio.Name = "txt_folio"
        Me.txt_folio.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 12.25!)
        Me.txt_folio.Properties.Appearance.Options.UseFont = True
        Me.txt_folio.Properties.MaxLength = 50
        Me.txt_folio.Size = New System.Drawing.Size(162, 26)
        Me.txt_folio.TabIndex = 146
        '
        'lbl_nombre
        '
        Me.lbl_nombre.Appearance.Font = New System.Drawing.Font("Tahoma", 11.25!)
        Me.lbl_nombre.Appearance.Options.UseFont = True
        Me.lbl_nombre.Location = New System.Drawing.Point(195, 12)
        Me.lbl_nombre.Name = "lbl_nombre"
        Me.lbl_nombre.Size = New System.Drawing.Size(0, 18)
        Me.lbl_nombre.TabIndex = 147
        '
        'LabelControl3
        '
        Me.LabelControl3.Appearance.Font = New System.Drawing.Font("Tahoma", 11.25!)
        Me.LabelControl3.Appearance.Options.UseFont = True
        Me.LabelControl3.Location = New System.Drawing.Point(636, 2)
        Me.LabelControl3.Name = "LabelControl3"
        Me.LabelControl3.Size = New System.Drawing.Size(65, 18)
        Me.LabelControl3.TabIndex = 148
        Me.LabelControl3.Text = "Ubicacion:"
        Me.LabelControl3.Visible = False
        '
        'lu_ubi
        '
        Me.lu_ubi.EditValue = ""
        Me.lu_ubi.Location = New System.Drawing.Point(644, 26)
        Me.lu_ubi.Name = "lu_ubi"
        Me.lu_ubi.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lu_ubi.Properties.Appearance.Options.UseFont = True
        Me.lu_ubi.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.lu_ubi.Properties.NullText = ""
        Me.lu_ubi.Size = New System.Drawing.Size(134, 25)
        Me.lu_ubi.TabIndex = 150
        Me.lu_ubi.Visible = False
        '
        'aaids_monitor_confirm_folios
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(790, 589)
        Me.Controls.Add(Me.lbl_nombre)
        Me.Controls.Add(Me.btn_consulta)
        Me.Controls.Add(Me.lu_ubi)
        Me.Controls.Add(Me.LabelControl2)
        Me.Controls.Add(Me.LabelControl3)
        Me.Controls.Add(Me.txt_folio)
        Me.Controls.Add(Me.txt_Nreloj)
        Me.Controls.Add(Me.gpc_folios_pendientes)
        Me.Controls.Add(Me.LabelControl1)
        Me.Name = "aaids_monitor_confirm_folios"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Confirmacion de folios"
        CType(Me.gpc_folios_pendientes, System.ComponentModel.ISupportInitialize).EndInit()
        Me.gpc_folios_pendientes.ResumeLayout(False)
        CType(Me.gc_folios, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ContextMenuStrip1.ResumeLayout(False)
        CType(Me.gv_folios, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.GridView2, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.GridView1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txt_Nreloj.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txt_folio.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.lu_ubi.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents Timer1 As System.Windows.Forms.Timer
    Friend WithEvents LabelControl1 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents LabelControl2 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents gpc_folios_pendientes As DevExpress.XtraEditors.GroupControl
    Friend WithEvents btn_consulta As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents txt_Nreloj As DevExpress.XtraEditors.TextEdit
    Friend WithEvents txt_folio As DevExpress.XtraEditors.TextEdit
    Friend WithEvents gc_folios As DevExpress.XtraGrid.GridControl
    Friend WithEvents gv_folios As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents GridView2 As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents GridView1 As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents lbl_nombre As DevExpress.XtraEditors.LabelControl
    Friend WithEvents LabelControl3 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents ContextMenuStrip1 As System.Windows.Forms.ContextMenuStrip
    Friend WithEvents AsignarUbicacionToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents lu_ubi As DevExpress.XtraEditors.LookUpEdit
End Class
