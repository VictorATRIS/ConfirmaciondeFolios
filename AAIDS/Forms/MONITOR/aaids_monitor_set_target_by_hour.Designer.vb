<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class aaids_monitor_set_target_by_hour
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(aaids_monitor_set_target_by_hour))
        Me.TB_linea = New DevExpress.XtraEditors.TextEdit
        Me.LabelControl2 = New DevExpress.XtraEditors.LabelControl
        Me.CB_turno = New DevExpress.XtraEditors.ComboBoxEdit
        Me.LabelControl1 = New DevExpress.XtraEditors.LabelControl
        Me.Btn_guardar = New DevExpress.XtraEditors.SimpleButton
        Me.gc1 = New DevExpress.XtraGrid.GridControl
        Me.gv1 = New DevExpress.XtraGrid.Views.Grid.GridView
        Me.LabelControl4 = New DevExpress.XtraEditors.LabelControl
        Me.btn_Calcular = New DevExpress.XtraEditors.SimpleButton
        Me.te_Meta = New DevExpress.XtraEditors.TextEdit
        Me.lbl_totalmins = New DevExpress.XtraEditors.LabelControl
        Me.LabelControl3 = New DevExpress.XtraEditors.LabelControl
        Me.LabelControl5 = New DevExpress.XtraEditors.LabelControl
        Me.lbl_seg = New DevExpress.XtraEditors.LabelControl
        Me.lbl_fatiga = New DevExpress.XtraEditors.LabelControl
        Me.LabelControl7 = New DevExpress.XtraEditors.LabelControl
        Me.lbl_totalfatiga = New DevExpress.XtraEditors.LabelControl
        Me.lbl_tcFatiga = New DevExpress.XtraEditors.LabelControl
        Me.lbl_subTC = New DevExpress.XtraEditors.LabelControl
        Me.lbl_tc = New DevExpress.XtraEditors.LabelControl
        Me.lbl_Suma = New DevExpress.XtraEditors.LabelControl
        Me.LabelControl6 = New DevExpress.XtraEditors.LabelControl
        CType(Me.TB_linea.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.CB_turno.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.gc1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.gv1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.te_Meta.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'TB_linea
        '
        Me.TB_linea.Enabled = False
        Me.TB_linea.Location = New System.Drawing.Point(54, 14)
        Me.TB_linea.Name = "TB_linea"
        Me.TB_linea.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 10.25!)
        Me.TB_linea.Properties.Appearance.Options.UseFont = True
        Me.TB_linea.Properties.AppearanceDisabled.BackColor = System.Drawing.Color.White
        Me.TB_linea.Properties.AppearanceDisabled.Options.UseBackColor = True
        Me.TB_linea.Size = New System.Drawing.Size(63, 23)
        Me.TB_linea.TabIndex = 11
        '
        'LabelControl2
        '
        Me.LabelControl2.Appearance.Font = New System.Drawing.Font("Tahoma", 10.25!)
        Me.LabelControl2.Appearance.Options.UseFont = True
        Me.LabelControl2.Location = New System.Drawing.Point(12, 17)
        Me.LabelControl2.Name = "LabelControl2"
        Me.LabelControl2.Size = New System.Drawing.Size(36, 17)
        Me.LabelControl2.TabIndex = 10
        Me.LabelControl2.Text = "Linea:"
        '
        'CB_turno
        '
        Me.CB_turno.EditValue = "1"
        Me.CB_turno.Location = New System.Drawing.Point(185, 14)
        Me.CB_turno.Name = "CB_turno"
        Me.CB_turno.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 10.25!)
        Me.CB_turno.Properties.Appearance.Options.UseFont = True
        Me.CB_turno.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.CB_turno.Properties.Items.AddRange(New Object() {"1", "2"})
        Me.CB_turno.Size = New System.Drawing.Size(49, 23)
        Me.CB_turno.TabIndex = 9
        '
        'LabelControl1
        '
        Me.LabelControl1.Appearance.Font = New System.Drawing.Font("Tahoma", 10.25!)
        Me.LabelControl1.Appearance.Options.UseFont = True
        Me.LabelControl1.Location = New System.Drawing.Point(137, 17)
        Me.LabelControl1.Name = "LabelControl1"
        Me.LabelControl1.Size = New System.Drawing.Size(42, 17)
        Me.LabelControl1.TabIndex = 8
        Me.LabelControl1.Text = "Turno:"
        '
        'Btn_guardar
        '
        Me.Btn_guardar.Appearance.Font = New System.Drawing.Font("Tahoma", 10.25!)
        Me.Btn_guardar.Appearance.Options.UseFont = True
        Me.Btn_guardar.Enabled = False
        Me.Btn_guardar.Image = CType(resources.GetObject("Btn_guardar.Image"), System.Drawing.Image)
        Me.Btn_guardar.Location = New System.Drawing.Point(756, 4)
        Me.Btn_guardar.Name = "Btn_guardar"
        Me.Btn_guardar.Size = New System.Drawing.Size(116, 39)
        Me.Btn_guardar.TabIndex = 7
        Me.Btn_guardar.Text = "Actualizar"
        '
        'gc1
        '
        Me.gc1.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
                    Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.gc1.Location = New System.Drawing.Point(-1, 49)
        Me.gc1.MainView = Me.gv1
        Me.gc1.Name = "gc1"
        Me.gc1.Size = New System.Drawing.Size(885, 556)
        Me.gc1.TabIndex = 12
        Me.gc1.ViewCollection.AddRange(New DevExpress.XtraGrid.Views.Base.BaseView() {Me.gv1})
        '
        'gv1
        '
        Me.gv1.Appearance.HeaderPanel.Font = New System.Drawing.Font("Tahoma", 10.0!)
        Me.gv1.Appearance.HeaderPanel.Options.UseFont = True
        Me.gv1.Appearance.Row.Font = New System.Drawing.Font("Tahoma", 14.0!)
        Me.gv1.Appearance.Row.Options.UseFont = True
        Me.gv1.GridControl = Me.gc1
        Me.gv1.Name = "gv1"
        Me.gv1.OptionsCustomization.AllowFilter = False
        Me.gv1.OptionsCustomization.AllowGroup = False
        Me.gv1.OptionsCustomization.AllowSort = False
        Me.gv1.OptionsSelection.MultiSelect = True
        Me.gv1.OptionsSelection.MultiSelectMode = DevExpress.XtraGrid.Views.Grid.GridMultiSelectMode.CellSelect
        Me.gv1.OptionsView.EnableAppearanceEvenRow = True
        Me.gv1.OptionsView.ShowGroupPanel = False
        Me.gv1.RowHeight = 50
        '
        'LabelControl4
        '
        Me.LabelControl4.Appearance.Font = New System.Drawing.Font("Tahoma", 12.25!)
        Me.LabelControl4.Appearance.Options.UseFont = True
        Me.LabelControl4.Location = New System.Drawing.Point(287, 15)
        Me.LabelControl4.Name = "LabelControl4"
        Me.LabelControl4.Size = New System.Drawing.Size(155, 19)
        Me.LabelControl4.TabIndex = 15
        Me.LabelControl4.Text = "Estimado meta diaria:"
        '
        'btn_Calcular
        '
        Me.btn_Calcular.Appearance.Font = New System.Drawing.Font("Tahoma", 10.25!)
        Me.btn_Calcular.Appearance.Options.UseFont = True
        Me.btn_Calcular.Image = CType(resources.GetObject("btn_Calcular.Image"), System.Drawing.Image)
        Me.btn_Calcular.Location = New System.Drawing.Point(634, 4)
        Me.btn_Calcular.Name = "btn_Calcular"
        Me.btn_Calcular.Size = New System.Drawing.Size(116, 39)
        Me.btn_Calcular.TabIndex = 16
        Me.btn_Calcular.Text = "Calcular"
        '
        'te_Meta
        '
        Me.te_Meta.Location = New System.Drawing.Point(448, 4)
        Me.te_Meta.Name = "te_Meta"
        Me.te_Meta.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 18.25!)
        Me.te_Meta.Properties.Appearance.Options.UseFont = True
        Me.te_Meta.Size = New System.Drawing.Size(121, 36)
        Me.te_Meta.TabIndex = 17
        '
        'lbl_totalmins
        '
        Me.lbl_totalmins.Location = New System.Drawing.Point(110, 556)
        Me.lbl_totalmins.Name = "lbl_totalmins"
        Me.lbl_totalmins.Size = New System.Drawing.Size(29, 13)
        Me.lbl_totalmins.TabIndex = 18
        Me.lbl_totalmins.Text = "Linea:"
        '
        'LabelControl3
        '
        Me.LabelControl3.Location = New System.Drawing.Point(47, 556)
        Me.LabelControl3.Name = "LabelControl3"
        Me.LabelControl3.Size = New System.Drawing.Size(53, 13)
        Me.LabelControl3.TabIndex = 19
        Me.LabelControl3.Text = "MinsTurno:"
        '
        'LabelControl5
        '
        Me.LabelControl5.Location = New System.Drawing.Point(47, 575)
        Me.LabelControl5.Name = "LabelControl5"
        Me.LabelControl5.Size = New System.Drawing.Size(45, 13)
        Me.LabelControl5.TabIndex = 20
        Me.LabelControl5.Text = "Total Seg"
        '
        'lbl_seg
        '
        Me.lbl_seg.Location = New System.Drawing.Point(110, 575)
        Me.lbl_seg.Name = "lbl_seg"
        Me.lbl_seg.Size = New System.Drawing.Size(29, 13)
        Me.lbl_seg.TabIndex = 21
        Me.lbl_seg.Text = "Linea:"
        '
        'lbl_fatiga
        '
        Me.lbl_fatiga.Location = New System.Drawing.Point(244, 556)
        Me.lbl_fatiga.Name = "lbl_fatiga"
        Me.lbl_fatiga.Size = New System.Drawing.Size(29, 13)
        Me.lbl_fatiga.TabIndex = 22
        Me.lbl_fatiga.Text = "Linea:"
        '
        'LabelControl7
        '
        Me.LabelControl7.Location = New System.Drawing.Point(185, 556)
        Me.LabelControl7.Name = "LabelControl7"
        Me.LabelControl7.Size = New System.Drawing.Size(30, 13)
        Me.LabelControl7.TabIndex = 23
        Me.LabelControl7.Text = "Fatiga"
        '
        'lbl_totalfatiga
        '
        Me.lbl_totalfatiga.Location = New System.Drawing.Point(244, 575)
        Me.lbl_totalfatiga.Name = "lbl_totalfatiga"
        Me.lbl_totalfatiga.Size = New System.Drawing.Size(29, 13)
        Me.lbl_totalfatiga.TabIndex = 24
        Me.lbl_totalfatiga.Text = "Linea:"
        '
        'lbl_tcFatiga
        '
        Me.lbl_tcFatiga.Location = New System.Drawing.Point(368, 556)
        Me.lbl_tcFatiga.Name = "lbl_tcFatiga"
        Me.lbl_tcFatiga.Size = New System.Drawing.Size(29, 13)
        Me.lbl_tcFatiga.TabIndex = 25
        Me.lbl_tcFatiga.Text = "Linea:"
        '
        'lbl_subTC
        '
        Me.lbl_subTC.Location = New System.Drawing.Point(586, 556)
        Me.lbl_subTC.Name = "lbl_subTC"
        Me.lbl_subTC.Size = New System.Drawing.Size(29, 13)
        Me.lbl_subTC.TabIndex = 26
        Me.lbl_subTC.Text = "Linea:"
        '
        'lbl_tc
        '
        Me.lbl_tc.Location = New System.Drawing.Point(586, 575)
        Me.lbl_tc.Name = "lbl_tc"
        Me.lbl_tc.Size = New System.Drawing.Size(29, 13)
        Me.lbl_tc.TabIndex = 27
        Me.lbl_tc.Text = "Linea:"
        '
        'lbl_Suma
        '
        Me.lbl_Suma.Appearance.BackColor = System.Drawing.Color.White
        Me.lbl_Suma.Appearance.Font = New System.Drawing.Font("Tahoma", 18.25!)
        Me.lbl_Suma.Appearance.ForeColor = System.Drawing.Color.Blue
        Me.lbl_Suma.Appearance.Options.UseBackColor = True
        Me.lbl_Suma.Appearance.Options.UseFont = True
        Me.lbl_Suma.Appearance.Options.UseForeColor = True
        Me.lbl_Suma.Location = New System.Drawing.Point(826, 534)
        Me.lbl_Suma.Name = "lbl_Suma"
        Me.lbl_Suma.Size = New System.Drawing.Size(52, 29)
        Me.lbl_Suma.TabIndex = 28
        Me.lbl_Suma.Text = "0000"
        '
        'LabelControl6
        '
        Me.LabelControl6.Appearance.BackColor = System.Drawing.Color.White
        Me.LabelControl6.Appearance.Font = New System.Drawing.Font("Tahoma", 18.25!)
        Me.LabelControl6.Appearance.ForeColor = System.Drawing.Color.Blue
        Me.LabelControl6.Appearance.Options.UseBackColor = True
        Me.LabelControl6.Appearance.Options.UseFont = True
        Me.LabelControl6.Appearance.Options.UseForeColor = True
        Me.LabelControl6.Location = New System.Drawing.Point(759, 534)
        Me.LabelControl6.Name = "LabelControl6"
        Me.LabelControl6.Size = New System.Drawing.Size(61, 29)
        Me.LabelControl6.TabIndex = 29
        Me.LabelControl6.Text = "Total:"
        '
        'aaids_monitor_set_target_by_hour
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(884, 605)
        Me.Controls.Add(Me.gc1)
        Me.Controls.Add(Me.LabelControl6)
        Me.Controls.Add(Me.lbl_Suma)
        Me.Controls.Add(Me.lbl_tc)
        Me.Controls.Add(Me.lbl_subTC)
        Me.Controls.Add(Me.lbl_tcFatiga)
        Me.Controls.Add(Me.lbl_totalfatiga)
        Me.Controls.Add(Me.LabelControl7)
        Me.Controls.Add(Me.lbl_fatiga)
        Me.Controls.Add(Me.lbl_seg)
        Me.Controls.Add(Me.LabelControl5)
        Me.Controls.Add(Me.LabelControl3)
        Me.Controls.Add(Me.lbl_totalmins)
        Me.Controls.Add(Me.te_Meta)
        Me.Controls.Add(Me.btn_Calcular)
        Me.Controls.Add(Me.LabelControl4)
        Me.Controls.Add(Me.TB_linea)
        Me.Controls.Add(Me.LabelControl2)
        Me.Controls.Add(Me.CB_turno)
        Me.Controls.Add(Me.LabelControl1)
        Me.Controls.Add(Me.Btn_guardar)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "aaids_monitor_set_target_by_hour"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "AAIDS - Establecer metas por hora"
        CType(Me.TB_linea.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.CB_turno.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.gc1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.gv1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.te_Meta.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents TB_linea As DevExpress.XtraEditors.TextEdit
    Friend WithEvents LabelControl2 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents CB_turno As DevExpress.XtraEditors.ComboBoxEdit
    Friend WithEvents LabelControl1 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents Btn_guardar As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents gc1 As DevExpress.XtraGrid.GridControl
    Friend WithEvents gv1 As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents LabelControl4 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents btn_Calcular As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents te_Meta As DevExpress.XtraEditors.TextEdit
    Friend WithEvents lbl_totalmins As DevExpress.XtraEditors.LabelControl
    Friend WithEvents LabelControl3 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents LabelControl5 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents lbl_seg As DevExpress.XtraEditors.LabelControl
    Friend WithEvents lbl_fatiga As DevExpress.XtraEditors.LabelControl
    Friend WithEvents LabelControl7 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents lbl_totalfatiga As DevExpress.XtraEditors.LabelControl
    Friend WithEvents lbl_tcFatiga As DevExpress.XtraEditors.LabelControl
    Friend WithEvents lbl_subTC As DevExpress.XtraEditors.LabelControl
    Friend WithEvents lbl_tc As DevExpress.XtraEditors.LabelControl
    Friend WithEvents lbl_Suma As DevExpress.XtraEditors.LabelControl
    Friend WithEvents LabelControl6 As DevExpress.XtraEditors.LabelControl
End Class
