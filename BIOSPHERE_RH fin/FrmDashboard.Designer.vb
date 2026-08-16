<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmDashboard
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmDashboard))
        Panel1 = New Panel()
        Button8 = New Button()
        Button3 = New Button()
        Panel13 = New Panel()
        Button12 = New Button()
        Button10 = New Button()
        Button5 = New Button()
        Button2 = New Button()
        Button6 = New Button()
        Button1 = New Button()
        Button11 = New Button()
        Button9 = New Button()
        Label2 = New Label()
        Label3 = New Label()
        Panel2 = New Panel()
        PictureBox2 = New PictureBox()
        Label1 = New Label()
        lblSousTitre = New Label()
        FileSystemWatcher1 = New IO.FileSystemWatcher()
        NpgsqlCommandBuilder1 = New Npgsql.NpgsqlCommandBuilder()
        Panel3 = New Panel()
        Label6 = New Label()
        lblEmployes = New Label()
        Label4 = New Label()
        Panel4 = New Panel()
        Panel10 = New Panel()
        Label7 = New Label()
        lblConges = New Label()
        Label9 = New Label()
        Panel5 = New Panel()
        Label10 = New Label()
        lblCandidatures = New Label()
        Label12 = New Label()
        Panel6 = New Panel()
        Label13 = New Label()
        lblFormations = New Label()
        Label15 = New Label()
        Panel8 = New Panel()
        Panel7 = New Panel()
        Panel9 = New Panel()
        Panel11 = New Panel()
        Label16 = New Label()
        lstConges = New ListBox()
        Panel12 = New Panel()
        lstCandidatures = New ListBox()
        Label17 = New Label()
        Label36 = New Label()
        Button4 = New Button()
        Label35 = New Label()
        Panel14 = New Panel()
        Panel1.SuspendLayout()
        Panel2.SuspendLayout()
        CType(PictureBox2, ComponentModel.ISupportInitialize).BeginInit()
        CType(FileSystemWatcher1, ComponentModel.ISupportInitialize).BeginInit()
        Panel3.SuspendLayout()
        Panel4.SuspendLayout()
        Panel5.SuspendLayout()
        Panel6.SuspendLayout()
        Panel11.SuspendLayout()
        Panel12.SuspendLayout()
        Panel14.SuspendLayout()
        SuspendLayout()
        ' 
        ' Panel1
        ' 
        Panel1.BackColor = Color.FromArgb(CByte(43), CByte(61), CByte(99))
        Panel1.Controls.Add(Button8)
        Panel1.Controls.Add(Button3)
        Panel1.Controls.Add(Panel13)
        Panel1.Controls.Add(Button12)
        Panel1.Controls.Add(Button10)
        Panel1.Controls.Add(Button5)
        Panel1.Controls.Add(Button2)
        Panel1.Controls.Add(Button6)
        Panel1.Controls.Add(Button1)
        Panel1.Controls.Add(Button11)
        Panel1.Controls.Add(Button9)
        Panel1.Controls.Add(Label2)
        Panel1.Controls.Add(Label3)
        Panel1.Controls.Add(Panel2)
        Panel1.Dock = DockStyle.Left
        Panel1.Location = New Point(0, 0)
        Panel1.Name = "Panel1"
        Panel1.Size = New Size(237, 753)
        Panel1.TabIndex = 0
        ' 
        ' Button8
        ' 
        Button8.BackColor = Color.FromArgb(CByte(43), CByte(61), CByte(99))
        Button8.FlatAppearance.BorderSize = 0
        Button8.FlatStyle = FlatStyle.Flat
        Button8.ForeColor = Color.WhiteSmoke
        Button8.Location = New Point(0, 536)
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
        Button3.Location = New Point(3, 359)
        Button3.Name = "Button3"
        Button3.Size = New Size(238, 40)
        Button3.TabIndex = 33
        Button3.Text = "  💰 Paie"
        Button3.TextAlign = ContentAlignment.MiddleLeft
        Button3.UseVisualStyleBackColor = False
        ' 
        ' Panel13
        ' 
        Panel13.Location = New Point(239, 34)
        Panel13.Name = "Panel13"
        Panel13.Size = New Size(842, 72)
        Panel13.TabIndex = 25
        ' 
        ' Button12
        ' 
        Button12.BackColor = Color.FromArgb(CByte(43), CByte(61), CByte(99))
        Button12.FlatAppearance.BorderSize = 0
        Button12.FlatStyle = FlatStyle.Flat
        Button12.ForeColor = Color.WhiteSmoke
        Button12.Location = New Point(1, 497)
        Button12.Name = "Button12"
        Button12.Size = New Size(234, 40)
        Button12.TabIndex = 32
        Button12.Text = "  ✉ Communication"
        Button12.TextAlign = ContentAlignment.MiddleLeft
        Button12.UseVisualStyleBackColor = False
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
        ' Button5
        ' 
        Button5.BackColor = Color.FromArgb(CByte(43), CByte(61), CByte(99))
        Button5.FlatAppearance.BorderSize = 0
        Button5.FlatStyle = FlatStyle.Flat
        Button5.ForeColor = Color.WhiteSmoke
        Button5.Location = New Point(1, 656)
        Button5.Name = "Button5"
        Button5.Size = New Size(238, 40)
        Button5.TabIndex = 31
        Button5.Text = "  🚪  Déconnexion"
        Button5.TextAlign = ContentAlignment.MiddleLeft
        Button5.UseVisualStyleBackColor = False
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
        ' Button6
        ' 
        Button6.BackColor = Color.FromArgb(CByte(43), CByte(61), CByte(99))
        Button6.FlatAppearance.BorderSize = 0
        Button6.FlatStyle = FlatStyle.Flat
        Button6.ForeColor = Color.WhiteSmoke
        Button6.Location = New Point(1, 451)
        Button6.Name = "Button6"
        Button6.Size = New Size(235, 40)
        Button6.TabIndex = 30
        Button6.Text = "  🎓 Formation"
        Button6.TextAlign = ContentAlignment.MiddleLeft
        Button6.UseVisualStyleBackColor = False
        ' 
        ' Button1
        ' 
        Button1.BackColor = Color.LightSteelBlue
        Button1.FlatAppearance.BorderSize = 0
        Button1.FlatStyle = FlatStyle.Flat
        Button1.ForeColor = Color.Black
        Button1.ImageAlign = ContentAlignment.MiddleLeft
        Button1.Location = New Point(0, 169)
        Button1.Name = "Button1"
        Button1.Size = New Size(238, 40)
        Button1.TabIndex = 7
        Button1.Text = "  📊 Tableau de bord"
        Button1.TextAlign = ContentAlignment.MiddleLeft
        Button1.UseVisualStyleBackColor = False
        ' 
        ' Button11
        ' 
        Button11.BackColor = Color.FromArgb(CByte(43), CByte(61), CByte(99))
        Button11.FlatAppearance.BorderSize = 0
        Button11.FlatStyle = FlatStyle.Flat
        Button11.ForeColor = Color.WhiteSmoke
        Button11.Location = New Point(8, 311)
        Button11.Name = "Button11"
        Button11.Size = New Size(238, 40)
        Button11.TabIndex = 29
        Button11.Text = "🏢 Recrutement"
        Button11.TextAlign = ContentAlignment.MiddleLeft
        Button11.UseVisualStyleBackColor = False
        ' 
        ' Button9
        ' 
        Button9.BackColor = Color.FromArgb(CByte(43), CByte(61), CByte(99))
        Button9.FlatAppearance.BorderSize = 0
        Button9.FlatStyle = FlatStyle.Flat
        Button9.ForeColor = Color.WhiteSmoke
        Button9.Location = New Point(1, 405)
        Button9.Name = "Button9"
        Button9.Size = New Size(238, 40)
        Button9.TabIndex = 28
        Button9.Text = "  ⏱Pointage"
        Button9.TextAlign = ContentAlignment.MiddleLeft
        Button9.UseVisualStyleBackColor = False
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
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.ForeColor = SystemColors.ButtonFace
        Label3.Location = New Point(10, 624)
        Label3.Name = "Label3"
        Label3.Size = New Size(70, 20)
        Label3.TabIndex = 27
        Label3.Text = "SYSTÈME"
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
        ' FileSystemWatcher1
        ' 
        FileSystemWatcher1.EnableRaisingEvents = True
        FileSystemWatcher1.SynchronizingObject = Me
        ' 
        ' NpgsqlCommandBuilder1
        ' 
        NpgsqlCommandBuilder1.QuotePrefix = """"
        NpgsqlCommandBuilder1.QuoteSuffix = """"
        ' 
        ' Panel3
        ' 
        Panel3.BackColor = Color.White
        Panel3.BorderStyle = BorderStyle.FixedSingle
        Panel3.Controls.Add(Label6)
        Panel3.Controls.Add(lblEmployes)
        Panel3.Controls.Add(Label4)
        Panel3.Location = New Point(247, 154)
        Panel3.Name = "Panel3"
        Panel3.Size = New Size(253, 163)
        Panel3.TabIndex = 2
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.BackColor = Color.Honeydew
        Label6.ForeColor = Color.DarkGreen
        Label6.Location = New Point(74, 121)
        Label6.Name = "Label6"
        Label6.Size = New Size(82, 20)
        Label6.TabIndex = 2
        Label6.Text = "+2 ce mois"
        ' 
        ' lblEmployes
        ' 
        lblEmployes.AutoSize = True
        lblEmployes.Font = New Font("Segoe UI", 22.2F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblEmployes.Location = New Point(84, 65)
        lblEmployes.Name = "lblEmployes"
        lblEmployes.Size = New Size(62, 50)
        lblEmployes.TabIndex = 1
        lblEmployes.Text = "47"
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Font = New Font("Segoe UI", 10F, FontStyle.Bold)
        Label4.Location = New Point(51, 29)
        Label4.Name = "Label4"
        Label4.Size = New Size(137, 23)
        Label4.TabIndex = 0
        Label4.Text = "Employés Actifs"
        ' 
        ' Panel4
        ' 
        Panel4.BackColor = Color.White
        Panel4.BorderStyle = BorderStyle.FixedSingle
        Panel4.Controls.Add(Panel10)
        Panel4.Controls.Add(Label7)
        Panel4.Controls.Add(lblConges)
        Panel4.Controls.Add(Label9)
        Panel4.Location = New Point(522, 153)
        Panel4.Name = "Panel4"
        Panel4.Size = New Size(253, 163)
        Panel4.TabIndex = 3
        ' 
        ' Panel10
        ' 
        Panel10.BackColor = Color.DimGray
        Panel10.ForeColor = SystemColors.ControlDarkDark
        Panel10.Location = New Point(0, -1)
        Panel10.Name = "Panel10"
        Panel10.Size = New Size(252, 17)
        Panel10.TabIndex = 4
        ' 
        ' Label7
        ' 
        Label7.AutoSize = True
        Label7.BackColor = Color.Gainsboro
        Label7.ForeColor = SystemColors.ActiveCaptionText
        Label7.Location = New Point(92, 120)
        Label7.Name = "Label7"
        Label7.Size = New Size(61, 20)
        Label7.TabIndex = 2
        Label7.Text = "à traiter"
        ' 
        ' lblConges
        ' 
        lblConges.AutoSize = True
        lblConges.Font = New Font("Segoe UI", 22.2F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblConges.Location = New Point(105, 56)
        lblConges.Name = "lblConges"
        lblConges.Size = New Size(42, 50)
        lblConges.TabIndex = 1
        lblConges.Text = "7"
        ' 
        ' Label9
        ' 
        Label9.AutoSize = True
        Label9.Font = New Font("Segoe UI", 10F, FontStyle.Bold)
        Label9.Location = New Point(53, 23)
        Label9.Name = "Label9"
        Label9.Size = New Size(155, 23)
        Label9.TabIndex = 0
        Label9.Text = "Congés en attente"
        ' 
        ' Panel5
        ' 
        Panel5.BackColor = Color.White
        Panel5.BorderStyle = BorderStyle.FixedSingle
        Panel5.Controls.Add(Label10)
        Panel5.Controls.Add(lblCandidatures)
        Panel5.Controls.Add(Label12)
        Panel5.Location = New Point(802, 154)
        Panel5.Name = "Panel5"
        Panel5.Size = New Size(253, 163)
        Panel5.TabIndex = 4
        ' 
        ' Label10
        ' 
        Label10.AutoSize = True
        Label10.BackColor = Color.PeachPuff
        Label10.ForeColor = Color.Chocolate
        Label10.Location = New Point(90, 121)
        Label10.Name = "Label10"
        Label10.Size = New Size(80, 20)
        Label10.TabIndex = 2
        Label10.Text = "4 entretien"
        ' 
        ' lblCandidatures
        ' 
        lblCandidatures.AutoSize = True
        lblCandidatures.Font = New Font("Segoe UI", 22.2F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblCandidatures.Location = New Point(94, 56)
        lblCandidatures.Name = "lblCandidatures"
        lblCandidatures.Size = New Size(62, 50)
        lblCandidatures.TabIndex = 1
        lblCandidatures.Text = "12"
        ' 
        ' Label12
        ' 
        Label12.AutoSize = True
        Label12.Font = New Font("Segoe UI", 10F, FontStyle.Bold)
        Label12.Location = New Point(38, 24)
        Label12.Name = "Label12"
        Label12.Size = New Size(171, 23)
        Label12.TabIndex = 0
        Label12.Text = "Candidatures reçues"
        ' 
        ' Panel6
        ' 
        Panel6.BackColor = Color.White
        Panel6.BorderStyle = BorderStyle.FixedSingle
        Panel6.Controls.Add(Label13)
        Panel6.Controls.Add(lblFormations)
        Panel6.Controls.Add(Label15)
        Panel6.Controls.Add(Panel8)
        Panel6.Location = New Point(1083, 154)
        Panel6.Name = "Panel6"
        Panel6.Size = New Size(253, 163)
        Panel6.TabIndex = 4
        ' 
        ' Label13
        ' 
        Label13.AutoSize = True
        Label13.BackColor = Color.LightSteelBlue
        Label13.Location = New Point(102, 121)
        Label13.Name = "Label13"
        Label13.Size = New Size(61, 20)
        Label13.TabIndex = 2
        Label13.Text = "à traiter"
        ' 
        ' lblFormations
        ' 
        lblFormations.AutoSize = True
        lblFormations.Font = New Font("Segoe UI", 22.2F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblFormations.Location = New Point(110, 56)
        lblFormations.Name = "lblFormations"
        lblFormations.Size = New Size(42, 50)
        lblFormations.TabIndex = 1
        lblFormations.Text = "3"
        ' 
        ' Label15
        ' 
        Label15.Font = New Font("Segoe UI", 10F, FontStyle.Bold)
        Label15.Location = New Point(39, 24)
        Label15.Name = "Label15"
        Label15.Size = New Size(182, 31)
        Label15.TabIndex = 0
        Label15.Text = "Formations planifiées"
        ' 
        ' Panel8
        ' 
        Panel8.BackColor = Color.LightSteelBlue
        Panel8.Location = New Point(0, 0)
        Panel8.Name = "Panel8"
        Panel8.Size = New Size(252, 17)
        Panel8.TabIndex = 4
        ' 
        ' Panel7
        ' 
        Panel7.BackColor = Color.ForestGreen
        Panel7.Location = New Point(246, 153)
        Panel7.Name = "Panel7"
        Panel7.Size = New Size(254, 17)
        Panel7.TabIndex = 3
        ' 
        ' Panel9
        ' 
        Panel9.BackColor = Color.SandyBrown
        Panel9.Location = New Point(801, 153)
        Panel9.Name = "Panel9"
        Panel9.Size = New Size(256, 17)
        Panel9.TabIndex = 4
        ' 
        ' Panel11
        ' 
        Panel11.BackColor = Color.White
        Panel11.Controls.Add(Label16)
        Panel11.Controls.Add(lstConges)
        Panel11.Location = New Point(289, 359)
        Panel11.Name = "Panel11"
        Panel11.Size = New Size(469, 382)
        Panel11.TabIndex = 5
        ' 
        ' Label16
        ' 
        Label16.AutoSize = True
        Label16.Font = New Font("Segoe UI Semibold", 12F, FontStyle.Bold)
        Label16.ForeColor = Color.FromArgb(CByte(43), CByte(61), CByte(99))
        Label16.Location = New Point(23, 26)
        Label16.Name = "Label16"
        Label16.Size = New Size(283, 28)
        Label16.TabIndex = 3
        Label16.Text = "Demandes de congé récentes"
        ' 
        ' lstConges
        ' 
        lstConges.FormattingEnabled = True
        lstConges.Location = New Point(23, 67)
        lstConges.Name = "lstConges"
        lstConges.Size = New Size(395, 304)
        lstConges.TabIndex = 25
        ' 
        ' Panel12
        ' 
        Panel12.BackColor = Color.White
        Panel12.Controls.Add(lstCandidatures)
        Panel12.Controls.Add(Label17)
        Panel12.Location = New Point(779, 359)
        Panel12.Name = "Panel12"
        Panel12.Size = New Size(524, 382)
        Panel12.TabIndex = 6
        ' 
        ' lstCandidatures
        ' 
        lstCandidatures.FormattingEnabled = True
        lstCandidatures.Location = New Point(23, 67)
        lstCandidatures.Name = "lstCandidatures"
        lstCandidatures.Size = New Size(454, 304)
        lstCandidatures.TabIndex = 23
        ' 
        ' Label17
        ' 
        Label17.AutoSize = True
        Label17.Font = New Font("Segoe UI Semibold", 12F, FontStyle.Bold)
        Label17.ForeColor = Color.FromArgb(CByte(43), CByte(61), CByte(99))
        Label17.Location = New Point(21, 26)
        Label17.Name = "Label17"
        Label17.Size = New Size(214, 28)
        Label17.TabIndex = 3
        Label17.Text = "Candidatures récentes"
        ' 
        ' Label36
        ' 
        Label36.AutoSize = True
        Label36.Font = New Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label36.ForeColor = Color.Gray
        Label36.Location = New Point(24, 83)
        Label36.Name = "Label36"
        Label36.Size = New Size(312, 23)
        Label36.TabIndex = 23
        Label36.Text = "Jeudi 26 mars 2026 -- Bienvenue, ichrak"
        ' 
        ' Button4
        ' 
        Button4.BackColor = Color.FromArgb(CByte(43), CByte(61), CByte(99))
        Button4.FlatStyle = FlatStyle.Popup
        Button4.Font = New Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Button4.ForeColor = SystemColors.ButtonHighlight
        Button4.Location = New Point(867, 37)
        Button4.Name = "Button4"
        Button4.Size = New Size(200, 57)
        Button4.TabIndex = 24
        Button4.Text = "⬇  Exporter le rapport"
        Button4.UseVisualStyleBackColor = False
        ' 
        ' Label35
        ' 
        Label35.AutoSize = True
        Label35.Font = New Font("Times New Roman", 19.8000011F, FontStyle.Bold)
        Label35.ForeColor = Color.FromArgb(CByte(43), CByte(61), CByte(99))
        Label35.Location = New Point(11, 37)
        Label35.Name = "Label35"
        Label35.Size = New Size(413, 38)
        Label35.TabIndex = 5
        Label35.Text = "Tableau de bord — Accueil"
        ' 
        ' Panel14
        ' 
        Panel14.BackColor = Color.FromArgb(CByte(240), CByte(245), CByte(250))
        Panel14.BorderStyle = BorderStyle.FixedSingle
        Panel14.Controls.Add(Label35)
        Panel14.Controls.Add(Button4)
        Panel14.Controls.Add(Label36)
        Panel14.Location = New Point(237, -13)
        Panel14.Name = "Panel14"
        Panel14.Size = New Size(1163, 125)
        Panel14.TabIndex = 24
        ' 
        ' FrmDashboard
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.FromArgb(CByte(240), CByte(245), CByte(250))
        ClientSize = New Size(1348, 753)
        Controls.Add(Panel14)
        Controls.Add(Panel12)
        Controls.Add(Panel11)
        Controls.Add(Panel7)
        Controls.Add(Panel9)
        Controls.Add(Panel5)
        Controls.Add(Panel6)
        Controls.Add(Panel4)
        Controls.Add(Panel3)
        Controls.Add(Panel1)
        Name = "FrmDashboard"
        StartPosition = FormStartPosition.CenterScreen
        Text = "BIOSPHÈRE — Gestion des Ressources Humaines"
        Panel1.ResumeLayout(False)
        Panel1.PerformLayout()
        Panel2.ResumeLayout(False)
        Panel2.PerformLayout()
        CType(PictureBox2, ComponentModel.ISupportInitialize).EndInit()
        CType(FileSystemWatcher1, ComponentModel.ISupportInitialize).EndInit()
        Panel3.ResumeLayout(False)
        Panel3.PerformLayout()
        Panel4.ResumeLayout(False)
        Panel4.PerformLayout()
        Panel5.ResumeLayout(False)
        Panel5.PerformLayout()
        Panel6.ResumeLayout(False)
        Panel6.PerformLayout()
        Panel11.ResumeLayout(False)
        Panel11.PerformLayout()
        Panel12.ResumeLayout(False)
        Panel12.PerformLayout()
        Panel14.ResumeLayout(False)
        Panel14.PerformLayout()
        ResumeLayout(False)
    End Sub

    Friend WithEvents Panel1 As Panel
    Friend WithEvents Label1 As Label
    Friend WithEvents lblSousTitre As Label
    Friend WithEvents Panel2 As Panel
    Friend WithEvents FileSystemWatcher1 As IO.FileSystemWatcher
    Friend WithEvents NpgsqlCommandBuilder1 As Npgsql.NpgsqlCommandBuilder
    Friend WithEvents Button2 As Button
    Friend WithEvents Button1 As Button
    Friend WithEvents Label2 As Label
    Friend WithEvents Button10 As Button
    Friend WithEvents Panel3 As Panel
    Friend WithEvents Label6 As Label
    Friend WithEvents lblEmployes As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents Panel5 As Panel
    Friend WithEvents Label10 As Label
    Friend WithEvents lblCandidatures As Label
    Friend WithEvents Label12 As Label
    Friend WithEvents Panel6 As Panel
    Friend WithEvents Label13 As Label
    Friend WithEvents lblFormations As Label
    Friend WithEvents Label15 As Label
    Friend WithEvents Panel4 As Panel
    Friend WithEvents Label7 As Label
    Friend WithEvents lblConges As Label
    Friend WithEvents Label9 As Label
    Friend WithEvents Panel7 As Panel
    Friend WithEvents Panel12 As Panel
    Friend WithEvents Panel11 As Panel
    Friend WithEvents Panel8 As Panel
    Friend WithEvents Panel9 As Panel
    Friend WithEvents Panel10 As Panel
    Friend WithEvents Label17 As Label
    Friend WithEvents Label16 As Label
    Friend WithEvents PictureBox2 As PictureBox
    Friend WithEvents Label35 As Label
    Friend WithEvents Button4 As Button
    Friend WithEvents Label36 As Label
    Friend WithEvents Panel13 As Panel
    Friend WithEvents Panel14 As Panel
    Friend WithEvents Button3 As Button
    Friend WithEvents Button12 As Button
    Friend WithEvents Button5 As Button
    Friend WithEvents Button6 As Button
    Friend WithEvents Button11 As Button
    Friend WithEvents Button9 As Button
    Friend WithEvents Label3 As Label
    Friend WithEvents lstCandidatures As ListBox
    Friend WithEvents lstConges As ListBox
    Friend WithEvents Button8 As Button
End Class
