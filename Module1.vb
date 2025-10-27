Imports System.Data
Imports System.Data.SqlClient
Imports System.Net.Mail
Imports login_e_crud_usuario.Models

Module Module1

    'Public db As New ADODB.Connection 'Variável do Banco
    'Public rs As New ADODB.Recordset 'Variável da Tabela
    Public sql, diretorio, resp As String
    Public cont As Integer

    ' Public ReadOnly ConnectionString As String = "Data Source=MAQUINA_MONSTRA;Initial Catalog=projeto_login;User ID=anderson;Password=password;"
    ' Public ReadOnly ConnectionString As String = "Data Source=MAQUINA_MONSTRA;Initial Catalog=projeto_login;trusted_connection=yes;"
    Public ReadOnly ConnectionString As String = "Data Source=lab5-19;Initial Catalog=projeto_login;trusted_connection=yes;"


    ' Autentica usuário pelo banco. Retorna Nothing se inválido ou desativado.
    Public Function AuthenticateUser(usuario As String, senha As String) As Models.User
        Using cn As New SqlConnection(ConnectionString)
            Dim cmd As New SqlCommand("SELECT id, nome, usuario, tipo, ativo FROM usuarios WHERE usuario = @usuario AND senha = @senha", cn)
            cmd.Parameters.AddWithValue("@usuario", usuario)
            cmd.Parameters.AddWithValue("@senha", senha)
            cn.Open()
            Using rdr As SqlDataReader = cmd.ExecuteReader()
                If rdr.Read() Then
                    Dim ativo As Boolean = If(IsDBNull(rdr("ativo")), False, Convert.ToBoolean(rdr("ativo")))
                    If Not ativo Then
                        Return Nothing
                    End If
                    Dim u As New Models.User()
                    u.Id = Convert.ToInt32(rdr("id"))
                    u.Nome = Convert.ToString(rdr("nome"))
                    u.Usuario = Convert.ToString(rdr("usuario"))
                    u.Tipo = Convert.ToString(rdr("tipo"))
                    u.Ativo = ativo
                    Return u
                End If
            End Using
        End Using
        Return Nothing
    End Function

    ' Retorna todos os usuários em um DataTable
    Public Function GetAllUsers() As DataTable
        Dim dt As New DataTable()
        Using cn As New SqlConnection(ConnectionString)
            Dim sql As String = "SELECT id, nome, usuario, tipo, ativo FROM usuarios"
            Using da As New SqlDataAdapter(sql, cn)
                da.Fill(dt)
            End Using
        End Using
        Return dt
    End Function

    ' Retorna um usuário por id
    Public Function GetUserById(id As Integer) As DataRow
        Dim dt As New DataTable()
        Using cn As New SqlConnection(ConnectionString)
            Dim sql As String = "SELECT id, nome, usuario, senha, tipo, ativo FROM usuarios WHERE id=@id"
            Using cmd As New SqlCommand(sql, cn)
                cmd.Parameters.AddWithValue("@id", id)
                Using da As New SqlDataAdapter(cmd)
                    da.Fill(dt)
                End Using
            End Using
        End Using
        If dt.Rows.Count = 0 Then Return Nothing
        Return dt.Rows(0)
    End Function

    ' Adiciona um novo usuário
    Public Sub AddUser(nome As String, usuario As String, senha As String, tipo As String, ativo As Boolean)
        Using cn As New SqlConnection(ConnectionString)
            Dim sql As String = "INSERT INTO usuarios (nome, usuario, senha, tipo, ativo) VALUES (@nome,@usuario,@senha,@tipo,@ativo)"
            Using cmd As New SqlCommand(sql, cn)
                cmd.Parameters.AddWithValue("@nome", nome)
                cmd.Parameters.AddWithValue("@usuario", usuario)
                cmd.Parameters.AddWithValue("@senha", senha)
                cmd.Parameters.AddWithValue("@tipo", tipo)
                cmd.Parameters.AddWithValue("@ativo", ativo)
                cn.Open()
                cmd.ExecuteNonQuery()
            End Using
        End Using
    End Sub

    ' Atualiza um usuário existente
    Public Sub UpdateUser(id As Integer, nome As String, usuario As String, senha As String, tipo As String, ativo As Boolean)
        Using cn As New SqlConnection(ConnectionString)
            Dim sql As String
            If String.IsNullOrEmpty(senha) Then
                sql = "UPDATE usuarios SET nome=@nome, usuario=@usuario, tipo=@tipo, ativo=@ativo WHERE id=@id"
            Else
                sql = "UPDATE usuarios SET nome=@nome, usuario=@usuario, senha=@senha, tipo=@tipo, ativo=@ativo WHERE id=@id"
            End If
            Using cmd As New SqlCommand(sql, cn)
                cmd.Parameters.AddWithValue("@nome", nome)
                cmd.Parameters.AddWithValue("@usuario", usuario)
                If Not String.IsNullOrEmpty(senha) Then
                    cmd.Parameters.AddWithValue("@senha", senha)
                End If
                cmd.Parameters.AddWithValue("@tipo", tipo)
                cmd.Parameters.AddWithValue("@ativo", ativo)
                cmd.Parameters.AddWithValue("@id", id)
                cn.Open()
                cmd.ExecuteNonQuery()
            End Using
        End Using
    End Sub

    ' Exclui um usuário permanentemente
    Public Sub DeleteUser(id As Integer)
        Using cn As New SqlConnection(ConnectionString)
            Dim sql As String = "DELETE FROM usuarios WHERE id=@id"
            Using cmd As New SqlCommand(sql, cn)
                cmd.Parameters.AddWithValue("@id", id)
                cn.Open()
                cmd.ExecuteNonQuery()
            End Using
        End Using
    End Sub

    ' Ativa/Desativa usuário
    Public Sub SetUserActiveStatus(id As Integer, ativo As Boolean)
        Using cn As New SqlConnection(ConnectionString)
            Dim sql As String = "UPDATE usuarios SET ativo=@ativo WHERE id=@id"
            Using cmd As New SqlCommand(sql, cn)
                cmd.Parameters.AddWithValue("@ativo", ativo)
                cmd.Parameters.AddWithValue("@id", id)
                cn.Open()
                cmd.ExecuteNonQuery()
            End Using
        End Using
    End Sub

End Module