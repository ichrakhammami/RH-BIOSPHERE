<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmCommunication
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmCommunication))
        Panel1 = New Panel()
        Button8 = New Button()
        Button_paie = New Button()
        Button12 = New Button()
        Button5 = New Button()
        Button_forma = New Button()
        Button_rec = New Button()
        Button_poi = New Button()
        Label3 = New Label()
        Panel13 = New Panel()
        Button_conge = New Button()
        Button_emp = New Button()
        Button_bord = New Button()
        Label2 = New Label()
        Panel2 = New Panel()
        PictureBox2 = New PictureBox()
        Label1 = New Label()
        lblSousTitre = New Label()
        pnlHeader = New Panel()
        Label35 = New Label()
        DgvCommunications = New DataGridView()
        TabControl1 = New TabControl()
        TabPage1 = New TabPage()
        TxtRecherche = New TextBox()
        Cmb = New ComboBox()
        TabPage2 = New TabPage()
        CmbDestinataires = New ComboBox()
        BtnAnnuler = New Button()
        TxtMessage = New TextBox()
        BtnEnvoyer = New Button()
        Label10 = New Label()
        Label11 = New Label()
        CmbType = New ComboBox()
        Label12 = New Label()
        DtpDateHeure = New DateTimePicker()
        TxtObjet = New TextBox()
        Label13 = New Label()
        Label14 = New Label()
        Label15 = New Label()
        Panel1.SuspendLayout()
        Panel2.SuspendLayout()
        CType(PictureBox2, ComponentModel.ISupportInitialize).BeginInit()
        pnlHeader.SuspendLayout()
        CType(DgvCommunications, ComponentModel.ISupportInitialize).BeginInit()
        TabControl1.SuspendLayout()
        TabPage1.SuspendLayout()
        TabPage2.SuspendLayout()
        SuspendLayout()
        ' 
        ' Panel1
        ' 
        Panel1.BackColor = Color.FromArgb(CByte(43), CByte(61), CByte(99))
        Panel1.Controls.Add(Button8)
        Panel1.Controls.Add(Button_paie)
        Panel1.Controls.Add(Button12)
        Panel1.Controls.Add(Button5)
        Panel1.Controls.Add(Button_forma)
        Panel1.Controls.Add(Button_rec)
        Panel1.Controls.Add(Button_poi)
        Panel1.Controls.Add(Label3)
        Panel1.Controls.Add(Panel13)
        Panel1.Controls.Add(Button_conge)
        Panel1.Controls.Add(Button_emp)
        Panel1.Controls.Add(Button_bord)
        Panel1.Controls.Add(Label2)
        Panel1.Controls.Add(Panel2)
        Panel1.Dock = DockStyle.Left
        Panel1.Location = New Point(0, 0)
        Panel1.Name = "Panel1"
        Panel1.Size = New Size(237, 753)
        Panel1.TabIndex = 29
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
        Button8.TabIndex = 35
        Button8.Text = " 📅 Calendrier"
        Button8.TextAlign = ContentAlignment.MiddleLeft
        Button8.UseVisualStyleBackColor = False
        ' 
        ' Button_paie
        ' 
        Button_paie.BackColor = Color.FromArgb(CByte(43), CByte(61), CByte(99))
        Button_paie.FlatAppearance.BorderSize = 0
        Button_paie.FlatStyle = FlatStyle.Flat
        Button_paie.ForeColor = Color.WhiteSmoke
        Button_paie.Location = New Point(0, 352)
        Button_paie.Name = "Button_paie"
        Button_paie.Size = New Size(238, 40)
        Button_paie.TabIndex = 33
        Button_paie.Text = "  💰 Paie"
        Button_paie.TextAlign = ContentAlignment.MiddleLeft
        Button_paie.UseVisualStyleBackColor = False
        ' 
        ' Button12
        ' 
        Button12.BackColor = Color.LightSteelBlue
        Button12.FlatAppearance.BorderSize = 0
        Button12.FlatStyle = FlatStyle.Flat
        Button12.ForeColor = Color.Black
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
        ' Button_forma
        ' 
        Button_forma.BackColor = Color.FromArgb(CByte(43), CByte(61), CByte(99))
        Button_forma.FlatAppearance.BorderSize = 0
        Button_forma.FlatStyle = FlatStyle.Flat
        Button_forma.ForeColor = Color.WhiteSmoke
        Button_forma.Location = New Point(-2, 442)
        Button_forma.Name = "Button_forma"
        Button_forma.Size = New Size(235, 40)
        Button_forma.TabIndex = 30
        Button_forma.Text = "  🎓 Formation"
        Button_forma.TextAlign = ContentAlignment.MiddleLeft
        Button_forma.UseVisualStyleBackColor = False
        ' 
        ' Button_rec
        ' 
        Button_rec.BackColor = Color.FromArgb(CByte(43), CByte(61), CByte(99))
        Button_rec.FlatAppearance.BorderSize = 0
        Button_rec.FlatStyle = FlatStyle.Flat
        Button_rec.ForeColor = Color.White
        Button_rec.Location = New Point(10, 312)
        Button_rec.Name = "Button_rec"
        Button_rec.Size = New Size(238, 40)
        Button_rec.TabIndex = 29
        Button_rec.Text = "🏢 Recrutement"
        Button_rec.TextAlign = ContentAlignment.MiddleLeft
        Button_rec.UseVisualStyleBackColor = False
        ' 
        ' Button_poi
        ' 
        Button_poi.BackColor = Color.FromArgb(CByte(43), CByte(61), CByte(99))
        Button_poi.FlatAppearance.BorderSize = 0
        Button_poi.FlatStyle = FlatStyle.Flat
        Button_poi.ForeColor = Color.WhiteSmoke
        Button_poi.Location = New Point(-2, 396)
        Button_poi.Name = "Button_poi"
        Button_poi.Size = New Size(238, 40)
        Button_poi.TabIndex = 28
        Button_poi.Text = "  ⏱Pointage"
        Button_poi.TextAlign = ContentAlignment.MiddleLeft
        Button_poi.UseVisualStyleBackColor = False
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
        ' Button_conge
        ' 
        Button_conge.BackColor = Color.FromArgb(CByte(43), CByte(61), CByte(99))
        Button_conge.FlatAppearance.BorderSize = 0
        Button_conge.FlatStyle = FlatStyle.Flat
        Button_conge.ForeColor = Color.WhiteSmoke
        Button_conge.Location = New Point(0, 266)
        Button_conge.Name = "Button_conge"
        Button_conge.Size = New Size(238, 40)
        Button_conge.TabIndex = 17
        Button_conge.Text = "  📋 Congés"
        Button_conge.TextAlign = ContentAlignment.MiddleLeft
        Button_conge.UseVisualStyleBackColor = False
        ' 
        ' Button_emp
        ' 
        Button_emp.BackColor = Color.FromArgb(CByte(43), CByte(61), CByte(99))
        Button_emp.FlatAppearance.BorderSize = 0
        Button_emp.FlatStyle = FlatStyle.Flat
        Button_emp.ForeColor = Color.WhiteSmoke
        Button_emp.Location = New Point(0, 220)
        Button_emp.Name = "Button_emp"
        Button_emp.Size = New Size(238, 40)
        Button_emp.TabIndex = 8
        Button_emp.Text = "  👤  Employés"
        Button_emp.TextAlign = ContentAlignment.MiddleLeft
        Button_emp.UseVisualStyleBackColor = False
        ' 
        ' Button_bord
        ' 
        Button_bord.BackColor = Color.FromArgb(CByte(43), CByte(61), CByte(99))
        Button_bord.FlatAppearance.BorderSize = 0
        Button_bord.FlatStyle = FlatStyle.Flat
        Button_bord.ForeColor = Color.WhiteSmoke
        Button_bord.ImageAlign = ContentAlignment.MiddleLeft
        Button_bord.Location = New Point(0, 169)
        Button_bord.Name = "Button_bord"
        Button_bord.Size = New Size(238, 40)
        Button_bord.TabIndex = 7
        Button_bord.Text = "  📊 Tableau de bord"
        Button_bord.TextAlign = ContentAlignment.MiddleLeft
        Button_bord.UseVisualStyleBackColor = False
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
        pnlHeader.TabIndex = 30
        ' 
        ' Label35
        ' 
        Label35.AutoSize = True
        Label35.Font = New Font("Times New Roman", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label35.ForeColor = Color.FromArgb(CByte(43), CByte(61), CByte(99))
        Label35.Location = New Point(29, 27)
        Label35.Name = "Label35"
        Label35.Size = New Size(364, 38)
        Label35.TabIndex = 5
        Label35.Text = "Communication interne"
        ' 
        ' DgvCommunications
        ' 
        DgvCommunications.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        DgvCommunications.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        DgvCommunications.Location = New Point(7, 118)
        DgvCommunications.Name = "DgvCommunications"
        DgvCommunications.RowHeadersWidth = 51
        DgvCommunications.RowTemplate.Height = 35
        DgvCommunications.Size = New Size(1042, 242)
        DgvCommunications.TabIndex = 0
        ' 
        ' TabControl1
        ' 
        TabControl1.Controls.Add(TabPage1)
        TabControl1.Controls.Add(TabPage2)
        TabControl1.Location = New Point(273, 139)
        TabControl1.Name = "TabControl1"
        TabControl1.SelectedIndex = 0
        TabControl1.Size = New Size(1063, 587)
        TabControl1.TabIndex = 31
        ' 
        ' TabPage1
        ' 
        TabPage1.Controls.Add(TxtRecherche)
        TabPage1.Controls.Add(Cmb)
        TabPage1.Controls.Add(DgvCommunications)
        TabPage1.Location = New Point(4, 29)
        TabPage1.Name = "TabPage1"
        TabPage1.Padding = New Padding(3)
        TabPage1.Size = New Size(1055, 554)
        TabPage1.TabIndex = 0
        TabPage1.Text = "Historique"
        TabPage1.UseVisualStyleBackColor = True
        ' 
        ' TxtRecherche
        ' 
        TxtRecherche.Location = New Point(71, 33)
        TxtRecherche.Name = "TxtRecherche"
        TxtRecherche.PlaceholderText = "Rechercher communication..."
        TxtRecherche.Size = New Size(340, 27)
        TxtRecherche.TabIndex = 36
        ' 
        ' Cmb
        ' 
        Cmb.FormattingEnabled = True
        Cmb.Items.AddRange(New Object() {"Tous les statuts", "Planifiée", "En cours", "Terminée", "Annulée"})
        Cmb.Location = New Point(469, 35)
        Cmb.Name = "Cmb"
        Cmb.Size = New Size(344, 28)
        Cmb.TabIndex = 35
        Cmb.Text = "Tout les Type"
        ' 
        ' TabPage2
        ' 
        TabPage2.Controls.Add(CmbDestinataires)
        TabPage2.Controls.Add(BtnAnnuler)
        TabPage2.Controls.Add(TxtMessage)
        TabPage2.Controls.Add(BtnEnvoyer)
        TabPage2.Controls.Add(Label10)
        TabPage2.Controls.Add(Label11)
        TabPage2.Controls.Add(CmbType)
        TabPage2.Controls.Add(Label12)
        TabPage2.Controls.Add(DtpDateHeure)
        TabPage2.Controls.Add(TxtObjet)
        TabPage2.Controls.Add(Label13)
        TabPage2.Controls.Add(Label14)
        TabPage2.Controls.Add(Label15)
        TabPage2.Location = New Point(4, 29)
        TabPage2.Name = "TabPage2"
        TabPage2.Padding = New Padding(3)
        TabPage2.Size = New Size(1055, 554)
        TabPage2.TabIndex = 1
        TabPage2.Text = "Nouvelle communication"
        TabPage2.UseVisualStyleBackColor = True
        ' 
        ' CmbDestinataires
        ' 
        CmbDestinataires.BackColor = SystemColors.HighlightText
        CmbDestinataires.FormattingEnabled = True
        CmbDestinataires.Items.AddRange(New Object() {"Tout les employée", "Département technique", "Département commercial"})
        CmbDestinataires.Location = New Point(219, 360)
        CmbDestinataires.Name = "CmbDestinataires"
        CmbDestinataires.Size = New Size(694, 28)
        CmbDestinataires.TabIndex = 46
        CmbDestinataires.Text = "Tout les employée"
        ' 
        ' BtnAnnuler
        ' 
        BtnAnnuler.Location = New Point(548, 418)
        BtnAnnuler.Name = "BtnAnnuler"
        BtnAnnuler.Size = New Size(125, 35)
        BtnAnnuler.TabIndex = 48
        BtnAnnuler.Text = "❌ Annuler"
        BtnAnnuler.UseVisualStyleBackColor = True
        ' 
        ' TxtMessage
        ' 
        TxtMessage.Location = New Point(219, 235)
        TxtMessage.Multiline = True
        TxtMessage.Name = "TxtMessage"
        TxtMessage.Size = New Size(694, 105)
        TxtMessage.TabIndex = 45
        ' 
        ' BtnEnvoyer
        ' 
        BtnEnvoyer.BackColor = Color.Green
        BtnEnvoyer.ForeColor = SystemColors.ButtonHighlight
        BtnEnvoyer.Location = New Point(358, 418)
        BtnEnvoyer.Name = "BtnEnvoyer"
        BtnEnvoyer.Size = New Size(125, 35)
        BtnEnvoyer.TabIndex = 47
        BtnEnvoyer.Text = "💾 Envoyer"
        BtnEnvoyer.UseVisualStyleBackColor = False
        ' 
        ' Label10
        ' 
        Label10.AutoSize = True
        Label10.Font = New Font("Segoe UI Semibold", 11F, FontStyle.Bold)
        Label10.ForeColor = Color.FromArgb(CByte(43), CByte(61), CByte(99))
        Label10.Location = New Point(47, 32)
        Label10.Name = "Label10"
        Label10.Size = New Size(253, 25)
        Label10.TabIndex = 44
        Label10.Text = "Rédiger une communication"
        ' 
        ' Label11
        ' 
        Label11.AutoSize = True
        Label11.Location = New Point(84, 363)
        Label11.Name = "Label11"
        Label11.Size = New Size(102, 20)
        Label11.TabIndex = 43
        Label11.Text = "Destinataires :"
        ' 
        ' CmbType
        ' 
        CmbType.FormattingEnabled = True
        CmbType.Items.AddRange(New Object() {"Réunion", "Evénement ", "Jour férié", "Note de service"})
        CmbType.Location = New Point(219, 87)
        CmbType.Name = "CmbType"
        CmbType.Size = New Size(694, 28)
        CmbType.TabIndex = 42
        CmbType.Text = "Réunion"
        ' 
        ' Label12
        ' 
        Label12.AutoSize = True
        Label12.Location = New Point(108, 235)
        Label12.Name = "Label12"
        Label12.Size = New Size(78, 20)
        Label12.TabIndex = 41
        Label12.Text = "Message : "
        ' 
        ' DtpDateHeure
        ' 
        DtpDateHeure.CustomFormat = "dddd d MMMM yyyy HH:mm"
        DtpDateHeure.Format = DateTimePickerFormat.Custom
        DtpDateHeure.Location = New Point(219, 176)
        DtpDateHeure.Name = "DtpDateHeure"
        DtpDateHeure.Size = New Size(694, 27)
        DtpDateHeure.TabIndex = 40
        ' 
        ' TxtObjet
        ' 
        TxtObjet.ForeColor = Color.Gray
        TxtObjet.Location = New Point(219, 132)
        TxtObjet.Name = "TxtObjet"
        TxtObjet.Size = New Size(694, 27)
        TxtObjet.TabIndex = 39
        TxtObjet.Text = "objet de communication"
        ' 
        ' Label13
        ' 
        Label13.AutoSize = True
        Label13.Location = New Point(84, 176)
        Label13.Name = "Label13"
        Label13.Size = New Size(102, 20)
        Label13.TabIndex = 38
        Label13.Text = "Date / Heure :"
        ' 
        ' Label14
        ' 
        Label14.AutoSize = True
        Label14.Location = New Point(133, 139)
        Label14.Name = "Label14"
        Label14.Size = New Size(53, 20)
        Label14.TabIndex = 37
        Label14.Text = "Objet :"
        ' 
        ' Label15
        ' 
        Label15.AutoSize = True
        Label15.Location = New Point(139, 87)
        Label15.Name = "Label15"
        Label15.Size = New Size(47, 20)
        Label15.TabIndex = 36
        Label15.Text = "Type :"
        ' 
        ' FrmCommunication
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.FromArgb(CByte(240), CByte(245), CByte(250))
        ClientSize = New Size(1348, 753)
        Controls.Add(TabControl1)
        Controls.Add(pnlHeader)
        Controls.Add(Panel1)
        Name = "FrmCommunication"
        StartPosition = FormStartPosition.CenterScreen
        Text = "FrmCommunication"
        Panel1.ResumeLayout(False)
        Panel1.PerformLayout()
        Panel2.ResumeLayout(False)
        Panel2.PerformLayout()
        CType(PictureBox2, ComponentModel.ISupportInitialize).EndInit()
        pnlHeader.ResumeLayout(False)
        pnlHeader.PerformLayout()
        CType(DgvCommunications, ComponentModel.ISupportInitialize).EndInit()
        TabControl1.ResumeLayout(False)
        TabPage1.ResumeLayout(False)
        TabPage1.PerformLayout()
        TabPage2.ResumeLayout(False)
        TabPage2.PerformLayout()
        ResumeLayout(False)
    End Sub

    Friend WithEvents Panel1 As Panel
    Friend WithEvents Button_paie As Button
    Friend WithEvents Button12 As Button
    Friend WithEvents Button5 As Button
    Friend WithEvents Button_forma As Button
    Friend WithEvents Button_rec As Button
    Friend WithEvents Button_poi As Button
    Friend WithEvents Label3 As Label
    Friend WithEvents Panel13 As Panel
    Friend WithEvents Button_conge As Button
    Friend WithEvents Button_emp As Button
    Friend WithEvents Button_bord As Button
    Friend WithEvents Label2 As Label
    Friend WithEvents Panel2 As Panel
    Friend WithEvents PictureBox2 As PictureBox
    Friend WithEvents Label1 As Label
    Friend WithEvents lblSousTitre As Label
    Friend WithEvents pnlHeader As Panel
    Friend WithEvents Label35 As Label
    Friend WithEvents DgvCommunications As DataGridView
    Friend WithEvents TabControl1 As TabControl
    Friend WithEvents TabPage1 As TabPage
    Friend WithEvents TabPage2 As TabPage
    Friend WithEvents CmbDestinataires As ComboBox
    Friend WithEvents BtnAnnuler As Button
    Friend WithEvents TxtMessage As TextBox
    Friend WithEvents Button4 As Button
    Friend WithEvents Label10 As Label
    Friend WithEvents Label11 As Label
    Friend WithEvents CmbType As ComboBox
    Friend WithEvents Label12 As Label
    Friend WithEvents DtpDateHeure As DateTimePicker
    Friend WithEvents TxtObjet As TextBox
    Friend WithEvents Label13 As Label
    Friend WithEvents Label14 As Label
    Friend WithEvents Label15 As Label
    Friend WithEvents BtnEnvoyer As Button
    Friend WithEvents TxtRecherche As TextBox
    Friend WithEvents Cmb As ComboBox
    Friend WithEvents Button8 As Button
End Class
