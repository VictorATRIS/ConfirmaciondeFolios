<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class aaids_monitor_users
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
        Me.GroupControl4 = New DevExpress.XtraEditors.GroupControl
        Me.lbl_nombre = New DevExpress.XtraEditors.LabelControl
        Me.GC_Attend = New DevExpress.XtraGrid.GridControl
        Me.GV_Attend = New DevExpress.XtraGrid.Views.Grid.GridView
        Me.btn_quit = New DevExpress.XtraEditors.SimpleButton
        Me.CB_Fturno = New DevExpress.XtraEditors.RadioGroup
        Me.LabelControl11 = New DevExpress.XtraEditors.LabelControl
        Me.Btn_agregar = New DevExpress.XtraEditors.SimpleButton
        Me.TB_empleado = New DevExpress.XtraEditors.TextEdit
        Me.LabelControl14 = New DevExpress.XtraEditors.LabelControl
        Me.TabControl1 = New System.Windows.Forms.TabControl
        Me.TabPage1 = New System.Windows.Forms.TabPage
        Me.TabPage2 = New System.Windows.Forms.TabPage
        Me.lbl_tNombre = New DevExpress.XtraEditors.LabelControl
        Me.btn_tImportar = New DevExpress.XtraEditors.SimpleButton
        Me.te_tnoreloj = New DevExpress.XtraEditors.TextEdit
        Me.LabelControl1 = New DevExpress.XtraEditors.LabelControl
        CType(Me.GroupControl4, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupControl4.SuspendLayout()
        CType(Me.GC_Attend, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.GV_Attend, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.CB_Fturno.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TB_empleado.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.TabControl1.SuspendLayout()
        Me.TabPage1.SuspendLayout()
        Me.TabPage2.SuspendLayout()
        CType(Me.te_tnoreloj.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'GroupControl4
        '
        Me.GroupControl4.Appearance.Font = New System.Drawing.Font("Tahoma", 14.0!)
        Me.GroupControl4.Appearance.Options.UseFont = True
        Me.GroupControl4.AppearanceCaption.Font = New System.Drawing.Font("Tahoma", 11.0!)
        Me.GroupControl4.AppearanceCaption.Options.UseFont = True
        Me.GroupControl4.Controls.Add(Me.lbl_nombre)
        Me.GroupControl4.Controls.Add(Me.GC_Attend)
        Me.GroupControl4.Controls.Add(Me.btn_quit)
        Me.GroupControl4.Controls.Add(Me.CB_Fturno)
        Me.GroupControl4.Controls.Add(Me.LabelControl11)
        Me.GroupControl4.Controls.Add(Me.Btn_agregar)
        Me.GroupControl4.Controls.Add(Me.TB_empleado)
        Me.GroupControl4.Controls.Add(Me.LabelControl14)
        Me.GroupControl4.Dock = System.Windows.Forms.DockStyle.Fill
        Me.GroupControl4.Location = New System.Drawing.Point(3, 3)
        Me.GroupControl4.Name = "GroupControl4"
        Me.GroupControl4.Size = New System.Drawing.Size(370, 429)
        Me.GroupControl4.TabIndex = 5
        Me.GroupControl4.Text = "Agregar/Quitar permisos"
        '
        'lbl_nombre
        '
        Me.lbl_nombre.Appearance.Font = New System.Drawing.Font("Tahoma", 10.0!)
        Me.lbl_nombre.Appearance.Options.UseFont = True
        Me.lbl_nombre.Location = New System.Drawing.Point(157, 60)
        Me.lbl_nombre.Name = "lbl_nombre"
        Me.lbl_nombre.Size = New System.Drawing.Size(4, 16)
        Me.lbl_nombre.TabIndex = 31
        Me.lbl_nombre.Text = " "
        '
        'GC_Attend
        '
        Me.GC_Attend.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
                    Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.GC_Attend.Location = New System.Drawing.Point(7, 151)
        Me.GC_Attend.MainView = Me.GV_Attend
        Me.GC_Attend.Name = "GC_Attend"
        Me.GC_Attend.Size = New System.Drawing.Size(372, 273)
        Me.GC_Attend.TabIndex = 30
        Me.GC_Attend.ViewCollection.AddRange(New DevExpress.XtraGrid.Views.Base.BaseView() {Me.GV_Attend})
        '
        'GV_Attend
        '
        Me.GV_Attend.Appearance.HeaderPanel.Font = New System.Drawing.Font("Tahoma", 9.0!)
        Me.GV_Attend.Appearance.HeaderPanel.Options.UseFont = True
        Me.GV_Attend.Appearance.Row.Font = New System.Drawing.Font("Tahoma", 8.0!)
        Me.GV_Attend.Appearance.Row.Options.UseFont = True
        Me.GV_Attend.AppearancePrint.Row.Font = New System.Drawing.Font("Tahoma", 8.0!)
        Me.GV_Attend.AppearancePrint.Row.Options.UseFont = True
        Me.GV_Attend.GridControl = Me.GC_Attend
        Me.GV_Attend.Name = "GV_Attend"
        Me.GV_Attend.OptionsBehavior.Editable = False
        Me.GV_Attend.OptionsCustomization.AllowFilter = False
        Me.GV_Attend.OptionsCustomization.AllowGroup = False
        Me.GV_Attend.OptionsSelection.EnableAppearanceFocusedCell = False
        Me.GV_Attend.OptionsSelection.MultiSelect = True
        Me.GV_Attend.OptionsView.ShowGroupPanel = False
        Me.GV_Attend.RowHeight = 23
        '
        'btn_quit
        '
        Me.btn_quit.Appearance.Font = New System.Drawing.Font("Tahoma", 10.0!)
        Me.btn_quit.Appearance.Options.UseFont = True
        Me.btn_quit.Location = New System.Drawing.Point(242, 123)
        Me.btn_quit.Name = "btn_quit"
        Me.btn_quit.Size = New System.Drawing.Size(105, 25)
        Me.btn_quit.TabIndex = 9
        Me.btn_quit.Text = "Eliminar"
        '
        'CB_Fturno
        '
        Me.CB_Fturno.Location = New System.Drawing.Point(163, 82)
        Me.CB_Fturno.Name = "CB_Fturno"
        Me.CB_Fturno.Properties.Appearance.BackColor = System.Drawing.Color.Transparent
        Me.CB_Fturno.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.CB_Fturno.Properties.Appearance.Options.UseBackColor = True
        Me.CB_Fturno.Properties.Appearance.Options.UseFont = True
        Me.CB_Fturno.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder
        Me.CB_Fturno.Properties.Columns = 2
        Me.CB_Fturno.Properties.Items.AddRange(New DevExpress.XtraEditors.Controls.RadioGroupItem() {New DevExpress.XtraEditors.Controls.RadioGroupItem(Nothing, "Lider"), New DevExpress.XtraEditors.Controls.RadioGroupItem(Nothing, "Calidad")})
        Me.CB_Fturno.Size = New System.Drawing.Size(214, 35)
        Me.CB_Fturno.TabIndex = 8
        '
        'LabelControl11
        '
        Me.LabelControl11.Appearance.Font = New System.Drawing.Font("Tahoma", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl11.Appearance.Options.UseFont = True
        Me.LabelControl11.Location = New System.Drawing.Point(22, 87)
        Me.LabelControl11.Name = "LabelControl11"
        Me.LabelControl11.Size = New System.Drawing.Size(64, 19)
        Me.LabelControl11.TabIndex = 5
        Me.LabelControl11.Text = "Permisos"
        '
        'Btn_agregar
        '
        Me.Btn_agregar.Appearance.Font = New System.Drawing.Font("Tahoma", 10.0!)
        Me.Btn_agregar.Appearance.Options.UseFont = True
        Me.Btn_agregar.Enabled = False
        Me.Btn_agregar.Location = New System.Drawing.Point(28, 123)
        Me.Btn_agregar.Name = "Btn_agregar"
        Me.Btn_agregar.Size = New System.Drawing.Size(105, 25)
        Me.Btn_agregar.TabIndex = 6
        Me.Btn_agregar.Text = "Agregar"
        '
        'TB_empleado
        '
        Me.TB_empleado.Location = New System.Drawing.Point(157, 32)
        Me.TB_empleado.Name = "TB_empleado"
        Me.TB_empleado.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TB_empleado.Properties.Appearance.Options.UseFont = True
        Me.TB_empleado.Properties.Mask.EditMask = "d"
        Me.TB_empleado.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric
        Me.TB_empleado.Size = New System.Drawing.Size(151, 26)
        Me.TB_empleado.TabIndex = 1
        '
        'LabelControl14
        '
        Me.LabelControl14.Appearance.Font = New System.Drawing.Font("Tahoma", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl14.Appearance.Options.UseFont = True
        Me.LabelControl14.Location = New System.Drawing.Point(22, 36)
        Me.LabelControl14.Name = "LabelControl14"
        Me.LabelControl14.Size = New System.Drawing.Size(105, 19)
        Me.LabelControl14.TabIndex = 0
        Me.LabelControl14.Text = "No. empleado:"
        '
        'TabControl1
        '
        Me.TabControl1.Controls.Add(Me.TabPage1)
        Me.TabControl1.Controls.Add(Me.TabPage2)
        Me.TabControl1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.TabControl1.Location = New System.Drawing.Point(0, 0)
        Me.TabControl1.Name = "TabControl1"
        Me.TabControl1.SelectedIndex = 0
        Me.TabControl1.Size = New System.Drawing.Size(384, 461)
        Me.TabControl1.TabIndex = 6
        '
        'TabPage1
        '
        Me.TabPage1.Controls.Add(Me.GroupControl4)
        Me.TabPage1.Location = New System.Drawing.Point(4, 22)
        Me.TabPage1.Name = "TabPage1"
        Me.TabPage1.Padding = New System.Windows.Forms.Padding(3)
        Me.TabPage1.Size = New System.Drawing.Size(376, 435)
        Me.TabPage1.TabIndex = 0
        Me.TabPage1.Text = "Permisos"
        Me.TabPage1.UseVisualStyleBackColor = True
        '
        'TabPage2
        '
        Me.TabPage2.Controls.Add(Me.lbl_tNombre)
        Me.TabPage2.Controls.Add(Me.btn_tImportar)
        Me.TabPage2.Controls.Add(Me.te_tnoreloj)
        Me.TabPage2.Controls.Add(Me.LabelControl1)
        Me.TabPage2.Location = New System.Drawing.Point(4, 22)
        Me.TabPage2.Name = "TabPage2"
        Me.TabPage2.Padding = New System.Windows.Forms.Padding(3)
        Me.TabPage2.Size = New System.Drawing.Size(376, 435)
        Me.TabPage2.TabIndex = 1
        Me.TabPage2.Text = "Importar TRESS"
        Me.TabPage2.UseVisualStyleBackColor = True
        '
        'lbl_tNombre
        '
        Me.lbl_tNombre.Appearance.Font = New System.Drawing.Font("Tahoma", 11.0!)
        Me.lbl_tNombre.Appearance.Options.UseFont = True
        Me.lbl_tNombre.Location = New System.Drawing.Point(150, 179)
        Me.lbl_tNombre.Name = "lbl_tNombre"
        Me.lbl_tNombre.Size = New System.Drawing.Size(0, 18)
        Me.lbl_tNombre.TabIndex = 10
        '
        'btn_tImportar
        '
        Me.btn_tImportar.Appearance.Font = New System.Drawing.Font("Tahoma", 10.0!)
        Me.btn_tImportar.Appearance.Options.UseFont = True
        Me.btn_tImportar.Enabled = False
        Me.btn_tImportar.Location = New System.Drawing.Point(149, 221)
        Me.btn_tImportar.Name = "btn_tImportar"
        Me.btn_tImportar.Size = New System.Drawing.Size(135, 34)
        Me.btn_tImportar.TabIndex = 9
        Me.btn_tImportar.Text = "Importar"
        '
        'te_tnoreloj
        '
        Me.te_tnoreloj.Location = New System.Drawing.Point(169, 130)
        Me.te_tnoreloj.Name = "te_tnoreloj"
        Me.te_tnoreloj.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.te_tnoreloj.Properties.Appearance.Options.UseFont = True
        Me.te_tnoreloj.Properties.Mask.EditMask = "d"
        Me.te_tnoreloj.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric
        Me.te_tnoreloj.Size = New System.Drawing.Size(115, 26)
        Me.te_tnoreloj.TabIndex = 8
        '
        'LabelControl1
        '
        Me.LabelControl1.Appearance.Font = New System.Drawing.Font("Tahoma", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl1.Appearance.Options.UseFont = True
        Me.LabelControl1.Location = New System.Drawing.Point(34, 134)
        Me.LabelControl1.Name = "LabelControl1"
        Me.LabelControl1.Size = New System.Drawing.Size(105, 19)
        Me.LabelControl1.TabIndex = 7
        Me.LabelControl1.Text = "No. empleado:"
        '
        'aaids_monitor_users
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(384, 461)
        Me.Controls.Add(Me.TabControl1)
        Me.Name = "aaids_monitor_users"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "AAIDS - Administracion de usuarios"
        CType(Me.GroupControl4, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupControl4.ResumeLayout(False)
        Me.GroupControl4.PerformLayout()
        CType(Me.GC_Attend, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.GV_Attend, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.CB_Fturno.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TB_empleado.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        Me.TabControl1.ResumeLayout(False)
        Me.TabPage1.ResumeLayout(False)
        Me.TabPage2.ResumeLayout(False)
        Me.TabPage2.PerformLayout()
        CType(Me.te_tnoreloj.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents GroupControl4 As DevExpress.XtraEditors.GroupControl
    Friend WithEvents CB_Fturno As DevExpress.XtraEditors.RadioGroup
    Friend WithEvents LabelControl11 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents Btn_agregar As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents TB_empleado As DevExpress.XtraEditors.TextEdit
    Friend WithEvents LabelControl14 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents btn_quit As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents GC_Attend As DevExpress.XtraGrid.GridControl
    Friend WithEvents GV_Attend As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents lbl_nombre As DevExpress.XtraEditors.LabelControl
    Friend WithEvents TabControl1 As System.Windows.Forms.TabControl
    Friend WithEvents TabPage1 As System.Windows.Forms.TabPage
    Friend WithEvents TabPage2 As System.Windows.Forms.TabPage
    Friend WithEvents lbl_tNombre As DevExpress.XtraEditors.LabelControl
    Friend WithEvents btn_tImportar As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents te_tnoreloj As DevExpress.XtraEditors.TextEdit
    Friend WithEvents LabelControl1 As DevExpress.XtraEditors.LabelControl
End Class
