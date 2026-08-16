<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmEmployes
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
        components = New ComponentModel.Container()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmEmployes))
        Dim DataGridViewCellStyle4 As DataGridViewCellStyle = New DataGridViewCellStyle()
        Dim DataGridViewCellStyle5 As DataGridViewCellStyle = New DataGridViewCellStyle()
        Dim DataGridViewCellStyle6 As DataGridViewCellStyle = New DataGridViewCellStyle()
        Label35 = New Label()
        exporter = New Button()
        Label36 = New Label()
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
        modif = New Button()
        supp = New Button()
        nouvel = New Button()
        ComboBox_statut = New ComboBox()
        ComboBox_departement = New ComboBox()
        Panel3 = New Panel()
        TxtRecherche = New TextBox()
        Panel4 = New Panel()
        DataGridView1 = New DataGridView()
        NpgsqlCommandBuilder1 = New Npgsql.NpgsqlCommandBuilder()
        ContextMenuStrip1 = New ContextMenuStrip(components)
        Panel1.SuspendLayout()
        Panel2.SuspendLayout()
        CType(PictureBox2, ComponentModel.ISupportInitialize).BeginInit()
        Panel14.SuspendLayout()
        Panel3.SuspendLayout()
        Panel4.SuspendLayout()
        CType(DataGridView1, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' Label35
        ' 
        Label35.AutoSize = True
        Label35.Font = New Font("Times New Roman", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label35.ForeColor = Color.FromArgb(CByte(43), CByte(61), CByte(99))
        Label35.Location = New Point(29, 27)
        Label35.Name = "Label35"
        Label35.Size = New Size(281, 38)
        Label35.TabIndex = 5
        Label35.Text = "Liste des " & vbTab & "Employé"
        ' 
        ' exporter
        ' 
        exporter.BackColor = Color.FromArgb(CByte(43), CByte(61), CByte(99))
        exporter.FlatStyle = FlatStyle.Popup
        exporter.Font = New Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        exporter.ForeColor = Color.White
        exporter.Location = New Point(364, 40)
        exporter.Name = "exporter"
        exporter.Size = New Size(120, 37)
        exporter.TabIndex = 24
        exporter.Text = "⬇  Exporter"
        exporter.UseVisualStyleBackColor = False
        ' 
        ' Label36
        ' 
        Label36.AutoSize = True
        Label36.Font = New Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label36.ForeColor = Color.Gray
        Label36.Location = New Point(113, 65)
        Label36.Name = "Label36"
        Label36.Size = New Size(102, 23)
        Label36.TabIndex = 23
        Label36.Text = "(48 au total)"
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
        Panel1.TabIndex = 25
        ' 
        ' Button8
        ' 
        Button8.BackColor = Color.FromArgb(CByte(43), CByte(61), CByte(99))
        Button8.FlatAppearance.BorderSize = 0
        Button8.FlatStyle = FlatStyle.Flat
        Button8.ForeColor = Color.WhiteSmoke
        Button8.Location = New Point(0, 530)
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
        Button11.BackColor = Color.FromArgb(CByte(43), CByte(61), CByte(99))
        Button11.FlatAppearance.BorderSize = 0
        Button11.FlatStyle = FlatStyle.Flat
        Button11.ForeColor = Color.WhiteSmoke
        Button11.Location = New Point(6, 312)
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
        Button2.BackColor = Color.LightSteelBlue
        Button2.FlatAppearance.BorderSize = 0
        Button2.FlatStyle = FlatStyle.Flat
        Button2.ForeColor = Color.Black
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
        Panel14.Controls.Add(modif)
        Panel14.Controls.Add(supp)
        Panel14.Controls.Add(nouvel)
        Panel14.Controls.Add(Label35)
        Panel14.Controls.Add(exporter)
        Panel14.Controls.Add(Label36)
        Panel14.Dock = DockStyle.Top
        Panel14.Location = New Point(237, 0)
        Panel14.Name = "Panel14"
        Panel14.Size = New Size(1111, 108)
        Panel14.TabIndex = 26
        ' 
        ' modif
        ' 
        modif.BackColor = Color.FromArgb(CByte(108), CByte(117), CByte(125))
        modif.FlatStyle = FlatStyle.Popup
        modif.Font = New Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        modif.ForeColor = SystemColors.ButtonHighlight
        modif.Location = New Point(879, 38)
        modif.Name = "modif"
        modif.Size = New Size(171, 37)
        modif.TabIndex = 27
        modif.Text = "✏️ Modifier Employé"
        modif.UseVisualStyleBackColor = False
        ' 
        ' supp
        ' 
        supp.BackColor = Color.FromArgb(CByte(220), CByte(53), CByte(69))
        supp.FlatStyle = FlatStyle.Popup
        supp.Font = New Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        supp.ForeColor = SystemColors.ButtonHighlight
        supp.Location = New Point(660, 39)
        supp.Name = "supp"
        supp.Size = New Size(208, 37)
        supp.TabIndex = 26
        supp.Text = "🗑️ Supprimer Employé"
        supp.UseVisualStyleBackColor = False
        ' 
        ' nouvel
        ' 
        nouvel.BackColor = Color.FromArgb(CByte(43), CByte(61), CByte(99))
        nouvel.FlatStyle = FlatStyle.Popup
        nouvel.Font = New Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        nouvel.ForeColor = SystemColors.ButtonHighlight
        nouvel.Location = New Point(490, 39)
        nouvel.Name = "nouvel"
        nouvel.Size = New Size(164, 37)
        nouvel.TabIndex = 25
        nouvel.Text = "+  Nouvel Employé"
        nouvel.UseVisualStyleBackColor = False
        ' 
        ' ComboBox_statut
        ' 
        ComboBox_statut.BackColor = Color.FromArgb(CByte(240), CByte(245), CByte(250))
        ComboBox_statut.FormattingEnabled = True
        ComboBox_statut.Items.AddRange(New Object() {"Tout", "Actif ", "Inactif ", "Suspendu "})
        ComboBox_statut.Location = New Point(683, 32)
        ComboBox_statut.Name = "ComboBox_statut"
        ComboBox_statut.Size = New Size(228, 28)
        ComboBox_statut.TabIndex = 29
        ComboBox_statut.Text = "Tout les status"
        ' 
        ' ComboBox_departement
        ' 
        ComboBox_departement.BackColor = Color.FromArgb(CByte(240), CByte(245), CByte(250))
        ComboBox_departement.FormattingEnabled = True
        ComboBox_departement.Items.AddRange(New Object() {"Tous ", "Ressources Humaines", "Département technique ", "Département commercia", "Comptabilité et Finance"})
        ComboBox_departement.Location = New Point(390, 32)
        ComboBox_departement.Name = "ComboBox_departement"
        ComboBox_departement.Size = New Size(238, 28)
        ComboBox_departement.TabIndex = 30
        ComboBox_departement.Text = "Tous les Département"
        ' 
        ' Panel3
        ' 
        Panel3.BackColor = Color.White
        Panel3.BorderStyle = BorderStyle.FixedSingle
        Panel3.Controls.Add(TxtRecherche)
        Panel3.Controls.Add(ComboBox_departement)
        Panel3.Controls.Add(ComboBox_statut)
        Panel3.Dock = DockStyle.Top
        Panel3.Location = New Point(237, 108)
        Panel3.Name = "Panel3"
        Panel3.Size = New Size(1111, 88)
        Panel3.TabIndex = 31
        ' 
        ' TxtRecherche
        ' 
        TxtRecherche.Location = New Point(29, 32)
        TxtRecherche.Name = "TxtRecherche"
        TxtRecherche.PlaceholderText = "Rechercher nom, matricule..."
        TxtRecherche.Size = New Size(340, 27)
        TxtRecherche.TabIndex = 31
        ' 
        ' Panel4
        ' 
        Panel4.Controls.Add(DataGridView1)
        Panel4.Location = New Point(267, 219)
        Panel4.Name = "Panel4"
        Panel4.Size = New Size(1011, 481)
        Panel4.TabIndex = 32
        ' 
        ' DataGridView1
        ' 
        DataGridViewCellStyle4.BackColor = Color.FromArgb(CByte(245), CByte(247), CByte(250))
        DataGridView1.AlternatingRowsDefaultCellStyle = DataGridViewCellStyle4
        DataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        DataGridView1.BorderStyle = BorderStyle.None
        DataGridView1.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal
        DataGridViewCellStyle5.Alignment = DataGridViewContentAlignment.MiddleCenter
        DataGridViewCellStyle5.BackColor = Color.FromArgb(CByte(30), CByte(50), CByte(80))
        DataGridViewCellStyle5.Font = New Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        DataGridViewCellStyle5.ForeColor = Color.White
        DataGridViewCellStyle5.SelectionBackColor = SystemColors.GradientActiveCaption
        DataGridViewCellStyle5.SelectionForeColor = SystemColors.HighlightText
        DataGridViewCellStyle5.WrapMode = DataGridViewTriState.True
        DataGridView1.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle5
        DataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        DataGridViewCellStyle6.Alignment = DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle6.BackColor = Color.White
        DataGridViewCellStyle6.Font = New Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        DataGridViewCellStyle6.ForeColor = Color.Black
        DataGridViewCellStyle6.SelectionBackColor = SystemColors.GradientActiveCaption
        DataGridViewCellStyle6.SelectionForeColor = Color.Black
        DataGridViewCellStyle6.WrapMode = DataGridViewTriState.False
        DataGridView1.DefaultCellStyle = DataGridViewCellStyle6
        DataGridView1.Dock = DockStyle.Fill
        DataGridView1.EnableHeadersVisualStyles = False
        DataGridView1.Location = New Point(0, 0)
        DataGridView1.Name = "DataGridView1"
        DataGridView1.RowHeadersVisible = False
        DataGridView1.RowHeadersWidth = 51
        DataGridView1.RowTemplate.Height = 35
        DataGridView1.ScrollBars = ScrollBars.Horizontal
        DataGridView1.Size = New Size(1011, 481)
        DataGridView1.TabIndex = 0
        ' 
        ' NpgsqlCommandBuilder1
        ' 
        NpgsqlCommandBuilder1.QuotePrefix = """"
        NpgsqlCommandBuilder1.QuoteSuffix = """"
        ' 
        ' ContextMenuStrip1
        ' 
        ContextMenuStrip1.ImageScalingSize = New Size(20, 20)
        ContextMenuStrip1.Name = "ContextMenuStrip1"
        ContextMenuStrip1.Size = New Size(61, 4)
        ' 
        ' FrmEmployes
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.FromArgb(CByte(240), CByte(245), CByte(250))
        ClientSize = New Size(1348, 753)
        Controls.Add(Panel4)
        Controls.Add(Panel3)
        Controls.Add(Panel14)
        Controls.Add(Panel1)
        Name = "FrmEmployes"
        StartPosition = FormStartPosition.CenterScreen
        Text = "FrmEmployes"
        Panel1.ResumeLayout(False)
        Panel1.PerformLayout()
        Panel2.ResumeLayout(False)
        Panel2.PerformLayout()
        CType(PictureBox2, ComponentModel.ISupportInitialize).EndInit()
        Panel14.ResumeLayout(False)
        Panel14.PerformLayout()
        Panel3.ResumeLayout(False)
        Panel3.PerformLayout()
        Panel4.ResumeLayout(False)
        CType(DataGridView1, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
    End Sub
    Friend WithEvents Label35 As Label
    Friend WithEvents exporter As Button
    Friend WithEvents Label36 As Label
    Friend WithEvents Panel1 As Panel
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
    Friend WithEvents nouvel As Button
    Friend WithEvents ComboBox_statut As ComboBox
    Friend WithEvents ComboBox_departement As ComboBox
    Friend WithEvents Panel3 As Panel
    Friend WithEvents supp As Button
    Friend WithEvents modif As Button
    Friend WithEvents Panel4 As Panel
    Friend WithEvents DataGridView1 As DataGridView
    Friend WithEvents Button3 As Button
    Friend WithEvents Button12 As Button
    Friend WithEvents Button5 As Button
    Friend WithEvents Button9 As Button
    Friend WithEvents Button11 As Button
    Friend WithEvents Button13 As Button
    Friend WithEvents Label3 As Label
    Friend WithEvents NpgsqlCommandBuilder1 As Npgsql.NpgsqlCommandBuilder
    Friend WithEvents ContextMenuStrip1 As ContextMenuStrip
    Friend WithEvents TxtRecherche As TextBox
    Friend WithEvents Button8 As Button
End Class
