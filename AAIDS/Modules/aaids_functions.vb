Imports System
Imports System.Data
Imports System.Data.SqlClient
Imports System.Data.SqlTypes
Imports System.Security.Cryptography
Imports System.Text


Module erp_functions
    Dim conn As New SqlConnection()

    'Funcion que carga los datos obtenidos en un combobox
    Public Sub Carga_Combo(ByVal combo As ComboBox, ByVal strSQL As String, ByVal strCONN As String)
        Try
            Dim adapter As New SqlDataAdapter
            Dim ds As New DataSet

            conn.ConnectionString = strCONN
            adapter.SelectCommand = New SqlCommand(strSQL, conn)
            adapter.Fill(ds)
            ds.Tables(0).TableName = "CargaCombo"
            combo.DisplayMember = ds.Tables(0).Columns(0).ColumnName.ToString
            combo.DataSource = ds.Tables(0)
        Catch ex As Exception
            Throw New Exception(ex.Message)
        Finally
            If conn.State = ConnectionState.Open Then
                conn.Close()
            End If
            SqlConnection.ClearAllPools()

        End Try
    End Sub

    Public Sub Carga_ComboDX(ByVal combo As DevExpress.XtraEditors.ComboBoxEdit, ByVal strSQL As String, ByVal strCONN As String)
        Try
            Dim adapter As New SqlDataAdapter
            Dim ds As New DataSet

            conn.ConnectionString = strCONN
            adapter.SelectCommand = New SqlCommand(strSQL, conn)
            adapter.Fill(ds)
            ds.Tables(0).TableName = "CargaCombo"
            For i = 0 To ds.Tables(0).Rows.Count - 1
                combo.Properties.Items.Add(ds.Tables(0).Rows(i)(0))
            Next i

        Catch ex As Exception
            Throw New Exception(ex.Message)
        Finally
            If conn.State = ConnectionState.Open Then
                conn.Close()
            End If
            SqlConnection.ClearAllPools()

        End Try
    End Sub

    Public Function Desencriptar(ByVal Input As String, ByVal LlaveDes As String) As String

        Dim IV() As Byte = ASCIIEncoding.ASCII.GetBytes(LlaveDes) 'La clave debe ser de 8 caracteres
        Dim EncryptionKey() As Byte = Convert.FromBase64String("rpaSPvIvVLlrcmtzPU9/c67Gkj7yL1S5") 'No se puede alterar la cantidad de caracteres pero si la clave
        Dim buffer() As Byte = Convert.FromBase64String(Input)
        Dim des As TripleDESCryptoServiceProvider = New TripleDESCryptoServiceProvider
        des.Key = EncryptionKey
        des.IV = IV
        Return Encoding.UTF8.GetString(des.CreateDecryptor().TransformFinalBlock(buffer, 0, buffer.Length()))

    End Function

    Public Function DesencriptaCadenaConexion(ByVal CadenaOriginal As String) As String
        Dim CadenaNueva, Usuario, Passwrd, usrEncript, pwdEncript As String
        Try

            usrEncript = CadenaOriginal.Substring(CadenaOriginal.IndexOf("User ID") + 8)
            usrEncript = usrEncript.Split(";")(0)
            Usuario = Desencriptar(usrEncript, "usuario0")

            pwdEncript = CadenaOriginal.Substring(CadenaOriginal.IndexOf("Password") + 9)
            pwdEncript = pwdEncript.Split(";")(0)
            CadenaOriginal = CadenaOriginal.Replace(usrEncript, Usuario)

            If pwdEncript <> "" Then
                Passwrd = Desencriptar(pwdEncript, "contrase")
                CadenaNueva = CadenaOriginal.Replace(pwdEncript, Passwrd)
            Else
                CadenaNueva = CadenaOriginal
            End If
            Return CadenaNueva
        Catch ex As Exception
            Throw New Exception(ex.Message)
        End Try
    End Function

    'Funcion que carga los datos obtenidos en un datagrid
    Public Sub Carga_Grid(ByVal grid As DataGridView, ByVal strSQL As String, ByVal strCONN As String)
        Try
            Dim adapter As New SqlDataAdapter
            Dim ds As New DataSet

            conn.ConnectionString = strCONN
            adapter.SelectCommand = New SqlCommand(strSQL, conn)
            adapter.Fill(ds)
            ds.Tables(0).TableName = "CargaGrid"
            grid.DataSource = ds.Tables(0)
        Catch ex As Exception
            Throw New Exception(ex.Message)
        Finally
            If conn.State = ConnectionState.Open Then
                conn.Close()
            End If
            SqlConnection.ClearAllPools()

        End Try
    End Sub

    'Funcion que ejecuta una instruccion SQL como un insert, un delete, un update...etc
    Public Sub Executa_Query(ByVal strSQL As String, ByVal strCONN As String)
        Try
            Dim comm As New SqlCommand

            conn.ConnectionString = strCONN
            comm.CommandText = strSQL
            comm.CommandType = CommandType.Text
            comm.Connection = conn
            conn.Open()
            comm.ExecuteNonQuery()
            conn.Close()
        Catch ex As Exception
            Throw New Exception(ex.Message)
        Finally
            If conn.State = ConnectionState.Open Then
                conn.Close()
            End If
            SqlConnection.ClearAllPools()

        End Try
    End Sub

    Public Function NumeroAMes(ByVal NoM As Int16) As String
        Dim MesSelec As String
        Try
            Select Case NoM
                Case 1
                    MesSelec = "Enero"
                Case 2
                    MesSelec = "Febrero"
                Case 3
                    MesSelec = "Marzo"
                Case 4
                    MesSelec = "Abril"
                Case 5
                    MesSelec = "Mayo"
                Case 6
                    MesSelec = "Junio"
                Case 7
                    MesSelec = "Julio"
                Case 8
                    MesSelec = "Agosto"
                Case 9
                    MesSelec = "Septiembre"
                Case 10
                    MesSelec = "Octubre"
                Case 11
                    MesSelec = "Noviembre"
                Case 12
                    MesSelec = "Diciembre"
            End Select
            Return MesSelec
        Catch ex As Exception
            Throw New Exception(ex.Message)

        End Try
    End Function

    'Funcion que valida si un dato existe o no en la base de datos
    Public Function Existe_Dato(ByVal strSQL As String, ByVal strCONN As String) As Boolean
        Try
            Dim comm As New SqlCommand
            Dim dr As SqlDataReader

            conn.ConnectionString = strCONN
            comm.CommandText = strSQL
            comm.CommandType = CommandType.Text
            comm.Connection = conn
            conn.Open()
            dr = comm.ExecuteReader()
            If dr.HasRows() Then
                Existe_Dato = True
            Else
                Existe_Dato = False
            End If
            dr.Close()
            conn.Close()
        Catch ex As Exception
            Throw New Exception(ex.Message)
        Finally
            If conn.State = ConnectionState.Open Then
                conn.Close()
            End If
            SqlConnection.ClearAllPools()

        End Try
    End Function

    Public Function Consulta_Dato(ByVal strSQL As String, ByVal strCONN As String) As String
        Try
            Dim comm As New SqlCommand
            Dim dr As SqlDataReader

            conn.ConnectionString = strCONN
            comm.CommandText = strSQL
            comm.CommandType = CommandType.Text
            comm.CommandTimeout = 300
            comm.Connection = conn
            conn.Open()
            dr = comm.ExecuteReader
            If dr.Read Then
                Consulta_Dato = dr(0).ToString.Trim
            Else
                Consulta_Dato = ""
            End If
            dr.Close()
            conn.Close()
        Catch ex As Exception
            Throw New Exception(ex.Message)
        Finally
            If conn.State = ConnectionState.Open Then
                conn.Close()
            End If
            SqlConnection.ClearAllPools()

        End Try
    End Function

    'Funcion que en base a una consulta te regresa un dataset con todos los datos obtenidos
    Public Function Consulta_Datos(ByVal strSQL As String, ByVal strCONN As String) As DataSet        
        Try
            Dim adapter As New SqlDataAdapter
            Dim ds As New DataSet

            conn.ConnectionString = strCONN
            adapter.SelectCommand = New SqlCommand(strSQL, conn)
            adapter.SelectCommand.CommandTimeout = 300
            adapter.Fill(ds)
            ds.Tables(0).TableName = "Consulta"
            Consulta_Datos = ds
        Catch ex As Exception
            Throw New Exception(ex.Message)
        Finally
            If conn.State = ConnectionState.Open Then
                conn.Close()
            End If
            SqlConnection.ClearAllPools()
        End Try
    End Function

    Public Sub ValidateEmailAddress(ByVal txt As String)

        If txt.Length = 0 Then
            Throw New Exception("Email address is a required field")
        Else

            If txt.IndexOf(".") = -1 Or txt.IndexOf("@") = -1 Then
                Throw New Exception("E-mail address must be valid e-mail " & _
                    "address format." & ControlChars.Cr & "For example " & _
                    "'someone@microsoft.com'")
            End If
        End If
    End Sub
    Public Function Valida_Acceso_Usr(ByVal Group As String, ByVal Form As String, ByVal Tipo_Movimiento As String, ByVal strCONN As String) As Boolean
        Try
            If Group = "1" Then
                Valida_Acceso_Usr = True
                Exit Function
            Else
                Dim comm As New SqlCommand
                Dim dr As SqlDataReader

                conn.ConnectionString = strCONN
                comm.CommandText = "Select * From ERP_ADM_ACCESS WHERE GRP_ID = '" & Group & "' AND FRM_ID = '" & Form & "' AND FRM_AX = '" & Tipo_Movimiento & "'"
                comm.CommandType = CommandType.Text
                comm.Connection = conn
                conn.Open()
                dr = comm.ExecuteReader()
                If dr.HasRows() Then
                    Valida_Acceso_Usr = True
                Else
                    Valida_Acceso_Usr = False
                End If
                dr.Close()
                conn.Close()
            End If
        Catch ex As Exception
            Throw New Exception(ex.Message)
        Finally
            If conn.State = ConnectionState.Open Then
                conn.Close()
            End If
            SqlConnection.ClearAllPools()
        End Try
    End Function

    Public Function DeterminaTurno() As String
        Dim turno_aux As String
        sql = "select case when getdate() between convert(char(15), getdate(), 101) + ' 07:00' and convert(char(15), getdate(), 101) + '16:59' then 1 else 2 end"
        turno_aux = Consulta_Dato(sql, conexionERP)
        If turno_aux = "2" Then
            'NO ES PARA EL TURNO FISICO, ES PARA SABER SI ADELANTA O ATRASA EL  DIA EN LOS REPORTES
            sql = "select case when getdate() between convert(char(15), getdate(), 101) + ' 00:00' and convert(char(15), getdate(), 101) + ' 06:49' then 3 else 2 end"
            turno_aux = Consulta_Dato(sql, conexionERP)
        End If
        DeterminaTurno = turno_aux
        'turno = 1
    End Function
 

    Public Function Determina_Turno_IM() As String
        Try
            Dim turno_aux As String
            sql = "select case when getdate() between convert(char(15), getdate(), 101) + ' 06:30' and convert(char(15), getdate(), 101) + '16:30' then 1 else 2 end"
            turno_aux = Consulta_Dato(sql, conexionERP)
            Return turno_aux
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Function

    Public Function Consulta_Foto(ByVal strSQL As String, ByVal strCONN As String) As Byte()
        Dim comm As New SqlCommand
        Dim dr As SqlDataReader

        Try
            If conn.State = ConnectionState.Open Then
                conn.Close()
            End If
            conn.ConnectionString = strCONN
            comm.CommandText = strSQL
            comm.CommandType = CommandType.Text
            comm.Connection = conn
            conn.Open()
            dr = comm.ExecuteReader
            If dr.Read Then
                Consulta_Foto = dr(0)
            Else
                Consulta_Foto = Nothing
            End If
            dr.Close()
            conn.Close()
        Catch ex As Exception
            Throw New Exception(ex.Message)
        Finally
            If conn.State = ConnectionState.Open Then
                conn.Close()
            End If
        End Try
    End Function

End Module
