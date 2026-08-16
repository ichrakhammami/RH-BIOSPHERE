Imports System.Drawing
Imports Npgsql

Public Class frmnouv_fiche_paie

    Private Sub frmnouv_fiche_paie_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ChargerEmployes()
        ChargerMois()
        ChargerAnnees()
    End Sub

    ' ============================================================
    ' CHARGER DONNÉES
    ' ============================================================
    Private Sub ChargerEmployes()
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
            MessageBox.Show("Erreur : " & ex.Message)
        End Try
    End Sub

    Private Sub ChargerMois()
        Dim mois = {"01 - Janvier", "02 - Février", "03 - Mars",
                    "04 - Avril", "05 - Mai", "06 - Juin",
                    "07 - Juillet", "08 - Août", "09 - Septembre",
                    "10 - Octobre", "11 - Novembre", "12 - Décembre"}
        CmbMois.Items.AddRange(mois)
        CmbMois.SelectedIndex = DateTime.Now.Month - 1
    End Sub

    Private Sub ChargerAnnees()
        For i = DateTime.Now.Year - 2 To DateTime.Now.Year + 1
            CmbAnnee.Items.Add(i.ToString())
        Next
        CmbAnnee.SelectedItem = DateTime.Now.Year.ToString()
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
        If CmbMois.SelectedIndex < 0 OrElse CmbAnnee.SelectedIndex < 0 Then Exit Sub

        Try
            Dim row = CType(CmbEmploye.SelectedItem, DataRowView)
            Dim idEmploye = CInt(row("id_employe"))
            Dim mois = CmbMois.SelectedIndex + 1
            Dim annee = CInt(CmbAnnee.SelectedItem.ToString())

            Dim inv = System.Globalization.CultureInfo.InvariantCulture
            Dim sql = String.Format(inv,
                "SELECT * FROM sp_CalculerSalaire({0}, {1}, {2}, {3}, {4}, {5})",
                idEmploye, mois, annee,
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
            MessageBox.Show("Calculez d'abord le salaire.", "Calcul requis",
                MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        Try
            Dim row = CType(CmbEmploye.SelectedItem, DataRowView)
            Dim idEmploye = CInt(row("id_employe"))
            Dim mois = CmbMois.SelectedIndex + 1
            Dim annee = CInt(CmbAnnee.SelectedItem.ToString())

            Using conn = ConnexionBD.GetConnection()
                ' Supprimer si existe
                Dim cmdDel As New NpgsqlCommand(
                    "DELETE FROM FichePaie WHERE id_employe=@id AND mois=@mois AND annee=@annee", conn)
                cmdDel.Parameters.Add(New NpgsqlParameter("id", NpgsqlTypes.NpgsqlDbType.Integer) With {.Value = idEmploye})
                cmdDel.Parameters.Add(New NpgsqlParameter("mois", NpgsqlTypes.NpgsqlDbType.Integer) With {.Value = mois})
                cmdDel.Parameters.Add(New NpgsqlParameter("annee", NpgsqlTypes.NpgsqlDbType.Integer) With {.Value = annee})
                cmdDel.ExecuteNonQuery()

                ' Insérer
                Dim cmd As New NpgsqlCommand(
                    "INSERT INTO FichePaie
                     (mois, annee, salaire_base, heures_supplementaires, primes,
                      indemnites, deductions_cnss, deductions_irpp, salaire_brut,
                      salaire_net, id_employe)
                     VALUES (@mois, @annee, @base, @hs, @primes,
                             @ind, @cnss, @irpp, @brut, @net, @id)", conn)

                cmd.Parameters.Add(New NpgsqlParameter("mois", NpgsqlTypes.NpgsqlDbType.Integer) With {.Value = mois})
                cmd.Parameters.Add(New NpgsqlParameter("annee", NpgsqlTypes.NpgsqlDbType.Integer) With {.Value = annee})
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
            Me.DialogResult = DialogResult.OK
            Me.Close()

        Catch ex As Exception
            MessageBox.Show("Erreur : " & ex.Message, "Erreur",
                MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' ============================================================
    ' BOUTON — Imprimer
    ' ============================================================
    Private Sub BtnImprimer_Click(sender As Object, e As EventArgs) Handles BtnImprimer.Click
        If String.IsNullOrEmpty(TxtSalaireNet.Text) Then
            MessageBox.Show("Calculez d'abord le salaire.", "Aucune donnée",
            MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        Try
            Dim nomEmploye = CmbEmploye.Text
            Dim periode = CmbMois.Text & " " & CmbAnnee.Text

            Dim pd As New System.Drawing.Printing.PrintDocument()

            AddHandler pd.PrintPage, Sub(s As Object, ev As System.Drawing.Printing.PrintPageEventArgs)
                                         Dim g = ev.Graphics
                                         Dim y = 40
                                         Dim margin = 60

                                         ' ===== EN-TÊTE =====
                                         g.DrawString("BIOSPHÈRE RH", New Font("Segoe UI", 18, FontStyle.Bold),
                Brushes.Navy, margin, y)
                                         y += 30
                                         g.DrawString("Bulletin de Paie",
                New Font("Segoe UI", 13, FontStyle.Regular),
                Brushes.Gray, margin, y)
                                         y += 25
                                         g.DrawString("Employé : " & nomEmploye & "   |   Période : " & periode,
                New Font("Segoe UI", 10), Brushes.Black, margin, y)
                                         y += 15

                                         ' Ligne séparatrice
                                         g.DrawLine(Pens.Navy, margin, y, ev.PageBounds.Width - margin, y)
                                         y += 25

                                         ' ===== KPI RÉSUMÉ =====
                                         Dim kpis As New List(Of (label As String, valeur As String, couleur As Color)) From {
                ("Salaire de base", TxtSalaireBase.Text, Color.FromArgb(34, 197, 94)),
                ("Salaire brut", TxtSalaireBrut.Text, Color.FromArgb(59, 130, 246)),
                ("Déductions", TxtCNSS.Text, Color.FromArgb(239, 68, 68)),
                ("Salaire net", TxtSalaireNet.Text, Color.FromArgb(26, 42, 74))
            }

                                         Dim boxW = 130 : Dim boxH = 70 : Dim gap = 20
                                         Dim startX = margin

                                         For Each kpi In kpis
                                             Using br As New SolidBrush(Color.FromArgb(30, kpi.couleur))
                                                 g.FillRectangle(br, New Rectangle(startX, y, boxW, boxH))
                                             End Using
                                             Using pen As New Pen(kpi.couleur, 2)
                                                 g.DrawRectangle(pen, New Rectangle(startX, y, boxW, boxH))
                                             End Using
                                             ' Valeur (sans " DT" pour tenir dans la box)
                                             Dim valAff = kpi.valeur.Replace(" DT", "")
                                             g.DrawString(valAff,
                    New Font("Segoe UI", 11, FontStyle.Bold),
                    New SolidBrush(kpi.couleur),
                    New RectangleF(startX, y + 8, boxW, 35),
                    New StringFormat With {.Alignment = StringAlignment.Center})
                                             g.DrawString(kpi.label,
                    New Font("Segoe UI", 8),
                    Brushes.Black,
                    New RectangleF(startX, y + 45, boxW, 20),
                    New StringFormat With {.Alignment = StringAlignment.Center})
                                             startX += boxW + gap
                                         Next
                                         y += boxH + 30

                                         ' Ligne séparatrice
                                         g.DrawLine(Pens.LightGray, margin, y, ev.PageBounds.Width - margin, y)
                                         y += 20

                                         ' ===== TABLEAU DÉTAIL =====
                                         g.DrawString("Détail du bulletin :",
                New Font("Segoe UI", 11, FontStyle.Bold),
                Brushes.Navy, margin, y)
                                         y += 25

                                         Dim lignes As New List(Of (label As String, valeur As String, couleur As Color)) From {
                ("Salaire de base", TxtSalaireBase.Text, Color.FromArgb(34, 197, 94)),
                ("Heures supplémentaires", TxtHeuresSup.Text, Color.FromArgb(251, 146, 60)),
                ("Primes", TxtPrimes.Text, Color.FromArgb(59, 130, 246)),
                ("Indemnités", TxtIndemnites.Text, Color.FromArgb(99, 102, 241)),
                ("Retenues absences", TxtRetenuesAbsence.Text, Color.FromArgb(239, 68, 68)),
                ("Salaire brut", TxtSalaireBrut.Text, Color.FromArgb(34, 197, 94)),
                ("CNSS (9.18%)", TxtCNSS.Text, Color.FromArgb(239, 68, 68)),
                ("IRPP", TxtIRPP.Text, Color.FromArgb(239, 68, 68)),
                ("SALAIRE NET", TxtSalaireNet.Text, Color.FromArgb(26, 42, 74))
            }

                                         ' En-tête tableau
                                         Dim colW1 = 300 : Dim colW2 = 150
                                         Using br As New SolidBrush(Color.FromArgb(26, 42, 74))
                                             g.FillRectangle(br, New Rectangle(margin, y, colW1 + colW2, 25))
                                         End Using
                                         g.DrawString("Libellé", New Font("Segoe UI", 9, FontStyle.Bold),
                Brushes.White, New RectangleF(margin + 4, y + 4, colW1, 20))
                                         g.DrawString("Montant", New Font("Segoe UI", 9, FontStyle.Bold),
                Brushes.White, New RectangleF(margin + colW1 + 4, y + 4, colW2, 20))
                                         y += 25

                                         ' Lignes
                                         Dim rowIdx = 0
                                         For Each ligne In lignes
                                             Dim isNet = ligne.label = "SALAIRE NET"
                                             Dim isTotal = ligne.label = "Salaire brut" OrElse isNet

                                             ' Fond
                                             If isNet Then
                                                 Using br As New SolidBrush(Color.FromArgb(26, 42, 74))
                                                     g.FillRectangle(br, New Rectangle(margin, y, colW1 + colW2, 28))
                                                 End Using
                                             ElseIf isTotal Then
                                                 Using br As New SolidBrush(Color.FromArgb(240, 244, 255))
                                                     g.FillRectangle(br, New Rectangle(margin, y, colW1 + colW2, 24))
                                                 End Using
                                             ElseIf rowIdx Mod 2 = 0 Then
                                                 Using br As New SolidBrush(Color.FromArgb(248, 251, 255))
                                                     g.FillRectangle(br, New Rectangle(margin, y, colW1 + colW2, 24))
                                                 End Using
                                             End If

                                             Dim fnt = If(isNet OrElse isTotal,
                    New Font("Segoe UI", 9.5F, FontStyle.Bold),
                    New Font("Segoe UI", 9))
                                             Dim clrTxt = If(isNet, Color.White, Color.FromArgb(26, 42, 74))
                                             Dim rowH = If(isNet, 28, 24)

                                             g.DrawString(ligne.label, fnt, New SolidBrush(clrTxt),
                    New RectangleF(margin + 4, y + 3, colW1, rowH))
                                             g.DrawString(ligne.valeur, fnt, New SolidBrush(If(isNet, Color.White, ligne.couleur)),
                    New RectangleF(margin + colW1 + 4, y + 3, colW2, rowH))

                                             ' Bordure
                                             g.DrawLine(Pens.LightGray, margin, y + rowH, margin + colW1 + colW2, y + rowH)
                                             y += rowH
                                             rowIdx += 1
                                         Next

                                         y += 30

                                         ' ===== SIGNATURE =====
                                         g.DrawLine(Pens.Black, margin + 20, y + 40, margin + 160, y + 40)
                                         g.DrawString("Signature RH", New Font("Segoe UI", 9),
                Brushes.Gray, margin + 40, y + 45)

                                         g.DrawLine(Pens.Black, ev.PageBounds.Width - margin - 160, y + 40,
                ev.PageBounds.Width - margin - 20, y + 40)
                                         g.DrawString("Signature Employé", New Font("Segoe UI", 9),
                Brushes.Gray, ev.PageBounds.Width - margin - 150, y + 45)

                                         ' ===== PIED DE PAGE =====
                                         Dim footerY = ev.PageBounds.Height - 50
                                         g.DrawLine(Pens.LightGray, margin, footerY, ev.PageBounds.Width - margin, footerY)
                                         g.DrawString("BIOSPHÈRE RH — Bulletin généré le " & DateTime.Now.ToString("dd/MM/yyyy à HH:mm"),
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
    ' ============================================================
    ' BOUTON — Annuler
    ' ============================================================
    Private Sub BtnAnnuler_Click(sender As Object, e As EventArgs) Handles BtnAnnuler.Click
        Me.Close()
    End Sub

    ' ============================================================
    ' UTILITAIRE
    ' ============================================================
    Private Function ParseDT(valeur As String) As Double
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
        Return Double.Parse(clean, System.Globalization.CultureInfo.InvariantCulture)
    End Function

End Class