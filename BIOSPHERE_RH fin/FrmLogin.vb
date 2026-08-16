Imports Npgsql

Public Class FrmLogin

    Private Sub FrmLogin_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        txtIdentifiant.Text = ""
        TextBox2.Text = ""
        TextBox2.PasswordChar = "*"c
        txtIdentifiant.Focus()
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Dim email As String = txtIdentifiant.Text.Trim()
        Dim motDePasse As String = TextBox2.Text.Trim()

        If email = "" OrElse motDePasse = "" Then
            MessageBox.Show("Veuillez remplir tous les champs.",
                        "Champs manquants",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning)
            Return
        End If

        Dim hash As String = Utilitaires.HashSHA256(motDePasse)

        Try
            Using conn = ConnexionBD.GetConnection()
                Dim sql = "SELECT * FROM sp_Authentifier(@email, @mdp)"
                Using cmd As New NpgsqlCommand(sql, conn)
                    cmd.Parameters.AddWithValue("@email", email)
                    cmd.Parameters.AddWithValue("@mdp", hash)

                    Using reader = cmd.ExecuteReader()
                        If reader.Read() Then
                            Session.IdUtilisateur = reader.GetInt32(reader.GetOrdinal("id_utilisateur"))
                            Session.Nom = reader.GetString(reader.GetOrdinal("nom"))
                            Session.Prenom = reader.GetString(reader.GetOrdinal("prenom"))
                            Session.Email = reader.GetString(reader.GetOrdinal("email"))
                            Session.Role = reader.GetString(reader.GetOrdinal("role"))

                            If Not reader.IsDBNull(reader.GetOrdinal("id_employe")) Then
                                Session.IdEmploye = reader.GetInt32(reader.GetOrdinal("id_employe"))
                            Else
                                Session.IdEmploye = 0
                            End If

                            If Not reader.IsDBNull(reader.GetOrdinal("matricule")) Then
                                Session.Matricule = reader.GetString(reader.GetOrdinal("matricule"))
                            Else
                                Session.Matricule = ""
                            End If

                            If Not reader.IsDBNull(reader.GetOrdinal("id_responsable")) Then
                                Session.IdResponsable = reader.GetInt32(reader.GetOrdinal("id_responsable"))
                            Else
                                Session.IdResponsable = 0
                            End If

                            Me.Hide()
                            Dim dashboard As New FrmDashboard()
                            dashboard.Show()
                        Else
                            MessageBox.Show("Email ou mot de passe incorrect.",
                                        "Connexion refusée",
                                        MessageBoxButtons.OK,
                                        MessageBoxIcon.Error)
                            TextBox2.Clear()
                            TextBox2.Focus()
                        End If
                    End Using
                End Using
            End Using

        Catch ex As Exception
            MessageBox.Show("Erreur : " & ex.Message,
                        "Erreur",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error)
        End Try
    End Sub

    ' Touche Entrée = Se connecter
    Private Sub TextBox2_KeyDown(sender As Object, e As KeyEventArgs) Handles TextBox2.KeyDown
        If e.KeyCode = Keys.Enter Then Button1_Click(sender, e)
    End Sub

    Private Sub txtIdentifiant_TextChanged(sender As Object, e As EventArgs) Handles txtIdentifiant.TextChanged
    End Sub

    Private Sub TextBox2_TextChanged(sender As Object, e As EventArgs) Handles TextBox2.TextChanged
    End Sub

End Class