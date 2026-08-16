Imports System.Drawing
Imports Npgsql

Public Class Frmpointage

    Private ReadOnly clrHeader As Color = Color.FromArgb(248, 250, 252)
    Private ReadOnly clrText As Color = Color.FromArgb(51, 65, 85)
    Private ReadOnly clrBorder As Color = Color.FromArgb(226, 232, 240)
    Private ReadOnly clrSelect As Color = Color.FromArgb(241, 245, 249)

    ' ============================
    ' LOAD
    ' ============================
    Private Sub Frmpointage_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.BackColor = Color.FromArgb(248, 250, 252)
        ChargerPointageJour()
        StylerDGV()
        ChargerEmployesComboBox()
    End Sub

    ' ============================================================
    ' ONGLET 1 — POINTAGE DU JOUR
    ' ============================================================
    Private Sub ChargerPointageJour()
        Try
            Using conn = ConnexionBD.GetConnection()
                Dim query = "
                    SELECT
                        p.id_pointage,
                        e.matricule,
                        u.nom || ' ' || u.prenom         AS employe,
                        e.poste,
                        e.departement,
                        TO_CHAR(p.heure_entree,'HH24:MI') AS heure_entree,
                        TO_CHAR(p.heure_sortie,'HH24:MI') AS heure_sortie,
                        p.heures_travaillees,
                        CASE WHEN p.retard THEN 'Oui' ELSE 'Non' END AS retard
                    FROM Pointage p
                    JOIN Employe e ON p.id_employe = e.id_employe
                    JOIN Utilisateur u ON e.id_utilisateur = u.id_utilisateur
                    WHERE p.date_jour = CURRENT_DATE
                    ORDER BY p.heure_entree"

                Dim da As New NpgsqlDataAdapter(query, conn)
                Dim dt As New DataTable()
                da.Fill(dt)
                DataGridView1.DataSource = dt

                If DataGridView1.Columns.Contains("id_pointage") Then
                    DataGridView1.Columns("id_pointage").Visible = False
                End If

                Label5.Text = "Pointage du " & DateTime.Now.ToString("dddd dd MMMM yyyy") &
                              " — " & dt.Rows.Count & " employé(s) pointé(s)"
            End Using
        Catch ex As Exception
            MessageBox.Show("Erreur pointage : " & ex.Message)
        End Try
    End Sub

    Private Sub ChargerPointageDate(dateChoisie As Date)
        Try
            Using conn = ConnexionBD.GetConnection()
                Dim query = "
                    SELECT
                        p.id_pointage,
                        e.matricule,
                        u.nom || ' ' || u.prenom         AS employe,
                        e.poste,
                        e.departement,
                        TO_CHAR(p.heure_entree,'HH24:MI') AS heure_entree,
                        TO_CHAR(p.heure_sortie,'HH24:MI') AS heure_sortie,
                        p.heures_travaillees,
                        CASE WHEN p.retard THEN 'Oui' ELSE 'Non' END AS retard
                    FROM Pointage p
                    JOIN Employe e ON p.id_employe = e.id_employe
                    JOIN Utilisateur u ON e.id_utilisateur = u.id_utilisateur
                    WHERE p.date_jour = @date
                    ORDER BY p.heure_entree"

                Dim da As New NpgsqlDataAdapter(query, conn)
                da.SelectCommand.Parameters.AddWithValue("@date", dateChoisie.Date)
                Dim dt As New DataTable()
                da.Fill(dt)
                DataGridView1.DataSource = dt

                If DataGridView1.Columns.Contains("id_pointage") Then
                    DataGridView1.Columns("id_pointage").Visible = False
                End If

                Label5.Text = "Pointage du " & dateChoisie.ToString("dddd dd MMMM yyyy") &
                              " — " & dt.Rows.Count & " employé(s)"
            End Using
        Catch ex As Exception
            MessageBox.Show("Erreur pointage : " & ex.Message)
        End Try
    End Sub

    Private Sub DtpDate_ValueChanged(sender As Object, e As EventArgs) Handles DtpDate.ValueChanged
        ChargerPointageDate(DtpDate.Value)
        StylerDGV()
    End Sub

    ' ============================================================
    ' BOUTON — Générer rapport journalier
    ' ============================================================
    Private Sub BtnGenererRapport_Click(sender As Object, e As EventArgs) Handles BtnGenererRapport.Click
        Try
            Using conn = ConnexionBD.GetConnection()
                Dim cmd1 As New NpgsqlCommand(
                    "SELECT COUNT(*) FROM Pointage WHERE date_jour = CURRENT_DATE", conn)
                Dim total = CInt(cmd1.ExecuteScalar())

                Dim cmd2 As New NpgsqlCommand(
                    "SELECT COUNT(*) FROM Pointage WHERE date_jour = CURRENT_DATE AND retard = TRUE", conn)
                Dim retards = CInt(cmd2.ExecuteScalar())

                Dim cmd3 As New NpgsqlCommand(
                    "SELECT COALESCE(AVG(heures_travaillees),0) FROM Pointage WHERE date_jour = CURRENT_DATE", conn)
                Dim moyenneH = CDbl(cmd3.ExecuteScalar())

                Dim cmd4 As New NpgsqlCommand(
                    "SELECT COUNT(*) FROM Employe WHERE statut = 'Actif'", conn)
                Dim totalEmp = CInt(cmd4.ExecuteScalar())

                MessageBox.Show(
                    "📊 Rapport journalier — " & DateTime.Now.ToString("dd/MM/yyyy") & vbCrLf & vbCrLf &
                    "👥 Employés actifs      : " & totalEmp & vbCrLf &
                    "✅ Présents aujourd'hui : " & total & vbCrLf &
                    "❌ Absents              : " & (totalEmp - total) & vbCrLf &
                    "⚠️ En retard            : " & retards & vbCrLf &
                    "⏱️ Moyenne heures/jour  : " & moyenneH.ToString("N2") & " h",
                    "Rapport journalier",
                    MessageBoxButtons.OK, MessageBoxIcon.Information)
            End Using
        Catch ex As Exception
            MessageBox.Show("Erreur rapport : " & ex.Message)
        End Try
    End Sub

    ' ============================================================
    ' BOUTON — Exporter
    ' ============================================================
    Private Sub BtnExporter_Click(sender As Object, e As EventArgs) Handles BtnExporter.Click
        If DataGridView1.Rows.Count = 0 Then
            MessageBox.Show("Aucune donnée à exporter.", "Export vide",
                MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        Dim save As New SaveFileDialog
        save.Filter = "CSV (*.csv)|*.csv"
        save.FileName = "Pointage_" & Date.Now.ToString("yyyyMMdd") & ".csv"

        If save.ShowDialog = DialogResult.OK Then
            Try
                Dim sb As New System.Text.StringBuilder
                Dim headers As New List(Of String)
                For Each col As DataGridViewColumn In DataGridView1.Columns
                    If col.Visible Then headers.Add(col.HeaderText)
                Next
                sb.AppendLine(String.Join(";", headers))

                For Each row As DataGridViewRow In DataGridView1.Rows
                    Dim vals As New List(Of String)
                    For Each col As DataGridViewColumn In DataGridView1.Columns
                        If col.Visible Then
                            vals.Add(row.Cells(col.Index).Value?.ToString.Replace(";", ","))
                        End If
                    Next
                    sb.AppendLine(String.Join(";", vals))
                Next

                IO.File.WriteAllText(save.FileName, sb.ToString, System.Text.Encoding.UTF8)
                MessageBox.Show("✔ Exporté : " & save.FileName, "Succès",
                    MessageBoxButtons.OK, MessageBoxIcon.Information)
            Catch ex As Exception
                MessageBox.Show("Erreur export : " & ex.Message)
            End Try
        End If
    End Sub

    ' ============================================================
    ' ONGLET 2 — RAPPORT MENSUEL
    ' ============================================================
    Private Sub ChargerEmployesComboBox()
        Try
            Using conn = ConnexionBD.GetConnection()
                Dim query = "
                    SELECT e.id_employe,
                           u.nom || ' ' || u.prenom || ' (' || e.matricule || ')' AS nom_complet
                    FROM Employe e
                    JOIN Utilisateur u ON e.id_utilisateur = u.id_utilisateur
                    WHERE e.statut = 'Actif'
                    ORDER BY u.nom"

                Dim da As New NpgsqlDataAdapter(query, conn)
                Dim dt As New DataTable()
                da.Fill(dt)

                Dim rowTous = dt.NewRow()
                rowTous("id_employe") = 0
                rowTous("nom_complet") = "Tous les employés"
                dt.Rows.InsertAt(rowTous, 0)

                CmbEmploye.DataSource = dt
                CmbEmploye.DisplayMember = "nom_complet"
                CmbEmploye.ValueMember = "id_employe"
            End Using
        Catch ex As Exception
            MessageBox.Show("Erreur employés : " & ex.Message)
        End Try
    End Sub

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        Try
            Dim mois = DtpMoisAnnee.Value.Month
            Dim annee = DtpMoisAnnee.Value.Year
            Dim idEmploye = CInt(CmbEmploye.SelectedValue)

            Using conn = ConnexionBD.GetConnection()
                Dim whereEmp = If(idEmploye = 0, "", " AND p.id_employe = " & idEmploye)

                ' Jours ouvrés
                Dim cmd1 As New NpgsqlCommand(
                    "SELECT COUNT(DISTINCT date_jour) FROM Pointage p
                     WHERE EXTRACT(MONTH FROM date_jour)=" & mois &
                    " AND EXTRACT(YEAR FROM date_jour)=" & annee & whereEmp, conn)
                LblJoursOuvres.Text = CInt(cmd1.ExecuteScalar()).ToString()

                ' Total employés actifs
                Dim cmd2 As New NpgsqlCommand(
                    "SELECT COUNT(*) FROM Employe WHERE statut='Actif'", conn)
                Dim totalEmp = CInt(cmd2.ExecuteScalar())

                ' Présents ce mois
                Dim cmd3 As New NpgsqlCommand(
                    "SELECT COUNT(DISTINCT id_employe) FROM Pointage p
                     WHERE EXTRACT(MONTH FROM date_jour)=" & mois &
                    " AND EXTRACT(YEAR FROM date_jour)=" & annee & whereEmp, conn)
                Dim presents = CInt(cmd3.ExecuteScalar())
                LblAbsences.Text = (totalEmp - presents).ToString()

                ' Heures sup
                Dim cmd4 As New NpgsqlCommand(
                    "SELECT COALESCE(SUM(heures_travaillees) - (COUNT(*) * 8), 0)
                     FROM Pointage p
                     WHERE EXTRACT(MONTH FROM date_jour)=" & mois &
                    " AND EXTRACT(YEAR FROM date_jour)=" & annee & whereEmp, conn)
                LblHeuresSup.Text = Math.Max(0, CDbl(cmd4.ExecuteScalar())).ToString("N1")

                ' Retards
                Dim cmd5 As New NpgsqlCommand(
                    "SELECT COUNT(*) FROM Pointage p WHERE retard=TRUE
                     AND EXTRACT(MONTH FROM date_jour)=" & mois &
                    " AND EXTRACT(YEAR FROM date_jour)=" & annee & whereEmp, conn)
                LblRetards.Text = CInt(cmd5.ExecuteScalar()).ToString()

            End Using

        Catch ex As Exception
            MessageBox.Show("Erreur rapport mensuel : " & ex.Message)
        End Try
    End Sub

    ' ============================================================
    ' STYLE DGV
    ' ============================================================
    Private Sub StylerDGV()
        With DataGridView1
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

        With DataGridView1.ColumnHeadersDefaultCellStyle
            .BackColor = clrHeader
            .ForeColor = clrText
            .Font = New Font("Segoe UI", 10, FontStyle.Bold)
        End With

        With DataGridView1.DefaultCellStyle
            .BackColor = Color.White
            .ForeColor = clrText
            .SelectionBackColor = clrSelect
            .SelectionForeColor = clrText
            .Font = New Font("Segoe UI", 9.5F)
        End With

        DataGridView1.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(249, 250, 251)
    End Sub

    ' ============================================================
    ' PAINTING — BADGE RETARD
    ' ============================================================
    Private Sub DataGridView1_CellPainting(sender As Object, e As DataGridViewCellPaintingEventArgs) Handles DataGridView1.CellPainting
        If e.RowIndex < 0 Then Exit Sub
        If DataGridView1.Columns(e.ColumnIndex).Name <> "retard" Then Exit Sub

        e.PaintBackground(e.ClipBounds, True)
        Dim txt = e.Value?.ToString()
        If txt Is Nothing Then Exit Sub

        Dim bg As Color = If(txt = "Oui",
            Color.FromArgb(254, 202, 202),
            Color.FromArgb(187, 247, 208))

        Dim rectH = 24
        Dim rectY = e.CellBounds.Y + (e.CellBounds.Height - rectH) \ 2
        Dim rect As New Rectangle(e.CellBounds.X + 8, rectY,
                                  e.CellBounds.Width - 16, rectH)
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
        ' Déjà sur Pointage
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

    Private Sub Label12_Click(sender As Object, e As EventArgs) Handles Label12.Click
    End Sub

    Private Sub Button6_Click(sender As Object, e As EventArgs) Handles Button6.Click
        Try
            ' Vérifier que le rapport a été généré
            If LblJoursOuvres.Text = "0" AndAlso LblAbsences.Text = "0" Then
                MessageBox.Show("Veuillez d'abord générer le rapport.", "Rapport vide",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Exit Sub
            End If

            Dim mois = DtpMoisAnnee.Value.ToString("MMMM yyyy")
            Dim employe = CmbEmploye.Text

            ' ===== CRÉER LE DOCUMENT D'IMPRESSION =====
            Dim pd As New System.Drawing.Printing.PrintDocument()

            AddHandler pd.PrintPage, Sub(s As Object, ev As System.Drawing.Printing.PrintPageEventArgs)
                                         Dim g = ev.Graphics
                                         Dim y = 40
                                         Dim margin = 60

                                         ' ===== EN-TÊTE =====
                                         g.DrawString("BIOSPHÈRE RH", New Font("Segoe UI", 18, FontStyle.Bold),
                                             Brushes.Navy, margin, y)
                                         y += 30
                                         g.DrawString("Rapport de Pointage Mensuel",
                                             New Font("Segoe UI", 13, FontStyle.Regular),
                                             Brushes.Gray, margin, y)
                                         y += 25
                                         g.DrawString("Période : " & mois & "   |   Employé : " & employe,
                                             New Font("Segoe UI", 10), Brushes.Black, margin, y)
                                         y += 15

                                         ' Ligne séparatrice
                                         g.DrawLine(Pens.Navy, margin, y, ev.PageBounds.Width - margin, y)
                                         y += 25

                                         ' ===== KPI =====
                                         Dim kpis As New List(Of (label As String, valeur As String, couleur As Color)) From {
                                             ("Jours ouvrés", LblJoursOuvres.Text, Color.FromArgb(34, 197, 94)),
                                             ("Absences", LblAbsences.Text, Color.FromArgb(239, 68, 68)),
                                             ("Heures sup. total", LblHeuresSup.Text, Color.FromArgb(251, 146, 60)),
                                             ("Retards", LblRetards.Text, Color.FromArgb(99, 102, 241))
                                         }

                                         Dim boxW = 140 : Dim boxH = 70 : Dim gap = 20
                                         Dim startX = margin

                                         For Each kpi In kpis
                                             ' Fond coloré
                                             Using br As New SolidBrush(Color.FromArgb(30, kpi.couleur))
                                                 g.FillRectangle(br, New Rectangle(startX, y, boxW, boxH))
                                             End Using
                                             ' Bordure
                                             Using pen As New Pen(kpi.couleur, 2)
                                                 g.DrawRectangle(pen, New Rectangle(startX, y, boxW, boxH))
                                             End Using
                                             ' Valeur
                                             g.DrawString(kpi.valeur,
                                                 New Font("Segoe UI", 22, FontStyle.Bold),
                                                 New SolidBrush(kpi.couleur),
                                                 New RectangleF(startX, y + 8, boxW, 35),
                                                 New StringFormat With {.Alignment = StringAlignment.Center})
                                             ' Label
                                             g.DrawString(kpi.label,
                                                 New Font("Segoe UI", 8),
                                                 Brushes.Black,
                                                 New RectangleF(startX, y + 45, boxW, 20),
                                                 New StringFormat With {.Alignment = StringAlignment.Center})

                                             startX += boxW + gap
                                         Next
                                         y += boxH + 30

                                         ' ===== LIGNE SÉPARATRICE =====
                                         g.DrawLine(Pens.LightGray, margin, y, ev.PageBounds.Width - margin, y)
                                         y += 20

                                         ' ===== DÉTAILS PAR EMPLOYÉ =====
                                         g.DrawString("Détail par employé :",
                                             New Font("Segoe UI", 11, FontStyle.Bold),
                                             Brushes.Navy, margin, y)
                                         y += 25

                                         Try
                                             Using conn = ConnexionBD.GetConnection()
                                                 Dim moisNum = DtpMoisAnnee.Value.Month
                                                 Dim anneeNum = DtpMoisAnnee.Value.Year
                                                 Dim idEmp = CInt(CmbEmploye.SelectedValue)
                                                 Dim whereEmp = If(idEmp = 0, "", " AND p.id_employe = " & idEmp)

                                                 Dim query = "
                        SELECT
                            u.nom || ' ' || u.prenom AS employe,
                            COUNT(p.id_pointage)     AS jours,
                            COALESCE(SUM(p.heures_travaillees),0) AS total_h,
                            COUNT(CASE WHEN p.retard THEN 1 END) AS retards
                        FROM Employe e
                        JOIN Utilisateur u ON e.id_utilisateur = u.id_utilisateur
                        LEFT JOIN Pointage p ON p.id_employe = e.id_employe
                            AND EXTRACT(MONTH FROM p.date_jour)=" & moisNum &
                                                     " AND EXTRACT(YEAR FROM p.date_jour)=" & anneeNum & whereEmp &
                                                     " WHERE e.statut='Actif'
                        GROUP BY u.nom, u.prenom
                        ORDER BY u.nom"

                                                 Dim da As New NpgsqlDataAdapter(query, conn)
                                                 Dim dt As New DataTable()
                                                 da.Fill(dt)

                                                 ' En-têtes tableau
                                                 Dim cols = {"Employé", "Jours travaillés", "Total heures", "Retards"}
                                                 Dim colWidths = {200, 120, 120, 80}
                                                 Dim cx = margin

                                                 ' Fond header
                                                 Using br As New SolidBrush(Color.FromArgb(26, 42, 74))
                                                     g.FillRectangle(br, New Rectangle(margin, y, 560, 25))
                                                 End Using

                                                 For i = 0 To cols.Length - 1
                                                     g.DrawString(cols(i), New Font("Segoe UI", 9, FontStyle.Bold),
                                                         Brushes.White, New RectangleF(cx + 4, y + 4, colWidths(i), 20))
                                                     cx += colWidths(i)
                                                 Next
                                                 y += 25

                                                 ' Lignes données
                                                 Dim rowIndex = 0
                                                 For Each row As DataRow In dt.Rows
                                                     If y > ev.PageBounds.Height - 80 Then Exit For

                                                     ' Fond alterné
                                                     If rowIndex Mod 2 = 0 Then
                                                         Using br As New SolidBrush(Color.FromArgb(248, 251, 255))
                                                             g.FillRectangle(br, New Rectangle(margin, y, 560, 22))
                                                         End Using
                                                     End If

                                                     cx = margin
                                                     Dim vals = {
                                                         row("employe").ToString(),
                                                         row("jours").ToString(),
                                                         String.Format("{0:N1} h", CDbl(row("total_h"))),
                                                         row("retards").ToString()
                                                     }
                                                     For i = 0 To vals.Length - 1
                                                         g.DrawString(vals(i), New Font("Segoe UI", 9),
                                                             Brushes.Black, New RectangleF(cx + 4, y + 3, colWidths(i), 20))
                                                         cx += colWidths(i)
                                                     Next

                                                     ' Bordure ligne
                                                     g.DrawLine(Pens.LightGray, margin, y + 22, margin + 560, y + 22)
                                                     y += 22
                                                     rowIndex += 1
                                                 Next
                                             End Using
                                         Catch ex As Exception
                                             g.DrawString("Erreur chargement données : " & ex.Message,
                                                 New Font("Segoe UI", 9), Brushes.Red, margin, y)
                                         End Try

                                         y += 20

                                         ' ===== PIED DE PAGE =====
                                         Dim footerY = ev.PageBounds.Height - 50
                                         g.DrawLine(Pens.LightGray, margin, footerY, ev.PageBounds.Width - margin, footerY)
                                         g.DrawString("BIOSPHÈRE RH — Rapport généré le " & DateTime.Now.ToString("dd/MM/yyyy à HH:mm"),
                                             New Font("Segoe UI", 8), Brushes.Gray,
                                             New RectangleF(margin, footerY + 5, ev.PageBounds.Width - margin * 2, 20),
                                             New StringFormat With {.Alignment = StringAlignment.Center})
                                     End Sub

            ' ===== APERÇU AVANT IMPRESSION =====
            Dim preview As New System.Windows.Forms.PrintPreviewDialog()
            preview.Document = pd
            preview.WindowState = FormWindowState.Maximized
            preview.ShowDialog()

        Catch ex As Exception
            MessageBox.Show("Erreur impression : " & ex.Message, "Erreur",
                MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub TabPage2_Click(sender As Object, e As EventArgs) Handles TabPage2.Click

    End Sub

    Private Sub Button8_Click(sender As Object, e As EventArgs) Handles Button8.Click
        Dim frm As New FrmCalendrier() : frm.Show() : Me.Hide()
    End Sub
End Class