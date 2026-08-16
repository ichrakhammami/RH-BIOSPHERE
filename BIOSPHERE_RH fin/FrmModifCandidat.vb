Imports Npgsql

Public Class FrmModifCandidat

    Private _idCandidat As Integer

    Public Sub New(idCandidat As Integer)
        InitializeComponent()
        _idCandidat = idCandidat
    End Sub

    Private Sub FrmModifCandidat_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        InitComboBoxes()
        ChargerCandidat()
    End Sub

    ' ============================================================
    ' INIT COMBOBOXES
    ' ============================================================
    Private Sub InitComboBoxes()
        CmbPoste.Items.Clear()
        CmbPoste.Items.AddRange({
            "Technicien biomédical", "Responsable commerciale",
            "Comptable", "Responsable marketing",
            "Ingénieur maintenance", "Assistante RH",
            "Développeur", "Commercial", "Autre"})

        CmbNiveauEtude.Items.Clear()
        CmbNiveauEtude.Items.AddRange({
            "Bac", "Bac+2", "Licence", "Master", "Doctorat"})

        CmbStatut.Items.Clear()
        CmbStatut.Items.AddRange({
            "Reçu", "Présélectionné", "Entretien", "Retenu", "Refusé"})
    End Sub

    ' ============================================================
    ' CHARGER DONNÉES DU CANDIDAT
    ' ============================================================
    Private Sub ChargerCandidat()
        Try
            Using conn = ConnexionBD.GetConnection()
                Dim cmd As New NpgsqlCommand(
                    "SELECT nom, prenom, email, telephone,
                            date_naissance, cin, poste_vise,
                            niveau_etude, experience_annees,
                            statut, date_entretien, date_candidature,
                            commentaire_rh
                     FROM Candidat
                     WHERE id_candidat = @id", conn)
                cmd.Parameters.AddWithValue("@id", _idCandidat)

                Using reader = cmd.ExecuteReader()
                    If reader.Read() Then
                        TxtNom.Text = reader("nom").ToString()
                        TxtPrenom.Text = reader("prenom").ToString()
                        TxtEmail.Text = reader("email").ToString()
                        TxtTelephone.Text = If(IsDBNull(reader("telephone")), "", reader("telephone").ToString())
                        TxtCin.Text = If(IsDBNull(reader("cin")), "", reader("cin").ToString())
                        TxtCommentaire.Text = If(IsDBNull(reader("commentaire_rh")), "", reader("commentaire_rh").ToString())

                        ' Date naissance
                        If Not IsDBNull(reader("date_naissance")) Then
                            TxtDateNaissance.Value = DateTime.Parse(reader("date_naissance").ToString())
                        End If

                        ' Date candidature
                        If Not IsDBNull(reader("date_candidature")) Then
                            DateTimePicker2.Value = DateTime.Parse(reader("date_candidature").ToString())
                        End If

                        ' Date entretien
                        If Not IsDBNull(reader("date_entretien")) Then
                            DateTimePicker1.Value = DateTime.Parse(reader("date_entretien").ToString())
                        End If

                        ' NumericUpDown expérience
                        If Not IsDBNull(reader("experience_annees")) Then
                            NumExperience.Value = CInt(reader("experience_annees"))
                        End If

                        ' ComboBoxes
                        SetCombo(CmbPoste, reader("poste_vise").ToString())
                        SetCombo(CmbNiveauEtude, reader("niveau_etude").ToString())
                        SetCombo(CmbStatut, reader("statut").ToString())
                    End If
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Erreur chargement : " & ex.Message, "Erreur",
                MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub SetCombo(cmb As ComboBox, valeur As String)
        Dim idx = cmb.Items.IndexOf(valeur)
        If idx >= 0 Then cmb.SelectedIndex = idx
    End Sub

    ' ============================================================
    ' BOUTON — Enregistrer
    ' ============================================================
    Private Sub BtnEnregistrer_Click(sender As Object, e As EventArgs) Handles BtnEnregistrer.Click
        ' Validations
        If String.IsNullOrEmpty(TxtNom.Text.Trim()) Then
            MessageBox.Show("Le nom est obligatoire.", "Champ requis",
                MessageBoxButtons.OK, MessageBoxIcon.Warning)
            TxtNom.Focus()
            Exit Sub
        End If
        If String.IsNullOrEmpty(TxtPrenom.Text.Trim()) Then
            MessageBox.Show("Le prénom est obligatoire.", "Champ requis",
                MessageBoxButtons.OK, MessageBoxIcon.Warning)
            TxtPrenom.Focus()
            Exit Sub
        End If

        Try
            Using conn = ConnexionBD.GetConnection()
                Dim cmd As New NpgsqlCommand(
                    "UPDATE Candidat SET
                        nom               = @nom,
                        prenom            = @prenom,
                        email             = @email,
                        telephone         = @tel,
                        date_naissance    = @dn,
                        cin               = @cin,
                        poste_vise        = @poste,
                        niveau_etude      = @niveau,
                        experience_annees = @exp,
                        statut            = @statut,
                        date_entretien    = @dentretien,
                        date_candidature  = @dcandidature,
                        commentaire_rh    = @commentaire
                     WHERE id_candidat = @id", conn)

                cmd.Parameters.AddWithValue("@nom", TxtNom.Text.Trim())
                cmd.Parameters.AddWithValue("@prenom", TxtPrenom.Text.Trim())
                cmd.Parameters.AddWithValue("@email", If(String.IsNullOrEmpty(TxtEmail.Text), DBNull.Value, TxtEmail.Text.Trim()))
                cmd.Parameters.AddWithValue("@tel", If(String.IsNullOrEmpty(TxtTelephone.Text), DBNull.Value, TxtTelephone.Text.Trim()))
                cmd.Parameters.AddWithValue("@dn", TxtDateNaissance.Value.Date)
                cmd.Parameters.AddWithValue("@cin", If(String.IsNullOrEmpty(TxtCin.Text), DBNull.Value, TxtCin.Text.Trim()))
                cmd.Parameters.AddWithValue("@poste", If(CmbPoste.SelectedItem Is Nothing, DBNull.Value, CmbPoste.SelectedItem.ToString()))
                cmd.Parameters.AddWithValue("@niveau", If(CmbNiveauEtude.SelectedItem Is Nothing, DBNull.Value, CmbNiveauEtude.SelectedItem.ToString()))
                cmd.Parameters.AddWithValue("@exp", CInt(NumExperience.Value))
                cmd.Parameters.AddWithValue("@statut", If(CmbStatut.SelectedItem Is Nothing, "Reçu", CmbStatut.SelectedItem.ToString()))
                cmd.Parameters.AddWithValue("@dentretien", DateTimePicker1.Value)
                cmd.Parameters.AddWithValue("@dcandidature", DateTimePicker2.Value.Date)
                cmd.Parameters.AddWithValue("@commentaire", If(String.IsNullOrEmpty(TxtCommentaire.Text), DBNull.Value, TxtCommentaire.Text.Trim()))
                cmd.Parameters.AddWithValue("@id", _idCandidat)

                cmd.ExecuteNonQuery()
            End Using

            MessageBox.Show("✔ Candidat modifié avec succès !",
                "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Me.DialogResult = DialogResult.OK
            Me.Close()

        Catch ex As Exception
            MessageBox.Show("Erreur modification : " & ex.Message, "Erreur",
                MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' ============================================================
    ' BOUTON — Annuler
    ' ============================================================
    Private Sub BtnAnnuler_Click(sender As Object, e As EventArgs) Handles BtnAnnuler.Click
        Me.Close()
    End Sub

End Class