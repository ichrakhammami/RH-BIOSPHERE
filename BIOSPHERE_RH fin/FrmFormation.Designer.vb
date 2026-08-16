<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmFormation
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmFormation))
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
        pnlHeader = New Panel()
        Label35 = New Label()
        CmbStatut = New ComboBox()
        BtnNouvelleFormation = New Button()
        Panel3 = New Panel()
        DgvFormations = New DataGridView()
        Label4 = New Label()
        TxtRecherche = New TextBox()
        Panel1.SuspendLayout()
        Panel2.SuspendLayout()
        CType(PictureBox2, ComponentModel.ISupportInitialize).BeginInit()
        pnlHeader.SuspendLayout()
        Panel3.SuspendLayout()
        CType(DgvFormations, ComponentModel.ISupportInitialize).BeginInit()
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
        Panel1.TabIndex = 28
        ' 
        ' Button8
        ' 
        Button8.BackColor = Color.FromArgb(CByte(43), CByte(61), CByte(99))
        Button8.FlatAppearance.BorderSize = 0
        Button8.FlatStyle = FlatStyle.Flat
        Button8.ForeColor = Color.WhiteSmoke
        Button8.Location = New Point(2, 531)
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
        Button3.Location = New Point(0, 352)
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
        Button9.BackColor = Color.LightSteelBlue
        Button9.FlatAppearance.BorderSize = 0
        Button9.FlatStyle = FlatStyle.Flat
        Button9.ForeColor = Color.Black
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
        Button11.BackColor = Color.FromArgb(CByte(43), CByte(61), CByte(99))
        Button11.FlatAppearance.BorderSize = 0
        Button11.FlatStyle = FlatStyle.Flat
        Button11.ForeColor = Color.White
        Button11.Location = New Point(8, 310)
        Button11.Name = "Button11"
        Button11.Size = New Size(238, 40)
        Button11.TabIndex = 29
        Button11.Text = " 🏢Recrutement"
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
        ' pnlHeader
        ' 
        pnlHeader.BackColor = Color.FromArgb(CByte(240), CByte(245), CByte(250))
        pnlHeader.BorderStyle = BorderStyle.FixedSingle
        pnlHeader.Controls.Add(Label35)
        pnlHeader.Dock = DockStyle.Top
        pnlHeader.Location = New Point(237, 0)
        pnlHeader.Name = "pnlHeader"
        pnlHeader.Size = New Size(1111, 108)
        pnlHeader.TabIndex = 29
        ' 
        ' Label35
        ' 
        Label35.AutoSize = True
        Label35.Font = New Font("Times New Roman", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label35.ForeColor = Color.FromArgb(CByte(43), CByte(61), CByte(99))
        Label35.Location = New Point(29, 27)
        Label35.Name = "Label35"
        Label35.Size = New Size(350, 38)
        Label35.TabIndex = 5
        Label35.Text = "Gestion des formations"
        ' 
        ' CmbStatut
        ' 
        CmbStatut.FormattingEnabled = True
        CmbStatut.Items.AddRange(New Object() {"Tous les statuts", "Planifiée", "En cours", "Terminée", "Annulée"})
        CmbStatut.Location = New Point(680, 133)
        CmbStatut.Name = "CmbStatut"
        CmbStatut.Size = New Size(344, 28)
        CmbStatut.TabIndex = 31
        CmbStatut.Text = "Tout les status"
        ' 
        ' BtnNouvelleFormation
        ' 
        BtnNouvelleFormation.BackColor = Color.FromArgb(CByte(43), CByte(61), CByte(99))
        BtnNouvelleFormation.FlatStyle = FlatStyle.Popup
        BtnNouvelleFormation.Font = New Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        BtnNouvelleFormation.ForeColor = SystemColors.ButtonHighlight
        BtnNouvelleFormation.Location = New Point(1070, 131)
        BtnNouvelleFormation.Name = "BtnNouvelleFormation"
        BtnNouvelleFormation.Size = New Size(231, 37)
        BtnNouvelleFormation.TabIndex = 32
        BtnNouvelleFormation.Text = "+  Nouvel Formation"
        BtnNouvelleFormation.UseVisualStyleBackColor = False
        ' 
        ' Panel3
        ' 
        Panel3.Controls.Add(DgvFormations)
        Panel3.Controls.Add(Label4)
        Panel3.Location = New Point(282, 202)
        Panel3.Name = "Panel3"
        Panel3.Size = New Size(1019, 539)
        Panel3.TabIndex = 33
        ' 
        ' DgvFormations
        ' 
        DgvFormations.AllowUserToAddRows = False
        DgvFormations.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        DgvFormations.Location = New Point(10, 46)
        DgvFormations.Name = "DgvFormations"
        DgvFormations.ReadOnly = True
        DgvFormations.RowHeadersWidth = 51
        DgvFormations.RowTemplate.Height = 35
        DgvFormations.Size = New Size(999, 479)
        DgvFormations.TabIndex = 1
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Font = New Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label4.Location = New Point(10, 13)
        Label4.Name = "Label4"
        Label4.Size = New Size(155, 20)
        Label4.TabIndex = 0
        Label4.Text = "Formations planifiées"
        ' 
        ' TxtRecherche
        ' 
        TxtRecherche.Location = New Point(282, 131)
        TxtRecherche.Name = "TxtRecherche"
        TxtRecherche.PlaceholderText = "Rechercher Formation..."
        TxtRecherche.Size = New Size(340, 27)
        TxtRecherche.TabIndex = 34
        ' 
        ' FrmFormation
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.FromArgb(CByte(240), CByte(245), CByte(250))
        ClientSize = New Size(1348, 753)
        Controls.Add(TxtRecherche)
        Controls.Add(Panel3)
        Controls.Add(CmbStatut)
        Controls.Add(BtnNouvelleFormation)
        Controls.Add(pnlHeader)
        Controls.Add(Panel1)
        Name = "FrmFormation"
        StartPosition = FormStartPosition.CenterScreen
        Text = "FrmFormation"
        Panel1.ResumeLayout(False)
        Panel1.PerformLayout()
        Panel2.ResumeLayout(False)
        Panel2.PerformLayout()
        CType(PictureBox2, ComponentModel.ISupportInitialize).EndInit()
        pnlHeader.ResumeLayout(False)
        pnlHeader.PerformLayout()
        Panel3.ResumeLayout(False)
        Panel3.PerformLayout()
        CType(DgvFormations, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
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
    Friend WithEvents pnlHeader As Panel
    Friend WithEvents Label35 As Label
    Friend WithEvents CmbStatut As ComboBox
    Friend WithEvents BtnNouvelleFormation As Button
    Friend WithEvents Panel3 As Panel
    Friend WithEvents Label4 As Label
    Friend WithEvents DgvFormations As DataGridView
    Friend WithEvents TxtRecherche As TextBox
    Friend WithEvents Button8 As Button
End Class
