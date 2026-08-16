Imports System.Drawing
Imports Npgsql

Public Class FrmCommunication

    Private ReadOnly clrHeader As Color = Color.FromArgb(248, 250, 252)
    Private ReadOnly clrText As Color = Color.FromArgb(51, 65, 85)
    Private ReadOnly clrBorder As Color = Color.FromArgb(226, 232, 240)
    Private ReadOnly clrSelect As Color = Color.FromArgb(241, 245, 249)

    ' ============================
    ' LOAD
    ' ============================
    Private Sub FrmCommunication_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.BackColor = Color.FromArgb(248, 250, 252)
        InitFormulaire()       ' ← initialise Cmb aussi
        FiltrerHistorique()    ' ← remplace ChargerHistorique
        StylerDGV()
    End Sub

    ' ============================================================
    ' ONGLET 1 — HISTORIQUE
    ' ============================================================
    Private Sub ChargerHistorique()
        Try
            Using conn = ConnexionBD.GetConnection()
                Dim query = "
                    SELECT
                        c.id_communication,
                        c.titre,
                        c.type,
                        TO_CHAR(c.date_envoi,'DD/MM/YYYY HH24:MI') AS date_envoi,
                        c.destinataires,
                        c.contenu
                    FROM Communication c
                    ORDER BY c.date_envoi DESC"

                Dim da As New NpgsqlDataAdapter(query, conn)
                Dim dt As New DataTable()
                da.Fill(dt)

                DgvCommunications.DataSource = dt

                If DgvCommunications.Columns.Contains("id_communication") Then
                    DgvCommunications.Columns("id_communication").Visible = False
                End If
                If DgvCommunications.Columns.Contains("contenu") Then
                    DgvCommunications.Columns("contenu").Visible = False
                End If
            End Using
        Catch ex As Exception
            MessageBox.Show("Erreur chargement : " & ex.Message)
        End Try
    End Sub

    Private Sub StylerDGV()
        With DgvCommunications
            .EnableHeadersVisualStyles = False
            .BackgroundColor = Color.White
            .BorderStyle = BorderStyle.None
            .GridColor = clrBorder
            .RowHeadersVisible = False
            .AllowUserToAddRows = False
            .SelectionMode = DataGridViewSelectionMode.FullRowSelect
            .AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            .ScrollBars = ScrollBars.Both
            .RowTemplate.Height = 45
        End With

        With DgvCommunications.ColumnHeadersDefaultCellStyle
            .BackColor = clrHeader
            .ForeColor = clrText
            .Font = New Font("Segoe UI", 10, FontStyle.Bold)
        End With

        With DgvCommunications.DefaultCellStyle
            .BackColor = Color.White
            .ForeColor = clrText
            .SelectionBackColor = clrSelect
            .SelectionForeColor = clrText
            .Font = New Font("Segoe UI", 9.5F)
        End With

        DgvCommunications.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(249, 250, 251)
    End Sub

    ' Badge type communication
    Private Sub DgvCommunications_CellPainting(sender As Object, e As DataGridViewCellPaintingEventArgs) Handles DgvCommunications.CellPainting
        If e.RowIndex < 0 Then Exit Sub
        If DgvCommunications.Columns(e.ColumnIndex).Name <> "type" Then Exit Sub

        e.PaintBackground(e.ClipBounds, True)
        Dim txt = e.Value?.ToString()
        If txt Is Nothing Then Exit Sub

        Dim bg As Color
        Select Case txt
            Case "Annonce" : bg = Color.FromArgb(191, 219, 254)
            Case "Note" : bg = Color.FromArgb(187, 247, 208)
            Case "Alerte" : bg = Color.FromArgb(254, 202, 202)
            Case "Réunion" : bg = Color.FromArgb(254, 240, 138)
            Case Else : bg = Color.LightGray
        End Select

        Dim rect As New Rectangle(e.CellBounds.X + 8, e.CellBounds.Y + 10,
                                  e.CellBounds.Width - 16, 24)
        Using br As New SolidBrush(bg)
            e.Graphics.FillRectangle(br, rect)
        End Using
        e.Graphics.DrawString(txt, New Font("Segoe UI", 9, FontStyle.Bold),
                              Brushes.Black, rect,
                              New StringFormat With {
                                  .Alignment = StringAlignment.Center,
                                  .LineAlignment = StringAlignment.Center})
        e.Handled = True
    End Sub

    ' Clic sur une ligne → voir le contenu
    Private Sub DgvCommunications_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles DgvCommunications.CellClick
        If e.RowIndex < 0 Then Exit Sub

        Dim titre = DgvCommunications.Rows(e.RowIndex).Cells("titre").Value?.ToString()
        Dim type = DgvCommunications.Rows(e.RowIndex).Cells("type").Value?.ToString()
        Dim date_envoi = DgvCommunications.Rows(e.RowIndex).Cells("date_envoi").Value?.ToString()
        Dim dest = DgvCommunications.Rows(e.RowIndex).Cells("destinataires").Value?.ToString()
        Dim contenu = DgvCommunications.Rows(e.RowIndex).Cells("contenu").Value?.ToString()

        MessageBox.Show(
            "📧 " & titre & vbCrLf & vbCrLf &
            "Type        : " & type & vbCrLf &
            "Date        : " & date_envoi & vbCrLf &
            "Destinataires : " & dest & vbCrLf & vbCrLf &
            "Message :" & vbCrLf & contenu,
            "Détails communication",
            MessageBoxButtons.OK, MessageBoxIcon.Information)
    End Sub

    ' ============================================================
    ' ONGLET 2 — NOUVELLE COMMUNICATION
    ' ============================================================
    Private Sub InitFormulaire()
        ' Initialiser le ComboBox filtre (Cmb sur l'onglet Historique)
        Cmb.Items.Clear()
        Cmb.Items.AddRange({"Tout les Type", "Réunion", "Annonce", "Note", "Alerte"})
        Cmb.SelectedIndex = 0

        ' Remplir ComboBox Type (onglet Nouvelle communication)
        CmbType.Items.Clear()
        CmbType.Items.AddRange({"Réunion", "Annonce", "Note", "Alerte"})
        CmbType.SelectedIndex = 0

        ' Remplir ComboBox Destinataires
        CmbDestinataires.Items.Clear()
        CmbDestinataires.Items.AddRange({
        "Tout les employée",
        "Technique",
        "Commercial",
        "Finance",
        "Ressources Humaines",
        "Marketing"})
        CmbDestinataires.SelectedIndex = 0

        DtpDateHeure.Value = DateTime.Now
        TxtObjet.Clear()
        TxtMessage.Clear()
    End Sub

    ' ============================================================
    ' BOUTON — Envoyer
    ' ============================================================
    Private Sub BtnEnvoyer_Click(sender As Object, e As EventArgs) Handles BtnEnvoyer.Click

        ' Validations
        If String.IsNullOrEmpty(TxtObjet.Text.Trim()) Then
            MessageBox.Show("L'objet est obligatoire.", "Champ requis",
                MessageBoxButtons.OK, MessageBoxIcon.Warning)
            TxtObjet.Focus()
            Exit Sub
        End If

        If String.IsNullOrEmpty(TxtMessage.Text.Trim()) Then
            MessageBox.Show("Le message est obligatoire.", "Champ requis",
                MessageBoxButtons.OK, MessageBoxIcon.Warning)
            TxtMessage.Focus()
            Exit Sub
        End If

        Try
            Using conn = ConnexionBD.GetConnection()
                Dim cmd As New NpgsqlCommand(
                    "INSERT INTO Communication
                     (titre, contenu, type, date_envoi, destinataires, id_responsable)
                     VALUES (@titre, @contenu, @type, @date, @dest, 1)", conn)

                cmd.Parameters.AddWithValue("@titre", TxtObjet.Text.Trim())
                cmd.Parameters.AddWithValue("@contenu", TxtMessage.Text.Trim())
                cmd.Parameters.AddWithValue("@type", CmbType.SelectedItem.ToString())
                cmd.Parameters.AddWithValue("@date", DtpDateHeure.Value)
                cmd.Parameters.AddWithValue("@dest", CmbDestinataires.SelectedItem.ToString())
                cmd.ExecuteNonQuery()
            End Using

            MessageBox.Show("✔ Communication envoyée avec succès !",
                "Envoi réussi", MessageBoxButtons.OK, MessageBoxIcon.Information)

            ' Rafraîchir historique et reset formulaire
            ChargerHistorique()
            StylerDGV()
            InitFormulaire()

            ' Retour à l'onglet historique
            TabControl1.SelectedIndex = 0

        Catch ex As Exception
            MessageBox.Show("Erreur envoi : " & ex.Message, "Erreur",
                MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' ============================================================
    ' BOUTON — Annuler
    ' ============================================================
    Private Sub BtnAnnuler_Click(sender As Object, e As EventArgs) Handles BtnAnnuler.Click
        InitFormulaire()
        TabControl1.SelectedIndex = 0
    End Sub

    ' ============================================================
    ' NAVIGATION
    ' ============================================================

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button_bord.Click
        Dim dashboard As New FrmDashboard()
        dashboard.Show()
        Me.Hide()
    End Sub

    Private Sub Button_emp_Click(sender As Object, e As EventArgs) Handles Button_emp.Click
        Dim dashboard As New FrmEmployes()
        dashboard.Show()
        Me.Hide()
    End Sub

    Private Sub Button_conge_Click(sender As Object, e As EventArgs) Handles Button_conge.Click
        Dim dashboard As New FrmConges()
        dashboard.Show()
        Me.Hide()
    End Sub

    Private Sub Button_rec_Click(sender As Object, e As EventArgs) Handles Button_rec.Click
        Dim dashboard As New FrmRecrutement()
        dashboard.Show()
        Me.Hide()
    End Sub

    Private Sub Button_paie_Click(sender As Object, e As EventArgs) Handles Button_paie.Click
        Dim dashboard As New FrmPaie()
        dashboard.Show()
        Me.Hide()
    End Sub

    Private Sub Button_poi_Click(sender As Object, e As EventArgs) Handles Button_poi.Click
        Dim dashboard As New Frmpointage()
        dashboard.Show()
        Me.Hide()
    End Sub

    Private Sub Button_forma_Click(sender As Object, e As EventArgs) Handles Button_forma.Click
        Dim dashboard As New FrmFormation()
        dashboard.Show()
        Me.Hide()
    End Sub

    Private Sub Button12_Click(sender As Object, e As EventArgs) Handles Button12.Click
        Dim dashboard As New FrmCommunication()
        dashboard.Show()
        Me.Hide()
    End Sub

    Private Sub Button5_Click(sender As Object, e As EventArgs) Handles Button5.Click
        Dim rep = MessageBox.Show("Voulez-vous vous déconnecter ?", "Déconnexion",
            MessageBoxButtons.YesNo, MessageBoxIcon.Question)
        If rep = DialogResult.Yes Then
            Dim frm As New FrmLogin() : frm.Show() : Me.Close()
        End If
    End Sub

    Private Sub TabPage2_Click(sender As Object, e As EventArgs) Handles TabPage2.Click

    End Sub

    ' ============================
    ' RECHERCHE + FILTRE TYPE
    ' ============================
    Private Sub TxtRecherche_TextChanged(sender As Object, e As EventArgs) Handles TxtRecherche.TextChanged
        FiltrerHistorique()
    End Sub

    Private Sub Cmb_SelectedIndexChanged(sender As Object, e As EventArgs) Handles Cmb.SelectedIndexChanged
        FiltrerHistorique()
    End Sub

    Private Sub FiltrerHistorique()
        Try
            Using conn = ConnexionBD.GetConnection()
                Dim recherche As String = TxtRecherche.Text.Trim()
                Dim typeFiltre As String = ""
                If Cmb.SelectedIndex > 0 Then typeFiltre = Cmb.SelectedItem.ToString()

                Dim query As String = "
                SELECT
                    c.id_communication,
                    c.titre,
                    c.type,
                    TO_CHAR(c.date_envoi,'DD/MM/YYYY HH24:MI') AS date_envoi,
                    c.destinataires,
                    c.contenu
                FROM Communication c
                WHERE 1=1"

                If recherche <> "" Then
                    query &= " AND (LOWER(c.titre) LIKE LOWER(@rech)
                                OR LOWER(c.contenu) LIKE LOWER(@rech)
                                OR LOWER(c.destinataires) LIKE LOWER(@rech))"
                End If
                If typeFiltre <> "" Then
                    query &= " AND c.type = @type"
                End If
                query &= " ORDER BY c.date_envoi DESC"

                Dim cmd As New NpgsqlCommand(query, conn)
                If recherche <> "" Then
                    cmd.Parameters.AddWithValue("@rech", "%" & recherche & "%")
                End If
                If typeFiltre <> "" Then
                    cmd.Parameters.AddWithValue("@type", typeFiltre)
                End If

                Dim da As New NpgsqlDataAdapter(cmd)
                Dim dt As New DataTable()
                da.Fill(dt)

                DgvCommunications.DataSource = dt

                If DgvCommunications.Columns.Contains("id_communication") Then
                    DgvCommunications.Columns("id_communication").Visible = False
                End If
                If DgvCommunications.Columns.Contains("contenu") Then
                    DgvCommunications.Columns("contenu").Visible = False
                End If
            End Using
        Catch ex As Exception
            MessageBox.Show("Erreur filtre : " & ex.Message)
        End Try
    End Sub

    Private Sub Button8_Click(sender As Object, e As EventArgs) Handles Button8.Click
        Dim frm As New FrmCalendrier() : frm.Show() : Me.Hide()
    End Sub
End Class