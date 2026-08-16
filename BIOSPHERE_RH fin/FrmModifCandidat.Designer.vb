<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmModifCandidat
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
        CmbNiveauEtude = New ComboBox()
        TxtCin = New TextBox()
        TxtTelephone = New TextBox()
        TxtPrenom = New TextBox()
        CmbPoste = New ComboBox()
        Label6 = New Label()
        Label4 = New Label()
        Label3 = New Label()
        BtnAnnuler = New Button()
        BtnEnregistrer = New Button()
        TxtDateNaissance = New DateTimePicker()
        NumExperience = New NumericUpDown()
        TxtCommentaire = New TextBox()
        Label2 = New Label()
        Label1 = New Label()
        CmbStatut = New ComboBox()
        Label10 = New Label()
        Label21 = New Label()
        Label22 = New Label()
        Label20 = New Label()
        TxtEmail = New TextBox()
        Label19 = New Label()
        TxtNom = New TextBox()
        Label23 = New Label()
        Panel14 = New Panel()
        Label35 = New Label()
        NpgsqlDataAdapter1 = New Npgsql.NpgsqlDataAdapter()
        DateTimePicker1 = New DateTimePicker()
        Label5 = New Label()
        DateTimePicker2 = New DateTimePicker()
        Label7 = New Label()
        CType(NumExperience, ComponentModel.ISupportInitialize).BeginInit()
        Panel14.SuspendLayout()
        SuspendLayout()
        ' 
        ' CmbNiveauEtude
        ' 
        CmbNiveauEtude.FormattingEnabled = True
        CmbNiveauEtude.Location = New Point(366, 350)
        CmbNiveauEtude.Name = "CmbNiveauEtude"
        CmbNiveauEtude.Size = New Size(251, 28)
        CmbNiveauEtude.TabIndex = 103
        ' 
        ' TxtCin
        ' 
        TxtCin.Location = New Point(366, 283)
        TxtCin.Name = "TxtCin"
        TxtCin.Size = New Size(251, 27)
        TxtCin.TabIndex = 102
        ' 
        ' TxtTelephone
        ' 
        TxtTelephone.Location = New Point(366, 214)
        TxtTelephone.Name = "TxtTelephone"
        TxtTelephone.Size = New Size(251, 27)
        TxtTelephone.TabIndex = 101
        ' 
        ' TxtPrenom
        ' 
        TxtPrenom.Location = New Point(366, 151)
        TxtPrenom.Name = "TxtPrenom"
        TxtPrenom.Size = New Size(251, 27)
        TxtPrenom.TabIndex = 100
        ' 
        ' CmbPoste
        ' 
        CmbPoste.FormattingEnabled = True
        CmbPoste.Location = New Point(40, 350)
        CmbPoste.Name = "CmbPoste"
        CmbPoste.Size = New Size(251, 28)
        CmbPoste.TabIndex = 99
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.Location = New Point(40, 548)
        Label6.Name = "Label6"
        Label6.Size = New Size(130, 20)
        Label6.TabIndex = 98
        Label6.Text = "Commentaire RH :"
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Location = New Point(40, 396)
        Label4.Name = "Label4"
        Label4.Size = New Size(124, 20)
        Label4.TabIndex = 96
        Label4.Text = "Expérience (ans) :"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Location = New Point(39, 325)
        Label3.Name = "Label3"
        Label3.Size = New Size(80, 20)
        Label3.TabIndex = 95
        Label3.Text = "Poste visé :"
        ' 
        ' BtnAnnuler
        ' 
        BtnAnnuler.Location = New Point(366, 655)
        BtnAnnuler.Name = "BtnAnnuler"
        BtnAnnuler.Size = New Size(148, 56)
        BtnAnnuler.TabIndex = 94
        BtnAnnuler.Text = "❌ Annuler"
        BtnAnnuler.UseVisualStyleBackColor = True
        ' 
        ' BtnEnregistrer
        ' 
        BtnEnregistrer.BackColor = Color.Green
        BtnEnregistrer.ForeColor = SystemColors.ButtonHighlight
        BtnEnregistrer.Location = New Point(175, 655)
        BtnEnregistrer.Name = "BtnEnregistrer"
        BtnEnregistrer.Size = New Size(148, 56)
        BtnEnregistrer.TabIndex = 93
        BtnEnregistrer.Text = "💾 Enregistrer"
        BtnEnregistrer.UseVisualStyleBackColor = False
        ' 
        ' TxtDateNaissance
        ' 
        TxtDateNaissance.Format = DateTimePickerFormat.Custom
        TxtDateNaissance.Location = New Point(40, 281)
        TxtDateNaissance.Name = "TxtDateNaissance"
        TxtDateNaissance.Size = New Size(250, 27)
        TxtDateNaissance.TabIndex = 92
        ' 
        ' NumExperience
        ' 
        NumExperience.Location = New Point(40, 419)
        NumExperience.Name = "NumExperience"
        NumExperience.Size = New Size(251, 27)
        NumExperience.TabIndex = 91
        ' 
        ' TxtCommentaire
        ' 
        TxtCommentaire.Location = New Point(40, 575)
        TxtCommentaire.Multiline = True
        TxtCommentaire.Name = "TxtCommentaire"
        TxtCommentaire.Size = New Size(577, 68)
        TxtCommentaire.TabIndex = 90
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Location = New Point(366, 325)
        Label2.Name = "Label2"
        Label2.Size = New Size(116, 20)
        Label2.TabIndex = 89
        Label2.Text = "Niveau d'étude :"
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Location = New Point(39, 256)
        Label1.Name = "Label1"
        Label1.Size = New Size(136, 20)
        Label1.TabIndex = 88
        Label1.Text = "Date de naissance :"
        ' 
        ' CmbStatut
        ' 
        CmbStatut.FormattingEnabled = True
        CmbStatut.Location = New Point(366, 418)
        CmbStatut.Name = "CmbStatut"
        CmbStatut.Size = New Size(251, 28)
        CmbStatut.TabIndex = 87
        ' 
        ' Label10
        ' 
        Label10.AutoSize = True
        Label10.Location = New Point(366, 396)
        Label10.Name = "Label10"
        Label10.Size = New Size(55, 20)
        Label10.TabIndex = 86
        Label10.Text = "Statut :"
        ' 
        ' Label21
        ' 
        Label21.AutoSize = True
        Label21.Location = New Point(366, 256)
        Label21.Name = "Label21"
        Label21.Size = New Size(40, 20)
        Label21.TabIndex = 84
        Label21.Text = "CIN :"
        ' 
        ' Label22
        ' 
        Label22.AutoSize = True
        Label22.Location = New Point(366, 191)
        Label22.Name = "Label22"
        Label22.Size = New Size(85, 20)
        Label22.TabIndex = 83
        Label22.Text = "Téléphone :"
        ' 
        ' Label20
        ' 
        Label20.AutoSize = True
        Label20.Location = New Point(366, 125)
        Label20.Name = "Label20"
        Label20.Size = New Size(67, 20)
        Label20.TabIndex = 82
        Label20.Text = "Prénom :"
        ' 
        ' TxtEmail
        ' 
        TxtEmail.Location = New Point(39, 214)
        TxtEmail.Name = "TxtEmail"
        TxtEmail.Size = New Size(251, 27)
        TxtEmail.TabIndex = 81
        ' 
        ' Label19
        ' 
        Label19.AutoSize = True
        Label19.Location = New Point(39, 191)
        Label19.Name = "Label19"
        Label19.Size = New Size(53, 20)
        Label19.TabIndex = 80
        Label19.Text = "Email :"
        ' 
        ' TxtNom
        ' 
        TxtNom.Location = New Point(39, 151)
        TxtNom.Name = "TxtNom"
        TxtNom.Size = New Size(251, 27)
        TxtNom.TabIndex = 79
        ' 
        ' Label23
        ' 
        Label23.AutoSize = True
        Label23.Location = New Point(39, 125)
        Label23.Name = "Label23"
        Label23.Size = New Size(49, 20)
        Label23.TabIndex = 78
        Label23.Text = "Nom :"
        ' 
        ' Panel14
        ' 
        Panel14.BackColor = Color.FromArgb(CByte(240), CByte(245), CByte(250))
        Panel14.BorderStyle = BorderStyle.FixedSingle
        Panel14.Controls.Add(Label35)
        Panel14.Location = New Point(-3, -3)
        Panel14.Name = "Panel14"
        Panel14.Size = New Size(1201, 117)
        Panel14.TabIndex = 77
        ' 
        ' Label35
        ' 
        Label35.AutoSize = True
        Label35.Font = New Font("Times New Roman", 19.8000011F, FontStyle.Bold)
        Label35.ForeColor = Color.FromArgb(CByte(43), CByte(61), CByte(99))
        Label35.Location = New Point(24, 35)
        Label35.Name = "Label35"
        Label35.Size = New Size(391, 38)
        Label35.TabIndex = 5
        Label35.Text = "🔄 👤 Modifier  Candidat"
        ' 
        ' NpgsqlDataAdapter1
        ' 
        NpgsqlDataAdapter1.DeleteCommand = Nothing
        NpgsqlDataAdapter1.InsertCommand = Nothing
        NpgsqlDataAdapter1.SelectCommand = Nothing
        NpgsqlDataAdapter1.UpdateCommand = Nothing
        ' 
        ' DateTimePicker1
        ' 
        DateTimePicker1.Format = DateTimePickerFormat.Custom
        DateTimePicker1.Location = New Point(41, 495)
        DateTimePicker1.Name = "DateTimePicker1"
        DateTimePicker1.Size = New Size(250, 27)
        DateTimePicker1.TabIndex = 105
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Location = New Point(40, 470)
        Label5.Name = "Label5"
        Label5.Size = New Size(111, 20)
        Label5.TabIndex = 104
        Label5.Text = "Date entretien :"
        ' 
        ' DateTimePicker2
        ' 
        DateTimePicker2.Format = DateTimePickerFormat.Custom
        DateTimePicker2.Location = New Point(367, 495)
        DateTimePicker2.Name = "DateTimePicker2"
        DateTimePicker2.Size = New Size(250, 27)
        DateTimePicker2.TabIndex = 107
        ' 
        ' Label7
        ' 
        Label7.AutoSize = True
        Label7.Location = New Point(366, 470)
        Label7.Name = "Label7"
        Label7.Size = New Size(131, 20)
        Label7.TabIndex = 106
        Label7.Text = "Date candidature :"
        ' 
        ' FrmModifCandidat
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(728, 749)
        Controls.Add(DateTimePicker2)
        Controls.Add(Label7)
        Controls.Add(DateTimePicker1)
        Controls.Add(Label5)
        Controls.Add(CmbNiveauEtude)
        Controls.Add(TxtCin)
        Controls.Add(TxtTelephone)
        Controls.Add(TxtPrenom)
        Controls.Add(CmbPoste)
        Controls.Add(Label6)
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
        Controls.Add(Label21)
        Controls.Add(Label22)
        Controls.Add(Label20)
        Controls.Add(TxtEmail)
        Controls.Add(Label19)
        Controls.Add(TxtNom)
        Controls.Add(Label23)
        Controls.Add(Panel14)
        Name = "FrmModifCandidat"
        Text = "FrmModifCandidat"
        CType(NumExperience, ComponentModel.ISupportInitialize).EndInit()
        Panel14.ResumeLayout(False)
        Panel14.PerformLayout()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents CmbNiveauEtude As ComboBox
    Friend WithEvents TxtCin As TextBox
    Friend WithEvents TxtTelephone As TextBox
    Friend WithEvents TxtPrenom As TextBox
    Friend WithEvents CmbPoste As ComboBox
    Friend WithEvents Label6 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents BtnAnnuler As Button
    Friend WithEvents BtnEnregistrer As Button
    Friend WithEvents TxtDateNaissance As DateTimePicker
    Friend WithEvents NumExperience As NumericUpDown
    Friend WithEvents TxtCommentaire As TextBox
    Friend WithEvents Label2 As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents CmbStatut As ComboBox
    Friend WithEvents Label10 As Label
    Friend WithEvents Label21 As Label
    Friend WithEvents Label22 As Label
    Friend WithEvents Label20 As Label
    Friend WithEvents TxtEmail As TextBox
    Friend WithEvents Label19 As Label
    Friend WithEvents TxtNom As TextBox
    Friend WithEvents Label23 As Label
    Friend WithEvents Panel14 As Panel
    Friend WithEvents Label35 As Label
    Friend WithEvents NpgsqlDataAdapter1 As Npgsql.NpgsqlDataAdapter
    Friend WithEvents DateTimePicker1 As DateTimePicker
    Friend WithEvents Label5 As Label
    Friend WithEvents DateTimePicker2 As DateTimePicker
    Friend WithEvents Label7 As Label
End Class
