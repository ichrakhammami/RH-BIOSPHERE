Imports Npgsql

Public Class nouvel_eve

    Private ReadOnly clrNavy As Color = Color.FromArgb(26, 42, 74)

    Private Sub nouvel_eve_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' Init ComboBox Type
        CmbType.Items.Clear()
        CmbType.Items.AddRange({
            "-- Sélectionner --",
            "Réunion", "Annonce", "Formation", "Entretien", "Congé"
        })
        CmbType.SelectedIndex = 0

        ' Init ComboBox Destinataires
        CmbDestinataires.Items.Clear()
        CmbDestinataires.Items.AddRange({
            "Tous les employés", "Technique", "Commercial",
            "Finance", "Ressources Humaines", "Marketing"
        })
        CmbDestinataires.SelectedIndex = 0

        ' DateTimePicker Heure début — format heure seulement
        DtpHeureDebut.Format = DateTimePickerFormat.Custom
        DtpHeureDebut.CustomFormat = "HH:mm"
        DtpHeureDebut.ShowUpDown = True
        DtpHeureDebut.Value = DateTime.Now.Date.AddHours(9)

        ' DateTimePicker Heure fin
        DtpHeureFin.Format = DateTimePickerFormat.Custom
        DtpHeureFin.CustomFormat = "HH:mm"
        DtpHeureFin.ShowUpDown = True
        DtpHeureFin.Value = DateTime.Now.Date.AddHours(10)

        ' DateTimePicker Date début — format date seulement
        DtpDateDebut.Format = DateTimePickerFormat.Long
        DtpDateDebut.Value = DateTime.Today
    End Sub

    ' ============================================================
    ' BOUTON ENREGISTRER
    ' ============================================================
    Private Sub BtnEnregistrer_Click(sender As Object, e As EventArgs) Handles BtnEnregistrer.Click
        ' Validation
        If TxtTitre.Text.Trim() = "" Then
            MessageBox.Show("Le titre est obligatoire.", "Champ requis",
                MessageBoxButtons.OK, MessageBoxIcon.Warning)
            TxtTitre.Focus() : Exit Sub
        End If

        If CmbType.SelectedIndex = 0 Then
            MessageBox.Show("Veuillez sélectionner un type.", "Champ requis",
                MessageBoxButtons.OK, MessageBoxIcon.Warning)
            CmbType.Focus() : Exit Sub
        End If

        If DtpHeureFin.Value.TimeOfDay <= DtpHeureDebut.Value.TimeOfDay Then
            MessageBox.Show("L'heure de fin doit être après l'heure de début.", "Heure invalide",
                MessageBoxButtons.OK, MessageBoxIcon.Warning) : Exit Sub
        End If

        Try
            ' Construire les DateTime complets
            Dim dateDebut As DateTime = DtpDateDebut.Value.Date.Add(DtpHeureDebut.Value.TimeOfDay)
            Dim dateFin As DateTime = DtpDateDebut.Value.Date.Add(DtpHeureFin.Value.TimeOfDay)

            ' Mapping type
            Dim typeMap As New Dictionary(Of String, String) From {
                {"Réunion", "reunion"}, {"Annonce", "annonce"},
                {"Formation", "formation"}, {"Entretien", "entretien"}, {"Congé", "conge"}
            }
            Dim typeKey = typeMap(CmbType.SelectedItem.ToString())

            Using conn = ConnexionBD.GetConnection()
                ' Créer table si besoin
                Dim cmdCreate As New NpgsqlCommand("
                    CREATE TABLE IF NOT EXISTS Evenement (
                        id_evenement   SERIAL PRIMARY KEY,
                        titre          VARCHAR(200) NOT NULL,
                        type_evenement VARCHAR(50)  NOT NULL,
                        date_debut     TIMESTAMP    NOT NULL,
                        date_fin       TIMESTAMP,
                        description    TEXT,
                        destinataires  VARCHAR(200),
                        source         VARCHAR(30) DEFAULT 'Manuel'
                    )", conn)
                cmdCreate.ExecuteNonQuery()

                ' Insérer l'événement
                Dim cmd As New NpgsqlCommand("
    INSERT INTO Evenement
        (titre, type_evenement, date_debut, date_fin,
         description, source, id_responsable)
    VALUES
        (@titre, @type, @deb, @fin,
         @desc, 'Manuel', @resp)", conn)

                cmd.Parameters.AddWithValue("@titre", TxtTitre.Text.Trim())
                cmd.Parameters.AddWithValue("@type", typeKey)
                cmd.Parameters.AddWithValue("@deb", dateDebut)
                cmd.Parameters.AddWithValue("@fin", dateFin)
                cmd.Parameters.AddWithValue("@desc",
    If(TxtDescription.Text.Trim() = "", DBNull.Value, TxtDescription.Text.Trim()))
                cmd.Parameters.AddWithValue("@resp", 1) ' id_responsable
                cmd.ExecuteNonQuery()

                ' Si Réunion → sync Communication
                If typeKey = "reunion" Then
                    Try
                        Dim cmdComm As New NpgsqlCommand("
                            INSERT INTO Communication
                                (titre, contenu, type, date_envoi, destinataires)
                            VALUES
                                (@titre, @contenu, 'Annonce', @date, @dest)", conn)
                        cmdComm.Parameters.AddWithValue("@titre", TxtTitre.Text.Trim())
                        cmdComm.Parameters.AddWithValue("@contenu",
                            If(TxtDescription.Text.Trim() = "",
                               "Réunion planifiée le " & dateDebut.ToString("dd/MM/yyyy à HH:mm"),
                               TxtDescription.Text.Trim()))
                        cmdComm.Parameters.AddWithValue("@date", dateDebut)
                        cmdComm.Parameters.AddWithValue("@dest",
                            CmbDestinataires.SelectedItem.ToString())
                        cmdComm.ExecuteNonQuery()
                    Catch
                        ' Communication non bloquante
                    End Try
                End If
            End Using

            MessageBox.Show("✔ Événement enregistré avec succès !",
                "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Me.DialogResult = DialogResult.OK
            Me.Close()

        Catch ex As Exception
            MessageBox.Show("Erreur enregistrement : " & ex.Message,
                "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' ============================================================
    ' BOUTON ANNULER
    ' ============================================================
    Private Sub BtnAnnuler_Click(sender As Object, e As EventArgs) Handles BtnAnnuler.Click
        Me.DialogResult = DialogResult.Cancel
        Me.Close()
    End Sub

End Class