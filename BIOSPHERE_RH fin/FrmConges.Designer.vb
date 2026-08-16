<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmConges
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmConges))
        Panel1 = New Panel()
        Button8 = New Button()
        Button_paie = New Button()
        Panel13 = New Panel()
        Button_comm = New Button()
        Button5 = New Button()
        Button_forma = New Button()
        Button_rec = New Button()
        Button_poi = New Button()
        Button_conge = New Button()
        Label3 = New Label()
        Button_emp = New Button()
        Button_bord = New Button()
        Label2 = New Label()
        Panel2 = New Panel()
        PictureBox2 = New PictureBox()
        Label1 = New Label()
        lblSousTitre = New Label()
        PanelTop = New Panel()
        LblTitre = New Label()
        Label36 = New Label()
        LblCompteur = New Label()
        PanelCompteur = New Panel()
        DataGridView1 = New DataGridView()
        TabControl1 = New TabControl()
        TabPage1 = New TabPage()
        TabPage2 = New TabPage()
        Panel4 = New Panel()
        Buttonann = New Button()
        Buttonenre = New Button()
        TextBoxmotif = New TextBox()
        DateDebut = New DateTimePicker()
        Label10 = New Label()
        TxtNbJours = New TextBox()
        Label11 = New Label()
        ComboBoxtypeconge = New ComboBox()
        Label12 = New Label()
        DateFin = New DateTimePicker()
        Label13 = New Label()
        Label14 = New Label()
        Label15 = New Label()
        Panel3 = New Panel()
        Label9 = New Label()
        CmbEmploye = New ComboBox()
        TxtSolde = New TextBox()
        Label5 = New Label()
        Label4 = New Label()
        Panel1.SuspendLayout()
        Panel2.SuspendLayout()
        CType(PictureBox2, ComponentModel.ISupportInitialize).BeginInit()
        PanelTop.SuspendLayout()
        PanelCompteur.SuspendLayout()
        CType(DataGridView1, ComponentModel.ISupportInitialize).BeginInit()
        TabControl1.SuspendLayout()
        TabPage1.SuspendLayout()
        TabPage2.SuspendLayout()
        Panel4.SuspendLayout()
        Panel3.SuspendLayout()
        SuspendLayout()
        ' 
        ' Panel1
        ' 
        Panel1.BackColor = Color.FromArgb(CByte(43), CByte(61), CByte(99))
        Panel1.Controls.Add(Button8)
        Panel1.Controls.Add(Button_paie)
        Panel1.Controls.Add(Panel13)
        Panel1.Controls.Add(Button_comm)
        Panel1.Controls.Add(Button5)
        Panel1.Controls.Add(Button_forma)
        Panel1.Controls.Add(Button_rec)
        Panel1.Controls.Add(Button_poi)
        Panel1.Controls.Add(Button_conge)
        Panel1.Controls.Add(Label3)
        Panel1.Controls.Add(Button_emp)
        Panel1.Controls.Add(Button_bord)
        Panel1.Controls.Add(Label2)
        Panel1.Controls.Add(Panel2)
        Panel1.Dock = DockStyle.Left
        Panel1.Location = New Point(0, 0)
        Panel1.Name = "Panel1"
        Panel1.Size = New Size(237, 753)
        Panel1.TabIndex = 1
        ' 
        ' Button8
        ' 
        Button8.BackColor = Color.FromArgb(CByte(43), CByte(61), CByte(99))
        Button8.FlatAppearance.BorderSize = 0
        Button8.FlatStyle = FlatStyle.Flat
        Button8.ForeColor = Color.WhiteSmoke
        Button8.Location = New Point(1, 534)
        Button8.Name = "Button8"
        Button8.Size = New Size(234, 40)
        Button8.TabIndex = 36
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
        Button_paie.Location = New Point(2, 354)
        Button_paie.Name = "Button_paie"
        Button_paie.Size = New Size(238, 40)
        Button_paie.TabIndex = 26
        Button_paie.Text = "  💰 Paie"
        Button_paie.TextAlign = ContentAlignment.MiddleLeft
        Button_paie.UseVisualStyleBackColor = False
        ' 
        ' Panel13
        ' 
        Panel13.Location = New Point(239, 34)
        Panel13.Name = "Panel13"
        Panel13.Size = New Size(842, 72)
        Panel13.TabIndex = 25
        ' 
        ' Button_comm
        ' 
        Button_comm.BackColor = Color.FromArgb(CByte(43), CByte(61), CByte(99))
        Button_comm.FlatAppearance.BorderSize = 0
        Button_comm.FlatStyle = FlatStyle.Flat
        Button_comm.ForeColor = Color.WhiteSmoke
        Button_comm.Location = New Point(0, 492)
        Button_comm.Name = "Button_comm"
        Button_comm.Size = New Size(234, 40)
        Button_comm.TabIndex = 20
        Button_comm.Text = "  ✉ Communication"
        Button_comm.TextAlign = ContentAlignment.MiddleLeft
        Button_comm.UseVisualStyleBackColor = False
        ' 
        ' Button5
        ' 
        Button5.BackColor = Color.FromArgb(CByte(43), CByte(61), CByte(99))
        Button5.FlatAppearance.BorderSize = 0
        Button5.FlatStyle = FlatStyle.Flat
        Button5.ForeColor = Color.WhiteSmoke
        Button5.Location = New Point(0, 651)
        Button5.Name = "Button5"
        Button5.Size = New Size(238, 40)
        Button5.TabIndex = 19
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
        Button_forma.Location = New Point(0, 446)
        Button_forma.Name = "Button_forma"
        Button_forma.Size = New Size(235, 40)
        Button_forma.TabIndex = 18
        Button_forma.Text = "  🎓 Formation"
        Button_forma.TextAlign = ContentAlignment.MiddleLeft
        Button_forma.UseVisualStyleBackColor = False
        ' 
        ' Button_rec
        ' 
        Button_rec.BackColor = Color.FromArgb(CByte(43), CByte(61), CByte(99))
        Button_rec.FlatAppearance.BorderSize = 0
        Button_rec.FlatStyle = FlatStyle.Flat
        Button_rec.ForeColor = Color.WhiteSmoke
        Button_rec.Location = New Point(9, 310)
        Button_rec.Name = "Button_rec"
        Button_rec.Size = New Size(238, 40)
        Button_rec.TabIndex = 17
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
        Button_poi.Location = New Point(0, 400)
        Button_poi.Name = "Button_poi"
        Button_poi.Size = New Size(238, 40)
        Button_poi.TabIndex = 16
        Button_poi.Text = "  ⏱Pointage"
        Button_poi.TextAlign = ContentAlignment.MiddleLeft
        Button_poi.UseVisualStyleBackColor = False
        ' 
        ' Button_conge
        ' 
        Button_conge.BackColor = Color.LightSteelBlue
        Button_conge.FlatAppearance.BorderSize = 0
        Button_conge.FlatStyle = FlatStyle.Flat
        Button_conge.ForeColor = Color.Black
        Button_conge.Location = New Point(0, 266)
        Button_conge.Name = "Button_conge"
        Button_conge.Size = New Size(238, 40)
        Button_conge.TabIndex = 17
        Button_conge.Text = "  📋 Congés"
        Button_conge.TextAlign = ContentAlignment.MiddleLeft
        Button_conge.UseVisualStyleBackColor = False
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.ForeColor = SystemColors.ButtonFace
        Label3.Location = New Point(8, 618)
        Label3.Name = "Label3"
        Label3.Size = New Size(70, 20)
        Label3.TabIndex = 15
        Label3.Text = "SYSTÈME"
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
        ' PanelTop
        ' 
        PanelTop.BackColor = Color.FromArgb(CByte(240), CByte(245), CByte(250))
        PanelTop.BorderStyle = BorderStyle.FixedSingle
        PanelTop.Controls.Add(LblTitre)
        PanelTop.Controls.Add(Label36)
        PanelTop.Location = New Point(237, 0)
        PanelTop.Name = "PanelTop"
        PanelTop.Size = New Size(1154, 125)
        PanelTop.TabIndex = 25
        ' 
        ' LblTitre
        ' 
        LblTitre.AutoSize = True
        LblTitre.Font = New Font("Times New Roman", 19.8000011F, FontStyle.Bold)
        LblTitre.ForeColor = Color.FromArgb(CByte(43), CByte(61), CByte(99))
        LblTitre.Location = New Point(11, 37)
        LblTitre.Name = "LblTitre"
        LblTitre.Size = New Size(578, 38)
        LblTitre.TabIndex = 5
        LblTitre.Text = "Gestion des Congés-Liste des demande"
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
        ' LblCompteur
        ' 
        LblCompteur.AutoSize = True
        LblCompteur.Location = New Point(14, 13)
        LblCompteur.Name = "LblCompteur"
        LblCompteur.Size = New Size(161, 20)
        LblCompteur.TabIndex = 26
        LblCompteur.Text = "0 demandes en attente"
        ' 
        ' PanelCompteur
        ' 
        PanelCompteur.Controls.Add(LblCompteur)
        PanelCompteur.Location = New Point(238, 125)
        PanelCompteur.Name = "PanelCompteur"
        PanelCompteur.Size = New Size(1153, 51)
        PanelCompteur.TabIndex = 27
        ' 
        ' DataGridView1
        ' 
        DataGridView1.AllowUserToAddRows = False
        DataGridView1.AllowUserToDeleteRows = False
        DataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        DataGridView1.Location = New Point(3, 6)
        DataGridView1.MultiSelect = False
        DataGridView1.Name = "DataGridView1"
        DataGridView1.RowHeadersVisible = False
        DataGridView1.RowHeadersWidth = 51
        DataGridView1.RowTemplate.Height = 35
        DataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        DataGridView1.Size = New Size(1068, 379)
        DataGridView1.TabIndex = 28
        ' 
        ' TabControl1
        ' 
        TabControl1.Controls.Add(TabPage1)
        TabControl1.Controls.Add(TabPage2)
        TabControl1.Location = New Point(251, 194)
        TabControl1.Name = "TabControl1"
        TabControl1.SelectedIndex = 0
        TabControl1.Size = New Size(1085, 547)
        TabControl1.TabIndex = 29
        ' 
        ' TabPage1
        ' 
        TabPage1.Controls.Add(DataGridView1)
        TabPage1.Font = New Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        TabPage1.Location = New Point(4, 29)
        TabPage1.Name = "TabPage1"
        TabPage1.Padding = New Padding(3)
        TabPage1.Size = New Size(1077, 514)
        TabPage1.TabIndex = 0
        TabPage1.Text = "Liste des demande"
        TabPage1.UseVisualStyleBackColor = True
        ' 
        ' TabPage2
        ' 
        TabPage2.Controls.Add(Panel4)
        TabPage2.Controls.Add(Panel3)
        TabPage2.Font = New Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        TabPage2.Location = New Point(4, 29)
        TabPage2.Name = "TabPage2"
        TabPage2.Padding = New Padding(3)
        TabPage2.Size = New Size(1077, 514)
        TabPage2.TabIndex = 1
        TabPage2.Text = "Nouvelle demande"
        TabPage2.UseVisualStyleBackColor = True
        ' 
        ' Panel4
        ' 
        Panel4.BorderStyle = BorderStyle.FixedSingle
        Panel4.Controls.Add(Buttonann)
        Panel4.Controls.Add(Buttonenre)
        Panel4.Controls.Add(TextBoxmotif)
        Panel4.Controls.Add(DateDebut)
        Panel4.Controls.Add(Label10)
        Panel4.Controls.Add(TxtNbJours)
        Panel4.Controls.Add(Label11)
        Panel4.Controls.Add(ComboBoxtypeconge)
        Panel4.Controls.Add(Label12)
        Panel4.Controls.Add(DateFin)
        Panel4.Controls.Add(Label13)
        Panel4.Controls.Add(Label14)
        Panel4.Controls.Add(Label15)
        Panel4.Location = New Point(69, 189)
        Panel4.Name = "Panel4"
        Panel4.Size = New Size(828, 270)
        Panel4.TabIndex = 30
        ' 
        ' Buttonann
        ' 
        Buttonann.Location = New Point(622, 151)
        Buttonann.Name = "Buttonann"
        Buttonann.Size = New Size(132, 43)
        Buttonann.TabIndex = 43
        Buttonann.Text = "❌ Annuler"
        Buttonann.UseVisualStyleBackColor = True
        ' 
        ' Buttonenre
        ' 
        Buttonenre.BackColor = Color.Green
        Buttonenre.ForeColor = SystemColors.ButtonHighlight
        Buttonenre.Location = New Point(622, 97)
        Buttonenre.Name = "Buttonenre"
        Buttonenre.Size = New Size(132, 43)
        Buttonenre.TabIndex = 42
        Buttonenre.Text = "💾 Enregistrer"
        Buttonenre.UseVisualStyleBackColor = False
        ' 
        ' TextBoxmotif
        ' 
        TextBoxmotif.Location = New Point(174, 213)
        TextBoxmotif.Name = "TextBoxmotif"
        TextBoxmotif.Size = New Size(328, 30)
        TextBoxmotif.TabIndex = 12
        ' 
        ' DateDebut
        ' 
        DateDebut.Location = New Point(174, 104)
        DateDebut.Name = "DateDebut"
        DateDebut.Size = New Size(328, 30)
        DateDebut.TabIndex = 11
        ' 
        ' Label10
        ' 
        Label10.AutoSize = True
        Label10.Font = New Font("Segoe UI Semibold", 10F, FontStyle.Bold)
        Label10.ForeColor = Color.FromArgb(CByte(43), CByte(61), CByte(99))
        Label10.Location = New Point(13, 19)
        Label10.Name = "Label10"
        Label10.Size = New Size(131, 23)
        Label10.TabIndex = 10
        Label10.Text = "Detail du congé"
        ' 
        ' TxtNbJours
        ' 
        TxtNbJours.Location = New Point(174, 177)
        TxtNbJours.Name = "TxtNbJours"
        TxtNbJours.ReadOnly = True
        TxtNbJours.Size = New Size(328, 30)
        TxtNbJours.TabIndex = 9
        ' 
        ' Label11
        ' 
        Label11.AutoSize = True
        Label11.Location = New Point(12, 181)
        Label11.Name = "Label11"
        Label11.Size = New Size(153, 23)
        Label11.TabIndex = 8
        Label11.Text = "Nombre de jours : "
        ' 
        ' ComboBoxtypeconge
        ' 
        ComboBoxtypeconge.FormattingEnabled = True
        ComboBoxtypeconge.Items.AddRange(New Object() {"Annuel", "Maladie", "Exceptionnel", "Maternité", "Paternité"})
        ComboBoxtypeconge.Location = New Point(174, 67)
        ComboBoxtypeconge.Name = "ComboBoxtypeconge"
        ComboBoxtypeconge.Size = New Size(328, 31)
        ComboBoxtypeconge.TabIndex = 7
        ' 
        ' Label12
        ' 
        Label12.AutoSize = True
        Label12.Location = New Point(102, 216)
        Label12.Name = "Label12"
        Label12.Size = New Size(61, 23)
        Label12.TabIndex = 6
        Label12.Text = "Motif :"
        ' 
        ' DateFin
        ' 
        DateFin.Location = New Point(174, 141)
        DateFin.Name = "DateFin"
        DateFin.Size = New Size(328, 30)
        DateFin.TabIndex = 5
        ' 
        ' Label13
        ' 
        Label13.AutoSize = True
        Label13.Location = New Point(77, 145)
        Label13.Name = "Label13"
        Label13.Size = New Size(80, 23)
        Label13.TabIndex = 3
        Label13.Text = "Date fin :"
        ' 
        ' Label14
        ' 
        Label14.AutoSize = True
        Label14.Location = New Point(52, 107)
        Label14.Name = "Label14"
        Label14.Size = New Size(105, 23)
        Label14.TabIndex = 2
        Label14.Text = "Date début :"
        ' 
        ' Label15
        ' 
        Label15.AutoSize = True
        Label15.Location = New Point(26, 67)
        Label15.Name = "Label15"
        Label15.Size = New Size(131, 23)
        Label15.TabIndex = 0
        Label15.Text = "Type de congé :"
        ' 
        ' Panel3
        ' 
        Panel3.BorderStyle = BorderStyle.FixedSingle
        Panel3.Controls.Add(Label9)
        Panel3.Controls.Add(CmbEmploye)
        Panel3.Controls.Add(TxtSolde)
        Panel3.Controls.Add(Label5)
        Panel3.Controls.Add(Label4)
        Panel3.Location = New Point(69, 32)
        Panel3.Name = "Panel3"
        Panel3.Size = New Size(828, 134)
        Panel3.TabIndex = 29
        ' 
        ' Label9
        ' 
        Label9.AutoSize = True
        Label9.Font = New Font("Segoe UI Semibold", 10F, FontStyle.Bold)
        Label9.ForeColor = Color.FromArgb(CByte(43), CByte(61), CByte(99))
        Label9.Location = New Point(13, 10)
        Label9.Name = "Label9"
        Label9.Size = New Size(211, 23)
        Label9.TabIndex = 10
        Label9.Text = "Informations de l'employé"
        ' 
        ' CmbEmploye
        ' 
        CmbEmploye.FormattingEnabled = True
        CmbEmploye.Location = New Point(174, 46)
        CmbEmploye.Name = "CmbEmploye"
        CmbEmploye.Size = New Size(328, 31)
        CmbEmploye.TabIndex = 7
        ' 
        ' TxtSolde
        ' 
        TxtSolde.Location = New Point(174, 82)
        TxtSolde.Name = "TxtSolde"
        TxtSolde.Size = New Size(328, 30)
        TxtSolde.TabIndex = 4
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Location = New Point(13, 85)
        Label5.Name = "Label5"
        Label5.Size = New Size(144, 23)
        Label5.TabIndex = 2
        Label5.Text = "Solde disponible :"
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Location = New Point(72, 48)
        Label4.Name = "Label4"
        Label4.Size = New Size(85, 23)
        Label4.TabIndex = 0
        Label4.Text = "Employé :"
        ' 
        ' FrmConges
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.FromArgb(CByte(240), CByte(245), CByte(250))
        ClientSize = New Size(1348, 753)
        Controls.Add(TabControl1)
        Controls.Add(PanelCompteur)
        Controls.Add(PanelTop)
        Controls.Add(Panel1)
        Name = "FrmConges"
        StartPosition = FormStartPosition.CenterScreen
        Text = "FrmConges"
        Panel1.ResumeLayout(False)
        Panel1.PerformLayout()
        Panel2.ResumeLayout(False)
        Panel2.PerformLayout()
        CType(PictureBox2, ComponentModel.ISupportInitialize).EndInit()
        PanelTop.ResumeLayout(False)
        PanelTop.PerformLayout()
        PanelCompteur.ResumeLayout(False)
        PanelCompteur.PerformLayout()
        CType(DataGridView1, ComponentModel.ISupportInitialize).EndInit()
        TabControl1.ResumeLayout(False)
        TabPage1.ResumeLayout(False)
        TabPage2.ResumeLayout(False)
        Panel4.ResumeLayout(False)
        Panel4.PerformLayout()
        Panel3.ResumeLayout(False)
        Panel3.PerformLayout()
        ResumeLayout(False)
    End Sub

    Friend WithEvents Panel1 As Panel
    Friend WithEvents Panel13 As Panel
    Friend WithEvents Button_comm As Button
    Friend WithEvents Button5 As Button
    Friend WithEvents Button_forma As Button
    Friend WithEvents Button_rec As Button
    Friend WithEvents Button_poi As Button
    Friend WithEvents Button_conge As Button
    Friend WithEvents Label3 As Label
    Friend WithEvents Button_emp As Button
    Friend WithEvents Button_bord As Button
    Friend WithEvents Label2 As Label
    Friend WithEvents Panel2 As Panel
    Friend WithEvents PictureBox2 As PictureBox
    Friend WithEvents Label1 As Label
    Friend WithEvents lblSousTitre As Label
    Friend WithEvents PanelTop As Panel
    Friend WithEvents LblTitre As Label
    Friend WithEvents Label36 As Label
    Friend WithEvents LblCompteur As Label
    Friend WithEvents PanelCompteur As Panel
    Friend WithEvents DataGridView1 As DataGridView
    Friend WithEvents Button_paie As Button
    Friend WithEvents TabControl1 As TabControl
    Friend WithEvents TabPage1 As TabPage
    Friend WithEvents TabPage2 As TabPage
    Friend WithEvents Panel4 As Panel
    Friend WithEvents Label10 As Label
    Friend WithEvents TxtNbJours As TextBox
    Friend WithEvents Label11 As Label
    Friend WithEvents ComboBoxtypeconge As ComboBox
    Friend WithEvents Label12 As Label
    Friend WithEvents DateFin As DateTimePicker
    Friend WithEvents Label13 As Label
    Friend WithEvents Label14 As Label
    Friend WithEvents Label15 As Label
    Friend WithEvents Panel3 As Panel
    Friend WithEvents Label9 As Label
    Friend WithEvents CmbEmploye As ComboBox
    Friend WithEvents TxtSolde As TextBox
    Friend WithEvents Label5 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents DateDebut As DateTimePicker
    Friend WithEvents TextBoxmotif As TextBox
    Friend WithEvents Buttonann As Button
    Friend WithEvents Buttonenre As Button
    Friend WithEvents Button8 As Button
End Class
