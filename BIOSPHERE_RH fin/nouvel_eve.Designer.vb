<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class nouvel_eve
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
        CmbType = New ComboBox()
        Label5 = New Label()
        Label4 = New Label()
        Label3 = New Label()
        BtnAnnuler = New Button()
        BtnEnregistrer = New Button()
        DtpDateDebut = New DateTimePicker()
        Label1 = New Label()
        CmbDestinataires = New ComboBox()
        Label10 = New Label()
        TxtDescription = New TextBox()
        TxtTitre = New TextBox()
        Label23 = New Label()
        Panel14 = New Panel()
        Label35 = New Label()
        DtpHeureDebut = New DateTimePicker()
        DtpHeureFin = New DateTimePicker()
        Label2 = New Label()
        Panel14.SuspendLayout()
        SuspendLayout()
        ' 
        ' CmbType
        ' 
        CmbType.FormattingEnabled = True
        CmbType.Location = New Point(46, 220)
        CmbType.Name = "CmbType"
        CmbType.Size = New Size(538, 28)
        CmbType.TabIndex = 99
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Location = New Point(44, 483)
        Label5.Name = "Label5"
        Label5.Size = New Size(92, 20)
        Label5.TabIndex = 97
        Label5.Text = "Description :"
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Location = New Point(343, 277)
        Label4.Name = "Label4"
        Label4.Size = New Size(56, 20)
        Label4.TabIndex = 96
        Label4.Text = "Heure :"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Location = New Point(46, 197)
        Label3.Name = "Label3"
        Label3.Size = New Size(47, 20)
        Label3.TabIndex = 95
        Label3.Text = "Type :"
        ' 
        ' BtnAnnuler
        ' 
        BtnAnnuler.Location = New Point(376, 606)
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
        BtnEnregistrer.Location = New Point(185, 606)
        BtnEnregistrer.Name = "BtnEnregistrer"
        BtnEnregistrer.Size = New Size(148, 56)
        BtnEnregistrer.TabIndex = 93
        BtnEnregistrer.Text = "💾 Enregistrer"
        BtnEnregistrer.UseVisualStyleBackColor = False
        ' 
        ' DtpDateDebut
        ' 
        DtpDateDebut.Location = New Point(46, 281)
        DtpDateDebut.Name = "DtpDateDebut"
        DtpDateDebut.Size = New Size(250, 27)
        DtpDateDebut.TabIndex = 92
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Location = New Point(43, 258)
        Label1.Name = "Label1"
        Label1.Size = New Size(91, 20)
        Label1.TabIndex = 88
        Label1.Text = "Date début :"
        ' 
        ' CmbDestinataires
        ' 
        CmbDestinataires.FormattingEnabled = True
        CmbDestinataires.Location = New Point(46, 432)
        CmbDestinataires.Name = "CmbDestinataires"
        CmbDestinataires.Size = New Size(538, 28)
        CmbDestinataires.TabIndex = 87
        ' 
        ' Label10
        ' 
        Label10.AutoSize = True
        Label10.Location = New Point(46, 409)
        Label10.Name = "Label10"
        Label10.Size = New Size(102, 20)
        Label10.TabIndex = 86
        Label10.Text = "Destinataires :"
        ' 
        ' TxtDescription
        ' 
        TxtDescription.Location = New Point(44, 514)
        TxtDescription.Multiline = True
        TxtDescription.Name = "TxtDescription"
        TxtDescription.Size = New Size(544, 60)
        TxtDescription.TabIndex = 85
        ' 
        ' TxtTitre
        ' 
        TxtTitre.Location = New Point(46, 150)
        TxtTitre.Name = "TxtTitre"
        TxtTitre.Size = New Size(538, 27)
        TxtTitre.TabIndex = 79
        ' 
        ' Label23
        ' 
        Label23.AutoSize = True
        Label23.Location = New Point(43, 127)
        Label23.Name = "Label23"
        Label23.Size = New Size(46, 20)
        Label23.TabIndex = 78
        Label23.Text = "Titre :"
        ' 
        ' Panel14
        ' 
        Panel14.BackColor = Color.FromArgb(CByte(240), CByte(245), CByte(250))
        Panel14.BorderStyle = BorderStyle.FixedSingle
        Panel14.Controls.Add(Label35)
        Panel14.Location = New Point(1, -1)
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
        Label35.Size = New Size(320, 38)
        Label35.TabIndex = 5
        Label35.Text = "+ Nouvel  évenement"
        ' 
        ' DtpHeureDebut
        ' 
        DtpHeureDebut.CustomFormat = "HH:MM"
        DtpHeureDebut.Format = DateTimePickerFormat.Custom
        DtpHeureDebut.Location = New Point(405, 272)
        DtpHeureDebut.Name = "DtpHeureDebut"
        DtpHeureDebut.Size = New Size(88, 27)
        DtpHeureDebut.TabIndex = 100
        DtpHeureDebut.Value = New Date(2026, 4, 6, 18, 32, 0, 0)
        ' 
        ' DtpHeureFin
        ' 
        DtpHeureFin.CustomFormat = "HH:MM"
        DtpHeureFin.Format = DateTimePickerFormat.Custom
        DtpHeureFin.Location = New Point(46, 360)
        DtpHeureFin.Name = "DtpHeureFin"
        DtpHeureFin.Size = New Size(102, 27)
        DtpHeureFin.TabIndex = 102
        DtpHeureFin.Value = New Date(2026, 4, 6, 18, 32, 0, 0)
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Location = New Point(46, 337)
        Label2.Name = "Label2"
        Label2.Size = New Size(77, 20)
        Label2.TabIndex = 101
        Label2.Text = "Heure fin :"
        ' 
        ' nouvel_eve
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(634, 699)
        Controls.Add(DtpHeureFin)
        Controls.Add(Label2)
        Controls.Add(DtpHeureDebut)
        Controls.Add(CmbType)
        Controls.Add(Label5)
        Controls.Add(Label4)
        Controls.Add(Label3)
        Controls.Add(BtnAnnuler)
        Controls.Add(BtnEnregistrer)
        Controls.Add(DtpDateDebut)
        Controls.Add(Label1)
        Controls.Add(CmbDestinataires)
        Controls.Add(Label10)
        Controls.Add(TxtDescription)
        Controls.Add(TxtTitre)
        Controls.Add(Label23)
        Controls.Add(Panel14)
        Name = "nouvel_eve"
        Text = "nouvel_eve"
        Panel14.ResumeLayout(False)
        Panel14.PerformLayout()
        ResumeLayout(False)
        PerformLayout()
    End Sub
    Friend WithEvents CmbType As ComboBox
    Friend WithEvents Label5 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents BtnAnnuler As Button
    Friend WithEvents BtnEnregistrer As Button
    Friend WithEvents DtpDateDebut As DateTimePicker
    Friend WithEvents Label1 As Label
    Friend WithEvents CmbDestinataires As ComboBox
    Friend WithEvents Label10 As Label
    Friend WithEvents TxtDescription As TextBox
    Friend WithEvents TxtTitre As TextBox
    Friend WithEvents Label23 As Label
    Friend WithEvents Panel14 As Panel
    Friend WithEvents Label35 As Label
    Friend WithEvents DtpHeureDebut As DateTimePicker
    Friend WithEvents DtpHeureFin As DateTimePicker
    Friend WithEvents Label2 As Label
End Class
