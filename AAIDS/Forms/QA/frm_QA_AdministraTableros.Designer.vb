<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frm_QA_AdministraTableros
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
        Me.btn_carga = New DevExpress.XtraEditors.SimpleButton
        Me.gc_consulta = New DevExpress.XtraGrid.GridControl
        Me.gv_consulta = New DevExpress.XtraGrid.Views.Grid.GridView
        Me.GridView4 = New DevExpress.XtraGrid.Views.Grid.GridView
        Me.GridView5 = New DevExpress.XtraGrid.Views.Grid.GridView
        Me.lbl_lin = New System.Windows.Forms.Label
        Me.lbl_total = New System.Windows.Forms.Label
        Me.btn_quit = New DevExpress.XtraEditors.SimpleButton
        Me.btn_add = New DevExpress.XtraEditors.SimpleButton
        Me.Panel1 = New System.Windows.Forms.Panel
        Me.Label1 = New System.Windows.Forms.Label
        Me.tb_pwd = New System.Windows.Forms.TextBox
        CType(Me.gc_consulta, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.gv_consulta, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.GridView4, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.GridView5, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel1.SuspendLayout()
        Me.SuspendLayout()
        '
        'btn_carga
        '
        Me.btn_carga.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.btn_carga.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btn_carga.Appearance.Options.UseFont = True
        Me.btn_carga.Location = New System.Drawing.Point(496, 508)
        Me.btn_carga.Name = "btn_carga"
        Me.btn_carga.Size = New System.Drawing.Size(123, 30)
        Me.btn_carga.TabIndex = 138
        Me.btn_carga.Text = "Terminar"
        '
        'gc_consulta
        '
        Me.gc_consulta.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.gc_consulta.Location = New System.Drawing.Point(15, 72)
        Me.gc_consulta.MainView = Me.gv_consulta
        Me.gc_consulta.Name = "gc_consulta"
        Me.gc_consulta.Size = New System.Drawing.Size(604, 430)
        Me.gc_consulta.TabIndex = 137
        Me.gc_consulta.ViewCollection.AddRange(New DevExpress.XtraGrid.Views.Base.BaseView() {Me.gv_consulta, Me.GridView4, Me.GridView5})
        '
        'gv_consulta
        '
        Me.gv_consulta.GridControl = Me.gc_consulta
        Me.gv_consulta.Name = "gv_consulta"
        Me.gv_consulta.OptionsCustomization.AllowGroup = False
        Me.gv_consulta.OptionsSelection.MultiSelect = True
        Me.gv_consulta.OptionsView.ShowGroupPanel = False
        '
        'GridView4
        '
        Me.GridView4.GridControl = Me.gc_consulta
        Me.GridView4.Name = "GridView4"
        '
        'GridView5
        '
        Me.GridView5.GridControl = Me.gc_consulta
        Me.GridView5.Name = "GridView5"
        '
        'lbl_lin
        '
        Me.lbl_lin.AutoSize = True
        Me.lbl_lin.Font = New System.Drawing.Font("Tahoma", 10.25!)
        Me.lbl_lin.Location = New System.Drawing.Point(12, 12)
        Me.lbl_lin.Name = "lbl_lin"
        Me.lbl_lin.Size = New System.Drawing.Size(39, 17)
        Me.lbl_lin.TabIndex = 139
        Me.lbl_lin.Text = "linea:"
        '
        'lbl_total
        '
        Me.lbl_total.AutoSize = True
        Me.lbl_total.Font = New System.Drawing.Font("Tahoma", 10.25!)
        Me.lbl_total.Location = New System.Drawing.Point(12, 44)
        Me.lbl_total.Name = "lbl_total"
        Me.lbl_total.Size = New System.Drawing.Size(95, 17)
        Me.lbl_total.TabIndex = 141
        Me.lbl_total.Text = "Total tableros:"
        '
        'btn_quit
        '
        Me.btn_quit.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.btn_quit.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btn_quit.Appearance.Options.UseFont = True
        Me.btn_quit.Location = New System.Drawing.Point(552, 36)
        Me.btn_quit.Name = "btn_quit"
        Me.btn_quit.Size = New System.Drawing.Size(67, 30)
        Me.btn_quit.TabIndex = 142
        Me.btn_quit.Text = "Quitar 1"
        '
        'btn_add
        '
        Me.btn_add.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.btn_add.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btn_add.Appearance.Options.UseFont = True
        Me.btn_add.Location = New System.Drawing.Point(479, 36)
        Me.btn_add.Name = "btn_add"
        Me.btn_add.Size = New System.Drawing.Size(67, 30)
        Me.btn_add.TabIndex = 143
        Me.btn_add.Text = "Agregar 1"
        '
        'Panel1
        '
        Me.Panel1.BackColor = System.Drawing.Color.Gainsboro
        Me.Panel1.Controls.Add(Me.Label1)
        Me.Panel1.Controls.Add(Me.tb_pwd)
        Me.Panel1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Panel1.Location = New System.Drawing.Point(0, 0)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(631, 541)
        Me.Panel1.TabIndex = 144
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Tahoma", 12.25!)
        Me.Label1.Location = New System.Drawing.Point(251, 196)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(137, 21)
        Me.Label1.TabIndex = 1
        Me.Label1.Text = "Ingrese su clave:"
        '
        'tb_pwd
        '
        Me.tb_pwd.Font = New System.Drawing.Font("Tahoma", 11.25!)
        Me.tb_pwd.Location = New System.Drawing.Point(255, 247)
        Me.tb_pwd.Name = "tb_pwd"
        Me.tb_pwd.PasswordChar = Global.Microsoft.VisualBasic.ChrW(42)
        Me.tb_pwd.Size = New System.Drawing.Size(133, 26)
        Me.tb_pwd.TabIndex = 0
        '
        'frm_QA_AdministraTableros
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(631, 541)
        Me.Controls.Add(Me.Panel1)
        Me.Controls.Add(Me.btn_add)
        Me.Controls.Add(Me.btn_quit)
        Me.Controls.Add(Me.lbl_total)
        Me.Controls.Add(Me.lbl_lin)
        Me.Controls.Add(Me.btn_carga)
        Me.Controls.Add(Me.gc_consulta)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "frm_QA_AdministraTableros"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Administrar tableros lineas"
        CType(Me.gc_consulta, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.gv_consulta, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.GridView4, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.GridView5, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel1.ResumeLayout(False)
        Me.Panel1.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents btn_carga As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents gc_consulta As DevExpress.XtraGrid.GridControl
    Friend WithEvents gv_consulta As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents GridView4 As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents GridView5 As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents lbl_lin As System.Windows.Forms.Label
    Friend WithEvents lbl_total As System.Windows.Forms.Label
    Friend WithEvents btn_quit As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents btn_add As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents tb_pwd As System.Windows.Forms.TextBox
End Class
