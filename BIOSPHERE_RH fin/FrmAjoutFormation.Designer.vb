<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmAjoutFormation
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
        TxtCout = New TextBox()
        Label21 = New Label()
        Label22 = New Label()
        Label20 = New Label()
        TxtFormateur = New TextBox()
        Label19 = New Label()
        TxtTitre = New TextBox()
        Label23 = New Label()
        CmbStatut = New ComboBox()
        Label10 = New Label()
        Label1 = New Label()
        Label2 = New Label()
        TxtLieu = New TextBox()
        NumDuree = New NumericUpDown()
        DtpDateDebut = New DateTimePicker()
        DtpDateFin = New DateTimePicker()
        BtnAnnuler = New Button()
        BtnEnregistrer = New Button()
        Panel14.SuspendLayout()
        CType(NumDuree, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' Panel14
        ' 
        Panel14.BackColor = Color.FromArgb(CByte(240), CByte(245), CByte(250))
        Panel14.BorderStyle = BorderStyle.FixedSingle
        Panel14.Controls.Add(Label35)
        Panel14.Location = New Point(-3, -5)
        Panel14.Name = "Panel14"
        Panel14.Size = New Size(1201, 117)
        Panel14.TabIndex = 27
        ' 
        ' Label35
        ' 
        Label35.AutoSize = True
        Label35.Font = New Font("Times New Roman", 19.8000011F, FontStyle.Bold)
        Label35.ForeColor = Color.FromArgb(CByte(43), CByte(61), CByte(99))
        Label35.Location = New Point(24, 35)
        Label35.Name = "Label35"
        Label35.Size = New Size(311, 38)
        Label35.TabIndex = 5
        Label35.Text = "+ Nouvel Formation"
        ' 
        ' TxtCout
        ' 
        TxtCout.Location = New Point(186, 444)
        TxtCout.Name = "TxtCout"
        TxtCout.Size = New Size(251, 27)
        TxtCout.TabIndex = 37
        ' 
        ' Label21
        ' 
        Label21.AutoSize = True
        Label21.Location = New Point(39, 364)
        Label21.Name = "Label21"
        Label21.Size = New Size(113, 20)
        Label21.TabIndex = 36
        Label21.Text = "Durée (heures) :"
        ' 
        ' Label22
        ' 
        Label22.AutoSize = True
        Label22.Location = New Point(79, 314)
        Label22.Name = "Label22"
        Label22.Size = New Size(69, 20)
        Label22.TabIndex = 34
        Label22.Text = "Date fin :"
        ' 
        ' Label20
        ' 
        Label20.AutoSize = True
        Label20.Location = New Point(57, 278)
        Label20.Name = "Label20"
        Label20.Size = New Size(91, 20)
        Label20.TabIndex = 32
        Label20.Text = "Date début :"
        ' 
        ' TxtFormateur
        ' 
        TxtFormateur.Location = New Point(186, 223)
        TxtFormateur.Name = "TxtFormateur"
        TxtFormateur.Size = New Size(251, 27)
        TxtFormateur.TabIndex = 31
        ' 
        ' Label19
        ' 
        Label19.AutoSize = True
        Label19.Location = New Point(64, 223)
        Label19.Name = "Label19"
        Label19.Size = New Size(84, 20)
        Label19.TabIndex = 30
        Label19.Text = "Formateur :"
        ' 
        ' TxtTitre
        ' 
        TxtTitre.Location = New Point(186, 179)
        TxtTitre.Name = "TxtTitre"
        TxtTitre.Size = New Size(251, 27)
        TxtTitre.TabIndex = 29
        ' 
        ' Label23
        ' 
        Label23.AutoSize = True
        Label23.Location = New Point(102, 179)
        Label23.Name = "Label23"
        Label23.Size = New Size(46, 20)
        Label23.TabIndex = 28
        Label23.Text = "Titre :"
        ' 
        ' CmbStatut
        ' 
        CmbStatut.FormattingEnabled = True
        CmbStatut.Location = New Point(186, 490)
        CmbStatut.Name = "CmbStatut"
        CmbStatut.Size = New Size(251, 28)
        CmbStatut.TabIndex = 39
        ' 
        ' Label10
        ' 
        Label10.AutoSize = True
        Label10.Location = New Point(93, 498)
        Label10.Name = "Label10"
        Label10.Size = New Size(55, 20)
        Label10.TabIndex = 38
        Label10.Text = "Statut :"
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Location = New Point(109, 406)
        Label1.Name = "Label1"
        Label1.Size = New Size(43, 20)
        Label1.TabIndex = 40
        Label1.Text = "Lieu :"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Location = New Point(57, 447)
        Label2.Name = "Label2"
        Label2.Size = New Size(91, 20)
        Label2.TabIndex = 41
        Label2.Text = "Cout (TND) :"
        ' 
        ' TxtLieu
        ' 
        TxtLieu.Location = New Point(186, 403)
        TxtLieu.Name = "TxtLieu"
        TxtLieu.Size = New Size(251, 27)
        TxtLieu.TabIndex = 42
        ' 
        ' NumDuree
        ' 
        NumDuree.Location = New Point(186, 364)
        NumDuree.Name = "NumDuree"
        NumDuree.Size = New Size(251, 27)
        NumDuree.TabIndex = 43
        ' 
        ' DtpDateDebut
        ' 
        DtpDateDebut.Format = DateTimePickerFormat.Custom
        DtpDateDebut.Location = New Point(187, 278)
        DtpDateDebut.Name = "DtpDateDebut"
        DtpDateDebut.Size = New Size(250, 27)
        DtpDateDebut.TabIndex = 44
        ' 
        ' DtpDateFin
        ' 
        DtpDateFin.Format = DateTimePickerFormat.Custom
        DtpDateFin.Location = New Point(187, 314)
        DtpDateFin.Name = "DtpDateFin"
        DtpDateFin.Size = New Size(250, 27)
        DtpDateFin.TabIndex = 45
        ' 
        ' BtnAnnuler
        ' 
        BtnAnnuler.Location = New Point(545, 346)
        BtnAnnuler.Name = "BtnAnnuler"
        BtnAnnuler.Size = New Size(148, 56)
        BtnAnnuler.TabIndex = 48
        BtnAnnuler.Text = "❌ Annuler"
        BtnAnnuler.UseVisualStyleBackColor = True
        ' 
        ' BtnEnregistrer
        ' 
        BtnEnregistrer.BackColor = Color.Green
        BtnEnregistrer.ForeColor = SystemColors.ButtonHighlight
        BtnEnregistrer.Location = New Point(545, 278)
        BtnEnregistrer.Name = "BtnEnregistrer"
        BtnEnregistrer.Size = New Size(148, 56)
        BtnEnregistrer.TabIndex = 46
        BtnEnregistrer.Text = "💾 Enregistrer"
        BtnEnregistrer.UseVisualStyleBackColor = False
        ' 
        ' FrmAjoutFormation
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.FromArgb(CByte(240), CByte(245), CByte(250))
        ClientSize = New Size(803, 597)
        Controls.Add(BtnAnnuler)
        Controls.Add(BtnEnregistrer)
        Controls.Add(DtpDateFin)
        Controls.Add(DtpDateDebut)
        Controls.Add(NumDuree)
        Controls.Add(TxtLieu)
        Controls.Add(Label2)
        Controls.Add(Label1)
        Controls.Add(CmbStatut)
        Controls.Add(Label10)
        Controls.Add(TxtCout)
        Controls.Add(Label21)
        Controls.Add(Label22)
        Controls.Add(Label20)
        Controls.Add(TxtFormateur)
        Controls.Add(Label19)
        Controls.Add(TxtTitre)
        Controls.Add(Label23)
        Controls.Add(Panel14)
        Name = "FrmAjoutFormation"
        Text = "FrmAjoutFormation"
        Panel14.ResumeLayout(False)
        Panel14.PerformLayout()
        CType(NumDuree, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Panel14 As Panel
    Friend WithEvents Label35 As Label
    Friend WithEvents TxtCout As TextBox
    Friend WithEvents Label21 As Label
    Friend WithEvents Label22 As Label
    Friend WithEvents Label20 As Label
    Friend WithEvents TxtFormateur As TextBox
    Friend WithEvents Label19 As Label
    Friend WithEvents TxtTitre As TextBox
    Friend WithEvents Label23 As Label
    Friend WithEvents CmbStatut As ComboBox
    Friend WithEvents Label10 As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents TxtLieu As TextBox
    Friend WithEvents NumDuree As NumericUpDown
    Friend WithEvents DtpDateDebut As DateTimePicker
    Friend WithEvents DtpDateFin As DateTimePicker
    Friend WithEvents BtnAnnuler As Button
    Friend WithEvents BtnEnregistrer As Button
End Class
