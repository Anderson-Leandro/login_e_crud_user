Imports login_e_crud_usuario.Models

Partial Public Class WelcomeForm
    Inherits Form

    Private _user As Models.User

    Public Sub New()
        InitializeComponent()
    End Sub

    Public Sub New(u As Models.User)
        Me.New()
        _user = u
        lblBemVindo.Text = $"Bem Vindo, {_user.Nome}"
    End Sub

    Private Sub btnLogout_Click(sender As Object, e As EventArgs) Handles btnLogout.Click
        Dim login As New LoginForm()
        login.Show()
        Me.Close()
    End Sub
End Class
