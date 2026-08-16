Imports Npgsql
Imports System.Drawing

Public Class FrmEmployes

    Private ReadOnly clrNavy As Color = Color.FromArgb(26, 42, 74)
    Private ReadOnly clrAccent As Color = Color.FromArgb(74, 123, 200)
    Private ReadOnly clrBgLight As Color = Color.FromArgb(234, 242, 251)
    Private ReadOnly clrPanelBorder As Color = Color.FromArgb(200, 216, 240)
    Private ReadOnly clrText As Color = Color.FromArgb(26, 42, 74)

    Private ReadOnly clrActiveBg As Color = Color.FromArgb(212, 237, 218)
    Private ReadOnly clrActiveFg As Color = Color.FromArgb(21, 87, 36)
    Private ReadOnly clrInactiveBg As Color = Color.FromArgb(248, 215, 218)
    Private ReadOnly clrInactiveFg As Color = Color.FromArgb(114, 28, 36)
    Private ReadOnly clrEssaiBg As Color = Color.FromArgb(255, 243, 205)
    Private ReadOnly clrEssaiFg As Color = Color.FromArgb(133, 100, 4)

    Private Sub FrmEmployes_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.BackColor = clrBgLight

        ' ✅ Remplir les ComboBox SANS déclencher les events
        RemoveHandler ComboBox_departement.SelectedIndexChanged, AddressOf ComboBox_departement_SelectedIndexChanged
        RemoveHandler ComboBox_statut.SelectedIndexChanged, AddressOf ComboBox_statut_SelectedIndexChanged

        ComboBox_departement.Items.Clear()
        ComboBox_departement.Items.AddRange({
        "Tous les Département", "Technique", "Commercial",
        "Finance", "Ressources Humaines", "Marketing"})
        ComboBox_departement.SelectedIndex = 0

        ComboBox_statut.Items.Clear()
        ComboBox_statut.Items.AddRange({
        "Tout les status", "Actif", "Inactif", "Essai"})
        ComboBox_statut.SelectedIndex = 0  ' ✅ "Tout les status" = index 0

        AddHandler ComboBox_departement.SelectedIndexChanged, AddressOf ComboBox_departement_SelectedIndexChanged
        AddHandler ComboBox_statut.SelectedIndexChanged, AddressOf ComboBox_statut_SelectedIndexChanged

        ChargerEmployes()
    End Sub

    Private Sub ChargerEmployes()
        Try
            Using conn = ConnexionBD.GetConnection()
                Dim query As String = "SELECT id_employe, matricule, nom || ' ' || prenom AS nom_prenom, poste, departement, date_embauche, statut FROM VueEmployes ORDER BY id_employe"
                Dim da As New NpgsqlDataAdapter(query, conn)
                Dim dt As New DataTable()
                da.Fill(dt)
                DataGridView1.Columns.Clear()
                DataGridView1.DataSource = dt
                StylerDataGridView()
                ConfigurerColonnes()
                AjouterColonnesAction()
            End Using
        Catch ex As Exception
            MessageBox.Show("Erreur : " & ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub StylerDataGridView()
        With DataGridView1
            .EnableHeadersVisualStyles = False
            .BorderStyle = BorderStyle.None
            .CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal
            .BackgroundColor = Color.White
            .GridColor = clrPanelBorder
            .RowHeadersVisible = False
            .AllowUserToAddRows = False
            .AllowUserToDeleteRows = False
            .AllowUserToResizeRows = False
            .AllowUserToResizeColumns = False
            .ReadOnly = False
            .SelectionMode = DataGridViewSelectionMode.FullRowSelect
            .MultiSelect = True
            .AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None
            .RowTemplate.Height = 42
            .ColumnHeadersHeight = 44
            .ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing
            .DefaultCellStyle.WrapMode = DataGridViewTriState.False
        End With

        With DataGridView1.ColumnHeadersDefaultCellStyle
            .BackColor = clrNavy
            .ForeColor = Color.FromArgb(200, 218, 240)
            .Font = New Font("Segoe UI", 9.5F, FontStyle.Bold)
            .Alignment = DataGridViewContentAlignment.MiddleLeft
            .Padding = New Padding(8, 0, 0, 0)
        End With

        With DataGridView1.DefaultCellStyle
            .BackColor = Color.White
            .ForeColor = clrText
            .SelectionBackColor = Color.FromArgb(216, 234, 255)
            .SelectionForeColor = clrText
            .Font = New Font("Segoe UI", 9.5F, FontStyle.Regular)
            .Alignment = DataGridViewContentAlignment.MiddleLeft
            .Padding = New Padding(8, 0, 0, 0)
        End With

        DataGridView1.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 251, 255)
    End Sub

    Private Sub ConfigurerColonnes()
        If DataGridView1.Columns.Contains("id_employe") Then
            DataGridView1.Columns("id_employe").Visible = False
        End If

        Dim defs As New Dictionary(Of String, (header As String, width As Integer))
        defs("matricule") = ("Matricule", 110)
        defs("nom_prenom") = ("Nom & Prénom", 180)
        defs("poste") = ("Poste", 190)
        defs("departement") = ("Département", 150)
        defs("date_embauche") = ("Date Embauche", 120)
        defs("statut") = ("Statut", 100)

        For Each kv In defs
            If DataGridView1.Columns.Contains(kv.Key) Then
                DataGridView1.Columns(kv.Key).HeaderText = kv.Value.header
                DataGridView1.Columns(kv.Key).Width = kv.Value.width
                DataGridView1.Columns(kv.Key).AutoSizeMode = DataGridViewAutoSizeColumnMode.None
            End If
        Next

        If DataGridView1.Columns.Contains("date_embauche") Then
            DataGridView1.Columns("date_embauche").DefaultCellStyle.Format = "dd/MM/yyyy"
        End If
    End Sub

    ' =========================================================
    ' UNE SEULE colonne Actions — dessinée manuellement
    ' =========================================================
    Private Sub AjouterColonnesAction()
        For Each name As String In {"col_checkbox", "col_actions"}
            If DataGridView1.Columns.Contains(name) Then
                DataGridView1.Columns.Remove(name)
            End If
        Next

        ' Checkbox
        Dim colChk As New DataGridViewCheckBoxColumn()
        colChk.Name = "col_checkbox"
        colChk.HeaderText = ""
        colChk.Width = 44
        colChk.AutoSizeMode = DataGridViewAutoSizeColumnMode.None
        colChk.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
        colChk.DefaultCellStyle.BackColor = Color.White
        colChk.DefaultCellStyle.SelectionBackColor = Color.FromArgb(216, 234, 255)
        colChk.HeaderCell.Style.BackColor = clrNavy
        DataGridView1.Columns.Insert(0, colChk)

        ' Une seule colonne Actions large (contient 2 boutons dessinés)
        Dim colAct As New DataGridViewTextBoxColumn()
        colAct.Name = "col_actions"
        colAct.HeaderText = "Actions"
        colAct.Width = 100   ' assez large pour 2 boutons
        colAct.AutoSizeMode = DataGridViewAutoSizeColumnMode.None
        colAct.ReadOnly = True
        colAct.DefaultCellStyle.BackColor = Color.White
        colAct.DefaultCellStyle.SelectionBackColor = Color.White
        colAct.DefaultCellStyle.SelectionForeColor = clrText
        colAct.HeaderCell.Style.BackColor = clrNavy
        colAct.HeaderCell.Style.ForeColor = Color.FromArgb(200, 218, 240)
        colAct.HeaderCell.Style.Font = New Font("Segoe UI", 9.5F, FontStyle.Bold)
        colAct.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleLeft
        colAct.HeaderCell.Style.Padding = New Padding(8, 0, 0, 0)
        DataGridView1.Columns.Add(colAct)
    End Sub

    ' Rectangle bouton Modifier dans une cellule
    Private Function GetEditRect(cellBounds As Rectangle) As Rectangle
        Dim btnH As Integer = 28
        Dim btnW As Integer = 36
        Dim y As Integer = cellBounds.Y + (cellBounds.Height - btnH) \ 2
        Return New Rectangle(cellBounds.X + 8, y, btnW, btnH)
    End Function

    ' Rectangle bouton Supprimer dans une cellule
    Private Function GetDelRect(cellBounds As Rectangle) As Rectangle
        Dim btnH As Integer = 28
        Dim btnW As Integer = 36
        Dim y As Integer = cellBounds.Y + (cellBounds.Height - btnH) \ 2
        Return New Rectangle(cellBounds.X + 54, y, btnW, btnH)
    End Function

    ' =========================================================
    ' DESSIN CUSTOM — badges statut + boutons actions
    ' =========================================================
    Private Sub DataGridView1_CellPainting(sender As Object, e As DataGridViewCellPaintingEventArgs) Handles DataGridView1.CellPainting
        If e.RowIndex < 0 OrElse e.ColumnIndex < 0 Then Exit Sub

        Dim colName As String = DataGridView1.Columns(e.ColumnIndex).Name.ToLower()

        ' ===== BADGE STATUT ARRONDI =====
        If colName = "statut" Then
            If e.Value Is Nothing Then Exit Sub
            e.PaintBackground(e.ClipBounds, True)
            Dim statut As String = e.Value.ToString().Trim()
            Dim bgColor As Color, fgColor As Color
            Select Case statut
                Case "Actif" : bgColor = clrActiveBg : fgColor = clrActiveFg
                Case "Inactif" : bgColor = clrInactiveBg : fgColor = clrInactiveFg
                Case "Essai" : bgColor = clrEssaiBg : fgColor = clrEssaiFg
                Case Else : bgColor = Color.Transparent : fgColor = clrText
            End Select
            Dim fnt As New Font("Segoe UI", 8.5F, FontStyle.Bold)
            Dim sz As SizeF = e.Graphics.MeasureString(statut, fnt)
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
                Dim sf As New StringFormat()
                sf.Alignment = StringAlignment.Center
                sf.LineAlignment = StringAlignment.Center
                e.Graphics.DrawString(statut, fnt, br, New RectangleF(bx, by, badgeW, badgeH), sf)
            End Using
            fnt.Dispose()
            e.Handled = True
            Exit Sub
        End If

        ' ===== BOUTONS ACTIONS (dessinés manuellement) =====
        If colName = "col_actions" Then
            e.PaintBackground(e.ClipBounds, True)
            e.Graphics.SmoothingMode = Drawing2D.SmoothingMode.AntiAlias

            ' Fond blanc forcé sur toute la cellule
            Using br As New SolidBrush(Color.White)
                e.Graphics.FillRectangle(br, e.CellBounds)
            End Using

            Dim btnEdit As Rectangle = GetEditRect(e.CellBounds)
            Dim btnDel As Rectangle = GetDelRect(e.CellBounds)

            ' --- Bouton Modifier (bleu clair) ---
            Using br As New SolidBrush(clrBgLight)
                e.Graphics.FillRectangle(br, btnEdit)
            End Using
            Using pen As New Pen(Color.FromArgb(176, 200, 232), 1)
                e.Graphics.DrawRectangle(pen, btnEdit)
            End Using
            Using br As New SolidBrush(clrNavy)
                Dim fnt As New Font("Segoe UI", 10.0F, FontStyle.Bold)
                Dim sf As New StringFormat() With {
                    .Alignment = StringAlignment.Center,
                    .LineAlignment = StringAlignment.Center
                }
                e.Graphics.DrawString("✏", fnt, br,
                    New RectangleF(btnEdit.X, btnEdit.Y, btnEdit.Width, btnEdit.Height), sf)
                fnt.Dispose()
            End Using

            ' --- Bouton Supprimer (rouge clair) ---
            Using br As New SolidBrush(Color.FromArgb(255, 245, 245))
                e.Graphics.FillRectangle(br, btnDel)
            End Using
            Using pen As New Pen(Color.FromArgb(240, 200, 200), 1)
                e.Graphics.DrawRectangle(pen, btnDel)
            End Using
            Using br As New SolidBrush(Color.FromArgb(192, 57, 43))
                Dim fnt As New Font("Segoe UI", 10.0F, FontStyle.Bold)
                Dim sf As New StringFormat() With {
                    .Alignment = StringAlignment.Center,
                    .LineAlignment = StringAlignment.Center
                }
                e.Graphics.DrawString("🗑", fnt, br,
                    New RectangleF(btnDel.X, btnDel.Y, btnDel.Width, btnDel.Height), sf)
                fnt.Dispose()
            End Using

            e.Handled = True
            Exit Sub
        End If
    End Sub

    ' =========================================================
    ' CLIC — détecter quel bouton selon position souris
    ' =========================================================

    ' ✅ GARDER SEULEMENT CELLE-CI
    Private Sub DataGridView1_CellMouseClick(sender As Object, e As DataGridViewCellMouseEventArgs) Handles DataGridView1.CellMouseClick
        If e.RowIndex < 0 Then Exit Sub
        If DataGridView1.Columns(e.ColumnIndex).Name <> "col_actions" Then Exit Sub

        Dim cellBounds = DataGridView1.GetCellDisplayRectangle(e.ColumnIndex, e.RowIndex, False)
        Dim clickPoint As New Point(cellBounds.X + e.X, cellBounds.Y + e.Y)
        Dim idEmploye = CInt(DataGridView1.Rows(e.RowIndex).Cells("id_employe").Value)
        Dim nomEmploye = DataGridView1.Rows(e.RowIndex).Cells("nom_prenom").Value.ToString()

        If GetEditRect(cellBounds).Contains(clickPoint) Then
            Dim frm As New frm_modif_emp(idEmploye)
            frm.ShowDialog()
            ChargerEmployes()

        ElseIf GetDelRect(cellBounds).Contains(clickPoint) Then
            Dim frm As New frm_supp_emp(idEmploye)
            frm.ShowDialog()
            ChargerEmployes()
        End If
    End Sub
    ' =========================================================
    ' SUPPRIMER EMPLOYÉ
    ' =========================================================
    Private Sub SupprimerEmploye(idEmploye As Integer)
        Try
            Using conn = ConnexionBD.GetConnection()
                conn.Open()
                Dim query As String = "DELETE FROM employe WHERE id_employe = @id"
                Using cmd As New NpgsqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@id", idEmploye)
                    cmd.ExecuteNonQuery()
                End Using
            End Using
            MessageBox.Show("Employé supprimé avec succès.", "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information)
            ChargerEmployes()
        Catch ex As Exception
            MessageBox.Show("Erreur suppression : " & ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub nouvel_Click(sender As Object, e As EventArgs) Handles nouvel.Click
        Dim frm As New frm_ajout_emp()
        frm.ShowDialog()
        ChargerEmployes()
    End Sub

    Private Sub modif_Click(sender As Object, e As EventArgs) Handles modif.Click
        If DataGridView1.SelectedRows.Count = 0 Then
            MessageBox.Show("Sélectionnez un employé.", "Sélection requise",
                MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If
        Dim idEmploye = CInt(DataGridView1.SelectedRows(0).Cells("id_employe").Value)
        Dim frm As New frm_modif_emp(idEmploye)
        frm.ShowDialog()
        ChargerEmployes()
    End Sub

    Private Sub supp_Click(sender As Object, e As EventArgs) Handles supp.Click
        If DataGridView1.SelectedRows.Count = 0 Then
            MessageBox.Show("Sélectionnez un employé.", "Sélection requise",
                MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If
        Dim idEmploye = CInt(DataGridView1.SelectedRows(0).Cells("id_employe").Value)
        Dim frm As New frm_supp_emp(idEmploye)
        frm.ShowDialog()
        ChargerEmployes()
    End Sub

    Private Sub exporter_Click(sender As Object, e As EventArgs) Handles exporter.Click
        If DataGridView1.Rows.Count = 0 Then
            MessageBox.Show("Aucune donnée à exporter.", "Export vide",
                MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        Dim save As New SaveFileDialog()
        save.Filter = "CSV (*.csv)|*.csv"
        save.FileName = "Employes_" & DateTime.Now.ToString("yyyyMMdd") & ".csv"

        If save.ShowDialog() = DialogResult.OK Then
            Try
                Dim sb As New System.Text.StringBuilder()
                sb.AppendLine("Matricule;Nom Prénom;Poste;Département;Date Embauche;Statut")

                For Each row As DataGridViewRow In DataGridView1.Rows
                    Dim matricule = row.Cells("matricule").Value?.ToString()
                    Dim nom = row.Cells("nom_prenom").Value?.ToString()
                    Dim poste = row.Cells("poste").Value?.ToString()
                    Dim dept = row.Cells("departement").Value?.ToString()
                    Dim date_emb = row.Cells("date_embauche").Value?.ToString()
                    Dim statut = row.Cells("statut").Value?.ToString()
                    sb.AppendLine($"{matricule};{nom};{poste};{dept};{date_emb};{statut}")
                Next

                System.IO.File.WriteAllText(save.FileName, sb.ToString(), System.Text.Encoding.UTF8)
                MessageBox.Show("✔ Exporté : " & save.FileName, "Succès",
                    MessageBoxButtons.OK, MessageBoxIcon.Information)
            Catch ex As Exception
                MessageBox.Show("Erreur : " & ex.Message)
            End Try
        End If
    End Sub

    Private Sub ComboBox_departement_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ComboBox_departement.SelectedIndexChanged
        AppliquerFiltres()
    End Sub

    Private Sub ComboBox_statut_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ComboBox_statut.SelectedIndexChanged
        AppliquerFiltres()
    End Sub

    Private Sub AppliquerFiltres()
        Dim dept = ComboBox_departement.SelectedItem?.ToString()
        Dim statut = ComboBox_statut.SelectedItem?.ToString()
        Dim recherche = TxtRecherche.Text.Trim()
        ChargerEmployesFiltres(dept, statut, recherche)
    End Sub

    Private Sub ChargerEmployesFiltres(dept As String, statut As String, Optional recherche As String = "")
        Try
            Using conn = ConnexionBD.GetConnection()
                Dim query = "SELECT id_employe, matricule, nom || ' ' || prenom AS nom_prenom,
                         poste, departement, date_embauche, statut
                         FROM VueEmployes WHERE 1=1"

                If dept <> "" AndAlso dept <> "Tous les Département" Then
                    query &= " AND departement = @dept"
                End If
                If statut <> "" AndAlso statut <> "Tout les status" Then
                    query &= " AND statut = @statut"
                End If
                If recherche <> "" Then
                    query &= " AND (LOWER(nom) LIKE LOWER(@rech)
                                OR LOWER(prenom) LIKE LOWER(@rech)
                                OR LOWER(matricule) LIKE LOWER(@rech)
                                OR LOWER(poste) LIKE LOWER(@rech))"
                End If
                query &= " ORDER BY id_employe"

                Dim cmd As New NpgsqlCommand(query, conn)
                If dept <> "" AndAlso dept <> "Tous les Département" Then
                    cmd.Parameters.AddWithValue("@dept", dept)
                End If
                If statut <> "" AndAlso statut <> "Tout les status" Then
                    cmd.Parameters.AddWithValue("@statut", statut)
                End If
                If recherche <> "" Then
                    cmd.Parameters.AddWithValue("@rech", "%" & recherche & "%")
                End If

                Dim da As New NpgsqlDataAdapter(cmd)
                Dim dt As New DataTable()
                da.Fill(dt)
                DataGridView1.Columns.Clear()
                DataGridView1.DataSource = dt
                StylerDataGridView()
                ConfigurerColonnes()
                AjouterColonnesAction()
            End Using
        Catch ex As Exception
            MessageBox.Show("Erreur : " & ex.Message)
        End Try
    End Sub
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Dim dashboard As New FrmDashboard()
        dashboard.Show()
        Me.Hide()
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Dim dashboard As New FrmEmployes()
        dashboard.Show()
        Me.Hide()
    End Sub

    Private Sub Button10_Click(sender As Object, e As EventArgs) Handles Button10.Click
        Dim dashboard As New FrmConges()
        dashboard.Show()
        Me.Hide()
    End Sub

    Private Sub Button11_Click(sender As Object, e As EventArgs) Handles Button11.Click
        Dim dashboard As New FrmRecrutement()
        dashboard.Show()
        Me.Hide()
    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        Dim dashboard As New FrmPaie()
        dashboard.Show()
        Me.Hide()
    End Sub

    Private Sub Button13_Click(sender As Object, e As EventArgs) Handles Button13.Click
        Dim dashboard As New Frmpointage()
        dashboard.Show()
        Me.Hide()
    End Sub

    Private Sub Button9_Click(sender As Object, e As EventArgs) Handles Button9.Click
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

    Private Sub DataGridView1_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridView1.CellContentClick

    End Sub

    Private Sub TxtRecherche_TextChanged(sender As Object, e As EventArgs) Handles TxtRecherche.TextChanged
        AppliquerFiltres()
    End Sub

    Private Sub Button8_Click(sender As Object, e As EventArgs) Handles Button8.Click
        Dim frm As New FrmCalendrier() : frm.Show() : Me.Hide()
    End Sub
End Class