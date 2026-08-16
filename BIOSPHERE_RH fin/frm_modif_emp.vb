Imports Npgsql

Public Class frm_modif_emp

    Private _idEmploye As Integer

    Public Sub New(idEmploye As Integer)
        InitializeComponent()
        _idEmploye = idEmploye
    End Sub

    Private Sub frm_modif_emp_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        CmbSexe.Items.AddRange({"Homme", "Femme"})
        CmbTypeContrat.Items.AddRange({"CDI", "CDD", "Stage", "Freelance"})
        CmbStatut.Items.AddRange({"Actif", "Inactif", "Essai"})

        ' ← Initialiser ComboBox Département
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

        ChargerResponsables()
        ChargerDonnees()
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

    Private Sub ChargerDonnees()
        Try
            Using conn = ConnexionBD.GetConnection()
                Dim cmd As New NpgsqlCommand(
                    "SELECT u.nom, u.prenom, u.email, u.telephone, u.adresse,
                            e.matricule, e.date_naissance, e.cin,
                            e.date_embauche, e.poste, e.departement,
                            e.salaire_base, e.statut, e.solde_conge
                     FROM Employe e
                     JOIN Utilisateur u ON e.id_utilisateur = u.id_utilisateur
                     WHERE e.id_employe = @id", conn)
                cmd.Parameters.AddWithValue("@id", _idEmploye)

                Using reader = cmd.ExecuteReader()
                    If reader.Read() Then
                        TxtNom.Text = reader("nom").ToString()
                        TxtPrenom.Text = reader("prenom").ToString()
                        txtEmail.Text = reader("email").ToString()
                        txtTelephone.Text = If(IsDBNull(reader("telephone")), "", reader("telephone").ToString())
                        txtAdresse.Text = If(IsDBNull(reader("adresse")), "", reader("adresse").ToString())
                        TextBox12.Text = reader("matricule").ToString()
                        TxtPoste.Text = reader("poste").ToString()
                        TxtSalaire.Text = reader("salaire_base").ToString()
                        Txtsolde.Text = reader("solde_conge").ToString()
                        TxtCIN.Text = If(IsDBNull(reader("cin")), "", reader("cin").ToString())

                        ' ← Sélectionner le département dans le ComboBox
                        Dim dept = reader("departement").ToString()
                        Dim idx = ComboBox1.Items.IndexOf(dept)
                        ComboBox1.SelectedIndex = If(idx >= 0, idx, -1)

                        If Not IsDBNull(reader("date_naissance")) Then
                            DtpNaissance.Value = DateTime.Parse(reader("date_naissance").ToString())
                        End If
                        DtpEmbauche.Value = DateTime.Parse(reader("date_embauche").ToString())
                        CmbStatut.SelectedItem = reader("statut").ToString()
                    End If
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Erreur chargement : " & ex.Message)
        End Try
    End Sub

    ' ============================================================
    ' BOUTON — Enregistrer modifications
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

            Using conn = ConnexionBD.GetConnection()
                ' Update Utilisateur
                Dim cmdU As New NpgsqlCommand(
                    "UPDATE Utilisateur SET
                        nom=@nom, prenom=@prenom, email=@email,
                        telephone=@tel, adresse=@adr
                     WHERE id_utilisateur=(
                        SELECT id_utilisateur FROM Employe WHERE id_employe=@id)", conn)
                cmdU.Parameters.AddWithValue("@nom", TxtNom.Text.Trim())
                cmdU.Parameters.AddWithValue("@prenom", TxtPrenom.Text.Trim())
                cmdU.Parameters.AddWithValue("@email", txtEmail.Text.Trim())
                cmdU.Parameters.AddWithValue("@tel",
                    If(String.IsNullOrEmpty(txtTelephone.Text), DBNull.Value, txtTelephone.Text.Trim()))
                cmdU.Parameters.AddWithValue("@adr",
                    If(String.IsNullOrEmpty(txtAdresse.Text), DBNull.Value, txtAdresse.Text.Trim()))
                cmdU.Parameters.AddWithValue("@id", _idEmploye)
                cmdU.ExecuteNonQuery()

                ' Update Employé
                Dim cmdE As New NpgsqlCommand(
                    "UPDATE Employe SET
                        matricule=@mat, date_naissance=@dn, cin=@cin,
                        date_embauche=@emb, poste=@poste,
                        departement=@dept, salaire_base=@sal,
                        statut=@statut, solde_conge=@solde
                     WHERE id_employe=@id", conn)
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
                cmdE.Parameters.AddWithValue("@id", _idEmploye)
                cmdE.ExecuteNonQuery()
            End Using

            MessageBox.Show("✔ Employé modifié avec succès !",
                "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Me.DialogResult = DialogResult.OK
            Me.Close()

        Catch ex As Exception
            MessageBox.Show("Erreur : " & ex.Message, "Erreur",
                MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' ============================================================
    ' BOUTON — Annuler
    ' ============================================================
    Private Sub Button7_Click(sender As Object, e As EventArgs) Handles Button7.Click
        Me.Close()
    End Sub

End Class