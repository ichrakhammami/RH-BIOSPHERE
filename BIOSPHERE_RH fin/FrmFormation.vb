Imports System.Drawing
Imports Npgsql

Public Class FrmFormation

    Private ReadOnly clrHeader As Color = Color.FromArgb(248, 250, 252)
    Private ReadOnly clrText As Color = Color.FromArgb(51, 65, 85)
    Private ReadOnly clrBorder As Color = Color.FromArgb(226, 232, 240)
    Private ReadOnly clrSelect As Color = Color.FromArgb(241, 245, 249)

    ' ============================
    ' LOAD
    ' ============================
    Private Sub FrmFormation_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.BackColor = Color.FromArgb(248, 250, 252)
        ChargerFormations()
        StylerDGV()
    End Sub

    ' ============================================================
    ' CHARGER FORMATIONS
    ' ============================================================
    Private Sub ChargerFormations(Optional filtre As String = "")
        Dim recherche As String = TxtRecherche.Text.Trim()
        Try
            Using conn = ConnexionBD.GetConnection()
                Dim query = "
                SELECT 
                    id_formation,
                    titre,
                    formateur,
                    TO_CHAR(date_debut,'DD/MM/YYYY') AS date_debut,
                    TO_CHAR(date_fin,'DD/MM/YYYY')   AS date_fin,
                    duree_heures || ' h'             AS duree,
                    lieu,
                    cout::TEXT || ' DT'              AS cout,
                    statut
                FROM Formation
                WHERE 1=1"

                If filtre <> "" AndAlso filtre <> "Tous les statuts" Then
                    query &= " AND statut = @filtre"
                End If
                If recherche <> "" Then
                    query &= " AND (LOWER(titre) LIKE LOWER(@rech)
                                OR LOWER(formateur) LIKE LOWER(@rech)
                                OR LOWER(lieu) LIKE LOWER(@rech))"
                End If
                query &= " ORDER BY date_debut DESC"

                Dim cmd As New NpgsqlCommand(query, conn)
                If filtre <> "" AndAlso filtre <> "Tous les statuts" Then
                    cmd.Parameters.AddWithValue("@filtre", filtre)
                End If
                If recherche <> "" Then
                    cmd.Parameters.AddWithValue("@rech", "%" & recherche & "%")
                End If

                Dim da As New NpgsqlDataAdapter(cmd)
                Dim dt As New DataTable()
                da.Fill(dt)

                DgvFormations.DataSource = dt

                If DgvFormations.Columns.Contains("id_formation") Then
                    DgvFormations.Columns("id_formation").Visible = False
                End If

            End Using
        Catch ex As Exception
            MessageBox.Show("Erreur chargement formations : " & ex.Message)
        End Try
    End Sub

    ' ============================================================
    ' FILTRE STATUT
    ' ============================================================
    Private Sub CmbStatut_SelectedIndexChanged(sender As Object, e As EventArgs) Handles CmbStatut.SelectedIndexChanged
        If CmbStatut.SelectedItem Is Nothing Then Exit Sub
        ChargerFormations(CmbStatut.SelectedItem.ToString())
    End Sub


    ' ============================================================
    ' STYLE DGV
    ' ============================================================
    Private Sub StylerDGV()
        With DgvFormations
            .EnableHeadersVisualStyles = False
            .BackgroundColor = Color.White
            .BorderStyle = BorderStyle.None
            .GridColor = clrBorder
            .RowHeadersVisible = False
            .AllowUserToAddRows = False
            .SelectionMode = DataGridViewSelectionMode.FullRowSelect
            .AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            .ScrollBars = ScrollBars.Both
            .RowTemplate.Height = 40
        End With

        With DgvFormations.ColumnHeadersDefaultCellStyle
            .BackColor = clrHeader
            .ForeColor = clrText
            .Font = New Font("Segoe UI", 10, FontStyle.Bold)
        End With

        With DgvFormations.DefaultCellStyle
            .BackColor = Color.White
            .ForeColor = clrText
            .SelectionBackColor = clrSelect
            .SelectionForeColor = clrText
            .Font = New Font("Segoe UI", 9.5F)
        End With

        DgvFormations.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(249, 250, 251)
    End Sub

    ' ============================================================
    ' PAINTING — BADGE STATUT
    ' ============================================================
    Private Sub DgvFormations_CellPainting(sender As Object, e As DataGridViewCellPaintingEventArgs) Handles DgvFormations.CellPainting
        If e.RowIndex < 0 Then Exit Sub
        If DgvFormations.Columns(e.ColumnIndex).Name <> "statut" Then Exit Sub

        e.PaintBackground(e.ClipBounds, True)
        Dim txt = e.Value?.ToString()
        If txt Is Nothing Then Exit Sub

        Dim bg As Color
        Select Case txt
            Case "Planifiée" : bg = Color.FromArgb(191, 219, 254)
            Case "En cours" : bg = Color.FromArgb(254, 240, 138)
            Case "Terminée" : bg = Color.FromArgb(187, 247, 208)
            Case "Annulée" : bg = Color.FromArgb(254, 202, 202)
            Case Else : bg = Color.LightGray
        End Select

        Dim rect As New Rectangle(e.CellBounds.X + 8, e.CellBounds.Y + 8,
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

    ' ============================================================
    ' DOUBLE CLIC — Détails
    ' ============================================================
    Private Sub DgvFormations_CellDoubleClick(sender As Object, e As DataGridViewCellEventArgs) Handles DgvFormations.CellDoubleClick
        If e.RowIndex < 0 Then Exit Sub

        Dim titre = DgvFormations.Rows(e.RowIndex).Cells("titre").Value?.ToString()
        Dim formateur = DgvFormations.Rows(e.RowIndex).Cells("formateur").Value?.ToString()
        Dim dateDebut = DgvFormations.Rows(e.RowIndex).Cells("date_debut").Value?.ToString()
        Dim dateFin = DgvFormations.Rows(e.RowIndex).Cells("date_fin").Value?.ToString()
        Dim lieu = DgvFormations.Rows(e.RowIndex).Cells("lieu").Value?.ToString()
        Dim cout = DgvFormations.Rows(e.RowIndex).Cells("cout").Value?.ToString()
        Dim statut = DgvFormations.Rows(e.RowIndex).Cells("statut").Value?.ToString()

        MessageBox.Show(
            "📋 Détails de la formation" & vbCrLf & vbCrLf &
            "Titre      : " & titre & vbCrLf &
            "Formateur  : " & formateur & vbCrLf &
            "Du         : " & dateDebut & " au " & dateFin & vbCrLf &
            "Lieu       : " & lieu & vbCrLf &
            "Coût       : " & cout & vbCrLf &
            "Statut     : " & statut,
            "Détails Formation", MessageBoxButtons.OK, MessageBoxIcon.Information)
    End Sub

    ' ============================================================
    ' BOUTON — Nouvel Formation
    ' ============================================================
    Private Sub BtnNouvelleFormation_Click(sender As Object, e As EventArgs) Handles BtnNouvelleFormation.Click
        Dim frm As New FrmAjoutFormation()
        frm.ShowDialog()
        ChargerFormations()
        StylerDGV()
    End Sub

    ' ============================================================
    ' NAVIGATION
    ' ============================================================
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Dim frm As New FrmDashboard() : frm.Show() : Me.Hide()
    End Sub
    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Dim frm As New FrmEmployes() : frm.Show() : Me.Hide()
    End Sub
    Private Sub Button10_Click(sender As Object, e As EventArgs) Handles Button10.Click
        Dim frm As New FrmConges() : frm.Show() : Me.Hide()
    End Sub
    Private Sub Button11_Click(sender As Object, e As EventArgs) Handles Button11.Click
        Dim frm As New FrmRecrutement() : frm.Show() : Me.Hide()
    End Sub
    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        Dim frm As New FrmPaie() : frm.Show() : Me.Hide()
    End Sub
    Private Sub Button13_Click(sender As Object, e As EventArgs) Handles Button13.Click
        Dim frm As New Frmpointage() : frm.Show() : Me.Hide()
    End Sub
    Private Sub Button9_Click(sender As Object, e As EventArgs) Handles Button9.Click
        ' Déjà sur Formation
    End Sub
    Private Sub Button12_Click(sender As Object, e As EventArgs) Handles Button12.Click
        Dim frm As New FrmCommunication : frm.Show : Hide
    End Sub
    Private Sub Button5_Click(sender As Object, e As EventArgs) Handles Button5.Click
        Dim rep = MessageBox.Show("Voulez-vous vous déconnecter ?", "Déconnexion",
            MessageBoxButtons.YesNo, MessageBoxIcon.Question)
        If rep = DialogResult.Yes Then
            Dim frm As New FrmLogin() : frm.Show() : Me.Close()
        End If
    End Sub

    Private Sub TxtRecherche_TextChanged(sender As Object, e As EventArgs) Handles TxtRecherche.TextChanged
        Dim filtre As String = ""
        If CmbStatut.SelectedItem IsNot Nothing Then
            filtre = CmbStatut.SelectedItem.ToString()
        End If
        ChargerFormations(filtre)
    End Sub

    Private Sub Button8_Click(sender As Object, e As EventArgs) Handles Button8.Click
        Dim frm As New FrmCalendrier() : frm.Show() : Me.Hide()
    End Sub
End Class