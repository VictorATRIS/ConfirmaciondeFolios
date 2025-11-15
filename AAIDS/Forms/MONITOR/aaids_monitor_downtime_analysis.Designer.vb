<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class aaids_monitor_downtime_analysis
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
        Me.GC_Attend = New DevExpress.XtraGrid.GridControl
        Me.GV_Attend = New DevExpress.XtraGrid.Views.Grid.GridView
        Me.LabelControl13 = New DevExpress.XtraEditors.LabelControl
        CType(Me.GC_Attend, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.GV_Attend, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'GC_Attend
        '
        Me.GC_Attend.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
                    Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.GC_Attend.Location = New System.Drawing.Point(7, 24)
        Me.GC_Attend.MainView = Me.GV_Attend
        Me.GC_Attend.Name = "GC_Attend"
        Me.GC_Attend.Size = New System.Drawing.Size(830, 205)
        Me.GC_Attend.TabIndex = 30
        Me.GC_Attend.ViewCollection.AddRange(New DevExpress.XtraGrid.Views.Base.BaseView() {Me.GV_Attend})
        Me.GC_Attend.Visible = False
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
        'LabelControl13
        '
        Me.LabelControl13.Appearance.Font = New System.Drawing.Font("Tahoma", 11.0!)
        Me.LabelControl13.Appearance.Options.UseFont = True
        Me.LabelControl13.Location = New System.Drawing.Point(6, 4)
        Me.LabelControl13.Name = "LabelControl13"
        Me.LabelControl13.Size = New System.Drawing.Size(267, 18)
        Me.LabelControl13.TabIndex = 31
        Me.LabelControl13.Text = "Tiempos muertos mayores a 25 minutos"
        '
        'aaids_monitor_downtime_analysis
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(845, 414)
        Me.Controls.Add(Me.LabelControl13)
        Me.Controls.Add(Me.GC_Attend)
        Me.Name = "aaids_monitor_downtime_analysis"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "AAIDS - Analisis de tiempo muerto"
        CType(Me.GC_Attend, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.GV_Attend, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents GC_Attend As DevExpress.XtraGrid.GridControl
    Friend WithEvents GV_Attend As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents LabelControl13 As DevExpress.XtraEditors.LabelControl
End Class
