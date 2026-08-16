Imports System.Drawing
Imports Npgsql

Public Class FrmRecrutement

    Private ReadOnly clrNavy As Color = Color.FromArgb(26, 42, 74)
    Private ReadOnly clrBgLight As Color = Color.FromArgb(234, 242, 251)
    Private ReadOnly clrPanelBorder As Color = Color.FromArgb(200, 216, 240)
    Private ReadOnly clrText As Color = Color.FromArgb(26, 42, 74)
    Private ReadOnly clrBorder As Color = Color.FromArgb(226, 232, 240)

    Private _chargement As Boolean = False

    ' ============================
    ' LOAD
    ' ============================
    Private Sub FrmRecrutement_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.BackColor = Color.FromArgb(248, 250, 252)
        _chargement = True
        InitialiserComboFiltres()
        _chargement = False
        ChargerCandidats()
        ChargerOffres()
        ChargerEntretiens()
        TxtLieu.Text = "Bureau RH – BIOSPHERE Sfax"
        DateEntretien.Value = DateTime.Now
        HeureEntretien.Value = DateTime.Now
    End Sub

    ' ============================================================
    ' INIT COMBOS FILTRES
    ' ============================================================
    Private Sub InitialiserComboFiltres()
        CmbPoste.Items.Clear()
        CmbPoste.Items.AddRange({
            "Tous les postes",
            "Technicien biomédical",
            "Responsable commerciale",
            "Comptable",
            "Assistante RH",
            "Ingénieur maintenance",
            "Responsable marketing"
        })
        CmbPoste.SelectedIndex = 0

        ComboBox_statut.Items.Clear()
        ComboBox_statut.Items.AddRange({
            "Tous les statuts",
            "Reçu", "Présélectionné", "Entretien", "Retenu", "Refusé"
        })
        ComboBox_statut.SelectedIndex = 0
    End Sub

    ' ============================================================
    ' ONGLET 1 — CANDIDATS
    ' ============================================================
    Private Sub ChargerCandidats()
        Dim recherche As String = TxtRecherche.Text.Trim()
        Dim poste As String = ""
        Dim statut As String = ""

        If CmbPoste.SelectedIndex > 0 Then poste = CmbPoste.SelectedItem.ToString()
        If ComboBox_statut.SelectedIndex > 0 Then statut = ComboBox_statut.SelectedItem.ToString()

        Try
            Using conn = ConnexionBD.GetConnection()
                Dim query = "
                    SELECT 
                        id_candidat,
                        nom || ' ' || prenom      AS candidat,
                        poste_vise                AS poste,
                        niveau_etude              AS niveau,
                        experience_annees::TEXT || ' ans' AS exp,
                        TO_CHAR(date_candidature,'DD/MM/YYYY') AS date_candidature,
                        CASE WHEN date_entretien IS NULL THEN '-'
                             ELSE TO_CHAR(date_entretien,'DD/MM HH24hMI')
                        END AS entretien,
                        statut
                    FROM Candidat
                    WHERE 1=1"

                If recherche <> "" Then
                    query &= " AND (LOWER(nom) LIKE LOWER(@rech)
                                    OR LOWER(prenom) LIKE LOWER(@rech)
                                    OR LOWER(poste_vise) LIKE LOWER(@rech))"
                End If
                If poste <> "" Then query &= " AND poste_vise = @poste"
                If statut <> "" Then query &= " AND statut = @statut"
                query &= " ORDER BY date_candidature DESC"

                Dim cmd As New NpgsqlCommand(query, conn)
                If recherche <> "" Then cmd.Parameters.AddWithValue("@rech", "%" & recherche & "%")
                If poste <> "" Then cmd.Parameters.AddWithValue("@poste", poste)
                If statut <> "" Then cmd.Parameters.AddWithValue("@statut", statut)

                Dim da As New NpgsqlDataAdapter(cmd)
                Dim dt As New DataTable()
                da.Fill(dt)

                DataGridView1.Columns.Clear()
                DataGridView1.DataSource = dt
                StylerDGVNavy(DataGridView1)
                ConfigurerColonnesCandidats()
                AjouterColonneAction()

                LblCompteur.Text = "Liste des candidatures (" & dt.Rows.Count & ")"
            End Using
        Catch ex As Exception
            MessageBox.Show("Erreur candidats : " & ex.Message, "Erreur",
                MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' ============================================================
    ' STYLE DGV NAVY
    ' ============================================================
    Private Sub StylerDGVNavy(dgv As DataGridView)
        With dgv
            .EnableHeadersVisualStyles = False
            .BorderStyle = BorderStyle.None
            .CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal
            .BackgroundColor = Color.White
            .GridColor = clrPanelBorder
            .RowHeadersVisible = False
            .AllowUserToAddRows = False
            .AllowUserToDeleteRows = False
            .AllowUserToResizeRows = False
            .ReadOnly = False
            .SelectionMode = DataGridViewSelectionMode.FullRowSelect
            .AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None
            .RowTemplate.Height = 42
            .ColumnHeadersHeight = 44
            .ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing
        End With
        With dgv.ColumnHeadersDefaultCellStyle
            .BackColor = clrNavy
            .ForeColor = Color.FromArgb(200, 218, 240)
            .Font = New Font("Segoe UI", 9.5F, FontStyle.Bold)
            .Alignment = DataGridViewContentAlignment.MiddleLeft
            .Padding = New Padding(8, 0, 0, 0)
        End With
        With dgv.DefaultCellStyle
            .BackColor = Color.White
            .ForeColor = clrText
            .SelectionBackColor = Color.FromArgb(216, 234, 255)
            .SelectionForeColor = clrText
            .Font = New Font("Segoe UI", 9.5F, FontStyle.Regular)
            .Alignment = DataGridViewContentAlignment.MiddleLeft
            .Padding = New Padding(8, 0, 0, 0)
        End With
        dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 251, 255)
    End Sub

    Private Sub ConfigurerColonnesCandidats()
        If DataGridView1.Columns.Contains("id_candidat") Then
            DataGridView1.Columns("id_candidat").Visible = False
        End If
        Dim defs As New Dictionary(Of String, (header As String, width As Integer))
        defs("candidat") = ("Candidat", 170)
        defs("poste") = ("Poste visé", 160)
        defs("niveau") = ("Niveau", 90)
        defs("exp") = ("Exp.", 65)
        defs("date_candidature") = ("Candidature", 100)
        defs("entretien") = ("Entretien", 110)
        defs("statut") = ("Statut", 110)
        For Each kv In defs
            If DataGridView1.Columns.Contains(kv.Key) Then
                DataGridView1.Columns(kv.Key).HeaderText = kv.Value.header
                DataGridView1.Columns(kv.Key).Width = kv.Value.width
                DataGridView1.Columns(kv.Key).AutoSizeMode = DataGridViewAutoSizeColumnMode.None
            End If
        Next
    End Sub

    ' ============================================================
    ' COLONNE ACTIONS CANDIDATS — ✎ Modif | ✖ Supp
    ' ============================================================
    Private Sub AjouterColonneAction()
        If DataGridView1.Columns.Contains("col_actions") Then Exit Sub
        Dim col As New DataGridViewTextBoxColumn()
        col.Name = "col_actions"
        col.HeaderText = "Actions"
        col.Width = 110
        col.AutoSizeMode = DataGridViewAutoSizeColumnMode.None
        col.ReadOnly = True
        col.DefaultCellStyle.BackColor = Color.White
        col.DefaultCellStyle.SelectionBackColor = Color.White
        col.HeaderCell.Style.BackColor = clrNavy
        col.HeaderCell.Style.ForeColor = Color.FromArgb(200, 218, 240)
        col.HeaderCell.Style.Font = New Font("Segoe UI", 9.5F, FontStyle.Bold)
        col.HeaderCell.Style.Padding = New Padding(8, 0, 0, 0)
        DataGridView1.Columns.Add(col)
    End Sub

    Private Function GetEditRect(cellBounds As Rectangle) As Rectangle
        Dim btnH As Integer = 28 : Dim btnW As Integer = 44
        Dim y As Integer = cellBounds.Y + (cellBounds.Height - btnH) \ 2
        Return New Rectangle(cellBounds.X + 4, y, btnW, btnH)
    End Function

    Private Function GetDelRect(cellBounds As Rectangle) As Rectangle
        Dim btnH As Integer = 28 : Dim btnW As Integer = 44
        Dim y As Integer = cellBounds.Y + (cellBounds.Height - btnH) \ 2
        Return New Rectangle(cellBounds.X + 56, y, btnW, btnH)
    End Function

    ' ============================================================
    ' PAINTING — CANDIDATS
    ' ============================================================
    Private Sub DataGridView1_CellPainting(sender As Object, e As DataGridViewCellPaintingEventArgs) Handles DataGridView1.CellPainting
        If e.RowIndex < 0 OrElse e.ColumnIndex < 0 Then Exit Sub
        Dim colName As String = DataGridView1.Columns(e.ColumnIndex).Name.ToLower()

        If colName = "statut" Then
            If e.Value Is Nothing Then Exit Sub
            e.PaintBackground(e.ClipBounds, True)
            Dim txt As String = e.Value.ToString().Trim()
            Dim bgColor As Color, fgColor As Color
            Select Case txt
                Case "Reçu"
                    bgColor = Color.FromArgb(229, 231, 235) : fgColor = Color.FromArgb(55, 65, 81)
                Case "Présélectionné"
                    bgColor = Color.FromArgb(255, 243, 205) : fgColor = Color.FromArgb(133, 100, 4)
                Case "Entretien"
                    bgColor = Color.FromArgb(191, 219, 254) : fgColor = Color.FromArgb(30, 64, 175)
                Case "Retenu"
                    bgColor = Color.FromArgb(212, 237, 218) : fgColor = Color.FromArgb(21, 87, 36)
                Case "Refusé"
                    bgColor = Color.FromArgb(248, 215, 218) : fgColor = Color.FromArgb(114, 28, 36)
                Case Else
                    bgColor = Color.LightGray : fgColor = clrText
            End Select
            Dim fnt As New Font("Segoe UI", 8.5F, FontStyle.Bold)
            Dim sz As SizeF = e.Graphics.MeasureString(txt, fnt)
            Dim badgeW As Integer = CInt(sz.Width) + 18
            Dim badgeH As Integer = 22
            Dim bx As Integer = e.CellBounds.X + (e.CellBounds.Width - badgeW) \ 2
            Dim by As Integer = e.CellBounds.Y + (e.CellBounds.Height - badgeH) \ 2
            e.Graphics.SmoothingMode = Drawing2D.SmoothingMode.AntiAlias
            Using br As New SolidBrush(bgColor)
                e.Graphics.FillEllipse(br, New Rectangle(bx, by, badgeH, badgeH))
                e.Graphics.FillEllipse(br, New Rectangle(bx + badgeW - badgeH, by, badgeH, badgeH))
                e.Graphics.FillRectangle(br, New Rectangle(bx + badgeH \ 2, by, badgeW - badgeH, badgeH))
            End Using
            Using br As New SolidBrush(fgColor)
                Dim sf As New StringFormat() With {
                    .Alignment = StringAlignment.Center,
                    .LineAlignment = StringAlignment.Center}
                e.Graphics.DrawString(txt, fnt, br, New RectangleF(bx, by, badgeW, badgeH), sf)
            End Using
            fnt.Dispose()
            e.Handled = True
            Exit Sub
        End If

        If colName = "col_actions" Then
            e.PaintBackground(e.ClipBounds, True)
            e.Graphics.SmoothingMode = Drawing2D.SmoothingMode.AntiAlias
            Using br As New SolidBrush(Color.White)
                e.Graphics.FillRectangle(br, e.CellBounds)
            End Using
            Dim sf As New StringFormat() With {
                .Alignment = StringAlignment.Center,
                .LineAlignment = StringAlignment.Center}
            Dim btnEdit As Rectangle = GetEditRect(e.CellBounds)
            Dim btnDel As Rectangle = GetDelRect(e.CellBounds)

            Using br As New SolidBrush(clrBgLight)
                e.Graphics.FillRectangle(br, btnEdit)
            End Using
            Using pen As New Pen(Color.FromArgb(176, 200, 232), 1)
                e.Graphics.DrawRectangle(pen, btnEdit)
            End Using
            Using br As New SolidBrush(clrNavy)
                Dim fnt As New Font("Segoe UI", 8.5F, FontStyle.Bold)
                e.Graphics.DrawString("✎ Modif", fnt, br,
                    New RectangleF(btnEdit.X, btnEdit.Y, btnEdit.Width, btnEdit.Height), sf)
                fnt.Dispose()
            End Using

            Using br As New SolidBrush(Color.FromArgb(255, 245, 245))
                e.Graphics.FillRectangle(br, btnDel)
            End Using
            Using pen As New Pen(Color.FromArgb(240, 200, 200), 1)
                e.Graphics.DrawRectangle(pen, btnDel)
            End Using
            Using br As New SolidBrush(Color.FromArgb(192, 57, 43))
                Dim fnt As New Font("Segoe UI", 8.5F, FontStyle.Bold)
                e.Graphics.DrawString("✖ Supp", fnt, br,
                    New RectangleF(btnDel.X, btnDel.Y, btnDel.Width, btnDel.Height), sf)
                fnt.Dispose()
            End Using
            e.Handled = True
            Exit Sub
        End If
    End Sub

    ' ============================================================
    ' CLIC ACTIONS CANDIDATS
    ' ============================================================
    Private Sub DataGridView1_CellMouseClick(sender As Object, e As DataGridViewCellMouseEventArgs) Handles DataGridView1.CellMouseClick
        If e.RowIndex < 0 Then Exit Sub
        If DataGridView1.Columns(e.ColumnIndex).Name <> "col_actions" Then Exit Sub
        Dim cellBounds = DataGridView1.GetCellDisplayRectangle(e.ColumnIndex, e.RowIndex, False)
        Dim clickPoint As New Point(cellBounds.X + e.X, cellBounds.Y + e.Y)
        Dim idCandidat = CInt(DataGridView1.Rows(e.RowIndex).Cells("id_candidat").Value)
        Dim nomCandidat = DataGridView1.Rows(e.RowIndex).Cells("candidat").Value.ToString()

        If GetEditRect(cellBounds).Contains(clickPoint) Then
            Dim frm As New FrmModifCandidat(idCandidat)
            frm.ShowDialog()
            ChargerCandidats()
            ChargerEntretiens()
        ElseIf GetDelRect(cellBounds).Contains(clickPoint) Then
            Dim rep = MessageBox.Show("Supprimer le candidat " & nomCandidat & " ?",
                "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
            If rep = DialogResult.Yes Then
                SupprimerCandidat(idCandidat)
                ChargerCandidats()
                ChargerEntretiens()
            End If
        End If
    End Sub

    Private Sub SupprimerCandidat(idCandidat As Integer)
        Try
            Using conn = ConnexionBD.GetConnection()
                Dim cmd As New NpgsqlCommand(
                    "DELETE FROM Candidat WHERE id_candidat=@id", conn)
                cmd.Parameters.AddWithValue("@id", idCandidat)
                cmd.ExecuteNonQuery()
            End Using
            MessageBox.Show("Candidat supprimé ✔", "Succès",
                MessageBoxButtons.OK, MessageBoxIcon.Information)
        Catch ex As Exception
            MessageBox.Show("Erreur suppression : " & ex.Message)
        End Try
    End Sub

    ' ============================================================
    ' FILTRES / RECHERCHE
    ' ============================================================
    Private Sub TxtRecherche_TextChanged(sender As Object, e As EventArgs) Handles TxtRecherche.TextChanged
        If _chargement Then Return
        ChargerCandidats()
    End Sub
    Private Sub CmbPoste_SelectedIndexChanged(sender As Object, e As EventArgs) Handles CmbPoste.SelectedIndexChanged
        If _chargement Then Return
        ChargerCandidats()
    End Sub
    Private Sub ComboBox_statut_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ComboBox_statut.SelectedIndexChanged
        If _chargement Then Return
        ChargerCandidats()
    End Sub

    ' ============================================================
    ' ONGLET 2 — OFFRES D'EMPLOI (depuis table OffreEmploi)
    ' ============================================================
    Private Sub ChargerOffres()
        Try
            Using conn = ConnexionBD.GetConnection()

                ' ── Synchroniser d'abord : importer les postes de Candidat
                '    qui n'existent pas encore dans OffreEmploi ──
                Dim cmdSync As New NpgsqlCommand("
                    INSERT INTO OffreEmploi (titre, nb_postes, date_annonce, statut_offre)
                    SELECT 
                        poste_vise,
                        COUNT(*),
                        MIN(date_candidature),
                        CASE 
                            WHEN COUNT(*) > 3 THEN 'Active'
                            WHEN COUNT(*) > 0 THEN 'Ouverte'
                            ELSE 'En attente'
                        END
                    FROM Candidat
                    WHERE poste_vise IS NOT NULL
                      AND poste_vise <> ''
                      AND poste_vise NOT IN (SELECT titre FROM OffreEmploi)
                    GROUP BY poste_vise", conn)
                cmdSync.ExecuteNonQuery()

                ' ── Charger les offres ──
                Dim query = "
                    SELECT 
                        id_offre,
                        titre,
                        COALESCE(nb_postes::TEXT, '0') AS nb_candidatures,
                        TO_CHAR(date_annonce, 'DD/MM/YYYY') AS date_publication,
                        statut_offre
                    FROM OffreEmploi
                    ORDER BY date_annonce DESC"

                Dim da As New NpgsqlDataAdapter(query, conn)
                Dim dt As New DataTable()
                da.Fill(dt)

                DataGridView2.Columns.Clear()
                DataGridView2.DataSource = dt
                StylerDGVNavy(DataGridView2)
                ConfigurerColonnesOffres()
                AjouterColonnesActionsOffres()

                Label4.Text = "Liste des offres d'emploi (" & dt.Rows.Count & ")"
            End Using
        Catch ex As Exception
            MessageBox.Show("Erreur offres : " & ex.Message)
        End Try
    End Sub

    Private Sub ConfigurerColonnesOffres()
        If DataGridView2.Columns.Contains("id_offre") Then
            DataGridView2.Columns("id_offre").Visible = False
        End If
        Dim defs As New Dictionary(Of String, (header As String, width As Integer))
        defs("titre") = ("Titre / Poste", 220)
        defs("nb_candidatures") = ("Nb Postes", 100)
        defs("date_publication") = ("Date publication", 130)
        defs("statut_offre") = ("Statut", 110)
        For Each kv In defs
            If DataGridView2.Columns.Contains(kv.Key) Then
                DataGridView2.Columns(kv.Key).HeaderText = kv.Value.header
                DataGridView2.Columns(kv.Key).Width = kv.Value.width
                DataGridView2.Columns(kv.Key).AutoSizeMode = DataGridViewAutoSizeColumnMode.None
            End If
        Next
    End Sub

    ' ============================================================
    ' COLONNE ACTIONS OFFRES — ✎ Modif | ✖ Supp
    ' ============================================================
    Private Sub AjouterColonnesActionsOffres()
        If DataGridView2.Columns.Contains("col_act_offre") Then Exit Sub
        Dim col As New DataGridViewTextBoxColumn()
        col.Name = "col_act_offre"
        col.HeaderText = "Actions"
        col.Width = 110
        col.AutoSizeMode = DataGridViewAutoSizeColumnMode.None
        col.ReadOnly = True
        col.DefaultCellStyle.BackColor = Color.White
        col.DefaultCellStyle.SelectionBackColor = Color.White
        col.HeaderCell.Style.BackColor = clrNavy
        col.HeaderCell.Style.ForeColor = Color.FromArgb(200, 218, 240)
        col.HeaderCell.Style.Font = New Font("Segoe UI", 9.5F, FontStyle.Bold)
        col.HeaderCell.Style.Padding = New Padding(8, 0, 0, 0)
        DataGridView2.Columns.Add(col)
    End Sub

    Private Function GetModifOffreRect(cellBounds As Rectangle) As Rectangle
        Dim btnH As Integer = 28 : Dim btnW As Integer = 44
        Dim y As Integer = cellBounds.Y + (cellBounds.Height - btnH) \ 2
        Return New Rectangle(cellBounds.X + 4, y, btnW, btnH)
    End Function

    Private Function GetSuppOffreRect(cellBounds As Rectangle) As Rectangle
        Dim btnH As Integer = 28 : Dim btnW As Integer = 44
        Dim y As Integer = cellBounds.Y + (cellBounds.Height - btnH) \ 2
        Return New Rectangle(cellBounds.X + 56, y, btnW, btnH)
    End Function

    ' ============================================================
    ' PAINTING — OFFRES
    ' ============================================================
    Private Sub DataGridView2_CellPainting(sender As Object, e As DataGridViewCellPaintingEventArgs) Handles DataGridView2.CellPainting
        If e.RowIndex < 0 OrElse e.ColumnIndex < 0 Then Exit Sub
        Dim colName As String = DataGridView2.Columns(e.ColumnIndex).Name.ToLower()

        If colName = "statut_offre" Then
            If e.Value Is Nothing Then Exit Sub
            e.PaintBackground(e.ClipBounds, True)
            Dim txt As String = e.Value.ToString().Trim()
            Dim bgColor As Color, fgColor As Color
            Select Case txt
                Case "Active"
                    bgColor = Color.FromArgb(212, 237, 218) : fgColor = Color.FromArgb(21, 87, 36)
                Case "Ouverte"
                    bgColor = Color.FromArgb(191, 219, 254) : fgColor = Color.FromArgb(30, 64, 175)
                Case "En attente"
                    bgColor = Color.FromArgb(255, 243, 205) : fgColor = Color.FromArgb(133, 100, 4)
                Case "Fermée"
                    bgColor = Color.FromArgb(248, 215, 218) : fgColor = Color.FromArgb(114, 28, 36)
                Case Else
                    bgColor = Color.LightGray : fgColor = clrText
            End Select
            Dim fnt As New Font("Segoe UI", 8.5F, FontStyle.Bold)
            Dim sz As SizeF = e.Graphics.MeasureString(txt, fnt)
            Dim badgeW As Integer = CInt(sz.Width) + 18
            Dim badgeH As Integer = 22
            Dim bx As Integer = e.CellBounds.X + (e.CellBounds.Width - badgeW) \ 2
            Dim by As Integer = e.CellBounds.Y + (e.CellBounds.Height - badgeH) \ 2
            e.Graphics.SmoothingMode = Drawing2D.SmoothingMode.AntiAlias
            Using br As New SolidBrush(bgColor)
                e.Graphics.FillEllipse(br, New Rectangle(bx, by, badgeH, badgeH))
                e.Graphics.FillEllipse(br, New Rectangle(bx + badgeW - badgeH, by, badgeH, badgeH))
                e.Graphics.FillRectangle(br, New Rectangle(bx + badgeH \ 2, by, badgeW - badgeH, badgeH))
            End Using
            Using br As New SolidBrush(fgColor)
                Dim sf As New StringFormat() With {
                    .Alignment = StringAlignment.Center,
                    .LineAlignment = StringAlignment.Center}
                e.Graphics.DrawString(txt, fnt, br, New RectangleF(bx, by, badgeW, badgeH), sf)
            End Using
            fnt.Dispose()
            e.Handled = True
            Exit Sub
        End If

        If colName = "col_act_offre" Then
            e.PaintBackground(e.ClipBounds, True)
            e.Graphics.SmoothingMode = Drawing2D.SmoothingMode.AntiAlias
            Using br As New SolidBrush(Color.White)
                e.Graphics.FillRectangle(br, e.CellBounds)
            End Using
            Dim sf As New StringFormat() With {
                .Alignment = StringAlignment.Center,
                .LineAlignment = StringAlignment.Center}
            Dim btnModif As Rectangle = GetModifOffreRect(e.CellBounds)
            Dim btnSupp As Rectangle = GetSuppOffreRect(e.CellBounds)

            Using br As New SolidBrush(clrBgLight)
                e.Graphics.FillRectangle(br, btnModif)
            End Using
            Using pen As New Pen(Color.FromArgb(176, 200, 232), 1)
                e.Graphics.DrawRectangle(pen, btnModif)
            End Using
            Using br As New SolidBrush(clrNavy)
                Dim fnt As New Font("Segoe UI", 8.5F, FontStyle.Bold)
                e.Graphics.DrawString("✎ Modif", fnt, br,
                    New RectangleF(btnModif.X, btnModif.Y, btnModif.Width, btnModif.Height), sf)
                fnt.Dispose()
            End Using

            Using br As New SolidBrush(Color.FromArgb(255, 245, 245))
                e.Graphics.FillRectangle(br, btnSupp)
            End Using
            Using pen As New Pen(Color.FromArgb(240, 200, 200), 1)
                e.Graphics.DrawRectangle(pen, btnSupp)
            End Using
            Using br As New SolidBrush(Color.FromArgb(192, 57, 43))
                Dim fnt As New Font("Segoe UI", 8.5F, FontStyle.Bold)
                e.Graphics.DrawString("✖ Supp", fnt, br,
                    New RectangleF(btnSupp.X, btnSupp.Y, btnSupp.Width, btnSupp.Height), sf)
                fnt.Dispose()
            End Using
            e.Handled = True
            Exit Sub
        End If
    End Sub

    ' ============================================================
    ' CLIC ACTIONS OFFRES
    ' ============================================================
    Private Sub DataGridView2_CellMouseClick(sender As Object, e As DataGridViewCellMouseEventArgs) Handles DataGridView2.CellMouseClick
        If e.RowIndex < 0 Then Exit Sub
        If DataGridView2.Columns(e.ColumnIndex).Name <> "col_act_offre" Then Exit Sub

        Dim cellBounds = DataGridView2.GetCellDisplayRectangle(e.ColumnIndex, e.RowIndex, False)
        Dim clickPoint As New Point(cellBounds.X + e.X, cellBounds.Y + e.Y)
        Dim titreOffre = DataGridView2.Rows(e.RowIndex).Cells("titre").Value.ToString()
        Dim idOffre = CInt(DataGridView2.Rows(e.RowIndex).Cells("id_offre").Value)

        If GetModifOffreRect(cellBounds).Contains(clickPoint) Then
            Dim frm As New frmajoutoffre_recrutement(titreOffre)
            frm.ShowDialog()
            ChargerOffres()

        ElseIf GetSuppOffreRect(cellBounds).Contains(clickPoint) Then
            Dim rep = MessageBox.Show("Supprimer l'offre : " & titreOffre & " ?",
                "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Warning)
            If rep = DialogResult.Yes Then
                Try
                    Using conn = ConnexionBD.GetConnection()
                        Dim cmd As New NpgsqlCommand(
                            "DELETE FROM OffreEmploi WHERE id_offre = @id", conn)
                        cmd.Parameters.AddWithValue("@id", idOffre)
                        cmd.ExecuteNonQuery()
                    End Using
                    MessageBox.Show("Offre supprimée ✔", "Succès",
                        MessageBoxButtons.OK, MessageBoxIcon.Information)
                    ChargerOffres()
                Catch ex As Exception
                    MessageBox.Show("Erreur suppression : " & ex.Message,
                        "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error)
                End Try
            End If
        End If
    End Sub

    ' ============================================================
    ' CURSEUR HAND — OFFRES
    ' ============================================================
    Private Sub DataGridView2_CellMouseEnter(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridView2.CellMouseEnter
        If e.RowIndex >= 0 Then DataGridView2.Cursor = Cursors.Hand
    End Sub
    Private Sub DataGridView2_CellMouseLeave(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridView2.CellMouseLeave
        DataGridView2.Cursor = Cursors.Default
    End Sub

    ' ============================================================
    ' ONGLET 3 — ENTRETIENS
    ' ============================================================
    Private Sub ChargerEntretiens()
        Try
            Using conn = ConnexionBD.GetConnection()
                Dim da As New NpgsqlDataAdapter(
                    "SELECT id_candidat, nom || ' ' || prenom AS nom_complet
                     FROM Candidat WHERE statut NOT IN ('Retenu','Refusé') ORDER BY nom", conn)
                Dim dt As New DataTable()
                da.Fill(dt)
                CmbCandidatEntretien.DataSource = dt
                CmbCandidatEntretien.DisplayMember = "nom_complet"
                CmbCandidatEntretien.ValueMember = "id_candidat"
            End Using
        Catch ex As Exception
            MessageBox.Show("Erreur entretiens : " & ex.Message)
        End Try
    End Sub

    Private Sub BtnPlanifier_Click(sender As Object, e As EventArgs) Handles BtnPlanifier.Click
        If CmbCandidatEntretien.SelectedValue Is Nothing Then
            MessageBox.Show("Sélectionnez un candidat.", "Champ requis",
                MessageBoxButtons.OK, MessageBoxIcon.Warning) : Exit Sub
        End If
        If DateEntretien.Value.Date < DateTime.Now.Date Then
            MessageBox.Show("Date invalide.", "Erreur",
                MessageBoxButtons.OK, MessageBoxIcon.Warning) : Exit Sub
        End If
        Try
            Dim dateHeure As DateTime = DateEntretien.Value.Date.Add(HeureEntretien.Value.TimeOfDay)
            Dim idCandidat = CInt(CmbCandidatEntretien.SelectedValue)
            Using conn = ConnexionBD.GetConnection()
                Dim cmd As New NpgsqlCommand(
                    "UPDATE Candidat SET date_entretien=@d, statut='Entretien', commentaire_rh=@c
                     WHERE id_candidat=@id", conn)
                cmd.Parameters.AddWithValue("@d", dateHeure)
                cmd.Parameters.AddWithValue("@c",
                    If(TxtCompteRendu.Text.Trim() = "", DBNull.Value, TxtCompteRendu.Text.Trim()))
                cmd.Parameters.AddWithValue("@id", idCandidat)
                cmd.ExecuteNonQuery()
            End Using
            MessageBox.Show("✔ Entretien planifié !" & vbCrLf &
                            "Candidat : " & CmbCandidatEntretien.Text & vbCrLf &
                            "Date : " & dateHeure.ToString("dd/MM/yyyy à HH:mm") & vbCrLf &
                            "Lieu : " & TxtLieu.Text,
                "Planification réussie", MessageBoxButtons.OK, MessageBoxIcon.Information)
            ChargerCandidats() : ChargerEntretiens() : ResetFormulaireEntretien()
        Catch ex As Exception
            MessageBox.Show("Erreur : " & ex.Message)
        End Try
    End Sub

    Private Sub BtnValiderRecrutement_Click(sender As Object, e As EventArgs) Handles BtnValiderRecrutement.Click
        If CmbCandidatEntretien.SelectedValue Is Nothing Then
            MessageBox.Show("Sélectionnez un candidat.", "Champ requis",
                MessageBoxButtons.OK, MessageBoxIcon.Warning) : Exit Sub
        End If
        Dim idCandidat = CInt(CmbCandidatEntretien.SelectedValue)
        If MessageBox.Show("Valider le recrutement de " & CmbCandidatEntretien.Text & " ?",
            "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
            ChangerStatutCandidat(idCandidat, "Retenu")
            MessageBox.Show("✔ " & CmbCandidatEntretien.Text & " est Retenu !",
                "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information)
            ChargerCandidats() : ChargerEntretiens() : ResetFormulaireEntretien()
        End If
    End Sub

    Private Sub BtnRejeter_Click(sender As Object, e As EventArgs) Handles BtnRejeter.Click
        If CmbCandidatEntretien.SelectedValue Is Nothing Then
            MessageBox.Show("Sélectionnez un candidat.", "Champ requis",
                MessageBoxButtons.OK, MessageBoxIcon.Warning) : Exit Sub
        End If
        Dim idCandidat = CInt(CmbCandidatEntretien.SelectedValue)
        If MessageBox.Show("Rejeter la candidature de " & CmbCandidatEntretien.Text & " ?",
            "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) = DialogResult.Yes Then
            ChangerStatutCandidat(idCandidat, "Refusé")
            MessageBox.Show("✖ Candidature refusée.", "OK",
                MessageBoxButtons.OK, MessageBoxIcon.Information)
            ChargerCandidats() : ChargerEntretiens() : ResetFormulaireEntretien()
        End If
    End Sub

    Private Sub ResetFormulaireEntretien()
        If CmbCandidatEntretien.Items.Count > 0 Then CmbCandidatEntretien.SelectedIndex = 0
        DateEntretien.Value = DateTime.Now
        HeureEntretien.Value = DateTime.Now
        TxtLieu.Text = "Bureau RH – BIOSPHERE Sfax"
        TxtCompteRendu.Clear()
    End Sub

    Private Sub ChangerStatutCandidat(idCandidat As Integer, nouveauStatut As String)
        Try
            Using conn = ConnexionBD.GetConnection()
                Dim cmd As New NpgsqlCommand(
                    "UPDATE Candidat SET statut=@s WHERE id_candidat=@id", conn)
                cmd.Parameters.AddWithValue("@s", nouveauStatut)
                cmd.Parameters.AddWithValue("@id", idCandidat)
                cmd.ExecuteNonQuery()
            End Using
        Catch ex As Exception
            MessageBox.Show("Erreur : " & ex.Message)
        End Try
    End Sub

    ' ============================================================
    ' BOUTONS
    ' ============================================================
    Private Sub Button6_Click(sender As Object, e As EventArgs) Handles Button6.Click
        Dim frm As New FrmNouveauCandidat()
        frm.ShowDialog()
        ChargerCandidats()
        ChargerEntretiens()
    End Sub

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        Dim frm As New frmajoutoffre_recrutement()
        frm.ShowDialog()
        ChargerOffres()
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
        ' Déjà sur Recrutement
    End Sub
    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        Dim frm As New FrmPaie() : frm.Show() : Me.Hide()
    End Sub
    Private Sub Button13_Click(sender As Object, e As EventArgs) Handles Button13.Click
        Dim frm As New Frmpointage() : frm.Show() : Me.Hide()
    End Sub
    Private Sub Button9_Click(sender As Object, e As EventArgs) Handles Button9.Click
        Dim frm As New FrmFormation() : frm.Show() : Me.Hide()
    End Sub
    Private Sub Button12_Click(sender As Object, e As EventArgs) Handles Button12.Click
        Dim frm As New FrmCommunication() : frm.Show() : Me.Hide()
    End Sub
    Private Sub Button5_Click(sender As Object, e As EventArgs) Handles Button5.Click
        Dim rep = MessageBox.Show("Voulez-vous vous déconnecter ?", "Déconnexion",
            MessageBoxButtons.YesNo, MessageBoxIcon.Question)
        If rep = DialogResult.Yes Then
            Dim frm As New FrmLogin() : frm.Show() : Me.Close()
        End If
    End Sub

    Private Sub Button8_Click(sender As Object, e As EventArgs) Handles Button8.Click
        Dim frm As New FrmCalendrier() : frm.Show() : Me.Hide()
    End Sub
End Class