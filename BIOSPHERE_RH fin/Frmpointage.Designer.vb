<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Frmpointage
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Frmpointage))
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
        Label4 = New Label()
        DtpDate = New DateTimePicker()
        Panel3 = New Panel()
        Label35 = New Label()
        Panel4 = New Panel()
        Label5 = New Label()
        DataGridView1 = New DataGridView()
        BtnExporter = New Button()
        BtnGenererRapport = New Button()
        TabControl1 = New TabControl()
        TabPage1 = New TabPage()
        TabPage2 = New TabPage()
        Panel7 = New Panel()
        Panel9 = New Panel()
        Panel6 = New Panel()
        LblHeuresSup = New Label()
        Label12 = New Label()
        Panel8 = New Panel()
        LblRetards = New Label()
        Label15 = New Label()
        Panel10 = New Panel()
        Panel11 = New Panel()
        Panel12 = New Panel()
        LblAbsences = New Label()
        Label9 = New Label()
        Panel14 = New Panel()
        LblJoursOuvres = New Label()
        Label14 = New Label()
        Panel5 = New Panel()
        Button6 = New Button()
        DtpMoisAnnee = New DateTimePicker()
        CmbEmploye = New ComboBox()
        Button4 = New Button()
        Label7 = New Label()
        Label6 = New Label()
        Panel1.SuspendLayout()
        Panel2.SuspendLayout()
        CType(PictureBox2, ComponentModel.ISupportInitialize).BeginInit()
        pnlHeader.SuspendLayout()
        Panel4.SuspendLayout()
        CType(DataGridView1, ComponentModel.ISupportInitialize).BeginInit()
        TabControl1.SuspendLayout()
        TabPage1.SuspendLayout()
        TabPage2.SuspendLayout()
        Panel6.SuspendLayout()
        Panel8.SuspendLayout()
        Panel11.SuspendLayout()
        Panel14.SuspendLayout()
        Panel5.SuspendLayout()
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
        Panel1.TabIndex = 30
        ' 
        ' Button8
        ' 
        Button8.BackColor = Color.FromArgb(CByte(43), CByte(61), CByte(99))
        Button8.FlatAppearance.BorderSize = 0
        Button8.FlatStyle = FlatStyle.Flat
        Button8.ForeColor = Color.WhiteSmoke
        Button8.Location = New Point(0, 534)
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
        Button11.BackColor = Color.FromArgb(CByte(43), CByte(61), CByte(99))
        Button11.FlatAppearance.BorderSize = 0
        Button11.FlatStyle = FlatStyle.Flat
        Button11.ForeColor = Color.White
        Button11.Location = New Point(7, 310)
        Button11.Name = "Button11"
        Button11.Size = New Size(238, 40)
        Button11.TabIndex = 29
        Button11.Text = "🏢 Recrutement"
        Button11.TextAlign = ContentAlignment.MiddleLeft
        Button11.UseVisualStyleBackColor = False
        ' 
        ' Button13
        ' 
        Button13.BackColor = Color.LightSteelBlue
        Button13.FlatAppearance.BorderSize = 0
        Button13.FlatStyle = FlatStyle.Flat
        Button13.ForeColor = Color.Black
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
        pnlHeader.Controls.Add(Label4)
        pnlHeader.Controls.Add(DtpDate)
        pnlHeader.Controls.Add(Panel3)
        pnlHeader.Controls.Add(Label35)
        pnlHeader.Dock = DockStyle.Top
        pnlHeader.Location = New Point(237, 0)
        pnlHeader.Name = "pnlHeader"
        pnlHeader.Size = New Size(1111, 108)
        pnlHeader.TabIndex = 31
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Font = New Font("Segoe UI Semibold", 10.8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label4.ForeColor = SystemColors.ControlDarkDark
        Label4.Location = New Point(36, 68)
        Label4.Name = "Label4"
        Label4.Size = New Size(152, 25)
        Label4.TabIndex = 32
        Label4.Text = "Pointage du jour"
        ' 
        ' DtpDate
        ' 
        DtpDate.CustomFormat = "dddd d MMMM yyyy HH:mm"
        DtpDate.Format = DateTimePickerFormat.Custom
        DtpDate.Location = New Point(774, 41)
        DtpDate.Name = "DtpDate"
        DtpDate.Size = New Size(293, 27)
        DtpDate.TabIndex = 44
        ' 
        ' Panel3
        ' 
        Panel3.Location = New Point(1, 111)
        Panel3.Name = "Panel3"
        Panel3.Size = New Size(604, 70)
        Panel3.TabIndex = 33
        ' 
        ' Label35
        ' 
        Label35.AutoSize = True
        Label35.Font = New Font("Times New Roman", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label35.ForeColor = Color.FromArgb(CByte(43), CByte(61), CByte(99))
        Label35.Location = New Point(19, 24)
        Label35.Name = "Label35"
        Label35.Size = New Size(307, 38)
        Label35.TabIndex = 5
        Label35.Text = "Gestion du pointage"
        ' 
        ' Panel4
        ' 
        Panel4.BackColor = Color.LightSteelBlue
        Panel4.Controls.Add(Label5)
        Panel4.Location = New Point(-4, 1)
        Panel4.Name = "Panel4"
        Panel4.Size = New Size(1126, 47)
        Panel4.TabIndex = 34
        ' 
        ' Label5
        ' 
        Label5.Location = New Point(25, 12)
        Label5.Name = "Label5"
        Label5.Size = New Size(349, 25)
        Label5.TabIndex = 0
        Label5.Text = "Label5"
        ' 
        ' DataGridView1
        ' 
        DataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        DataGridView1.Location = New Point(29, 78)
        DataGridView1.Name = "DataGridView1"
        DataGridView1.RowHeadersWidth = 51
        DataGridView1.RowTemplate.Height = 35
        DataGridView1.Size = New Size(995, 392)
        DataGridView1.TabIndex = 35
        ' 
        ' BtnExporter
        ' 
        BtnExporter.Location = New Point(422, 483)
        BtnExporter.Name = "BtnExporter"
        BtnExporter.Size = New Size(198, 62)
        BtnExporter.TabIndex = 43
        BtnExporter.Text = "⬇ Exporter "
        BtnExporter.UseVisualStyleBackColor = True
        ' 
        ' BtnGenererRapport
        ' 
        BtnGenererRapport.BackColor = Color.FromArgb(CByte(43), CByte(61), CByte(99))
        BtnGenererRapport.ForeColor = SystemColors.ButtonHighlight
        BtnGenererRapport.Location = New Point(159, 483)
        BtnGenererRapport.Name = "BtnGenererRapport"
        BtnGenererRapport.Size = New Size(246, 62)
        BtnGenererRapport.TabIndex = 42
        BtnGenererRapport.Text = "📊 Générer rapport journalier"
        BtnGenererRapport.UseVisualStyleBackColor = False
        ' 
        ' TabControl1
        ' 
        TabControl1.Controls.Add(TabPage1)
        TabControl1.Controls.Add(TabPage2)
        TabControl1.Location = New Point(257, 135)
        TabControl1.Name = "TabControl1"
        TabControl1.SelectedIndex = 0
        TabControl1.Size = New Size(1052, 606)
        TabControl1.TabIndex = 44
        ' 
        ' TabPage1
        ' 
        TabPage1.Controls.Add(DataGridView1)
        TabPage1.Controls.Add(BtnExporter)
        TabPage1.Controls.Add(Panel4)
        TabPage1.Controls.Add(BtnGenererRapport)
        TabPage1.Location = New Point(4, 29)
        TabPage1.Name = "TabPage1"
        TabPage1.Padding = New Padding(3)
        TabPage1.Size = New Size(1044, 573)
        TabPage1.TabIndex = 0
        TabPage1.Text = "Pointage du jour"
        TabPage1.UseVisualStyleBackColor = True
        ' 
        ' TabPage2
        ' 
        TabPage2.Controls.Add(Panel7)
        TabPage2.Controls.Add(Panel9)
        TabPage2.Controls.Add(Panel6)
        TabPage2.Controls.Add(Panel8)
        TabPage2.Controls.Add(Panel11)
        TabPage2.Controls.Add(Panel14)
        TabPage2.Controls.Add(Panel5)
        TabPage2.Location = New Point(4, 29)
        TabPage2.Name = "TabPage2"
        TabPage2.Padding = New Padding(3)
        TabPage2.Size = New Size(1044, 573)
        TabPage2.TabIndex = 1
        TabPage2.Text = "Rapport mensuel"
        TabPage2.UseVisualStyleBackColor = True
        ' 
        ' Panel7
        ' 
        Panel7.BackColor = Color.ForestGreen
        Panel7.Location = New Point(19, 315)
        Panel7.Name = "Panel7"
        Panel7.Size = New Size(186, 17)
        Panel7.TabIndex = 6
        ' 
        ' Panel9
        ' 
        Panel9.BackColor = Color.SandyBrown
        Panel9.Location = New Point(402, 315)
        Panel9.Name = "Panel9"
        Panel9.Size = New Size(186, 17)
        Panel9.TabIndex = 8
        ' 
        ' Panel6
        ' 
        Panel6.BackColor = Color.FromArgb(CByte(240), CByte(245), CByte(250))
        Panel6.BorderStyle = BorderStyle.FixedSingle
        Panel6.Controls.Add(LblHeuresSup)
        Panel6.Controls.Add(Label12)
        Panel6.Location = New Point(403, 316)
        Panel6.Name = "Panel6"
        Panel6.Size = New Size(185, 109)
        Panel6.TabIndex = 9
        ' 
        ' LblHeuresSup
        ' 
        LblHeuresSup.AutoSize = True
        LblHeuresSup.Font = New Font("Segoe UI", 22.2F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        LblHeuresSup.Location = New Point(59, 23)
        LblHeuresSup.Name = "LblHeuresSup"
        LblHeuresSup.Size = New Size(52, 50)
        LblHeuresSup.TabIndex = 1
        LblHeuresSup.Text = "--"
        ' 
        ' Label12
        ' 
        Label12.AutoSize = True
        Label12.Font = New Font("Segoe UI", 10F, FontStyle.Bold)
        Label12.Location = New Point(23, 79)
        Label12.Name = "Label12"
        Label12.Size = New Size(146, 23)
        Label12.TabIndex = 0
        Label12.Text = "Heures sup. total"
        ' 
        ' Panel8
        ' 
        Panel8.BorderStyle = BorderStyle.FixedSingle
        Panel8.Controls.Add(LblRetards)
        Panel8.Controls.Add(Label15)
        Panel8.Controls.Add(Panel10)
        Panel8.Location = New Point(594, 315)
        Panel8.Name = "Panel8"
        Panel8.Size = New Size(185, 109)
        Panel8.TabIndex = 10
        ' 
        ' LblRetards
        ' 
        LblRetards.AutoSize = True
        LblRetards.Font = New Font("Segoe UI", 22.2F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        LblRetards.Location = New Point(65, 26)
        LblRetards.Name = "LblRetards"
        LblRetards.Size = New Size(52, 50)
        LblRetards.TabIndex = 1
        LblRetards.Text = "--"
        ' 
        ' Label15
        ' 
        Label15.Font = New Font("Segoe UI", 10F, FontStyle.Bold)
        Label15.Location = New Point(49, 76)
        Label15.Name = "Label15"
        Label15.Size = New Size(84, 31)
        Label15.TabIndex = 0
        Label15.Text = "Retards"
        ' 
        ' Panel10
        ' 
        Panel10.BackColor = Color.LightSteelBlue
        Panel10.Location = New Point(0, 0)
        Panel10.Name = "Panel10"
        Panel10.Size = New Size(190, 17)
        Panel10.TabIndex = 4
        ' 
        ' Panel11
        ' 
        Panel11.BorderStyle = BorderStyle.FixedSingle
        Panel11.Controls.Add(Panel12)
        Panel11.Controls.Add(LblAbsences)
        Panel11.Controls.Add(Label9)
        Panel11.Location = New Point(211, 316)
        Panel11.Name = "Panel11"
        Panel11.Size = New Size(186, 110)
        Panel11.TabIndex = 7
        ' 
        ' Panel12
        ' 
        Panel12.BackColor = Color.DimGray
        Panel12.ForeColor = SystemColors.ControlDarkDark
        Panel12.Location = New Point(0, -1)
        Panel12.Name = "Panel12"
        Panel12.Size = New Size(186, 17)
        Panel12.TabIndex = 4
        ' 
        ' LblAbsences
        ' 
        LblAbsences.AutoSize = True
        LblAbsences.Font = New Font("Segoe UI", 22.2F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        LblAbsences.Location = New Point(60, 25)
        LblAbsences.Name = "LblAbsences"
        LblAbsences.Size = New Size(52, 50)
        LblAbsences.TabIndex = 1
        LblAbsences.Text = "--"
        ' 
        ' Label9
        ' 
        Label9.AutoSize = True
        Label9.Font = New Font("Segoe UI", 10F, FontStyle.Bold)
        Label9.Location = New Point(40, 79)
        Label9.Name = "Label9"
        Label9.Size = New Size(83, 23)
        Label9.TabIndex = 0
        Label9.Text = "Absences"
        ' 
        ' Panel14
        ' 
        Panel14.BorderStyle = BorderStyle.FixedSingle
        Panel14.Controls.Add(LblJoursOuvres)
        Panel14.Controls.Add(Label14)
        Panel14.Location = New Point(20, 317)
        Panel14.Name = "Panel14"
        Panel14.Size = New Size(185, 109)
        Panel14.TabIndex = 5
        ' 
        ' LblJoursOuvres
        ' 
        LblJoursOuvres.AutoSize = True
        LblJoursOuvres.Font = New Font("Segoe UI", 22.2F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        LblJoursOuvres.Location = New Point(39, 24)
        LblJoursOuvres.Name = "LblJoursOuvres"
        LblJoursOuvres.Size = New Size(52, 50)
        LblJoursOuvres.TabIndex = 1
        LblJoursOuvres.Text = "--"
        ' 
        ' Label14
        ' 
        Label14.AutoSize = True
        Label14.Font = New Font("Segoe UI", 10F, FontStyle.Bold)
        Label14.Location = New Point(23, 74)
        Label14.Name = "Label14"
        Label14.Size = New Size(109, 23)
        Label14.TabIndex = 0
        Label14.Text = "Jours ouvrés"
        ' 
        ' Panel5
        ' 
        Panel5.BackColor = Color.WhiteSmoke
        Panel5.Controls.Add(Button6)
        Panel5.Controls.Add(DtpMoisAnnee)
        Panel5.Controls.Add(CmbEmploye)
        Panel5.Controls.Add(Button4)
        Panel5.Controls.Add(Label7)
        Panel5.Controls.Add(Label6)
        Panel5.Location = New Point(19, 31)
        Panel5.Name = "Panel5"
        Panel5.Size = New Size(760, 253)
        Panel5.TabIndex = 0
        ' 
        ' Button6
        ' 
        Button6.Location = New Point(233, 157)
        Button6.Name = "Button6"
        Button6.Size = New Size(198, 62)
        Button6.TabIndex = 47
        Button6.Text = "🖨️ Imprimer"
        Button6.UseVisualStyleBackColor = True
        ' 
        ' DtpMoisAnnee
        ' 
        DtpMoisAnnee.Location = New Point(165, 38)
        DtpMoisAnnee.Name = "DtpMoisAnnee"
        DtpMoisAnnee.Size = New Size(518, 27)
        DtpMoisAnnee.TabIndex = 46
        ' 
        ' CmbEmploye
        ' 
        CmbEmploye.FormattingEnabled = True
        CmbEmploye.Location = New Point(165, 88)
        CmbEmploye.Name = "CmbEmploye"
        CmbEmploye.Size = New Size(518, 28)
        CmbEmploye.TabIndex = 45
        ' 
        ' Button4
        ' 
        Button4.BackColor = Color.FromArgb(CByte(43), CByte(61), CByte(99))
        Button4.ForeColor = SystemColors.ButtonHighlight
        Button4.Location = New Point(32, 157)
        Button4.Name = "Button4"
        Button4.Size = New Size(179, 62)
        Button4.TabIndex = 43
        Button4.Text = "🔍 Générer le rapport"
        Button4.UseVisualStyleBackColor = False
        ' 
        ' Label7
        ' 
        Label7.AutoSize = True
        Label7.Location = New Point(62, 91)
        Label7.Name = "Label7"
        Label7.Size = New Size(74, 20)
        Label7.TabIndex = 1
        Label7.Text = "Employé :"
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.Location = New Point(32, 38)
        Label6.Name = "Label6"
        Label6.Size = New Size(104, 20)
        Label6.TabIndex = 0
        Label6.Text = "Mois / Année :"
        ' 
        ' Frmpointage
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.FromArgb(CByte(240), CByte(245), CByte(250))
        ClientSize = New Size(1348, 753)
        Controls.Add(TabControl1)
        Controls.Add(pnlHeader)
        Controls.Add(Panel1)
        Name = "Frmpointage"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Frmpoinrage"
        Panel1.ResumeLayout(False)
        Panel1.PerformLayout()
        Panel2.ResumeLayout(False)
        Panel2.PerformLayout()
        CType(PictureBox2, ComponentModel.ISupportInitialize).EndInit()
        pnlHeader.ResumeLayout(False)
        pnlHeader.PerformLayout()
        Panel4.ResumeLayout(False)
        CType(DataGridView1, ComponentModel.ISupportInitialize).EndInit()
        TabControl1.ResumeLayout(False)
        TabPage1.ResumeLayout(False)
        TabPage2.ResumeLayout(False)
        Panel6.ResumeLayout(False)
        Panel6.PerformLayout()
        Panel8.ResumeLayout(False)
        Panel8.PerformLayout()
        Panel11.ResumeLayout(False)
        Panel11.PerformLayout()
        Panel14.ResumeLayout(False)
        Panel14.PerformLayout()
        Panel5.ResumeLayout(False)
        Panel5.PerformLayout()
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
    Friend WithEvents pnlHeader As Panel
    Friend WithEvents Panel4 As Panel
    Friend WithEvents Label4 As Label
    Friend WithEvents Panel3 As Panel
    Friend WithEvents Label35 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents DataGridView1 As DataGridView
    Friend WithEvents BtnExporter As Button
    Friend WithEvents BtnGenererRapport As Button
    Friend WithEvents DtpDate As DateTimePicker
    Friend WithEvents TabControl1 As TabControl
    Friend WithEvents TabPage1 As TabPage
    Friend WithEvents TabPage2 As TabPage
    Friend WithEvents Panel5 As Panel
    Friend WithEvents DtpMoisAnnee As DateTimePicker
    Friend WithEvents CmbEmploye As ComboBox
    Friend WithEvents Button4 As Button
    Friend WithEvents Label7 As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents Panel7 As Panel
    Friend WithEvents Panel9 As Panel
    Friend WithEvents Panel6 As Panel
    Friend WithEvents LblHeuresSup As Label
    Friend WithEvents Label12 As Label
    Friend WithEvents Panel8 As Panel
    Friend WithEvents LblRetards As Label
    Friend WithEvents Label15 As Label
    Friend WithEvents Panel10 As Panel
    Friend WithEvents Panel11 As Panel
    Friend WithEvents Panel12 As Panel
    Friend WithEvents LblAbsences As Label
    Friend WithEvents Label9 As Label
    Friend WithEvents Panel14 As Panel
    Friend WithEvents LblJoursOuvres As Label
    Friend WithEvents Label14 As Label
    Friend WithEvents Button6 As Button
    Friend WithEvents Button8 As Button
End Class
