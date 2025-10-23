<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class aaids_monitor_flex_matrix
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
        Me.lbl_estacion = New DevExpress.XtraEditors.LabelControl
        Me.GroupControl1 = New DevExpress.XtraEditors.GroupControl
        Me.gc_Mat = New DevExpress.XtraGrid.GridControl
        Me.gv_Mat = New DevExpress.XtraGrid.Views.Grid.GridView
        Me.LabelControl5 = New DevExpress.XtraEditors.LabelControl
        Me.LabelControl4 = New DevExpress.XtraEditors.LabelControl
        Me.LabelControl3 = New DevExpress.XtraEditors.LabelControl
        Me.LabelControl2 = New DevExpress.XtraEditors.LabelControl
        Me.LabelControl1 = New DevExpress.XtraEditors.LabelControl
        Me.lbl_Linea = New DevExpress.XtraEditors.LabelControl
        CType(Me.GroupControl1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupControl1.SuspendLayout()
        CType(Me.gc_Mat, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.gv_Mat, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'lbl_estacion
        '
        Me.lbl_estacion.Appearance.Font = New System.Drawing.Font("Tahoma", 18.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbl_estacion.Appearance.Options.UseFont = True
        Me.lbl_estacion.Location = New System.Drawing.Point(132, 62)
        Me.lbl_estacion.Name = "lbl_estacion"
        Me.lbl_estacion.Size = New System.Drawing.Size(167, 29)
        Me.lbl_estacion.TabIndex = 0
        Me.lbl_estacion.Text = "LabelControl1"
        '
        'GroupControl1
        '
        Me.GroupControl1.Controls.Add(Me.gc_Mat)
        Me.GroupControl1.Controls.Add(Me.LabelControl5)
        Me.GroupControl1.Controls.Add(Me.LabelControl4)
        Me.GroupControl1.Controls.Add(Me.LabelControl3)
        Me.GroupControl1.Controls.Add(Me.LabelControl2)
        Me.GroupControl1.Controls.Add(Me.LabelControl1)
        Me.GroupControl1.Controls.Add(Me.lbl_Linea)
        Me.GroupControl1.Controls.Add(Me.lbl_estacion)
        Me.GroupControl1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.GroupControl1.Location = New System.Drawing.Point(0, 0)
        Me.GroupControl1.Name = "GroupControl1"
        Me.GroupControl1.Size = New System.Drawing.Size(1287, 676)
        Me.GroupControl1.TabIndex = 1
        Me.GroupControl1.Text = "Operadores que pueden usarse en estacion"
        '
        'gc_Mat
        '
        Me.gc_Mat.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
                    Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.gc_Mat.Location = New System.Drawing.Point(5, 97)
        Me.gc_Mat.MainView = Me.gv_Mat
        Me.gc_Mat.Name = "gc_Mat"
        Me.gc_Mat.Size = New System.Drawing.Size(1277, 574)
        Me.gc_Mat.TabIndex = 0
        Me.gc_Mat.ViewCollection.AddRange(New DevExpress.XtraGrid.Views.Base.BaseView() {Me.gv_Mat})
        '
        'gv_Mat
        '
        Me.gv_Mat.GridControl = Me.gc_Mat
        Me.gv_Mat.Name = "gv_Mat"
        Me.gv_Mat.OptionsBehavior.Editable = False
        Me.gv_Mat.OptionsView.ShowGroupPanel = False
        '
        'LabelControl5
        '
        Me.LabelControl5.Appearance.BackColor = System.Drawing.Color.Green
        Me.LabelControl5.Appearance.Font = New System.Drawing.Font("Tahoma", 28.25!)
        Me.LabelControl5.Appearance.ForeColor = System.Drawing.Color.White
        Me.LabelControl5.Appearance.Options.UseBackColor = True
        Me.LabelControl5.Appearance.Options.UseFont = True
        Me.LabelControl5.Appearance.Options.UseForeColor = True
        Me.LabelControl5.Location = New System.Drawing.Point(149, 322)
        Me.LabelControl5.Name = "LabelControl5"
        Me.LabelControl5.Size = New System.Drawing.Size(387, 46)
        Me.LabelControl5.TabIndex = 6
        Me.LabelControl5.Text = "como punto de cambio"
        '
        'LabelControl4
        '
        Me.LabelControl4.Appearance.BackColor = System.Drawing.Color.Green
        Me.LabelControl4.Appearance.Font = New System.Drawing.Font("Tahoma", 28.25!)
        Me.LabelControl4.Appearance.ForeColor = System.Drawing.Color.White
        Me.LabelControl4.Appearance.Options.UseBackColor = True
        Me.LabelControl4.Appearance.Options.UseFont = True
        Me.LabelControl4.Appearance.Options.UseForeColor = True
        Me.LabelControl4.Location = New System.Drawing.Point(97, 270)
        Me.LabelControl4.Name = "LabelControl4"
        Me.LabelControl4.Size = New System.Drawing.Size(528, 46)
        Me.LabelControl4.TabIndex = 5
        Me.LabelControl4.Text = "Puede usar cualquier operador "
        '
        'LabelControl3
        '
        Me.LabelControl3.Appearance.Font = New System.Drawing.Font("Tahoma", 16.25!)
        Me.LabelControl3.Appearance.Options.UseFont = True
        Me.LabelControl3.Location = New System.Drawing.Point(12, 25)
        Me.LabelControl3.Name = "LabelControl3"
        Me.LabelControl3.Size = New System.Drawing.Size(60, 27)
        Me.LabelControl3.TabIndex = 4
        Me.LabelControl3.Text = "Linea:"
        '
        'LabelControl2
        '
        Me.LabelControl2.Appearance.Font = New System.Drawing.Font("Tahoma", 16.25!)
        Me.LabelControl2.Appearance.Options.UseFont = True
        Me.LabelControl2.Location = New System.Drawing.Point(12, 64)
        Me.LabelControl2.Name = "LabelControl2"
        Me.LabelControl2.Size = New System.Drawing.Size(88, 27)
        Me.LabelControl2.TabIndex = 3
        Me.LabelControl2.Text = "Estacion:"
        '
        'LabelControl1
        '
        Me.LabelControl1.Appearance.BackColor = System.Drawing.Color.Green
        Me.LabelControl1.Appearance.Font = New System.Drawing.Font("Tahoma", 28.25!)
        Me.LabelControl1.Appearance.ForeColor = System.Drawing.Color.White
        Me.LabelControl1.Appearance.Options.UseBackColor = True
        Me.LabelControl1.Appearance.Options.UseFont = True
        Me.LabelControl1.Appearance.Options.UseForeColor = True
        Me.LabelControl1.Location = New System.Drawing.Point(161, 218)
        Me.LabelControl1.Name = "LabelControl1"
        Me.LabelControl1.Size = New System.Drawing.Size(356, 46)
        Me.LabelControl1.TabIndex = 2
        Me.LabelControl1.Text = "Estacion no es critica" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10)
        '
        'lbl_Linea
        '
        Me.lbl_Linea.Appearance.Font = New System.Drawing.Font("Tahoma", 18.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbl_Linea.Appearance.Options.UseFont = True
        Me.lbl_Linea.Location = New System.Drawing.Point(132, 23)
        Me.lbl_Linea.Name = "lbl_Linea"
        Me.lbl_Linea.Size = New System.Drawing.Size(167, 29)
        Me.lbl_Linea.TabIndex = 1
        Me.lbl_Linea.Text = "LabelControl1"
        '
        'aaids_monitor_flex_matrix
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1287, 676)
        Me.Controls.Add(Me.GroupControl1)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "aaids_monitor_flex_matrix"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "AAIDS - Matriz de flexibilidad"
        CType(Me.GroupControl1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupControl1.ResumeLayout(False)
        Me.GroupControl1.PerformLayout()
        CType(Me.gc_Mat, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.gv_Mat, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents lbl_estacion As DevExpress.XtraEditors.LabelControl
    Friend WithEvents GroupControl1 As DevExpress.XtraEditors.GroupControl
    Friend WithEvents gc_Mat As DevExpress.XtraGrid.GridControl
    Friend WithEvents gv_Mat As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents lbl_Linea As DevExpress.XtraEditors.LabelControl
    Friend WithEvents LabelControl1 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents LabelControl2 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents LabelControl3 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents LabelControl5 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents LabelControl4 As DevExpress.XtraEditors.LabelControl
End Class
