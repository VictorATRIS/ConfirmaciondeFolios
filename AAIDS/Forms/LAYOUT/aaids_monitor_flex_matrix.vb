Public Class aaids_monitor_flex_matrix 
    Dim sql, _Cod_Linea_Sel, Codigo_Certif, TURNO As String
    Public NoEmpleado As Integer
    Public Estacion As String
    Sub New(ByVal Form_Abrir As String, ByVal Codigo As Int16, ByVal turno_act As Int16, ByVal lineasel As String)
        InitializeComponent() 'es necesario que lleve esta linea
        Estacion = Form_Abrir
        Codigo_Certif = Codigo
        TURNO = turno_act
        _Cod_Linea_Sel = lineasel
    End Sub

    Private Sub ConsultaMatriz()
        Try
            sql = "SP_AAIDS_FLEXIBILITY_MATRIX '" & _Cod_Linea_Sel & "','" & Codigo_Certif & "','" & TURNO & "'"
            Dim ds As DataSet
            ds = Consulta_Datos(sql, conexionERP)
            gc_Mat.DataSource = ds.Tables(0)

            gv_Mat.Columns("ORDEN").Visible = False
            gv_Mat.BestFitColumns()

 
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub ConsultaMatrizOperador()
        Try
            sql = "SP_AAIDS_RPT_MATRIZ_FLEXIBILIDAD_OPERADOR  '" & _Cod_Linea_Sel & "','" & NoEmpleado & "' "
            Dim ds As DataSet
            ds = Consulta_Datos(sql, conexionERP)
            gc_Mat.DataSource = ds.Tables(0)
             
            gv_Mat.BestFitColumns()


        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub aaids_monitor_flex_matrix_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Try

            lbl_Linea.Text = _Cod_Linea_Sel & " - " & _var_monitor_line_nm
            lbl_estacion.Text = Estacion.Trim
            If NoEmpleado > 0 Then
                ConsultaMatrizOperador()
            Else
                lbl_estacion.Text = Estacion
                If Codigo_Certif > 0 Then
                    ConsultaMatriz()
                Else
                    gc_Mat.Visible = False
                End If
            End If


        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub
     
    Private Sub gv_Mat_RowStyle(ByVal sender As System.Object, ByVal e As DevExpress.XtraGrid.Views.Grid.RowStyleEventArgs) Handles gv_Mat.RowStyle
        Try
            If gv_Mat.GetRowCellValue(e.RowHandle, "Linea").ToString.Trim = _Cod_Linea_Sel Then ' Asistio(GV_Attend.GetRowCellDisplayText(e.RowHandle, "No_Reloj")) <> "NA" Then
                e.Appearance.BackColor = Color.LightGreen

            End If
        Catch
            Cursor = Cursors.Default
        End Try
    End Sub
End Class