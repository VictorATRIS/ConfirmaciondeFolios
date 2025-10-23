<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frm_registro_coms_prod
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
        Me.LabelControl2 = New DevExpress.XtraEditors.LabelControl
        Me.LabelControl5 = New DevExpress.XtraEditors.LabelControl
        Me.RichTextBox1 = New System.Windows.Forms.RichTextBox
        Me.lbl_date = New DevExpress.XtraEditors.LabelControl
        Me.LabelControl3 = New DevExpress.XtraEditors.LabelControl
        Me.lbl_prod = New DevExpress.XtraEditors.LabelControl
        Me.LabelControl4 = New DevExpress.XtraEditors.LabelControl
        Me.lbl_linea = New DevExpress.XtraEditors.LabelControl
        Me.LabelControl1 = New DevExpress.XtraEditors.LabelControl
        Me.btn_carga = New DevExpress.XtraEditors.SimpleButton
        CType(Me.gpc_abnormal, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.gpc_abnormal.SuspendLayout()
        Me.SuspendLayout()
        '
        'gpc_abnormal
        '
        Me.gpc_abnormal.Controls.Add(Me.LabelControl2)
        Me.gpc_abnormal.Controls.Add(Me.LabelControl5)
        Me.gpc_abnormal.Controls.Add(Me.RichTextBox1)
        Me.gpc_abnormal.Controls.Add(Me.lbl_date)
        Me.gpc_abnormal.Controls.Add(Me.LabelControl3)
        Me.gpc_abnormal.Controls.Add(Me.lbl_prod)
        Me.gpc_abnormal.Controls.Add(Me.LabelControl4)
        Me.gpc_abnormal.Controls.Add(Me.lbl_linea)
        Me.gpc_abnormal.Controls.Add(Me.LabelControl1)
        Me.gpc_abnormal.Controls.Add(Me.btn_carga)
        Me.gpc_abnormal.Dock = System.Windows.Forms.DockStyle.Fill
        Me.gpc_abnormal.Location = New System.Drawing.Point(0, 0)
        Me.gpc_abnormal.Name = "gpc_abnormal"
        Me.gpc_abnormal.Size = New System.Drawing.Size(528, 109)
        Me.gpc_abnormal.TabIndex = 17
        Me.gpc_abnormal.Text = "Comentarios"
        '
        'LabelControl2
        '
        Me.LabelControl2.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.LabelControl2.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl2.Appearance.Options.UseFont = True
        Me.LabelControl2.Location = New System.Drawing.Point(517, 0)
        Me.LabelControl2.Name = "LabelControl2"
        Me.LabelControl2.Size = New System.Drawing.Size(7, 16)
        Me.LabelControl2.TabIndex = 149
        Me.LabelControl2.Text = "x"
        '
        'LabelControl5
        '
        Me.LabelControl5.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.LabelControl5.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl5.Appearance.Options.UseFont = True
        Me.LabelControl5.Location = New System.Drawing.Point(205, 21)
        Me.LabelControl5.Name = "LabelControl5"
        Me.LabelControl5.Size = New System.Drawing.Size(137, 16)
        Me.LabelControl5.TabIndex = 148
        Me.LabelControl5.Text = "Agregar Comentario:"
        '
        'RichTextBox1
        '
        Me.RichTextBox1.Location = New System.Drawing.Point(205, 43)
        Me.RichTextBox1.Name = "RichTextBox1"
        Me.RichTextBox1.Size = New System.Drawing.Size(160, 50)
        Me.RichTextBox1.TabIndex = 147
        Me.RichTextBox1.Text = ""
        '
        'lbl_date
        '
        Me.lbl_date.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.lbl_date.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbl_date.Appearance.Options.UseFont = True
        Me.lbl_date.Location = New System.Drawing.Point(79, 77)
        Me.lbl_date.Name = "lbl_date"
        Me.lbl_date.Size = New System.Drawing.Size(27, 16)
        Me.lbl_date.TabIndex = 146
        Me.lbl_date.Text = "label"
        '
        'LabelControl3
        '
        Me.LabelControl3.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.LabelControl3.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl3.Appearance.Options.UseFont = True
        Me.LabelControl3.Location = New System.Drawing.Point(31, 77)
        Me.LabelControl3.Name = "LabelControl3"
        Me.LabelControl3.Size = New System.Drawing.Size(42, 16)
        Me.LabelControl3.TabIndex = 145
        Me.LabelControl3.Text = "Fecha:"
        '
        'lbl_prod
        '
        Me.lbl_prod.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.lbl_prod.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbl_prod.Appearance.Options.UseFont = True
        Me.lbl_prod.Location = New System.Drawing.Point(131, 56)
        Me.lbl_prod.Name = "lbl_prod"
        Me.lbl_prod.Size = New System.Drawing.Size(27, 16)
        Me.lbl_prod.TabIndex = 144
        Me.lbl_prod.Text = "label"
        '
        'LabelControl4
        '
        Me.LabelControl4.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.LabelControl4.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl4.Appearance.Options.UseFont = True
        Me.LabelControl4.Location = New System.Drawing.Point(31, 56)
        Me.LabelControl4.Name = "LabelControl4"
        Me.LabelControl4.Size = New System.Drawing.Size(94, 16)
        Me.LabelControl4.TabIndex = 143
        Me.LabelControl4.Text = "Productividad:"
        '
        'lbl_linea
        '
        Me.lbl_linea.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.lbl_linea.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbl_linea.Appearance.Options.UseFont = True
        Me.lbl_linea.Location = New System.Drawing.Point(76, 34)
        Me.lbl_linea.Name = "lbl_linea"
        Me.lbl_linea.Size = New System.Drawing.Size(27, 16)
        Me.lbl_linea.TabIndex = 142
        Me.lbl_linea.Text = "label"
        '
        'LabelControl1
        '
        Me.LabelControl1.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.LabelControl1.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl1.Appearance.Options.UseFont = True
        Me.LabelControl1.Location = New System.Drawing.Point(31, 34)
        Me.LabelControl1.Name = "LabelControl1"
        Me.LabelControl1.Size = New System.Drawing.Size(39, 16)
        Me.LabelControl1.TabIndex = 140
        Me.LabelControl1.Text = "Linea:"
        '
        'btn_carga
        '
        Me.btn_carga.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.btn_carga.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btn_carga.Appearance.Options.UseFont = True
        Me.btn_carga.Location = New System.Drawing.Point(393, 63)
        Me.btn_carga.Name = "btn_carga"
        Me.btn_carga.Size = New System.Drawing.Size(123, 30)
        Me.btn_carga.TabIndex = 121
        Me.btn_carga.Text = "Registrar"
        '
        'frm_registro_coms_prod
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(528, 109)
        Me.Controls.Add(Me.gpc_abnormal)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Name = "frm_registro_coms_prod"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "frm_registro_coms_prod"
        CType(Me.gpc_abnormal, System.ComponentModel.ISupportInitialize).EndInit()
        Me.gpc_abnormal.ResumeLayout(False)
        Me.gpc_abnormal.PerformLayout()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents gpc_abnormal As DevExpress.XtraEditors.GroupControl
    Friend WithEvents LabelControl1 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents btn_carga As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents lbl_prod As DevExpress.XtraEditors.LabelControl
    Friend WithEvents LabelControl4 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents lbl_date As DevExpress.XtraEditors.LabelControl
    Friend WithEvents LabelControl3 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents LabelControl5 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents RichTextBox1 As System.Windows.Forms.RichTextBox
    Friend WithEvents LabelControl2 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents lbl_linea As DevExpress.XtraEditors.LabelControl
End Class
