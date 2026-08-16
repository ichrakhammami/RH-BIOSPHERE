Imports System.Drawing
Imports Npgsql

Public Class FrmPaie

    Private ReadOnly clrHeader As Color = Color.FromArgb(248, 250, 252)
    Private ReadOnly clrText As Color = Color.FromArgb(51, 65, 85)
    Private ReadOnly clrBorder As Color = Color.FromArgb(226, 232, 240)
    Private ReadOnly clrSelect As Color = Color.FromArgb(241, 245, 249)

    ' ============================
    ' LOAD
    ' ============================
    Private Sub FrmPaie_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.BackColor = Color.FromArgb(248, 250, 252)

        ' DateTimePicker — mois/année seulement
        DateTimePicker1.Format = DateTimePickerFormat.Custom
        DateTimePicker1.CustomFormat = "MMMM yyyy"
        DateTimePicker1.ShowUpDown = True

        ChargerFichesPaie()
        StylerDGV(DataGridView1)
        ChargerStatsKPI()
        ChargerEmployesComboBox()

        NumHeuresSup.Value = 0
        NumPrimes.Value = 0
        NumIndemnites.Value = 0
        NumAbsences.Value = 0
    End Sub

    ' ============================================================
    ' KPI
    ' ============================================================
    Private Sub ChargerStatsKPI()
        Dim moisSelectionne As Integer = DateTimePicker1.Value.Month
        Dim anneeSelectionnee As Integer = DateTimePicker1.Value.Year

        Try
            Using conn = ConnexionBD.GetConnection()
                Dim cmd1 As New NpgsqlCommand(
                    "SELECT COALESCE(SUM(salaire_net), 0) FROM FichePaie 
                     WHERE mois = @mois AND annee = @annee", conn)
                cmd1.Parameters.AddWithValue("@mois", moisSelectionne)
                cmd1.Parameters.AddWithValue("@annee", anneeSelectionnee)
                LblMasseSalariale.Text = CDbl(cmd1.ExecuteScalar()).ToString("N3") & " DT"

                Dim cmd2 As New NpgsqlCommand(
                    "SELECT COUNT(*) FROM FichePaie 
                     WHERE mois = @mois AND annee = @annee", conn)
                cmd2.Parameters.AddWithValue("@mois", moisSelectionne)
                cmd2.Parameters.AddWithValue("@annee", anneeSelectionnee)
                LblFichesGenerees.Text = cmd2.ExecuteScalar().ToString()

                Dim cmd3 As New NpgsqlCommand(
                    "SELECT COALESCE(SUM(deductions_cnss + deductions_irpp), 0) FROM FichePaie 
                     WHERE mois = @mois AND annee = @annee", conn)
                cmd3.Parameters.AddWithValue("@mois", moisSelectionne)
                cmd3.Parameters.AddWithValue("@annee", anneeSelectionnee)
                LblTotalRetenues.Text = CDbl(cmd3.ExecuteScalar()).ToString("N3") & " DT"

            End Using
        Catch ex As Exception
            MessageBox.Show("Erreur KPI : " & ex.Message)
        End Try
    End Sub

    ' ============================================================
    ' ONGLET 1 — LISTE FICHES
    ' ============================================================
    Private Sub ChargerFichesPaie()
        Dim moisSelectionne As Integer = DateTimePicker1.Value.Month
        Dim anneeSelectionnee As Integer = DateTimePicker1.Value.Year

        Try
            Using conn = ConnexionBD.GetConnection()
                Dim query = "
                    SELECT 
                        f.id_fiche_paie,
                        e.matricule,
                        u.nom || ' ' || u.prenom AS employe,
                        e.poste,
                        f.mois || '/' || f.annee AS periode,
                        f.salaire_base,
                        f.salaire_brut,
                        f.deductions_cnss AS cnss,
                        f.deductions_irpp AS irpp,
                        f.salaire_net,
                        TO_CHAR(f.date_generation,'DD/MM/YYYY') AS date_gen
                    FROM FichePaie f
                    JOIN Employe e ON f.id_employe = e.id_employe
                    JOIN Utilisateur u ON e.id_utilisateur = u.id_utilisateur
                    WHERE f.mois = @mois AND f.annee = @annee
                    ORDER BY f.date_generation DESC"

                Dim cmd As New NpgsqlCommand(query, conn)
                cmd.Parameters.AddWithValue("@mois", moisSelectionne)
                cmd.Parameters.AddWithValue("@annee", anneeSelectionnee)

                Dim da As New NpgsqlDataAdapter(cmd)
                Dim dt As New DataTable()
                da.Fill(dt)
                DataGridView1.DataSource = dt

                If DataGridView1.Columns.Contains("id_fiche_paie") Then
                    DataGridView1.Columns("id_fiche_paie").Visible = False
                End If

                Label8.Text = "Mois " & DateTimePicker1.Value.ToString("MMMM yyyy") &
                              " — " & dt.Rows.Count & " fiche(s)"
            End Using
        Catch ex As Exception
            MessageBox.Show("Erreur fiches : " & ex.Message)
        End Try
    End Sub

    ' ============================================================
    ' DATETIMEPICKER — Changement mois
    ' ============================================================
    Private Sub DateTimePicker1_ValueChanged(sender As Object, e As EventArgs) Handles DateTimePicker1.ValueChanged
        ChargerFichesPaie()
        ChargerStatsKPI()
        StylerDGV(DataGridView1)
    End Sub

    ' ============================================================
    ' ONGLET 2 — COMBOBOX EMPLOYÉS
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
                CmbEmploye.DataSource = dt
                CmbEmploye.DisplayMember = "nom_complet"
                CmbEmploye.ValueMember = "id_employe"
            End Using
        Catch ex As Exception
            MessageBox.Show("Erreur employés : " & ex.Message)
        End Try
    End Sub

    ' ============================================================
    ' CALCUL AUTO
    ' ============================================================
    Private Sub CmbEmploye_SelectedIndexChanged(sender As Object, e As EventArgs) Handles CmbEmploye.SelectedIndexChanged
        CalculerSalaire()
    End Sub
    Private Sub NumHeuresSup_ValueChanged(sender As Object, e As EventArgs) Handles NumHeuresSup.ValueChanged
        CalculerSalaire()
    End Sub
    Private Sub NumPrimes_ValueChanged(sender As Object, e As EventArgs) Handles NumPrimes.ValueChanged
        CalculerSalaire()
    End Sub
    Private Sub NumIndemnites_ValueChanged(sender As Object, e As EventArgs) Handles NumIndemnites.ValueChanged
        CalculerSalaire()
    End Sub
    Private Sub NumAbsences_ValueChanged(sender As Object, e As EventArgs) Handles NumAbsences.ValueChanged
        CalculerSalaire()
    End Sub

    Private Sub CalculerSalaire()
        If CmbEmploye.SelectedItem Is Nothing Then Exit Sub

        Try
            Dim row = CType(CmbEmploye.SelectedItem, DataRowView)
            Dim idEmploye = CInt(row("id_employe"))

            Dim inv = System.Globalization.CultureInfo.InvariantCulture
            Dim sql = String.Format(inv,
                "SELECT * FROM sp_CalculerSalaire({0}, {1}, {2}, {3}, {4}, {5})",
                idEmploye,
                DateTimePicker1.Value.Month,
                DateTimePicker1.Value.Year,
                CDbl(NumPrimes.Value),
                CDbl(NumIndemnites.Value),
                CDbl(NumHeuresSup.Value))

            Using conn = ConnexionBD.GetConnection()
                Dim da As New NpgsqlDataAdapter(sql, conn)
                Dim dt As New DataTable()
                da.Fill(dt)

                If dt.Rows.Count > 0 Then
                    Dim r = dt.Rows(0)
                    Dim absences = CDbl(NumAbsences.Value)
                    Dim net = CDbl(r("salaire_net"))

                    TxtSalaireBase.Text = CDbl(r("salaire_base")).ToString("N3") & " DT"
                    TxtHeuresSup.Text = CDbl(r("cout_heures_sup")).ToString("N3") & " DT"
                    TxtPrimes.Text = CDbl(r("primes")).ToString("N3") & " DT"
                    TxtIndemnites.Text = CDbl(r("indemnites")).ToString("N3") & " DT"
                    TxtRetenuesAbsence.Text = absences.ToString("N3") & " DT"
                    TxtSalaireBrut.Text = CDbl(r("salaire_brut")).ToString("N3") & " DT"
                    TxtCNSS.Text = CDbl(r("deductions_cnss")).ToString("N3") & " DT"
                    TxtIRPP.Text = CDbl(r("deductions_irpp")).ToString("N3") & " DT"
                    TxtSalaireNet.Text = (net - absences).ToString("N3") & " DT"
                Else
                    MessageBox.Show("Employé introuvable dans la BD !" & vbCrLf &
                                    "id_employe = " & idEmploye, "Problème",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning)
                End If
            End Using

        Catch ex As Exception
            MessageBox.Show("Erreur calcul : " & ex.Message)
        End Try
    End Sub

    ' ============================================================
    ' BOUTON — Enregistrer
    ' ============================================================
    Private Sub BtnEnregistrer_Click(sender As Object, e As EventArgs) Handles BtnEnregistrer.Click
        If CmbEmploye.SelectedItem Is Nothing Then
            MessageBox.Show("Sélectionnez un employé.", "Champ requis",
                MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        If String.IsNullOrEmpty(TxtSalaireNet.Text) Then
            MessageBox.Show("Calculez d'abord le salaire.",
                "Calcul requis", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        Try
            Dim row = CType(CmbEmploye.SelectedItem, DataRowView)
            Dim idEmploye = CInt(row("id_employe"))

            Using conn = ConnexionBD.GetConnection()
                ' Supprimer si existe
                Dim cmdDel As New NpgsqlCommand(
                    "DELETE FROM FichePaie WHERE id_employe=@id 
                     AND mois=@mois AND annee=@annee", conn)
                cmdDel.Parameters.Add(New NpgsqlParameter("id", NpgsqlTypes.NpgsqlDbType.Integer) With {.Value = idEmploye})
                cmdDel.Parameters.Add(New NpgsqlParameter("mois", NpgsqlTypes.NpgsqlDbType.Integer) With {.Value = DateTimePicker1.Value.Month})
                cmdDel.Parameters.Add(New NpgsqlParameter("annee", NpgsqlTypes.NpgsqlDbType.Integer) With {.Value = DateTimePicker1.Value.Year})
                cmdDel.ExecuteNonQuery()

                ' Insérer nouvelle fiche
                Dim cmd As New NpgsqlCommand(
                    "INSERT INTO FichePaie 
                     (mois, annee, salaire_base, heures_supplementaires, primes, 
                      indemnites, deductions_cnss, deductions_irpp, salaire_brut, 
                      salaire_net, id_employe)
                     VALUES (@mois, @annee, @base, @hs, @primes, 
                             @ind, @cnss, @irpp, @brut, @net, @id)", conn)

                cmd.Parameters.Add(New NpgsqlParameter("mois", NpgsqlTypes.NpgsqlDbType.Integer) With {.Value = DateTimePicker1.Value.Month})
                cmd.Parameters.Add(New NpgsqlParameter("annee", NpgsqlTypes.NpgsqlDbType.Integer) With {.Value = DateTimePicker1.Value.Year})
                cmd.Parameters.Add(New NpgsqlParameter("base", NpgsqlTypes.NpgsqlDbType.Numeric) With {.Value = CDec(ParseDT(TxtSalaireBase.Text))})
                cmd.Parameters.Add(New NpgsqlParameter("hs", NpgsqlTypes.NpgsqlDbType.Numeric) With {.Value = CDec(NumHeuresSup.Value)})
                cmd.Parameters.Add(New NpgsqlParameter("primes", NpgsqlTypes.NpgsqlDbType.Numeric) With {.Value = CDec(ParseDT(TxtPrimes.Text))})
                cmd.Parameters.Add(New NpgsqlParameter("ind", NpgsqlTypes.NpgsqlDbType.Numeric) With {.Value = CDec(ParseDT(TxtIndemnites.Text))})
                cmd.Parameters.Add(New NpgsqlParameter("cnss", NpgsqlTypes.NpgsqlDbType.Numeric) With {.Value = CDec(ParseDT(TxtCNSS.Text))})
                cmd.Parameters.Add(New NpgsqlParameter("irpp", NpgsqlTypes.NpgsqlDbType.Numeric) With {.Value = CDec(ParseDT(TxtIRPP.Text))})
                cmd.Parameters.Add(New NpgsqlParameter("brut", NpgsqlTypes.NpgsqlDbType.Numeric) With {.Value = CDec(ParseDT(TxtSalaireBrut.Text))})
                cmd.Parameters.Add(New NpgsqlParameter("net", NpgsqlTypes.NpgsqlDbType.Numeric) With {.Value = CDec(ParseDT(TxtSalaireNet.Text))})
                cmd.Parameters.Add(New NpgsqlParameter("id", NpgsqlTypes.NpgsqlDbType.Integer) With {.Value = idEmploye})
                cmd.ExecuteNonQuery()
            End Using

            MessageBox.Show("✔ Fiche enregistrée avec succès !",
                "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information)

            ChargerFichesPaie()
            ChargerStatsKPI()
            StylerDGV(DataGridView1)
            ResetCalcul()

        Catch ex As Exception
            MessageBox.Show("Erreur enregistrement : " & ex.Message, "Erreur",
                MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' ============================================================
    ' BOUTON — Imprimer PDF
    ' ============================================================
    Private Sub BtnImprimerPDF_Click(sender As Object, e As EventArgs) Handles BtnImprimerPDF.Click
        If String.IsNullOrEmpty(TxtSalaireNet.Text) Then
            MessageBox.Show("Calculez d'abord le salaire.", "Aucune donnée",
            MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        Try
            Dim nomEmploye = CmbEmploye.Text
            Dim periode = DateTimePicker1.Value.ToString("MMMM yyyy")

            Dim pd As New System.Drawing.Printing.PrintDocument()

            AddHandler pd.PrintPage, Sub(s As Object, ev As System.Drawing.Printing.PrintPageEventArgs)
                                         Dim g = ev.Graphics
                                         Dim y = 40
                                         Dim margin = 60
                                         Dim pageWidth = ev.PageBounds.Width

                                         ' ===== EN-TÊTE =====
                                         Using br As New SolidBrush(Color.FromArgb(26, 42, 74))
                                             g.FillRectangle(br, New Rectangle(0, 0, pageWidth, 80))
                                         End Using
                                         g.DrawString("BIOSPHÈRE RH",
                New Font("Segoe UI", 20, FontStyle.Bold),
                Brushes.White, margin, 15)
                                         g.DrawString("Bulletin de Salaire",
                New Font("Segoe UI", 12),
                Brushes.LightGray, margin, 45)
                                         g.DrawString("Période : " & periode,
                New Font("Segoe UI", 11),
                Brushes.White,
                New RectangleF(0, 25, pageWidth - margin, 30),
                New StringFormat With {.Alignment = StringAlignment.Far})
                                         y = 100

                                         ' ===== INFOS EMPLOYÉ =====
                                         g.DrawString("Employé : " & nomEmploye,
                New Font("Segoe UI", 12, FontStyle.Bold),
                Brushes.Black, margin, y)
                                         y += 30

                                         ' Ligne séparatrice
                                         g.DrawLine(New Pen(Color.FromArgb(26, 42, 74), 2),
                margin, y, pageWidth - margin, y)
                                         y += 20

                                         ' ===== TABLEAU BULLETIN =====
                                         Dim items As New List(Of (label As String, valeur As String, isTotal As Boolean)) From {
                ("Salaire de base", TxtSalaireBase.Text, False),
                ("Heures supplémentaires (×1.25)", TxtHeuresSup.Text, False),
                ("Primes", TxtPrimes.Text, False),
                ("Indemnités", TxtIndemnites.Text, False),
                ("Retenues absence", TxtRetenuesAbsence.Text, False),
                ("", "", False),
                ("Salaire brut", TxtSalaireBrut.Text, False),
                ("CNSS (9.18%)", TxtCNSS.Text, False),
                ("IRPP (15%)", TxtIRPP.Text, False),
                ("", "", False),
                ("SALAIRE NET", TxtSalaireNet.Text, True)
            }

                                         For Each item In items
                                             If item.label = "" Then
                                                 g.DrawLine(Pens.LightGray, margin, y + 5, pageWidth - margin, y + 5)
                                                 y += 15
                                                 Continue For
                                             End If

                                             If item.isTotal Then
                                                 ' Fond coloré pour salaire net
                                                 Using br As New SolidBrush(Color.FromArgb(26, 42, 74))
                                                     g.FillRectangle(br, New Rectangle(margin, y - 3, pageWidth - margin * 2, 30))
                                                 End Using
                                                 g.DrawString(item.label,
                        New Font("Segoe UI", 12, FontStyle.Bold),
                        Brushes.White,
                        New RectangleF(margin + 10, y, 300, 25))
                                                 g.DrawString(item.valeur,
                        New Font("Segoe UI", 12, FontStyle.Bold),
                        Brushes.White,
                        New RectangleF(0, y, pageWidth - margin - 10, 25),
                        New StringFormat With {.Alignment = StringAlignment.Far})
                                                 y += 35
                                             Else
                                                 g.DrawString(item.label,
                        New Font("Segoe UI", 10),
                        Brushes.Black,
                        New RectangleF(margin + 10, y, 300, 22))
                                                 g.DrawString(item.valeur,
                        New Font("Segoe UI", 10, FontStyle.Bold),
                        Brushes.Black,
                        New RectangleF(0, y, pageWidth - margin - 10, 22),
                        New StringFormat With {.Alignment = StringAlignment.Far})
                                                 y += 25
                                             End If
                                         Next

                                         y += 20

                                         ' ===== SIGNATURE =====
                                         g.DrawLine(Pens.LightGray, margin, y, pageWidth - margin, y)
                                         y += 20
                                         g.DrawString("Signature Responsable RH :",
                New Font("Segoe UI", 10), Brushes.Black, margin, y)
                                         g.DrawString("Signature Employé :",
                New Font("Segoe UI", 10), Brushes.Black, pageWidth - 250, y)
                                         y += 50
                                         g.DrawLine(Pens.Black, margin, y, margin + 150, y)
                                         g.DrawLine(Pens.Black, pageWidth - 250, y, pageWidth - 100, y)

                                         ' ===== PIED DE PAGE =====
                                         Dim footerY = ev.PageBounds.Height - 40
                                         g.DrawLine(Pens.LightGray, margin, footerY, pageWidth - margin, footerY)
                                         g.DrawString(
                "BIOSPHÈRE RH — Bulletin généré le " & DateTime.Now.ToString("dd/MM/yyyy à HH:mm"),
                New Font("Segoe UI", 8), Brushes.Gray,
                New RectangleF(margin, footerY + 5, pageWidth - margin * 2, 20),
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

    ' ============================================================
    ' STYLE DGV
    ' ============================================================
    Private Sub StylerDGV(dgv As DataGridView)
        With dgv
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
        With dgv.ColumnHeadersDefaultCellStyle
            .BackColor = clrHeader
            .ForeColor = clrText
            .Font = New Font("Segoe UI", 10, FontStyle.Bold)
        End With
        With dgv.DefaultCellStyle
            .BackColor = Color.White
            .ForeColor = clrText
            .SelectionBackColor = clrSelect
            .SelectionForeColor = clrText
            .Font = New Font("Segoe UI", 9.5F)
        End With
        dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(249, 250, 251)
    End Sub

    ' ============================================================
    ' UTILITAIRES
    ' ============================================================
    Private Function ParseDT(valeur As String) As Decimal
        Dim clean As String = ""
        Dim hasDot As Boolean = False
        For Each c As Char In valeur
            If Char.IsDigit(c) Then
                clean &= c
            ElseIf (c = "." OrElse c = ",") AndAlso Not hasDot Then
                clean &= "."
                hasDot = True
            End If
        Next
        If clean = "" Then Return 0
        Return Decimal.Parse(clean, System.Globalization.CultureInfo.InvariantCulture)
    End Function

    Private Sub ResetCalcul()
        NumHeuresSup.Value = 0
        NumPrimes.Value = 0
        NumIndemnites.Value = 0
        NumAbsences.Value = 0
        TxtSalaireBase.Text = ""
        TxtHeuresSup.Text = ""
        TxtPrimes.Text = ""
        TxtIndemnites.Text = ""
        TxtRetenuesAbsence.Text = ""
        TxtSalaireBrut.Text = ""
        TxtCNSS.Text = ""
        TxtIRPP.Text = ""
        TxtSalaireNet.Text = ""
    End Sub

    ' ============================================================
    ' BOUTON — Exporter CSV
    ' ============================================================
    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        If DataGridView1.Rows.Count = 0 Then
            MessageBox.Show("Aucune fiche à exporter.", "Export vide",
                MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        Dim saveDialog As New SaveFileDialog()
        saveDialog.Filter = "CSV (*.csv)|*.csv"
        saveDialog.FileName = "FichesPaie_" & DateTimePicker1.Value.ToString("yyyyMM") & ".csv"

        If saveDialog.ShowDialog() = DialogResult.OK Then
            Try
                Dim sb As New System.Text.StringBuilder()
                Dim headers As New List(Of String)
                For Each col As DataGridViewColumn In DataGridView1.Columns
                    If col.Visible Then headers.Add(col.HeaderText)
                Next
                sb.AppendLine(String.Join(";", headers))

                For Each row As DataGridViewRow In DataGridView1.Rows
                    Dim vals As New List(Of String)
                    For Each col As DataGridViewColumn In DataGridView1.Columns
                        If col.Visible Then
                            vals.Add(row.Cells(col.Index).Value?.ToString().Replace(";", ","))
                        End If
                    Next
                    sb.AppendLine(String.Join(";", vals))
                Next

                System.IO.File.WriteAllText(saveDialog.FileName, sb.ToString(),
                    System.Text.Encoding.UTF8)
                MessageBox.Show("✔ Exporté avec succès !" & vbCrLf & saveDialog.FileName,
                    "Export réussi", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Catch ex As Exception
                MessageBox.Show("Erreur export : " & ex.Message, "Erreur",
                    MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End If
    End Sub

    ' ============================================================
    ' BOUTON — Nouvelle fiche
    ' ============================================================
    Private Sub Button6_Click(sender As Object, e As EventArgs) Handles Button6.Click
        Dim frm As New frmnouv_fiche_paie()
        frm.ShowDialog()
        ChargerFichesPaie()
        ChargerStatsKPI()
        StylerDGV(DataGridView1)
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
        ' Déjà sur Paie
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