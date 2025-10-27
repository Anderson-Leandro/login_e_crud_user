Imports login_e_crud_usuario.Models

Partial Public Class UserEditForm
    Inherits Form

    Private _userId As Integer = 0

    Public Sub New()
        InitializeComponent()
        _userId = 0
    End Sub

    Public Sub New(id As Integer)
        InitializeComponent()
        _userId = id
        If _userId > 0 Then
            LoadUser()
            Me.Text = "Editar Usuário"
        Else
            Me.Text = "Novo Usuário"
        End If
    End Sub

    Private Sub LoadUser()
        Dim row = Module1.GetUserById(_userId)
        If row Is Nothing Then Return
        txtNome.Text = Convert.ToString(row("nome"))
        txtUsuario.Text = Convert.ToString(row("usuario"))
        cmbTipo.SelectedItem = Convert.ToString(row("tipo"))
        checkAtivo.Checked = Convert.ToBoolean(row("ativo"))
    End Sub

    Private Sub btnSalvar_Click(sender As Object, e As EventArgs) Handles btnSalvar.Click
        Dim nome = txtNome.Text.Trim()
        Dim usuario = txtUsuario.Text.Trim()
        Dim senha = txtSenha.Text.Trim()
        Dim tipo = cmbTipo.Text
        Dim ativo = checkAtivo.Checked

        If String.IsNullOrEmpty(nome) OrElse String.IsNullOrEmpty(usuario) OrElse (_userId = 0 And String.IsNullOrEmpty(senha)) OrElse String.IsNullOrEmpty(tipo) Then
            MessageBox.Show("Preencha os campos obrigatórios.", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        If _userId = 0 Then
            Module1.AddUser(nome, usuario, senha, tipo, ativo)
        Else
            Module1.UpdateUser(_userId, nome, usuario, If(String.IsNullOrEmpty(senha), "", senha), tipo, ativo)
        End If

        Me.DialogResult = DialogResult.OK
        Me.Close()
    End Sub

    Private Sub btnCancelar_Click(sender As Object, e As EventArgs) Handles btnCancelar.Click
        Me.DialogResult = DialogResult.Cancel
        Me.Close()
    End Sub

    Private Sub UserEditForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub
End Class
