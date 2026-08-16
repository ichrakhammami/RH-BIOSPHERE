Imports Npgsql

Public Class frmajoutoffre_recrutement

    Private _titreExistant As String = Nothing
    Private _idOffre As Integer = -1

    Public Sub New()
        InitializeComponent()
    End Sub

    Public Sub New(titreOffre As String)
        InitializeComponent()
        _titreExistant = titreOffre
    End Sub

    ' ============================================================
    ' LOAD
    ' ============================================================
    Private Sub frmajoutoffre_recrutement_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        InitialiserCombos()
        InitialiserCompetences()

        If _titreExistant IsNot Nothing Then
            Me.Text = "Modifier l'offre d'emploi"
            LblTitre.Text = "✏  Modifier l'offre d'emploi"
            BtnPublier.Text = "💾  Enregistrer modifications"
            ChargerOffrePourModif(_titreExistant)
        Else
            Me.Text = "Ajouter une offre d'emploi"
            LblTitre.Text = "📢  Ajouter offre d'emploi"
            BtnPublier.Text = "📢  Publier l'offre"
            DateAnnonce.Value = DateTime.Now
            DateLimite.Value = DateTime.Now.AddDays(30)
            DatePrisePoste.Value = DateTime.Now.AddDays(60)
            NumNbPostes.Value = 1
            CmbStatutOffre.SelectedIndex = 0
        End If
    End Sub

    ' ============================================================
    ' INIT COMBOS
    ' ============================================================
    Private Sub InitialiserCombos()
        CmbDepartement.Items.Clear()
        CmbDepartement.Items.AddRange({
            "", "Ressources Humaines", "Finance & Comptabilité",
            "Commercial & Ventes", "Marketing", "Informatique",
            "Maintenance", "Biomédical", "Direction"})

        CmbResponsable.Items.Clear()
        CmbResponsable.Items.AddRange({
            "", "Directeur RH", "Directeur Général",
            "Responsable Technique", "Responsable Commercial"})

        CmbLieuTravail.Items.Clear()
        CmbLieuTravail.Items.AddRange({
            "", "Sfax", "Tunis", "Sousse", "Télétravail", "Hybride"})

        CmbTypeContrat.Items.Clear()
        CmbTypeContrat.Items.AddRange({
            "", "CDI", "CDD", "Stage", "Freelance", "Alternance"})

        CmbExperience.Items.Clear()
        CmbExperience.Items.AddRange({
            "", "Débutant", "1-2 ans", "3-5 ans", "5-10 ans", "+10 ans"})

        CmbNiveauEtude.Items.Clear()
        CmbNiveauEtude.Items.AddRange({
            "", "Bac", "Bac+2", "Bac+3", "Bac+4", "Bac+5", "Doctorat"})

        CmbStatutOffre.Items.Clear()
        CmbStatutOffre.Items.AddRange({
            "Ouverte", "Active", "En attente", "Fermée"})
        CmbStatutOffre.SelectedIndex = 0
    End Sub

    ' ============================================================
    ' INIT COMPÉTENCES
    ' ============================================================
    Private Sub InitialiserCompetences()
        ChkListCompetences.Items.Clear()
        ChkListCompetences.Items.Add("Python")
        ChkListCompetences.Items.Add("Java")
        ChkListCompetences.Items.Add("SQL")
        ChkListCompetences.Items.Add("React")
        ChkListCompetences.Items.Add("Excel")
        ChkListCompetences.Items.Add("AutoCAD")
        ChkListCompetences.Items.Add("SAP")
        ChkListCompetences.Items.Add("Power BI")
    End Sub

    ' ============================================================
    ' CHARGER OFFRE EN MODE MODIFICATION
    ' ============================================================
    Private Sub ChargerOffrePourModif(titre As String)
        Try
            Using conn = ConnexionBD.GetConnection()
                Dim cmd As New NpgsqlCommand(
                    "SELECT * FROM OffreEmploi WHERE titre = @titre LIMIT 1", conn)
                cmd.Parameters.AddWithValue("@titre", titre)

                Using reader = cmd.ExecuteReader()
                    If reader.Read() Then
                        _idOffre = CInt(reader("id_offre"))
                        TxtTitre.Text = SafeStr(reader("titre"))
                        TxtReference.Text = SafeStr(reader("reference"))
                        SetCombo(CmbDepartement, SafeStr(reader("departement")))
                        SetCombo(CmbResponsable, SafeStr(reader("responsable")))
                        SetCombo(CmbLieuTravail, SafeStr(reader("lieu_travail")))
                        SetCombo(CmbTypeContrat, SafeStr(reader("type_contrat")))
                        SetCombo(CmbExperience, SafeStr(reader("experience")))
                        SetCombo(CmbNiveauEtude, SafeStr(reader("niveau_etude")))
                        TxtSalaire.Text = SafeStr(reader("salaire"))
                        NumNbPostes.Value = If(IsDBNull(reader("nb_postes")), 1, CInt(reader("nb_postes")))

                        If Not IsDBNull(reader("date_annonce")) Then
                            DateAnnonce.Value = DateTime.Parse(reader("date_annonce").ToString())
                        End If
                        If Not IsDBNull(reader("date_limite")) Then
                            DateLimite.Value = DateTime.Parse(reader("date_limite").ToString())
                        End If
                        If Not IsDBNull(reader("prise_de_poste")) Then
                            DatePrisePoste.Value = DateTime.Parse(reader("prise_de_poste").ToString())
                        End If

                        SetCombo(CmbStatutOffre, SafeStr(reader("statut_offre")))
                        TxtMission.Text = SafeStr(reader("mission"))
                        TxtResponsabilites.Text = SafeStr(reader("responsabilites"))
                        TxtProfil.Text = SafeStr(reader("profil_demande"))
                        TxtAvantages.Text = SafeStr(reader("avantages"))

                        ' Cocher les compétences
                        Dim comps = SafeStr(reader("competences"))
                        Dim liste = comps.Split(","c).Select(Function(s) s.Trim()).ToList()
                        For i = 0 To ChkListCompetences.Items.Count - 1
                            ChkListCompetences.SetItemChecked(i,
                                liste.Contains(ChkListCompetences.Items(i).ToString()))
                        Next
                    Else
                        MessageBox.Show("Offre introuvable.", "Erreur",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning)
                        Me.Close()
                    End If
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Erreur chargement : " & ex.Message)
        End Try
    End Sub

    ' ============================================================
    ' HELPERS
    ' ============================================================
    Private Function SafeStr(val As Object) As String
        If val Is Nothing OrElse IsDBNull(val) Then Return ""
        Return val.ToString().Trim()
    End Function

    Private Sub SetCombo(cmb As ComboBox, valeur As String)
        Dim idx = cmb.Items.IndexOf(valeur)
        cmb.SelectedIndex = If(idx >= 0, idx, 0)
    End Sub

    Private Function GetCompetences() As String
        Dim liste As New List(Of String)
        For Each item In ChkListCompetences.CheckedItems
            liste.Add(item.ToString())
        Next
        Return String.Join(",", liste)
    End Function

    Private Function Valider() As Boolean
        If TxtTitre.Text.Trim() = "" Then
            MessageBox.Show("Le titre du poste est obligatoire.",
                "Champ requis", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            TxtTitre.Focus()
            Return False
        End If
        If DateLimite.Value.Date < DateAnnonce.Value.Date Then
            MessageBox.Show("La date limite doit être après la date d'annonce.",
                "Date invalide", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return False
        End If
        Return True
    End Function

    ' ============================================================
    ' BOUTON BROUILLON
    ' ============================================================
    Private Sub BtnBrouillon_Click(sender As Object, e As EventArgs) Handles BtnBrouillon.Click
        CmbStatutOffre.SelectedItem = "En attente"
        EnregistrerOffre()
    End Sub

    ' ============================================================
    ' BOUTON PUBLIER
    ' ============================================================
    Private Sub BtnPublier_Click(sender As Object, e As EventArgs) Handles BtnPublier.Click
        If CmbStatutOffre.SelectedItem?.ToString() = "En attente" Then
            CmbStatutOffre.SelectedItem = "Ouverte"
        End If
        EnregistrerOffre()
    End Sub

    ' ============================================================
    ' ENREGISTREMENT INSERT / UPDATE
    ' ============================================================
    Private Sub EnregistrerOffre()
        If Not Valider() Then Exit Sub

        Try
            Using conn = ConnexionBD.GetConnection()
                Dim cmd As NpgsqlCommand

                If _idOffre = -1 Then
                    ' ✅ INSERT
                    cmd = New NpgsqlCommand("
                        INSERT INTO OffreEmploi
                            (titre, reference, departement, responsable, lieu_travail,
                             type_contrat, experience, niveau_etude, salaire, nb_postes,
                             date_annonce, date_limite, prise_de_poste, statut_offre,
                             mission, responsabilites, profil_demande, avantages, competences)
                        VALUES
                            (@titre, @ref, @dept, @resp, @lieu,
                             @contrat, @exp, @niveau, @salaire, @nb,
                             @da, @dl, @dp, @statut,
                             @mission, @respo, @profil, @avantages, @comp)", conn)
                Else
                    ' ✅ UPDATE
                    cmd = New NpgsqlCommand("
                        UPDATE OffreEmploi SET
                            titre=@titre, reference=@ref, departement=@dept,
                            responsable=@resp, lieu_travail=@lieu,
                            type_contrat=@contrat, experience=@exp,
                            niveau_etude=@niveau, salaire=@salaire, nb_postes=@nb,
                            date_annonce=@da, date_limite=@dl, prise_de_poste=@dp,
                            statut_offre=@statut, mission=@mission,
                            responsabilites=@respo, profil_demande=@profil,
                            avantages=@avantages, competences=@comp
                        WHERE id_offre=@id", conn)
                    cmd.Parameters.AddWithValue("@id", _idOffre)
                End If

                ' ✅ Paramètres communs
                cmd.Parameters.AddWithValue("@titre", TxtTitre.Text.Trim())
                cmd.Parameters.AddWithValue("@ref", If(TxtReference.Text.Trim() = "", DBNull.Value, TxtReference.Text.Trim()))
                cmd.Parameters.AddWithValue("@dept", If(CmbDepartement.Text = "", DBNull.Value, CmbDepartement.Text))
                cmd.Parameters.AddWithValue("@resp", If(CmbResponsable.Text = "", DBNull.Value, CmbResponsable.Text))
                cmd.Parameters.AddWithValue("@lieu", If(CmbLieuTravail.Text = "", DBNull.Value, CmbLieuTravail.Text))
                cmd.Parameters.AddWithValue("@contrat", If(CmbTypeContrat.Text = "", DBNull.Value, CmbTypeContrat.Text))
                cmd.Parameters.AddWithValue("@exp", If(CmbExperience.Text = "", DBNull.Value, CmbExperience.Text))
                cmd.Parameters.AddWithValue("@niveau", If(CmbNiveauEtude.Text = "", DBNull.Value, CmbNiveauEtude.Text))
                cmd.Parameters.AddWithValue("@salaire", If(TxtSalaire.Text.Trim() = "", DBNull.Value, TxtSalaire.Text.Trim()))
                cmd.Parameters.AddWithValue("@nb", CInt(NumNbPostes.Value))
                cmd.Parameters.AddWithValue("@da", DateAnnonce.Value.Date)
                cmd.Parameters.AddWithValue("@dl", DateLimite.Value.Date)
                cmd.Parameters.AddWithValue("@dp", DatePrisePoste.Value.Date)
                cmd.Parameters.AddWithValue("@statut", If(CmbStatutOffre.Text = "", "Ouverte", CmbStatutOffre.Text))
                cmd.Parameters.AddWithValue("@mission", If(TxtMission.Text.Trim() = "", DBNull.Value, TxtMission.Text.Trim()))
                cmd.Parameters.AddWithValue("@respo", If(TxtResponsabilites.Text.Trim() = "", DBNull.Value, TxtResponsabilites.Text.Trim()))
                cmd.Parameters.AddWithValue("@profil", If(TxtProfil.Text.Trim() = "", DBNull.Value, TxtProfil.Text.Trim()))
                cmd.Parameters.AddWithValue("@avantages", If(TxtAvantages.Text.Trim() = "", DBNull.Value, TxtAvantages.Text.Trim()))
                cmd.Parameters.AddWithValue("@comp", If(GetCompetences() = "", DBNull.Value, GetCompetences()))

                cmd.ExecuteNonQuery()
            End Using

            Dim msg = If(_idOffre = -1, "✔ Offre publiée avec succès !", "✔ Offre modifiée avec succès !")
            MessageBox.Show(msg, "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Me.DialogResult = DialogResult.OK
            Me.Close()

        Catch ex As Exception
            MessageBox.Show("Erreur enregistrement : " & ex.Message, "Erreur",
                MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' ============================================================
    ' ANNULER
    ' ============================================================
    Private Sub BtnAnnuler_Click(sender As Object, e As EventArgs) Handles BtnAnnuler.Click
        Me.DialogResult = DialogResult.Cancel
        Me.Close()
    End Sub

End Class