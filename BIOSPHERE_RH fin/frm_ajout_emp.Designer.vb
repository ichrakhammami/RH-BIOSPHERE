<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frm_ajout_emp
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
        Panel14 = New Panel()
        Label35 = New Label()
        Button4 = New Button()
        Button6 = New Button()
        Button7 = New Button()
        Panel5 = New Panel()
        TxtPoste = New TextBox()
        Label22 = New Label()
        Txtsolde = New TextBox()
        Label23 = New Label()
        CmbResposable = New ComboBox()
        Label24 = New Label()
        Label25 = New Label()
        Label26 = New Label()
        TextBox12 = New TextBox()
        Label27 = New Label()
        TxtMatricule = New Panel()
        Label10 = New Label()
        txtEmail = New TextBox()
        txtAdresse = New TextBox()
        txtTelephone = New TextBox()
        Label13 = New Label()
        Label14 = New Label()
        Label15 = New Label()
        Panel7 = New Panel()
        CmbStatut = New ComboBox()
        TxtSalaire = New TextBox()
        Label16 = New Label()
        CmbTypeContrat = New ComboBox()
        Label18 = New Label()
        DtpEmbauche = New DateTimePicker()
        Label19 = New Label()
        Label20 = New Label()
        Label21 = New Label()
        Panel3 = New Panel()
        Label9 = New Label()
        TxtCIN = New TextBox()
        Label8 = New Label()
        CmbSexe = New ComboBox()
        Label7 = New Label()
        DtpNaissance = New DateTimePicker()
        TxtPrenom = New TextBox()
        Label6 = New Label()
        Label5 = New Label()
        TxtNom = New TextBox()
        Label4 = New Label()
        ComboBox1 = New ComboBox()
        Panel14.SuspendLayout()
        Panel5.SuspendLayout()
        TxtMatricule.SuspendLayout()
        Panel7.SuspendLayout()
        Panel3.SuspendLayout()
        SuspendLayout()
        ' 
        ' Panel14
        ' 
        Panel14.BackColor = Color.FromArgb(CByte(240), CByte(245), CByte(250))
        Panel14.BorderStyle = BorderStyle.FixedSingle
        Panel14.Controls.Add(Label35)
        Panel14.Location = New Point(-1, -6)
        Panel14.Name = "Panel14"
        Panel14.Size = New Size(1201, 117)
        Panel14.TabIndex = 26
        ' 
        ' Label35
        ' 
        Label35.AutoSize = True
        Label35.Font = New Font("Times New Roman", 19.8000011F, FontStyle.Bold)
        Label35.ForeColor = Color.FromArgb(CByte(43), CByte(61), CByte(99))
        Label35.Location = New Point(24, 35)
        Label35.Name = "Label35"
        Label35.Size = New Size(397, 38)
        Label35.TabIndex = 5
        Label35.Text = "+👤 Ajouter un employé   "
        ' 
        ' Button4
        ' 
        Button4.BackColor = Color.Green
        Button4.ForeColor = SystemColors.ButtonHighlight
        Button4.Location = New Point(314, 691)
        Button4.Name = "Button4"
        Button4.Size = New Size(125, 35)
        Button4.TabIndex = 30
        Button4.Text = "💾 Enregistrer"
        Button4.UseVisualStyleBackColor = False
        ' 
        ' Button6
        ' 
        Button6.Location = New Point(484, 691)
        Button6.Name = "Button6"
        Button6.Size = New Size(125, 35)
        Button6.TabIndex = 31
        Button6.Text = "🔄 Réinitialiser"
        Button6.UseVisualStyleBackColor = True
        ' 
        ' Button7
        ' 
        Button7.Location = New Point(641, 691)
        Button7.Name = "Button7"
        Button7.Size = New Size(125, 35)
        Button7.TabIndex = 32
        Button7.Text = "❌ Annuler"
        Button7.UseVisualStyleBackColor = True
        ' 
        ' Panel5
        ' 
        Panel5.BorderStyle = BorderStyle.FixedSingle
        Panel5.Controls.Add(ComboBox1)
        Panel5.Controls.Add(TxtPoste)
        Panel5.Controls.Add(Label22)
        Panel5.Controls.Add(Txtsolde)
        Panel5.Controls.Add(Label23)
        Panel5.Controls.Add(CmbResposable)
        Panel5.Controls.Add(Label24)
        Panel5.Controls.Add(Label25)
        Panel5.Controls.Add(Label26)
        Panel5.Controls.Add(TextBox12)
        Panel5.Controls.Add(Label27)
        Panel5.Location = New Point(534, 419)
        Panel5.Name = "Panel5"
        Panel5.Size = New Size(393, 243)
        Panel5.TabIndex = 49
        ' 
        ' TxtPoste
        ' 
        TxtPoste.Location = New Point(110, 124)
        TxtPoste.Name = "TxtPoste"
        TxtPoste.Size = New Size(208, 27)
        TxtPoste.TabIndex = 11
        ' 
        ' Label22
        ' 
        Label22.AutoSize = True
        Label22.Font = New Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label22.ForeColor = Color.FromArgb(CByte(43), CByte(61), CByte(99))
        Label22.Location = New Point(13, 14)
        Label22.Name = "Label22"
        Label22.Size = New Size(212, 20)
        Label22.TabIndex = 10
        Label22.Text = "💼 Informations personnelles"
        ' 
        ' Txtsolde
        ' 
        Txtsolde.Location = New Point(110, 201)
        Txtsolde.Name = "Txtsolde"
        Txtsolde.Size = New Size(208, 27)
        Txtsolde.TabIndex = 9
        ' 
        ' Label23
        ' 
        Label23.AutoSize = True
        Label23.Location = New Point(5, 208)
        Label23.Name = "Label23"
        Label23.Size = New Size(101, 20)
        Label23.TabIndex = 8
        Label23.Text = "Solde Congé :"
        ' 
        ' CmbResposable
        ' 
        CmbResposable.FormattingEnabled = True
        CmbResposable.Items.AddRange(New Object() {"Femme", "Homme"})
        CmbResposable.Location = New Point(110, 159)
        CmbResposable.Name = "CmbResposable"
        CmbResposable.Size = New Size(208, 28)
        CmbResposable.TabIndex = 7
        ' 
        ' Label24
        ' 
        Label24.AutoSize = True
        Label24.Location = New Point(5, 162)
        Label24.Name = "Label24"
        Label24.Size = New Size(100, 20)
        Label24.TabIndex = 6
        Label24.Text = "Responsable :"
        ' 
        ' Label25
        ' 
        Label25.AutoSize = True
        Label25.Location = New Point(29, 127)
        Label25.Name = "Label25"
        Label25.Size = New Size(51, 20)
        Label25.TabIndex = 3
        Label25.Text = "Poste :"
        ' 
        ' Label26
        ' 
        Label26.AutoSize = True
        Label26.Location = New Point(3, 92)
        Label26.Name = "Label26"
        Label26.Size = New Size(104, 20)
        Label26.TabIndex = 2
        Label26.Text = "Département :"
        ' 
        ' TextBox12
        ' 
        TextBox12.Location = New Point(110, 44)
        TextBox12.Name = "TextBox12"
        TextBox12.Size = New Size(208, 27)
        TextBox12.TabIndex = 1
        ' 
        ' Label27
        ' 
        Label27.AutoSize = True
        Label27.Location = New Point(15, 51)
        Label27.Name = "Label27"
        Label27.Size = New Size(78, 20)
        Label27.TabIndex = 0
        Label27.Text = "Matricule :"
        ' 
        ' TxtMatricule
        ' 
        TxtMatricule.BorderStyle = BorderStyle.FixedSingle
        TxtMatricule.Controls.Add(Label10)
        TxtMatricule.Controls.Add(txtEmail)
        TxtMatricule.Controls.Add(txtAdresse)
        TxtMatricule.Controls.Add(txtTelephone)
        TxtMatricule.Controls.Add(Label13)
        TxtMatricule.Controls.Add(Label14)
        TxtMatricule.Controls.Add(Label15)
        TxtMatricule.Location = New Point(128, 419)
        TxtMatricule.Name = "TxtMatricule"
        TxtMatricule.Size = New Size(370, 243)
        TxtMatricule.TabIndex = 50
        ' 
        ' Label10
        ' 
        Label10.AutoSize = True
        Label10.Font = New Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label10.ForeColor = Color.FromArgb(CByte(43), CByte(61), CByte(99))
        Label10.Location = New Point(22, 14)
        Label10.Name = "Label10"
        Label10.Size = New Size(126, 20)
        Label10.TabIndex = 11
        Label10.Text = "📞 Coordonnées"
        ' 
        ' txtEmail
        ' 
        txtEmail.Location = New Point(95, 48)
        txtEmail.Name = "txtEmail"
        txtEmail.Size = New Size(208, 27)
        txtEmail.TabIndex = 10
        ' 
        ' txtAdresse
        ' 
        txtAdresse.Location = New Point(93, 130)
        txtAdresse.Multiline = True
        txtAdresse.Name = "txtAdresse"
        txtAdresse.Size = New Size(208, 69)
        txtAdresse.TabIndex = 9
        ' 
        ' txtTelephone
        ' 
        txtTelephone.Location = New Point(95, 89)
        txtTelephone.Name = "txtTelephone"
        txtTelephone.Size = New Size(208, 27)
        txtTelephone.TabIndex = 4
        ' 
        ' Label13
        ' 
        Label13.AutoSize = True
        Label13.Location = New Point(12, 126)
        Label13.Name = "Label13"
        Label13.Size = New Size(68, 20)
        Label13.TabIndex = 3
        Label13.Text = "Adresse :"
        ' 
        ' Label14
        ' 
        Label14.AutoSize = True
        Label14.Location = New Point(-1, 92)
        Label14.Name = "Label14"
        Label14.Size = New Size(85, 20)
        Label14.TabIndex = 2
        Label14.Text = "Téléphone :"
        ' 
        ' Label15
        ' 
        Label15.AutoSize = True
        Label15.Location = New Point(31, 53)
        Label15.Name = "Label15"
        Label15.Size = New Size(53, 20)
        Label15.TabIndex = 0
        Label15.Text = "Email :"
        ' 
        ' Panel7
        ' 
        Panel7.BorderStyle = BorderStyle.FixedSingle
        Panel7.Controls.Add(CmbStatut)
        Panel7.Controls.Add(TxtSalaire)
        Panel7.Controls.Add(Label16)
        Panel7.Controls.Add(CmbTypeContrat)
        Panel7.Controls.Add(Label18)
        Panel7.Controls.Add(DtpEmbauche)
        Panel7.Controls.Add(Label19)
        Panel7.Controls.Add(Label20)
        Panel7.Controls.Add(Label21)
        Panel7.Location = New Point(534, 145)
        Panel7.Name = "Panel7"
        Panel7.Size = New Size(393, 243)
        Panel7.TabIndex = 51
        ' 
        ' CmbStatut
        ' 
        CmbStatut.FormattingEnabled = True
        CmbStatut.Location = New Point(137, 175)
        CmbStatut.Name = "CmbStatut"
        CmbStatut.Size = New Size(208, 28)
        CmbStatut.TabIndex = 13
        ' 
        ' TxtSalaire
        ' 
        TxtSalaire.Location = New Point(137, 131)
        TxtSalaire.Name = "TxtSalaire"
        TxtSalaire.Size = New Size(208, 27)
        TxtSalaire.TabIndex = 12
        ' 
        ' Label16
        ' 
        Label16.AutoSize = True
        Label16.Font = New Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label16.ForeColor = Color.FromArgb(CByte(43), CByte(61), CByte(99))
        Label16.Location = New Point(13, 14)
        Label16.Name = "Label16"
        Label16.Size = New Size(197, 20)
        Label16.TabIndex = 10
        Label16.Text = "📄 Informations du contrat"
        ' 
        ' CmbTypeContrat
        ' 
        CmbTypeContrat.FormattingEnabled = True
        CmbTypeContrat.Location = New Point(137, 50)
        CmbTypeContrat.Name = "CmbTypeContrat"
        CmbTypeContrat.Size = New Size(208, 28)
        CmbTypeContrat.TabIndex = 7
        ' 
        ' Label18
        ' 
        Label18.AutoSize = True
        Label18.Location = New Point(73, 178)
        Label18.Name = "Label18"
        Label18.Size = New Size(55, 20)
        Label18.TabIndex = 6
        Label18.Text = "Statut :"
        ' 
        ' DtpEmbauche
        ' 
        DtpEmbauche.Location = New Point(137, 92)
        DtpEmbauche.Name = "DtpEmbauche"
        DtpEmbauche.Size = New Size(241, 27)
        DtpEmbauche.TabIndex = 5
        ' 
        ' Label19
        ' 
        Label19.AutoSize = True
        Label19.Location = New Point(67, 134)
        Label19.Name = "Label19"
        Label19.Size = New Size(61, 20)
        Label19.TabIndex = 3
        Label19.Text = "Salaire :"
        ' 
        ' Label20
        ' 
        Label20.AutoSize = True
        Label20.Location = New Point(24, 96)
        Label20.Name = "Label20"
        Label20.Size = New Size(104, 20)
        Label20.TabIndex = 2
        Label20.Text = "Dt.embauche :"
        ' 
        ' Label21
        ' 
        Label21.AutoSize = True
        Label21.Location = New Point(31, 53)
        Label21.Name = "Label21"
        Label21.Size = New Size(100, 20)
        Label21.TabIndex = 0
        Label21.Text = "Type Contrat :"
        ' 
        ' Panel3
        ' 
        Panel3.BorderStyle = BorderStyle.FixedSingle
        Panel3.Controls.Add(Label9)
        Panel3.Controls.Add(TxtCIN)
        Panel3.Controls.Add(Label8)
        Panel3.Controls.Add(CmbSexe)
        Panel3.Controls.Add(Label7)
        Panel3.Controls.Add(DtpNaissance)
        Panel3.Controls.Add(TxtPrenom)
        Panel3.Controls.Add(Label6)
        Panel3.Controls.Add(Label5)
        Panel3.Controls.Add(TxtNom)
        Panel3.Controls.Add(Label4)
        Panel3.Location = New Point(126, 145)
        Panel3.Name = "Panel3"
        Panel3.Size = New Size(370, 243)
        Panel3.TabIndex = 48
        ' 
        ' Label9
        ' 
        Label9.AutoSize = True
        Label9.Font = New Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label9.ForeColor = Color.FromArgb(CByte(43), CByte(61), CByte(99))
        Label9.Location = New Point(13, 14)
        Label9.Name = "Label9"
        Label9.Size = New Size(208, 20)
        Label9.TabIndex = 10
        Label9.Text = "👤Informations personnelles"
        ' 
        ' TxtCIN
        ' 
        TxtCIN.Location = New Point(95, 201)
        TxtCIN.Name = "TxtCIN"
        TxtCIN.Size = New Size(208, 27)
        TxtCIN.TabIndex = 9
        ' 
        ' Label8
        ' 
        Label8.AutoSize = True
        Label8.Location = New Point(31, 203)
        Label8.Name = "Label8"
        Label8.Size = New Size(40, 20)
        Label8.TabIndex = 8
        Label8.Text = "CIN :"
        ' 
        ' CmbSexe
        ' 
        CmbSexe.FormattingEnabled = True
        CmbSexe.Location = New Point(95, 159)
        CmbSexe.Name = "CmbSexe"
        CmbSexe.Size = New Size(208, 28)
        CmbSexe.TabIndex = 7
        ' 
        ' Label7
        ' 
        Label7.AutoSize = True
        Label7.Location = New Point(33, 162)
        Label7.Name = "Label7"
        Label7.Size = New Size(47, 20)
        Label7.TabIndex = 6
        Label7.Text = "Sexe :"
        ' 
        ' DtpNaissance
        ' 
        DtpNaissance.Location = New Point(123, 126)
        DtpNaissance.Name = "DtpNaissance"
        DtpNaissance.Size = New Size(241, 27)
        DtpNaissance.TabIndex = 5
        ' 
        ' TxtPrenom
        ' 
        TxtPrenom.Location = New Point(95, 89)
        TxtPrenom.Name = "TxtPrenom"
        TxtPrenom.Size = New Size(208, 27)
        TxtPrenom.TabIndex = 4
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.Location = New Point(5, 127)
        Label6.Name = "Label6"
        Label6.Size = New Size(115, 20)
        Label6.TabIndex = 3
        Label6.Text = "Date naissance :"
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Location = New Point(24, 92)
        Label5.Name = "Label5"
        Label5.Size = New Size(67, 20)
        Label5.TabIndex = 2
        Label5.Text = "Prénom :"
        ' 
        ' TxtNom
        ' 
        TxtNom.Location = New Point(95, 46)
        TxtNom.Name = "TxtNom"
        TxtNom.Size = New Size(208, 27)
        TxtNom.TabIndex = 1
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Location = New Point(31, 53)
        Label4.Name = "Label4"
        Label4.Size = New Size(49, 20)
        Label4.TabIndex = 0
        Label4.Text = "Nom :"
        ' 
        ' ComboBox1
        ' 
        ComboBox1.FormattingEnabled = True
        ComboBox1.Items.AddRange(New Object() {"Femme", "Homme"})
        ComboBox1.Location = New Point(113, 84)
        ComboBox1.Name = "ComboBox1"
        ComboBox1.Size = New Size(208, 28)
        ComboBox1.TabIndex = 12
        ' 
        ' frm_ajout_emp
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.FromArgb(CByte(240), CByte(245), CByte(250))
        ClientSize = New Size(1082, 753)
        Controls.Add(Panel5)
        Controls.Add(TxtMatricule)
        Controls.Add(Panel7)
        Controls.Add(Panel3)
        Controls.Add(Button7)
        Controls.Add(Button6)
        Controls.Add(Button4)
        Controls.Add(Panel14)
        Name = "frm_ajout_emp"
        Text = "frmajoutemp"
        Panel14.ResumeLayout(False)
        Panel14.PerformLayout()
        Panel5.ResumeLayout(False)
        Panel5.PerformLayout()
        TxtMatricule.ResumeLayout(False)
        TxtMatricule.PerformLayout()
        Panel7.ResumeLayout(False)
        Panel7.PerformLayout()
        Panel3.ResumeLayout(False)
        Panel3.PerformLayout()
        ResumeLayout(False)
    End Sub

    Friend WithEvents Panel14 As Panel
    Friend WithEvents Label35 As Label
    Friend WithEvents Button4 As Button
    Friend WithEvents Button6 As Button
    Friend WithEvents Button7 As Button
    Friend WithEvents Panel5 As Panel
    Friend WithEvents TxtPoste As TextBox
    Friend WithEvents Label22 As Label
    Friend WithEvents Txtsolde As TextBox
    Friend WithEvents Label23 As Label
    Friend WithEvents CmbResposable As ComboBox
    Friend WithEvents Label24 As Label
    Friend WithEvents Label25 As Label
    Friend WithEvents Label26 As Label
    Friend WithEvents TextBox12 As TextBox
    Friend WithEvents Label27 As Label
    Friend WithEvents TxtMatricule As Panel
    Friend WithEvents Label10 As Label
    Friend WithEvents txtEmail As TextBox
    Friend WithEvents txtAdresse As TextBox
    Friend WithEvents txtTelephone As TextBox
    Friend WithEvents Label13 As Label
    Friend WithEvents Label14 As Label
    Friend WithEvents Label15 As Label
    Friend WithEvents Panel7 As Panel
    Friend WithEvents CmbStatut As ComboBox
    Friend WithEvents TxtSalaire As TextBox
    Friend WithEvents Label16 As Label
    Friend WithEvents CmbTypeContrat As ComboBox
    Friend WithEvents Label18 As Label
    Friend WithEvents DtpEmbauche As DateTimePicker
    Friend WithEvents Label19 As Label
    Friend WithEvents Label20 As Label
    Friend WithEvents Label21 As Label
    Friend WithEvents Panel3 As Panel
    Friend WithEvents Label9 As Label
    Friend WithEvents TxtCIN As TextBox
    Friend WithEvents Label8 As Label
    Friend WithEvents CmbSexe As ComboBox
    Friend WithEvents Label7 As Label
    Friend WithEvents DtpNaissance As DateTimePicker
    Friend WithEvents TxtPrenom As TextBox
    Friend WithEvents Label6 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents TxtNom As TextBox
    Friend WithEvents Label4 As Label
    Friend WithEvents ComboBox1 As ComboBox
End Class
