<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmnouv_fiche_paie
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
        BtnAnnuler = New Button()
        BtnImprimer = New Button()
        BtnEnregistrer = New Button()
        GroupBox2 = New GroupBox()
        TxtSalaireNet = New TextBox()
        TxtIRPP = New TextBox()
        Label27 = New Label()
        Label24 = New Label()
        Panel7 = New Panel()
        TxtCNSS = New TextBox()
        Label25 = New Label()
        TxtSalaireBrut = New TextBox()
        Label26 = New Label()
        Panel3 = New Panel()
        TxtRetenuesAbsence = New TextBox()
        Label21 = New Label()
        TxtIndemnites = New TextBox()
        Label22 = New Label()
        TxtPrimes = New TextBox()
        Label20 = New Label()
        TxtHeuresSup = New TextBox()
        Label19 = New Label()
        TxtSalaireBase = New TextBox()
        Label23 = New Label()
        GroupBox1 = New GroupBox()
        CmbAnnee = New ComboBox()
        CmbMois = New ComboBox()
        Label16 = New Label()
        Label14 = New Label()
        CmbEmploye = New ComboBox()
        Label10 = New Label()
        GroupBox3 = New GroupBox()
        NumAbsences = New NumericUpDown()
        Label18 = New Label()
        NumHeuresSup = New NumericUpDown()
        Label17 = New Label()
        NumIndemnites = New NumericUpDown()
        Label1 = New Label()
        NumPrimes = New NumericUpDown()
        Label2 = New Label()
        Panel14.SuspendLayout()
        GroupBox2.SuspendLayout()
        GroupBox1.SuspendLayout()
        GroupBox3.SuspendLayout()
        CType(NumAbsences, ComponentModel.ISupportInitialize).BeginInit()
        CType(NumHeuresSup, ComponentModel.ISupportInitialize).BeginInit()
        CType(NumIndemnites, ComponentModel.ISupportInitialize).BeginInit()
        CType(NumPrimes, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' Panel14
        ' 
        Panel14.BackColor = Color.FromArgb(CByte(240), CByte(245), CByte(250))
        Panel14.BorderStyle = BorderStyle.FixedSingle
        Panel14.Controls.Add(Label35)
        Panel14.Location = New Point(0, -2)
        Panel14.Name = "Panel14"
        Panel14.Size = New Size(1103, 110)
        Panel14.TabIndex = 35
        ' 
        ' Label35
        ' 
        Label35.AutoSize = True
        Label35.Font = New Font("Times New Roman", 19.8000011F, FontStyle.Bold)
        Label35.ForeColor = Color.FromArgb(CByte(43), CByte(61), CByte(99))
        Label35.Location = New Point(24, 35)
        Label35.Name = "Label35"
        Label35.Size = New Size(361, 38)
        Label35.TabIndex = 5
        Label35.Text = "+ Nouvelle fiche de paie"
        ' 
        ' BtnAnnuler
        ' 
        BtnAnnuler.Location = New Point(183, 707)
        BtnAnnuler.Name = "BtnAnnuler"
        BtnAnnuler.Size = New Size(94, 29)
        BtnAnnuler.TabIndex = 39
        BtnAnnuler.Text = "Annuler"
        BtnAnnuler.UseVisualStyleBackColor = True
        ' 
        ' BtnImprimer
        ' 
        BtnImprimer.Location = New Point(292, 707)
        BtnImprimer.Name = "BtnImprimer"
        BtnImprimer.Size = New Size(94, 29)
        BtnImprimer.TabIndex = 40
        BtnImprimer.Text = "Imprimer PDF"
        BtnImprimer.UseVisualStyleBackColor = True
        ' 
        ' BtnEnregistrer
        ' 
        BtnEnregistrer.Location = New Point(409, 707)
        BtnEnregistrer.Name = "BtnEnregistrer"
        BtnEnregistrer.Size = New Size(94, 29)
        BtnEnregistrer.TabIndex = 41
        BtnEnregistrer.Text = "Enregistrer la fiche"
        BtnEnregistrer.UseVisualStyleBackColor = True
        ' 
        ' GroupBox2
        ' 
        GroupBox2.Controls.Add(TxtSalaireNet)
        GroupBox2.Controls.Add(TxtIRPP)
        GroupBox2.Controls.Add(Label27)
        GroupBox2.Controls.Add(Label24)
        GroupBox2.Controls.Add(Panel7)
        GroupBox2.Controls.Add(TxtCNSS)
        GroupBox2.Controls.Add(Label25)
        GroupBox2.Controls.Add(TxtSalaireBrut)
        GroupBox2.Controls.Add(Label26)
        GroupBox2.Controls.Add(Panel3)
        GroupBox2.Controls.Add(TxtRetenuesAbsence)
        GroupBox2.Controls.Add(Label21)
        GroupBox2.Controls.Add(TxtIndemnites)
        GroupBox2.Controls.Add(Label22)
        GroupBox2.Controls.Add(TxtPrimes)
        GroupBox2.Controls.Add(Label20)
        GroupBox2.Controls.Add(TxtHeuresSup)
        GroupBox2.Controls.Add(Label19)
        GroupBox2.Controls.Add(TxtSalaireBase)
        GroupBox2.Controls.Add(Label23)
        GroupBox2.Location = New Point(382, 141)
        GroupBox2.Name = "GroupBox2"
        GroupBox2.Size = New Size(403, 530)
        GroupBox2.TabIndex = 42
        GroupBox2.TabStop = False
        GroupBox2.Text = "Bulletin de salaire"
        ' 
        ' TxtSalaireNet
        ' 
        TxtSalaireNet.Location = New Point(161, 485)
        TxtSalaireNet.Name = "TxtSalaireNet"
        TxtSalaireNet.Size = New Size(125, 27)
        TxtSalaireNet.TabIndex = 52
        ' 
        ' TxtIRPP
        ' 
        TxtIRPP.Location = New Point(161, 402)
        TxtIRPP.Name = "TxtIRPP"
        TxtIRPP.Size = New Size(125, 27)
        TxtIRPP.TabIndex = 27
        ' 
        ' Label27
        ' 
        Label27.AutoSize = True
        Label27.Location = New Point(42, 492)
        Label27.Name = "Label27"
        Label27.Size = New Size(79, 20)
        Label27.TabIndex = 51
        Label27.Text = "Salaire net"
        ' 
        ' Label24
        ' 
        Label24.AutoSize = True
        Label24.Location = New Point(54, 402)
        Label24.Name = "Label24"
        Label24.Size = New Size(47, 40)
        Label24.TabIndex = 26
        Label24.Text = "IRPP " & vbCrLf & "(15%)"
        ' 
        ' Panel7
        ' 
        Panel7.Location = New Point(23, 455)
        Panel7.Name = "Panel7"
        Panel7.Size = New Size(273, 10)
        Panel7.TabIndex = 50
        ' 
        ' TxtCNSS
        ' 
        TxtCNSS.Location = New Point(161, 349)
        TxtCNSS.Name = "TxtCNSS"
        TxtCNSS.Size = New Size(125, 27)
        TxtCNSS.TabIndex = 25
        ' 
        ' Label25
        ' 
        Label25.AutoSize = True
        Label25.Location = New Point(52, 349)
        Label25.Name = "Label25"
        Label25.Size = New Size(58, 40)
        Label25.TabIndex = 24
        Label25.Text = "CNSS " & vbCrLf & "(9.18%)"
        ' 
        ' TxtSalaireBrut
        ' 
        TxtSalaireBrut.Location = New Point(161, 313)
        TxtSalaireBrut.Name = "TxtSalaireBrut"
        TxtSalaireBrut.Size = New Size(125, 27)
        TxtSalaireBrut.TabIndex = 23
        ' 
        ' Label26
        ' 
        Label26.AutoSize = True
        Label26.Location = New Point(29, 317)
        Label26.Name = "Label26"
        Label26.Size = New Size(85, 20)
        Label26.TabIndex = 22
        Label26.Text = "Salaire brut"
        ' 
        ' Panel3
        ' 
        Panel3.Location = New Point(20, 279)
        Panel3.Name = "Panel3"
        Panel3.Size = New Size(273, 10)
        Panel3.TabIndex = 21
        ' 
        ' TxtRetenuesAbsence
        ' 
        TxtRetenuesAbsence.Location = New Point(161, 228)
        TxtRetenuesAbsence.Name = "TxtRetenuesAbsence"
        TxtRetenuesAbsence.Size = New Size(125, 27)
        TxtRetenuesAbsence.TabIndex = 20
        ' 
        ' Label21
        ' 
        Label21.AutoSize = True
        Label21.Location = New Point(32, 217)
        Label21.Name = "Label21"
        Label21.Size = New Size(69, 40)
        Label21.TabIndex = 19
        Label21.Text = "Retenues" & vbCrLf & " absence"
        ' 
        ' TxtIndemnites
        ' 
        TxtIndemnites.Location = New Point(161, 178)
        TxtIndemnites.Name = "TxtIndemnites"
        TxtIndemnites.Size = New Size(125, 27)
        TxtIndemnites.TabIndex = 18
        ' 
        ' Label22
        ' 
        Label22.AutoSize = True
        Label22.Location = New Point(32, 185)
        Label22.Name = "Label22"
        Label22.Size = New Size(82, 20)
        Label22.TabIndex = 17
        Label22.Text = "Indemnités"
        ' 
        ' TxtPrimes
        ' 
        TxtPrimes.Location = New Point(161, 142)
        TxtPrimes.Name = "TxtPrimes"
        TxtPrimes.Size = New Size(125, 27)
        TxtPrimes.TabIndex = 16
        ' 
        ' Label20
        ' 
        Label20.AutoSize = True
        Label20.Location = New Point(32, 149)
        Label20.Name = "Label20"
        Label20.Size = New Size(53, 20)
        Label20.TabIndex = 15
        Label20.Text = "Primes"
        ' 
        ' TxtHeuresSup
        ' 
        TxtHeuresSup.Location = New Point(161, 94)
        TxtHeuresSup.Name = "TxtHeuresSup"
        TxtHeuresSup.Size = New Size(125, 27)
        TxtHeuresSup.TabIndex = 14
        ' 
        ' Label19
        ' 
        Label19.AutoSize = True
        Label19.Location = New Point(27, 94)
        Label19.Name = "Label19"
        Label19.Size = New Size(85, 40)
        Label19.TabIndex = 13
        Label19.Text = "Heures sup." & vbCrLf & " (×1.25)"
        ' 
        ' TxtSalaireBase
        ' 
        TxtSalaireBase.Location = New Point(161, 50)
        TxtSalaireBase.Name = "TxtSalaireBase"
        TxtSalaireBase.Size = New Size(125, 27)
        TxtSalaireBase.TabIndex = 12
        ' 
        ' Label23
        ' 
        Label23.AutoSize = True
        Label23.Location = New Point(31, 50)
        Label23.Name = "Label23"
        Label23.Size = New Size(79, 40)
        Label23.TabIndex = 0
        Label23.Text = "Salaire de " & vbCrLf & " base"
        ' 
        ' GroupBox1
        ' 
        GroupBox1.Controls.Add(CmbAnnee)
        GroupBox1.Controls.Add(CmbMois)
        GroupBox1.Controls.Add(Label16)
        GroupBox1.Controls.Add(Label14)
        GroupBox1.Controls.Add(CmbEmploye)
        GroupBox1.Controls.Add(Label10)
        GroupBox1.Location = New Point(25, 147)
        GroupBox1.Name = "GroupBox1"
        GroupBox1.Size = New Size(334, 199)
        GroupBox1.TabIndex = 43
        GroupBox1.TabStop = False
        GroupBox1.Text = "Informations employé"
        ' 
        ' CmbAnnee
        ' 
        CmbAnnee.FormattingEnabled = True
        CmbAnnee.Location = New Point(166, 135)
        CmbAnnee.Name = "CmbAnnee"
        CmbAnnee.Size = New Size(97, 28)
        CmbAnnee.TabIndex = 11
        ' 
        ' CmbMois
        ' 
        CmbMois.FormattingEnabled = True
        CmbMois.Location = New Point(16, 135)
        CmbMois.Name = "CmbMois"
        CmbMois.Size = New Size(97, 28)
        CmbMois.TabIndex = 10
        ' 
        ' Label16
        ' 
        Label16.AutoSize = True
        Label16.Location = New Point(166, 101)
        Label16.Name = "Label16"
        Label16.Size = New Size(51, 20)
        Label16.TabIndex = 4
        Label16.Text = "Année"
        ' 
        ' Label14
        ' 
        Label14.AutoSize = True
        Label14.Location = New Point(16, 101)
        Label14.Name = "Label14"
        Label14.Size = New Size(41, 20)
        Label14.TabIndex = 2
        Label14.Text = "Mois"
        ' 
        ' CmbEmploye
        ' 
        CmbEmploye.FormattingEnabled = True
        CmbEmploye.Location = New Point(16, 55)
        CmbEmploye.Name = "CmbEmploye"
        CmbEmploye.Size = New Size(307, 28)
        CmbEmploye.TabIndex = 1
        ' 
        ' Label10
        ' 
        Label10.AutoSize = True
        Label10.Location = New Point(16, 32)
        Label10.Name = "Label10"
        Label10.Size = New Size(67, 20)
        Label10.TabIndex = 0
        Label10.Text = "Employé"
        ' 
        ' GroupBox3
        ' 
        GroupBox3.Controls.Add(NumAbsences)
        GroupBox3.Controls.Add(Label18)
        GroupBox3.Controls.Add(NumHeuresSup)
        GroupBox3.Controls.Add(Label17)
        GroupBox3.Controls.Add(NumIndemnites)
        GroupBox3.Controls.Add(Label1)
        GroupBox3.Controls.Add(NumPrimes)
        GroupBox3.Controls.Add(Label2)
        GroupBox3.Location = New Point(29, 358)
        GroupBox3.Name = "GroupBox3"
        GroupBox3.Size = New Size(330, 313)
        GroupBox3.TabIndex = 44
        GroupBox3.TabStop = False
        GroupBox3.Text = "Éléments de salaire"
        ' 
        ' NumAbsences
        ' 
        NumAbsences.Location = New Point(38, 254)
        NumAbsences.Name = "NumAbsences"
        NumAbsences.Size = New Size(281, 27)
        NumAbsences.TabIndex = 9
        ' 
        ' Label18
        ' 
        Label18.AutoSize = True
        Label18.Location = New Point(32, 225)
        Label18.Name = "Label18"
        Label18.Size = New Size(173, 20)
        Label18.TabIndex = 8
        Label18.Text = "Absences / retenues (DT)"
        ' 
        ' NumHeuresSup
        ' 
        NumHeuresSup.Location = New Point(38, 62)
        NumHeuresSup.Name = "NumHeuresSup"
        NumHeuresSup.Size = New Size(281, 27)
        NumHeuresSup.TabIndex = 7
        ' 
        ' Label17
        ' 
        Label17.AutoSize = True
        Label17.Location = New Point(190, 139)
        Label17.Name = "Label17"
        Label17.Size = New Size(114, 20)
        Label17.TabIndex = 6
        Label17.Text = "Indemnités (DT)"
        ' 
        ' NumIndemnites
        ' 
        NumIndemnites.Location = New Point(190, 170)
        NumIndemnites.Name = "NumIndemnites"
        NumIndemnites.Size = New Size(114, 27)
        NumIndemnites.TabIndex = 5
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Location = New Point(38, 139)
        Label1.Name = "Label1"
        Label1.Size = New Size(85, 20)
        Label1.TabIndex = 4
        Label1.Text = "Primes (DT)"
        ' 
        ' NumPrimes
        ' 
        NumPrimes.Location = New Point(38, 170)
        NumPrimes.Name = "NumPrimes"
        NumPrimes.Size = New Size(109, 27)
        NumPrimes.TabIndex = 3
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Location = New Point(38, 32)
        Label2.Name = "Label2"
        Label2.Size = New Size(168, 20)
        Label2.TabIndex = 2
        Label2.Text = "Heures supplémentaires"
        ' 
        ' frmnouv_fiche_paie
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.FromArgb(CByte(240), CByte(245), CByte(250))
        ClientSize = New Size(820, 755)
        Controls.Add(GroupBox3)
        Controls.Add(GroupBox1)
        Controls.Add(GroupBox2)
        Controls.Add(BtnEnregistrer)
        Controls.Add(BtnImprimer)
        Controls.Add(BtnAnnuler)
        Controls.Add(Panel14)
        Name = "frmnouv_fiche_paie"
        Text = "frmnouv_fiche_paie"
        Panel14.ResumeLayout(False)
        Panel14.PerformLayout()
        GroupBox2.ResumeLayout(False)
        GroupBox2.PerformLayout()
        GroupBox1.ResumeLayout(False)
        GroupBox1.PerformLayout()
        GroupBox3.ResumeLayout(False)
        GroupBox3.PerformLayout()
        CType(NumAbsences, ComponentModel.ISupportInitialize).EndInit()
        CType(NumHeuresSup, ComponentModel.ISupportInitialize).EndInit()
        CType(NumIndemnites, ComponentModel.ISupportInitialize).EndInit()
        CType(NumPrimes, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
    End Sub

    Friend WithEvents Panel14 As Panel
    Friend WithEvents Label35 As Label
    Friend WithEvents BtnAnnuler As Button
    Friend WithEvents BtnImprimer As Button
    Friend WithEvents BtnEnregistrer As Button
    Friend WithEvents GroupBox2 As GroupBox
    Friend WithEvents TxtSalaireNet As TextBox
    Friend WithEvents TxtIRPP As TextBox
    Friend WithEvents Label27 As Label
    Friend WithEvents Label24 As Label
    Friend WithEvents Panel7 As Panel
    Friend WithEvents TxtCNSS As TextBox
    Friend WithEvents Label25 As Label
    Friend WithEvents TxtSalaireBrut As TextBox
    Friend WithEvents Label26 As Label
    Friend WithEvents Panel3 As Panel
    Friend WithEvents TxtRetenuesAbsence As TextBox
    Friend WithEvents Label21 As Label
    Friend WithEvents TxtIndemnites As TextBox
    Friend WithEvents Label22 As Label
    Friend WithEvents TxtPrimes As TextBox
    Friend WithEvents Label20 As Label
    Friend WithEvents TxtHeuresSup As TextBox
    Friend WithEvents Label19 As Label
    Friend WithEvents TxtSalaireBase As TextBox
    Friend WithEvents Label23 As Label
    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents CmbAnnee As ComboBox
    Friend WithEvents CmbMois As ComboBox
    Friend WithEvents Label16 As Label
    Friend WithEvents Label14 As Label
    Friend WithEvents CmbEmploye As ComboBox
    Friend WithEvents Label10 As Label
    Friend WithEvents GroupBox3 As GroupBox
    Friend WithEvents NumAbsences As NumericUpDown
    Friend WithEvents Label18 As Label
    Friend WithEvents NumHeuresSup As NumericUpDown
    Friend WithEvents Label17 As Label
    Friend WithEvents NumIndemnites As NumericUpDown
    Friend WithEvents Label1 As Label
    Friend WithEvents NumPrimes As NumericUpDown
    Friend WithEvents Label2 As Label
End Class
