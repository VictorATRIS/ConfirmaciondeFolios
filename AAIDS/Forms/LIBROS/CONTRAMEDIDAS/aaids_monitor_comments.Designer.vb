<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class aaids_monitor_comments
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
        Me.btn_guardar = New System.Windows.Forms.Button
        Me.txt_meta = New System.Windows.Forms.TextBox
        Me.txt_defectos = New System.Windows.Forms.TextBox
        Me.txt_tiempo = New System.Windows.Forms.TextBox
        Me.txt_diferencia = New System.Windows.Forms.TextBox
        Me.txt_metaAcum = New System.Windows.Forms.TextBox
        Me.txt_produccion = New System.Windows.Forms.TextBox
        Me.LabelControl1 = New DevExpress.XtraEditors.LabelControl
        Me.lbl_tiempo = New DevExpress.XtraEditors.LabelControl
        Me.lbl_defectos = New DevExpress.XtraEditors.LabelControl
        Me.LabelControl4 = New DevExpress.XtraEditors.LabelControl
        Me.lbl_metaAcumulada = New DevExpress.XtraEditors.LabelControl
        Me.LabelControl6 = New DevExpress.XtraEditors.LabelControl
        Me.LabelControl8 = New DevExpress.XtraEditors.LabelControl
        Me.me_detalle = New DevExpress.XtraEditors.MemoEdit
        Me.me_contramedida = New DevExpress.XtraEditors.MemoEdit
        Me.LabelControl9 = New DevExpress.XtraEditors.LabelControl
        Me.LabelControl10 = New DevExpress.XtraEditors.LabelControl
        Me.cb_estatus = New DevExpress.XtraEditors.ComboBoxEdit
        Me.LabelControl11 = New DevExpress.XtraEditors.LabelControl
        Me.LabelControl12 = New DevExpress.XtraEditors.LabelControl
        Me.cb_efectividad = New DevExpress.XtraEditors.ComboBoxEdit
        Me.LabelControl7 = New DevExpress.XtraEditors.LabelControl
        Me.txt_verificador = New System.Windows.Forms.TextBox
        Me.LabelControl13 = New DevExpress.XtraEditors.LabelControl
        Me.txt_nombre = New System.Windows.Forms.TextBox
        Me.SplitContainer1 = New System.Windows.Forms.SplitContainer
        Me.LookUp_depto = New DevExpress.XtraEditors.LookUpEdit
        CType(Me.me_detalle.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.me_contramedida.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.cb_estatus.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.cb_efectividad.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SplitContainer1.Panel1.SuspendLayout()
        Me.SplitContainer1.Panel2.SuspendLayout()
        Me.SplitContainer1.SuspendLayout()
        CType(Me.LookUp_depto.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'btn_guardar
        '
        Me.btn_guardar.FlatAppearance.BorderColor = System.Drawing.Color.Green
        Me.btn_guardar.FlatAppearance.BorderSize = 2
        Me.btn_guardar.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btn_guardar.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btn_guardar.Location = New System.Drawing.Point(234, 305)
        Me.btn_guardar.Name = "btn_guardar"
        Me.btn_guardar.Size = New System.Drawing.Size(106, 32)
        Me.btn_guardar.TabIndex = 14
        Me.btn_guardar.Text = "Guardar"
        Me.btn_guardar.UseVisualStyleBackColor = True
        '
        'txt_meta
        '
        Me.txt_meta.Enabled = False
        Me.txt_meta.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte), True)
        Me.txt_meta.ForeColor = System.Drawing.SystemColors.MenuText
        Me.txt_meta.Location = New System.Drawing.Point(58, 38)
        Me.txt_meta.Multiline = True
        Me.txt_meta.Name = "txt_meta"
        Me.txt_meta.Size = New System.Drawing.Size(85, 27)
        Me.txt_meta.TabIndex = 1
        Me.txt_meta.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'txt_defectos
        '
        Me.txt_defectos.Enabled = False
        Me.txt_defectos.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txt_defectos.ForeColor = System.Drawing.SystemColors.MenuText
        Me.txt_defectos.Location = New System.Drawing.Point(257, 97)
        Me.txt_defectos.Multiline = True
        Me.txt_defectos.Name = "txt_defectos"
        Me.txt_defectos.Size = New System.Drawing.Size(85, 27)
        Me.txt_defectos.TabIndex = 9
        Me.txt_defectos.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'txt_tiempo
        '
        Me.txt_tiempo.Enabled = False
        Me.txt_tiempo.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txt_tiempo.ForeColor = System.Drawing.SystemColors.MenuText
        Me.txt_tiempo.Location = New System.Drawing.Point(447, 98)
        Me.txt_tiempo.Multiline = True
        Me.txt_tiempo.Name = "txt_tiempo"
        Me.txt_tiempo.Size = New System.Drawing.Size(85, 27)
        Me.txt_tiempo.TabIndex = 11
        Me.txt_tiempo.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'txt_diferencia
        '
        Me.txt_diferencia.Enabled = False
        Me.txt_diferencia.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txt_diferencia.ForeColor = System.Drawing.SystemColors.MenuText
        Me.txt_diferencia.Location = New System.Drawing.Point(447, 38)
        Me.txt_diferencia.Multiline = True
        Me.txt_diferencia.Name = "txt_diferencia"
        Me.txt_diferencia.Size = New System.Drawing.Size(85, 27)
        Me.txt_diferencia.TabIndex = 7
        Me.txt_diferencia.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'txt_metaAcum
        '
        Me.txt_metaAcum.Enabled = False
        Me.txt_metaAcum.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txt_metaAcum.ForeColor = System.Drawing.SystemColors.MenuText
        Me.txt_metaAcum.Location = New System.Drawing.Point(58, 98)
        Me.txt_metaAcum.Multiline = True
        Me.txt_metaAcum.Name = "txt_metaAcum"
        Me.txt_metaAcum.Size = New System.Drawing.Size(85, 27)
        Me.txt_metaAcum.TabIndex = 5
        Me.txt_metaAcum.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'txt_produccion
        '
        Me.txt_produccion.Enabled = False
        Me.txt_produccion.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txt_produccion.ForeColor = System.Drawing.SystemColors.MenuText
        Me.txt_produccion.Location = New System.Drawing.Point(257, 38)
        Me.txt_produccion.Multiline = True
        Me.txt_produccion.Name = "txt_produccion"
        Me.txt_produccion.Size = New System.Drawing.Size(85, 27)
        Me.txt_produccion.TabIndex = 3
        Me.txt_produccion.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'LabelControl1
        '
        Me.LabelControl1.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl1.Appearance.Options.UseFont = True
        Me.LabelControl1.Location = New System.Drawing.Point(58, 19)
        Me.LabelControl1.Name = "LabelControl1"
        Me.LabelControl1.Size = New System.Drawing.Size(33, 16)
        Me.LabelControl1.TabIndex = 0
        Me.LabelControl1.Text = "Meta:"
        '
        'lbl_tiempo
        '
        Me.lbl_tiempo.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbl_tiempo.Appearance.Options.UseFont = True
        Me.lbl_tiempo.Location = New System.Drawing.Point(447, 79)
        Me.lbl_tiempo.Name = "lbl_tiempo"
        Me.lbl_tiempo.Size = New System.Drawing.Size(92, 16)
        Me.lbl_tiempo.TabIndex = 10
        Me.lbl_tiempo.Text = "Tiempo Muerto:"
        '
        'lbl_defectos
        '
        Me.lbl_defectos.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbl_defectos.Appearance.Options.UseFont = True
        Me.lbl_defectos.Location = New System.Drawing.Point(257, 78)
        Me.lbl_defectos.Name = "lbl_defectos"
        Me.lbl_defectos.Size = New System.Drawing.Size(54, 16)
        Me.lbl_defectos.TabIndex = 8
        Me.lbl_defectos.Text = "Defectos:"
        '
        'LabelControl4
        '
        Me.LabelControl4.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl4.Appearance.Options.UseFont = True
        Me.LabelControl4.Location = New System.Drawing.Point(447, 19)
        Me.LabelControl4.Name = "LabelControl4"
        Me.LabelControl4.Size = New System.Drawing.Size(62, 16)
        Me.LabelControl4.TabIndex = 6
        Me.LabelControl4.Text = "Diferencia:"
        '
        'lbl_metaAcumulada
        '
        Me.lbl_metaAcumulada.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbl_metaAcumulada.Appearance.Options.UseFont = True
        Me.lbl_metaAcumulada.Location = New System.Drawing.Point(60, 79)
        Me.lbl_metaAcumulada.Name = "lbl_metaAcumulada"
        Me.lbl_metaAcumulada.Size = New System.Drawing.Size(100, 16)
        Me.lbl_metaAcumulada.TabIndex = 4
        Me.lbl_metaAcumulada.Text = "Meta Acumulada:"
        '
        'LabelControl6
        '
        Me.LabelControl6.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl6.Appearance.Options.UseFont = True
        Me.LabelControl6.Location = New System.Drawing.Point(257, 19)
        Me.LabelControl6.Name = "LabelControl6"
        Me.LabelControl6.Size = New System.Drawing.Size(67, 16)
        Me.LabelControl6.TabIndex = 2
        Me.LabelControl6.Text = "Producción:"
        '
        'LabelControl8
        '
        Me.LabelControl8.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl8.Appearance.Options.UseFont = True
        Me.LabelControl8.Location = New System.Drawing.Point(51, 28)
        Me.LabelControl8.Name = "LabelControl8"
        Me.LabelControl8.Size = New System.Drawing.Size(44, 16)
        Me.LabelControl8.TabIndex = 0
        Me.LabelControl8.Text = "Detalle:"
        '
        'me_detalle
        '
        Me.me_detalle.EditValue = ""
        Me.me_detalle.Location = New System.Drawing.Point(51, 50)
        Me.me_detalle.Name = "me_detalle"
        Me.me_detalle.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.me_detalle.Properties.Appearance.Options.UseFont = True
        Me.me_detalle.Properties.MaxLength = 100
        Me.me_detalle.Size = New System.Drawing.Size(506, 35)
        Me.me_detalle.TabIndex = 1
        '
        'me_contramedida
        '
        Me.me_contramedida.Location = New System.Drawing.Point(51, 113)
        Me.me_contramedida.Name = "me_contramedida"
        Me.me_contramedida.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.me_contramedida.Properties.Appearance.Options.UseFont = True
        Me.me_contramedida.Properties.MaxLength = 100
        Me.me_contramedida.Size = New System.Drawing.Size(506, 35)
        Me.me_contramedida.TabIndex = 3
        '
        'LabelControl9
        '
        Me.LabelControl9.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl9.Appearance.Options.UseFont = True
        Me.LabelControl9.Location = New System.Drawing.Point(51, 91)
        Me.LabelControl9.Name = "LabelControl9"
        Me.LabelControl9.Size = New System.Drawing.Size(91, 16)
        Me.LabelControl9.TabIndex = 2
        Me.LabelControl9.Text = "Contramedidas:"
        '
        'LabelControl10
        '
        Me.LabelControl10.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl10.Appearance.Options.UseFont = True
        Me.LabelControl10.Location = New System.Drawing.Point(51, 158)
        Me.LabelControl10.Name = "LabelControl10"
        Me.LabelControl10.Size = New System.Drawing.Size(162, 16)
        Me.LabelControl10.TabIndex = 4
        Me.LabelControl10.Text = "Departamento Responsable:"
        '
        'cb_estatus
        '
        Me.cb_estatus.Location = New System.Drawing.Point(300, 180)
        Me.cb_estatus.Name = "cb_estatus"
        Me.cb_estatus.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cb_estatus.Properties.Appearance.Options.UseFont = True
        Me.cb_estatus.Properties.AutoHeight = False
        Me.cb_estatus.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.cb_estatus.Properties.Items.AddRange(New Object() {"25%", "50%", "75%", "100%"})
        Me.cb_estatus.Size = New System.Drawing.Size(114, 22)
        Me.cb_estatus.TabIndex = 7
        '
        'LabelControl11
        '
        Me.LabelControl11.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl11.Appearance.Options.UseFont = True
        Me.LabelControl11.Location = New System.Drawing.Point(300, 158)
        Me.LabelControl11.Name = "LabelControl11"
        Me.LabelControl11.Size = New System.Drawing.Size(46, 16)
        Me.LabelControl11.TabIndex = 6
        Me.LabelControl11.Text = "Estatus:"
        '
        'LabelControl12
        '
        Me.LabelControl12.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl12.Appearance.Options.UseFont = True
        Me.LabelControl12.Location = New System.Drawing.Point(443, 158)
        Me.LabelControl12.Name = "LabelControl12"
        Me.LabelControl12.Size = New System.Drawing.Size(66, 16)
        Me.LabelControl12.TabIndex = 8
        Me.LabelControl12.Text = "Efectividad:"
        '
        'cb_efectividad
        '
        Me.cb_efectividad.Location = New System.Drawing.Point(443, 180)
        Me.cb_efectividad.Name = "cb_efectividad"
        Me.cb_efectividad.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cb_efectividad.Properties.Appearance.Options.UseFont = True
        Me.cb_efectividad.Properties.AutoHeight = False
        Me.cb_efectividad.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.cb_efectividad.Properties.Items.AddRange(New Object() {"SI", "NO"})
        Me.cb_efectividad.Size = New System.Drawing.Size(114, 22)
        Me.cb_efectividad.TabIndex = 9
        '
        'LabelControl7
        '
        Me.LabelControl7.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl7.Appearance.Options.UseFont = True
        Me.LabelControl7.Location = New System.Drawing.Point(51, 238)
        Me.LabelControl7.Name = "LabelControl7"
        Me.LabelControl7.Size = New System.Drawing.Size(67, 16)
        Me.LabelControl7.TabIndex = 10
        Me.LabelControl7.Text = "Verificador:"
        '
        'txt_verificador
        '
        Me.txt_verificador.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txt_verificador.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte), True)
        Me.txt_verificador.ForeColor = System.Drawing.SystemColors.MenuText
        Me.txt_verificador.Location = New System.Drawing.Point(51, 260)
        Me.txt_verificador.MaxLength = 10
        Me.txt_verificador.Multiline = True
        Me.txt_verificador.Name = "txt_verificador"
        Me.txt_verificador.Size = New System.Drawing.Size(120, 27)
        Me.txt_verificador.TabIndex = 11
        '
        'LabelControl13
        '
        Me.LabelControl13.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl13.Appearance.Options.UseFont = True
        Me.LabelControl13.Location = New System.Drawing.Point(244, 238)
        Me.LabelControl13.Name = "LabelControl13"
        Me.LabelControl13.Size = New System.Drawing.Size(116, 16)
        Me.LabelControl13.TabIndex = 12
        Me.LabelControl13.Text = "Nombre Verificador:"
        '
        'txt_nombre
        '
        Me.txt_nombre.Enabled = False
        Me.txt_nombre.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte), True)
        Me.txt_nombre.ForeColor = System.Drawing.SystemColors.MenuText
        Me.txt_nombre.Location = New System.Drawing.Point(244, 260)
        Me.txt_nombre.Multiline = True
        Me.txt_nombre.Name = "txt_nombre"
        Me.txt_nombre.Size = New System.Drawing.Size(313, 27)
        Me.txt_nombre.TabIndex = 13
        '
        'SplitContainer1
        '
        Me.SplitContainer1.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.SplitContainer1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.SplitContainer1.Location = New System.Drawing.Point(0, 0)
        Me.SplitContainer1.Name = "SplitContainer1"
        Me.SplitContainer1.Orientation = System.Windows.Forms.Orientation.Horizontal
        '
        'SplitContainer1.Panel1
        '
        Me.SplitContainer1.Panel1.Controls.Add(Me.txt_metaAcum)
        Me.SplitContainer1.Panel1.Controls.Add(Me.txt_meta)
        Me.SplitContainer1.Panel1.Controls.Add(Me.txt_defectos)
        Me.SplitContainer1.Panel1.Controls.Add(Me.txt_tiempo)
        Me.SplitContainer1.Panel1.Controls.Add(Me.txt_diferencia)
        Me.SplitContainer1.Panel1.Controls.Add(Me.txt_produccion)
        Me.SplitContainer1.Panel1.Controls.Add(Me.LabelControl1)
        Me.SplitContainer1.Panel1.Controls.Add(Me.lbl_tiempo)
        Me.SplitContainer1.Panel1.Controls.Add(Me.lbl_defectos)
        Me.SplitContainer1.Panel1.Controls.Add(Me.LabelControl4)
        Me.SplitContainer1.Panel1.Controls.Add(Me.lbl_metaAcumulada)
        Me.SplitContainer1.Panel1.Controls.Add(Me.LabelControl6)
        '
        'SplitContainer1.Panel2
        '
        Me.SplitContainer1.Panel2.Controls.Add(Me.LookUp_depto)
        Me.SplitContainer1.Panel2.Controls.Add(Me.me_contramedida)
        Me.SplitContainer1.Panel2.Controls.Add(Me.LabelControl13)
        Me.SplitContainer1.Panel2.Controls.Add(Me.btn_guardar)
        Me.SplitContainer1.Panel2.Controls.Add(Me.txt_nombre)
        Me.SplitContainer1.Panel2.Controls.Add(Me.LabelControl7)
        Me.SplitContainer1.Panel2.Controls.Add(Me.LabelControl8)
        Me.SplitContainer1.Panel2.Controls.Add(Me.txt_verificador)
        Me.SplitContainer1.Panel2.Controls.Add(Me.me_detalle)
        Me.SplitContainer1.Panel2.Controls.Add(Me.LabelControl12)
        Me.SplitContainer1.Panel2.Controls.Add(Me.LabelControl9)
        Me.SplitContainer1.Panel2.Controls.Add(Me.cb_efectividad)
        Me.SplitContainer1.Panel2.Controls.Add(Me.LabelControl10)
        Me.SplitContainer1.Panel2.Controls.Add(Me.LabelControl11)
        Me.SplitContainer1.Panel2.Controls.Add(Me.cb_estatus)
        Me.SplitContainer1.Size = New System.Drawing.Size(604, 493)
        Me.SplitContainer1.SplitterDistance = 138
        Me.SplitContainer1.TabIndex = 0
        '
        'LookUp_depto
        '
        Me.LookUp_depto.Location = New System.Drawing.Point(51, 180)
        Me.LookUp_depto.Name = "LookUp_depto"
        Me.LookUp_depto.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!)
        Me.LookUp_depto.Properties.Appearance.Options.UseFont = True
        Me.LookUp_depto.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.LookUp_depto.Properties.NullText = ""
        Me.LookUp_depto.Size = New System.Drawing.Size(226, 22)
        Me.LookUp_depto.TabIndex = 15
        '
        'aaids_monitor_comments
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.AutoSize = True
        Me.ClientSize = New System.Drawing.Size(604, 493)
        Me.Controls.Add(Me.SplitContainer1)
        Me.Name = "aaids_monitor_comments"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "AAIDS - Seguimiento"
        CType(Me.me_detalle.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.me_contramedida.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.cb_estatus.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.cb_efectividad.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        Me.SplitContainer1.Panel1.ResumeLayout(False)
        Me.SplitContainer1.Panel1.PerformLayout()
        Me.SplitContainer1.Panel2.ResumeLayout(False)
        Me.SplitContainer1.Panel2.PerformLayout()
        Me.SplitContainer1.ResumeLayout(False)
        CType(Me.LookUp_depto.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents btn_guardar As System.Windows.Forms.Button
    Friend WithEvents txt_meta As System.Windows.Forms.TextBox
    Friend WithEvents txt_defectos As System.Windows.Forms.TextBox
    Friend WithEvents txt_tiempo As System.Windows.Forms.TextBox
    Friend WithEvents txt_diferencia As System.Windows.Forms.TextBox
    Friend WithEvents txt_metaAcum As System.Windows.Forms.TextBox
    Friend WithEvents txt_produccion As System.Windows.Forms.TextBox
    Friend WithEvents LabelControl1 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents lbl_tiempo As DevExpress.XtraEditors.LabelControl
    Friend WithEvents lbl_defectos As DevExpress.XtraEditors.LabelControl
    Friend WithEvents LabelControl4 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents lbl_metaAcumulada As DevExpress.XtraEditors.LabelControl
    Friend WithEvents LabelControl6 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents LabelControl8 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents me_detalle As DevExpress.XtraEditors.MemoEdit
    Friend WithEvents me_contramedida As DevExpress.XtraEditors.MemoEdit
    Friend WithEvents LabelControl9 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents LabelControl10 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents cb_estatus As DevExpress.XtraEditors.ComboBoxEdit
    Friend WithEvents LabelControl11 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents LabelControl12 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents cb_efectividad As DevExpress.XtraEditors.ComboBoxEdit
    Friend WithEvents LabelControl7 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents txt_verificador As System.Windows.Forms.TextBox
    Friend WithEvents LabelControl13 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents txt_nombre As System.Windows.Forms.TextBox
    Friend WithEvents SplitContainer1 As System.Windows.Forms.SplitContainer
    Friend WithEvents LookUp_depto As DevExpress.XtraEditors.LookUpEdit
End Class
