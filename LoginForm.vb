Imports login_e_crud_usuario.Models

Partial Public Class LoginForm
    Inherits Form

    Public Sub New()
        InitializeComponent()
    End Sub

    Private Sub btnLogin_Click(sender As Object, e As EventArgs) Handles btnLogin.Click
        Dim usuario = txtUsuario.Text.Trim()
        Dim senha = txtSenha.Text.Trim()

        If String.IsNullOrEmpty(usuario) OrElse String.IsNullOrEmpty(senha) Then
            MessageBox.Show("Informe usuário e senha.", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Dim u As Models.User = Module1.AuthenticateUser(usuario, senha)
        If u Is Nothing Then
            MessageBox.Show("Usuário ou senha inválidos, ou usuário desativado.", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return
        End If

        If u.Tipo.ToLower() = "admin" Then
            Dim adminForm As New AdminForm(u)
            adminForm.Show()
            Me.Hide()
        Else
            Dim welcome As New WelcomeForm(u)
            welcome.Show()
            Me.Hide()
        End If
    End Sub

    Private Sub btnSair_Click(sender As Object, e As EventArgs) Handles btnSair.Click
        Application.Exit()
    End Sub
End Class
