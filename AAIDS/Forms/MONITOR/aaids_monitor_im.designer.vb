<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class aaids_monitor_im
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(aaids_monitor_im))
        Dim ConditionValidationRule1 As DevExpress.XtraEditors.DXErrorProvider.ConditionValidationRule = New DevExpress.XtraEditors.DXErrorProvider.ConditionValidationRule
        Dim ConditionValidationRule2 As DevExpress.XtraEditors.DXErrorProvider.ConditionValidationRule = New DevExpress.XtraEditors.DXErrorProvider.ConditionValidationRule
        Me.PB1 = New System.Windows.Forms.ProgressBar
        Me.LabelControl6 = New DevExpress.XtraEditors.LabelControl
        Me.LabelControl7 = New DevExpress.XtraEditors.LabelControl
        Me.XtraTabControl1 = New DevExpress.XtraTab.XtraTabControl
        Me.XtraTabPage1 = New DevExpress.XtraTab.XtraTabPage
        Me.btn_mActualizar = New DevExpress.XtraEditors.SimpleButton
        Me.gc_inserc = New DevExpress.XtraGrid.GridControl
        Me.gv_inserc = New DevExpress.XtraGrid.Views.Grid.GridView
        Me.GroupControl5 = New DevExpress.XtraEditors.GroupControl
        Me.CE_Actualiza_IM = New DevExpress.XtraEditors.CheckEdit
        Me.TE_Actualiza_IM = New DevExpress.XtraEditors.TextEdit
        Me.BarManager1 = New DevExpress.XtraBars.BarManager(Me.components)
        Me.barDockControlTop = New DevExpress.XtraBars.BarDockControl
        Me.barDockControlBottom = New DevExpress.XtraBars.BarDockControl
        Me.barDockControlLeft = New DevExpress.XtraBars.BarDockControl
        Me.barDockControlRight = New DevExpress.XtraBars.BarDockControl
        Me.BarButtonItem1 = New DevExpress.XtraBars.BarButtonItem
        Me.LabelControl15 = New DevExpress.XtraEditors.LabelControl
        Me.SimpleButton3 = New DevExpress.XtraEditors.SimpleButton
        Me.LabelControl2 = New DevExpress.XtraEditors.LabelControl
        Me.lbl_Porcentaje = New DevExpress.XtraEditors.LabelControl
        Me.XtraTabPage2 = New DevExpress.XtraTab.XtraTabPage
        Me.gc_iReporte = New DevExpress.XtraGrid.GridControl
        Me.gv_iReporte = New DevExpress.XtraGrid.Views.Grid.GridView
        Me.GridView4 = New DevExpress.XtraGrid.Views.Grid.GridView
        Me.GroupControl2 = New DevExpress.XtraEditors.GroupControl
        Me.lbl_lider_insercion = New DevExpress.XtraEditors.LabelControl
        Me.LabelControl32 = New DevExpress.XtraEditors.LabelControl
        Me.rb_CRslt2 = New System.Windows.Forms.RadioButton
        Me.rb_CResult = New System.Windows.Forms.RadioButton
        Me.CB_turno = New DevExpress.XtraEditors.ComboBoxEdit
        Me.LabelControl3 = New DevExpress.XtraEditors.LabelControl
        Me.LabelControl1 = New DevExpress.XtraEditors.LabelControl
        Me.SimpleButton1 = New DevExpress.XtraEditors.SimpleButton
        Me.de_miFecha = New DevExpress.XtraEditors.DateEdit
        Me.lbl_IM_Estacion = New DevExpress.XtraEditors.LabelControl
        Me.Lbl_IM_Operador = New DevExpress.XtraEditors.LabelControl
        Me.Lbl_Mensaje = New System.Windows.Forms.Label
        Me.PB_Stat = New System.Windows.Forms.PictureBox
        Me.TB_Codigo_Empl = New System.Windows.Forms.TextBox
        Me.SerialPort1 = New System.IO.Ports.SerialPort(Me.components)
        Me.Timer_Listener = New System.Windows.Forms.Timer(Me.components)
        Me.Bar3 = New DevExpress.XtraBars.Bar
        Me.Bar1 = New DevExpress.XtraBars.Bar
        Me.XtraTabPage3 = New DevExpress.XtraTab.XtraTabPage
        Me.SimpleButton2 = New DevExpress.XtraEditors.SimpleButton
        Me.LabelControl4 = New DevExpress.XtraEditors.LabelControl
        Me.LabelControl5 = New DevExpress.XtraEditors.LabelControl
        Me.GridControl3 = New DevExpress.XtraGrid.GridControl
        Me.GridView2 = New DevExpress.XtraGrid.Views.Grid.GridView
        Me.XtraTabPage4 = New DevExpress.XtraTab.XtraTabPage
        Me.GridControl4 = New DevExpress.XtraGrid.GridControl
        Me.GridView5 = New DevExpress.XtraGrid.Views.Grid.GridView
        Me.GridView6 = New DevExpress.XtraGrid.Views.Grid.GridView
        Me.GroupControl3 = New DevExpress.XtraEditors.GroupControl
        Me.ComboBoxEdit1 = New DevExpress.XtraEditors.ComboBoxEdit
        Me.LabelControl8 = New DevExpress.XtraEditors.LabelControl
        Me.LabelControl9 = New DevExpress.XtraEditors.LabelControl
        Me.SimpleButton4 = New DevExpress.XtraEditors.SimpleButton
        Me.DateEdit1 = New DevExpress.XtraEditors.DateEdit
        Me.XtraTabControl2 = New DevExpress.XtraTab.XtraTabControl
        Me.XtraTabPage5 = New DevExpress.XtraTab.XtraTabPage
        Me.btn_faltas = New DevExpress.XtraEditors.SimpleButton
        Me.pan_Listado = New System.Windows.Forms.Panel
        Me.btn_Contraer = New DevExpress.XtraEditors.SimpleButton
        Me.GC_Attend = New DevExpress.XtraGrid.GridControl
        Me.ContextMenuStrip1 = New System.Windows.Forms.ContextMenuStrip(Me.components)
        Me.AgregarAsistenciaToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem
        Me.AgregarPuntoDeCambioToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem
        Me.TrabajarSinEstaEstacionToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem
        Me.RegistrarPuntoDeCambioTemporalToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem
        Me.ConfirmarPuntoDeCambioToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem
        Me.RemoverPuntoDeCambioToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem
        Me.MatrizDeFelxibilidadToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem
        Me.GV_Attend = New DevExpress.XtraGrid.Views.Grid.GridView
        Me.pan_Formacion = New System.Windows.Forms.Panel
        Me.TB_reloj = New System.Windows.Forms.TextBox
        Me.btn_Expandir = New DevExpress.XtraEditors.SimpleButton
        Me.RB_2M = New System.Windows.Forms.RadioButton
        Me.RB_1M = New System.Windows.Forms.RadioButton
        Me.LabelControl13 = New DevExpress.XtraEditors.LabelControl
        Me.lbl_PorcentajeA = New DevExpress.XtraEditors.LabelControl
        Me.lbl_total_pts_cambio = New DevExpress.XtraEditors.LabelControl
        Me.XtraTabPage6 = New DevExpress.XtraTab.XtraTabPage
        Me.Panel1 = New System.Windows.Forms.Panel
        Me.gct_LiderInsercion = New DevExpress.XtraEditors.GroupControl
        Me.LabelControl30 = New DevExpress.XtraEditors.LabelControl
        Me.te_iLider = New System.Windows.Forms.TextBox
        Me.LabelControl29 = New DevExpress.XtraEditors.LabelControl
        Me.XtraTabPage8 = New DevExpress.XtraTab.XtraTabPage
        Me.Panel2 = New System.Windows.Forms.Panel
        Me.gct_Encinte = New DevExpress.XtraEditors.GroupControl
        Me.te_meLider = New System.Windows.Forms.TextBox
        Me.LabelControl24 = New DevExpress.XtraEditors.LabelControl
        Me.prog_Encinte = New System.Windows.Forms.ProgressBar
        Me.pb_eImg = New System.Windows.Forms.PictureBox
        Me.te_eNoReloj = New System.Windows.Forms.TextBox
        Me.Label1 = New System.Windows.Forms.Label
        Me.GaugeControl1 = New DevExpress.XtraGauges.Win.GaugeControl
        Me.DigitalGauge1 = New DevExpress.XtraGauges.Win.Gauges.Digital.DigitalGauge
        Me.DigitalBackgroundLayerComponent1 = New DevExpress.XtraGauges.Win.Gauges.Digital.DigitalBackgroundLayerComponent
        Me.lbl_eEstacion = New DevExpress.XtraEditors.LabelControl
        Me.LabelControl23 = New DevExpress.XtraEditors.LabelControl
        Me.lbl_eNOmbre = New DevExpress.XtraEditors.LabelControl
        Me.LabelControl25 = New DevExpress.XtraEditors.LabelControl
        Me.XtraTabControl3 = New DevExpress.XtraTab.XtraTabControl
        Me.XtraTabPage9 = New DevExpress.XtraTab.XtraTabPage
        Me.btn_eActualiza = New DevExpress.XtraEditors.SimpleButton
        Me.gc_eAsistencia = New DevExpress.XtraGrid.GridControl
        Me.gv_eAsistencia = New DevExpress.XtraGrid.Views.Grid.GridView
        Me.LabelControl18 = New DevExpress.XtraEditors.LabelControl
        Me.lbl_ePorcentaje = New DevExpress.XtraEditors.LabelControl
        Me.XtraTabPage10 = New DevExpress.XtraTab.XtraTabPage
        Me.gc_eRpt = New DevExpress.XtraGrid.GridControl
        Me.gv_eRpt = New DevExpress.XtraGrid.Views.Grid.GridView
        Me.GridView9 = New DevExpress.XtraGrid.Views.Grid.GridView
        Me.GroupControl8 = New DevExpress.XtraEditors.GroupControl
        Me.lbl_encinte_lider = New DevExpress.XtraEditors.LabelControl
        Me.LabelControl28 = New DevExpress.XtraEditors.LabelControl
        Me.rb_e2Metod = New System.Windows.Forms.RadioButton
        Me.rb_e1Metod = New System.Windows.Forms.RadioButton
        Me.cb_eTurno = New DevExpress.XtraEditors.ComboBoxEdit
        Me.LabelControl20 = New DevExpress.XtraEditors.LabelControl
        Me.LabelControl21 = New DevExpress.XtraEditors.LabelControl
        Me.btn_eConsultar = New DevExpress.XtraEditors.SimpleButton
        Me.de_eFecha = New DevExpress.XtraEditors.DateEdit
        Me.XtraTabPage7 = New DevExpress.XtraTab.XtraTabPage
        Me.GroupControl12 = New DevExpress.XtraEditors.GroupControl
        Me.Panel4 = New System.Windows.Forms.Panel
        Me.LabelControl27 = New DevExpress.XtraEditors.LabelControl
        Me.te_qagafetes = New DevExpress.XtraEditors.TextEdit
        Me.BTN_QA_ADD = New DevExpress.XtraEditors.SimpleButton
        Me.lu_qa_estacion = New DevExpress.XtraEditors.LookUpEdit
        Me.LabelControl26 = New DevExpress.XtraEditors.LabelControl
        Me.chk_pph = New DevExpress.XtraEditors.CheckEdit
        Me.chk_pc = New DevExpress.XtraEditors.CheckEdit
        Me.chk_yo = New DevExpress.XtraEditors.CheckEdit
        Me.chk_cc = New DevExpress.XtraEditors.CheckEdit
        Me.GroupControl9 = New DevExpress.XtraEditors.GroupControl
        Me.pnl_admin = New System.Windows.Forms.Panel
        Me.LabelControl31 = New DevExpress.XtraEditors.LabelControl
        Me.te_clave_admin = New DevExpress.XtraEditors.TextEdit
        Me.GroupControl4 = New DevExpress.XtraEditors.GroupControl
        Me.Check_encinte = New DevExpress.XtraEditors.CheckEdit
        Me.LookUp_estacion = New DevExpress.XtraEditors.LookUpEdit
        Me.pb_pph = New System.Windows.Forms.PictureBox
        Me.pb_yk = New System.Windows.Forms.PictureBox
        Me.pb_cc = New System.Windows.Forms.PictureBox
        Me.pb_pc = New System.Windows.Forms.PictureBox
        Me.chk_doblesta = New DevExpress.XtraEditors.CheckEdit
        Me.Check_insercion = New DevExpress.XtraEditors.CheckEdit
        Me.lbl_requierecert = New DevExpress.XtraEditors.LabelControl
        Me.lbl_idCertif = New DevExpress.XtraEditors.LabelControl
        Me.CB_Fturno = New DevExpress.XtraEditors.RadioGroup
        Me.LabelControl11 = New DevExpress.XtraEditors.LabelControl
        Me.Btn_agregar = New DevExpress.XtraEditors.SimpleButton
        Me.LabelControl12 = New DevExpress.XtraEditors.LabelControl
        Me.TB_empleado = New DevExpress.XtraEditors.TextEdit
        Me.LabelControl14 = New DevExpress.XtraEditors.LabelControl
        Me.GroupControl1 = New DevExpress.XtraEditors.GroupControl
        Me.Btn_eliminar = New DevExpress.XtraEditors.SimpleButton
        Me.GroupControl7 = New DevExpress.XtraEditors.GroupControl
        Me.btn_AdminLayout = New DevExpress.XtraEditors.SimpleButton
        Me.GC_Formacion = New DevExpress.XtraGrid.GridControl
        Me.GV_Formacion = New DevExpress.XtraGrid.Views.Grid.GridView
        Me.GroupControl6 = New DevExpress.XtraEditors.GroupControl
        Me.lbl_NoOpera = New DevExpress.XtraEditors.LabelControl
        Me.RB_2T = New System.Windows.Forms.RadioButton
        Me.RB_1T = New System.Windows.Forms.RadioButton
        Me.XtraTabPage11 = New DevExpress.XtraTab.XtraTabPage
        Me.lbl_fechaTurno = New DevExpress.XtraEditors.LabelControl
        Me.lbl_turnAct = New DevExpress.XtraEditors.LabelControl
        Me.lbl_turnoActual = New DevExpress.XtraEditors.LabelControl
        Me.GroupControl10 = New DevExpress.XtraEditors.GroupControl
        Me.GroupControl11 = New DevExpress.XtraEditors.GroupControl
        Me.gc_Dyna = New DevExpress.XtraGrid.GridControl
        Me.gv_Dyna = New DevExpress.XtraGrid.Views.Grid.GridView
        Me.btn_sustituir = New DevExpress.XtraEditors.SimpleButton
        Me.LabelControl17 = New DevExpress.XtraEditors.LabelControl
        Me.Panel3 = New System.Windows.Forms.Panel
        Me.LabelControl10 = New DevExpress.XtraEditors.LabelControl
        Me.lbl_dEscan = New DevExpress.XtraEditors.LabelControl
        Me.lbl_dTotal = New DevExpress.XtraEditors.LabelControl
        Me.btn_dGuardar = New DevExpress.XtraEditors.SimpleButton
        Me.te_dNoReloj = New DevExpress.XtraEditors.TextEdit
        Me.LabelControl22 = New DevExpress.XtraEditors.LabelControl
        Me.LabelControl16 = New DevExpress.XtraEditors.LabelControl
        Me.lu_dEstacion = New DevExpress.XtraEditors.LookUpEdit
        Me.LabelControl19 = New DevExpress.XtraEditors.LabelControl
        Me.Timer2 = New System.Windows.Forms.Timer(Me.components)
        Me.DxVP = New DevExpress.XtraEditors.DXErrorProvider.DXValidationProvider(Me.components)
        Me.tmr_Enc = New System.Windows.Forms.Timer(Me.components)
        Me.Timergafete = New System.Windows.Forms.Timer(Me.components)
        CType(Me.XtraTabControl1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.XtraTabControl1.SuspendLayout()
        Me.XtraTabPage1.SuspendLayout()
        CType(Me.gc_inserc, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.gv_inserc, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.GroupControl5, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupControl5.SuspendLayout()
        CType(Me.CE_Actualiza_IM.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TE_Actualiza_IM.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.BarManager1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.XtraTabPage2.SuspendLayout()
        CType(Me.gc_iReporte, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.gv_iReporte, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.GridView4, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.GroupControl2, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupControl2.SuspendLayout()
        CType(Me.CB_turno.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.de_miFecha.Properties.VistaTimeProperties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.de_miFecha.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PB_Stat, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.XtraTabPage3.SuspendLayout()
        CType(Me.GridControl3, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.GridView2, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.XtraTabPage4.SuspendLayout()
        CType(Me.GridControl4, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.GridView5, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.GridView6, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.GroupControl3, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupControl3.SuspendLayout()
        CType(Me.ComboBoxEdit1.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DateEdit1.Properties.VistaTimeProperties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DateEdit1.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.XtraTabControl2, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.XtraTabControl2.SuspendLayout()
        Me.XtraTabPage5.SuspendLayout()
        CType(Me.GC_Attend, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.ContextMenuStrip1.SuspendLayout()
        CType(Me.GV_Attend, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.XtraTabPage6.SuspendLayout()
        Me.Panel1.SuspendLayout()
        CType(Me.gct_LiderInsercion, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.gct_LiderInsercion.SuspendLayout()
        Me.XtraTabPage8.SuspendLayout()
        Me.Panel2.SuspendLayout()
        CType(Me.gct_Encinte, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.gct_Encinte.SuspendLayout()
        CType(Me.pb_eImg, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DigitalGauge1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DigitalBackgroundLayerComponent1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.XtraTabControl3, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.XtraTabControl3.SuspendLayout()
        Me.XtraTabPage9.SuspendLayout()
        CType(Me.gc_eAsistencia, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.gv_eAsistencia, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.XtraTabPage10.SuspendLayout()
        CType(Me.gc_eRpt, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.gv_eRpt, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.GridView9, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.GroupControl8, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupControl8.SuspendLayout()
        CType(Me.cb_eTurno.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.de_eFecha.Properties.VistaTimeProperties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.de_eFecha.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.XtraTabPage7.SuspendLayout()
        CType(Me.GroupControl12, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupControl12.SuspendLayout()
        Me.Panel4.SuspendLayout()
        CType(Me.te_qagafetes.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.lu_qa_estacion.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.chk_pph.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.chk_pc.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.chk_yo.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.chk_cc.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.GroupControl9, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupControl9.SuspendLayout()
        Me.pnl_admin.SuspendLayout()
        CType(Me.te_clave_admin.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.GroupControl4, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupControl4.SuspendLayout()
        CType(Me.Check_encinte.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.LookUp_estacion.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.pb_pph, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.pb_yk, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.pb_cc, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.pb_pc, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.chk_doblesta.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Check_insercion.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.CB_Fturno.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TB_empleado.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.GroupControl1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupControl1.SuspendLayout()
        CType(Me.GroupControl7, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupControl7.SuspendLayout()
        CType(Me.GC_Formacion, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.GV_Formacion, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.GroupControl6, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupControl6.SuspendLayout()
        Me.XtraTabPage11.SuspendLayout()
        CType(Me.GroupControl10, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupControl10.SuspendLayout()
        CType(Me.GroupControl11, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupControl11.SuspendLayout()
        CType(Me.gc_Dyna, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.gv_Dyna, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.te_dNoReloj.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.lu_dEstacion.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DxVP, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'PB1
        '
        Me.PB1.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.PB1.Location = New System.Drawing.Point(184, 464)
        Me.PB1.Name = "PB1"
        Me.PB1.Size = New System.Drawing.Size(456, 43)
        Me.PB1.TabIndex = 28
        Me.PB1.Visible = False
        '
        'LabelControl6
        '
        Me.LabelControl6.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.LabelControl6.Appearance.Font = New System.Drawing.Font("Tahoma", 16.75!, System.Drawing.FontStyle.Bold)
        Me.LabelControl6.Appearance.Options.UseFont = True
        Me.LabelControl6.Location = New System.Drawing.Point(198, 654)
        Me.LabelControl6.Name = "LabelControl6"
        Me.LabelControl6.Size = New System.Drawing.Size(102, 27)
        Me.LabelControl6.TabIndex = 26
        Me.LabelControl6.Text = "Estacion:"
        '
        'LabelControl7
        '
        Me.LabelControl7.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.LabelControl7.Appearance.Font = New System.Drawing.Font("Tahoma", 16.75!, System.Drawing.FontStyle.Bold)
        Me.LabelControl7.Appearance.Options.UseFont = True
        Me.LabelControl7.Location = New System.Drawing.Point(198, 620)
        Me.LabelControl7.Name = "LabelControl7"
        Me.LabelControl7.Size = New System.Drawing.Size(97, 27)
        Me.LabelControl7.TabIndex = 25
        Me.LabelControl7.Text = "Nombre:"
        '
        'XtraTabControl1
        '
        Me.XtraTabControl1.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.XtraTabControl1.Location = New System.Drawing.Point(712, 23)
        Me.XtraTabControl1.Name = "XtraTabControl1"
        Me.XtraTabControl1.SelectedTabPage = Me.XtraTabPage1
        Me.XtraTabControl1.Size = New System.Drawing.Size(615, 677)
        Me.XtraTabControl1.TabIndex = 24
        Me.XtraTabControl1.TabPages.AddRange(New DevExpress.XtraTab.XtraTabPage() {Me.XtraTabPage1, Me.XtraTabPage2})
        '
        'XtraTabPage1
        '
        Me.XtraTabPage1.Controls.Add(Me.btn_mActualizar)
        Me.XtraTabPage1.Controls.Add(Me.gc_inserc)
        Me.XtraTabPage1.Controls.Add(Me.GroupControl5)
        Me.XtraTabPage1.Controls.Add(Me.LabelControl2)
        Me.XtraTabPage1.Controls.Add(Me.lbl_Porcentaje)
        Me.XtraTabPage1.Name = "XtraTabPage1"
        Me.XtraTabPage1.Size = New System.Drawing.Size(606, 646)
        Me.XtraTabPage1.Text = "Resultados hoy"
        '
        'btn_mActualizar
        '
        Me.btn_mActualizar.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.btn_mActualizar.Image = CType(resources.GetObject("btn_mActualizar.Image"), System.Drawing.Image)
        Me.btn_mActualizar.Location = New System.Drawing.Point(15, 13)
        Me.btn_mActualizar.Name = "btn_mActualizar"
        Me.btn_mActualizar.Size = New System.Drawing.Size(38, 38)
        Me.btn_mActualizar.TabIndex = 39
        '
        'gc_inserc
        '
        Me.gc_inserc.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
                    Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.gc_inserc.Location = New System.Drawing.Point(-1, 57)
        Me.gc_inserc.MainView = Me.gv_inserc
        Me.gc_inserc.Name = "gc_inserc"
        Me.gc_inserc.Size = New System.Drawing.Size(608, 589)
        Me.gc_inserc.TabIndex = 29
        Me.gc_inserc.ViewCollection.AddRange(New DevExpress.XtraGrid.Views.Base.BaseView() {Me.gv_inserc})
        '
        'gv_inserc
        '
        Me.gv_inserc.Appearance.HeaderPanel.Font = New System.Drawing.Font("Tahoma", 10.0!)
        Me.gv_inserc.Appearance.HeaderPanel.Options.UseFont = True
        Me.gv_inserc.Appearance.Row.Font = New System.Drawing.Font("Tahoma", 12.0!)
        Me.gv_inserc.Appearance.Row.Options.UseFont = True
        Me.gv_inserc.GridControl = Me.gc_inserc
        Me.gv_inserc.Name = "gv_inserc"
        Me.gv_inserc.OptionsBehavior.Editable = False
        Me.gv_inserc.OptionsCustomization.AllowFilter = False
        Me.gv_inserc.OptionsCustomization.AllowGroup = False
        Me.gv_inserc.OptionsSelection.MultiSelect = True
        Me.gv_inserc.OptionsSelection.MultiSelectMode = DevExpress.XtraGrid.Views.Grid.GridMultiSelectMode.CellSelect
        Me.gv_inserc.OptionsView.EnableAppearanceEvenRow = True
        Me.gv_inserc.OptionsView.ShowGroupPanel = False
        Me.gv_inserc.RowHeight = 30
        '
        'GroupControl5
        '
        Me.GroupControl5.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.GroupControl5.AppearanceCaption.Font = New System.Drawing.Font("Tahoma", 10.0!)
        Me.GroupControl5.AppearanceCaption.Options.UseFont = True
        Me.GroupControl5.Controls.Add(Me.CE_Actualiza_IM)
        Me.GroupControl5.Controls.Add(Me.TE_Actualiza_IM)
        Me.GroupControl5.Controls.Add(Me.LabelControl15)
        Me.GroupControl5.Controls.Add(Me.SimpleButton3)
        Me.GroupControl5.Location = New System.Drawing.Point(78, 505)
        Me.GroupControl5.Name = "GroupControl5"
        Me.GroupControl5.Size = New System.Drawing.Size(449, 79)
        Me.GroupControl5.TabIndex = 30
        Me.GroupControl5.Text = "Agregar/Quitar de Metodo de Insercion"
        '
        'CE_Actualiza_IM
        '
        Me.CE_Actualiza_IM.Location = New System.Drawing.Point(114, 53)
        Me.CE_Actualiza_IM.Name = "CE_Actualiza_IM"
        Me.CE_Actualiza_IM.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 10.0!)
        Me.CE_Actualiza_IM.Properties.Appearance.Options.UseFont = True
        Me.CE_Actualiza_IM.Properties.Caption = "Realiza insercion"
        Me.CE_Actualiza_IM.Size = New System.Drawing.Size(142, 21)
        Me.CE_Actualiza_IM.TabIndex = 33
        '
        'TE_Actualiza_IM
        '
        Me.TE_Actualiza_IM.Location = New System.Drawing.Point(116, 26)
        Me.TE_Actualiza_IM.MenuManager = Me.BarManager1
        Me.TE_Actualiza_IM.Name = "TE_Actualiza_IM"
        Me.TE_Actualiza_IM.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.TE_Actualiza_IM.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 10.0!)
        Me.TE_Actualiza_IM.Properties.Appearance.Options.UseBackColor = True
        Me.TE_Actualiza_IM.Properties.Appearance.Options.UseFont = True
        Me.TE_Actualiza_IM.Properties.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.TE_Actualiza_IM.Size = New System.Drawing.Size(140, 23)
        Me.TE_Actualiza_IM.TabIndex = 31
        '
        'BarManager1
        '
        Me.BarManager1.DockControls.Add(Me.barDockControlTop)
        Me.BarManager1.DockControls.Add(Me.barDockControlBottom)
        Me.BarManager1.DockControls.Add(Me.barDockControlLeft)
        Me.BarManager1.DockControls.Add(Me.barDockControlRight)
        Me.BarManager1.Form = Me
        Me.BarManager1.Items.AddRange(New DevExpress.XtraBars.BarItem() {Me.BarButtonItem1})
        Me.BarManager1.MaxItemId = 1
        '
        'BarButtonItem1
        '
        Me.BarButtonItem1.Caption = "Opciones"
        Me.BarButtonItem1.Id = 0
        Me.BarButtonItem1.Name = "BarButtonItem1"
        '
        'LabelControl15
        '
        Me.LabelControl15.Appearance.Font = New System.Drawing.Font("Tahoma", 10.0!)
        Me.LabelControl15.Appearance.Options.UseFont = True
        Me.LabelControl15.Location = New System.Drawing.Point(19, 29)
        Me.LabelControl15.Name = "LabelControl15"
        Me.LabelControl15.Size = New System.Drawing.Size(72, 16)
        Me.LabelControl15.TabIndex = 32
        Me.LabelControl15.Text = "No. de reloj:"
        '
        'SimpleButton3
        '
        Me.SimpleButton3.Anchor = System.Windows.Forms.AnchorStyles.Bottom
        Me.SimpleButton3.Appearance.Font = New System.Drawing.Font("Tahoma", 10.0!)
        Me.SimpleButton3.Appearance.Options.UseFont = True
        Me.SimpleButton3.Enabled = False
        Me.SimpleButton3.Location = New System.Drawing.Point(319, 39)
        Me.SimpleButton3.Name = "SimpleButton3"
        Me.SimpleButton3.Size = New System.Drawing.Size(125, 25)
        Me.SimpleButton3.TabIndex = 20
        Me.SimpleButton3.Text = "Actualizar"
        '
        'LabelControl2
        '
        Me.LabelControl2.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.LabelControl2.Appearance.Font = New System.Drawing.Font("Tahoma", 20.0!)
        Me.LabelControl2.Appearance.Options.UseFont = True
        Me.LabelControl2.Location = New System.Drawing.Point(67, 18)
        Me.LabelControl2.Name = "LabelControl2"
        Me.LabelControl2.Size = New System.Drawing.Size(126, 33)
        Me.LabelControl2.TabIndex = 17
        Me.LabelControl2.Text = "Asistencia:"
        '
        'lbl_Porcentaje
        '
        Me.lbl_Porcentaje.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.lbl_Porcentaje.Appearance.Font = New System.Drawing.Font("Tahoma", 42.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbl_Porcentaje.Appearance.ForeColor = System.Drawing.Color.DarkGreen
        Me.lbl_Porcentaje.Appearance.Options.UseFont = True
        Me.lbl_Porcentaje.Appearance.Options.UseForeColor = True
        Me.lbl_Porcentaje.Location = New System.Drawing.Point(383, -11)
        Me.lbl_Porcentaje.Name = "lbl_Porcentaje"
        Me.lbl_Porcentaje.Size = New System.Drawing.Size(103, 68)
        Me.lbl_Porcentaje.TabIndex = 18
        Me.lbl_Porcentaje.Text = "0%"
        '
        'XtraTabPage2
        '
        Me.XtraTabPage2.Controls.Add(Me.gc_iReporte)
        Me.XtraTabPage2.Controls.Add(Me.GroupControl2)
        Me.XtraTabPage2.Name = "XtraTabPage2"
        Me.XtraTabPage2.Size = New System.Drawing.Size(606, 646)
        Me.XtraTabPage2.Text = "Consultas"
        '
        'gc_iReporte
        '
        Me.gc_iReporte.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
                    Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.gc_iReporte.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.gc_iReporte.Location = New System.Drawing.Point(1, 93)
        Me.gc_iReporte.MainView = Me.gv_iReporte
        Me.gc_iReporte.Name = "gc_iReporte"
        Me.gc_iReporte.Size = New System.Drawing.Size(601, 552)
        Me.gc_iReporte.TabIndex = 12
        Me.gc_iReporte.ViewCollection.AddRange(New DevExpress.XtraGrid.Views.Base.BaseView() {Me.gv_iReporte, Me.GridView4})
        '
        'gv_iReporte
        '
        Me.gv_iReporte.Appearance.Row.Font = New System.Drawing.Font("Tahoma", 10.0!)
        Me.gv_iReporte.Appearance.Row.Options.UseFont = True
        Me.gv_iReporte.GridControl = Me.gc_iReporte
        Me.gv_iReporte.Name = "gv_iReporte"
        Me.gv_iReporte.OptionsBehavior.Editable = False
        Me.gv_iReporte.OptionsSelection.MultiSelect = True
        Me.gv_iReporte.OptionsSelection.MultiSelectMode = DevExpress.XtraGrid.Views.Grid.GridMultiSelectMode.CellSelect
        Me.gv_iReporte.OptionsView.EnableAppearanceEvenRow = True
        Me.gv_iReporte.OptionsView.ShowGroupPanel = False
        '
        'GridView4
        '
        Me.GridView4.GridControl = Me.gc_iReporte
        Me.GridView4.Name = "GridView4"
        '
        'GroupControl2
        '
        Me.GroupControl2.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.GroupControl2.AppearanceCaption.Font = New System.Drawing.Font("Tahoma", 10.0!)
        Me.GroupControl2.AppearanceCaption.Options.UseFont = True
        Me.GroupControl2.Controls.Add(Me.lbl_lider_insercion)
        Me.GroupControl2.Controls.Add(Me.LabelControl32)
        Me.GroupControl2.Controls.Add(Me.rb_CRslt2)
        Me.GroupControl2.Controls.Add(Me.rb_CResult)
        Me.GroupControl2.Controls.Add(Me.CB_turno)
        Me.GroupControl2.Controls.Add(Me.LabelControl3)
        Me.GroupControl2.Controls.Add(Me.LabelControl1)
        Me.GroupControl2.Controls.Add(Me.SimpleButton1)
        Me.GroupControl2.Controls.Add(Me.de_miFecha)
        Me.GroupControl2.Location = New System.Drawing.Point(3, 4)
        Me.GroupControl2.Name = "GroupControl2"
        Me.GroupControl2.Size = New System.Drawing.Size(599, 83)
        Me.GroupControl2.TabIndex = 11
        Me.GroupControl2.Text = "Buscar resultados Inserciones"
        '
        'lbl_lider_insercion
        '
        Me.lbl_lider_insercion.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.lbl_lider_insercion.Appearance.Font = New System.Drawing.Font("Tahoma", 8.5!, System.Drawing.FontStyle.Bold)
        Me.lbl_lider_insercion.Appearance.ForeColor = System.Drawing.Color.Blue
        Me.lbl_lider_insercion.Appearance.Options.UseFont = True
        Me.lbl_lider_insercion.Appearance.Options.UseForeColor = True
        Me.lbl_lider_insercion.Location = New System.Drawing.Point(154, 57)
        Me.lbl_lider_insercion.Name = "lbl_lider_insercion"
        Me.lbl_lider_insercion.Size = New System.Drawing.Size(0, 13)
        Me.lbl_lider_insercion.TabIndex = 42
        '
        'LabelControl32
        '
        Me.LabelControl32.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.LabelControl32.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl32.Appearance.Options.UseFont = True
        Me.LabelControl32.Location = New System.Drawing.Point(105, 57)
        Me.LabelControl32.Name = "LabelControl32"
        Me.LabelControl32.Size = New System.Drawing.Size(31, 13)
        Me.LabelControl32.TabIndex = 41
        Me.LabelControl32.Text = "Lider:"
        '
        'rb_CRslt2
        '
        Me.rb_CRslt2.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.rb_CRslt2.AutoSize = True
        Me.rb_CRslt2.Font = New System.Drawing.Font("Tahoma", 8.0!)
        Me.rb_CRslt2.Location = New System.Drawing.Point(388, 27)
        Me.rb_CRslt2.Name = "rb_CRslt2"
        Me.rb_CRslt2.Size = New System.Drawing.Size(75, 17)
        Me.rb_CRslt2.TabIndex = 38
        Me.rb_CRslt2.Text = "2° Metodo"
        Me.rb_CRslt2.UseVisualStyleBackColor = True
        '
        'rb_CResult
        '
        Me.rb_CResult.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.rb_CResult.AutoSize = True
        Me.rb_CResult.Checked = True
        Me.rb_CResult.Font = New System.Drawing.Font("Tahoma", 8.0!)
        Me.rb_CResult.Location = New System.Drawing.Point(302, 27)
        Me.rb_CResult.Name = "rb_CResult"
        Me.rb_CResult.Size = New System.Drawing.Size(80, 17)
        Me.rb_CResult.TabIndex = 37
        Me.rb_CResult.TabStop = True
        Me.rb_CResult.Text = "1er Metodo"
        Me.rb_CResult.UseVisualStyleBackColor = True
        '
        'CB_turno
        '
        Me.CB_turno.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.CB_turno.EditValue = "1"
        Me.CB_turno.Location = New System.Drawing.Point(256, 25)
        Me.CB_turno.Margin = New System.Windows.Forms.Padding(4)
        Me.CB_turno.Name = "CB_turno"
        Me.CB_turno.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 9.25!)
        Me.CB_turno.Properties.Appearance.Options.UseFont = True
        Me.CB_turno.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.CB_turno.Properties.Items.AddRange(New Object() {"1", "2"})
        Me.CB_turno.Size = New System.Drawing.Size(39, 21)
        Me.CB_turno.TabIndex = 28
        '
        'LabelControl3
        '
        Me.LabelControl3.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.LabelControl3.Location = New System.Drawing.Point(217, 29)
        Me.LabelControl3.Name = "LabelControl3"
        Me.LabelControl3.Size = New System.Drawing.Size(32, 13)
        Me.LabelControl3.TabIndex = 27
        Me.LabelControl3.Text = "Turno:"
        '
        'LabelControl1
        '
        Me.LabelControl1.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.LabelControl1.Location = New System.Drawing.Point(10, 29)
        Me.LabelControl1.Name = "LabelControl1"
        Me.LabelControl1.Size = New System.Drawing.Size(33, 13)
        Me.LabelControl1.TabIndex = 26
        Me.LabelControl1.Text = "Fecha:"
        '
        'SimpleButton1
        '
        Me.SimpleButton1.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.SimpleButton1.Location = New System.Drawing.Point(469, 24)
        Me.SimpleButton1.Name = "SimpleButton1"
        Me.SimpleButton1.Size = New System.Drawing.Size(125, 25)
        Me.SimpleButton1.TabIndex = 10
        Me.SimpleButton1.Text = "Consultar"
        '
        'de_miFecha
        '
        Me.de_miFecha.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.de_miFecha.EditValue = Nothing
        Me.de_miFecha.Location = New System.Drawing.Point(49, 25)
        Me.de_miFecha.Name = "de_miFecha"
        Me.de_miFecha.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 9.25!)
        Me.de_miFecha.Properties.Appearance.Options.UseFont = True
        Me.de_miFecha.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.de_miFecha.Properties.Mask.EditMask = "D"
        Me.de_miFecha.Properties.VistaTimeProperties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton})
        Me.de_miFecha.Size = New System.Drawing.Size(150, 21)
        Me.de_miFecha.TabIndex = 7
        '
        'lbl_IM_Estacion
        '
        Me.lbl_IM_Estacion.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.lbl_IM_Estacion.Appearance.Font = New System.Drawing.Font("Tahoma", 16.75!)
        Me.lbl_IM_Estacion.Appearance.Options.UseFont = True
        Me.lbl_IM_Estacion.Location = New System.Drawing.Point(304, 654)
        Me.lbl_IM_Estacion.Name = "lbl_IM_Estacion"
        Me.lbl_IM_Estacion.Size = New System.Drawing.Size(8, 27)
        Me.lbl_IM_Estacion.TabIndex = 12
        Me.lbl_IM_Estacion.Text = "-"
        '
        'Lbl_IM_Operador
        '
        Me.Lbl_IM_Operador.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.Lbl_IM_Operador.Appearance.Font = New System.Drawing.Font("Tahoma", 16.75!)
        Me.Lbl_IM_Operador.Appearance.Options.UseFont = True
        Me.Lbl_IM_Operador.Location = New System.Drawing.Point(299, 620)
        Me.Lbl_IM_Operador.Name = "Lbl_IM_Operador"
        Me.Lbl_IM_Operador.Size = New System.Drawing.Size(8, 27)
        Me.Lbl_IM_Operador.TabIndex = 11
        Me.Lbl_IM_Operador.Text = "-"
        '
        'Lbl_Mensaje
        '
        Me.Lbl_Mensaje.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.Lbl_Mensaje.AutoSize = True
        Me.Lbl_Mensaje.BackColor = System.Drawing.Color.Transparent
        Me.Lbl_Mensaje.Font = New System.Drawing.Font("Tahoma", 45.0!, System.Drawing.FontStyle.Bold)
        Me.Lbl_Mensaje.ForeColor = System.Drawing.Color.MediumBlue
        Me.Lbl_Mensaje.Location = New System.Drawing.Point(119, 19)
        Me.Lbl_Mensaje.Name = "Lbl_Mensaje"
        Me.Lbl_Mensaje.Size = New System.Drawing.Size(570, 72)
        Me.Lbl_Mensaje.TabIndex = 16
        Me.Lbl_Mensaje.Text = "Realice el metodo"
        '
        'PB_Stat
        '
        Me.PB_Stat.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.PB_Stat.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom
        Me.PB_Stat.Location = New System.Drawing.Point(237, 105)
        Me.PB_Stat.Name = "PB_Stat"
        Me.PB_Stat.Size = New System.Drawing.Size(351, 323)
        Me.PB_Stat.TabIndex = 15
        Me.PB_Stat.TabStop = False
        '
        'TB_Codigo_Empl
        '
        Me.TB_Codigo_Empl.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.TB_Codigo_Empl.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.TB_Codigo_Empl.Cursor = System.Windows.Forms.Cursors.Default
        Me.TB_Codigo_Empl.Font = New System.Drawing.Font("Tahoma", 38.0!)
        Me.TB_Codigo_Empl.Location = New System.Drawing.Point(184, 529)
        Me.TB_Codigo_Empl.MaxLength = 8
        Me.TB_Codigo_Empl.Name = "TB_Codigo_Empl"
        Me.TB_Codigo_Empl.Size = New System.Drawing.Size(456, 69)
        Me.TB_Codigo_Empl.TabIndex = 1
        Me.TB_Codigo_Empl.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'SerialPort1
        '
        Me.SerialPort1.DtrEnable = True
        Me.SerialPort1.Handshake = System.IO.Ports.Handshake.XOnXOff
        Me.SerialPort1.PortName = "COM4"
        Me.SerialPort1.RtsEnable = True
        '
        'Timer_Listener
        '
        Me.Timer_Listener.Interval = 25
        '
        'Bar3
        '
        Me.Bar3.BarName = "Status bar"
        Me.Bar3.CanDockStyle = DevExpress.XtraBars.BarCanDockStyle.Bottom
        Me.Bar3.DockCol = 0
        Me.Bar3.DockRow = 0
        Me.Bar3.DockStyle = DevExpress.XtraBars.BarDockStyle.Bottom
        Me.Bar3.OptionsBar.AllowQuickCustomization = False
        Me.Bar3.OptionsBar.DrawDragBorder = False
        Me.Bar3.OptionsBar.RotateWhenVertical = False
        Me.Bar3.OptionsBar.UseWholeRow = True
        Me.Bar3.Text = "Status bar"
        '
        'Bar1
        '
        Me.Bar1.BarName = "Status bar"
        Me.Bar1.CanDockStyle = DevExpress.XtraBars.BarCanDockStyle.Bottom
        Me.Bar1.DockCol = 0
        Me.Bar1.DockRow = 0
        Me.Bar1.DockStyle = DevExpress.XtraBars.BarDockStyle.Bottom
        Me.Bar1.OptionsBar.AllowQuickCustomization = False
        Me.Bar1.OptionsBar.DrawDragBorder = False
        Me.Bar1.OptionsBar.RotateWhenVertical = False
        Me.Bar1.OptionsBar.UseWholeRow = True
        Me.Bar1.Text = "Status bar"
        '
        'XtraTabPage3
        '
        Me.XtraTabPage3.Controls.Add(Me.SimpleButton2)
        Me.XtraTabPage3.Controls.Add(Me.LabelControl4)
        Me.XtraTabPage3.Controls.Add(Me.LabelControl5)
        Me.XtraTabPage3.Controls.Add(Me.GridControl3)
        Me.XtraTabPage3.Name = "XtraTabPage3"
        Me.XtraTabPage3.Size = New System.Drawing.Size(458, 540)
        Me.XtraTabPage3.Text = "Resultados hoy"
        '
        'SimpleButton2
        '
        Me.SimpleButton2.Anchor = System.Windows.Forms.AnchorStyles.Bottom
        Me.SimpleButton2.Location = New System.Drawing.Point(190, 508)
        Me.SimpleButton2.Name = "SimpleButton2"
        Me.SimpleButton2.Size = New System.Drawing.Size(125, 23)
        Me.SimpleButton2.TabIndex = 20
        Me.SimpleButton2.Text = "Actualizar"
        '
        'LabelControl4
        '
        Me.LabelControl4.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.LabelControl4.Appearance.Font = New System.Drawing.Font("Tahoma", 24.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl4.Appearance.Options.UseFont = True
        Me.LabelControl4.Location = New System.Drawing.Point(32, 35)
        Me.LabelControl4.Name = "LabelControl4"
        Me.LabelControl4.Size = New System.Drawing.Size(150, 39)
        Me.LabelControl4.TabIndex = 17
        Me.LabelControl4.Text = "Asistencia:"
        '
        'LabelControl5
        '
        Me.LabelControl5.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.LabelControl5.Appearance.Font = New System.Drawing.Font("Tahoma", 42.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl5.Appearance.ForeColor = System.Drawing.Color.DarkGreen
        Me.LabelControl5.Appearance.Options.UseFont = True
        Me.LabelControl5.Appearance.Options.UseForeColor = True
        Me.LabelControl5.Location = New System.Drawing.Point(237, 11)
        Me.LabelControl5.Name = "LabelControl5"
        Me.LabelControl5.Size = New System.Drawing.Size(103, 68)
        Me.LabelControl5.TabIndex = 18
        Me.LabelControl5.Text = "0%"
        '
        'GridControl3
        '
        Me.GridControl3.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
                    Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.GridControl3.Location = New System.Drawing.Point(-3, 101)
        Me.GridControl3.MainView = Me.GridView2
        Me.GridControl3.Name = "GridControl3"
        Me.GridControl3.Size = New System.Drawing.Size(467, 396)
        Me.GridControl3.TabIndex = 29
        Me.GridControl3.ViewCollection.AddRange(New DevExpress.XtraGrid.Views.Base.BaseView() {Me.GridView2})
        '
        'GridView2
        '
        Me.GridView2.Appearance.HeaderPanel.Font = New System.Drawing.Font("Tahoma", 10.0!)
        Me.GridView2.Appearance.HeaderPanel.Options.UseFont = True
        Me.GridView2.Appearance.Row.Font = New System.Drawing.Font("Tahoma", 12.0!)
        Me.GridView2.Appearance.Row.Options.UseFont = True
        Me.GridView2.GridControl = Me.GridControl3
        Me.GridView2.Name = "GridView2"
        Me.GridView2.OptionsBehavior.Editable = False
        Me.GridView2.OptionsCustomization.AllowFilter = False
        Me.GridView2.OptionsCustomization.AllowGroup = False
        Me.GridView2.OptionsCustomization.AllowSort = False
        Me.GridView2.OptionsSelection.MultiSelect = True
        Me.GridView2.OptionsSelection.MultiSelectMode = DevExpress.XtraGrid.Views.Grid.GridMultiSelectMode.CellSelect
        Me.GridView2.OptionsView.EnableAppearanceEvenRow = True
        Me.GridView2.OptionsView.ShowGroupPanel = False
        Me.GridView2.RowHeight = 35
        '
        'XtraTabPage4
        '
        Me.XtraTabPage4.Controls.Add(Me.GridControl4)
        Me.XtraTabPage4.Controls.Add(Me.GroupControl3)
        Me.XtraTabPage4.Name = "XtraTabPage4"
        Me.XtraTabPage4.Size = New System.Drawing.Size(458, 540)
        Me.XtraTabPage4.Text = "Consultas"
        '
        'GridControl4
        '
        Me.GridControl4.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom), System.Windows.Forms.AnchorStyles)
        Me.GridControl4.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GridControl4.Location = New System.Drawing.Point(3, 136)
        Me.GridControl4.MainView = Me.GridView5
        Me.GridControl4.Name = "GridControl4"
        Me.GridControl4.Size = New System.Drawing.Size(449, 390)
        Me.GridControl4.TabIndex = 12
        Me.GridControl4.ViewCollection.AddRange(New DevExpress.XtraGrid.Views.Base.BaseView() {Me.GridView5, Me.GridView6})
        '
        'GridView5
        '
        Me.GridView5.Appearance.Row.Font = New System.Drawing.Font("Tahoma", 10.0!)
        Me.GridView5.Appearance.Row.Options.UseFont = True
        Me.GridView5.GridControl = Me.GridControl4
        Me.GridView5.Name = "GridView5"
        Me.GridView5.OptionsBehavior.Editable = False
        Me.GridView5.OptionsSelection.MultiSelect = True
        Me.GridView5.OptionsSelection.MultiSelectMode = DevExpress.XtraGrid.Views.Grid.GridMultiSelectMode.CellSelect
        Me.GridView5.OptionsView.EnableAppearanceEvenRow = True
        Me.GridView5.OptionsView.ShowGroupPanel = False
        '
        'GridView6
        '
        Me.GridView6.GridControl = Me.GridControl4
        Me.GridView6.Name = "GridView6"
        '
        'GroupControl3
        '
        Me.GroupControl3.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.GroupControl3.AppearanceCaption.Font = New System.Drawing.Font("Tahoma", 10.0!)
        Me.GroupControl3.AppearanceCaption.Options.UseFont = True
        Me.GroupControl3.Controls.Add(Me.ComboBoxEdit1)
        Me.GroupControl3.Controls.Add(Me.LabelControl8)
        Me.GroupControl3.Controls.Add(Me.LabelControl9)
        Me.GroupControl3.Controls.Add(Me.SimpleButton4)
        Me.GroupControl3.Controls.Add(Me.DateEdit1)
        Me.GroupControl3.Location = New System.Drawing.Point(3, 13)
        Me.GroupControl3.Name = "GroupControl3"
        Me.GroupControl3.Size = New System.Drawing.Size(449, 109)
        Me.GroupControl3.TabIndex = 11
        Me.GroupControl3.Text = "Consultar Resultados"
        '
        'ComboBoxEdit1
        '
        Me.ComboBoxEdit1.EditValue = "1"
        Me.ComboBoxEdit1.Location = New System.Drawing.Point(339, 37)
        Me.ComboBoxEdit1.Margin = New System.Windows.Forms.Padding(4)
        Me.ComboBoxEdit1.Name = "ComboBoxEdit1"
        Me.ComboBoxEdit1.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 9.25!)
        Me.ComboBoxEdit1.Properties.Appearance.Options.UseFont = True
        Me.ComboBoxEdit1.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.ComboBoxEdit1.Properties.Items.AddRange(New Object() {"1", "2"})
        Me.ComboBoxEdit1.Size = New System.Drawing.Size(73, 21)
        Me.ComboBoxEdit1.TabIndex = 28
        '
        'LabelControl8
        '
        Me.LabelControl8.Anchor = System.Windows.Forms.AnchorStyles.Right
        Me.LabelControl8.Location = New System.Drawing.Point(300, 41)
        Me.LabelControl8.Name = "LabelControl8"
        Me.LabelControl8.Size = New System.Drawing.Size(32, 13)
        Me.LabelControl8.TabIndex = 27
        Me.LabelControl8.Text = "Turno:"
        '
        'LabelControl9
        '
        Me.LabelControl9.Anchor = System.Windows.Forms.AnchorStyles.Right
        Me.LabelControl9.Location = New System.Drawing.Point(10, 40)
        Me.LabelControl9.Name = "LabelControl9"
        Me.LabelControl9.Size = New System.Drawing.Size(33, 13)
        Me.LabelControl9.TabIndex = 26
        Me.LabelControl9.Text = "Fecha:"
        '
        'SimpleButton4
        '
        Me.SimpleButton4.Location = New System.Drawing.Point(164, 75)
        Me.SimpleButton4.Name = "SimpleButton4"
        Me.SimpleButton4.Size = New System.Drawing.Size(125, 29)
        Me.SimpleButton4.TabIndex = 10
        Me.SimpleButton4.Text = "Consultar"
        '
        'DateEdit1
        '
        Me.DateEdit1.EditValue = Nothing
        Me.DateEdit1.Location = New System.Drawing.Point(49, 36)
        Me.DateEdit1.Name = "DateEdit1"
        Me.DateEdit1.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 9.25!)
        Me.DateEdit1.Properties.Appearance.Options.UseFont = True
        Me.DateEdit1.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.DateEdit1.Properties.Mask.EditMask = "D"
        Me.DateEdit1.Properties.VistaTimeProperties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton})
        Me.DateEdit1.Size = New System.Drawing.Size(200, 21)
        Me.DateEdit1.TabIndex = 7
        '
        'XtraTabControl2
        '
        Me.XtraTabControl2.Appearance.Font = New System.Drawing.Font("Tahoma", 12.25!)
        Me.XtraTabControl2.Appearance.Options.UseFont = True
        Me.XtraTabControl2.Dock = System.Windows.Forms.DockStyle.Fill
        Me.XtraTabControl2.Location = New System.Drawing.Point(0, 0)
        Me.XtraTabControl2.Name = "XtraTabControl2"
        Me.XtraTabControl2.SelectedTabPage = Me.XtraTabPage5
        Me.XtraTabControl2.Size = New System.Drawing.Size(1350, 752)
        Me.XtraTabControl2.TabIndex = 0
        Me.XtraTabControl2.TabPages.AddRange(New DevExpress.XtraTab.XtraTabPage() {Me.XtraTabPage5, Me.XtraTabPage6, Me.XtraTabPage8, Me.XtraTabPage7, Me.XtraTabPage11})
        '
        'XtraTabPage5
        '
        Me.XtraTabPage5.Controls.Add(Me.btn_faltas)
        Me.XtraTabPage5.Controls.Add(Me.pan_Listado)
        Me.XtraTabPage5.Controls.Add(Me.btn_Contraer)
        Me.XtraTabPage5.Controls.Add(Me.GC_Attend)
        Me.XtraTabPage5.Controls.Add(Me.pan_Formacion)
        Me.XtraTabPage5.Controls.Add(Me.TB_reloj)
        Me.XtraTabPage5.Controls.Add(Me.btn_Expandir)
        Me.XtraTabPage5.Controls.Add(Me.RB_2M)
        Me.XtraTabPage5.Controls.Add(Me.RB_1M)
        Me.XtraTabPage5.Controls.Add(Me.LabelControl13)
        Me.XtraTabPage5.Controls.Add(Me.lbl_PorcentajeA)
        Me.XtraTabPage5.Controls.Add(Me.lbl_total_pts_cambio)
        Me.XtraTabPage5.Name = "XtraTabPage5"
        Me.XtraTabPage5.Size = New System.Drawing.Size(1341, 721)
        Me.XtraTabPage5.Text = "Asistencia"
        '
        'btn_faltas
        '
        Me.btn_faltas.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btn_faltas.Image = CType(resources.GetObject("btn_faltas.Image"), System.Drawing.Image)
        Me.btn_faltas.Location = New System.Drawing.Point(1303, 684)
        Me.btn_faltas.Name = "btn_faltas"
        Me.btn_faltas.Size = New System.Drawing.Size(38, 38)
        Me.btn_faltas.TabIndex = 41
        '
        'pan_Listado
        '
        Me.pan_Listado.Anchor = CType(((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.pan_Listado.AutoScroll = True
        Me.pan_Listado.BackColor = System.Drawing.Color.WhiteSmoke
        Me.pan_Listado.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.pan_Listado.Location = New System.Drawing.Point(0, 601)
        Me.pan_Listado.Name = "pan_Listado"
        Me.pan_Listado.Size = New System.Drawing.Size(1346, 121)
        Me.pan_Listado.TabIndex = 14
        Me.pan_Listado.Visible = False
        '
        'btn_Contraer
        '
        Me.btn_Contraer.Image = CType(resources.GetObject("btn_Contraer.Image"), System.Drawing.Image)
        Me.btn_Contraer.Location = New System.Drawing.Point(87, 91)
        Me.btn_Contraer.Name = "btn_Contraer"
        Me.btn_Contraer.Size = New System.Drawing.Size(38, 38)
        Me.btn_Contraer.TabIndex = 38
        Me.btn_Contraer.Visible = False
        '
        'GC_Attend
        '
        Me.GC_Attend.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
                    Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.GC_Attend.ContextMenuStrip = Me.ContextMenuStrip1
        Me.GC_Attend.Location = New System.Drawing.Point(0, 151)
        Me.GC_Attend.MainView = Me.GV_Attend
        Me.GC_Attend.Name = "GC_Attend"
        Me.GC_Attend.Size = New System.Drawing.Size(370, 570)
        Me.GC_Attend.TabIndex = 29
        Me.GC_Attend.ViewCollection.AddRange(New DevExpress.XtraGrid.Views.Base.BaseView() {Me.GV_Attend})
        Me.GC_Attend.Visible = False
        '
        'ContextMenuStrip1
        '
        Me.ContextMenuStrip1.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.AgregarAsistenciaToolStripMenuItem, Me.AgregarPuntoDeCambioToolStripMenuItem, Me.TrabajarSinEstaEstacionToolStripMenuItem, Me.RegistrarPuntoDeCambioTemporalToolStripMenuItem, Me.ConfirmarPuntoDeCambioToolStripMenuItem, Me.RemoverPuntoDeCambioToolStripMenuItem, Me.MatrizDeFelxibilidadToolStripMenuItem})
        Me.ContextMenuStrip1.Name = "ContextMenuStrip1"
        Me.ContextMenuStrip1.Size = New System.Drawing.Size(268, 158)
        '
        'AgregarAsistenciaToolStripMenuItem
        '
        Me.AgregarAsistenciaToolStripMenuItem.Name = "AgregarAsistenciaToolStripMenuItem"
        Me.AgregarAsistenciaToolStripMenuItem.Size = New System.Drawing.Size(267, 22)
        Me.AgregarAsistenciaToolStripMenuItem.Text = "Agregar asistencia"
        '
        'AgregarPuntoDeCambioToolStripMenuItem
        '
        Me.AgregarPuntoDeCambioToolStripMenuItem.Name = "AgregarPuntoDeCambioToolStripMenuItem"
        Me.AgregarPuntoDeCambioToolStripMenuItem.Size = New System.Drawing.Size(267, 22)
        Me.AgregarPuntoDeCambioToolStripMenuItem.Text = "Agregar punto de cambio"
        '
        'TrabajarSinEstaEstacionToolStripMenuItem
        '
        Me.TrabajarSinEstaEstacionToolStripMenuItem.Name = "TrabajarSinEstaEstacionToolStripMenuItem"
        Me.TrabajarSinEstaEstacionToolStripMenuItem.Size = New System.Drawing.Size(267, 22)
        Me.TrabajarSinEstaEstacionToolStripMenuItem.Text = "Trabajar sin esta estacion"
        '
        'RegistrarPuntoDeCambioTemporalToolStripMenuItem
        '
        Me.RegistrarPuntoDeCambioTemporalToolStripMenuItem.Name = "RegistrarPuntoDeCambioTemporalToolStripMenuItem"
        Me.RegistrarPuntoDeCambioTemporalToolStripMenuItem.Size = New System.Drawing.Size(267, 22)
        Me.RegistrarPuntoDeCambioTemporalToolStripMenuItem.Text = "Registrar punto de cambio Temporal"
        '
        'ConfirmarPuntoDeCambioToolStripMenuItem
        '
        Me.ConfirmarPuntoDeCambioToolStripMenuItem.Name = "ConfirmarPuntoDeCambioToolStripMenuItem"
        Me.ConfirmarPuntoDeCambioToolStripMenuItem.Size = New System.Drawing.Size(267, 22)
        Me.ConfirmarPuntoDeCambioToolStripMenuItem.Text = "Confirmar punto de cambio"
        '
        'RemoverPuntoDeCambioToolStripMenuItem
        '
        Me.RemoverPuntoDeCambioToolStripMenuItem.Name = "RemoverPuntoDeCambioToolStripMenuItem"
        Me.RemoverPuntoDeCambioToolStripMenuItem.Size = New System.Drawing.Size(267, 22)
        Me.RemoverPuntoDeCambioToolStripMenuItem.Text = "Remover punto de cambio"
        '
        'MatrizDeFelxibilidadToolStripMenuItem
        '
        Me.MatrizDeFelxibilidadToolStripMenuItem.Name = "MatrizDeFelxibilidadToolStripMenuItem"
        Me.MatrizDeFelxibilidadToolStripMenuItem.Size = New System.Drawing.Size(267, 22)
        Me.MatrizDeFelxibilidadToolStripMenuItem.Text = "Matriz de flexibilidad de estación"
        Me.MatrizDeFelxibilidadToolStripMenuItem.Visible = False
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
        'pan_Formacion
        '
        Me.pan_Formacion.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.pan_Formacion.BackgroundImage = CType(resources.GetObject("pan_Formacion.BackgroundImage"), System.Drawing.Image)
        Me.pan_Formacion.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.pan_Formacion.Location = New System.Drawing.Point(126, 5)
        Me.pan_Formacion.Name = "pan_Formacion"
        Me.pan_Formacion.Size = New System.Drawing.Size(1261, 698)
        Me.pan_Formacion.TabIndex = 7
        '
        'TB_reloj
        '
        Me.TB_reloj.BackColor = System.Drawing.Color.White
        Me.TB_reloj.Font = New System.Drawing.Font("Tahoma", 11.0!)
        Me.TB_reloj.Location = New System.Drawing.Point(1, 63)
        Me.TB_reloj.Name = "TB_reloj"
        Me.TB_reloj.Size = New System.Drawing.Size(124, 25)
        Me.TB_reloj.TabIndex = 0
        '
        'btn_Expandir
        '
        Me.btn_Expandir.Image = CType(resources.GetObject("btn_Expandir.Image"), System.Drawing.Image)
        Me.btn_Expandir.Location = New System.Drawing.Point(87, 91)
        Me.btn_Expandir.Name = "btn_Expandir"
        Me.btn_Expandir.Size = New System.Drawing.Size(38, 38)
        Me.btn_Expandir.TabIndex = 39
        '
        'RB_2M
        '
        Me.RB_2M.AutoSize = True
        Me.RB_2M.Checked = True
        Me.RB_2M.Font = New System.Drawing.Font("Tahoma", 12.0!)
        Me.RB_2M.Location = New System.Drawing.Point(4, 20)
        Me.RB_2M.Name = "RB_2M"
        Me.RB_2M.Size = New System.Drawing.Size(101, 23)
        Me.RB_2M.TabIndex = 36
        Me.RB_2M.TabStop = True
        Me.RB_2M.Text = "2° Metodo"
        Me.RB_2M.UseVisualStyleBackColor = True
        '
        'RB_1M
        '
        Me.RB_1M.AutoSize = True
        Me.RB_1M.Font = New System.Drawing.Font("Tahoma", 12.0!)
        Me.RB_1M.Location = New System.Drawing.Point(4, -3)
        Me.RB_1M.Name = "RB_1M"
        Me.RB_1M.Size = New System.Drawing.Size(101, 23)
        Me.RB_1M.TabIndex = 35
        Me.RB_1M.Text = "1° Metodo"
        Me.RB_1M.UseVisualStyleBackColor = True
        '
        'LabelControl13
        '
        Me.LabelControl13.Appearance.Font = New System.Drawing.Font("Tahoma", 11.0!)
        Me.LabelControl13.Appearance.Options.UseFont = True
        Me.LabelControl13.Location = New System.Drawing.Point(7, 45)
        Me.LabelControl13.Name = "LabelControl13"
        Me.LabelControl13.Size = New System.Drawing.Size(81, 18)
        Me.LabelControl13.TabIndex = 30
        Me.LabelControl13.Text = "No. de reloj:"
        '
        'lbl_PorcentajeA
        '
        Me.lbl_PorcentajeA.Appearance.Font = New System.Drawing.Font("Tahoma", 20.0!, System.Drawing.FontStyle.Bold)
        Me.lbl_PorcentajeA.Appearance.ForeColor = System.Drawing.Color.DarkSlateGray
        Me.lbl_PorcentajeA.Appearance.Options.UseFont = True
        Me.lbl_PorcentajeA.Appearance.Options.UseForeColor = True
        Me.lbl_PorcentajeA.Location = New System.Drawing.Point(0, 97)
        Me.lbl_PorcentajeA.Name = "lbl_PorcentajeA"
        Me.lbl_PorcentajeA.Size = New System.Drawing.Size(49, 33)
        Me.lbl_PorcentajeA.TabIndex = 18
        Me.lbl_PorcentajeA.Text = "0%"
        '
        'lbl_total_pts_cambio
        '
        Me.lbl_total_pts_cambio.Appearance.Font = New System.Drawing.Font("Tahoma", 15.0!, System.Drawing.FontStyle.Bold)
        Me.lbl_total_pts_cambio.Appearance.ForeColor = System.Drawing.Color.DarkSlateGray
        Me.lbl_total_pts_cambio.Appearance.Options.UseFont = True
        Me.lbl_total_pts_cambio.Appearance.Options.UseForeColor = True
        Me.lbl_total_pts_cambio.Location = New System.Drawing.Point(-1, 126)
        Me.lbl_total_pts_cambio.Name = "lbl_total_pts_cambio"
        Me.lbl_total_pts_cambio.Size = New System.Drawing.Size(131, 24)
        Me.lbl_total_pts_cambio.TabIndex = 40
        Me.lbl_total_pts_cambio.Text = "0 Pts Cambio"
        '
        'XtraTabPage6
        '
        Me.XtraTabPage6.Appearance.PageClient.BackColor = System.Drawing.Color.WhiteSmoke
        Me.XtraTabPage6.Appearance.PageClient.Options.UseBackColor = True
        Me.XtraTabPage6.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.XtraTabPage6.Controls.Add(Me.Panel1)
        Me.XtraTabPage6.Name = "XtraTabPage6"
        Me.XtraTabPage6.Size = New System.Drawing.Size(1341, 721)
        Me.XtraTabPage6.Text = "Metodo de Insercion"
        '
        'Panel1
        '
        Me.Panel1.BackColor = System.Drawing.Color.White
        Me.Panel1.Controls.Add(Me.gct_LiderInsercion)
        Me.Panel1.Controls.Add(Me.TB_Codigo_Empl)
        Me.Panel1.Controls.Add(Me.PB1)
        Me.Panel1.Controls.Add(Me.Lbl_Mensaje)
        Me.Panel1.Controls.Add(Me.XtraTabControl1)
        Me.Panel1.Controls.Add(Me.PB_Stat)
        Me.Panel1.Controls.Add(Me.lbl_IM_Estacion)
        Me.Panel1.Controls.Add(Me.LabelControl7)
        Me.Panel1.Controls.Add(Me.Lbl_IM_Operador)
        Me.Panel1.Controls.Add(Me.LabelControl6)
        Me.Panel1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Panel1.Location = New System.Drawing.Point(0, 0)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(1341, 721)
        Me.Panel1.TabIndex = 29
        '
        'gct_LiderInsercion
        '
        Me.gct_LiderInsercion.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.gct_LiderInsercion.AppearanceCaption.Font = New System.Drawing.Font("Tahoma", 18.25!)
        Me.gct_LiderInsercion.AppearanceCaption.Options.UseFont = True
        Me.gct_LiderInsercion.Controls.Add(Me.LabelControl30)
        Me.gct_LiderInsercion.Controls.Add(Me.te_iLider)
        Me.gct_LiderInsercion.Controls.Add(Me.LabelControl29)
        Me.gct_LiderInsercion.Location = New System.Drawing.Point(9, 8)
        Me.gct_LiderInsercion.Name = "gct_LiderInsercion"
        Me.gct_LiderInsercion.Size = New System.Drawing.Size(205, 692)
        Me.gct_LiderInsercion.TabIndex = 31
        Me.gct_LiderInsercion.Text = "Iniciar metodo de insercion"
        '
        'LabelControl30
        '
        Me.LabelControl30.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.LabelControl30.Appearance.Font = New System.Drawing.Font("Tahoma", 24.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl30.Appearance.Options.UseFont = True
        Me.LabelControl30.Location = New System.Drawing.Point(-92, 328)
        Me.LabelControl30.Name = "LabelControl30"
        Me.LabelControl30.Size = New System.Drawing.Size(381, 39)
        Me.LabelControl30.TabIndex = 20
        Me.LabelControl30.Text = "con el metodo de insercion"
        '
        'te_iLider
        '
        Me.te_iLider.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.te_iLider.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.te_iLider.Cursor = System.Windows.Forms.Cursors.Default
        Me.te_iLider.Font = New System.Drawing.Font("Tahoma", 18.0!)
        Me.te_iLider.Location = New System.Drawing.Point(-83, 403)
        Me.te_iLider.MaxLength = 8
        Me.te_iLider.Name = "te_iLider"
        Me.te_iLider.PasswordChar = Global.Microsoft.VisualBasic.ChrW(42)
        Me.te_iLider.Size = New System.Drawing.Size(352, 36)
        Me.te_iLider.TabIndex = 19
        Me.te_iLider.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'LabelControl29
        '
        Me.LabelControl29.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.LabelControl29.Appearance.Font = New System.Drawing.Font("Tahoma", 24.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl29.Appearance.Options.UseFont = True
        Me.LabelControl29.Location = New System.Drawing.Point(-167, 273)
        Me.LabelControl29.Name = "LabelControl29"
        Me.LabelControl29.Size = New System.Drawing.Size(533, 39)
        Me.LabelControl29.TabIndex = 18
        Me.LabelControl29.Text = "Favor de escanear al lider para iniciar"
        '
        'XtraTabPage8
        '
        Me.XtraTabPage8.Controls.Add(Me.Panel2)
        Me.XtraTabPage8.Name = "XtraTabPage8"
        Me.XtraTabPage8.Size = New System.Drawing.Size(1341, 721)
        Me.XtraTabPage8.Text = "Metodo de Encinte"
        '
        'Panel2
        '
        Me.Panel2.BackColor = System.Drawing.Color.White
        Me.Panel2.Controls.Add(Me.gct_Encinte)
        Me.Panel2.Controls.Add(Me.prog_Encinte)
        Me.Panel2.Controls.Add(Me.pb_eImg)
        Me.Panel2.Controls.Add(Me.te_eNoReloj)
        Me.Panel2.Controls.Add(Me.Label1)
        Me.Panel2.Controls.Add(Me.GaugeControl1)
        Me.Panel2.Controls.Add(Me.lbl_eEstacion)
        Me.Panel2.Controls.Add(Me.LabelControl23)
        Me.Panel2.Controls.Add(Me.lbl_eNOmbre)
        Me.Panel2.Controls.Add(Me.LabelControl25)
        Me.Panel2.Controls.Add(Me.XtraTabControl3)
        Me.Panel2.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Panel2.Location = New System.Drawing.Point(0, 0)
        Me.Panel2.Name = "Panel2"
        Me.Panel2.Size = New System.Drawing.Size(1341, 721)
        Me.Panel2.TabIndex = 30
        '
        'gct_Encinte
        '
        Me.gct_Encinte.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.gct_Encinte.AppearanceCaption.Font = New System.Drawing.Font("Tahoma", 18.25!)
        Me.gct_Encinte.AppearanceCaption.Options.UseFont = True
        Me.gct_Encinte.Controls.Add(Me.te_meLider)
        Me.gct_Encinte.Controls.Add(Me.LabelControl24)
        Me.gct_Encinte.Location = New System.Drawing.Point(633, 24)
        Me.gct_Encinte.Name = "gct_Encinte"
        Me.gct_Encinte.Size = New System.Drawing.Size(676, 673)
        Me.gct_Encinte.TabIndex = 30
        Me.gct_Encinte.Text = "Iniciar metodo encinte"
        '
        'te_meLider
        '
        Me.te_meLider.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.te_meLider.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.te_meLider.Cursor = System.Windows.Forms.Cursors.Default
        Me.te_meLider.Font = New System.Drawing.Font("Tahoma", 18.0!)
        Me.te_meLider.Location = New System.Drawing.Point(176, 404)
        Me.te_meLider.MaxLength = 8
        Me.te_meLider.Name = "te_meLider"
        Me.te_meLider.PasswordChar = Global.Microsoft.VisualBasic.ChrW(42)
        Me.te_meLider.Size = New System.Drawing.Size(352, 36)
        Me.te_meLider.TabIndex = 19
        Me.te_meLider.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'LabelControl24
        '
        Me.LabelControl24.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.LabelControl24.Appearance.Font = New System.Drawing.Font("Tahoma", 24.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl24.Appearance.Options.UseFont = True
        Me.LabelControl24.Location = New System.Drawing.Point(69, 273)
        Me.LabelControl24.Name = "LabelControl24"
        Me.LabelControl24.Size = New System.Drawing.Size(533, 39)
        Me.LabelControl24.TabIndex = 18
        Me.LabelControl24.Text = "Favor de escanear al lider para iniciar"
        '
        'prog_Encinte
        '
        Me.prog_Encinte.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.prog_Encinte.Location = New System.Drawing.Point(716, 521)
        Me.prog_Encinte.Name = "prog_Encinte"
        Me.prog_Encinte.Size = New System.Drawing.Size(456, 43)
        Me.prog_Encinte.TabIndex = 29
        Me.prog_Encinte.Visible = False
        '
        'pb_eImg
        '
        Me.pb_eImg.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.pb_eImg.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom
        Me.pb_eImg.Location = New System.Drawing.Point(751, 86)
        Me.pb_eImg.Name = "pb_eImg"
        Me.pb_eImg.Size = New System.Drawing.Size(375, 301)
        Me.pb_eImg.TabIndex = 15
        Me.pb_eImg.TabStop = False
        '
        'te_eNoReloj
        '
        Me.te_eNoReloj.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.te_eNoReloj.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.te_eNoReloj.Cursor = System.Windows.Forms.Cursors.Default
        Me.te_eNoReloj.Enabled = False
        Me.te_eNoReloj.Font = New System.Drawing.Font("Tahoma", 38.0!)
        Me.te_eNoReloj.Location = New System.Drawing.Point(751, 570)
        Me.te_eNoReloj.MaxLength = 8
        Me.te_eNoReloj.Name = "te_eNoReloj"
        Me.te_eNoReloj.Size = New System.Drawing.Size(375, 69)
        Me.te_eNoReloj.TabIndex = 1
        Me.te_eNoReloj.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'Label1
        '
        Me.Label1.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.Label1.AutoSize = True
        Me.Label1.BackColor = System.Drawing.Color.Transparent
        Me.Label1.Font = New System.Drawing.Font("Tahoma", 43.0!, System.Drawing.FontStyle.Bold)
        Me.Label1.ForeColor = System.Drawing.Color.MediumBlue
        Me.Label1.Location = New System.Drawing.Point(621, 20)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(569, 70)
        Me.Label1.TabIndex = 16
        Me.Label1.Text = "Metodo de encinte"
        '
        'GaugeControl1
        '
        Me.GaugeControl1.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.GaugeControl1.AutoLayout = False
        Me.GaugeControl1.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder
        Me.GaugeControl1.Gauges.AddRange(New DevExpress.XtraGauges.Base.IGauge() {Me.DigitalGauge1})
        Me.GaugeControl1.Location = New System.Drawing.Point(751, 385)
        Me.GaugeControl1.Name = "GaugeControl1"
        Me.GaugeControl1.Size = New System.Drawing.Size(375, 133)
        Me.GaugeControl1.TabIndex = 28
        '
        'DigitalGauge1
        '
        Me.DigitalGauge1.AppearanceOff.ContentBrush = New DevExpress.XtraGauges.Core.Drawing.SolidBrushObject("Color:#00FFFFFF")
        Me.DigitalGauge1.AppearanceOn.ContentBrush = New DevExpress.XtraGauges.Core.Drawing.SolidBrushObject("Color:WhiteSmoke")
        Me.DigitalGauge1.BackgroundLayers.AddRange(New DevExpress.XtraGauges.Win.Gauges.Digital.DigitalBackgroundLayerComponent() {Me.DigitalBackgroundLayerComponent1})
        Me.DigitalGauge1.Bounds = New System.Drawing.Rectangle(8, 9, 363, 121)
        Me.DigitalGauge1.DigitCount = 5
        Me.DigitalGauge1.Name = ""
        Me.DigitalGauge1.Text = "00,000"
        '
        'DigitalBackgroundLayerComponent1
        '
        Me.DigitalBackgroundLayerComponent1.BottomRight = New DevExpress.XtraGauges.Core.Base.PointF2D(259.8125!, 99.9625!)
        Me.DigitalBackgroundLayerComponent1.Name = "digitalBackgroundLayerComponent6"
        Me.DigitalBackgroundLayerComponent1.ShapeType = DevExpress.XtraGauges.Core.Model.DigitalBackgroundShapeSetType.Style6
        Me.DigitalBackgroundLayerComponent1.TopLeft = New DevExpress.XtraGauges.Core.Base.PointF2D(20.0!, 0.0!)
        Me.DigitalBackgroundLayerComponent1.ZOrder = 1000
        '
        'lbl_eEstacion
        '
        Me.lbl_eEstacion.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.lbl_eEstacion.Appearance.Font = New System.Drawing.Font("Tahoma", 16.75!)
        Me.lbl_eEstacion.Appearance.Options.UseFont = True
        Me.lbl_eEstacion.Location = New System.Drawing.Point(868, 669)
        Me.lbl_eEstacion.Name = "lbl_eEstacion"
        Me.lbl_eEstacion.Size = New System.Drawing.Size(8, 27)
        Me.lbl_eEstacion.TabIndex = 12
        Me.lbl_eEstacion.Text = "-"
        '
        'LabelControl23
        '
        Me.LabelControl23.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.LabelControl23.Appearance.Font = New System.Drawing.Font("Tahoma", 16.75!, System.Drawing.FontStyle.Bold)
        Me.LabelControl23.Appearance.Options.UseFont = True
        Me.LabelControl23.Location = New System.Drawing.Point(763, 637)
        Me.LabelControl23.Name = "LabelControl23"
        Me.LabelControl23.Size = New System.Drawing.Size(97, 27)
        Me.LabelControl23.TabIndex = 25
        Me.LabelControl23.Text = "Nombre:"
        '
        'lbl_eNOmbre
        '
        Me.lbl_eNOmbre.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.lbl_eNOmbre.Appearance.Font = New System.Drawing.Font("Tahoma", 16.75!)
        Me.lbl_eNOmbre.Appearance.Options.UseFont = True
        Me.lbl_eNOmbre.Location = New System.Drawing.Point(866, 637)
        Me.lbl_eNOmbre.Name = "lbl_eNOmbre"
        Me.lbl_eNOmbre.Size = New System.Drawing.Size(8, 27)
        Me.lbl_eNOmbre.TabIndex = 11
        Me.lbl_eNOmbre.Text = "-"
        '
        'LabelControl25
        '
        Me.LabelControl25.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.LabelControl25.Appearance.Font = New System.Drawing.Font("Tahoma", 16.75!, System.Drawing.FontStyle.Bold)
        Me.LabelControl25.Appearance.Options.UseFont = True
        Me.LabelControl25.Location = New System.Drawing.Point(763, 669)
        Me.LabelControl25.Name = "LabelControl25"
        Me.LabelControl25.Size = New System.Drawing.Size(102, 27)
        Me.LabelControl25.TabIndex = 26
        Me.LabelControl25.Text = "Estacion:"
        '
        'XtraTabControl3
        '
        Me.XtraTabControl3.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.XtraTabControl3.Location = New System.Drawing.Point(13, 3)
        Me.XtraTabControl3.Name = "XtraTabControl3"
        Me.XtraTabControl3.SelectedTabPage = Me.XtraTabPage9
        Me.XtraTabControl3.Size = New System.Drawing.Size(606, 697)
        Me.XtraTabControl3.TabIndex = 24
        Me.XtraTabControl3.TabPages.AddRange(New DevExpress.XtraTab.XtraTabPage() {Me.XtraTabPage9, Me.XtraTabPage10})
        '
        'XtraTabPage9
        '
        Me.XtraTabPage9.Controls.Add(Me.btn_eActualiza)
        Me.XtraTabPage9.Controls.Add(Me.gc_eAsistencia)
        Me.XtraTabPage9.Controls.Add(Me.LabelControl18)
        Me.XtraTabPage9.Controls.Add(Me.lbl_ePorcentaje)
        Me.XtraTabPage9.Name = "XtraTabPage9"
        Me.XtraTabPage9.Size = New System.Drawing.Size(597, 666)
        Me.XtraTabPage9.Text = "Resultados hoy"
        '
        'btn_eActualiza
        '
        Me.btn_eActualiza.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.btn_eActualiza.Image = CType(resources.GetObject("btn_eActualiza.Image"), System.Drawing.Image)
        Me.btn_eActualiza.Location = New System.Drawing.Point(46, 13)
        Me.btn_eActualiza.Name = "btn_eActualiza"
        Me.btn_eActualiza.Size = New System.Drawing.Size(38, 38)
        Me.btn_eActualiza.TabIndex = 40
        '
        'gc_eAsistencia
        '
        Me.gc_eAsistencia.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
                    Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.gc_eAsistencia.Location = New System.Drawing.Point(-1, 57)
        Me.gc_eAsistencia.MainView = Me.gv_eAsistencia
        Me.gc_eAsistencia.Name = "gc_eAsistencia"
        Me.gc_eAsistencia.Size = New System.Drawing.Size(599, 610)
        Me.gc_eAsistencia.TabIndex = 29
        Me.gc_eAsistencia.ViewCollection.AddRange(New DevExpress.XtraGrid.Views.Base.BaseView() {Me.gv_eAsistencia})
        '
        'gv_eAsistencia
        '
        Me.gv_eAsistencia.Appearance.HeaderPanel.Font = New System.Drawing.Font("Tahoma", 10.0!)
        Me.gv_eAsistencia.Appearance.HeaderPanel.Options.UseFont = True
        Me.gv_eAsistencia.Appearance.Row.Font = New System.Drawing.Font("Tahoma", 12.0!)
        Me.gv_eAsistencia.Appearance.Row.Options.UseFont = True
        Me.gv_eAsistencia.GridControl = Me.gc_eAsistencia
        Me.gv_eAsistencia.Name = "gv_eAsistencia"
        Me.gv_eAsistencia.OptionsBehavior.Editable = False
        Me.gv_eAsistencia.OptionsCustomization.AllowFilter = False
        Me.gv_eAsistencia.OptionsCustomization.AllowGroup = False
        Me.gv_eAsistencia.OptionsSelection.MultiSelect = True
        Me.gv_eAsistencia.OptionsSelection.MultiSelectMode = DevExpress.XtraGrid.Views.Grid.GridMultiSelectMode.CellSelect
        Me.gv_eAsistencia.OptionsView.EnableAppearanceEvenRow = True
        Me.gv_eAsistencia.OptionsView.ShowGroupPanel = False
        Me.gv_eAsistencia.RowHeight = 30
        '
        'LabelControl18
        '
        Me.LabelControl18.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.LabelControl18.Appearance.Font = New System.Drawing.Font("Tahoma", 24.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl18.Appearance.Options.UseFont = True
        Me.LabelControl18.Location = New System.Drawing.Point(92, 16)
        Me.LabelControl18.Name = "LabelControl18"
        Me.LabelControl18.Size = New System.Drawing.Size(150, 39)
        Me.LabelControl18.TabIndex = 17
        Me.LabelControl18.Text = "Asistencia:"
        '
        'lbl_ePorcentaje
        '
        Me.lbl_ePorcentaje.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.lbl_ePorcentaje.Appearance.Font = New System.Drawing.Font("Tahoma", 42.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbl_ePorcentaje.Appearance.ForeColor = System.Drawing.Color.DarkGreen
        Me.lbl_ePorcentaje.Appearance.Options.UseFont = True
        Me.lbl_ePorcentaje.Appearance.Options.UseForeColor = True
        Me.lbl_ePorcentaje.Location = New System.Drawing.Point(306, -8)
        Me.lbl_ePorcentaje.Name = "lbl_ePorcentaje"
        Me.lbl_ePorcentaje.Size = New System.Drawing.Size(103, 68)
        Me.lbl_ePorcentaje.TabIndex = 18
        Me.lbl_ePorcentaje.Text = "0%"
        '
        'XtraTabPage10
        '
        Me.XtraTabPage10.Controls.Add(Me.gc_eRpt)
        Me.XtraTabPage10.Controls.Add(Me.GroupControl8)
        Me.XtraTabPage10.Name = "XtraTabPage10"
        Me.XtraTabPage10.Size = New System.Drawing.Size(597, 666)
        Me.XtraTabPage10.Text = "Consultas"
        '
        'gc_eRpt
        '
        Me.gc_eRpt.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
                    Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.gc_eRpt.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.gc_eRpt.Location = New System.Drawing.Point(3, 93)
        Me.gc_eRpt.MainView = Me.gv_eRpt
        Me.gc_eRpt.Name = "gc_eRpt"
        Me.gc_eRpt.Size = New System.Drawing.Size(591, 572)
        Me.gc_eRpt.TabIndex = 12
        Me.gc_eRpt.ViewCollection.AddRange(New DevExpress.XtraGrid.Views.Base.BaseView() {Me.gv_eRpt, Me.GridView9})
        '
        'gv_eRpt
        '
        Me.gv_eRpt.Appearance.Row.Font = New System.Drawing.Font("Tahoma", 10.0!)
        Me.gv_eRpt.Appearance.Row.Options.UseFont = True
        Me.gv_eRpt.GridControl = Me.gc_eRpt
        Me.gv_eRpt.Name = "gv_eRpt"
        Me.gv_eRpt.OptionsBehavior.Editable = False
        Me.gv_eRpt.OptionsSelection.MultiSelect = True
        Me.gv_eRpt.OptionsSelection.MultiSelectMode = DevExpress.XtraGrid.Views.Grid.GridMultiSelectMode.CellSelect
        Me.gv_eRpt.OptionsView.EnableAppearanceEvenRow = True
        Me.gv_eRpt.OptionsView.ShowGroupPanel = False
        '
        'GridView9
        '
        Me.GridView9.GridControl = Me.gc_eRpt
        Me.GridView9.Name = "GridView9"
        '
        'GroupControl8
        '
        Me.GroupControl8.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.GroupControl8.AppearanceCaption.Font = New System.Drawing.Font("Tahoma", 10.0!)
        Me.GroupControl8.AppearanceCaption.Options.UseFont = True
        Me.GroupControl8.Controls.Add(Me.lbl_encinte_lider)
        Me.GroupControl8.Controls.Add(Me.LabelControl28)
        Me.GroupControl8.Controls.Add(Me.rb_e2Metod)
        Me.GroupControl8.Controls.Add(Me.rb_e1Metod)
        Me.GroupControl8.Controls.Add(Me.cb_eTurno)
        Me.GroupControl8.Controls.Add(Me.LabelControl20)
        Me.GroupControl8.Controls.Add(Me.LabelControl21)
        Me.GroupControl8.Controls.Add(Me.btn_eConsultar)
        Me.GroupControl8.Controls.Add(Me.de_eFecha)
        Me.GroupControl8.Location = New System.Drawing.Point(3, 3)
        Me.GroupControl8.Name = "GroupControl8"
        Me.GroupControl8.Size = New System.Drawing.Size(591, 84)
        Me.GroupControl8.TabIndex = 11
        Me.GroupControl8.Text = "Buscar resultados"
        '
        'lbl_encinte_lider
        '
        Me.lbl_encinte_lider.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.lbl_encinte_lider.Appearance.Font = New System.Drawing.Font("Tahoma", 8.5!, System.Drawing.FontStyle.Bold)
        Me.lbl_encinte_lider.Appearance.ForeColor = System.Drawing.Color.Blue
        Me.lbl_encinte_lider.Appearance.Options.UseFont = True
        Me.lbl_encinte_lider.Appearance.Options.UseForeColor = True
        Me.lbl_encinte_lider.Location = New System.Drawing.Point(102, 66)
        Me.lbl_encinte_lider.Name = "lbl_encinte_lider"
        Me.lbl_encinte_lider.Size = New System.Drawing.Size(0, 13)
        Me.lbl_encinte_lider.TabIndex = 40
        '
        'LabelControl28
        '
        Me.LabelControl28.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.LabelControl28.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl28.Appearance.Options.UseFont = True
        Me.LabelControl28.Location = New System.Drawing.Point(53, 66)
        Me.LabelControl28.Name = "LabelControl28"
        Me.LabelControl28.Size = New System.Drawing.Size(31, 13)
        Me.LabelControl28.TabIndex = 39
        Me.LabelControl28.Text = "Lider:"
        '
        'rb_e2Metod
        '
        Me.rb_e2Metod.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.rb_e2Metod.AutoSize = True
        Me.rb_e2Metod.Font = New System.Drawing.Font("Tahoma", 8.0!)
        Me.rb_e2Metod.Location = New System.Drawing.Point(400, 33)
        Me.rb_e2Metod.Name = "rb_e2Metod"
        Me.rb_e2Metod.Size = New System.Drawing.Size(75, 17)
        Me.rb_e2Metod.TabIndex = 38
        Me.rb_e2Metod.Text = "2° Metodo"
        Me.rb_e2Metod.UseVisualStyleBackColor = True
        '
        'rb_e1Metod
        '
        Me.rb_e1Metod.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.rb_e1Metod.AutoSize = True
        Me.rb_e1Metod.Checked = True
        Me.rb_e1Metod.Font = New System.Drawing.Font("Tahoma", 8.0!)
        Me.rb_e1Metod.Location = New System.Drawing.Point(314, 33)
        Me.rb_e1Metod.Name = "rb_e1Metod"
        Me.rb_e1Metod.Size = New System.Drawing.Size(80, 17)
        Me.rb_e1Metod.TabIndex = 37
        Me.rb_e1Metod.TabStop = True
        Me.rb_e1Metod.Text = "1er Metodo"
        Me.rb_e1Metod.UseVisualStyleBackColor = True
        '
        'cb_eTurno
        '
        Me.cb_eTurno.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.cb_eTurno.EditValue = "1"
        Me.cb_eTurno.Location = New System.Drawing.Point(270, 31)
        Me.cb_eTurno.Margin = New System.Windows.Forms.Padding(4)
        Me.cb_eTurno.Name = "cb_eTurno"
        Me.cb_eTurno.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 9.25!)
        Me.cb_eTurno.Properties.Appearance.Options.UseFont = True
        Me.cb_eTurno.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.cb_eTurno.Properties.Items.AddRange(New Object() {"1", "2"})
        Me.cb_eTurno.Size = New System.Drawing.Size(37, 21)
        Me.cb_eTurno.TabIndex = 28
        '
        'LabelControl20
        '
        Me.LabelControl20.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.LabelControl20.Location = New System.Drawing.Point(231, 35)
        Me.LabelControl20.Name = "LabelControl20"
        Me.LabelControl20.Size = New System.Drawing.Size(32, 13)
        Me.LabelControl20.TabIndex = 27
        Me.LabelControl20.Text = "Turno:"
        '
        'LabelControl21
        '
        Me.LabelControl21.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.LabelControl21.Location = New System.Drawing.Point(5, 35)
        Me.LabelControl21.Name = "LabelControl21"
        Me.LabelControl21.Size = New System.Drawing.Size(33, 13)
        Me.LabelControl21.TabIndex = 26
        Me.LabelControl21.Text = "Fecha:"
        '
        'btn_eConsultar
        '
        Me.btn_eConsultar.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.btn_eConsultar.Location = New System.Drawing.Point(481, 27)
        Me.btn_eConsultar.Name = "btn_eConsultar"
        Me.btn_eConsultar.Size = New System.Drawing.Size(105, 25)
        Me.btn_eConsultar.TabIndex = 10
        Me.btn_eConsultar.Text = "Consultar"
        '
        'de_eFecha
        '
        Me.de_eFecha.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.de_eFecha.EditValue = Nothing
        Me.de_eFecha.Location = New System.Drawing.Point(44, 31)
        Me.de_eFecha.Name = "de_eFecha"
        Me.de_eFecha.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 9.25!)
        Me.de_eFecha.Properties.Appearance.Options.UseFont = True
        Me.de_eFecha.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.de_eFecha.Properties.Mask.EditMask = "D"
        Me.de_eFecha.Properties.VistaTimeProperties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton})
        Me.de_eFecha.Size = New System.Drawing.Size(175, 21)
        Me.de_eFecha.TabIndex = 7
        '
        'XtraTabPage7
        '
        Me.XtraTabPage7.Controls.Add(Me.GroupControl12)
        Me.XtraTabPage7.Controls.Add(Me.GroupControl9)
        Me.XtraTabPage7.Controls.Add(Me.GroupControl7)
        Me.XtraTabPage7.Controls.Add(Me.GC_Formacion)
        Me.XtraTabPage7.Controls.Add(Me.GroupControl6)
        Me.XtraTabPage7.Name = "XtraTabPage7"
        Me.XtraTabPage7.Size = New System.Drawing.Size(1341, 721)
        Me.XtraTabPage7.Text = "Administrar Formacion"
        '
        'GroupControl12
        '
        Me.GroupControl12.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.GroupControl12.AppearanceCaption.Font = New System.Drawing.Font("Tahoma", 14.0!)
        Me.GroupControl12.AppearanceCaption.Options.UseFont = True
        Me.GroupControl12.Controls.Add(Me.Panel4)
        Me.GroupControl12.Controls.Add(Me.BTN_QA_ADD)
        Me.GroupControl12.Controls.Add(Me.lu_qa_estacion)
        Me.GroupControl12.Controls.Add(Me.LabelControl26)
        Me.GroupControl12.Controls.Add(Me.chk_pph)
        Me.GroupControl12.Controls.Add(Me.chk_pc)
        Me.GroupControl12.Controls.Add(Me.chk_yo)
        Me.GroupControl12.Controls.Add(Me.chk_cc)
        Me.GroupControl12.Location = New System.Drawing.Point(879, 545)
        Me.GroupControl12.Name = "GroupControl12"
        Me.GroupControl12.Size = New System.Drawing.Size(459, 178)
        Me.GroupControl12.TabIndex = 8
        Me.GroupControl12.Text = "Administrar estaciones Criticas"
        '
        'Panel4
        '
        Me.Panel4.BackColor = System.Drawing.Color.White
        Me.Panel4.Controls.Add(Me.LabelControl27)
        Me.Panel4.Controls.Add(Me.te_qagafetes)
        Me.Panel4.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Panel4.Location = New System.Drawing.Point(2, 29)
        Me.Panel4.Name = "Panel4"
        Me.Panel4.Size = New System.Drawing.Size(455, 147)
        Me.Panel4.TabIndex = 25
        '
        'LabelControl27
        '
        Me.LabelControl27.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.LabelControl27.Appearance.Font = New System.Drawing.Font("Tahoma", 12.0!)
        Me.LabelControl27.Appearance.Options.UseFont = True
        Me.LabelControl27.Location = New System.Drawing.Point(146, 47)
        Me.LabelControl27.Name = "LabelControl27"
        Me.LabelControl27.Size = New System.Drawing.Size(164, 19)
        Me.LabelControl27.TabIndex = 19
        Me.LabelControl27.Text = "QA - Escanee su gafete"
        '
        'te_qagafetes
        '
        Me.te_qagafetes.Location = New System.Drawing.Point(133, 77)
        Me.te_qagafetes.Name = "te_qagafetes"
        Me.te_qagafetes.Properties.Appearance.BackColor = System.Drawing.Color.WhiteSmoke
        Me.te_qagafetes.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.te_qagafetes.Properties.Appearance.Options.UseBackColor = True
        Me.te_qagafetes.Properties.Appearance.Options.UseFont = True
        Me.te_qagafetes.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.Simple
        Me.te_qagafetes.Properties.PasswordChar = Global.Microsoft.VisualBasic.ChrW(42)
        Me.te_qagafetes.Size = New System.Drawing.Size(189, 29)
        Me.te_qagafetes.TabIndex = 2
        '
        'BTN_QA_ADD
        '
        Me.BTN_QA_ADD.Appearance.Font = New System.Drawing.Font("Tahoma", 10.0!)
        Me.BTN_QA_ADD.Appearance.Options.UseFont = True
        Me.BTN_QA_ADD.Location = New System.Drawing.Point(175, 156)
        Me.BTN_QA_ADD.Name = "BTN_QA_ADD"
        Me.BTN_QA_ADD.Size = New System.Drawing.Size(125, 34)
        Me.BTN_QA_ADD.TabIndex = 24
        Me.BTN_QA_ADD.Text = "Registrar"
        '
        'lu_qa_estacion
        '
        Me.lu_qa_estacion.Location = New System.Drawing.Point(175, 42)
        Me.lu_qa_estacion.Name = "lu_qa_estacion"
        Me.lu_qa_estacion.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lu_qa_estacion.Properties.Appearance.Options.UseFont = True
        Me.lu_qa_estacion.Properties.BestFitMode = DevExpress.XtraEditors.Controls.BestFitMode.BestFitResizePopup
        Me.lu_qa_estacion.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.lu_qa_estacion.Properties.NullText = ""
        Me.lu_qa_estacion.Size = New System.Drawing.Size(189, 29)
        Me.lu_qa_estacion.TabIndex = 23
        '
        'LabelControl26
        '
        Me.LabelControl26.Appearance.Font = New System.Drawing.Font("Tahoma", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl26.Appearance.Options.UseFont = True
        Me.LabelControl26.Location = New System.Drawing.Point(45, 45)
        Me.LabelControl26.Name = "LabelControl26"
        Me.LabelControl26.Size = New System.Drawing.Size(76, 23)
        Me.LabelControl26.TabIndex = 22
        Me.LabelControl26.Text = "Estacion:"
        '
        'chk_pph
        '
        Me.chk_pph.Location = New System.Drawing.Point(237, 115)
        Me.chk_pph.Name = "chk_pph"
        Me.chk_pph.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.chk_pph.Properties.Appearance.Options.UseFont = True
        Me.chk_pph.Properties.Caption = "Estacion con PPH"
        Me.chk_pph.Size = New System.Drawing.Size(214, 28)
        Me.chk_pph.TabIndex = 21
        '
        'chk_pc
        '
        Me.chk_pc.Location = New System.Drawing.Point(13, 81)
        Me.chk_pc.Name = "chk_pc"
        Me.chk_pc.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.chk_pc.Properties.Appearance.Options.UseFont = True
        Me.chk_pc.Properties.Caption = "Proceso critico"
        Me.chk_pc.Size = New System.Drawing.Size(214, 28)
        Me.chk_pc.TabIndex = 18
        '
        'chk_yo
        '
        Me.chk_yo.Location = New System.Drawing.Point(237, 81)
        Me.chk_yo.Name = "chk_yo"
        Me.chk_yo.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.chk_yo.Properties.Appearance.Options.UseFont = True
        Me.chk_yo.Properties.Caption = "Estacion Yokoten"
        Me.chk_yo.Size = New System.Drawing.Size(214, 28)
        Me.chk_yo.TabIndex = 20
        '
        'chk_cc
        '
        Me.chk_cc.Location = New System.Drawing.Point(13, 115)
        Me.chk_cc.Name = "chk_cc"
        Me.chk_cc.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.chk_cc.Properties.Appearance.Options.UseFont = True
        Me.chk_cc.Properties.Caption = "Caracteristicas criticas"
        Me.chk_cc.Size = New System.Drawing.Size(214, 28)
        Me.chk_cc.TabIndex = 19
        '
        'GroupControl9
        '
        Me.GroupControl9.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.GroupControl9.Appearance.Font = New System.Drawing.Font("Tahoma", 14.0!)
        Me.GroupControl9.Appearance.Options.UseFont = True
        Me.GroupControl9.AppearanceCaption.Font = New System.Drawing.Font("Tahoma", 14.0!)
        Me.GroupControl9.AppearanceCaption.Options.UseFont = True
        Me.GroupControl9.Controls.Add(Me.pnl_admin)
        Me.GroupControl9.Controls.Add(Me.GroupControl4)
        Me.GroupControl9.Controls.Add(Me.GroupControl1)
        Me.GroupControl9.Location = New System.Drawing.Point(879, 120)
        Me.GroupControl9.Name = "GroupControl9"
        Me.GroupControl9.Size = New System.Drawing.Size(459, 421)
        Me.GroupControl9.TabIndex = 7
        Me.GroupControl9.Text = "Administracion"
        '
        'pnl_admin
        '
        Me.pnl_admin.Controls.Add(Me.LabelControl31)
        Me.pnl_admin.Controls.Add(Me.te_clave_admin)
        Me.pnl_admin.Location = New System.Drawing.Point(3, 29)
        Me.pnl_admin.Name = "pnl_admin"
        Me.pnl_admin.Size = New System.Drawing.Size(455, 390)
        Me.pnl_admin.TabIndex = 19
        '
        'LabelControl31
        '
        Me.LabelControl31.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.LabelControl31.Appearance.Font = New System.Drawing.Font("Tahoma", 12.0!)
        Me.LabelControl31.Appearance.Options.UseFont = True
        Me.LabelControl31.Location = New System.Drawing.Point(70, 126)
        Me.LabelControl31.Name = "LabelControl31"
        Me.LabelControl31.Size = New System.Drawing.Size(313, 19)
        Me.LabelControl31.TabIndex = 21
        Me.LabelControl31.Text = "Capture su clave para administrar formacion"
        '
        'te_clave_admin
        '
        Me.te_clave_admin.Location = New System.Drawing.Point(133, 159)
        Me.te_clave_admin.Name = "te_clave_admin"
        Me.te_clave_admin.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.te_clave_admin.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.te_clave_admin.Properties.Appearance.Options.UseBackColor = True
        Me.te_clave_admin.Properties.Appearance.Options.UseFont = True
        Me.te_clave_admin.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.Simple
        Me.te_clave_admin.Properties.PasswordChar = Global.Microsoft.VisualBasic.ChrW(42)
        Me.te_clave_admin.Size = New System.Drawing.Size(189, 29)
        Me.te_clave_admin.TabIndex = 20
        '
        'GroupControl4
        '
        Me.GroupControl4.Appearance.Font = New System.Drawing.Font("Tahoma", 14.0!)
        Me.GroupControl4.Appearance.Options.UseFont = True
        Me.GroupControl4.AppearanceCaption.Font = New System.Drawing.Font("Tahoma", 14.0!)
        Me.GroupControl4.AppearanceCaption.Options.UseFont = True
        Me.GroupControl4.Controls.Add(Me.Check_encinte)
        Me.GroupControl4.Controls.Add(Me.LookUp_estacion)
        Me.GroupControl4.Controls.Add(Me.pb_pph)
        Me.GroupControl4.Controls.Add(Me.pb_yk)
        Me.GroupControl4.Controls.Add(Me.pb_cc)
        Me.GroupControl4.Controls.Add(Me.pb_pc)
        Me.GroupControl4.Controls.Add(Me.chk_doblesta)
        Me.GroupControl4.Controls.Add(Me.Check_insercion)
        Me.GroupControl4.Controls.Add(Me.lbl_requierecert)
        Me.GroupControl4.Controls.Add(Me.lbl_idCertif)
        Me.GroupControl4.Controls.Add(Me.CB_Fturno)
        Me.GroupControl4.Controls.Add(Me.LabelControl11)
        Me.GroupControl4.Controls.Add(Me.Btn_agregar)
        Me.GroupControl4.Controls.Add(Me.LabelControl12)
        Me.GroupControl4.Controls.Add(Me.TB_empleado)
        Me.GroupControl4.Controls.Add(Me.LabelControl14)
        Me.GroupControl4.Location = New System.Drawing.Point(5, 32)
        Me.GroupControl4.Name = "GroupControl4"
        Me.GroupControl4.Size = New System.Drawing.Size(449, 285)
        Me.GroupControl4.TabIndex = 4
        Me.GroupControl4.Text = "Agregar "
        '
        'Check_encinte
        '
        Me.Check_encinte.Location = New System.Drawing.Point(141, 171)
        Me.Check_encinte.Name = "Check_encinte"
        Me.Check_encinte.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Check_encinte.Properties.Appearance.Options.UseFont = True
        Me.Check_encinte.Properties.Caption = "Realiza metodo encinte"
        Me.Check_encinte.Size = New System.Drawing.Size(231, 28)
        Me.Check_encinte.TabIndex = 18
        '
        'LookUp_estacion
        '
        Me.LookUp_estacion.Location = New System.Drawing.Point(142, 82)
        Me.LookUp_estacion.Name = "LookUp_estacion"
        Me.LookUp_estacion.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LookUp_estacion.Properties.Appearance.Options.UseFont = True
        Me.LookUp_estacion.Properties.BestFitMode = DevExpress.XtraEditors.Controls.BestFitMode.BestFitResizePopup
        Me.LookUp_estacion.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.LookUp_estacion.Properties.NullText = ""
        Me.LookUp_estacion.Size = New System.Drawing.Size(189, 29)
        Me.LookUp_estacion.TabIndex = 3
        ConditionValidationRule1.ConditionOperator = DevExpress.XtraEditors.DXErrorProvider.ConditionOperator.IsNotBlank
        ConditionValidationRule1.ErrorText = "Seleccione la estacion"
        Me.DxVP.SetValidationRule(Me.LookUp_estacion, ConditionValidationRule1)
        '
        'pb_pph
        '
        Me.pb_pph.BackgroundImage = CType(resources.GetObject("pb_pph.BackgroundImage"), System.Drawing.Image)
        Me.pb_pph.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom
        Me.pb_pph.Location = New System.Drawing.Point(378, 168)
        Me.pb_pph.Name = "pb_pph"
        Me.pb_pph.Size = New System.Drawing.Size(49, 35)
        Me.pb_pph.TabIndex = 17
        Me.pb_pph.TabStop = False
        Me.pb_pph.Visible = False
        '
        'pb_yk
        '
        Me.pb_yk.BackgroundImage = CType(resources.GetObject("pb_yk.BackgroundImage"), System.Drawing.Image)
        Me.pb_yk.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom
        Me.pb_yk.Location = New System.Drawing.Point(378, 127)
        Me.pb_yk.Name = "pb_yk"
        Me.pb_yk.Size = New System.Drawing.Size(49, 35)
        Me.pb_yk.TabIndex = 16
        Me.pb_yk.TabStop = False
        Me.pb_yk.Visible = False
        '
        'pb_cc
        '
        Me.pb_cc.BackgroundImage = CType(resources.GetObject("pb_cc.BackgroundImage"), System.Drawing.Image)
        Me.pb_cc.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom
        Me.pb_cc.Location = New System.Drawing.Point(378, 86)
        Me.pb_cc.Name = "pb_cc"
        Me.pb_cc.Size = New System.Drawing.Size(49, 35)
        Me.pb_cc.TabIndex = 15
        Me.pb_cc.TabStop = False
        Me.pb_cc.Visible = False
        '
        'pb_pc
        '
        Me.pb_pc.BackgroundImage = CType(resources.GetObject("pb_pc.BackgroundImage"), System.Drawing.Image)
        Me.pb_pc.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom
        Me.pb_pc.Location = New System.Drawing.Point(378, 45)
        Me.pb_pc.Name = "pb_pc"
        Me.pb_pc.Size = New System.Drawing.Size(49, 35)
        Me.pb_pc.TabIndex = 14
        Me.pb_pc.TabStop = False
        Me.pb_pc.Visible = False
        '
        'chk_doblesta
        '
        Me.chk_doblesta.Location = New System.Drawing.Point(141, 205)
        Me.chk_doblesta.Name = "chk_doblesta"
        Me.chk_doblesta.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.chk_doblesta.Properties.Appearance.Options.UseFont = True
        Me.chk_doblesta.Properties.Caption = "Op. estacion doble"
        Me.chk_doblesta.Size = New System.Drawing.Size(215, 28)
        Me.chk_doblesta.TabIndex = 13
        '
        'Check_insercion
        '
        Me.Check_insercion.Location = New System.Drawing.Point(140, 137)
        Me.Check_insercion.Name = "Check_insercion"
        Me.Check_insercion.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Check_insercion.Properties.Appearance.Options.UseFont = True
        Me.Check_insercion.Properties.Caption = "Realiza metodo insercion"
        Me.Check_insercion.Size = New System.Drawing.Size(232, 28)
        Me.Check_insercion.TabIndex = 12
        '
        'lbl_requierecert
        '
        Me.lbl_requierecert.Appearance.Font = New System.Drawing.Font("Tahoma", 11.25!)
        Me.lbl_requierecert.Appearance.Options.UseFont = True
        Me.lbl_requierecert.Location = New System.Drawing.Point(152, 111)
        Me.lbl_requierecert.Name = "lbl_requierecert"
        Me.lbl_requierecert.Size = New System.Drawing.Size(143, 18)
        Me.lbl_requierecert.TabIndex = 10
        Me.lbl_requierecert.Text = "*Requiere certificacion"
        Me.lbl_requierecert.Visible = False
        '
        'lbl_idCertif
        '
        Me.lbl_idCertif.Appearance.Font = New System.Drawing.Font("Tahoma", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbl_idCertif.Appearance.Options.UseFont = True
        Me.lbl_idCertif.Location = New System.Drawing.Point(170, 123)
        Me.lbl_idCertif.Name = "lbl_idCertif"
        Me.lbl_idCertif.Size = New System.Drawing.Size(0, 23)
        Me.lbl_idCertif.TabIndex = 9
        Me.lbl_idCertif.Visible = False
        '
        'CB_Fturno
        '
        Me.CB_Fturno.Location = New System.Drawing.Point(142, 145)
        Me.CB_Fturno.MenuManager = Me.BarManager1
        Me.CB_Fturno.Name = "CB_Fturno"
        Me.CB_Fturno.Properties.Appearance.BackColor = System.Drawing.Color.Transparent
        Me.CB_Fturno.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 14.25!)
        Me.CB_Fturno.Properties.Appearance.Options.UseBackColor = True
        Me.CB_Fturno.Properties.Appearance.Options.UseFont = True
        Me.CB_Fturno.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder
        Me.CB_Fturno.Properties.Columns = 2
        Me.CB_Fturno.Properties.Items.AddRange(New DevExpress.XtraEditors.Controls.RadioGroupItem() {New DevExpress.XtraEditors.Controls.RadioGroupItem(Nothing, "1°"), New DevExpress.XtraEditors.Controls.RadioGroupItem(Nothing, "2°")})
        Me.CB_Fturno.Size = New System.Drawing.Size(189, 17)
        Me.CB_Fturno.TabIndex = 8
        Me.CB_Fturno.Visible = False
        '
        'LabelControl11
        '
        Me.LabelControl11.Appearance.Font = New System.Drawing.Font("Tahoma", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl11.Appearance.Options.UseFont = True
        Me.LabelControl11.Location = New System.Drawing.Point(12, 145)
        Me.LabelControl11.Name = "LabelControl11"
        Me.LabelControl11.Size = New System.Drawing.Size(57, 23)
        Me.LabelControl11.TabIndex = 5
        Me.LabelControl11.Text = "Turno:"
        Me.LabelControl11.Visible = False
        '
        'Btn_agregar
        '
        Me.Btn_agregar.Appearance.Font = New System.Drawing.Font("Tahoma", 10.0!)
        Me.Btn_agregar.Appearance.Options.UseFont = True
        Me.Btn_agregar.Location = New System.Drawing.Point(170, 245)
        Me.Btn_agregar.Name = "Btn_agregar"
        Me.Btn_agregar.Size = New System.Drawing.Size(125, 34)
        Me.Btn_agregar.TabIndex = 6
        Me.Btn_agregar.Text = "Agregar"
        '
        'LabelControl12
        '
        Me.LabelControl12.Appearance.Font = New System.Drawing.Font("Tahoma", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl12.Appearance.Options.UseFont = True
        Me.LabelControl12.Location = New System.Drawing.Point(12, 85)
        Me.LabelControl12.Name = "LabelControl12"
        Me.LabelControl12.Size = New System.Drawing.Size(76, 23)
        Me.LabelControl12.TabIndex = 2
        Me.LabelControl12.Text = "Estacion:"
        '
        'TB_empleado
        '
        Me.TB_empleado.Location = New System.Drawing.Point(142, 39)
        Me.TB_empleado.Name = "TB_empleado"
        Me.TB_empleado.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TB_empleado.Properties.Appearance.Options.UseFont = True
        Me.TB_empleado.Size = New System.Drawing.Size(189, 29)
        Me.TB_empleado.TabIndex = 1
        ConditionValidationRule2.ConditionOperator = DevExpress.XtraEditors.DXErrorProvider.ConditionOperator.IsNotBlank
        ConditionValidationRule2.ErrorText = "Capture el numero de empleado"
        Me.DxVP.SetValidationRule(Me.TB_empleado, ConditionValidationRule2)
        '
        'LabelControl14
        '
        Me.LabelControl14.Appearance.Font = New System.Drawing.Font("Tahoma", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl14.Appearance.Options.UseFont = True
        Me.LabelControl14.Location = New System.Drawing.Point(12, 42)
        Me.LabelControl14.Name = "LabelControl14"
        Me.LabelControl14.Size = New System.Drawing.Size(124, 23)
        Me.LabelControl14.TabIndex = 0
        Me.LabelControl14.Text = "No. empleado:"
        '
        'GroupControl1
        '
        Me.GroupControl1.AppearanceCaption.Font = New System.Drawing.Font("Tahoma", 14.0!)
        Me.GroupControl1.AppearanceCaption.Options.UseFont = True
        Me.GroupControl1.Controls.Add(Me.Btn_eliminar)
        Me.GroupControl1.Location = New System.Drawing.Point(5, 323)
        Me.GroupControl1.Name = "GroupControl1"
        Me.GroupControl1.Size = New System.Drawing.Size(449, 91)
        Me.GroupControl1.TabIndex = 5
        Me.GroupControl1.Text = "Eliminar operador seleccionado"
        '
        'Btn_eliminar
        '
        Me.Btn_eliminar.Appearance.Font = New System.Drawing.Font("Tahoma", 10.0!)
        Me.Btn_eliminar.Appearance.Options.UseFont = True
        Me.Btn_eliminar.Location = New System.Drawing.Point(170, 40)
        Me.Btn_eliminar.Name = "Btn_eliminar"
        Me.Btn_eliminar.Size = New System.Drawing.Size(125, 34)
        Me.Btn_eliminar.TabIndex = 7
        Me.Btn_eliminar.Text = "Eliminar"
        '
        'GroupControl7
        '
        Me.GroupControl7.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.GroupControl7.AppearanceCaption.Font = New System.Drawing.Font("Tahoma", 14.0!)
        Me.GroupControl7.AppearanceCaption.Options.UseFont = True
        Me.GroupControl7.Controls.Add(Me.btn_AdminLayout)
        Me.GroupControl7.Location = New System.Drawing.Point(1153, 2)
        Me.GroupControl7.Name = "GroupControl7"
        Me.GroupControl7.Size = New System.Drawing.Size(185, 114)
        Me.GroupControl7.TabIndex = 31
        Me.GroupControl7.Text = "*Layout de la linea"
        '
        'btn_AdminLayout
        '
        Me.btn_AdminLayout.Appearance.Font = New System.Drawing.Font("Tahoma", 10.0!)
        Me.btn_AdminLayout.Appearance.Options.UseFont = True
        Me.btn_AdminLayout.Location = New System.Drawing.Point(33, 61)
        Me.btn_AdminLayout.Name = "btn_AdminLayout"
        Me.btn_AdminLayout.Size = New System.Drawing.Size(125, 34)
        Me.btn_AdminLayout.TabIndex = 7
        Me.btn_AdminLayout.Text = "Administrar"
        '
        'GC_Formacion
        '
        Me.GC_Formacion.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.GC_Formacion.Location = New System.Drawing.Point(9, 3)
        Me.GC_Formacion.MainView = Me.GV_Formacion
        Me.GC_Formacion.Name = "GC_Formacion"
        Me.GC_Formacion.Size = New System.Drawing.Size(864, 712)
        Me.GC_Formacion.TabIndex = 30
        Me.GC_Formacion.ViewCollection.AddRange(New DevExpress.XtraGrid.Views.Base.BaseView() {Me.GV_Formacion})
        '
        'GV_Formacion
        '
        Me.GV_Formacion.Appearance.HeaderPanel.Font = New System.Drawing.Font("Tahoma", 10.0!)
        Me.GV_Formacion.Appearance.HeaderPanel.Options.UseFont = True
        Me.GV_Formacion.Appearance.Row.Font = New System.Drawing.Font("Tahoma", 11.0!)
        Me.GV_Formacion.Appearance.Row.Options.UseFont = True
        Me.GV_Formacion.GridControl = Me.GC_Formacion
        Me.GV_Formacion.Name = "GV_Formacion"
        Me.GV_Formacion.OptionsBehavior.Editable = False
        Me.GV_Formacion.OptionsCustomization.AllowFilter = False
        Me.GV_Formacion.OptionsCustomization.AllowGroup = False
        Me.GV_Formacion.OptionsSelection.MultiSelect = True
        Me.GV_Formacion.OptionsSelection.MultiSelectMode = DevExpress.XtraGrid.Views.Grid.GridMultiSelectMode.CellSelect
        Me.GV_Formacion.OptionsView.ShowGroupPanel = False
        Me.GV_Formacion.RowHeight = 26
        '
        'GroupControl6
        '
        Me.GroupControl6.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.GroupControl6.Appearance.Font = New System.Drawing.Font("Tahoma", 14.0!)
        Me.GroupControl6.Appearance.Options.UseFont = True
        Me.GroupControl6.AppearanceCaption.Font = New System.Drawing.Font("Tahoma", 14.0!)
        Me.GroupControl6.AppearanceCaption.Options.UseFont = True
        Me.GroupControl6.Controls.Add(Me.lbl_NoOpera)
        Me.GroupControl6.Controls.Add(Me.RB_2T)
        Me.GroupControl6.Controls.Add(Me.RB_1T)
        Me.GroupControl6.Location = New System.Drawing.Point(879, 0)
        Me.GroupControl6.Name = "GroupControl6"
        Me.GroupControl6.Size = New System.Drawing.Size(268, 116)
        Me.GroupControl6.TabIndex = 6
        Me.GroupControl6.Text = "Mostrar formacion de"
        '
        'lbl_NoOpera
        '
        Me.lbl_NoOpera.Appearance.Font = New System.Drawing.Font("Tahoma", 13.25!)
        Me.lbl_NoOpera.Appearance.ForeColor = System.Drawing.Color.Gray
        Me.lbl_NoOpera.Appearance.Options.UseFont = True
        Me.lbl_NoOpera.Appearance.Options.UseForeColor = True
        Me.lbl_NoOpera.Location = New System.Drawing.Point(40, 85)
        Me.lbl_NoOpera.Name = "lbl_NoOpera"
        Me.lbl_NoOpera.Size = New System.Drawing.Size(87, 22)
        Me.lbl_NoOpera.TabIndex = 6
        Me.lbl_NoOpera.Text = "operadores"
        '
        'RB_2T
        '
        Me.RB_2T.AutoSize = True
        Me.RB_2T.Font = New System.Drawing.Font("Microsoft Sans Serif", 14.0!)
        Me.RB_2T.Location = New System.Drawing.Point(157, 44)
        Me.RB_2T.Name = "RB_2T"
        Me.RB_2T.Size = New System.Drawing.Size(100, 28)
        Me.RB_2T.TabIndex = 1
        Me.RB_2T.Text = "2° Turno"
        Me.RB_2T.UseVisualStyleBackColor = True
        '
        'RB_1T
        '
        Me.RB_1T.AutoSize = True
        Me.RB_1T.Checked = True
        Me.RB_1T.Font = New System.Drawing.Font("Microsoft Sans Serif", 14.0!)
        Me.RB_1T.Location = New System.Drawing.Point(16, 44)
        Me.RB_1T.Name = "RB_1T"
        Me.RB_1T.Size = New System.Drawing.Size(111, 28)
        Me.RB_1T.TabIndex = 0
        Me.RB_1T.TabStop = True
        Me.RB_1T.Text = "1er Turno"
        Me.RB_1T.UseVisualStyleBackColor = True
        '
        'XtraTabPage11
        '
        Me.XtraTabPage11.Controls.Add(Me.lbl_fechaTurno)
        Me.XtraTabPage11.Controls.Add(Me.lbl_turnAct)
        Me.XtraTabPage11.Controls.Add(Me.lbl_turnoActual)
        Me.XtraTabPage11.Controls.Add(Me.GroupControl10)
        Me.XtraTabPage11.Name = "XtraTabPage11"
        Me.XtraTabPage11.Size = New System.Drawing.Size(1341, 721)
        Me.XtraTabPage11.Text = "Escaneo gafete Dynalistener"
        '
        'lbl_fechaTurno
        '
        Me.lbl_fechaTurno.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.lbl_fechaTurno.Appearance.Font = New System.Drawing.Font("Tahoma", 20.25!, System.Drawing.FontStyle.Bold)
        Me.lbl_fechaTurno.Appearance.Options.UseFont = True
        Me.lbl_fechaTurno.Location = New System.Drawing.Point(274, 28)
        Me.lbl_fechaTurno.Name = "lbl_fechaTurno"
        Me.lbl_fechaTurno.Size = New System.Drawing.Size(17, 33)
        Me.lbl_fechaTurno.TabIndex = 12
        Me.lbl_fechaTurno.Text = "1"
        '
        'lbl_turnAct
        '
        Me.lbl_turnAct.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.lbl_turnAct.Appearance.Font = New System.Drawing.Font("Tahoma", 20.25!, System.Drawing.FontStyle.Bold)
        Me.lbl_turnAct.Appearance.Options.UseFont = True
        Me.lbl_turnAct.Location = New System.Drawing.Point(1035, 30)
        Me.lbl_turnAct.Name = "lbl_turnAct"
        Me.lbl_turnAct.Size = New System.Drawing.Size(17, 33)
        Me.lbl_turnAct.TabIndex = 11
        Me.lbl_turnAct.Text = "1"
        '
        'lbl_turnoActual
        '
        Me.lbl_turnoActual.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.lbl_turnoActual.Appearance.Font = New System.Drawing.Font("Tahoma", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbl_turnoActual.Appearance.Options.UseFont = True
        Me.lbl_turnoActual.Location = New System.Drawing.Point(880, 38)
        Me.lbl_turnoActual.Name = "lbl_turnoActual"
        Me.lbl_turnoActual.Size = New System.Drawing.Size(127, 23)
        Me.lbl_turnoActual.TabIndex = 10
        Me.lbl_turnoActual.Text = "Turno actual:"
        '
        'GroupControl10
        '
        Me.GroupControl10.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.GroupControl10.AppearanceCaption.Font = New System.Drawing.Font("Tahoma", 14.25!)
        Me.GroupControl10.AppearanceCaption.Options.UseFont = True
        Me.GroupControl10.Controls.Add(Me.GroupControl11)
        Me.GroupControl10.Controls.Add(Me.te_dNoReloj)
        Me.GroupControl10.Controls.Add(Me.LabelControl22)
        Me.GroupControl10.Controls.Add(Me.LabelControl16)
        Me.GroupControl10.Controls.Add(Me.lu_dEstacion)
        Me.GroupControl10.Controls.Add(Me.LabelControl19)
        Me.GroupControl10.Location = New System.Drawing.Point(157, 67)
        Me.GroupControl10.Name = "GroupControl10"
        Me.GroupControl10.Size = New System.Drawing.Size(1007, 513)
        Me.GroupControl10.TabIndex = 0
        Me.GroupControl10.Text = "Validacion de gafetes"
        '
        'GroupControl11
        '
        Me.GroupControl11.Appearance.Font = New System.Drawing.Font("Tahoma", 14.0!)
        Me.GroupControl11.Appearance.Options.UseFont = True
        Me.GroupControl11.AppearanceCaption.Font = New System.Drawing.Font("Tahoma", 14.0!)
        Me.GroupControl11.AppearanceCaption.Options.UseFont = True
        Me.GroupControl11.Controls.Add(Me.gc_Dyna)
        Me.GroupControl11.Controls.Add(Me.btn_sustituir)
        Me.GroupControl11.Controls.Add(Me.LabelControl17)
        Me.GroupControl11.Controls.Add(Me.Panel3)
        Me.GroupControl11.Controls.Add(Me.LabelControl10)
        Me.GroupControl11.Controls.Add(Me.lbl_dEscan)
        Me.GroupControl11.Controls.Add(Me.lbl_dTotal)
        Me.GroupControl11.Controls.Add(Me.btn_dGuardar)
        Me.GroupControl11.Location = New System.Drawing.Point(112, 126)
        Me.GroupControl11.Name = "GroupControl11"
        Me.GroupControl11.Size = New System.Drawing.Size(788, 370)
        Me.GroupControl11.TabIndex = 5
        Me.GroupControl11.Text = "Operadores"
        '
        'gc_Dyna
        '
        Me.gc_Dyna.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
                    Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.gc_Dyna.Location = New System.Drawing.Point(5, 32)
        Me.gc_Dyna.MainView = Me.gv_Dyna
        Me.gc_Dyna.Name = "gc_Dyna"
        Me.gc_Dyna.Size = New System.Drawing.Size(778, 276)
        Me.gc_Dyna.TabIndex = 30
        Me.gc_Dyna.ViewCollection.AddRange(New DevExpress.XtraGrid.Views.Base.BaseView() {Me.gv_Dyna})
        '
        'gv_Dyna
        '
        Me.gv_Dyna.Appearance.HeaderPanel.Font = New System.Drawing.Font("Tahoma", 10.0!)
        Me.gv_Dyna.Appearance.HeaderPanel.Options.UseFont = True
        Me.gv_Dyna.Appearance.Row.Font = New System.Drawing.Font("Tahoma", 12.0!)
        Me.gv_Dyna.Appearance.Row.Options.UseFont = True
        Me.gv_Dyna.GridControl = Me.gc_Dyna
        Me.gv_Dyna.Name = "gv_Dyna"
        Me.gv_Dyna.OptionsBehavior.Editable = False
        Me.gv_Dyna.OptionsCustomization.AllowFilter = False
        Me.gv_Dyna.OptionsCustomization.AllowGroup = False
        Me.gv_Dyna.OptionsSelection.MultiSelect = True
        Me.gv_Dyna.OptionsSelection.MultiSelectMode = DevExpress.XtraGrid.Views.Grid.GridMultiSelectMode.CellSelect
        Me.gv_Dyna.OptionsView.EnableAppearanceEvenRow = True
        Me.gv_Dyna.OptionsView.ShowGroupPanel = False
        Me.gv_Dyna.RowHeight = 30
        '
        'btn_sustituir
        '
        Me.btn_sustituir.Appearance.Font = New System.Drawing.Font("Tahoma", 10.0!)
        Me.btn_sustituir.Appearance.Options.UseFont = True
        Me.btn_sustituir.Enabled = False
        Me.btn_sustituir.Location = New System.Drawing.Point(611, 322)
        Me.btn_sustituir.Name = "btn_sustituir"
        Me.btn_sustituir.Size = New System.Drawing.Size(160, 34)
        Me.btn_sustituir.TabIndex = 35
        Me.btn_sustituir.Text = "Sustituir gafete"
        '
        'LabelControl17
        '
        Me.LabelControl17.Appearance.Font = New System.Drawing.Font("Tahoma", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl17.Appearance.Options.UseFont = True
        Me.LabelControl17.Location = New System.Drawing.Point(633, 293)
        Me.LabelControl17.Name = "LabelControl17"
        Me.LabelControl17.Size = New System.Drawing.Size(118, 23)
        Me.LabelControl17.TabIndex = 34
        Me.LabelControl17.Text = "Gafete master"
        Me.LabelControl17.Visible = False
        '
        'Panel3
        '
        Me.Panel3.BackColor = System.Drawing.Color.PaleGreen
        Me.Panel3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Panel3.Location = New System.Drawing.Point(594, 284)
        Me.Panel3.Name = "Panel3"
        Me.Panel3.Size = New System.Drawing.Size(35, 35)
        Me.Panel3.TabIndex = 33
        Me.Panel3.Visible = False
        '
        'LabelControl10
        '
        Me.LabelControl10.Appearance.Font = New System.Drawing.Font("Tahoma", 28.25!)
        Me.LabelControl10.Appearance.Options.UseFont = True
        Me.LabelControl10.Location = New System.Drawing.Point(71, 314)
        Me.LabelControl10.Name = "LabelControl10"
        Me.LabelControl10.Size = New System.Drawing.Size(15, 46)
        Me.LabelControl10.TabIndex = 32
        Me.LabelControl10.Text = "/"
        '
        'lbl_dEscan
        '
        Me.lbl_dEscan.Appearance.Font = New System.Drawing.Font("Tahoma", 28.25!)
        Me.lbl_dEscan.Appearance.Options.UseFont = True
        Me.lbl_dEscan.Location = New System.Drawing.Point(26, 314)
        Me.lbl_dEscan.Name = "lbl_dEscan"
        Me.lbl_dEscan.Size = New System.Drawing.Size(21, 46)
        Me.lbl_dEscan.TabIndex = 31
        Me.lbl_dEscan.Text = "0"
        '
        'lbl_dTotal
        '
        Me.lbl_dTotal.Appearance.Font = New System.Drawing.Font("Tahoma", 28.25!)
        Me.lbl_dTotal.Appearance.Options.UseFont = True
        Me.lbl_dTotal.Location = New System.Drawing.Point(106, 314)
        Me.lbl_dTotal.Name = "lbl_dTotal"
        Me.lbl_dTotal.Size = New System.Drawing.Size(21, 46)
        Me.lbl_dTotal.TabIndex = 7
        Me.lbl_dTotal.Text = "0"
        '
        'btn_dGuardar
        '
        Me.btn_dGuardar.Appearance.Font = New System.Drawing.Font("Tahoma", 10.0!)
        Me.btn_dGuardar.Appearance.Options.UseFont = True
        Me.btn_dGuardar.Location = New System.Drawing.Point(175, 322)
        Me.btn_dGuardar.Name = "btn_dGuardar"
        Me.btn_dGuardar.Size = New System.Drawing.Size(160, 34)
        Me.btn_dGuardar.TabIndex = 6
        Me.btn_dGuardar.Text = "Guardar"
        '
        'te_dNoReloj
        '
        Me.te_dNoReloj.Location = New System.Drawing.Point(723, 65)
        Me.te_dNoReloj.Name = "te_dNoReloj"
        Me.te_dNoReloj.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.te_dNoReloj.Properties.Appearance.Options.UseFont = True
        Me.te_dNoReloj.Size = New System.Drawing.Size(160, 29)
        Me.te_dNoReloj.TabIndex = 1
        '
        'LabelControl22
        '
        Me.LabelControl22.Appearance.Font = New System.Drawing.Font("Tahoma", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl22.Appearance.Options.UseFont = True
        Me.LabelControl22.Location = New System.Drawing.Point(548, 68)
        Me.LabelControl22.Name = "LabelControl22"
        Me.LabelControl22.Size = New System.Drawing.Size(160, 23)
        Me.LabelControl22.TabIndex = 0
        Me.LabelControl22.Text = "Escanee su gafete:"
        '
        'LabelControl16
        '
        Me.LabelControl16.Appearance.Font = New System.Drawing.Font("Tahoma", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl16.Appearance.Options.UseFont = True
        Me.LabelControl16.Location = New System.Drawing.Point(257, 97)
        Me.LabelControl16.Name = "LabelControl16"
        Me.LabelControl16.Size = New System.Drawing.Size(0, 23)
        Me.LabelControl16.TabIndex = 9
        Me.LabelControl16.Visible = False
        '
        'lu_dEstacion
        '
        Me.lu_dEstacion.Location = New System.Drawing.Point(287, 65)
        Me.lu_dEstacion.Name = "lu_dEstacion"
        Me.lu_dEstacion.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lu_dEstacion.Properties.Appearance.Options.UseFont = True
        Me.lu_dEstacion.Properties.BestFitMode = DevExpress.XtraEditors.Controls.BestFitMode.BestFitResizePopup
        Me.lu_dEstacion.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.lu_dEstacion.Properties.DropDownRows = 12
        Me.lu_dEstacion.Properties.NullText = ""
        Me.lu_dEstacion.Size = New System.Drawing.Size(172, 29)
        Me.lu_dEstacion.TabIndex = 3
        '
        'LabelControl19
        '
        Me.LabelControl19.Appearance.Font = New System.Drawing.Font("Tahoma", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl19.Appearance.Options.UseFont = True
        Me.LabelControl19.Location = New System.Drawing.Point(112, 68)
        Me.LabelControl19.Name = "LabelControl19"
        Me.LabelControl19.Size = New System.Drawing.Size(76, 23)
        Me.LabelControl19.TabIndex = 2
        Me.LabelControl19.Text = "Estacion:"
        '
        'Timer2
        '
        Me.Timer2.Interval = 500
        '
        'tmr_Enc
        '
        Me.tmr_Enc.Interval = 1000
        '
        'Timergafete
        '
        Me.Timergafete.Interval = 1000
        '
        'aaids_monitor_im
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1350, 752)
        Me.Controls.Add(Me.XtraTabControl2)
        Me.Controls.Add(Me.barDockControlLeft)
        Me.Controls.Add(Me.barDockControlRight)
        Me.Controls.Add(Me.barDockControlBottom)
        Me.Controls.Add(Me.barDockControlTop)
        Me.DoubleBuffered = True
        Me.MinimizeBox = False
        Me.Name = "aaids_monitor_im"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "AAIDS - Metodo de Insercion"
        Me.WindowState = System.Windows.Forms.FormWindowState.Maximized
        CType(Me.XtraTabControl1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.XtraTabControl1.ResumeLayout(False)
        Me.XtraTabPage1.ResumeLayout(False)
        Me.XtraTabPage1.PerformLayout()
        CType(Me.gc_inserc, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.gv_inserc, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.GroupControl5, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupControl5.ResumeLayout(False)
        Me.GroupControl5.PerformLayout()
        CType(Me.CE_Actualiza_IM.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TE_Actualiza_IM.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.BarManager1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.XtraTabPage2.ResumeLayout(False)
        CType(Me.gc_iReporte, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.gv_iReporte, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.GridView4, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.GroupControl2, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupControl2.ResumeLayout(False)
        Me.GroupControl2.PerformLayout()
        CType(Me.CB_turno.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.de_miFecha.Properties.VistaTimeProperties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.de_miFecha.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PB_Stat, System.ComponentModel.ISupportInitialize).EndInit()
        Me.XtraTabPage3.ResumeLayout(False)
        Me.XtraTabPage3.PerformLayout()
        CType(Me.GridControl3, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.GridView2, System.ComponentModel.ISupportInitialize).EndInit()
        Me.XtraTabPage4.ResumeLayout(False)
        CType(Me.GridControl4, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.GridView5, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.GridView6, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.GroupControl3, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupControl3.ResumeLayout(False)
        Me.GroupControl3.PerformLayout()
        CType(Me.ComboBoxEdit1.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DateEdit1.Properties.VistaTimeProperties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DateEdit1.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.XtraTabControl2, System.ComponentModel.ISupportInitialize).EndInit()
        Me.XtraTabControl2.ResumeLayout(False)
        Me.XtraTabPage5.ResumeLayout(False)
        Me.XtraTabPage5.PerformLayout()
        CType(Me.GC_Attend, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ContextMenuStrip1.ResumeLayout(False)
        CType(Me.GV_Attend, System.ComponentModel.ISupportInitialize).EndInit()
        Me.XtraTabPage6.ResumeLayout(False)
        Me.Panel1.ResumeLayout(False)
        Me.Panel1.PerformLayout()
        CType(Me.gct_LiderInsercion, System.ComponentModel.ISupportInitialize).EndInit()
        Me.gct_LiderInsercion.ResumeLayout(False)
        Me.gct_LiderInsercion.PerformLayout()
        Me.XtraTabPage8.ResumeLayout(False)
        Me.Panel2.ResumeLayout(False)
        Me.Panel2.PerformLayout()
        CType(Me.gct_Encinte, System.ComponentModel.ISupportInitialize).EndInit()
        Me.gct_Encinte.ResumeLayout(False)
        Me.gct_Encinte.PerformLayout()
        CType(Me.pb_eImg, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DigitalGauge1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DigitalBackgroundLayerComponent1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.XtraTabControl3, System.ComponentModel.ISupportInitialize).EndInit()
        Me.XtraTabControl3.ResumeLayout(False)
        Me.XtraTabPage9.ResumeLayout(False)
        Me.XtraTabPage9.PerformLayout()
        CType(Me.gc_eAsistencia, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.gv_eAsistencia, System.ComponentModel.ISupportInitialize).EndInit()
        Me.XtraTabPage10.ResumeLayout(False)
        CType(Me.gc_eRpt, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.gv_eRpt, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.GridView9, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.GroupControl8, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupControl8.ResumeLayout(False)
        Me.GroupControl8.PerformLayout()
        CType(Me.cb_eTurno.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.de_eFecha.Properties.VistaTimeProperties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.de_eFecha.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        Me.XtraTabPage7.ResumeLayout(False)
        CType(Me.GroupControl12, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupControl12.ResumeLayout(False)
        Me.GroupControl12.PerformLayout()
        Me.Panel4.ResumeLayout(False)
        Me.Panel4.PerformLayout()
        CType(Me.te_qagafetes.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.lu_qa_estacion.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.chk_pph.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.chk_pc.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.chk_yo.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.chk_cc.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.GroupControl9, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupControl9.ResumeLayout(False)
        Me.pnl_admin.ResumeLayout(False)
        Me.pnl_admin.PerformLayout()
        CType(Me.te_clave_admin.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.GroupControl4, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupControl4.ResumeLayout(False)
        Me.GroupControl4.PerformLayout()
        CType(Me.Check_encinte.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.LookUp_estacion.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.pb_pph, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.pb_yk, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.pb_cc, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.pb_pc, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.chk_doblesta.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Check_insercion.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.CB_Fturno.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TB_empleado.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.GroupControl1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupControl1.ResumeLayout(False)
        CType(Me.GroupControl7, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupControl7.ResumeLayout(False)
        CType(Me.GC_Formacion, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.GV_Formacion, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.GroupControl6, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupControl6.ResumeLayout(False)
        Me.GroupControl6.PerformLayout()
        Me.XtraTabPage11.ResumeLayout(False)
        Me.XtraTabPage11.PerformLayout()
        CType(Me.GroupControl10, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupControl10.ResumeLayout(False)
        Me.GroupControl10.PerformLayout()
        CType(Me.GroupControl11, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupControl11.ResumeLayout(False)
        Me.GroupControl11.PerformLayout()
        CType(Me.gc_Dyna, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.gv_Dyna, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.te_dNoReloj.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.lu_dEstacion.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DxVP, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents GroupControl2 As DevExpress.XtraEditors.GroupControl
    Friend WithEvents SimpleButton1 As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents de_miFecha As DevExpress.XtraEditors.DateEdit
    Friend WithEvents TB_Codigo_Empl As System.Windows.Forms.TextBox
    Friend WithEvents Lbl_IM_Operador As DevExpress.XtraEditors.LabelControl
    Friend WithEvents lbl_IM_Estacion As DevExpress.XtraEditors.LabelControl
    Friend WithEvents PB_Stat As System.Windows.Forms.PictureBox
    Friend WithEvents SerialPort1 As System.IO.Ports.SerialPort
    Friend WithEvents TextBox1 As System.Windows.Forms.TextBox
    Friend WithEvents Lbl_Mensaje As System.Windows.Forms.Label
    Protected WithEvents Bar3 As DevExpress.XtraBars.Bar
    Protected WithEvents Bar1 As DevExpress.XtraBars.Bar
    Friend WithEvents lbl_Porcentaje As DevExpress.XtraEditors.LabelControl
    Friend WithEvents LabelControl2 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents BarManager1 As DevExpress.XtraBars.BarManager
    Friend WithEvents BarButtonItem1 As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents barDockControlTop As DevExpress.XtraBars.BarDockControl
    Friend WithEvents barDockControlBottom As DevExpress.XtraBars.BarDockControl
    Friend WithEvents barDockControlLeft As DevExpress.XtraBars.BarDockControl
    Friend WithEvents barDockControlRight As DevExpress.XtraBars.BarDockControl
    Friend WithEvents XtraTabControl1 As DevExpress.XtraTab.XtraTabControl
    Friend WithEvents XtraTabPage1 As DevExpress.XtraTab.XtraTabPage
    Friend WithEvents XtraTabPage2 As DevExpress.XtraTab.XtraTabPage
    Friend WithEvents gc_iReporte As DevExpress.XtraGrid.GridControl
    Friend WithEvents gv_iReporte As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents GridView4 As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents LabelControl6 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents LabelControl7 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents SimpleButton3 As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents LabelControl1 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents Timer_Listener As System.Windows.Forms.Timer
    Friend WithEvents LabelControl3 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents CB_turno As DevExpress.XtraEditors.ComboBoxEdit
    Friend WithEvents gc_inserc As DevExpress.XtraGrid.GridControl
    Friend WithEvents gv_inserc As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents PB1 As System.Windows.Forms.ProgressBar
    Friend WithEvents XtraTabControl2 As DevExpress.XtraTab.XtraTabControl
    Friend WithEvents XtraTabPage5 As DevExpress.XtraTab.XtraTabPage
    Friend WithEvents lbl_PorcentajeA As DevExpress.XtraEditors.LabelControl
    Friend WithEvents XtraTabPage6 As DevExpress.XtraTab.XtraTabPage
    Friend WithEvents XtraTabPage3 As DevExpress.XtraTab.XtraTabPage
    Friend WithEvents SimpleButton2 As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents LabelControl4 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents LabelControl5 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents GridControl3 As DevExpress.XtraGrid.GridControl
    Friend WithEvents GridView2 As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents XtraTabPage4 As DevExpress.XtraTab.XtraTabPage
    Friend WithEvents GridControl4 As DevExpress.XtraGrid.GridControl
    Friend WithEvents GridView5 As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents GridView6 As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents GroupControl3 As DevExpress.XtraEditors.GroupControl
    Friend WithEvents ComboBoxEdit1 As DevExpress.XtraEditors.ComboBoxEdit
    Friend WithEvents LabelControl8 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents LabelControl9 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents SimpleButton4 As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents DateEdit1 As DevExpress.XtraEditors.DateEdit
    Friend WithEvents LabelControl13 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents XtraTabPage7 As DevExpress.XtraTab.XtraTabPage
    Friend WithEvents GroupControl1 As DevExpress.XtraEditors.GroupControl
    Friend WithEvents Btn_eliminar As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents GroupControl4 As DevExpress.XtraEditors.GroupControl
    Friend WithEvents LabelControl11 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents Btn_agregar As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents LookUp_estacion As DevExpress.XtraEditors.LookUpEdit
    Friend WithEvents LabelControl12 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents TB_empleado As DevExpress.XtraEditors.TextEdit
    Friend WithEvents LabelControl14 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents GroupControl5 As DevExpress.XtraEditors.GroupControl
    Friend WithEvents TE_Actualiza_IM As DevExpress.XtraEditors.TextEdit
    Friend WithEvents LabelControl15 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents CE_Actualiza_IM As DevExpress.XtraEditors.CheckEdit
    Friend WithEvents GroupControl6 As DevExpress.XtraEditors.GroupControl
    Friend WithEvents RB_2T As System.Windows.Forms.RadioButton
    Friend WithEvents RB_1T As System.Windows.Forms.RadioButton
    Friend WithEvents GC_Formacion As DevExpress.XtraGrid.GridControl
    Friend WithEvents GV_Formacion As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents lbl_NoOpera As DevExpress.XtraEditors.LabelControl
    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Friend WithEvents Timer2 As System.Windows.Forms.Timer
    Friend WithEvents RB_1M As System.Windows.Forms.RadioButton
    Friend WithEvents RB_2M As System.Windows.Forms.RadioButton
    Friend WithEvents rb_CRslt2 As System.Windows.Forms.RadioButton
    Friend WithEvents rb_CResult As System.Windows.Forms.RadioButton
    Friend WithEvents TB_reloj As System.Windows.Forms.TextBox
    Friend WithEvents DxVP As DevExpress.XtraEditors.DXErrorProvider.DXValidationProvider
    Friend WithEvents CB_Fturno As DevExpress.XtraEditors.RadioGroup
    Friend WithEvents XtraTabPage8 As DevExpress.XtraTab.XtraTabPage
    Friend WithEvents Panel2 As System.Windows.Forms.Panel
    Friend WithEvents te_eNoReloj As System.Windows.Forms.TextBox
    Friend WithEvents pb_eImg As System.Windows.Forms.PictureBox
    Friend WithEvents lbl_eEstacion As DevExpress.XtraEditors.LabelControl
    Friend WithEvents LabelControl23 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents lbl_eNOmbre As DevExpress.XtraEditors.LabelControl
    Friend WithEvents LabelControl25 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents XtraTabControl3 As DevExpress.XtraTab.XtraTabControl
    Friend WithEvents XtraTabPage9 As DevExpress.XtraTab.XtraTabPage
    Friend WithEvents gc_eAsistencia As DevExpress.XtraGrid.GridControl
    Friend WithEvents gv_eAsistencia As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents LabelControl18 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents lbl_ePorcentaje As DevExpress.XtraEditors.LabelControl
    Friend WithEvents XtraTabPage10 As DevExpress.XtraTab.XtraTabPage
    Friend WithEvents gc_eRpt As DevExpress.XtraGrid.GridControl
    Friend WithEvents gv_eRpt As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents GridView9 As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents GroupControl8 As DevExpress.XtraEditors.GroupControl
    Friend WithEvents rb_e2Metod As System.Windows.Forms.RadioButton
    Friend WithEvents rb_e1Metod As System.Windows.Forms.RadioButton
    Friend WithEvents cb_eTurno As DevExpress.XtraEditors.ComboBoxEdit
    Friend WithEvents LabelControl20 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents LabelControl21 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents btn_eConsultar As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents de_eFecha As DevExpress.XtraEditors.DateEdit
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents GaugeControl1 As DevExpress.XtraGauges.Win.GaugeControl
    Friend WithEvents tmr_Enc As System.Windows.Forms.Timer
    Friend WithEvents DigitalGauge1 As DevExpress.XtraGauges.Win.Gauges.Digital.DigitalGauge
    Private WithEvents DigitalBackgroundLayerComponent1 As DevExpress.XtraGauges.Win.Gauges.Digital.DigitalBackgroundLayerComponent
    Friend WithEvents GroupControl7 As DevExpress.XtraEditors.GroupControl
    Friend WithEvents btn_AdminLayout As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents Timergafete As System.Windows.Forms.Timer
    Friend WithEvents ContextMenuStrip1 As System.Windows.Forms.ContextMenuStrip
    Friend WithEvents TrabajarSinEstaEstacionToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents AgregarAsistenciaToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents pan_Formacion As System.Windows.Forms.Panel
    Friend WithEvents ConfirmarPuntoDeCambioToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents lbl_idCertif As DevExpress.XtraEditors.LabelControl
    Friend WithEvents lbl_requierecert As DevExpress.XtraEditors.LabelControl
    Friend WithEvents chk_doblesta As DevExpress.XtraEditors.CheckEdit
    Friend WithEvents Check_insercion As DevExpress.XtraEditors.CheckEdit
    Friend WithEvents btn_Expandir As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents btn_Contraer As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents btn_mActualizar As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents btn_eActualiza As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents lbl_total_pts_cambio As DevExpress.XtraEditors.LabelControl
    Friend WithEvents MatrizDeFelxibilidadToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents RemoverPuntoDeCambioToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents btn_faltas As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents pan_Listado As System.Windows.Forms.Panel
    Friend WithEvents AgregarPuntoDeCambioToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents GroupControl9 As DevExpress.XtraEditors.GroupControl
    Friend WithEvents prog_Encinte As System.Windows.Forms.ProgressBar
    Friend WithEvents XtraTabPage11 As DevExpress.XtraTab.XtraTabPage
    Friend WithEvents GroupControl10 As DevExpress.XtraEditors.GroupControl
    Friend WithEvents GroupControl11 As DevExpress.XtraEditors.GroupControl
    Friend WithEvents btn_dGuardar As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents te_dNoReloj As DevExpress.XtraEditors.TextEdit
    Friend WithEvents LabelControl22 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents LabelControl16 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents lu_dEstacion As DevExpress.XtraEditors.LookUpEdit
    Friend WithEvents LabelControl19 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents gc_Dyna As DevExpress.XtraGrid.GridControl
    Friend WithEvents gv_Dyna As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents lbl_dEscan As DevExpress.XtraEditors.LabelControl
    Friend WithEvents LabelControl10 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents lbl_dTotal As DevExpress.XtraEditors.LabelControl
    Friend WithEvents LabelControl17 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents Panel3 As System.Windows.Forms.Panel
    Friend WithEvents gct_Encinte As DevExpress.XtraEditors.GroupControl
    Friend WithEvents te_meLider As System.Windows.Forms.TextBox
    Friend WithEvents LabelControl24 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents GC_Attend As DevExpress.XtraGrid.GridControl
    Friend WithEvents GV_Attend As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents pb_pph As System.Windows.Forms.PictureBox
    Friend WithEvents pb_yk As System.Windows.Forms.PictureBox
    Friend WithEvents pb_cc As System.Windows.Forms.PictureBox
    Friend WithEvents pb_pc As System.Windows.Forms.PictureBox
    Friend WithEvents chk_pph As DevExpress.XtraEditors.CheckEdit
    Friend WithEvents chk_yo As DevExpress.XtraEditors.CheckEdit
    Friend WithEvents chk_cc As DevExpress.XtraEditors.CheckEdit
    Friend WithEvents chk_pc As DevExpress.XtraEditors.CheckEdit
    Friend WithEvents GroupControl12 As DevExpress.XtraEditors.GroupControl
    Friend WithEvents BTN_QA_ADD As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents lu_qa_estacion As DevExpress.XtraEditors.LookUpEdit
    Friend WithEvents LabelControl26 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents Panel4 As System.Windows.Forms.Panel
    Friend WithEvents LabelControl27 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents te_qagafetes As DevExpress.XtraEditors.TextEdit
    Friend WithEvents btn_sustituir As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents RegistrarPuntoDeCambioTemporalToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents Check_encinte As DevExpress.XtraEditors.CheckEdit
    Friend WithEvents lbl_encinte_lider As DevExpress.XtraEditors.LabelControl
    Friend WithEvents LabelControl28 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents gct_LiderInsercion As DevExpress.XtraEditors.GroupControl
    Friend WithEvents LabelControl30 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents te_iLider As System.Windows.Forms.TextBox
    Friend WithEvents LabelControl29 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents lbl_lider_insercion As DevExpress.XtraEditors.LabelControl
    Friend WithEvents LabelControl32 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents pnl_admin As System.Windows.Forms.Panel
    Friend WithEvents LabelControl31 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents te_clave_admin As DevExpress.XtraEditors.TextEdit
    Friend WithEvents lbl_turnAct As DevExpress.XtraEditors.LabelControl
    Friend WithEvents lbl_turnoActual As DevExpress.XtraEditors.LabelControl
    Friend WithEvents lbl_fechaTurno As DevExpress.XtraEditors.LabelControl
End Class
