<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmajoutoffre_recrutement
    Inherits System.Windows.Forms.Form

    'Form remplace la méthode Dispose pour nettoyer la liste des composants.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Requise par le Concepteur Windows Form
    Private components As System.ComponentModel.IContainer

    'REMARQUE : la procédure suivante est requise par le Concepteur Windows Form
    'Elle peut être modifiée à l'aide du Concepteur Windows Form.  
    'Ne la modifiez pas à l'aide de l'éditeur de code.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        BtnAnnuler = New Button()
        BtnPublier = New Button()
        BtnBrouillon = New Button()
        Panel5 = New Panel()
        TxtAvantages = New TextBox()
        TxtProfil = New TextBox()
        Label22 = New Label()
        Label24 = New Label()
        TxtResponsabilites = New TextBox()
        Label25 = New Label()
        Label26 = New Label()
        TxtMission = New TextBox()
        Label27 = New Label()
        Panel4 = New Panel()
        NumNbPostes = New NumericUpDown()
        CmbNiveauEtude = New ComboBox()
        CmbExperience = New ComboBox()
        Label10 = New Label()
        TxtSalaire = New TextBox()
        Label11 = New Label()
        CmbTypeContrat = New ComboBox()
        Label12 = New Label()
        Label13 = New Label()
        Label14 = New Label()
        Label15 = New Label()
        Panel7 = New Panel()
        DatePrisePoste = New DateTimePicker()
        DateAnnonce = New DateTimePicker()
        CmbStatutOffre = New ComboBox()
        Label16 = New Label()
        Label18 = New Label()
        DateLimite = New DateTimePicker()
        Label19 = New Label()
        Label20 = New Label()
        Label21 = New Label()
        Panel3 = New Panel()
        CmbLieuTravail = New ComboBox()
        CmbResponsable = New ComboBox()
        Label9 = New Label()
        Label8 = New Label()
        CmbDepartement = New ComboBox()
        Label7 = New Label()
        TxtReference = New TextBox()
        Label6 = New Label()
        Label5 = New Label()
        TxtTitre = New TextBox()
        Label4 = New Label()
        Panel14 = New Panel()
        LblTitre = New Label()
        Panel1 = New Panel()
        ChkListCompetences = New CheckedListBox()
        Label1 = New Label()
        Panel5.SuspendLayout()
        Panel4.SuspendLayout()
        CType(NumNbPostes, ComponentModel.ISupportInitialize).BeginInit()
        Panel7.SuspendLayout()
        Panel3.SuspendLayout()
        Panel14.SuspendLayout()
        Panel1.SuspendLayout()
        SuspendLayout()
        ' 
        ' BtnAnnuler
        ' 
        BtnAnnuler.Location = New Point(821, 696)
        BtnAnnuler.Name = "BtnAnnuler"
        BtnAnnuler.Size = New Size(125, 35)
        BtnAnnuler.TabIndex = 40
        BtnAnnuler.Text = "❌ Annuler"
        BtnAnnuler.UseVisualStyleBackColor = True
        ' 
        ' BtnPublier
        ' 
        BtnPublier.Location = New Point(476, 696)
        BtnPublier.Name = "BtnPublier"
        BtnPublier.Size = New Size(194, 35)
        BtnPublier.TabIndex = 39
        BtnPublier.Text = "📢  Publier l'offre"
        BtnPublier.UseVisualStyleBackColor = True
        ' 
        ' BtnBrouillon
        ' 
        BtnBrouillon.BackColor = Color.Green
        BtnBrouillon.ForeColor = SystemColors.ButtonHighlight
        BtnBrouillon.Location = New Point(139, 696)
        BtnBrouillon.Name = "BtnBrouillon"
        BtnBrouillon.Size = New Size(191, 35)
        BtnBrouillon.TabIndex = 38
        BtnBrouillon.Text = "💾Enregistrer brouillon"
        BtnBrouillon.UseVisualStyleBackColor = False
        ' 
        ' Panel5
        ' 
        Panel5.BorderStyle = BorderStyle.FixedSingle
        Panel5.Controls.Add(TxtAvantages)
        Panel5.Controls.Add(TxtProfil)
        Panel5.Controls.Add(Label22)
        Panel5.Controls.Add(Label24)
        Panel5.Controls.Add(TxtResponsabilites)
        Panel5.Controls.Add(Label25)
        Panel5.Controls.Add(Label26)
        Panel5.Controls.Add(TxtMission)
        Panel5.Controls.Add(Label27)
        Panel5.Location = New Point(442, 414)
        Panel5.Name = "Panel5"
        Panel5.Size = New Size(393, 243)
        Panel5.TabIndex = 35
        ' 
        ' TxtAvantages
        ' 
        TxtAvantages.Location = New Point(137, 158)
        TxtAvantages.Multiline = True
        TxtAvantages.Name = "TxtAvantages"
        TxtAvantages.Size = New Size(208, 27)
        TxtAvantages.TabIndex = 12
        ' 
        ' TxtProfil
        ' 
        TxtProfil.Location = New Point(137, 122)
        TxtProfil.Multiline = True
        TxtProfil.Name = "TxtProfil"
        TxtProfil.Size = New Size(208, 27)
        TxtProfil.TabIndex = 11
        ' 
        ' Label22
        ' 
        Label22.AutoSize = True
        Label22.Font = New Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label22.ForeColor = Color.FromArgb(CByte(43), CByte(61), CByte(99))
        Label22.Location = New Point(13, 14)
        Label22.Name = "Label22"
        Label22.Size = New Size(150, 20)
        Label22.TabIndex = 10
        Label22.Text = "Description du poste"
        ' 
        ' Label24
        ' 
        Label24.AutoSize = True
        Label24.Location = New Point(37, 162)
        Label24.Name = "Label24"
        Label24.Size = New Size(85, 20)
        Label24.TabIndex = 6
        Label24.Text = "Avantages :"
        ' 
        ' TxtResponsabilites
        ' 
        TxtResponsabilites.Location = New Point(137, 89)
        TxtResponsabilites.Multiline = True
        TxtResponsabilites.Name = "TxtResponsabilites"
        TxtResponsabilites.Size = New Size(208, 27)
        TxtResponsabilites.TabIndex = 4
        ' 
        ' Label25
        ' 
        Label25.AutoSize = True
        Label25.Location = New Point(4, 126)
        Label25.Name = "Label25"
        Label25.Size = New Size(118, 20)
        Label25.TabIndex = 3
        Label25.Text = "Profil demandé :"
        ' 
        ' Label26
        ' 
        Label26.AutoSize = True
        Label26.Location = New Point(3, 92)
        Label26.Name = "Label26"
        Label26.Size = New Size(119, 20)
        Label26.TabIndex = 2
        Label26.Text = "Responsabilités :"
        ' 
        ' TxtMission
        ' 
        TxtMission.Location = New Point(137, 52)
        TxtMission.Multiline = True
        TxtMission.Name = "TxtMission"
        TxtMission.Size = New Size(208, 27)
        TxtMission.TabIndex = 1
        ' 
        ' Label27
        ' 
        Label27.AutoSize = True
        Label27.Location = New Point(56, 55)
        Label27.Name = "Label27"
        Label27.Size = New Size(66, 20)
        Label27.TabIndex = 0
        Label27.Text = "Mission :"
        ' 
        ' Panel4
        ' 
        Panel4.BorderStyle = BorderStyle.FixedSingle
        Panel4.Controls.Add(NumNbPostes)
        Panel4.Controls.Add(CmbNiveauEtude)
        Panel4.Controls.Add(CmbExperience)
        Panel4.Controls.Add(Label10)
        Panel4.Controls.Add(TxtSalaire)
        Panel4.Controls.Add(Label11)
        Panel4.Controls.Add(CmbTypeContrat)
        Panel4.Controls.Add(Label12)
        Panel4.Controls.Add(Label13)
        Panel4.Controls.Add(Label14)
        Panel4.Controls.Add(Label15)
        Panel4.Location = New Point(34, 414)
        Panel4.Name = "Panel4"
        Panel4.Size = New Size(372, 243)
        Panel4.TabIndex = 36
        ' 
        ' NumNbPostes
        ' 
        NumNbPostes.Location = New Point(141, 192)
        NumNbPostes.Name = "NumNbPostes"
        NumNbPostes.Size = New Size(205, 27)
        NumNbPostes.TabIndex = 13
        ' 
        ' CmbNiveauEtude
        ' 
        CmbNiveauEtude.FormattingEnabled = True
        CmbNiveauEtude.Items.AddRange(New Object() {"Femme", "Homme"})
        CmbNiveauEtude.Location = New Point(138, 122)
        CmbNiveauEtude.Name = "CmbNiveauEtude"
        CmbNiveauEtude.Size = New Size(208, 28)
        CmbNiveauEtude.TabIndex = 12
        ' 
        ' CmbExperience
        ' 
        CmbExperience.FormattingEnabled = True
        CmbExperience.Items.AddRange(New Object() {"Femme", "Homme"})
        CmbExperience.Location = New Point(138, 87)
        CmbExperience.Name = "CmbExperience"
        CmbExperience.Size = New Size(208, 28)
        CmbExperience.TabIndex = 11
        ' 
        ' Label10
        ' 
        Label10.AutoSize = True
        Label10.Font = New Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label10.ForeColor = Color.FromArgb(CByte(43), CByte(61), CByte(99))
        Label10.Location = New Point(13, 14)
        Label10.Name = "Label10"
        Label10.Size = New Size(130, 20)
        Label10.TabIndex = 10
        Label10.Text = "Détails du contrat"
        ' 
        ' TxtSalaire
        ' 
        TxtSalaire.Location = New Point(139, 159)
        TxtSalaire.Name = "TxtSalaire"
        TxtSalaire.Size = New Size(208, 27)
        TxtSalaire.TabIndex = 9
        ' 
        ' Label11
        ' 
        Label11.AutoSize = True
        Label11.Location = New Point(31, 193)
        Label11.Name = "Label11"
        Label11.Size = New Size(104, 20)
        Label11.TabIndex = 8
        Label11.Text = "Nb de postes :"
        ' 
        ' CmbTypeContrat
        ' 
        CmbTypeContrat.FormattingEnabled = True
        CmbTypeContrat.Items.AddRange(New Object() {"Femme", "Homme"})
        CmbTypeContrat.Location = New Point(139, 51)
        CmbTypeContrat.Name = "CmbTypeContrat"
        CmbTypeContrat.Size = New Size(208, 28)
        CmbTypeContrat.TabIndex = 7
        ' 
        ' Label12
        ' 
        Label12.AutoSize = True
        Label12.Location = New Point(3, 159)
        Label12.Name = "Label12"
        Label12.Size = New Size(129, 20)
        Label12.TabIndex = 6
        Label12.Text = "Salaire (Dt/mois) :"
        ' 
        ' Label13
        ' 
        Label13.AutoSize = True
        Label13.Location = New Point(24, 127)
        Label13.Name = "Label13"
        Label13.Size = New Size(104, 20)
        Label13.TabIndex = 3
        Label13.Text = "Niveau étude :"
        ' 
        ' Label14
        ' 
        Label14.AutoSize = True
        Label14.Location = New Point(38, 88)
        Label14.Name = "Label14"
        Label14.Size = New Size(88, 20)
        Label14.TabIndex = 2
        Label14.Text = "Expérience :"
        ' 
        ' Label15
        ' 
        Label15.AutoSize = True
        Label15.Location = New Point(28, 51)
        Label15.Name = "Label15"
        Label15.Size = New Size(98, 20)
        Label15.TabIndex = 0
        Label15.Text = "Type contrat :"
        ' 
        ' Panel7
        ' 
        Panel7.BorderStyle = BorderStyle.FixedSingle
        Panel7.Controls.Add(DatePrisePoste)
        Panel7.Controls.Add(DateAnnonce)
        Panel7.Controls.Add(CmbStatutOffre)
        Panel7.Controls.Add(Label16)
        Panel7.Controls.Add(Label18)
        Panel7.Controls.Add(DateLimite)
        Panel7.Controls.Add(Label19)
        Panel7.Controls.Add(Label20)
        Panel7.Controls.Add(Label21)
        Panel7.Location = New Point(442, 140)
        Panel7.Name = "Panel7"
        Panel7.Size = New Size(393, 243)
        Panel7.TabIndex = 37
        ' 
        ' DatePrisePoste
        ' 
        DatePrisePoste.Location = New Point(137, 128)
        DatePrisePoste.Name = "DatePrisePoste"
        DatePrisePoste.Size = New Size(241, 27)
        DatePrisePoste.TabIndex = 15
        ' 
        ' DateAnnonce
        ' 
        DateAnnonce.Location = New Point(137, 53)
        DateAnnonce.Name = "DateAnnonce"
        DateAnnonce.Size = New Size(241, 27)
        DateAnnonce.TabIndex = 14
        ' 
        ' CmbStatutOffre
        ' 
        CmbStatutOffre.FormattingEnabled = True
        CmbStatutOffre.Items.AddRange(New Object() {"Actif", "Inactif", "Suspendu"})
        CmbStatutOffre.Location = New Point(137, 175)
        CmbStatutOffre.Name = "CmbStatutOffre"
        CmbStatutOffre.Size = New Size(208, 28)
        CmbStatutOffre.TabIndex = 13
        ' 
        ' Label16
        ' 
        Label16.AutoSize = True
        Label16.Font = New Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label16.ForeColor = Color.FromArgb(CByte(43), CByte(61), CByte(99))
        Label16.Location = New Point(13, 14)
        Label16.Name = "Label16"
        Label16.Size = New Size(47, 20)
        Label16.TabIndex = 10
        Label16.Text = "Dates"
        ' 
        ' Label18
        ' 
        Label18.AutoSize = True
        Label18.Location = New Point(33, 178)
        Label18.Name = "Label18"
        Label18.Size = New Size(91, 20)
        Label18.TabIndex = 6
        Label18.Text = "Statut offre :"
        ' 
        ' DateLimite
        ' 
        DateLimite.Location = New Point(137, 92)
        DateLimite.Name = "DateLimite"
        DateLimite.Size = New Size(241, 27)
        DateLimite.TabIndex = 5
        ' 
        ' Label19
        ' 
        Label19.AutoSize = True
        Label19.Location = New Point(15, 127)
        Label19.Name = "Label19"
        Label19.Size = New Size(109, 20)
        Label19.TabIndex = 3
        Label19.Text = "Prise de poste :"
        ' 
        ' Label20
        ' 
        Label20.AutoSize = True
        Label20.Location = New Point(26, 89)
        Label20.Name = "Label20"
        Label20.Size = New Size(98, 20)
        Label20.TabIndex = 2
        Label20.Text = "Date limitee :"
        ' 
        ' Label21
        ' 
        Label21.AutoSize = True
        Label21.Location = New Point(16, 53)
        Label21.Name = "Label21"
        Label21.Size = New Size(108, 20)
        Label21.TabIndex = 0
        Label21.Text = "Date annonce :"
        ' 
        ' Panel3
        ' 
        Panel3.BorderStyle = BorderStyle.FixedSingle
        Panel3.Controls.Add(CmbLieuTravail)
        Panel3.Controls.Add(CmbResponsable)
        Panel3.Controls.Add(Label9)
        Panel3.Controls.Add(Label8)
        Panel3.Controls.Add(CmbDepartement)
        Panel3.Controls.Add(Label7)
        Panel3.Controls.Add(TxtReference)
        Panel3.Controls.Add(Label6)
        Panel3.Controls.Add(Label5)
        Panel3.Controls.Add(TxtTitre)
        Panel3.Controls.Add(Label4)
        Panel3.Location = New Point(34, 140)
        Panel3.Name = "Panel3"
        Panel3.Size = New Size(370, 243)
        Panel3.TabIndex = 34
        ' 
        ' CmbLieuTravail
        ' 
        CmbLieuTravail.FormattingEnabled = True
        CmbLieuTravail.Items.AddRange(New Object() {"Femme", "Homme"})
        CmbLieuTravail.Location = New Point(125, 195)
        CmbLieuTravail.Name = "CmbLieuTravail"
        CmbLieuTravail.Size = New Size(208, 28)
        CmbLieuTravail.TabIndex = 12
        ' 
        ' CmbResponsable
        ' 
        CmbResponsable.FormattingEnabled = True
        CmbResponsable.Items.AddRange(New Object() {"Femme", "Homme"})
        CmbResponsable.Location = New Point(125, 161)
        CmbResponsable.Name = "CmbResponsable"
        CmbResponsable.Size = New Size(208, 28)
        CmbResponsable.TabIndex = 11
        ' 
        ' Label9
        ' 
        Label9.AutoSize = True
        Label9.Font = New Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label9.ForeColor = Color.FromArgb(CByte(43), CByte(61), CByte(99))
        Label9.Location = New Point(13, 14)
        Label9.Name = "Label9"
        Label9.Size = New Size(166, 20)
        Label9.TabIndex = 10
        Label9.Text = "Informations générales"
        ' 
        ' Label8
        ' 
        Label8.AutoSize = True
        Label8.Location = New Point(31, 203)
        Label8.Name = "Label8"
        Label8.Size = New Size(90, 20)
        Label8.TabIndex = 8
        Label8.Text = "Lieu Travail :"
        ' 
        ' CmbDepartement
        ' 
        CmbDepartement.FormattingEnabled = True
        CmbDepartement.Items.AddRange(New Object() {"Femme", "Homme"})
        CmbDepartement.Location = New Point(125, 127)
        CmbDepartement.Name = "CmbDepartement"
        CmbDepartement.Size = New Size(208, 28)
        CmbDepartement.TabIndex = 7
        ' 
        ' Label7
        ' 
        Label7.AutoSize = True
        Label7.Location = New Point(20, 164)
        Label7.Name = "Label7"
        Label7.Size = New Size(100, 20)
        Label7.TabIndex = 6
        Label7.Text = "Responsable :"
        ' 
        ' TxtReference
        ' 
        TxtReference.Location = New Point(125, 89)
        TxtReference.Name = "TxtReference"
        TxtReference.Size = New Size(208, 27)
        TxtReference.TabIndex = 4
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.Location = New Point(16, 127)
        Label6.Name = "Label6"
        Label6.Size = New Size(104, 20)
        Label6.TabIndex = 3
        Label6.Text = "Département :"
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Location = New Point(38, 92)
        Label5.Name = "Label5"
        Label5.Size = New Size(82, 20)
        Label5.TabIndex = 2
        Label5.Text = "Référence :"
        ' 
        ' TxtTitre
        ' 
        TxtTitre.Location = New Point(126, 53)
        TxtTitre.Name = "TxtTitre"
        TxtTitre.Size = New Size(208, 27)
        TxtTitre.TabIndex = 1
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Location = New Point(12, 53)
        Label4.Name = "Label4"
        Label4.Size = New Size(108, 20)
        Label4.TabIndex = 0
        Label4.Text = "Titre du poste :"
        ' 
        ' Panel14
        ' 
        Panel14.BackColor = Color.FromArgb(CByte(240), CByte(245), CByte(250))
        Panel14.BorderStyle = BorderStyle.FixedSingle
        Panel14.Controls.Add(LblTitre)
        Panel14.Location = New Point(-1, -1)
        Panel14.Name = "Panel14"
        Panel14.Size = New Size(1201, 117)
        Panel14.TabIndex = 33
        ' 
        ' LblTitre
        ' 
        LblTitre.AutoSize = True
        LblTitre.Font = New Font("Times New Roman", 19.8000011F, FontStyle.Bold)
        LblTitre.ForeColor = Color.FromArgb(CByte(43), CByte(61), CByte(99))
        LblTitre.Location = New Point(24, 35)
        LblTitre.Name = "LblTitre"
        LblTitre.Size = New Size(387, 38)
        LblTitre.TabIndex = 5
        LblTitre.Text = "📢 Ajouter offre d'emploi"
        ' 
        ' Panel1
        ' 
        Panel1.BorderStyle = BorderStyle.FixedSingle
        Panel1.Controls.Add(ChkListCompetences)
        Panel1.Controls.Add(Label1)
        Panel1.Location = New Point(866, 316)
        Panel1.Name = "Panel1"
        Panel1.Size = New Size(191, 243)
        Panel1.TabIndex = 35
        ' 
        ' ChkListCompetences
        ' 
        ChkListCompetences.FormattingEnabled = True
        ChkListCompetences.Items.AddRange(New Object() {"Python", "Java", "SQL", "React", "Excel"})
        ChkListCompetences.Location = New Point(30, 55)
        ChkListCompetences.Name = "ChkListCompetences"
        ChkListCompetences.Size = New Size(124, 158)
        ChkListCompetences.TabIndex = 17
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label1.ForeColor = Color.FromArgb(CByte(43), CByte(61), CByte(99))
        Label1.Location = New Point(7, 10)
        Label1.Name = "Label1"
        Label1.Size = New Size(160, 20)
        Label1.TabIndex = 16
        Label1.Text = "Compétences requises"
        ' 
        ' frmajoutoffre_recrutement
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(1080, 753)
        Controls.Add(Panel1)
        Controls.Add(BtnAnnuler)
        Controls.Add(BtnPublier)
        Controls.Add(BtnBrouillon)
        Controls.Add(Panel5)
        Controls.Add(Panel4)
        Controls.Add(Panel7)
        Controls.Add(Panel3)
        Controls.Add(Panel14)
        Name = "frmajoutoffre_recrutement"
        Text = "frmajoutoffre_recrutement"
        Panel5.ResumeLayout(False)
        Panel5.PerformLayout()
        Panel4.ResumeLayout(False)
        Panel4.PerformLayout()
        CType(NumNbPostes, ComponentModel.ISupportInitialize).EndInit()
        Panel7.ResumeLayout(False)
        Panel7.PerformLayout()
        Panel3.ResumeLayout(False)
        Panel3.PerformLayout()
        Panel14.ResumeLayout(False)
        Panel14.PerformLayout()
        Panel1.ResumeLayout(False)
        Panel1.PerformLayout()
        ResumeLayout(False)
    End Sub

    Friend WithEvents BtnAnnuler As Button
    Friend WithEvents BtnPublier As Button
    Friend WithEvents BtnBrouillon As Button
    Friend WithEvents Panel5 As Panel
    Friend WithEvents TxtProfil As TextBox
    Friend WithEvents Label22 As Label
    Friend WithEvents Label24 As Label
    Friend WithEvents TxtResponsabilites As TextBox
    Friend WithEvents Label25 As Label
    Friend WithEvents Label26 As Label
    Friend WithEvents TxtMission As TextBox
    Friend WithEvents Label27 As Label
    Friend WithEvents Panel4 As Panel
    Friend WithEvents TxtSalaire As TextBox
    Friend WithEvents Label11 As Label
    Friend WithEvents CmbTypeContrat As ComboBox
    Friend WithEvents Label12 As Label
    Friend WithEvents Label13 As Label
    Friend WithEvents Label14 As Label
    Friend WithEvents Label15 As Label
    Friend WithEvents Panel7 As Panel
    Friend WithEvents CmbStatutOffre As ComboBox
    Friend WithEvents Label16 As Label
    Friend WithEvents Label18 As Label
    Friend WithEvents DateLimite As DateTimePicker
    Friend WithEvents Label19 As Label
    Friend WithEvents Label20 As Label
    Friend WithEvents Label21 As Label
    Friend WithEvents Panel3 As Panel
    Friend WithEvents Label9 As Label
    Friend WithEvents Label8 As Label
    Friend WithEvents CmbDepartement As ComboBox
    Friend WithEvents Label7 As Label
    Friend WithEvents TxtReference As TextBox
    Friend WithEvents Label6 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents TxtTitre As TextBox
    Friend WithEvents Label4 As Label
    Friend WithEvents Panel14 As Panel
    Friend WithEvents LblTitre As Label
    Friend WithEvents CmbExperience As ComboBox
    Friend WithEvents Label10 As Label
    Friend WithEvents CmbLieuTravail As ComboBox
    Friend WithEvents CmbResponsable As ComboBox
    Friend WithEvents NumNbPostes As NumericUpDown
    Friend WithEvents CmbNiveauEtude As ComboBox
    Friend WithEvents DatePrisePoste As DateTimePicker
    Friend WithEvents DateAnnonce As DateTimePicker
    Friend WithEvents TxtAvantages As TextBox
    Friend WithEvents Panel1 As Panel
    Friend WithEvents ChkListCompetences As CheckedListBox
    Friend WithEvents Label1 As Label
End Class
