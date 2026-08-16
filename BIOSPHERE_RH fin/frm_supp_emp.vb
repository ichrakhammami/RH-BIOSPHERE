Imports Npgsql

Public Class frm_supp_emp

    Private _idEmploye As Integer

    Public Sub New(idEmploye As Integer)
        InitializeComponent()
        _idEmploye = idEmploye
    End Sub

    Private Sub frm_supp_emp_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ChargerDonnees()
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
                        TxtDepartement.Text = reader("departement").ToString()
                        TxtPoste.Text = reader("poste").ToString()
                        TxtSalaire.Text = reader("salaire_base").ToString()
                        Txtsolde.Text = reader("solde_conge").ToString()
                        TxtCIN.Text = If(IsDBNull(reader("cin")), "", reader("cin").ToString())

                        If Not IsDBNull(reader("date_naissance")) Then
                            DtpNaissance.Value = DateTime.Parse(reader("date_naissance").ToString())
                        End If
                        DtpEmbauche.Value = DateTime.Parse(reader("date_embauche").ToString())
                        CmbStatut.SelectedItem = reader("statut").ToString()
                    End If
                End Using
            End Using

            ' ✅ Désactiver TOUS les contrôles récursivement
            RendreFormulaireNonModifiable(Me)

        Catch ex As Exception
            MessageBox.Show("Erreur chargement : " & ex.Message)
        End Try
    End Sub

    ' ============================================================
    ' DÉSACTIVER TOUS LES CONTRÔLES RÉCURSIVEMENT
    ' ============================================================
    Private Sub RendreFormulaireNonModifiable(conteneur As Control)
        For Each ctrl As Control In conteneur.Controls

            If TypeOf ctrl Is TextBox Then
                Dim txt = CType(ctrl, TextBox)
                txt.ReadOnly = True
                txt.BackColor = Color.FromArgb(240, 240, 240)
                txt.TabStop = False
                txt.Cursor = Cursors.Default

            ElseIf TypeOf ctrl Is ComboBox Then
                Dim cmb = CType(ctrl, ComboBox)
                cmb.Enabled = False
                cmb.BackColor = Color.FromArgb(240, 240, 240)

            ElseIf TypeOf ctrl Is DateTimePicker Then
                CType(ctrl, DateTimePicker).Enabled = False

            ElseIf TypeOf ctrl Is CheckBox Then
                CType(ctrl, CheckBox).Enabled = False

            ElseIf TypeOf ctrl Is NumericUpDown Then
                Dim num = CType(ctrl, NumericUpDown)
                num.ReadOnly = True
                num.BackColor = Color.FromArgb(240, 240, 240)

            ElseIf TypeOf ctrl Is RichTextBox Then
                Dim rtb = CType(ctrl, RichTextBox)
                rtb.ReadOnly = True
                rtb.BackColor = Color.FromArgb(240, 240, 240)
            End If

            ' Récursif pour GroupBox, Panel, TabControl, etc.
            If ctrl.Controls.Count > 0 Then
                RendreFormulaireNonModifiable(ctrl)
            End If
        Next
    End Sub

    ' ============================================================
    ' BOUTON — Confirmer Suppression
    ' ============================================================
    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        Dim nom = TxtNom.Text & " " & TxtPrenom.Text

        Dim rep = MessageBox.Show(
            "⚠️ ATTENTION — Action irréversible !" & vbCrLf & vbCrLf &
            "Supprimer définitivement : " & nom & " ?" & vbCrLf &
            "Toutes ses données seront supprimées.",
            "Confirmation suppression",
            MessageBoxButtons.YesNo, MessageBoxIcon.Warning)

        If rep = DialogResult.Yes Then
            Try
                Using conn = ConnexionBD.GetConnection()
                    ' Récupérer id_utilisateur avant suppression
                    Dim cmdGetUser As New NpgsqlCommand(
                        "SELECT id_utilisateur FROM Employe WHERE id_employe = @id", conn)
                    cmdGetUser.Parameters.AddWithValue("@id", _idEmploye)
                    Dim idUtilisateur = CInt(cmdGetUser.ExecuteScalar())

                    ' Supprimer l'employé
                    Dim cmdEmp As New NpgsqlCommand(
                        "DELETE FROM Employe WHERE id_employe = @id", conn)
                    cmdEmp.Parameters.AddWithValue("@id", _idEmploye)
                    cmdEmp.ExecuteNonQuery()

                    ' Supprimer l'utilisateur associé
                    Dim cmdUser As New NpgsqlCommand(
                        "DELETE FROM Utilisateur WHERE id_utilisateur = @uid", conn)
                    cmdUser.Parameters.AddWithValue("@uid", idUtilisateur)
                    cmdUser.ExecuteNonQuery()
                End Using

                MessageBox.Show("✔ " & nom & " supprimé avec succès !",
                    "Suppression réussie", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Me.DialogResult = DialogResult.OK
                Me.Close()

            Catch ex As Exception
                MessageBox.Show("Erreur suppression : " & ex.Message, "Erreur",
                    MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End If
    End Sub

    ' ============================================================
    ' BOUTON — Annuler
    ' ============================================================
    Private Sub Button7_Click(sender As Object, e As EventArgs) Handles Button7.Click
        Me.Close()
    End Sub

End Class