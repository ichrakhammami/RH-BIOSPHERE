<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FrmLogin
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmLogin))
        Panel1 = New Panel()
        PictureBox1 = New PictureBox()
        TextBox2 = New TextBox()
        txtIdentifiant = New TextBox()
        Button1 = New Button()
        Label4 = New Label()
        Label2 = New Label()
        Label1 = New Label()
        lblSousTitre = New Label()
        lblTitre = New Label()
        Panel1.SuspendLayout()
        CType(PictureBox1, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' Panel1
        ' 
        Panel1.BackColor = Color.White
        Panel1.Controls.Add(PictureBox1)
        Panel1.Controls.Add(TextBox2)
        Panel1.Controls.Add(txtIdentifiant)
        Panel1.Controls.Add(Button1)
        Panel1.Controls.Add(Label4)
        Panel1.Controls.Add(Label2)
        Panel1.Controls.Add(Label1)
        Panel1.Controls.Add(lblSousTitre)
        Panel1.Controls.Add(lblTitre)
        Panel1.Font = New Font("Segoe UI", 10F)
        Panel1.ForeColor = Color.Gray
        Panel1.Location = New Point(477, 109)
        Panel1.Name = "Panel1"
        Panel1.Size = New Size(456, 525)
        Panel1.TabIndex = 0
        ' 
        ' PictureBox1
        ' 
        PictureBox1.Image = CType(resources.GetObject("PictureBox1.Image"), Image)
        PictureBox1.Location = New Point(149, 32)
        PictureBox1.Name = "PictureBox1"
        PictureBox1.Size = New Size(156, 86)
        PictureBox1.TabIndex = 1
        PictureBox1.TabStop = False
        ' 
        ' TextBox2
        ' 
        TextBox2.BorderStyle = BorderStyle.FixedSingle
        TextBox2.Location = New Point(48, 326)
        TextBox2.Name = "TextBox2"
        TextBox2.PasswordChar = "*"c
        TextBox2.Size = New Size(368, 30)
        TextBox2.TabIndex = 8
        ' 
        ' txtIdentifiant
        ' 
        txtIdentifiant.BorderStyle = BorderStyle.FixedSingle
        txtIdentifiant.Location = New Point(48, 251)
        txtIdentifiant.Name = "txtIdentifiant"
        txtIdentifiant.Size = New Size(368, 30)
        txtIdentifiant.TabIndex = 7
        ' 
        ' Button1
        ' 
        Button1.BackColor = Color.FromArgb(CByte(20), CByte(45), CByte(90))
        Button1.FlatStyle = FlatStyle.Flat
        Button1.Font = New Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Button1.ForeColor = Color.Transparent
        Button1.Location = New Point(48, 398)
        Button1.Name = "Button1"
        Button1.Size = New Size(368, 46)
        Button1.TabIndex = 6
        Button1.Text = "Se connecter"
        Button1.UseVisualStyleBackColor = False
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Font = New Font("Segoe UI", 9F)
        Label4.ForeColor = Color.Gray
        Label4.Location = New Point(88, 460)
        Label4.Name = "Label4"
        Label4.Size = New Size(290, 20)
        Label4.TabIndex = 5
        Label4.Text = "© 2025 BIOSPHÈRE — Tous droits réservés"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.ForeColor = Color.Black
        Label2.Location = New Point(45, 295)
        Label2.Name = "Label2"
        Label2.Size = New Size(117, 23)
        Label2.TabIndex = 3
        Label2.Text = "Mot de passe "
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.ForeColor = Color.Black
        Label1.Location = New Point(43, 219)
        Label1.Name = "Label1"
        Label1.Size = New Size(88, 23)
        Label1.TabIndex = 2
        Label1.Text = "Identifiant"
        ' 
        ' lblSousTitre
        ' 
        lblSousTitre.AutoSize = True
        lblSousTitre.Location = New Point(120, 166)
        lblSousTitre.Name = "lblSousTitre"
        lblSousTitre.Size = New Size(185, 23)
        lblSousTitre.TabIndex = 1
        lblSousTitre.Text = "Système de gestion RH"
        ' 
        ' lblTitre
        ' 
        lblTitre.AutoSize = True
        lblTitre.Font = New Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblTitre.ForeColor = Color.FromArgb(CByte(20), CByte(45), CByte(90))
        lblTitre.Location = New Point(109, 121)
        lblTitre.Name = "lblTitre"
        lblTitre.Size = New Size(214, 38)
        lblTitre.TabIndex = 0
        lblTitre.Text = "BIOSPHÈRE RH"
        ' 
        ' FrmLogin
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.FromArgb(CByte(240), CByte(245), CByte(250))
        ClientSize = New Size(1348, 753)
        Controls.Add(Panel1)
        FormBorderStyle = FormBorderStyle.FixedToolWindow
        Name = "FrmLogin"
        StartPosition = FormStartPosition.CenterScreen
        Text = "BIOSPHÈRE — Gestion des Ressources Humaines"
        Panel1.ResumeLayout(False)
        Panel1.PerformLayout()
        CType(PictureBox1, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
    End Sub

    Friend WithEvents Panel1 As Panel
    Friend WithEvents lblSousTitre As Label
    Friend WithEvents lblTitre As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents TextBox2 As TextBox
    Friend WithEvents txtIdentifiant As TextBox
    Friend WithEvents Button1 As Button
    Friend WithEvents PictureBox1 As PictureBox

End Class
