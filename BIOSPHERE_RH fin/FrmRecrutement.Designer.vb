<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmRecrutement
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmRecrutement))
        Panel1 = New Panel()
        Button8 = New Button()
        Button3 = New Button()
        Button12 = New Button()
        Button5 = New Button()
        Button9 = New Button()
        Button11 = New Button()
        Button13 = New Button()
        Label3 = New Label()
        Panel13 = New Panel()
        Button10 = New Button()
        Button2 = New Button()
        Button1 = New Button()
        Label2 = New Label()
        Panel2 = New Panel()
        PictureBox2 = New PictureBox()
        Label1 = New Label()
        lblSousTitre = New Label()
        Panel14 = New Panel()
        Label35 = New Label()
        CmbPoste = New ComboBox()
        TabPage3 = New TabPage()
        Label10 = New Label()
        Label9 = New Label()
        Label8 = New Label()
        Label7 = New Label()
        BtnRejeter = New Button()
        BtnValiderRecrutement = New Button()
        BtnPlanifier = New Button()
        TxtCompteRendu = New TextBox()
        TxtLieu = New TextBox()
        HeureEntretien = New DateTimePicker()
        DateEntretien = New DateTimePicker()
        CmbCandidatEntretien = New ComboBox()
        Label6 = New Label()
        Label5 = New Label()
        TabPage2 = New TabPage()
        DataGridView2 = New DataGridView()
        Button4 = New Button()
        Label4 = New Label()
        TabPage1 = New TabPage()
        Button6 = New Button()
        TxtRecherche = New TextBox()
        DataGridView1 = New DataGridView()
        ComboBox_statut = New ComboBox()
        LblCompteur = New Label()
        TabControl1 = New TabControl()
        Panel1.SuspendLayout()
        Panel2.SuspendLayout()
        CType(PictureBox2, ComponentModel.ISupportInitialize).BeginInit()
        Panel14.SuspendLayout()
        TabPage3.SuspendLayout()
        TabPage2.SuspendLayout()
        CType(DataGridView2, ComponentModel.ISupportInitialize).BeginInit()
        TabPage1.SuspendLayout()
        CType(DataGridView1, ComponentModel.ISupportInitialize).BeginInit()
        TabControl1.SuspendLayout()
        SuspendLayout()
        ' 
        ' Panel1
        ' 
        Panel1.BackColor = Color.FromArgb(CByte(43), CByte(61), CByte(99))
        Panel1.Controls.Add(Button8)
        Panel1.Controls.Add(Button3)
        Panel1.Controls.Add(Button12)
        Panel1.Controls.Add(Button5)
        Panel1.Controls.Add(Button9)
        Panel1.Controls.Add(Button11)
        Panel1.Controls.Add(Button13)
        Panel1.Controls.Add(Label3)
        Panel1.Controls.Add(Panel13)
        Panel1.Controls.Add(Button10)
        Panel1.Controls.Add(Button2)
        Panel1.Controls.Add(Button1)
        Panel1.Controls.Add(Label2)
        Panel1.Controls.Add(Panel2)
        Panel1.Dock = DockStyle.Left
        Panel1.Location = New Point(0, 0)
        Panel1.Name = "Panel1"
        Panel1.Size = New Size(237, 753)
        Panel1.TabIndex = 26
        ' 
        ' Button8
        ' 
        Button8.BackColor = Color.FromArgb(CByte(43), CByte(61), CByte(99))
        Button8.FlatAppearance.BorderSize = 0
        Button8.FlatStyle = FlatStyle.Flat
        Button8.ForeColor = Color.WhiteSmoke
        Button8.Location = New Point(2, 530)
        Button8.Name = "Button8"
        Button8.Size = New Size(234, 40)
        Button8.TabIndex = 36
        Button8.Text = " 📅 Calendrier"
        Button8.TextAlign = ContentAlignment.MiddleLeft
        Button8.UseVisualStyleBackColor = False
        ' 
        ' Button3
        ' 
        Button3.BackColor = Color.FromArgb(CByte(43), CByte(61), CByte(99))
        Button3.FlatAppearance.BorderSize = 0
        Button3.FlatStyle = FlatStyle.Flat
        Button3.ForeColor = Color.WhiteSmoke
        Button3.Location = New Point(0, 350)
        Button3.Name = "Button3"
        Button3.Size = New Size(238, 40)
        Button3.TabIndex = 33
        Button3.Text = "  💰 Paie"
        Button3.TextAlign = ContentAlignment.MiddleLeft
        Button3.UseVisualStyleBackColor = False
        ' 
        ' Button12
        ' 
        Button12.BackColor = Color.FromArgb(CByte(43), CByte(61), CByte(99))
        Button12.FlatAppearance.BorderSize = 0
        Button12.FlatStyle = FlatStyle.Flat
        Button12.ForeColor = Color.WhiteSmoke
        Button12.Location = New Point(-2, 488)
        Button12.Name = "Button12"
        Button12.Size = New Size(234, 40)
        Button12.TabIndex = 32
        Button12.Text = "  ✉ Communication"
        Button12.TextAlign = ContentAlignment.MiddleLeft
        Button12.UseVisualStyleBackColor = False
        ' 
        ' Button5
        ' 
        Button5.BackColor = Color.FromArgb(CByte(43), CByte(61), CByte(99))
        Button5.FlatAppearance.BorderSize = 0
        Button5.FlatStyle = FlatStyle.Flat
        Button5.ForeColor = Color.WhiteSmoke
        Button5.Location = New Point(-2, 647)
        Button5.Name = "Button5"
        Button5.Size = New Size(238, 40)
        Button5.TabIndex = 31
        Button5.Text = "  🚪  Déconnexion"
        Button5.TextAlign = ContentAlignment.MiddleLeft
        Button5.UseVisualStyleBackColor = False
        ' 
        ' Button9
        ' 
        Button9.BackColor = Color.FromArgb(CByte(43), CByte(61), CByte(99))
        Button9.FlatAppearance.BorderSize = 0
        Button9.FlatStyle = FlatStyle.Flat
        Button9.ForeColor = Color.WhiteSmoke
        Button9.Location = New Point(-2, 442)
        Button9.Name = "Button9"
        Button9.Size = New Size(235, 40)
        Button9.TabIndex = 30
        Button9.Text = "  🎓 Formation"
        Button9.TextAlign = ContentAlignment.MiddleLeft
        Button9.UseVisualStyleBackColor = False
        ' 
        ' Button11
        ' 
        Button11.BackColor = Color.LightSteelBlue
        Button11.FlatAppearance.BorderSize = 0
        Button11.FlatStyle = FlatStyle.Flat
        Button11.ForeColor = Color.Black
        Button11.Location = New Point(0, 309)
        Button11.Name = "Button11"
        Button11.Size = New Size(238, 40)
        Button11.TabIndex = 29
        Button11.Text = " 🏢 Recrutement"
        Button11.TextAlign = ContentAlignment.MiddleLeft
        Button11.UseVisualStyleBackColor = False
        ' 
        ' Button13
        ' 
        Button13.BackColor = Color.FromArgb(CByte(43), CByte(61), CByte(99))
        Button13.FlatAppearance.BorderSize = 0
        Button13.FlatStyle = FlatStyle.Flat
        Button13.ForeColor = Color.WhiteSmoke
        Button13.Location = New Point(-2, 396)
        Button13.Name = "Button13"
        Button13.Size = New Size(238, 40)
        Button13.TabIndex = 28
        Button13.Text = "  ⏱Pointage"
        Button13.TextAlign = ContentAlignment.MiddleLeft
        Button13.UseVisualStyleBackColor = False
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.ForeColor = SystemColors.ButtonFace
        Label3.Location = New Point(6, 614)
        Label3.Name = "Label3"
        Label3.Size = New Size(70, 20)
        Label3.TabIndex = 27
        Label3.Text = "SYSTÈME"
        ' 
        ' Panel13
        ' 
        Panel13.Location = New Point(239, 34)
        Panel13.Name = "Panel13"
        Panel13.Size = New Size(842, 72)
        Panel13.TabIndex = 25
        ' 
        ' Button10
        ' 
        Button10.BackColor = Color.FromArgb(CByte(43), CByte(61), CByte(99))
        Button10.FlatAppearance.BorderSize = 0
        Button10.FlatStyle = FlatStyle.Flat
        Button10.ForeColor = Color.WhiteSmoke
        Button10.Location = New Point(0, 266)
        Button10.Name = "Button10"
        Button10.Size = New Size(238, 40)
        Button10.TabIndex = 17
        Button10.Text = "  📋 Congés"
        Button10.TextAlign = ContentAlignment.MiddleLeft
        Button10.UseVisualStyleBackColor = False
        ' 
        ' Button2
        ' 
        Button2.BackColor = Color.FromArgb(CByte(43), CByte(61), CByte(99))
        Button2.FlatAppearance.BorderSize = 0
        Button2.FlatStyle = FlatStyle.Flat
        Button2.ForeColor = Color.WhiteSmoke
        Button2.Location = New Point(0, 220)
        Button2.Name = "Button2"
        Button2.Size = New Size(238, 40)
        Button2.TabIndex = 8
        Button2.Text = "  👤  Employés"
        Button2.TextAlign = ContentAlignment.MiddleLeft
        Button2.UseVisualStyleBackColor = False
        ' 
        ' Button1
        ' 
        Button1.BackColor = Color.FromArgb(CByte(43), CByte(61), CByte(99))
        Button1.FlatAppearance.BorderSize = 0
        Button1.FlatStyle = FlatStyle.Flat
        Button1.ForeColor = Color.WhiteSmoke
        Button1.ImageAlign = ContentAlignment.MiddleLeft
        Button1.Location = New Point(0, 169)
        Button1.Name = "Button1"
        Button1.Size = New Size(238, 40)
        Button1.TabIndex = 7
        Button1.Text = "  📊 Tableau de bord"
        Button1.TextAlign = ContentAlignment.MiddleLeft
        Button1.UseVisualStyleBackColor = False
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.ForeColor = SystemColors.ButtonFace
        Label2.Location = New Point(5, 135)
        Label2.Name = "Label2"
        Label2.Size = New Size(78, 20)
        Label2.TabIndex = 6
        Label2.Text = "PRINCIPAL"
        ' 
        ' Panel2
        ' 
        Panel2.BackColor = Color.White
        Panel2.Controls.Add(PictureBox2)
        Panel2.Controls.Add(Label1)
        Panel2.Controls.Add(lblSousTitre)
        Panel2.Location = New Point(3, 34)
        Panel2.Name = "Panel2"
        Panel2.Size = New Size(231, 72)
        Panel2.TabIndex = 5
        ' 
        ' PictureBox2
        ' 
        PictureBox2.Image = CType(resources.GetObject("PictureBox2.Image"), Image)
        PictureBox2.Location = New Point(7, 3)
        PictureBox2.Name = "PictureBox2"
        PictureBox2.Size = New Size(76, 66)
        PictureBox2.TabIndex = 5
        PictureBox2.TabStop = False
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label1.ForeColor = Color.FromArgb(CByte(43), CByte(61), CByte(99))
        Label1.Location = New Point(86, 12)
        Label1.Name = "Label1"
        Label1.Size = New Size(101, 23)
        Label1.TabIndex = 2
        Label1.Text = "BIOSPHÈRE"
        ' 
        ' lblSousTitre
        ' 
        lblSousTitre.AutoSize = True
        lblSousTitre.ForeColor = Color.DimGray
        lblSousTitre.Location = New Point(83, 35)
        lblSousTitre.Name = "lblSousTitre"
        lblSousTitre.Size = New Size(144, 20)
        lblSousTitre.TabIndex = 4
        lblSousTitre.Text = "Resp.RH:I.Hammami"
        ' 
        ' Panel14
        ' 
        Panel14.BackColor = Color.FromArgb(CByte(240), CByte(245), CByte(250))
        Panel14.BorderStyle = BorderStyle.FixedSingle
        Panel14.Controls.Add(Label35)
        Panel14.Dock = DockStyle.Top
        Panel14.Location = New Point(237, 0)
        Panel14.Name = "Panel14"
        Panel14.Size = New Size(1111, 108)
        Panel14.TabIndex = 27
        ' 
        ' Label35
        ' 
        Label35.AutoSize = True
        Label35.Font = New Font("Times New Roman", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label35.ForeColor = Color.FromArgb(CByte(43), CByte(61), CByte(99))
        Label35.Location = New Point(29, 27)
        Label35.Name = "Label35"
        Label35.Size = New Size(361, 38)
        Label35.TabIndex = 5
        Label35.Text = "Gestion du recrutement"
        ' 
        ' CmbPoste
        ' 
        CmbPoste.FormattingEnabled = True
        CmbPoste.Items.AddRange(New Object() {"Tous les postes", "Comptable", "Technicien", "Commercial"})
        CmbPoste.Location = New Point(332, 23)
        CmbPoste.Name = "CmbPoste"
        CmbPoste.Size = New Size(203, 28)
        CmbPoste.TabIndex = 29
        CmbPoste.Text = "Tout les postes"
        ' 
        ' TabPage3
        ' 
        TabPage3.Controls.Add(Label10)
        TabPage3.Controls.Add(Label9)
        TabPage3.Controls.Add(Label8)
        TabPage3.Controls.Add(Label7)
        TabPage3.Controls.Add(BtnRejeter)
        TabPage3.Controls.Add(BtnValiderRecrutement)
        TabPage3.Controls.Add(BtnPlanifier)
        TabPage3.Controls.Add(TxtCompteRendu)
        TabPage3.Controls.Add(TxtLieu)
        TabPage3.Controls.Add(HeureEntretien)
        TabPage3.Controls.Add(DateEntretien)
        TabPage3.Controls.Add(CmbCandidatEntretien)
        TabPage3.Controls.Add(Label6)
        TabPage3.Controls.Add(Label5)
        TabPage3.Location = New Point(4, 29)
        TabPage3.Name = "TabPage3"
        TabPage3.Padding = New Padding(3)
        TabPage3.Size = New Size(1071, 573)
        TabPage3.TabIndex = 2
        TabPage3.Text = "Entretiens"
        TabPage3.UseVisualStyleBackColor = True
        ' 
        ' Label10
        ' 
        Label10.AutoSize = True
        Label10.Location = New Point(27, 249)
        Label10.Name = "Label10"
        Label10.Size = New Size(106, 20)
        Label10.TabIndex = 47
        Label10.Text = "Compte-rendu"
        ' 
        ' Label9
        ' 
        Label9.AutoSize = True
        Label9.Location = New Point(68, 209)
        Label9.Name = "Label9"
        Label9.Size = New Size(36, 20)
        Label9.TabIndex = 46
        Label9.Text = "Lieu"
        ' 
        ' Label8
        ' 
        Label8.AutoSize = True
        Label8.Location = New Point(64, 160)
        Label8.Name = "Label8"
        Label8.Size = New Size(49, 20)
        Label8.TabIndex = 45
        Label8.Text = "Heure"
        ' 
        ' Label7
        ' 
        Label7.AutoSize = True
        Label7.Location = New Point(76, 119)
        Label7.Name = "Label7"
        Label7.Size = New Size(41, 20)
        Label7.TabIndex = 44
        Label7.Text = "Date"
        ' 
        ' BtnRejeter
        ' 
        BtnRejeter.BackColor = Color.Firebrick
        BtnRejeter.ForeColor = SystemColors.ButtonHighlight
        BtnRejeter.Location = New Point(640, 365)
        BtnRejeter.Name = "BtnRejeter"
        BtnRejeter.Size = New Size(124, 40)
        BtnRejeter.TabIndex = 43
        BtnRejeter.Text = "✕ Rejeter"
        BtnRejeter.UseVisualStyleBackColor = False
        ' 
        ' BtnValiderRecrutement
        ' 
        BtnValiderRecrutement.BackColor = Color.Green
        BtnValiderRecrutement.ForeColor = SystemColors.ButtonHighlight
        BtnValiderRecrutement.Location = New Point(412, 365)
        BtnValiderRecrutement.Name = "BtnValiderRecrutement"
        BtnValiderRecrutement.Size = New Size(222, 40)
        BtnValiderRecrutement.TabIndex = 42
        BtnValiderRecrutement.Text = "✓ Valider recrutement"
        BtnValiderRecrutement.UseVisualStyleBackColor = False
        ' 
        ' BtnPlanifier
        ' 
        BtnPlanifier.BackColor = Color.FromArgb(CByte(43), CByte(61), CByte(99))
        BtnPlanifier.ForeColor = SystemColors.ButtonHighlight
        BtnPlanifier.Location = New Point(119, 365)
        BtnPlanifier.Name = "BtnPlanifier"
        BtnPlanifier.Size = New Size(287, 40)
        BtnPlanifier.TabIndex = 41
        BtnPlanifier.Text = "📨 Planifier & Envoyer convocation"
        BtnPlanifier.UseVisualStyleBackColor = False
        ' 
        ' TxtCompteRendu
        ' 
        TxtCompteRendu.Location = New Point(159, 249)
        TxtCompteRendu.Multiline = True
        TxtCompteRendu.Name = "TxtCompteRendu"
        TxtCompteRendu.Size = New Size(822, 92)
        TxtCompteRendu.TabIndex = 40
        ' 
        ' TxtLieu
        ' 
        TxtLieu.Location = New Point(159, 206)
        TxtLieu.Name = "TxtLieu"
        TxtLieu.Size = New Size(822, 27)
        TxtLieu.TabIndex = 39
        ' 
        ' HeureEntretien
        ' 
        HeureEntretien.Format = DateTimePickerFormat.Time
        HeureEntretien.Location = New Point(159, 155)
        HeureEntretien.Name = "HeureEntretien"
        HeureEntretien.ShowUpDown = True
        HeureEntretien.Size = New Size(822, 27)
        HeureEntretien.TabIndex = 38
        ' 
        ' DateEntretien
        ' 
        DateEntretien.Format = DateTimePickerFormat.Short
        DateEntretien.Location = New Point(159, 114)
        DateEntretien.Name = "DateEntretien"
        DateEntretien.Size = New Size(822, 27)
        DateEntretien.TabIndex = 37
        ' 
        ' CmbCandidatEntretien
        ' 
        CmbCandidatEntretien.FormattingEnabled = True
        CmbCandidatEntretien.Location = New Point(159, 70)
        CmbCandidatEntretien.Name = "CmbCandidatEntretien"
        CmbCandidatEntretien.Size = New Size(822, 28)
        CmbCandidatEntretien.TabIndex = 36
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.Location = New Point(64, 73)
        Label6.Name = "Label6"
        Label6.Size = New Size(69, 20)
        Label6.TabIndex = 35
        Label6.Text = "Candidat"
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Font = New Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label5.ForeColor = Color.FromArgb(CByte(0), CByte(0), CByte(192))
        Label5.Location = New Point(21, 17)
        Label5.Name = "Label5"
        Label5.Size = New Size(154, 20)
        Label5.TabIndex = 34
        Label5.Text = "Planifier un entretien"
        ' 
        ' TabPage2
        ' 
        TabPage2.Controls.Add(DataGridView2)
        TabPage2.Controls.Add(Button4)
        TabPage2.Controls.Add(Label4)
        TabPage2.Location = New Point(4, 29)
        TabPage2.Name = "TabPage2"
        TabPage2.Padding = New Padding(3)
        TabPage2.Size = New Size(1071, 573)
        TabPage2.TabIndex = 1
        TabPage2.Text = "Offres d'emploi"
        TabPage2.UseVisualStyleBackColor = True
        ' 
        ' DataGridView2
        ' 
        DataGridView2.AllowUserToResizeRows = False
        DataGridView2.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        DataGridView2.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        DataGridView2.Location = New Point(28, 73)
        DataGridView2.Name = "DataGridView2"
        DataGridView2.RowHeadersVisible = False
        DataGridView2.RowHeadersWidth = 51
        DataGridView2.Size = New Size(1014, 390)
        DataGridView2.TabIndex = 33
        ' 
        ' Button4
        ' 
        Button4.BackColor = Color.FromArgb(CByte(43), CByte(61), CByte(99))
        Button4.FlatStyle = FlatStyle.Flat
        Button4.ForeColor = Color.White
        Button4.Location = New Point(836, 9)
        Button4.Name = "Button4"
        Button4.Size = New Size(187, 46)
        Button4.TabIndex = 31
        Button4.Text = "+ Ajouter un offre"
        Button4.UseVisualStyleBackColor = False
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Location = New Point(28, 17)
        Label4.Name = "Label4"
        Label4.Size = New Size(53, 20)
        Label4.TabIndex = 32
        Label4.Text = "Label4"
        ' 
        ' TabPage1
        ' 
        TabPage1.Controls.Add(Button6)
        TabPage1.Controls.Add(TxtRecherche)
        TabPage1.Controls.Add(DataGridView1)
        TabPage1.Controls.Add(ComboBox_statut)
        TabPage1.Controls.Add(LblCompteur)
        TabPage1.Controls.Add(CmbPoste)
        TabPage1.Location = New Point(4, 29)
        TabPage1.Name = "TabPage1"
        TabPage1.Padding = New Padding(3)
        TabPage1.Size = New Size(1071, 573)
        TabPage1.TabIndex = 0
        TabPage1.Text = "Candidats"
        TabPage1.UseVisualStyleBackColor = True
        ' 
        ' Button6
        ' 
        Button6.BackColor = Color.FromArgb(CByte(43), CByte(61), CByte(99))
        Button6.ForeColor = SystemColors.ButtonHighlight
        Button6.Location = New Point(844, 11)
        Button6.Name = "Button6"
        Button6.Size = New Size(181, 50)
        Button6.TabIndex = 34
        Button6.Text = "+ Nouveau Candiat"
        Button6.UseVisualStyleBackColor = False
        ' 
        ' TxtRecherche
        ' 
        TxtRecherche.Location = New Point(25, 23)
        TxtRecherche.Name = "TxtRecherche"
        TxtRecherche.PlaceholderText = "Rechercher un candidat...."
        TxtRecherche.Size = New Size(301, 27)
        TxtRecherche.TabIndex = 36
        ' 
        ' DataGridView1
        ' 
        DataGridView1.AllowUserToResizeColumns = False
        DataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        DataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        DataGridView1.Location = New Point(25, 102)
        DataGridView1.Name = "DataGridView1"
        DataGridView1.RowHeadersVisible = False
        DataGridView1.RowHeadersWidth = 51
        DataGridView1.RowTemplate.Height = 35
        DataGridView1.Size = New Size(1038, 421)
        DataGridView1.TabIndex = 32
        ' 
        ' ComboBox_statut
        ' 
        ComboBox_statut.BackColor = Color.FromArgb(CByte(240), CByte(245), CByte(250))
        ComboBox_statut.FormattingEnabled = True
        ComboBox_statut.Items.AddRange(New Object() {"Tout", "Actif ", "Inactif ", "Suspendu "})
        ComboBox_statut.Location = New Point(575, 23)
        ComboBox_statut.Name = "ComboBox_statut"
        ComboBox_statut.Size = New Size(228, 28)
        ComboBox_statut.TabIndex = 35
        ComboBox_statut.Text = "Tout les status"
        ' 
        ' LblCompteur
        ' 
        LblCompteur.AutoSize = True
        LblCompteur.Location = New Point(28, 63)
        LblCompteur.Name = "LblCompteur"
        LblCompteur.Size = New Size(53, 20)
        LblCompteur.TabIndex = 31
        LblCompteur.Text = "Label4"
        ' 
        ' TabControl1
        ' 
        TabControl1.Controls.Add(TabPage1)
        TabControl1.Controls.Add(TabPage2)
        TabControl1.Controls.Add(TabPage3)
        TabControl1.Location = New Point(257, 135)
        TabControl1.Name = "TabControl1"
        TabControl1.SelectedIndex = 0
        TabControl1.Size = New Size(1079, 606)
        TabControl1.TabIndex = 33
        ' 
        ' FrmRecrutement
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.FromArgb(CByte(240), CByte(245), CByte(250))
        ClientSize = New Size(1348, 753)
        Controls.Add(TabControl1)
        Controls.Add(Panel14)
        Controls.Add(Panel1)
        Name = "FrmRecrutement"
        StartPosition = FormStartPosition.CenterScreen
        Text = "FrmRecrutement"
        Panel1.ResumeLayout(False)
        Panel1.PerformLayout()
        Panel2.ResumeLayout(False)
        Panel2.PerformLayout()
        CType(PictureBox2, ComponentModel.ISupportInitialize).EndInit()
        Panel14.ResumeLayout(False)
        Panel14.PerformLayout()
        TabPage3.ResumeLayout(False)
        TabPage3.PerformLayout()
        TabPage2.ResumeLayout(False)
        TabPage2.PerformLayout()
        CType(DataGridView2, ComponentModel.ISupportInitialize).EndInit()
        TabPage1.ResumeLayout(False)
        TabPage1.PerformLayout()
        CType(DataGridView1, ComponentModel.ISupportInitialize).EndInit()
        TabControl1.ResumeLayout(False)
        ResumeLayout(False)
    End Sub

    Friend WithEvents Panel1 As Panel
    Friend WithEvents Button3 As Button
    Friend WithEvents Button12 As Button
    Friend WithEvents Button5 As Button
    Friend WithEvents Button9 As Button
    Friend WithEvents Button11 As Button
    Friend WithEvents Button13 As Button
    Friend WithEvents Label3 As Label
    Friend WithEvents Panel13 As Panel
    Friend WithEvents Button10 As Button
    Friend WithEvents Button2 As Button
    Friend WithEvents Button1 As Button
    Friend WithEvents Label2 As Label
    Friend WithEvents Panel2 As Panel
    Friend WithEvents PictureBox2 As PictureBox
    Friend WithEvents Label1 As Label
    Friend WithEvents lblSousTitre As Label
    Friend WithEvents Panel14 As Panel
    Friend WithEvents Label35 As Label
    Friend WithEvents CmbPoste As ComboBox
    Friend WithEvents TabPage3 As TabPage
    Friend WithEvents Label5 As Label
    Friend WithEvents TabPage2 As TabPage
    Friend WithEvents DataGridView2 As DataGridView
    Friend WithEvents Button4 As Button
    Friend WithEvents Label4 As Label
    Friend WithEvents TabPage1 As TabPage
    Friend WithEvents DataGridView1 As DataGridView
    Friend WithEvents LblCompteur As Label
    Friend WithEvents TabControl1 As TabControl
    Friend WithEvents BtnRejeter As Button
    Friend WithEvents BtnValiderRecrutement As Button
    Friend WithEvents BtnPlanifier As Button
    Friend WithEvents TxtCompteRendu As TextBox
    Friend WithEvents TxtLieu As TextBox
    Friend WithEvents HeureEntretien As DateTimePicker
    Friend WithEvents DateEntretien As DateTimePicker
    Friend WithEvents CmbCandidatEntretien As ComboBox
    Friend WithEvents Label6 As Label
    Friend WithEvents Label8 As Label
    Friend WithEvents Label7 As Label
    Friend WithEvents Label10 As Label
    Friend WithEvents Label9 As Label
    Friend WithEvents Button6 As Button
    Friend WithEvents ComboBox_statut As ComboBox
    Friend WithEvents TxtRecherche As TextBox
    Friend WithEvents Button8 As Button
End Class
