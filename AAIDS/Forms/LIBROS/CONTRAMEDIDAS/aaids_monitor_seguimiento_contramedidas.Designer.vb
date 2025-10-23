<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class aaids_monitor_seguimiento_contramedidas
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
        Me.components = New System.ComponentModel.Container
        Me.XtraTabControl1 = New DevExpress.XtraTab.XtraTabControl
        Me.XtraTabPage1 = New DevExpress.XtraTab.XtraTabPage
        Me.Button1 = New System.Windows.Forms.Button
        Me.gc1 = New DevExpress.XtraGrid.GridControl
        Me.menu_coments_pr = New System.Windows.Forms.ContextMenuStrip(Me.components)
        Me.ComentariosToolStripMenuItem1 = New System.Windows.Forms.ToolStripMenuItem
        Me.gv1 = New DevExpress.XtraGrid.Views.Grid.GridView
        Me.btn_consultar = New System.Windows.Forms.Button
        Me.Label3 = New System.Windows.Forms.Label
        Me.de_final = New DevExpress.XtraEditors.DateEdit
        Me.Label4 = New System.Windows.Forms.Label
        Me.de_ini = New DevExpress.XtraEditors.DateEdit
        Me.XtraTabPage2 = New DevExpress.XtraTab.XtraTabPage
        Me.Button2 = New System.Windows.Forms.Button
        Me.btn_buscar = New System.Windows.Forms.Button
        Me.Label2 = New System.Windows.Forms.Label
        Me.de_fin = New DevExpress.XtraEditors.DateEdit
        Me.Label1 = New System.Windows.Forms.Label
        Me.de_inicio = New DevExpress.XtraEditors.DateEdit
        Me.gc2 = New DevExpress.XtraGrid.GridControl
        Me.menu_coments_tm = New System.Windows.Forms.ContextMenuStrip(Me.components)
        Me.ComentariosToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem
        Me.gv2 = New DevExpress.XtraGrid.Views.Grid.GridView
        CType(Me.XtraTabControl1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.XtraTabControl1.SuspendLayout()
        Me.XtraTabPage1.SuspendLayout()
        CType(Me.gc1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.menu_coments_pr.SuspendLayout()
        CType(Me.gv1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.de_final.Properties.VistaTimeProperties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.de_final.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.de_ini.Properties.VistaTimeProperties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.de_ini.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.XtraTabPage2.SuspendLayout()
        CType(Me.de_fin.Properties.VistaTimeProperties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.de_fin.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.de_inicio.Properties.VistaTimeProperties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.de_inicio.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.gc2, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.menu_coments_tm.SuspendLayout()
        CType(Me.gv2, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'XtraTabControl1
        '
        Me.XtraTabControl1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.XtraTabControl1.Location = New System.Drawing.Point(0, 0)
        Me.XtraTabControl1.Name = "XtraTabControl1"
        Me.XtraTabControl1.SelectedTabPage = Me.XtraTabPage1
        Me.XtraTabControl1.Size = New System.Drawing.Size(1444, 751)
        Me.XtraTabControl1.TabIndex = 0
        Me.XtraTabControl1.TabPages.AddRange(New DevExpress.XtraTab.XtraTabPage() {Me.XtraTabPage1, Me.XtraTabPage2})
        '
        'XtraTabPage1
        '
        Me.XtraTabPage1.Controls.Add(Me.Button1)
        Me.XtraTabPage1.Controls.Add(Me.gc1)
        Me.XtraTabPage1.Controls.Add(Me.btn_consultar)
        Me.XtraTabPage1.Controls.Add(Me.Label3)
        Me.XtraTabPage1.Controls.Add(Me.de_final)
        Me.XtraTabPage1.Controls.Add(Me.Label4)
        Me.XtraTabPage1.Controls.Add(Me.de_ini)
        Me.XtraTabPage1.Name = "XtraTabPage1"
        Me.XtraTabPage1.Size = New System.Drawing.Size(1435, 720)
        Me.XtraTabPage1.Text = "Produccion"
        '
        'Button1
        '
        Me.Button1.FlatAppearance.BorderColor = System.Drawing.Color.Green
        Me.Button1.FlatAppearance.BorderSize = 2
        Me.Button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.Button1.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Button1.Location = New System.Drawing.Point(514, 35)
        Me.Button1.Name = "Button1"
        Me.Button1.Size = New System.Drawing.Size(106, 32)
        Me.Button1.TabIndex = 22
        Me.Button1.Text = "Enviar a Excel"
        Me.Button1.UseVisualStyleBackColor = True
        '
        'gc1
        '
        Me.gc1.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
                    Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.gc1.ContextMenuStrip = Me.menu_coments_pr
        Me.gc1.Location = New System.Drawing.Point(3, 73)
        Me.gc1.MainView = Me.gv1
        Me.gc1.Name = "gc1"
        Me.gc1.Size = New System.Drawing.Size(1429, 644)
        Me.gc1.TabIndex = 21
        Me.gc1.ViewCollection.AddRange(New DevExpress.XtraGrid.Views.Base.BaseView() {Me.gv1})
        '
        'menu_coments_pr
        '
        Me.menu_coments_pr.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.ComentariosToolStripMenuItem1})
        Me.menu_coments_pr.Name = "menu_coments_pr"
        Me.menu_coments_pr.Size = New System.Drawing.Size(143, 26)
        '
        'ComentariosToolStripMenuItem1
        '
        Me.ComentariosToolStripMenuItem1.Name = "ComentariosToolStripMenuItem1"
        Me.ComentariosToolStripMenuItem1.Size = New System.Drawing.Size(142, 22)
        Me.ComentariosToolStripMenuItem1.Text = "Comentarios"
        '
        'gv1
        '
        Me.gv1.GridControl = Me.gc1
        Me.gv1.Name = "gv1"
        Me.gv1.OptionsBehavior.Editable = False
        Me.gv1.OptionsView.ShowAutoFilterRow = True
        Me.gv1.OptionsView.ShowGroupPanel = False
        '
        'btn_consultar
        '
        Me.btn_consultar.FlatAppearance.BorderColor = System.Drawing.Color.Green
        Me.btn_consultar.FlatAppearance.BorderSize = 2
        Me.btn_consultar.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btn_consultar.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btn_consultar.Location = New System.Drawing.Point(381, 35)
        Me.btn_consultar.Name = "btn_consultar"
        Me.btn_consultar.Size = New System.Drawing.Size(106, 32)
        Me.btn_consultar.TabIndex = 20
        Me.btn_consultar.Text = "Consultar"
        Me.btn_consultar.UseVisualStyleBackColor = True
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.Location = New System.Drawing.Point(200, 12)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(84, 20)
        Me.Label3.TabIndex = 19
        Me.Label3.Text = "Fecha Fin:"
        '
        'de_final
        '
        Me.de_final.EditValue = Nothing
        Me.de_final.Location = New System.Drawing.Point(203, 39)
        Me.de_final.Name = "de_final"
        Me.de_final.Properties.Appearance.BorderColor = System.Drawing.Color.SteelBlue
        Me.de_final.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.de_final.Properties.Appearance.Options.UseBorderColor = True
        Me.de_final.Properties.Appearance.Options.UseFont = True
        Me.de_final.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.Flat
        Me.de_final.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.de_final.Properties.VistaTimeProperties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton})
        Me.de_final.Size = New System.Drawing.Size(147, 28)
        Me.de_final.TabIndex = 18
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label4.Location = New System.Drawing.Point(16, 12)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(99, 20)
        Me.Label4.TabIndex = 17
        Me.Label4.Text = "Fecha Inicio:"
        '
        'de_ini
        '
        Me.de_ini.EditValue = Nothing
        Me.de_ini.Location = New System.Drawing.Point(19, 39)
        Me.de_ini.Name = "de_ini"
        Me.de_ini.Properties.Appearance.BorderColor = System.Drawing.Color.SteelBlue
        Me.de_ini.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.de_ini.Properties.Appearance.Options.UseBorderColor = True
        Me.de_ini.Properties.Appearance.Options.UseFont = True
        Me.de_ini.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.Flat
        Me.de_ini.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.de_ini.Properties.VistaTimeProperties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton})
        Me.de_ini.Size = New System.Drawing.Size(147, 28)
        Me.de_ini.TabIndex = 16
        '
        'XtraTabPage2
        '
        Me.XtraTabPage2.Controls.Add(Me.Button2)
        Me.XtraTabPage2.Controls.Add(Me.btn_buscar)
        Me.XtraTabPage2.Controls.Add(Me.Label2)
        Me.XtraTabPage2.Controls.Add(Me.de_fin)
        Me.XtraTabPage2.Controls.Add(Me.Label1)
        Me.XtraTabPage2.Controls.Add(Me.de_inicio)
        Me.XtraTabPage2.Controls.Add(Me.gc2)
        Me.XtraTabPage2.Name = "XtraTabPage2"
        Me.XtraTabPage2.Size = New System.Drawing.Size(1491, 720)
        Me.XtraTabPage2.Text = "Tiempo Muerto"
        '
        'Button2
        '
        Me.Button2.FlatAppearance.BorderColor = System.Drawing.Color.Green
        Me.Button2.FlatAppearance.BorderSize = 2
        Me.Button2.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.Button2.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Button2.Location = New System.Drawing.Point(507, 36)
        Me.Button2.Name = "Button2"
        Me.Button2.Size = New System.Drawing.Size(106, 32)
        Me.Button2.TabIndex = 21
        Me.Button2.Text = "Enviar a Excel"
        Me.Button2.UseVisualStyleBackColor = True
        '
        'btn_buscar
        '
        Me.btn_buscar.FlatAppearance.BorderColor = System.Drawing.Color.Green
        Me.btn_buscar.FlatAppearance.BorderSize = 2
        Me.btn_buscar.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btn_buscar.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btn_buscar.Location = New System.Drawing.Point(373, 36)
        Me.btn_buscar.Name = "btn_buscar"
        Me.btn_buscar.Size = New System.Drawing.Size(106, 32)
        Me.btn_buscar.TabIndex = 15
        Me.btn_buscar.Text = "Consultar"
        Me.btn_buscar.UseVisualStyleBackColor = True
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.Location = New System.Drawing.Point(192, 13)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(84, 20)
        Me.Label2.TabIndex = 4
        Me.Label2.Text = "Fecha Fin:"
        '
        'de_fin
        '
        Me.de_fin.EditValue = Nothing
        Me.de_fin.Location = New System.Drawing.Point(195, 40)
        Me.de_fin.Name = "de_fin"
        Me.de_fin.Properties.Appearance.BorderColor = System.Drawing.Color.SteelBlue
        Me.de_fin.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.de_fin.Properties.Appearance.Options.UseBorderColor = True
        Me.de_fin.Properties.Appearance.Options.UseFont = True
        Me.de_fin.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.Flat
        Me.de_fin.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.de_fin.Properties.VistaTimeProperties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton})
        Me.de_fin.Size = New System.Drawing.Size(147, 28)
        Me.de_fin.TabIndex = 3
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(8, 13)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(99, 20)
        Me.Label1.TabIndex = 2
        Me.Label1.Text = "Fecha Inicio:"
        '
        'de_inicio
        '
        Me.de_inicio.EditValue = Nothing
        Me.de_inicio.Location = New System.Drawing.Point(11, 40)
        Me.de_inicio.Name = "de_inicio"
        Me.de_inicio.Properties.Appearance.BorderColor = System.Drawing.Color.SteelBlue
        Me.de_inicio.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.de_inicio.Properties.Appearance.Options.UseBorderColor = True
        Me.de_inicio.Properties.Appearance.Options.UseFont = True
        Me.de_inicio.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.Flat
        Me.de_inicio.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.de_inicio.Properties.VistaTimeProperties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton})
        Me.de_inicio.Size = New System.Drawing.Size(147, 28)
        Me.de_inicio.TabIndex = 1
        '
        'gc2
        '
        Me.gc2.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
                    Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.gc2.ContextMenuStrip = Me.menu_coments_tm
        Me.gc2.Location = New System.Drawing.Point(3, 74)
        Me.gc2.MainView = Me.gv2
        Me.gc2.Name = "gc2"
        Me.gc2.Size = New System.Drawing.Size(1482, 640)
        Me.gc2.TabIndex = 0
        Me.gc2.ViewCollection.AddRange(New DevExpress.XtraGrid.Views.Base.BaseView() {Me.gv2})
        '
        'menu_coments_tm
        '
        Me.menu_coments_tm.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.ComentariosToolStripMenuItem})
        Me.menu_coments_tm.Name = "menu_notificaciones"
        Me.menu_coments_tm.Size = New System.Drawing.Size(242, 26)
        '
        'ComentariosToolStripMenuItem
        '
        Me.ComentariosToolStripMenuItem.Name = "ComentariosToolStripMenuItem"
        Me.ComentariosToolStripMenuItem.Size = New System.Drawing.Size(241, 22)
        Me.ComentariosToolStripMenuItem.Text = "Comentarios de tiempo muerto"
        '
        'gv2
        '
        Me.gv2.GridControl = Me.gc2
        Me.gv2.Name = "gv2"
        Me.gv2.OptionsBehavior.Editable = False
        Me.gv2.OptionsView.ShowAutoFilterRow = True
        Me.gv2.OptionsView.ShowGroupPanel = False
        '
        'aaids_monitor_seguimiento_contramedidas
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1444, 751)
        Me.Controls.Add(Me.XtraTabControl1)
        Me.Name = "aaids_monitor_seguimiento_contramedidas"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "AAIDS - Seguimiento a Contramedidas"
        Me.WindowState = System.Windows.Forms.FormWindowState.Maximized
        CType(Me.XtraTabControl1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.XtraTabControl1.ResumeLayout(False)
        Me.XtraTabPage1.ResumeLayout(False)
        Me.XtraTabPage1.PerformLayout()
        CType(Me.gc1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.menu_coments_pr.ResumeLayout(False)
        CType(Me.gv1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.de_final.Properties.VistaTimeProperties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.de_final.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.de_ini.Properties.VistaTimeProperties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.de_ini.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        Me.XtraTabPage2.ResumeLayout(False)
        Me.XtraTabPage2.PerformLayout()
        CType(Me.de_fin.Properties.VistaTimeProperties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.de_fin.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.de_inicio.Properties.VistaTimeProperties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.de_inicio.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.gc2, System.ComponentModel.ISupportInitialize).EndInit()
        Me.menu_coments_tm.ResumeLayout(False)
        CType(Me.gv2, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents XtraTabControl1 As DevExpress.XtraTab.XtraTabControl
    Friend WithEvents XtraTabPage2 As DevExpress.XtraTab.XtraTabPage
    Friend WithEvents XtraTabPage1 As DevExpress.XtraTab.XtraTabPage
    Friend WithEvents gc2 As DevExpress.XtraGrid.GridControl
    Friend WithEvents gv2 As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents de_inicio As DevExpress.XtraEditors.DateEdit
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents de_fin As DevExpress.XtraEditors.DateEdit
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents btn_buscar As System.Windows.Forms.Button
    Friend WithEvents menu_coments_tm As System.Windows.Forms.ContextMenuStrip
    Friend WithEvents ComentariosToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents gc1 As DevExpress.XtraGrid.GridControl
    Friend WithEvents gv1 As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents btn_consultar As System.Windows.Forms.Button
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents de_final As DevExpress.XtraEditors.DateEdit
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents de_ini As DevExpress.XtraEditors.DateEdit
    Friend WithEvents menu_coments_pr As System.Windows.Forms.ContextMenuStrip
    Friend WithEvents ComentariosToolStripMenuItem1 As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents Button1 As System.Windows.Forms.Button
    Friend WithEvents Button2 As System.Windows.Forms.Button
End Class
