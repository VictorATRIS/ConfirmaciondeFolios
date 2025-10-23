Public Class aaids_defects_detail
    Dim _turno As String

    Private Sub aaids_defects_detail_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Dim no_linea As String
        Try
            DeterminaTurno()
            no_linea = ConsultaLinea()
            CargaDefectos(no_linea)
        Catch ex As Exception
            MessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Public Function ConsultaLinea() As String
        sql = String.Format("select rtrim(ltrim(line_c)) from line_mst where line_nm = '{0}'", _var_defects_detail_line)
        ConsultaLinea = Consulta_Dato(sql, conexionGACS)
    End Function

    Public Sub CargaDefectos(ByVal linea As String)
        Dim ds As New DataSet
        Dim RepositoryItemPictureEdit1 As New DevExpress.XtraEditors.Repository.RepositoryItemPictureEdit
        sql = String.Format("SP_AAIDS_DEFECTS_DETAIL '{0}','{1}','{2}'", linea, _var_defects_date_ini, _var_defects_date_fin)
        ds = Consulta_Datos(sql, conexionERP)
        GridControl1.DataSource = ds.Tables(0)
        GridView1.Columns(10).Width = 70
        RepositoryItemPictureEdit1.SizeMode = DevExpress.XtraEditors.Controls.PictureSizeMode.Stretch
        GridView1.Columns(10).ColumnEdit = RepositoryItemPictureEdit1
    End Sub

    Public Sub DeterminaTurno()
        sql = "select case when getdate() between convert(char(15), getdate(), 101) + ' 06:00' and convert(char(15), getdate(), 101) + '16:30' then 1 else 2 end"
        _turno = Consulta_Dato(sql, conexionERP)

    End Sub
End Class