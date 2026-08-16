Imports Npgsql

Public Class frm_ajout_emp

    Private Sub frm_ajout_emp_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        CmbSexe.Items.AddRange({"Homme", "Femme"})
        CmbTypeContrat.Items.AddRange({"CDI", "CDD", "Stage", "Freelance"})
        CmbStatut.Items.AddRange({"Actif", "Inactif", "Essai"})
        CmbStatut.SelectedIndex = 0
        Txtsolde.Text = "30"
        ChargerResponsables()
        GenererMatricule()

        ComboBox1.Items.Clear()
        ComboBox1.Items.AddRange({
            "Technique",
            "Commercial",
            "Finance",
            "Ressources Humaines",
            "Marketing",
            "Informatique",
            "Direction"
        })
        ComboBox1.SelectedIndex = -1
    End Sub

    Private Sub ChargerResponsables()
        Try
            Using conn = ConnexionBD.GetConnection()
                Dim cmd As New NpgsqlCommand(
                    "SELECT r.id_responsable,
                            u.nom || ' ' || u.prenom AS nom_complet
                     FROM ResponsableRH r
                     JOIN Utilisateur u ON r.id_utilisateur = u.id_utilisateur", conn)
                Dim da As New NpgsqlDataAdapter(cmd)
                Dim dt As New DataTable()
                da.Fill(dt)
                CmbResposable.DataSource = dt
                CmbResposable.DisplayMember = "nom_complet"
                CmbResposable.ValueMember = "id_responsable"
            End Using
        Catch ex As Exception
            MessageBox.Show("Erreur responsables : " & ex.Message)
        End Try
    End Sub

    Private Sub GenererMatricule()
        Try
            Using conn = ConnexionBD.GetConnection()
                Dim cmd As New NpgsqlCommand(
                    "SELECT 'EMP-' || LPAD((COUNT(*)+1)::TEXT, 3, '0') FROM Employe", conn)
                TextBox12.Text = cmd.ExecuteScalar().ToString()
            End Using
        Catch ex As Exception
            TextBox12.Text = "EMP-001"
        End Try
    End Sub

    ' ============================================================
    ' BOUTON — Enregistrer
    ' ============================================================
    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        ' Validations
        If String.IsNullOrEmpty(TxtNom.Text.Trim()) Then
            MessageBox.Show("Le nom est obligatoire.", "Champ requis",
                MessageBoxButtons.OK, MessageBoxIcon.Warning)
            TxtNom.Focus() : Exit Sub
        End If

        If String.IsNullOrEmpty(TxtPrenom.Text.Trim()) Then
            MessageBox.Show("Le prénom est obligatoire.", "Champ requis",
                MessageBoxButtons.OK, MessageBoxIcon.Warning)
            TxtPrenom.Focus() : Exit Sub
        End If

        If String.IsNullOrEmpty(TxtPoste.Text.Trim()) Then
            MessageBox.Show("Le poste est obligatoire.", "Champ requis",
                MessageBoxButtons.OK, MessageBoxIcon.Warning)
            TxtPoste.Focus() : Exit Sub
        End If

        If ComboBox1.SelectedIndex < 0 Then
            MessageBox.Show("Le département est obligatoire.", "Champ requis",
                MessageBoxButtons.OK, MessageBoxIcon.Warning)
            ComboBox1.Focus() : Exit Sub
        End If

        Try
            Dim salaire As Double = 0
            Double.TryParse(TxtSalaire.Text.Replace(",", "."), salaire)

            Dim email = If(String.IsNullOrEmpty(txtEmail.Text.Trim()),
                TxtPrenom.Text.ToLower() & "." & TxtNom.Text.ToLower() & "@biosphere.tn",
                txtEmail.Text.Trim())

            Using conn = ConnexionBD.GetConnection()
                ' 1 — Créer Utilisateur
                Dim cmdU As New NpgsqlCommand(
                    "INSERT INTO Utilisateur
                     (nom, prenom, email, mot_de_passe, telephone, adresse, role)
                     VALUES (@nom, @prenom, @email, @mdp, @tel, @adr, 'Employe')
                     RETURNING id_utilisateur", conn)
                cmdU.Parameters.AddWithValue("@nom", TxtNom.Text.Trim())
                cmdU.Parameters.AddWithValue("@prenom", TxtPrenom.Text.Trim())
                cmdU.Parameters.AddWithValue("@email", email)
                cmdU.Parameters.AddWithValue("@mdp", "a665a45920422f9d417e4867efdc4fb8a04a1f3fff1fa07e998e86f7f7a27ae3")
                cmdU.Parameters.AddWithValue("@tel",
                    If(String.IsNullOrEmpty(txtTelephone.Text), DBNull.Value, txtTelephone.Text.Trim()))
                cmdU.Parameters.AddWithValue("@adr",
                    If(String.IsNullOrEmpty(txtAdresse.Text), DBNull.Value, txtAdresse.Text.Trim()))
                Dim idUser = CInt(cmdU.ExecuteScalar())

                ' 2 — Créer Employé
                Dim cmdE As New NpgsqlCommand(
                    "INSERT INTO Employe
                     (matricule, date_naissance, cin, date_embauche,
                      poste, departement, salaire_base, statut,
                      solde_conge, id_utilisateur)
                     VALUES (@mat, @dn, @cin, @emb,
                             @poste, @dept, @sal, @statut,
                             @solde, @uid)", conn)
                cmdE.Parameters.AddWithValue("@mat", TextBox12.Text.Trim())
                cmdE.Parameters.AddWithValue("@dn", DtpNaissance.Value.Date)
                cmdE.Parameters.AddWithValue("@cin",
                    If(String.IsNullOrEmpty(TxtCIN.Text), DBNull.Value, TxtCIN.Text.Trim()))
                cmdE.Parameters.AddWithValue("@emb", DtpEmbauche.Value.Date)
                cmdE.Parameters.AddWithValue("@poste", TxtPoste.Text.Trim())
                cmdE.Parameters.AddWithValue("@dept", ComboBox1.SelectedItem.ToString())
                cmdE.Parameters.AddWithValue("@sal", salaire)
                cmdE.Parameters.AddWithValue("@statut", CmbStatut.SelectedItem?.ToString())
                cmdE.Parameters.AddWithValue("@solde",
                    If(String.IsNullOrEmpty(Txtsolde.Text), 30, CDbl(Txtsolde.Text)))
                cmdE.Parameters.AddWithValue("@uid", idUser)
                cmdE.ExecuteNonQuery()
            End Using

            MessageBox.Show("✔ Employé ajouté avec succès !" & vbCrLf &
                            "Email de connexion : " & email & vbCrLf &
                            "Mot de passe par défaut : Admin123",
                "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Me.DialogResult = DialogResult.OK
            Me.Close()

        Catch ex As Exception
            MessageBox.Show("Erreur : " & ex.Message, "Erreur",
                MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' ============================================================
    ' BOUTON — Réinitialiser
    ' ============================================================
    Private Sub Button6_Click(sender As Object, e As EventArgs) Handles Button6.Click
        TxtNom.Clear()
        TxtPrenom.Clear()
        TxtCIN.Clear()
        txtEmail.Clear()
        txtTelephone.Clear()
        txtAdresse.Clear()
        TxtSalaire.Clear()
        TxtPoste.Clear()
        ComboBox1.SelectedIndex = -1
        DtpNaissance.Value = DateTime.Now
        DtpEmbauche.Value = DateTime.Now
        CmbSexe.SelectedIndex = -1
        CmbTypeContrat.SelectedIndex = -1
        CmbStatut.SelectedIndex = 0
        Txtsolde.Text = "30"
        GenererMatricule()
    End Sub

    ' ============================================================
    ' BOUTON — Annuler
    ' ============================================================
    Private Sub Button7_Click(sender As Object, e As EventArgs) Handles Button7.Click
        Me.Close()
    End Sub

End Class