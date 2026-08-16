<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmNouveauCandidat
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
        BtnEnregistrer = New Button()
        TxtDateNaissance = New DateTimePicker()
        NumExperience = New NumericUpDown()
        TxtCommentaire = New TextBox()
        Label2 = New Label()
        Label1 = New Label()
        CmbStatut = New ComboBox()
        Label10 = New Label()
        TxtCompetences = New TextBox()
        Label21 = New Label()
        Label22 = New Label()
        Label20 = New Label()
        TxtEmail = New TextBox()
        Label19 = New Label()
        TxtNom = New TextBox()
        Label23 = New Label()
        Panel14 = New Panel()
        Label35 = New Label()
        Label3 = New Label()
        Label4 = New Label()
        Label5 = New Label()
        Label6 = New Label()
        CmbPoste = New ComboBox()
        TxtPrenom = New TextBox()
        TxtTelephone = New TextBox()
        TxtCin = New TextBox()
        CmbNiveauEtude = New ComboBox()
        CType(NumExperience, ComponentModel.ISupportInitialize).BeginInit()
        Panel14.SuspendLayout()
        SuspendLayout()
        ' 
        ' BtnAnnuler
        ' 
        BtnAnnuler.Location = New Point(364, 684)
        BtnAnnuler.Name = "BtnAnnuler"
        BtnAnnuler.Size = New Size(148, 56)
        BtnAnnuler.TabIndex = 67
        BtnAnnuler.Text = "❌ Annuler"
        BtnAnnuler.UseVisualStyleBackColor = True
        ' 
        ' BtnEnregistrer
        ' 
        BtnEnregistrer.BackColor = Color.Green
        BtnEnregistrer.ForeColor = SystemColors.ButtonHighlight
        BtnEnregistrer.Location = New Point(173, 684)
        BtnEnregistrer.Name = "BtnEnregistrer"
        BtnEnregistrer.Size = New Size(148, 56)
        BtnEnregistrer.TabIndex = 66
        BtnEnregistrer.Text = "💾 Enregistrer"
        BtnEnregistrer.UseVisualStyleBackColor = False
        ' 
        ' TxtDateNaissance
        ' 
        TxtDateNaissance.Format = DateTimePickerFormat.Custom
        TxtDateNaissance.Location = New Point(38, 281)
        TxtDateNaissance.Name = "TxtDateNaissance"
        TxtDateNaissance.Size = New Size(250, 27)
        TxtDateNaissance.TabIndex = 64
        ' 
        ' NumExperience
        ' 
        NumExperience.Location = New Point(38, 419)
        NumExperience.Name = "NumExperience"
        NumExperience.Size = New Size(251, 27)
        NumExperience.TabIndex = 63
        ' 
        ' TxtCommentaire
        ' 
        TxtCommentaire.Location = New Point(38, 593)
        TxtCommentaire.Multiline = True
        TxtCommentaire.Name = "TxtCommentaire"
        TxtCommentaire.Size = New Size(577, 68)
        TxtCommentaire.TabIndex = 62
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Location = New Point(364, 325)
        Label2.Name = "Label2"
        Label2.Size = New Size(116, 20)
        Label2.TabIndex = 61
        Label2.Text = "Niveau d'étude :"
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Location = New Point(37, 256)
        Label1.Name = "Label1"
        Label1.Size = New Size(136, 20)
        Label1.TabIndex = 60
        Label1.Text = "Date de naissance :"
        ' 
        ' CmbStatut
        ' 
        CmbStatut.FormattingEnabled = True
        CmbStatut.Location = New Point(364, 418)
        CmbStatut.Name = "CmbStatut"
        CmbStatut.Size = New Size(251, 28)
        CmbStatut.TabIndex = 59
        ' 
        ' Label10
        ' 
        Label10.AutoSize = True
        Label10.Location = New Point(364, 396)
        Label10.Name = "Label10"
        Label10.Size = New Size(55, 20)
        Label10.TabIndex = 58
        Label10.Text = "Statut :"
        ' 
        ' TxtCompetences
        ' 
        TxtCompetences.Location = New Point(38, 491)
        TxtCompetences.Multiline = True
        TxtCompetences.Name = "TxtCompetences"
        TxtCompetences.Size = New Size(577, 60)
        TxtCompetences.TabIndex = 57
        ' 
        ' Label21
        ' 
        Label21.AutoSize = True
        Label21.Location = New Point(364, 256)
        Label21.Name = "Label21"
        Label21.Size = New Size(40, 20)
        Label21.TabIndex = 56
        Label21.Text = "CIN :"
        ' 
        ' Label22
        ' 
        Label22.AutoSize = True
        Label22.Location = New Point(364, 191)
        Label22.Name = "Label22"
        Label22.Size = New Size(85, 20)
        Label22.TabIndex = 55
        Label22.Text = "Téléphone :"
        ' 
        ' Label20
        ' 
        Label20.AutoSize = True
        Label20.Location = New Point(364, 125)
        Label20.Name = "Label20"
        Label20.Size = New Size(67, 20)
        Label20.TabIndex = 54
        Label20.Text = "Prénom :"
        ' 
        ' TxtEmail
        ' 
        TxtEmail.Location = New Point(37, 214)
        TxtEmail.Name = "TxtEmail"
        TxtEmail.Size = New Size(251, 27)
        TxtEmail.TabIndex = 53
        ' 
        ' Label19
        ' 
        Label19.AutoSize = True
        Label19.Location = New Point(37, 191)
        Label19.Name = "Label19"
        Label19.Size = New Size(53, 20)
        Label19.TabIndex = 52
        Label19.Text = "Email :"
        ' 
        ' TxtNom
        ' 
        TxtNom.Location = New Point(37, 151)
        TxtNom.Name = "TxtNom"
        TxtNom.Size = New Size(251, 27)
        TxtNom.TabIndex = 51
        ' 
        ' Label23
        ' 
        Label23.AutoSize = True
        Label23.Location = New Point(37, 125)
        Label23.Name = "Label23"
        Label23.Size = New Size(49, 20)
        Label23.TabIndex = 50
        Label23.Text = "Nom :"
        ' 
        ' Panel14
        ' 
        Panel14.BackColor = Color.FromArgb(CByte(240), CByte(245), CByte(250))
        Panel14.BorderStyle = BorderStyle.FixedSingle
        Panel14.Controls.Add(Label35)
        Panel14.Location = New Point(-5, -3)
        Panel14.Name = "Panel14"
        Panel14.Size = New Size(1201, 117)
        Panel14.TabIndex = 49
        ' 
        ' Label35
        ' 
        Label35.AutoSize = True
        Label35.Font = New Font("Times New Roman", 19.8000011F, FontStyle.Bold)
        Label35.ForeColor = Color.FromArgb(CByte(43), CByte(61), CByte(99))
        Label35.Location = New Point(24, 35)
        Label35.Name = "Label35"
        Label35.Size = New Size(301, 38)
        Label35.TabIndex = 5
        Label35.Text = "+ Nouvel  Candidat"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Location = New Point(37, 325)
        Label3.Name = "Label3"
        Label3.Size = New Size(80, 20)
        Label3.TabIndex = 68
        Label3.Text = "Poste visé :"
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Location = New Point(38, 396)
        Label4.Name = "Label4"
        Label4.Size = New Size(124, 20)
        Label4.TabIndex = 69
        Label4.Text = "Expérience (ans) :"
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Location = New Point(38, 460)
        Label5.Name = "Label5"
        Label5.Size = New Size(106, 20)
        Label5.TabIndex = 70
        Label5.Text = "Compétences :"
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.Location = New Point(38, 566)
        Label6.Name = "Label6"
        Label6.Size = New Size(130, 20)
        Label6.TabIndex = 71
        Label6.Text = "Commentaire RH :"
        ' 
        ' CmbPoste
        ' 
        CmbPoste.FormattingEnabled = True
        CmbPoste.Location = New Point(38, 350)
        CmbPoste.Name = "CmbPoste"
        CmbPoste.Size = New Size(251, 28)
        CmbPoste.TabIndex = 72
        ' 
        ' TxtPrenom
        ' 
        TxtPrenom.Location = New Point(364, 151)
        TxtPrenom.Name = "TxtPrenom"
        TxtPrenom.Size = New Size(251, 27)
        TxtPrenom.TabIndex = 73
        ' 
        ' TxtTelephone
        ' 
        TxtTelephone.Location = New Point(364, 214)
        TxtTelephone.Name = "TxtTelephone"
        TxtTelephone.Size = New Size(251, 27)
        TxtTelephone.TabIndex = 74
        ' 
        ' TxtCin
        ' 
        TxtCin.Location = New Point(364, 283)
        TxtCin.Name = "TxtCin"
        TxtCin.Size = New Size(251, 27)
        TxtCin.TabIndex = 75
        ' 
        ' CmbNiveauEtude
        ' 
        CmbNiveauEtude.FormattingEnabled = True
        CmbNiveauEtude.Location = New Point(364, 350)
        CmbNiveauEtude.Name = "CmbNiveauEtude"
        CmbNiveauEtude.Size = New Size(251, 28)
        CmbNiveauEtude.TabIndex = 76
        ' 
        ' FrmNouveauCandidat
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.FromArgb(CByte(240), CByte(245), CByte(250))
        ClientSize = New Size(742, 759)
        Controls.Add(CmbNiveauEtude)
        Controls.Add(TxtCin)
        Controls.Add(TxtTelephone)
        Controls.Add(TxtPrenom)
        Controls.Add(CmbPoste)
        Controls.Add(Label6)
        Controls.Add(Label5)
        Controls.Add(Label4)
        Controls.Add(Label3)
        Controls.Add(BtnAnnuler)
        Controls.Add(BtnEnregistrer)
        Controls.Add(TxtDateNaissance)
        Controls.Add(NumExperience)
        Controls.Add(TxtCommentaire)
        Controls.Add(Label2)
        Controls.Add(Label1)
        Controls.Add(CmbStatut)
        Controls.Add(Label10)
        Controls.Add(TxtCompetences)
        Controls.Add(Label21)
        Controls.Add(Label22)
        Controls.Add(Label20)
        Controls.Add(TxtEmail)
        Controls.Add(Label19)
        Controls.Add(TxtNom)
        Controls.Add(Label23)
        Controls.Add(Panel14)
        Name = "FrmNouveauCandidat"
        Text = "FrmNouveauCandidat"
        CType(NumExperience, ComponentModel.ISupportInitialize).EndInit()
        Panel14.ResumeLayout(False)
        Panel14.PerformLayout()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents BtnAnnuler As Button
    Friend WithEvents BtnEnregistrer As Button
    Friend WithEvents TxtDateNaissance As DateTimePicker
    Friend WithEvents NumExperience As NumericUpDown
    Friend WithEvents TxtCommentaire As TextBox
    Friend WithEvents Label2 As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents CmbStatut As ComboBox
    Friend WithEvents Label10 As Label
    Friend WithEvents TxtCompetences As TextBox
    Friend WithEvents Label21 As Label
    Friend WithEvents Label22 As Label
    Friend WithEvents Label20 As Label
    Friend WithEvents TxtEmail As TextBox
    Friend WithEvents Label19 As Label
    Friend WithEvents TxtNom As TextBox
    Friend WithEvents Label23 As Label
    Friend WithEvents Panel14 As Panel
    Friend WithEvents Label35 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents CmbPoste As ComboBox
    Friend WithEvents TxtPrenom As TextBox
    Friend WithEvents TxtTelephone As TextBox
    Friend WithEvents TxtCin As TextBox
    Friend WithEvents CmbNiveauEtude As ComboBox
End Class
