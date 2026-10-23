<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frm_tabla_resultados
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
        Me.lbl_grafica = New DevExpress.XtraEditors.LabelControl
        Me.gc_datos = New DevExpress.XtraGrid.GridControl
        Me.ContextMenuStrip1 = New System.Windows.Forms.ContextMenuStrip(Me.components)
        Me.TMMesAnteriorToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem
        Me.gv_datos = New DevExpress.XtraGrid.Views.Grid.GridView
        Me.GridView2 = New DevExpress.XtraGrid.Views.Grid.GridView
        Me.GridView1 = New DevExpress.XtraGrid.Views.Grid.GridView
        Me.LabelControl2 = New DevExpress.XtraEditors.LabelControl
        CType(Me.gc_datos, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.ContextMenuStrip1.SuspendLayout()
        CType(Me.gv_datos, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.GridView2, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.GridView1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'lbl_grafica
        '
        Me.lbl_grafica.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lbl_grafica.Appearance.BackColor = System.Drawing.Color.MidnightBlue
        Me.lbl_grafica.Appearance.Font = New System.Drawing.Font("Tahoma", 18.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbl_grafica.Appearance.ForeColor = System.Drawing.Color.White
        Me.lbl_grafica.Appearance.Options.UseBackColor = True
        Me.lbl_grafica.Appearance.Options.UseFont = True
        Me.lbl_grafica.Appearance.Options.UseForeColor = True
        Me.lbl_grafica.Appearance.Options.UseTextOptions = True
        Me.lbl_grafica.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center
        Me.lbl_grafica.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None
        Me.lbl_grafica.Location = New System.Drawing.Point(1, 0)
        Me.lbl_grafica.Name = "lbl_grafica"
        Me.lbl_grafica.Size = New System.Drawing.Size(1005, 29)
        Me.lbl_grafica.TabIndex = 127
        Me.lbl_grafica.Text = "Grafica"
        '
        'gc_datos
        '
        Me.gc_datos.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
                    Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.gc_datos.ContextMenuStrip = Me.ContextMenuStrip1
        Me.gc_datos.Location = New System.Drawing.Point(1, 28)
        Me.gc_datos.MainView = Me.gv_datos
        Me.gc_datos.Name = "gc_datos"
        Me.gc_datos.Size = New System.Drawing.Size(1005, 399)
        Me.gc_datos.TabIndex = 126
        Me.gc_datos.ViewCollection.AddRange(New DevExpress.XtraGrid.Views.Base.BaseView() {Me.gv_datos, Me.GridView2, Me.GridView1})
        '
        'ContextMenuStrip1
        '
        Me.ContextMenuStrip1.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.TMMesAnteriorToolStripMenuItem})
        Me.ContextMenuStrip1.Name = "ContextMenuStrip1"
        Me.ContextMenuStrip1.Size = New System.Drawing.Size(209, 26)
        '
        'TMMesAnteriorToolStripMenuItem
        '
        Me.TMMesAnteriorToolStripMenuItem.Name = "TMMesAnteriorToolStripMenuItem"
        Me.TMMesAnteriorToolStripMenuItem.Size = New System.Drawing.Size(208, 22)
        Me.TMMesAnteriorToolStripMenuItem.Text = "Revisar Detalles Operador"
        '
        'gv_datos
        '
        Me.gv_datos.GridControl = Me.gc_datos
        Me.gv_datos.Name = "gv_datos"
        Me.gv_datos.OptionsBehavior.Editable = False
        Me.gv_datos.OptionsCustomization.AllowGroup = False
        Me.gv_datos.OptionsSelection.MultiSelect = True
        Me.gv_datos.OptionsView.ShowGroupPanel = False
        '
        'GridView2
        '
        Me.GridView2.GridControl = Me.gc_datos
        Me.GridView2.Name = "GridView2"
        '
        'GridView1
        '
        Me.GridView1.GridControl = Me.gc_datos
        Me.GridView1.Name = "GridView1"
        '
        'LabelControl2
        '
        Me.LabelControl2.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.LabelControl2.Appearance.BackColor = System.Drawing.Color.MidnightBlue
        Me.LabelControl2.Appearance.Font = New System.Drawing.Font("Tahoma", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl2.Appearance.ForeColor = System.Drawing.Color.White
        Me.LabelControl2.Appearance.Options.UseBackColor = True
        Me.LabelControl2.Appearance.Options.UseFont = True
        Me.LabelControl2.Appearance.Options.UseForeColor = True
        Me.LabelControl2.ImeMode = System.Windows.Forms.ImeMode.NoControl
        Me.LabelControl2.Location = New System.Drawing.Point(985, 4)
        Me.LabelControl2.Name = "LabelControl2"
        Me.LabelControl2.Size = New System.Drawing.Size(10, 18)
        Me.LabelControl2.TabIndex = 143
        Me.LabelControl2.Text = "X"
        '
        'frm_tabla_resultados
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1006, 428)
        Me.Controls.Add(Me.LabelControl2)
        Me.Controls.Add(Me.lbl_grafica)
        Me.Controls.Add(Me.gc_datos)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "frm_tabla_resultados"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "frm_tabla_resultados"
        CType(Me.gc_datos, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ContextMenuStrip1.ResumeLayout(False)
        CType(Me.gv_datos, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.GridView2, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.GridView1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents lbl_grafica As DevExpress.XtraEditors.LabelControl
    Friend WithEvents gc_datos As DevExpress.XtraGrid.GridControl
    Friend WithEvents gv_datos As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents GridView2 As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents GridView1 As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents LabelControl2 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents ContextMenuStrip1 As System.Windows.Forms.ContextMenuStrip
    Friend WithEvents TMMesAnteriorToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
End Class
