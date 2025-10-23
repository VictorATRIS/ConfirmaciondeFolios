<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class aaids_monitor_comments_downtime
    Inherits System.Windows.Forms.Form

    'Form reemplaza a Dispose para limpiar la lista de componentes.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Requerido por el Diseñador de Windows Forms
    Private components As System.ComponentModel.IContainer

    'NOTA: el Diseñador de Windows Forms necesita el siguiente procedimiento
    'Se puede modificar usando el Diseñador de Windows Forms.  
    'No lo modifique con el editor de código.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.txt_linea = New System.Windows.Forms.TextBox
        Me.LabelControl1 = New DevExpress.XtraEditors.LabelControl
        Me.txt_inicio = New System.Windows.Forms.TextBox
        Me.LabelControl2 = New DevExpress.XtraEditors.LabelControl
        Me.txt_motivo = New System.Windows.Forms.TextBox
        Me.LabelControl3 = New DevExpress.XtraEditors.LabelControl
        Me.SplitContainerControl1 = New DevExpress.XtraEditors.SplitContainerControl
        Me.cb_efectividad = New DevExpress.XtraEditors.ComboBoxEdit
        Me.cb_estatus = New DevExpress.XtraEditors.ComboBoxEdit
        Me.txt_responsable = New System.Windows.Forms.TextBox
        Me.me_contramedida = New DevExpress.XtraEditors.MemoEdit
        Me.LabelControl7 = New DevExpress.XtraEditors.LabelControl
        Me.txt_verificador = New System.Windows.Forms.TextBox
        Me.LabelControl8 = New DevExpress.XtraEditors.LabelControl
        Me.LabelControl9 = New DevExpress.XtraEditors.LabelControl
        Me.LabelControl6 = New DevExpress.XtraEditors.LabelControl
        Me.txt_nombre = New System.Windows.Forms.TextBox
        Me.LabelControl5 = New DevExpress.XtraEditors.LabelControl
        Me.LabelControl4 = New DevExpress.XtraEditors.LabelControl
        Me.btn_actualizar = New System.Windows.Forms.Button
        CType(Me.SplitContainerControl1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SplitContainerControl1.SuspendLayout()
        CType(Me.cb_efectividad.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.cb_estatus.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.me_contramedida.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'txt_linea
        '
        Me.txt_linea.Enabled = False
        Me.txt_linea.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte), True)
        Me.txt_linea.ForeColor = System.Drawing.SystemColors.MenuText
        Me.txt_linea.Location = New System.Drawing.Point(232, 33)
        Me.txt_linea.Multiline = True
        Me.txt_linea.Name = "txt_linea"
        Me.txt_linea.Size = New System.Drawing.Size(85, 27)
        Me.txt_linea.TabIndex = 3
        Me.txt_linea.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'LabelControl1
        '
        Me.LabelControl1.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl1.Appearance.Options.UseFont = True
        Me.LabelControl1.Location = New System.Drawing.Point(232, 14)
        Me.LabelControl1.Name = "LabelControl1"
        Me.LabelControl1.Size = New System.Drawing.Size(35, 16)
        Me.LabelControl1.TabIndex = 2
        Me.LabelControl1.Text = "Linea:"
        '
        'txt_inicio
        '
        Me.txt_inicio.Enabled = False
        Me.txt_inicio.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte), True)
        Me.txt_inicio.ForeColor = System.Drawing.SystemColors.MenuText
        Me.txt_inicio.Location = New System.Drawing.Point(32, 33)
        Me.txt_inicio.Multiline = True
        Me.txt_inicio.Name = "txt_inicio"
        Me.txt_inicio.Size = New System.Drawing.Size(166, 27)
        Me.txt_inicio.TabIndex = 5
        Me.txt_inicio.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'LabelControl2
        '
        Me.LabelControl2.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl2.Appearance.Options.UseFont = True
        Me.LabelControl2.Location = New System.Drawing.Point(32, 14)
        Me.LabelControl2.Name = "LabelControl2"
        Me.LabelControl2.Size = New System.Drawing.Size(126, 16)
        Me.LabelControl2.TabIndex = 4
        Me.LabelControl2.Text = "Inicio Tiempo Muerto:"
        '
        'txt_motivo
        '
        Me.txt_motivo.Enabled = False
        Me.txt_motivo.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte), True)
        Me.txt_motivo.ForeColor = System.Drawing.SystemColors.MenuText
        Me.txt_motivo.Location = New System.Drawing.Point(346, 33)
        Me.txt_motivo.Multiline = True
        Me.txt_motivo.Name = "txt_motivo"
        Me.txt_motivo.Size = New System.Drawing.Size(282, 27)
        Me.txt_motivo.TabIndex = 7
        Me.txt_motivo.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'LabelControl3
        '
        Me.LabelControl3.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl3.Appearance.Options.UseFont = True
        Me.LabelControl3.Location = New System.Drawing.Point(346, 14)
        Me.LabelControl3.Name = "LabelControl3"
        Me.LabelControl3.Size = New System.Drawing.Size(42, 16)
        Me.LabelControl3.TabIndex = 6
        Me.LabelControl3.Text = "Motivo:"
        '
        'SplitContainerControl1
        '
        Me.SplitContainerControl1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.SplitContainerControl1.Horizontal = False
        Me.SplitContainerControl1.Location = New System.Drawing.Point(0, 0)
        Me.SplitContainerControl1.Name = "SplitContainerControl1"
        Me.SplitContainerControl1.Panel1.Controls.Add(Me.txt_linea)
        Me.SplitContainerControl1.Panel1.Controls.Add(Me.txt_motivo)
        Me.SplitContainerControl1.Panel1.Controls.Add(Me.LabelControl1)
        Me.SplitContainerControl1.Panel1.Controls.Add(Me.LabelControl3)
        Me.SplitContainerControl1.Panel1.Controls.Add(Me.LabelControl2)
        Me.SplitContainerControl1.Panel1.Controls.Add(Me.txt_inicio)
        Me.SplitContainerControl1.Panel1.Text = "Panel1"
        Me.SplitContainerControl1.Panel2.Controls.Add(Me.cb_efectividad)
        Me.SplitContainerControl1.Panel2.Controls.Add(Me.cb_estatus)
        Me.SplitContainerControl1.Panel2.Controls.Add(Me.txt_responsable)
        Me.SplitContainerControl1.Panel2.Controls.Add(Me.me_contramedida)
        Me.SplitContainerControl1.Panel2.Controls.Add(Me.LabelControl7)
        Me.SplitContainerControl1.Panel2.Controls.Add(Me.txt_verificador)
        Me.SplitContainerControl1.Panel2.Controls.Add(Me.LabelControl8)
        Me.SplitContainerControl1.Panel2.Controls.Add(Me.LabelControl9)
        Me.SplitContainerControl1.Panel2.Controls.Add(Me.LabelControl6)
        Me.SplitContainerControl1.Panel2.Controls.Add(Me.txt_nombre)
        Me.SplitContainerControl1.Panel2.Controls.Add(Me.LabelControl5)
        Me.SplitContainerControl1.Panel2.Controls.Add(Me.LabelControl4)
        Me.SplitContainerControl1.Panel2.Controls.Add(Me.btn_actualizar)
        Me.SplitContainerControl1.Panel2.Text = "Panel2"
        Me.SplitContainerControl1.Size = New System.Drawing.Size(653, 434)
        Me.SplitContainerControl1.SplitterPosition = 87
        Me.SplitContainerControl1.TabIndex = 8
        Me.SplitContainerControl1.Text = "SplitContainerControl1"
        '
        'cb_efectividad
        '
        Me.cb_efectividad.Location = New System.Drawing.Point(304, 167)
        Me.cb_efectividad.Name = "cb_efectividad"
        Me.cb_efectividad.Properties.Appearance.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cb_efectividad.Properties.Appearance.Options.UseFont = True
        Me.cb_efectividad.Properties.AutoHeight = False
        Me.cb_efectividad.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.cb_efectividad.Properties.Items.AddRange(New Object() {"SI", "NO"})
        Me.cb_efectividad.Size = New System.Drawing.Size(114, 27)
        Me.cb_efectividad.TabIndex = 31
        '
        'cb_estatus
        '
        Me.cb_estatus.Location = New System.Drawing.Point(61, 167)
        Me.cb_estatus.Name = "cb_estatus"
        Me.cb_estatus.Properties.Appearance.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cb_estatus.Properties.Appearance.Options.UseFont = True
        Me.cb_estatus.Properties.AutoHeight = False
        Me.cb_estatus.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.cb_estatus.Properties.Items.AddRange(New Object() {"25%", "50%", "75%", "100%"})
        Me.cb_estatus.Size = New System.Drawing.Size(114, 27)
        Me.cb_estatus.TabIndex = 30
        '
        'txt_responsable
        '
        Me.txt_responsable.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte), True)
        Me.txt_responsable.ForeColor = System.Drawing.SystemColors.MenuText
        Me.txt_responsable.Location = New System.Drawing.Point(61, 106)
        Me.txt_responsable.Multiline = True
        Me.txt_responsable.Name = "txt_responsable"
        Me.txt_responsable.Size = New System.Drawing.Size(567, 33)
        Me.txt_responsable.TabIndex = 29
        '
        'me_contramedida
        '
        Me.me_contramedida.Location = New System.Drawing.Point(61, 42)
        Me.me_contramedida.Name = "me_contramedida"
        Me.me_contramedida.Properties.Appearance.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.me_contramedida.Properties.Appearance.Options.UseFont = True
        Me.me_contramedida.Properties.MaxLength = 100
        Me.me_contramedida.Size = New System.Drawing.Size(567, 35)
        Me.me_contramedida.TabIndex = 28
        '
        'LabelControl7
        '
        Me.LabelControl7.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl7.Appearance.Options.UseFont = True
        Me.LabelControl7.Location = New System.Drawing.Point(61, 226)
        Me.LabelControl7.Name = "LabelControl7"
        Me.LabelControl7.Size = New System.Drawing.Size(67, 16)
        Me.LabelControl7.TabIndex = 26
        Me.LabelControl7.Text = "Verificador:"
        '
        'txt_verificador
        '
        Me.txt_verificador.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte), True)
        Me.txt_verificador.ForeColor = System.Drawing.SystemColors.MenuText
        Me.txt_verificador.Location = New System.Drawing.Point(61, 245)
        Me.txt_verificador.Multiline = True
        Me.txt_verificador.Name = "txt_verificador"
        Me.txt_verificador.Size = New System.Drawing.Size(114, 27)
        Me.txt_verificador.TabIndex = 27
        '
        'LabelControl8
        '
        Me.LabelControl8.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl8.Appearance.Options.UseFont = True
        Me.LabelControl8.Location = New System.Drawing.Point(304, 145)
        Me.LabelControl8.Name = "LabelControl8"
        Me.LabelControl8.Size = New System.Drawing.Size(66, 16)
        Me.LabelControl8.TabIndex = 24
        Me.LabelControl8.Text = "Efectividad:"
        '
        'LabelControl9
        '
        Me.LabelControl9.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl9.Appearance.Options.UseFont = True
        Me.LabelControl9.Location = New System.Drawing.Point(61, 145)
        Me.LabelControl9.Name = "LabelControl9"
        Me.LabelControl9.Size = New System.Drawing.Size(46, 16)
        Me.LabelControl9.TabIndex = 22
        Me.LabelControl9.Text = "Estatus:"
        '
        'LabelControl6
        '
        Me.LabelControl6.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl6.Appearance.Options.UseFont = True
        Me.LabelControl6.Location = New System.Drawing.Point(304, 226)
        Me.LabelControl6.Name = "LabelControl6"
        Me.LabelControl6.Size = New System.Drawing.Size(116, 16)
        Me.LabelControl6.TabIndex = 20
        Me.LabelControl6.Text = "Nombre Verificador:"
        '
        'txt_nombre
        '
        Me.txt_nombre.Enabled = False
        Me.txt_nombre.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte), True)
        Me.txt_nombre.ForeColor = System.Drawing.SystemColors.MenuText
        Me.txt_nombre.Location = New System.Drawing.Point(304, 245)
        Me.txt_nombre.Multiline = True
        Me.txt_nombre.Name = "txt_nombre"
        Me.txt_nombre.Size = New System.Drawing.Size(324, 27)
        Me.txt_nombre.TabIndex = 21
        '
        'LabelControl5
        '
        Me.LabelControl5.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl5.Appearance.Options.UseFont = True
        Me.LabelControl5.Location = New System.Drawing.Point(61, 83)
        Me.LabelControl5.Name = "LabelControl5"
        Me.LabelControl5.Size = New System.Drawing.Size(162, 16)
        Me.LabelControl5.TabIndex = 18
        Me.LabelControl5.Text = "Departamento Responsable:"
        '
        'LabelControl4
        '
        Me.LabelControl4.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl4.Appearance.Options.UseFont = True
        Me.LabelControl4.Location = New System.Drawing.Point(61, 20)
        Me.LabelControl4.Name = "LabelControl4"
        Me.LabelControl4.Size = New System.Drawing.Size(85, 16)
        Me.LabelControl4.TabIndex = 16
        Me.LabelControl4.Text = "Contramedida:"
        '
        'btn_actualizar
        '
        Me.btn_actualizar.FlatAppearance.BorderColor = System.Drawing.Color.SteelBlue
        Me.btn_actualizar.FlatAppearance.BorderSize = 2
        Me.btn_actualizar.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btn_actualizar.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btn_actualizar.Location = New System.Drawing.Point(268, 294)
        Me.btn_actualizar.Name = "btn_actualizar"
        Me.btn_actualizar.Size = New System.Drawing.Size(106, 32)
        Me.btn_actualizar.TabIndex = 15
        Me.btn_actualizar.Text = "Actualizar"
        Me.btn_actualizar.UseVisualStyleBackColor = True
        '
        'aaids_monitor_comments_downtime
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(653, 434)
        Me.Controls.Add(Me.SplitContainerControl1)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "aaids_monitor_comments_downtime"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "AAIDS Seguimiento contramedidas Tiempo muerto"
        CType(Me.SplitContainerControl1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.SplitContainerControl1.ResumeLayout(False)
        CType(Me.cb_efectividad.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.cb_estatus.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.me_contramedida.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents txt_linea As System.Windows.Forms.TextBox
    Friend WithEvents LabelControl1 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents txt_inicio As System.Windows.Forms.TextBox
    Friend WithEvents LabelControl2 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents txt_motivo As System.Windows.Forms.TextBox
    Friend WithEvents LabelControl3 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents SplitContainerControl1 As DevExpress.XtraEditors.SplitContainerControl
    Friend WithEvents btn_actualizar As System.Windows.Forms.Button
    Friend WithEvents LabelControl5 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents LabelControl4 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents LabelControl7 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents txt_verificador As System.Windows.Forms.TextBox
    Friend WithEvents LabelControl8 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents LabelControl9 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents LabelControl6 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents txt_nombre As System.Windows.Forms.TextBox
    Friend WithEvents txt_responsable As System.Windows.Forms.TextBox
    Friend WithEvents me_contramedida As DevExpress.XtraEditors.MemoEdit
    Friend WithEvents cb_efectividad As DevExpress.XtraEditors.ComboBoxEdit
    Friend WithEvents cb_estatus As DevExpress.XtraEditors.ComboBoxEdit
End Class
