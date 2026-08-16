<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmPaie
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmPaie))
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
        DateTimePicker1 = New DateTimePicker()
        Button6 = New Button()
        Button4 = New Button()
        Label35 = New Label()
        TabControl1 = New TabControl()
        TabPage1 = New TabPage()
        DataGridView1 = New DataGridView()
        Label8 = New Label()
        Label6 = New Label()
        Panel9 = New Panel()
        Panel5 = New Panel()
        LblFichesGenerees = New Label()
        Label7 = New Label()
        Label12 = New Label()
        Panel6 = New Panel()
        LblTotalRetenues = New Label()
        Label13 = New Label()
        Label15 = New Label()
        Panel8 = New Panel()
        Panel4 = New Panel()
        Panel10 = New Panel()
        Label10 = New Label()
        LblMasseSalariale = New Label()
        Label4 = New Label()
        TabPage2 = New TabPage()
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
        BtnImprimerPDF = New Button()
        BtnEnregistrer = New Button()
        NumAbsences = New NumericUpDown()
        Label18 = New Label()
        NumIndemnites = New NumericUpDown()
        Label17 = New Label()
        NumPrimes = New NumericUpDown()
        Label16 = New Label()
        NumHeuresSup = New NumericUpDown()
        Label14 = New Label()
        CmbEmploye = New ComboBox()
        Label9 = New Label()
        NpgsqlDataAdapter1 = New Npgsql.NpgsqlDataAdapter()
        BackgroundWorker1 = New ComponentModel.BackgroundWorker()
        Panel1.SuspendLayout()
        Panel2.SuspendLayout()
        CType(PictureBox2, ComponentModel.ISupportInitialize).BeginInit()
        pnlHeader.SuspendLayout()
        TabControl1.SuspendLayout()
        TabPage1.SuspendLayout()
        CType(DataGridView1, ComponentModel.ISupportInitialize).BeginInit()
        Panel5.SuspendLayout()
        Panel6.SuspendLayout()
        Panel4.SuspendLayout()
        TabPage2.SuspendLayout()
        GroupBox2.SuspendLayout()
        GroupBox1.SuspendLayout()
        CType(NumAbsences, ComponentModel.ISupportInitialize).BeginInit()
        CType(NumIndemnites, ComponentModel.ISupportInitialize).BeginInit()
        CType(NumPrimes, ComponentModel.ISupportInitialize).BeginInit()
        CType(NumHeuresSup, ComponentModel.ISupportInitialize).BeginInit()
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
        Panel1.TabIndex = 27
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
        Button3.BackColor = Color.LightSteelBlue
        Button3.FlatAppearance.BorderSize = 0
        Button3.FlatStyle = FlatStyle.Flat
        Button3.ForeColor = Color.Black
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
        pnlHeader.TabIndex = 28
        ' 
        ' DateTimePicker1
        ' 
        DateTimePicker1.Location = New Point(42, 35)
        DateTimePicker1.Name = "DateTimePicker1"
        DateTimePicker1.Size = New Size(250, 27)
        DateTimePicker1.TabIndex = 30
        ' 
        ' Button6
        ' 
        Button6.BackColor = Color.FromArgb(CByte(43), CByte(61), CByte(99))
        Button6.FlatStyle = FlatStyle.Popup
        Button6.Font = New Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Button6.ForeColor = SystemColors.ButtonHighlight
        Button6.Location = New Point(804, 32)
        Button6.Name = "Button6"
        Button6.Size = New Size(164, 37)
        Button6.TabIndex = 29
        Button6.Text = "+  Nouvelle fiche "
        Button6.UseVisualStyleBackColor = False
        ' 
        ' Button4
        ' 
        Button4.BackColor = Color.FromArgb(CByte(43), CByte(61), CByte(99))
        Button4.FlatStyle = FlatStyle.Popup
        Button4.Font = New Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Button4.ForeColor = Color.White
        Button4.Location = New Point(654, 32)
        Button4.Name = "Button4"
        Button4.Size = New Size(120, 37)
        Button4.TabIndex = 28
        Button4.Text = "⬇  Exporter"
        Button4.UseVisualStyleBackColor = False
        ' 
        ' Label35
        ' 
        Label35.AutoSize = True
        Label35.Font = New Font("Times New Roman", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label35.ForeColor = Color.FromArgb(CByte(43), CByte(61), CByte(99))
        Label35.Location = New Point(29, 27)
        Label35.Name = "Label35"
        Label35.Size = New Size(274, 38)
        Label35.TabIndex = 5
        Label35.Text = "Gestion de la paie"
        ' 
        ' TabControl1
        ' 
        TabControl1.Controls.Add(TabPage1)
        TabControl1.Controls.Add(TabPage2)
        TabControl1.Location = New Point(287, 124)
        TabControl1.Name = "TabControl1"
        TabControl1.SelectedIndex = 0
        TabControl1.Size = New Size(1047, 563)
        TabControl1.TabIndex = 49
        ' 
        ' TabPage1
        ' 
        TabPage1.Controls.Add(DateTimePicker1)
        TabPage1.Controls.Add(DataGridView1)
        TabPage1.Controls.Add(Button6)
        TabPage1.Controls.Add(Button4)
        TabPage1.Controls.Add(Label8)
        TabPage1.Controls.Add(Label6)
        TabPage1.Controls.Add(Panel9)
        TabPage1.Controls.Add(Panel5)
        TabPage1.Controls.Add(Panel6)
        TabPage1.Controls.Add(Panel4)
        TabPage1.Location = New Point(4, 29)
        TabPage1.Name = "TabPage1"
        TabPage1.Padding = New Padding(3)
        TabPage1.Size = New Size(1039, 530)
        TabPage1.TabIndex = 0
        TabPage1.Text = "Liste des fiches"
        TabPage1.UseVisualStyleBackColor = True
        ' 
        ' DataGridView1
        ' 
        DataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        DataGridView1.Location = New Point(10, 272)
        DataGridView1.Name = "DataGridView1"
        DataGridView1.RowHeadersWidth = 51
        DataGridView1.RowTemplate.Height = 35
        DataGridView1.Size = New Size(1015, 252)
        DataGridView1.TabIndex = 13
        ' 
        ' Label8
        ' 
        Label8.AutoSize = True
        Label8.Location = New Point(139, 233)
        Label8.Name = "Label8"
        Label8.Size = New Size(53, 20)
        Label8.TabIndex = 12
        Label8.Text = "Label8"
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.Location = New Point(18, 233)
        Label6.Name = "Label6"
        Label6.Size = New Size(122, 20)
        Label6.TabIndex = 11
        Label6.Text = "Fiches de paie —"
        ' 
        ' Panel9
        ' 
        Panel9.BackColor = Color.SandyBrown
        Panel9.Location = New Point(361, 97)
        Panel9.Name = "Panel9"
        Panel9.Size = New Size(186, 10)
        Panel9.TabIndex = 8
        ' 
        ' Panel5
        ' 
        Panel5.BackColor = Color.Transparent
        Panel5.BorderStyle = BorderStyle.FixedSingle
        Panel5.Controls.Add(LblFichesGenerees)
        Panel5.Controls.Add(Label7)
        Panel5.Controls.Add(Label12)
        Panel5.Location = New Point(362, 98)
        Panel5.Name = "Panel5"
        Panel5.Size = New Size(185, 106)
        Panel5.TabIndex = 9
        ' 
        ' LblFichesGenerees
        ' 
        LblFichesGenerees.AutoSize = True
        LblFichesGenerees.Font = New Font("Segoe UI", 17.2F)
        LblFichesGenerees.Location = New Point(72, 37)
        LblFichesGenerees.Name = "LblFichesGenerees"
        LblFichesGenerees.Size = New Size(33, 40)
        LblFichesGenerees.TabIndex = 5
        LblFichesGenerees.Text = "7"
        ' 
        ' Label7
        ' 
        Label7.AutoSize = True
        Label7.BackColor = Color.Transparent
        Label7.ForeColor = Color.Black
        Label7.Location = New Point(37, 77)
        Label7.Name = "Label7"
        Label7.Size = New Size(112, 20)
        Label7.TabIndex = 2
        Label7.Text = "employés actifs"
        ' 
        ' Label12
        ' 
        Label12.AutoSize = True
        Label12.Font = New Font("Segoe UI", 10F, FontStyle.Bold)
        Label12.Location = New Point(27, 14)
        Label12.Name = "Label12"
        Label12.Size = New Size(134, 23)
        Label12.TabIndex = 0
        Label12.Text = "Fiches générées"
        ' 
        ' Panel6
        ' 
        Panel6.BorderStyle = BorderStyle.FixedSingle
        Panel6.Controls.Add(LblTotalRetenues)
        Panel6.Controls.Add(Label13)
        Panel6.Controls.Add(Label15)
        Panel6.Controls.Add(Panel8)
        Panel6.Location = New Point(707, 98)
        Panel6.Name = "Panel6"
        Panel6.Size = New Size(190, 106)
        Panel6.TabIndex = 10
        ' 
        ' LblTotalRetenues
        ' 
        LblTotalRetenues.AutoSize = True
        LblTotalRetenues.Font = New Font("Segoe UI", 17.2F)
        LblTotalRetenues.Location = New Point(6, 37)
        LblTotalRetenues.Name = "LblTotalRetenues"
        LblTotalRetenues.Size = New Size(33, 40)
        LblTotalRetenues.TabIndex = 7
        LblTotalRetenues.Text = "7"
        ' 
        ' Label13
        ' 
        Label13.AutoSize = True
        Label13.BackColor = Color.Transparent
        Label13.Location = New Point(50, 75)
        Label13.Name = "Label13"
        Label13.Size = New Size(92, 20)
        Label13.TabIndex = 2
        Label13.Text = "CNSS + IRPP"
        ' 
        ' Label15
        ' 
        Label15.Font = New Font("Segoe UI", 10F, FontStyle.Bold)
        Label15.Location = New Point(26, 13)
        Label15.Name = "Label15"
        Label15.Size = New Size(182, 31)
        Label15.TabIndex = 0
        Label15.Text = "Total retenues"
        ' 
        ' Panel8
        ' 
        Panel8.BackColor = Color.LightSteelBlue
        Panel8.Location = New Point(0, 0)
        Panel8.Name = "Panel8"
        Panel8.Size = New Size(190, 10)
        Panel8.TabIndex = 4
        ' 
        ' Panel4
        ' 
        Panel4.BorderStyle = BorderStyle.FixedSingle
        Panel4.Controls.Add(Panel10)
        Panel4.Controls.Add(Label10)
        Panel4.Controls.Add(LblMasseSalariale)
        Panel4.Controls.Add(Label4)
        Panel4.Location = New Point(42, 96)
        Panel4.Name = "Panel4"
        Panel4.Size = New Size(188, 108)
        Panel4.TabIndex = 7
        ' 
        ' Panel10
        ' 
        Panel10.BackColor = Color.DimGray
        Panel10.ForeColor = SystemColors.ControlDarkDark
        Panel10.Location = New Point(0, -1)
        Panel10.Name = "Panel10"
        Panel10.Size = New Size(186, 11)
        Panel10.TabIndex = 4
        ' 
        ' Label10
        ' 
        Label10.AutoSize = True
        Label10.BackColor = Color.Transparent
        Label10.ForeColor = Color.Black
        Label10.Location = New Point(48, 82)
        Label10.Name = "Label10"
        Label10.Size = New Size(80, 20)
        Label10.TabIndex = 2
        Label10.Text = "4 entretien"
        ' 
        ' LblMasseSalariale
        ' 
        LblMasseSalariale.AutoSize = True
        LblMasseSalariale.Font = New Font("Segoe UI", 17.2F)
        LblMasseSalariale.Location = New Point(10, 40)
        LblMasseSalariale.Name = "LblMasseSalariale"
        LblMasseSalariale.Size = New Size(33, 40)
        LblMasseSalariale.TabIndex = 1
        LblMasseSalariale.Text = "7"
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Font = New Font("Segoe UI", 10F, FontStyle.Bold)
        Label4.Location = New Point(30, 12)
        Label4.Name = "Label4"
        Label4.Size = New Size(128, 23)
        Label4.TabIndex = 0
        Label4.Text = "Masse salariale"
        ' 
        ' TabPage2
        ' 
        TabPage2.Controls.Add(GroupBox2)
        TabPage2.Controls.Add(GroupBox1)
        TabPage2.Location = New Point(4, 29)
        TabPage2.Name = "TabPage2"
        TabPage2.Padding = New Padding(3)
        TabPage2.Size = New Size(1039, 530)
        TabPage2.TabIndex = 1
        TabPage2.Text = "Calculer un salaire"
        TabPage2.UseVisualStyleBackColor = True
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
        GroupBox2.Location = New Point(489, 15)
        GroupBox2.Name = "GroupBox2"
        GroupBox2.Size = New Size(395, 466)
        GroupBox2.TabIndex = 12
        GroupBox2.TabStop = False
        GroupBox2.Text = "Bulletin de salaire"
        ' 
        ' TxtSalaireNet
        ' 
        TxtSalaireNet.Location = New Point(149, 425)
        TxtSalaireNet.Name = "TxtSalaireNet"
        TxtSalaireNet.Size = New Size(226, 27)
        TxtSalaireNet.TabIndex = 52
        ' 
        ' TxtIRPP
        ' 
        TxtIRPP.Location = New Point(149, 363)
        TxtIRPP.Name = "TxtIRPP"
        TxtIRPP.Size = New Size(226, 27)
        TxtIRPP.TabIndex = 27
        ' 
        ' Label27
        ' 
        Label27.AutoSize = True
        Label27.Location = New Point(23, 432)
        Label27.Name = "Label27"
        Label27.Size = New Size(79, 20)
        Label27.TabIndex = 51
        Label27.Text = "Salaire net"
        ' 
        ' Label24
        ' 
        Label24.AutoSize = True
        Label24.Location = New Point(42, 363)
        Label24.Name = "Label24"
        Label24.Size = New Size(47, 40)
        Label24.TabIndex = 26
        Label24.Text = "IRPP " & vbCrLf & "(15%)"
        ' 
        ' Panel7
        ' 
        Panel7.BackColor = Color.Silver
        Panel7.Location = New Point(19, 406)
        Panel7.Name = "Panel7"
        Panel7.Size = New Size(356, 10)
        Panel7.TabIndex = 50
        ' 
        ' TxtCNSS
        ' 
        TxtCNSS.Location = New Point(149, 310)
        TxtCNSS.Name = "TxtCNSS"
        TxtCNSS.Size = New Size(226, 27)
        TxtCNSS.TabIndex = 25
        ' 
        ' Label25
        ' 
        Label25.AutoSize = True
        Label25.Location = New Point(40, 310)
        Label25.Name = "Label25"
        Label25.Size = New Size(58, 40)
        Label25.TabIndex = 24
        Label25.Text = "CNSS " & vbCrLf & "(9.18%)"
        ' 
        ' TxtSalaireBrut
        ' 
        TxtSalaireBrut.Location = New Point(149, 274)
        TxtSalaireBrut.Name = "TxtSalaireBrut"
        TxtSalaireBrut.Size = New Size(226, 27)
        TxtSalaireBrut.TabIndex = 23
        ' 
        ' Label26
        ' 
        Label26.AutoSize = True
        Label26.Location = New Point(17, 285)
        Label26.Name = "Label26"
        Label26.Size = New Size(85, 20)
        Label26.TabIndex = 22
        Label26.Text = "Salaire brut"
        ' 
        ' Panel3
        ' 
        Panel3.BackColor = Color.Silver
        Panel3.Location = New Point(20, 246)
        Panel3.Name = "Panel3"
        Panel3.Size = New Size(355, 10)
        Panel3.TabIndex = 21
        ' 
        ' TxtRetenuesAbsence
        ' 
        TxtRetenuesAbsence.Location = New Point(149, 210)
        TxtRetenuesAbsence.Name = "TxtRetenuesAbsence"
        TxtRetenuesAbsence.Size = New Size(222, 27)
        TxtRetenuesAbsence.TabIndex = 20
        ' 
        ' Label21
        ' 
        Label21.AutoSize = True
        Label21.Location = New Point(20, 199)
        Label21.Name = "Label21"
        Label21.Size = New Size(69, 40)
        Label21.TabIndex = 19
        Label21.Text = "Retenues" & vbCrLf & " absence"
        ' 
        ' TxtIndemnites
        ' 
        TxtIndemnites.Location = New Point(149, 160)
        TxtIndemnites.Name = "TxtIndemnites"
        TxtIndemnites.Size = New Size(222, 27)
        TxtIndemnites.TabIndex = 18
        ' 
        ' Label22
        ' 
        Label22.AutoSize = True
        Label22.Location = New Point(20, 167)
        Label22.Name = "Label22"
        Label22.Size = New Size(82, 20)
        Label22.TabIndex = 17
        Label22.Text = "Indemnités"
        ' 
        ' TxtPrimes
        ' 
        TxtPrimes.Location = New Point(149, 124)
        TxtPrimes.Name = "TxtPrimes"
        TxtPrimes.Size = New Size(222, 27)
        TxtPrimes.TabIndex = 16
        ' 
        ' Label20
        ' 
        Label20.AutoSize = True
        Label20.Location = New Point(20, 131)
        Label20.Name = "Label20"
        Label20.Size = New Size(53, 20)
        Label20.TabIndex = 15
        Label20.Text = "Primes"
        ' 
        ' TxtHeuresSup
        ' 
        TxtHeuresSup.Location = New Point(149, 76)
        TxtHeuresSup.Name = "TxtHeuresSup"
        TxtHeuresSup.Size = New Size(222, 27)
        TxtHeuresSup.TabIndex = 14
        ' 
        ' Label19
        ' 
        Label19.AutoSize = True
        Label19.Location = New Point(15, 76)
        Label19.Name = "Label19"
        Label19.Size = New Size(85, 40)
        Label19.TabIndex = 13
        Label19.Text = "Heures sup." & vbCrLf & " (×1.25)"
        ' 
        ' TxtSalaireBase
        ' 
        TxtSalaireBase.Location = New Point(149, 32)
        TxtSalaireBase.Name = "TxtSalaireBase"
        TxtSalaireBase.Size = New Size(222, 27)
        TxtSalaireBase.TabIndex = 12
        ' 
        ' Label23
        ' 
        Label23.AutoSize = True
        Label23.Location = New Point(19, 32)
        Label23.Name = "Label23"
        Label23.Size = New Size(79, 40)
        Label23.TabIndex = 0
        Label23.Text = "Salaire de " & vbCrLf & " base"
        ' 
        ' GroupBox1
        ' 
        GroupBox1.Controls.Add(BtnImprimerPDF)
        GroupBox1.Controls.Add(BtnEnregistrer)
        GroupBox1.Controls.Add(NumAbsences)
        GroupBox1.Controls.Add(Label18)
        GroupBox1.Controls.Add(NumIndemnites)
        GroupBox1.Controls.Add(Label17)
        GroupBox1.Controls.Add(NumPrimes)
        GroupBox1.Controls.Add(Label16)
        GroupBox1.Controls.Add(NumHeuresSup)
        GroupBox1.Controls.Add(Label14)
        GroupBox1.Controls.Add(CmbEmploye)
        GroupBox1.Controls.Add(Label9)
        GroupBox1.Location = New Point(38, 30)
        GroupBox1.Name = "GroupBox1"
        GroupBox1.Size = New Size(399, 401)
        GroupBox1.TabIndex = 0
        GroupBox1.TabStop = False
        GroupBox1.Text = "Paramètres du salaire"
        ' 
        ' BtnImprimerPDF
        ' 
        BtnImprimerPDF.Location = New Point(105, 333)
        BtnImprimerPDF.Name = "BtnImprimerPDF"
        BtnImprimerPDF.Size = New Size(154, 32)
        BtnImprimerPDF.TabIndex = 11
        BtnImprimerPDF.Text = "Imprimer PDF"
        BtnImprimerPDF.UseVisualStyleBackColor = True
        ' 
        ' BtnEnregistrer
        ' 
        BtnEnregistrer.BackColor = Color.FromArgb(CByte(43), CByte(61), CByte(99))
        BtnEnregistrer.ForeColor = SystemColors.ButtonHighlight
        BtnEnregistrer.Location = New Point(105, 286)
        BtnEnregistrer.Name = "BtnEnregistrer"
        BtnEnregistrer.Size = New Size(154, 40)
        BtnEnregistrer.TabIndex = 10
        BtnEnregistrer.Text = "Enregistrer la fiche"
        BtnEnregistrer.UseVisualStyleBackColor = False
        ' 
        ' NumAbsences
        ' 
        NumAbsences.Location = New Point(249, 226)
        NumAbsences.Name = "NumAbsences"
        NumAbsences.Size = New Size(88, 27)
        NumAbsences.TabIndex = 9
        ' 
        ' Label18
        ' 
        Label18.AutoSize = True
        Label18.Location = New Point(246, 181)
        Label18.Name = "Label18"
        Label18.Size = New Size(97, 40)
        Label18.TabIndex = 8
        Label18.Text = "Absences / " & vbCrLf & "retenues (DT)"
        ' 
        ' NumIndemnites
        ' 
        NumIndemnites.Location = New Point(33, 218)
        NumIndemnites.Name = "NumIndemnites"
        NumIndemnites.Size = New Size(88, 27)
        NumIndemnites.TabIndex = 7
        ' 
        ' Label17
        ' 
        Label17.AutoSize = True
        Label17.Location = New Point(29, 187)
        Label17.Name = "Label17"
        Label17.Size = New Size(114, 20)
        Label17.TabIndex = 6
        Label17.Text = "Indemnités (DT)"
        ' 
        ' NumPrimes
        ' 
        NumPrimes.Location = New Point(249, 142)
        NumPrimes.Name = "NumPrimes"
        NumPrimes.Size = New Size(88, 27)
        NumPrimes.TabIndex = 5
        ' 
        ' Label16
        ' 
        Label16.AutoSize = True
        Label16.Location = New Point(249, 103)
        Label16.Name = "Label16"
        Label16.Size = New Size(85, 20)
        Label16.TabIndex = 4
        Label16.Text = "Primes (DT)"
        ' 
        ' NumHeuresSup
        ' 
        NumHeuresSup.Location = New Point(38, 144)
        NumHeuresSup.Name = "NumHeuresSup"
        NumHeuresSup.Size = New Size(88, 27)
        NumHeuresSup.TabIndex = 3
        ' 
        ' Label14
        ' 
        Label14.AutoSize = True
        Label14.Location = New Point(29, 93)
        Label14.Name = "Label14"
        Label14.Size = New Size(118, 40)
        Label14.TabIndex = 2
        Label14.Text = "Heures" & vbCrLf & "supplémentaires"
        ' 
        ' CmbEmploye
        ' 
        CmbEmploye.FormattingEnabled = True
        CmbEmploye.Location = New Point(79, 55)
        CmbEmploye.Name = "CmbEmploye"
        CmbEmploye.Size = New Size(151, 28)
        CmbEmploye.TabIndex = 1
        ' 
        ' Label9
        ' 
        Label9.AutoSize = True
        Label9.Location = New Point(76, 29)
        Label9.Name = "Label9"
        Label9.Size = New Size(67, 20)
        Label9.TabIndex = 0
        Label9.Text = "Employé"
        ' 
        ' NpgsqlDataAdapter1
        ' 
        NpgsqlDataAdapter1.DeleteCommand = Nothing
        NpgsqlDataAdapter1.InsertCommand = Nothing
        NpgsqlDataAdapter1.SelectCommand = Nothing
        NpgsqlDataAdapter1.UpdateCommand = Nothing
        ' 
        ' FrmPaie
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.FromArgb(CByte(240), CByte(245), CByte(250))
        ClientSize = New Size(1348, 753)
        Controls.Add(TabControl1)
        Controls.Add(pnlHeader)
        Controls.Add(Panel1)
        Name = "FrmPaie"
        StartPosition = FormStartPosition.CenterScreen
        Text = "FrmPaie"
        Panel1.ResumeLayout(False)
        Panel1.PerformLayout()
        Panel2.ResumeLayout(False)
        Panel2.PerformLayout()
        CType(PictureBox2, ComponentModel.ISupportInitialize).EndInit()
        pnlHeader.ResumeLayout(False)
        pnlHeader.PerformLayout()
        TabControl1.ResumeLayout(False)
        TabPage1.ResumeLayout(False)
        TabPage1.PerformLayout()
        CType(DataGridView1, ComponentModel.ISupportInitialize).EndInit()
        Panel5.ResumeLayout(False)
        Panel5.PerformLayout()
        Panel6.ResumeLayout(False)
        Panel6.PerformLayout()
        Panel4.ResumeLayout(False)
        Panel4.PerformLayout()
        TabPage2.ResumeLayout(False)
        GroupBox2.ResumeLayout(False)
        GroupBox2.PerformLayout()
        GroupBox1.ResumeLayout(False)
        GroupBox1.PerformLayout()
        CType(NumAbsences, ComponentModel.ISupportInitialize).EndInit()
        CType(NumIndemnites, ComponentModel.ISupportInitialize).EndInit()
        CType(NumPrimes, ComponentModel.ISupportInitialize).EndInit()
        CType(NumHeuresSup, ComponentModel.ISupportInitialize).EndInit()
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
    Friend WithEvents Label35 As Label
    Friend WithEvents TabControl1 As TabControl
    Friend WithEvents TabPage1 As TabPage
    Friend WithEvents TabPage2 As TabPage
    Friend WithEvents Panel9 As Panel
    Friend WithEvents Panel5 As Panel
    Friend WithEvents Label10 As Label
    Friend WithEvents Label12 As Label
    Friend WithEvents Panel6 As Panel
    Friend WithEvents Label13 As Label
    Friend WithEvents Label15 As Label
    Friend WithEvents Panel8 As Panel
    Friend WithEvents Panel4 As Panel
    Friend WithEvents Panel10 As Panel
    Friend WithEvents Label7 As Label
    Friend WithEvents LblMasseSalariale As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents LblFichesGenerees As Label
    Friend WithEvents LblTotalRetenues As Label
    Friend WithEvents DataGridView1 As DataGridView
    Friend WithEvents Label8 As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents NpgsqlDataAdapter1 As Npgsql.NpgsqlDataAdapter
    Friend WithEvents Button6 As Button
    Friend WithEvents Button4 As Button
    Friend WithEvents DateTimePicker1 As DateTimePicker
    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents NumAbsences As NumericUpDown
    Friend WithEvents Label18 As Label
    Friend WithEvents NumIndemnites As NumericUpDown
    Friend WithEvents Label17 As Label
    Friend WithEvents NumPrimes As NumericUpDown
    Friend WithEvents Label16 As Label
    Friend WithEvents NumHeuresSup As NumericUpDown
    Friend WithEvents Label14 As Label
    Friend WithEvents CmbEmploye As ComboBox
    Friend WithEvents Label9 As Label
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
    Friend WithEvents BtnImprimerPDF As Button
    Friend WithEvents BtnEnregistrer As Button
    Friend WithEvents BackgroundWorker1 As System.ComponentModel.BackgroundWorker
    Friend WithEvents Button8 As Button
End Class
