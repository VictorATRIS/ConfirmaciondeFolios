<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class aaids_monitor_elimina_anormalidades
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
        Me.gc_consulta = New DevExpress.XtraGrid.GridControl
        Me.gv_consulta = New DevExpress.XtraGrid.Views.Grid.GridView
        Me.GridView4 = New DevExpress.XtraGrid.Views.Grid.GridView
        Me.GridView5 = New DevExpress.XtraGrid.Views.Grid.GridView
        Me.LabelControl7 = New DevExpress.XtraEditors.LabelControl
        Me.LabelControl1 = New DevExpress.XtraEditors.LabelControl
        Me.btn_carga = New DevExpress.XtraEditors.SimpleButton
        CType(Me.gc_consulta, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.gv_consulta, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.GridView4, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.GridView5, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'gc_consulta
        '
        Me.gc_consulta.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.gc_consulta.Location = New System.Drawing.Point(12, 44)
        Me.gc_consulta.MainView = Me.gv_consulta
        Me.gc_consulta.Name = "gc_consulta"
        Me.gc_consulta.Size = New System.Drawing.Size(458, 82)
        Me.gc_consulta.TabIndex = 18
        Me.gc_consulta.ViewCollection.AddRange(New DevExpress.XtraGrid.Views.Base.BaseView() {Me.gv_consulta, Me.GridView4, Me.GridView5})
        '
        'gv_consulta
        '
        Me.gv_consulta.GridControl = Me.gc_consulta
        Me.gv_consulta.Name = "gv_consulta"
        Me.gv_consulta.OptionsBehavior.Editable = False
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
        'LabelControl7
        '
        Me.LabelControl7.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.LabelControl7.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl7.Appearance.Options.UseFont = True
        Me.LabelControl7.Location = New System.Drawing.Point(12, 12)
        Me.LabelControl7.Name = "LabelControl7"
        Me.LabelControl7.Size = New System.Drawing.Size(53, 16)
        Me.LabelControl7.TabIndex = 134
        Me.LabelControl7.Text = "Usuario:"
        '
        'LabelControl1
        '
        Me.LabelControl1.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.LabelControl1.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl1.Appearance.Options.UseFont = True
        Me.LabelControl1.Location = New System.Drawing.Point(71, 12)
        Me.LabelControl1.Name = "LabelControl1"
        Me.LabelControl1.Size = New System.Drawing.Size(43, 16)
        Me.LabelControl1.TabIndex = 135
        Me.LabelControl1.Text = "Usuario"
        '
        'btn_carga
        '
        Me.btn_carga.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.btn_carga.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btn_carga.Appearance.Options.UseFont = True
        Me.btn_carga.Location = New System.Drawing.Point(182, 142)
        Me.btn_carga.Name = "btn_carga"
        Me.btn_carga.Size = New System.Drawing.Size(123, 30)
        Me.btn_carga.TabIndex = 136
        Me.btn_carga.Text = "Confirmacion"
        '
        'aaids_monitor_elimina_anormalidades
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(482, 189)
        Me.Controls.Add(Me.btn_carga)
        Me.Controls.Add(Me.LabelControl1)
        Me.Controls.Add(Me.LabelControl7)
        Me.Controls.Add(Me.gc_consulta)
        Me.Name = "aaids_monitor_elimina_anormalidades"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
        Me.Text = "Eliminacion de anormalidades"
        CType(Me.gc_consulta, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.gv_consulta, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.GridView4, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.GridView5, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents gc_consulta As DevExpress.XtraGrid.GridControl
    Friend WithEvents gv_consulta As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents GridView4 As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents GridView5 As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents LabelControl7 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents LabelControl1 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents btn_carga As DevExpress.XtraEditors.SimpleButton
End Class
