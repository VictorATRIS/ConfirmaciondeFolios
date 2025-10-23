<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class aaids_monitor_change_line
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
        CType(Me.gc1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.gv1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'gc1
        '
        Me.gc1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.gc1.Location = New System.Drawing.Point(0, 0)
        Me.gc1.MainView = Me.gv1
        Me.gc1.Name = "gc1"
        Me.gc1.Size = New System.Drawing.Size(784, 562)
        Me.gc1.TabIndex = 0
        Me.gc1.ViewCollection.AddRange(New DevExpress.XtraGrid.Views.Base.BaseView() {Me.gv1})
        '
        'gv1
        '
        Me.gv1.Appearance.HeaderPanel.Font = New System.Drawing.Font("Tahoma", 28.25!)
        Me.gv1.Appearance.HeaderPanel.Options.UseFont = True
        Me.gv1.Appearance.Row.Font = New System.Drawing.Font("Tahoma", 28.25!)
        Me.gv1.Appearance.Row.Options.UseFont = True
        Me.gv1.AppearancePrint.HeaderPanel.Font = New System.Drawing.Font("Tahoma", 18.25!)
        Me.gv1.AppearancePrint.HeaderPanel.Options.UseFont = True
        Me.gv1.AppearancePrint.Row.Font = New System.Drawing.Font("Tahoma", 18.25!)
        Me.gv1.AppearancePrint.Row.Options.UseFont = True
        Me.gv1.GridControl = Me.gc1
        Me.gv1.Name = "gv1"
        Me.gv1.OptionsBehavior.AllowAddRows = DevExpress.Utils.DefaultBoolean.[False]
        Me.gv1.OptionsBehavior.AllowDeleteRows = DevExpress.Utils.DefaultBoolean.[False]
        Me.gv1.OptionsBehavior.Editable = False
        Me.gv1.OptionsView.ShowGroupPanel = False
        '
        'aaids_monitor_change_line
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(784, 562)
        Me.Controls.Add(Me.gc1)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "aaids_monitor_change_line"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "AAIDS - Administrar lineas"
        CType(Me.gc1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.gv1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents gc1 As DevExpress.XtraGrid.GridControl
    Friend WithEvents gv1 As DevExpress.XtraGrid.Views.Grid.GridView
End Class
