Imports login_e_crud_usuario.Models
Imports System.Data

Partial Public Class AdminForm
    Inherits Form

    Private _user As Models.User

    Public Sub New()
        InitializeComponent()
    End Sub

    Public Sub New(u As Models.User)
        Me.New()
        _user = u
        LoadUsers()
    End Sub

    Private Sub LoadUsers()
        Dim dt As DataTable = Module1.GetAllUsers()
        dgvUsers.DataSource = dt
        If dt.Columns.Contains("senha") Then
            dgvUsers.Columns("senha").Visible = False
        End If
    End Sub

    Private Function GetSelectedUserId() As Integer
        If dgvUsers.SelectedRows.Count = 0 Then Return 0
        Return Convert.ToInt32(dgvUsers.SelectedRows(0).Cells("id").Value)
    End Function

    Private Sub btnNovo_Click(sender As Object, e As EventArgs) Handles btnNovo.Click
        Dim edit As New UserEditForm()
        If edit.ShowDialog() = DialogResult.OK Then
            LoadUsers()
        End If
    End Sub

    Private Sub btnEditar_Click(sender As Object, e As EventArgs) Handles btnEditar.Click
        Dim id = GetSelectedUserId()
        If id = 0 Then
            MessageBox.Show("Selecione um usuário.", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If
        Dim edit As New UserEditForm(id)
        If edit.ShowDialog() = DialogResult.OK Then
            LoadUsers()
        End If
    End Sub

    Private Sub btnExcluir_Click(sender As Object, e As EventArgs) Handles btnExcluir.Click
        Dim id = GetSelectedUserId()
        If id = 0 Then
            MessageBox.Show("Selecione um usuário.", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If
        If MessageBox.Show("Confirma exclusão?", "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
            Module1.DeleteUser(id)
            LoadUsers()
        End If
    End Sub

    Private Sub btnAtivarDesativar_Click(sender As Object, e As EventArgs) Handles btnAtivarDesativar.Click
        Dim id = GetSelectedUserId()
        If id = 0 Then
            MessageBox.Show("Selecione um usuário.", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If
        Dim ativo = Convert.ToBoolean(dgvUsers.SelectedRows(0).Cells("ativo").Value)
        Module1.SetUserActiveStatus(id, Not ativo)
        LoadUsers()
    End Sub

    Private Sub btnLogout_Click(sender As Object, e As EventArgs) Handles btnLogout.Click
        Dim login As New LoginForm()
        login.Show()
        Me.Close()
    End Sub
End Class
