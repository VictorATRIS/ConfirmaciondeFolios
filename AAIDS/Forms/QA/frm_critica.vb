Public Class frm_critica 
    Dim sql As String
    Dim CUENTA As Int16
    Public _Estacion, _Turno, _TipoVisualizacion As String
    Dim rImg1, rImg2, rImg3, rImg4, rImg5 As String
    Dim rPC1, rPC2, rPC3, rPC4, rPC5 As String
    Dim IMGACTUAL As String
    Dim dsPC As DataSet
    Dim VisualesPC As Int16

    Private Sub ConsultaEstacion()
        Dim DS As DataSet
        Try
            sql = "select *   FROM ERP_AAIDS_STATIONS_QA_VISUAL where line_c = '" & _var_monitor_line & _
            "' and station = '" & _Estacion & "' and shift = '" & _Turno & "'"
            DS = Consulta_Datos(sql, conexionERP)
            If DS.Tables(0).Rows.Count > 0 Then
                If DS.Tables(0).Rows(0)("Yokoten").ToString = "1" Then
                    rImg1 = Application.StartupPath & "\Images\" & _Estacion & ".YOKOTEN.png"

                    tb_estacion.Text = _Estacion & "- YOKOTEN"
                    pbx.BackgroundImage = Image.FromFile(rImg1)
                
                End If
                If DS.Tables(0).Rows(0)("PPH").ToString = "1" Then
                    rImg2 = Application.StartupPath & "\Images\" & _Estacion & ".PPH.png"
                    If rImg1.Trim = "" Then
                      
                        CUENTA = _SegundosVisualesQA - 1
                    End If
                End If
                If DS.Tables(0).Rows(0)("C_Process").ToString = "1" Then
                    rImg3 = Application.StartupPath & "\Images\" & _Estacion & ".C_PROCESS.png"
                    If rImg1.Trim = "" And rImg2.Trim = "" Then
                        CUENTA = (_SegundosVisualesQA * 2) - 1
                    End If
                End If
                If DS.Tables(0).Rows(0)("C_Features").ToString = "1" Then
                    rImg4 = Application.StartupPath & "\Images\" & _Estacion & ".C_FEATURES.png"

                    If rImg1.Trim = "" And rImg2.Trim = "" And rImg3.Trim = "" Then
                        CUENTA = (_SegundosVisualesQA * 3) - 1
                    End If
                End If
                If DS.Tables(0).Rows(0)("WP064").ToString = "1" Then
                    rImg5 = Application.StartupPath & "\Images\" & _Estacion & ".WP064.png"
                    If rImg1.Trim = "" And rImg2.Trim = "" And rImg3.Trim = "" And rImg4.Trim = "" Then
                        pbx.BackgroundImage = Image.FromFile(rImg5)
                        tb_estacion.Text = _Estacion & " - 064 WP"
                        CUENTA = (_SegundosVisualesQA * 4) - 1
                    End If

                End If
                Timer1.Enabled = True
            Else
                Timer1.Enabled = False

                rImg1 = ""
                rImg2 = ""
                rImg3 = ""
                rImg4 = ""
                rImg5 = ""
                Close()
            End If
        Catch ex As Exception
            Throw New Exception(ex.Message)
        End Try
    End Sub

  

    Private Sub ConsultaPuntoCambio()

        Try
            sql = "select *   FROM [ERP_AAIDS_STATIONS_CHANGEPOINT_VISUAL] where line_c = '" & _var_monitor_line & _
            "' and station = '" & _Estacion & "' and shift = '" & _Turno & "'"
            dsPC = Consulta_Datos(sql, conexionERP)
            If dsPC.Tables(0).Rows.Count > 0 Then
                rPC1 = Application.StartupPath & "\Images\" & _Estacion & "." & dsPC.Tables(0).Rows(VisualesPC)("Feature") & ".png"
                pbx.BackgroundImage = Image.FromFile(rPC1)
                tb_estacion.Text = _Estacion & ": " & dsPC.Tables(0).Rows(VisualesPC)("Feature")
                VisualesPC += 1
                Timer2.Enabled = True
            Else
                Timer2.Enabled = False

                rPC1 = ""
                rPC2 = ""
                rPC3 = ""
                rPC4 = ""
                rPC5 = ""
                ' Close()
            End If
        Catch ex As Exception
            Throw New Exception(ex.Message)
        End Try
    End Sub

    Private Sub frm_critica_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        WindowState = FormWindowState.Maximized
        rImg1 = ""
        rImg2 = ""
        rImg3 = ""
        rImg4 = ""
        rImg5 = ""
        CUENTA = 1
        pbx.BackgroundImageLayout = ImageLayout.Zoom
        If _TipoVisualizacion = "Asistencia" Then
            ConsultaEstacion()
        Else
            Timer2.Interval = _SegundosVisualesQA * 1000
            VisualesPC = 0
            ConsultaPuntoCambio()
        End If

    End Sub

    Private Sub Timer1_Tick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Timer1.Tick
        If CUENTA < (_SegundosVisualesQA * 5) Then
            CUENTA += 1
            If CUENTA = (_SegundosVisualesQA * 1) Then
                If rImg2 <> "" Then
                    pbx.BackgroundImage = Image.FromFile(rImg2)
                    tb_estacion.Text = _Estacion & " - PPH"

                Else
                    CUENTA += (_SegundosVisualesQA * 1) - 1
                End If
            End If
            If CUENTA = (_SegundosVisualesQA * 2) Then
                If rImg3 <> "" Then
                    pbx.BackgroundImage = Image.FromFile(rImg3)
                    tb_estacion.Text = _Estacion & " - PROCESO CRITICO"

                Else
                    CUENTA += (_SegundosVisualesQA * 1) - 1
                End If
            End If
            If CUENTA = (_SegundosVisualesQA * 3) Then
                If rImg4 <> "" Then
                    pbx.BackgroundImage = Image.FromFile(rImg4)
                    tb_estacion.Text = _Estacion & " - CARACTERISTICAS CRITICAS"

                Else
                    CUENTA += (_SegundosVisualesQA * 1) - 1
                End If
            End If
            If CUENTA = (_SegundosVisualesQA * 4) Then
                If rImg5 <> "" Then
                    pbx.BackgroundImage = Image.FromFile(rImg5)
                    tb_estacion.Text = _Estacion & " - 064 WP"

                Else
                    CUENTA += (_SegundosVisualesQA * 1) - 1
                End If
            End If

        Else
            Timer1.Enabled = False
            Close()
        End If
    End Sub

    Private Sub frm_critica_FormClosed(ByVal sender As System.Object, ByVal e As System.Windows.Forms.FormClosedEventArgs) Handles MyBase.FormClosed
        Timer1.Enabled = False
        Timer2.Enabled = False
    End Sub

    Private Sub Timer2_Tick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Timer2.Tick
        If VisualesPC < dsPC.Tables(0).Rows.Count Then
            rPC1 = Application.StartupPath & "\Images\" & _Estacion & "." & dsPC.Tables(0).Rows(VisualesPC)("Feature") & ".png"
            tb_estacion.Text = _Estacion & ": " & dsPC.Tables(0).Rows(VisualesPC)("Feature")
            pbx.BackgroundImage = Image.FromFile(rPC1)
            VisualesPC += 1
        Else
            Timer2.Enabled = False

            ConsultaEstacion()
        End If
    End Sub
End Class