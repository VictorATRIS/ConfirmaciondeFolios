<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class aaids_solicitud_materiales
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
        Me.gc_rpt = New DevExpress.XtraGrid.GridControl
        Me.gv_rpt = New DevExpress.XtraGrid.Views.Grid.GridView
        Me.GroupControl3 = New DevExpress.XtraEditors.GroupControl
        Me.LabelControl3 = New DevExpress.XtraEditors.LabelControl
        Me.lu_estacion = New DevExpress.XtraEditors.LookUpEdit
        Me.btn_entregar = New DevExpress.XtraEditors.SimpleButton
        Me.lbl_desc = New DevExpress.XtraEditors.LabelControl
        Me.LabelControl2 = New DevExpress.XtraEditors.LabelControl
        Me.lu_circuito = New DevExpress.XtraEditors.LookUpEdit
        Me.LabelControl1 = New DevExpress.XtraEditors.LabelControl
        Me.lu_linea = New DevExpress.XtraEditors.LookUpEdit
        Me.lbl_tipo = New DevExpress.XtraEditors.LabelControl
        Me.btn_Aceptar = New DevExpress.XtraEditors.SimpleButton
        Me.TB_reloj = New System.Windows.Forms.TextBox
        Me.lbl_noparte = New DevExpress.XtraEditors.LabelControl
        Me.lbl_nombre = New DevExpress.XtraEditors.LabelControl
        Me.LabelControl9 = New DevExpress.XtraEditors.LabelControl
        Me.SimpleButton1 = New DevExpress.XtraEditors.SimpleButton
        CType(Me.gc_rpt, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.gv_rpt, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.GroupControl3, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupControl3.SuspendLayout()
        CType(Me.lu_estacion.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.lu_circuito.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.lu_linea.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'gc_rpt
        '
        Me.gc_rpt.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
                    Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.gc_rpt.Location = New System.Drawing.Point(5, 187)
        Me.gc_rpt.MainView = Me.gv_rpt
        Me.gc_rpt.Name = "gc_rpt"
        Me.gc_rpt.Size = New System.Drawing.Size(848, 327)
        Me.gc_rpt.TabIndex = 50
        Me.gc_rpt.ViewCollection.AddRange(New DevExpress.XtraGrid.Views.Base.BaseView() {Me.gv_rpt})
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
        'GroupControl3
        '
        Me.GroupControl3.AppearanceCaption.Font = New System.Drawing.Font("Tahoma", 11.25!)
        Me.GroupControl3.AppearanceCaption.Options.UseFont = True
        Me.GroupControl3.Controls.Add(Me.gc_rpt)
        Me.GroupControl3.Controls.Add(Me.LabelControl3)
        Me.GroupControl3.Controls.Add(Me.lu_estacion)
        Me.GroupControl3.Controls.Add(Me.btn_entregar)
        Me.GroupControl3.Controls.Add(Me.lbl_desc)
        Me.GroupControl3.Controls.Add(Me.LabelControl2)
        Me.GroupControl3.Controls.Add(Me.lu_circuito)
        Me.GroupControl3.Controls.Add(Me.LabelControl1)
        Me.GroupControl3.Controls.Add(Me.lu_linea)
        Me.GroupControl3.Controls.Add(Me.lbl_tipo)
        Me.GroupControl3.Controls.Add(Me.btn_Aceptar)
        Me.GroupControl3.Controls.Add(Me.TB_reloj)
        Me.GroupControl3.Controls.Add(Me.lbl_noparte)
        Me.GroupControl3.Controls.Add(Me.lbl_nombre)
        Me.GroupControl3.Controls.Add(Me.LabelControl9)
        Me.GroupControl3.Controls.Add(Me.SimpleButton1)
        Me.GroupControl3.Dock = System.Windows.Forms.DockStyle.Fill
        Me.GroupControl3.Location = New System.Drawing.Point(0, 0)
        Me.GroupControl3.Name = "GroupControl3"
        Me.GroupControl3.Size = New System.Drawing.Size(858, 519)
        Me.GroupControl3.TabIndex = 51
        Me.GroupControl3.Text = "Ingrese los datos requeridos"
        '
        'LabelControl3
        '
        Me.LabelControl3.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.LabelControl3.Appearance.Font = New System.Drawing.Font("Tahoma", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl3.Appearance.Options.UseFont = True
        Me.LabelControl3.Location = New System.Drawing.Point(16, 112)
        Me.LabelControl3.Name = "LabelControl3"
        Me.LabelControl3.Size = New System.Drawing.Size(64, 19)
        Me.LabelControl3.TabIndex = 58
        Me.LabelControl3.Text = "Estacion:"
        '
        'lu_estacion
        '
        Me.lu_estacion.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.lu_estacion.Location = New System.Drawing.Point(154, 109)
        Me.lu_estacion.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.lu_estacion.Name = "lu_estacion"
        Me.lu_estacion.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lu_estacion.Properties.Appearance.Options.UseFont = True
        Me.lu_estacion.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.lu_estacion.Properties.NullText = ""
        Me.lu_estacion.Size = New System.Drawing.Size(134, 26)
        Me.lu_estacion.TabIndex = 57
        '
        'btn_entregar
        '
        Me.btn_entregar.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.btn_entregar.Appearance.Font = New System.Drawing.Font("Tahoma", 12.25!)
        Me.btn_entregar.Appearance.Options.UseFont = True
        Me.btn_entregar.Enabled = False
        Me.btn_entregar.Location = New System.Drawing.Point(707, 84)
        Me.btn_entregar.Name = "btn_entregar"
        Me.btn_entregar.Size = New System.Drawing.Size(120, 40)
        Me.btn_entregar.TabIndex = 56
        Me.btn_entregar.Text = "Entregar"
        '
        'lbl_desc
        '
        Me.lbl_desc.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.lbl_desc.Appearance.Font = New System.Drawing.Font("Tahoma", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbl_desc.Appearance.Options.UseFont = True
        Me.lbl_desc.Location = New System.Drawing.Point(553, 174)
        Me.lbl_desc.Name = "lbl_desc"
        Me.lbl_desc.Size = New System.Drawing.Size(6, 19)
        Me.lbl_desc.TabIndex = 55
        Me.lbl_desc.Text = "-"
        Me.lbl_desc.Visible = False
        '
        'LabelControl2
        '
        Me.LabelControl2.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.LabelControl2.Appearance.Font = New System.Drawing.Font("Tahoma", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl2.Appearance.Options.UseFont = True
        Me.LabelControl2.Location = New System.Drawing.Point(16, 149)
        Me.LabelControl2.Name = "LabelControl2"
        Me.LabelControl2.Size = New System.Drawing.Size(113, 19)
        Me.LabelControl2.TabIndex = 54
        Me.LabelControl2.Text = "Comp./Circuito:"
        '
        'lu_circuito
        '
        Me.lu_circuito.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.lu_circuito.Location = New System.Drawing.Point(154, 146)
        Me.lu_circuito.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.lu_circuito.Name = "lu_circuito"
        Me.lu_circuito.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lu_circuito.Properties.Appearance.Options.UseFont = True
        Me.lu_circuito.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.lu_circuito.Properties.NullText = ""
        Me.lu_circuito.Size = New System.Drawing.Size(389, 26)
        Me.lu_circuito.TabIndex = 53
        '
        'LabelControl1
        '
        Me.LabelControl1.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.LabelControl1.Appearance.Font = New System.Drawing.Font("Tahoma", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl1.Appearance.Options.UseFont = True
        Me.LabelControl1.Location = New System.Drawing.Point(16, 74)
        Me.LabelControl1.Name = "LabelControl1"
        Me.LabelControl1.Size = New System.Drawing.Size(43, 19)
        Me.LabelControl1.TabIndex = 52
        Me.LabelControl1.Text = "Linea:"
        '
        'lu_linea
        '
        Me.lu_linea.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.lu_linea.Location = New System.Drawing.Point(154, 71)
        Me.lu_linea.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.lu_linea.Name = "lu_linea"
        Me.lu_linea.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lu_linea.Properties.Appearance.Options.UseFont = True
        Me.lu_linea.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.lu_linea.Properties.NullText = ""
        Me.lu_linea.Size = New System.Drawing.Size(389, 26)
        Me.lu_linea.TabIndex = 51
        '
        'lbl_tipo
        '
        Me.lbl_tipo.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.lbl_tipo.Appearance.Font = New System.Drawing.Font("Tahoma", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbl_tipo.Appearance.Options.UseFont = True
        Me.lbl_tipo.Location = New System.Drawing.Point(154, 174)
        Me.lbl_tipo.Name = "lbl_tipo"
        Me.lbl_tipo.Size = New System.Drawing.Size(6, 19)
        Me.lbl_tipo.TabIndex = 49
        Me.lbl_tipo.Text = "-"
        Me.lbl_tipo.Visible = False
        '
        'btn_Aceptar
        '
        Me.btn_Aceptar.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.btn_Aceptar.Appearance.Font = New System.Drawing.Font("Tahoma", 12.25!)
        Me.btn_Aceptar.Appearance.Options.UseFont = True
        Me.btn_Aceptar.Enabled = False
        Me.btn_Aceptar.Location = New System.Drawing.Point(707, 33)
        Me.btn_Aceptar.Name = "btn_Aceptar"
        Me.btn_Aceptar.Size = New System.Drawing.Size(120, 40)
        Me.btn_Aceptar.TabIndex = 43
        Me.btn_Aceptar.Text = "Solicitar"
        '
        'TB_reloj
        '
        Me.TB_reloj.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.TB_reloj.Font = New System.Drawing.Font("Tahoma", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TB_reloj.Location = New System.Drawing.Point(154, 33)
        Me.TB_reloj.MaxLength = 10
        Me.TB_reloj.Name = "TB_reloj"
        Me.TB_reloj.Size = New System.Drawing.Size(112, 27)
        Me.TB_reloj.TabIndex = 41
        '
        'lbl_noparte
        '
        Me.lbl_noparte.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.lbl_noparte.Appearance.Font = New System.Drawing.Font("Tahoma", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbl_noparte.Appearance.Options.UseFont = True
        Me.lbl_noparte.Location = New System.Drawing.Point(377, 174)
        Me.lbl_noparte.Name = "lbl_noparte"
        Me.lbl_noparte.Size = New System.Drawing.Size(5, 19)
        Me.lbl_noparte.TabIndex = 38
        Me.lbl_noparte.Text = " "
        Me.lbl_noparte.Visible = False
        '
        'lbl_nombre
        '
        Me.lbl_nombre.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.lbl_nombre.Appearance.Font = New System.Drawing.Font("Tahoma", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbl_nombre.Appearance.Options.UseFont = True
        Me.lbl_nombre.Location = New System.Drawing.Point(283, 36)
        Me.lbl_nombre.Name = "lbl_nombre"
        Me.lbl_nombre.Size = New System.Drawing.Size(5, 19)
        Me.lbl_nombre.TabIndex = 37
        Me.lbl_nombre.Text = " "
        '
        'LabelControl9
        '
        Me.LabelControl9.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.LabelControl9.Appearance.Font = New System.Drawing.Font("Tahoma", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl9.Appearance.Options.UseFont = True
        Me.LabelControl9.Location = New System.Drawing.Point(16, 36)
        Me.LabelControl9.Name = "LabelControl9"
        Me.LabelControl9.Size = New System.Drawing.Size(90, 19)
        Me.LabelControl9.TabIndex = 36
        Me.LabelControl9.Text = "No. de reloj:"
        '
        'SimpleButton1
        '
        Me.SimpleButton1.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.SimpleButton1.Appearance.Font = New System.Drawing.Font("Tahoma", 12.25!)
        Me.SimpleButton1.Appearance.Options.UseFont = True
        Me.SimpleButton1.Location = New System.Drawing.Point(707, 135)
        Me.SimpleButton1.Name = "SimpleButton1"
        Me.SimpleButton1.Size = New System.Drawing.Size(120, 40)
        Me.SimpleButton1.TabIndex = 45
        Me.SimpleButton1.Text = "Cancelar"
        '
        'aaids_solicitud_materiales
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(858, 519)
        Me.Controls.Add(Me.GroupControl3)
        Me.Name = "aaids_solicitud_materiales"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "AAIDS - Solicitud Componentes/Circuitos"
        CType(Me.gc_rpt, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.gv_rpt, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.GroupControl3, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupControl3.ResumeLayout(False)
        Me.GroupControl3.PerformLayout()
        CType(Me.lu_estacion.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.lu_circuito.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.lu_linea.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents gc_rpt As DevExpress.XtraGrid.GridControl
    Friend WithEvents gv_rpt As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents GroupControl3 As DevExpress.XtraEditors.GroupControl
    Friend WithEvents lbl_tipo As DevExpress.XtraEditors.LabelControl
    Friend WithEvents btn_Aceptar As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents TB_reloj As System.Windows.Forms.TextBox
    Friend WithEvents lbl_noparte As DevExpress.XtraEditors.LabelControl
    Friend WithEvents lbl_nombre As DevExpress.XtraEditors.LabelControl
    Friend WithEvents LabelControl9 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents SimpleButton1 As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents LabelControl2 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents lu_circuito As DevExpress.XtraEditors.LookUpEdit
    Friend WithEvents LabelControl1 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents lu_linea As DevExpress.XtraEditors.LookUpEdit
    Friend WithEvents lbl_desc As DevExpress.XtraEditors.LabelControl
    Friend WithEvents btn_entregar As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents LabelControl3 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents lu_estacion As DevExpress.XtraEditors.LookUpEdit
End Class
