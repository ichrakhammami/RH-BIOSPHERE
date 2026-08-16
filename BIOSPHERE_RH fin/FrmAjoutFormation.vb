Imports Npgsql

Public Class FrmAjoutFormation

    Private Sub FrmAjoutFormation_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' Remplir ComboBox statut
        CmbStatut.Items.AddRange({"Planifiée", "En cours", "Terminée", "Annulée"})
        CmbStatut.SelectedIndex = 0

        ' Dates par défaut
        DtpDateDebut.Value = DateTime.Now
        DtpDateFin.Value = DateTime.Now
    End Sub

    ' ============================================================
    ' BOUTON — Enregistrer
    ' ============================================================
    Private Sub BtnEnregistrer_Click(sender As Object, e As EventArgs) Handles BtnEnregistrer.Click

        ' Validations
        If String.IsNullOrEmpty(TxtTitre.Text.Trim()) Then
            MessageBox.Show("Le titre est obligatoire.", "Champ requis",
                MessageBoxButtons.OK, MessageBoxIcon.Warning)
            TxtTitre.Focus()
            Exit Sub
        End If

        If DtpDateFin.Value < DtpDateDebut.Value Then
            MessageBox.Show("La date de fin doit être après la date de début.", "Date invalide",
                MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        ' Parser le coût
        Dim cout As Decimal = 0
        If Not String.IsNullOrEmpty(TxtCout.Text.Trim()) Then
            If Not Decimal.TryParse(TxtCout.Text.Replace(",", "."),
                System.Globalization.NumberStyles.Any,
                System.Globalization.CultureInfo.InvariantCulture, cout) Then
                MessageBox.Show("Le coût doit être un nombre valide.", "Valeur invalide",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Exit Sub
            End If
        End If

        Try
            Using conn = ConnexionBD.GetConnection()
                Dim cmd As New NpgsqlCommand(
                    "INSERT INTO Formation
                     (titre, formateur, date_debut, date_fin, duree_heures,
                      lieu, cout, statut, id_responsable)
                     VALUES (@titre, @formateur, @debut, @fin, @duree,
                             @lieu, @cout, @statut, 1)", conn)

                cmd.Parameters.AddWithValue("@titre", TxtTitre.Text.Trim())
                cmd.Parameters.AddWithValue("@formateur", If(TxtFormateur.Text.Trim() = "",
                                                             DBNull.Value, TxtFormateur.Text.Trim()))
                cmd.Parameters.AddWithValue("@debut", DtpDateDebut.Value.Date)
                cmd.Parameters.AddWithValue("@fin", DtpDateFin.Value.Date)
                cmd.Parameters.AddWithValue("@duree", CInt(NumDuree.Value))
                cmd.Parameters.AddWithValue("@lieu", If(TxtLieu.Text.Trim() = "",
                                                             DBNull.Value, TxtLieu.Text.Trim()))
                cmd.Parameters.AddWithValue("@cout", cout)
                cmd.Parameters.AddWithValue("@statut", CmbStatut.SelectedItem.ToString())
                cmd.ExecuteNonQuery()
            End Using

            MessageBox.Show("✔ Formation ajoutée avec succès !",
                "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Me.DialogResult = DialogResult.OK
            Me.Close()

        Catch ex As Exception
            MessageBox.Show("Erreur enregistrement : " & ex.Message, "Erreur",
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