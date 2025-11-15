<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class aaids_monitor_comments_report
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
        Me.gpc_abnormal = New DevExpress.XtraEditors.GroupControl
        Me.btn_excel = New DevExpress.XtraEditors.SimpleButton
        Me.gc_consulta = New DevExpress.XtraGrid.GridControl
        Me.gv_consulta = New DevExpress.XtraGrid.Views.Grid.GridView
        Me.GridView4 = New DevExpress.XtraGrid.Views.Grid.GridView
        Me.GridView5 = New DevExpress.XtraGrid.Views.Grid.GridView
        Me.LabelControl11 = New DevExpress.XtraEditors.LabelControl
        Me.de2 = New DevExpress.XtraEditors.DateEdit
        Me.LabelControl14 = New DevExpress.XtraEditors.LabelControl
        Me.de1 = New DevExpress.XtraEditors.DateEdit
        Me.btn_cons = New DevExpress.XtraEditors.SimpleButton
        CType(Me.gpc_abnormal, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.gpc_abnormal.SuspendLayout()
        CType(Me.gc_consulta, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.gv_consulta, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.GridView4, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.GridView5, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.de2.Properties.VistaTimeProperties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.de2.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.de1.Properties.VistaTimeProperties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.de1.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'gpc_abnormal
        '
        Me.gpc_abnormal.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.Simple
        Me.gpc_abnormal.Controls.Add(Me.btn_excel)
        Me.gpc_abnormal.Controls.Add(Me.gc_consulta)
        Me.gpc_abnormal.Controls.Add(Me.LabelControl11)
        Me.gpc_abnormal.Controls.Add(Me.de2)
        Me.gpc_abnormal.Controls.Add(Me.LabelControl14)
        Me.gpc_abnormal.Controls.Add(Me.de1)
        Me.gpc_abnormal.Controls.Add(Me.btn_cons)
        Me.gpc_abnormal.Dock = System.Windows.Forms.DockStyle.Fill
        Me.gpc_abnormal.Location = New System.Drawing.Point(0, 0)
        Me.gpc_abnormal.Name = "gpc_abnormal"
        Me.gpc_abnormal.Size = New System.Drawing.Size(1347, 763)
        Me.gpc_abnormal.TabIndex = 18
        Me.gpc_abnormal.Text = "Reporte de comentarios"
        '
        'btn_excel
        '
        Me.btn_excel.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btn_excel.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btn_excel.Appearance.Options.UseFont = True
        Me.btn_excel.Location = New System.Drawing.Point(1212, 32)
        Me.btn_excel.Name = "btn_excel"
        Me.btn_excel.Size = New System.Drawing.Size(123, 30)
        Me.btn_excel.TabIndex = 157
        Me.btn_excel.Text = "Enviar a Excel"
        '
        'gc_consulta
        '
        Me.gc_consulta.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
                    Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.gc_consulta.Location = New System.Drawing.Point(0, 76)
        Me.gc_consulta.MainView = Me.gv_consulta
        Me.gc_consulta.Name = "gc_consulta"
        Me.gc_consulta.Size = New System.Drawing.Size(1347, 687)
        Me.gc_consulta.TabIndex = 156
        Me.gc_consulta.ViewCollection.AddRange(New DevExpress.XtraGrid.Views.Base.BaseView() {Me.gv_consulta, Me.GridView4, Me.GridView5})
        '
        'gv_consulta
        '
        Me.gv_consulta.GridControl = Me.gc_consulta
        Me.gv_consulta.Name = "gv_consulta"
        Me.gv_consulta.OptionsBehavior.Editable = False
        Me.gv_consulta.OptionsCustomization.AllowGroup = False
        Me.gv_consulta.OptionsSelection.MultiSelect = True
        Me.gv_consulta.OptionsView.ShowAutoFilterRow = True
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
        'LabelControl11
        '
        Me.LabelControl11.Appearance.Font = New System.Drawing.Font("Tahoma", 11.25!)
        Me.LabelControl11.Appearance.Options.UseFont = True
        Me.LabelControl11.Location = New System.Drawing.Point(206, 41)
        Me.LabelControl11.Name = "LabelControl11"
        Me.LabelControl11.Size = New System.Drawing.Size(14, 18)
        Me.LabelControl11.TabIndex = 155
        Me.LabelControl11.Text = "A:"
        '
        'de2
        '
        Me.de2.EditValue = Nothing
        Me.de2.Location = New System.Drawing.Point(226, 38)
        Me.de2.Name = "de2"
        Me.de2.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 11.0!)
        Me.de2.Properties.Appearance.Options.UseFont = True
        Me.de2.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.de2.Properties.VistaTimeProperties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton})
        Me.de2.Size = New System.Drawing.Size(149, 24)
        Me.de2.TabIndex = 154
        '
        'LabelControl14
        '
        Me.LabelControl14.Appearance.Font = New System.Drawing.Font("Tahoma", 11.25!)
        Me.LabelControl14.Appearance.Options.UseFont = True
        Me.LabelControl14.Location = New System.Drawing.Point(4, 41)
        Me.LabelControl14.Name = "LabelControl14"
        Me.LabelControl14.Size = New System.Drawing.Size(23, 18)
        Me.LabelControl14.TabIndex = 153
        Me.LabelControl14.Text = "De:"
        '
        'de1
        '
        Me.de1.EditValue = Nothing
        Me.de1.Location = New System.Drawing.Point(33, 38)
        Me.de1.Name = "de1"
        Me.de1.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 11.0!)
        Me.de1.Properties.Appearance.Options.UseFont = True
        Me.de1.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.de1.Properties.VistaTimeProperties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton})
        Me.de1.Size = New System.Drawing.Size(149, 24)
        Me.de1.TabIndex = 152
        '
        'btn_cons
        '
        Me.btn_cons.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btn_cons.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btn_cons.Appearance.Options.UseFont = True
        Me.btn_cons.Location = New System.Drawing.Point(1083, 32)
        Me.btn_cons.Name = "btn_cons"
        Me.btn_cons.Size = New System.Drawing.Size(123, 30)
        Me.btn_cons.TabIndex = 121
        Me.btn_cons.Text = "Consulta"
        '
        'aaids_monitor_comments_report
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1347, 763)
        Me.Controls.Add(Me.gpc_abnormal)
        Me.Name = "aaids_monitor_comments_report"
        Me.Text = "Reporte de comentarios"
        Me.WindowState = System.Windows.Forms.FormWindowState.Maximized
        CType(Me.gpc_abnormal, System.ComponentModel.ISupportInitialize).EndInit()
        Me.gpc_abnormal.ResumeLayout(False)
        Me.gpc_abnormal.PerformLayout()
        CType(Me.gc_consulta, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.gv_consulta, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.GridView4, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.GridView5, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.de2.Properties.VistaTimeProperties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.de2.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.de1.Properties.VistaTimeProperties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.de1.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents gpc_abnormal As DevExpress.XtraEditors.GroupControl
    Friend WithEvents btn_cons As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents LabelControl11 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents de2 As DevExpress.XtraEditors.DateEdit
    Friend WithEvents LabelControl14 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents de1 As DevExpress.XtraEditors.DateEdit
    Friend WithEvents gc_consulta As DevExpress.XtraGrid.GridControl
    Friend WithEvents gv_consulta As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents GridView4 As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents GridView5 As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents btn_excel As DevExpress.XtraEditors.SimpleButton
End Class
