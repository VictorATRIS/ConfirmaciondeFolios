<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class aaids_monitor_absence_rpt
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
        Me.gc1 = New DevExpress.XtraGrid.GridControl
        Me.gv1 = New DevExpress.XtraGrid.Views.Grid.GridView
        Me.lbl_Nombre = New DevExpress.XtraEditors.LabelControl
        Me.lbl_total = New DevExpress.XtraEditors.LabelControl
        CType(Me.gc1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.gv1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'gc1
        '
        Me.gc1.EmbeddedNavigator.Margin = New System.Windows.Forms.Padding(4)
        Me.gc1.Location = New System.Drawing.Point(-1, 43)
        Me.gc1.MainView = Me.gv1
        Me.gc1.Margin = New System.Windows.Forms.Padding(4)
        Me.gc1.Name = "gc1"
        Me.gc1.Size = New System.Drawing.Size(1086, 428)
        Me.gc1.TabIndex = 0
        Me.gc1.ViewCollection.AddRange(New DevExpress.XtraGrid.Views.Base.BaseView() {Me.gv1})
        '
        'gv1
        '
        Me.gv1.GridControl = Me.gc1
        Me.gv1.Name = "gv1"
        Me.gv1.OptionsView.ShowGroupPanel = False
        '
        'lbl_Nombre
        '
        Me.lbl_Nombre.Appearance.Font = New System.Drawing.Font("Tahoma", 12.25!)
        Me.lbl_Nombre.Appearance.Options.UseFont = True
        Me.lbl_Nombre.Location = New System.Drawing.Point(24, 13)
        Me.lbl_Nombre.Margin = New System.Windows.Forms.Padding(4)
        Me.lbl_Nombre.Name = "lbl_Nombre"
        Me.lbl_Nombre.Size = New System.Drawing.Size(98, 19)
        Me.lbl_Nombre.TabIndex = 1
        Me.lbl_Nombre.Text = "LabelControl1"
        '
        'lbl_total
        '
        Me.lbl_total.Appearance.Font = New System.Drawing.Font("Tahoma", 12.25!)
        Me.lbl_total.Appearance.Options.UseFont = True
        Me.lbl_total.Location = New System.Drawing.Point(834, 16)
        Me.lbl_total.Margin = New System.Windows.Forms.Padding(4)
        Me.lbl_total.Name = "lbl_total"
        Me.lbl_total.Size = New System.Drawing.Size(98, 19)
        Me.lbl_total.TabIndex = 2
        Me.lbl_total.Text = "LabelControl1"
        '
        'aaids_monitor_absence_rpt
        '
        Me.Appearance.Font = New System.Drawing.Font("Tahoma", 12.25!)
        Me.Appearance.Options.UseFont = True
        Me.AutoScaleDimensions = New System.Drawing.SizeF(9.0!, 19.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1084, 462)
        Me.Controls.Add(Me.lbl_total)
        Me.Controls.Add(Me.lbl_Nombre)
        Me.Controls.Add(Me.gc1)
        Me.Margin = New System.Windows.Forms.Padding(4)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "aaids_monitor_absence_rpt"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "AAIDS - Resumen faltas"
        CType(Me.gc1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.gv1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents gc1 As DevExpress.XtraGrid.GridControl
    Friend WithEvents gv1 As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents lbl_Nombre As DevExpress.XtraEditors.LabelControl
    Friend WithEvents lbl_total As DevExpress.XtraEditors.LabelControl
End Class
