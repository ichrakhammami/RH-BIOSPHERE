Imports Npgsql

Public Class FrmNouveauCandidat

    Private Sub FrmNouveauCandidat_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        InitialiserComboBox()
    End Sub

    Private Sub InitialiserComboBox()
        CmbPoste.Items.AddRange({
            "Technicien biomédical",
            "Responsable commerciale",
            "Comptable",
            "Assistante RH",
            "Ingénieur maintenance",
            "Responsable marketing"
        })
        CmbPoste.SelectedIndex = 0

        CmbNiveauEtude.Items.AddRange({
            "Bac", "Licence", "Master", "Doctorat", "Autre"
        })
        CmbNiveauEtude.SelectedIndex = 0

        CmbStatut.Items.AddRange({
            "Reçu", "Présélectionné", "Entretien", "Retenu", "Refusé"
        })
        CmbStatut.SelectedIndex = 0
    End Sub

    ' ============================================================
    ' ENREGISTRER
    ' ============================================================
    Private Sub BtnEnregistrer_Click(sender As Object, e As EventArgs) Handles BtnEnregistrer.Click

        If TxtNom.Text.Trim() = "" Then
            MessageBox.Show("Nom obligatoire")
            TxtNom.Focus()
            Return
        End If

        If TxtPrenom.Text.Trim() = "" Then
            MessageBox.Show("Prénom obligatoire")
            TxtPrenom.Focus()
            Return
        End If

        ' ✅ Date depuis TextBox
        Dim dateNaissance As Object = DBNull.Value

        If TxtDateNaissance.Text.Trim() <> "" Then
            Dim d As Date
            If Date.TryParse(TxtDateNaissance.Text.Trim(), d) Then
                dateNaissance = d
            Else
                MessageBox.Show("Date invalide (JJ/MM/AAAA)")
                Return
            End If
        End If

        Try
            Using conn As NpgsqlConnection = ConnexionBD.GetConnection()

                Dim sql As String =
                "INSERT INTO Candidat 
                (nom, prenom, email, telephone, date_naissance,
                 cin, niveau_etude, experience_annees,
                 competences, poste_vise, statut,
                 commentaire_rh, date_candidature)
                VALUES
                (@nom, @prenom, @email, @tel, @datenais,
                 @cin, @niveau, @exp,
                 @comp, @poste, @statut,
                 @commentaire, CURRENT_DATE)"

                Dim cmd As New NpgsqlCommand(sql, conn)

                cmd.Parameters.AddWithValue("@nom", TxtNom.Text.Trim())
                cmd.Parameters.AddWithValue("@prenom", TxtPrenom.Text.Trim())
                cmd.Parameters.AddWithValue("@email",
                    If(TxtEmail.Text = "", DBNull.Value, TxtEmail.Text))
                cmd.Parameters.AddWithValue("@tel",
                    If(TxtTelephone.Text = "", DBNull.Value, TxtTelephone.Text))
                cmd.Parameters.AddWithValue("@datenais", dateNaissance)
                cmd.Parameters.AddWithValue("@cin",
                    If(TxtCin.Text = "", DBNull.Value, TxtCin.Text))
                cmd.Parameters.AddWithValue("@niveau", CmbNiveauEtude.Text)
                cmd.Parameters.AddWithValue("@exp", CInt(NumExperience.Value))
                cmd.Parameters.AddWithValue("@comp",
                    If(TxtCompetences.Text = "", DBNull.Value, TxtCompetences.Text))
                cmd.Parameters.AddWithValue("@poste", CmbPoste.Text)
                cmd.Parameters.AddWithValue("@statut", CmbStatut.Text)
                cmd.Parameters.AddWithValue("@commentaire",
                    If(TxtCommentaire.Text = "", DBNull.Value, TxtCommentaire.Text))

                cmd.ExecuteNonQuery()
            End Using

            MessageBox.Show("✔ Candidat ajouté avec succès")

            Me.DialogResult = DialogResult.OK
            Me.Close()

        Catch ex As Exception
            MessageBox.Show("Erreur : " & ex.Message)
        End Try
    End Sub

    ' ============================================================
    ' ANNULER
    ' ============================================================
    Private Sub BtnAnnuler_Click(sender As Object, e As EventArgs) Handles BtnAnnuler.Click
        Me.Close()
    End Sub

End Class