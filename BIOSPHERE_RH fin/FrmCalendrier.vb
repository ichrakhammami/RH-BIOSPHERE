Imports System.Drawing
Imports System.Drawing.Drawing2D
Imports Npgsql

Public Class FrmCalendrier

    ' ══════════════════════════════════════════
    ' COULEURS
    ' ══════════════════════════════════════════
    Private ReadOnly clrNavy As Color = Color.FromArgb(26, 42, 74)
    Private ReadOnly clrBg As Color = Color.FromArgb(240, 244, 248)
    Private ReadOnly clrBorder As Color = Color.FromArgb(221, 227, 238)
    Private ReadOnly clrText As Color = Color.FromArgb(26, 42, 74)
    Private ReadOnly clrMuted As Color = Color.FromArgb(107, 122, 153)
    Private ReadOnly clrBlueAccent As Color = Color.FromArgb(68, 114, 196)

    Private ReadOnly clrReunion As Color = Color.FromArgb(68, 114, 196)
    Private ReadOnly clrReunionBg As Color = Color.FromArgb(220, 230, 247)
    Private ReadOnly clrFormation As Color = Color.FromArgb(45, 156, 94)
    Private ReadOnly clrFormationBg As Color = Color.FromArgb(212, 240, 227)
    Private ReadOnly clrEntretien As Color = Color.FromArgb(230, 126, 34)
    Private ReadOnly clrEntretienBg As Color = Color.FromArgb(253, 235, 208)
    Private ReadOnly clrConge As Color = Color.FromArgb(192, 57, 43)
    Private ReadOnly clrCongeBg As Color = Color.FromArgb(253, 232, 230)
    Private ReadOnly clrAnnonce As Color = Color.FromArgb(142, 68, 173)
    Private ReadOnly clrAnnonceBg As Color = Color.FromArgb(237, 224, 247)

    ' ══════════════════════════════════════════
    ' ÉTAT
    ' ══════════════════════════════════════════
    Private _currentMonday As Date

    Private Class CalEvent
        Public Property Id As Integer
        Public Property Titre As String
        Public Property TypeEvt As String
        Public Property DateDebut As Date
        Public Property HeureDebut As String
        Public Property HeureFin As String
        Public Property Destinataires As String
        Public Property Description As String
        Public Property Source As String
    End Class

    Private _events As New List(Of CalEvent)()
    Private _dayPanels As Panel()
    Private _heurePanel As Panel
    Private _dayLabels As Label()

    ' ══════════════════════════════════════════
    ' LOAD
    ' ══════════════════════════════════════════
    Private Sub FrmCalendrier_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.BackColor = clrBg
        Panel9.AutoScroll = True
        Panel9.AutoScrollMinSize = New Size(0, 70)
        _currentMonday = GetMonday(Date.Today)

        _dayPanels = {Panel3, Panel4, Panel5, Panel6, Panel7}
        _heurePanel = Panel8
        _dayLabels = {Label7, Label8, Label9, Label10, Label11}

        StylerControles()
        ChargerTousEvenements()
        RenderCalendrier()
    End Sub

    ' ══════════════════════════════════════════
    ' STYLER CONTROLES
    ' ══════════════════════════════════════════
    Private Sub StylerControles()
        Label4.Font = New Font("Segoe UI", 9, FontStyle.Bold)
        Label4.ForeColor = clrNavy
        Label4.Text = "📅  Calendrier RH — " & Date.Today.ToString("dddd dd MMMM yyyy")
        Label4.AutoSize = True

        Label5.Font = New Font("Segoe UI", 10, FontStyle.Regular)
        Label5.ForeColor = clrMuted
        Label5.AutoSize = True

        ' ✅ Légende colorée — remplace l'ancien Label6.Text = "  ●  Réunion ..."
        StylerLegende()

        With Button4
            .Text = "‹"
            .Font = New Font("Segoe UI", 13, FontStyle.Bold)
            .FlatStyle = FlatStyle.Flat
            .FlatAppearance.BorderColor = clrBorder
            .FlatAppearance.BorderSize = 1
            .BackColor = Color.White
            .ForeColor = clrNavy
            .Size = New Size(34, 34)
            .Cursor = Cursors.Hand
        End With

        With Button6
            .Text = "›"
            .Font = New Font("Segoe UI", 13, FontStyle.Bold)
            .FlatStyle = FlatStyle.Flat
            .FlatAppearance.BorderColor = clrBorder
            .FlatAppearance.BorderSize = 1
            .BackColor = Color.White
            .ForeColor = clrNavy
            .Size = New Size(34, 34)
            .Cursor = Cursors.Hand
        End With

        With Button7
            .Text = "+ Ajouter un événement"
            .Font = New Font("Segoe UI", 9.5F, FontStyle.Bold)
            .FlatStyle = FlatStyle.Flat
            .FlatAppearance.BorderSize = 0
            .BackColor = clrNavy
            .ForeColor = Color.White
            .Cursor = Cursors.Hand
        End With

        _heurePanel.BackColor = Color.FromArgb(248, 250, 252)
        _heurePanel.BorderStyle = BorderStyle.None

        For Each p In _dayPanels
            p.BackColor = Color.White
            p.BorderStyle = BorderStyle.None
        Next

        Dim joursFr = {"Lun", "Mar", "Mer", "Jeu", "Ven"}
        For i = 0 To 4
            With _dayLabels(i)
                .Font = New Font("Segoe UI", 9, FontStyle.Regular)
                .ForeColor = clrMuted
                .TextAlign = ContentAlignment.MiddleCenter
                .Text = joursFr(i)
            End With
        Next
    End Sub

    ' ══════════════════════════════════════════
    ' LÉGENDE COLORÉE (Paint sur Label6)
    ' ══════════════════════════════════════════
    Private Sub StylerLegende()
        Label6.Text = ""
        Label6.AutoSize = False
        Label6.Height = 28
        Label6.BackColor = Color.Transparent

        ' RemoveHandler d'abord pour éviter les doublons si appelé plusieurs fois
        RemoveHandler Label6.Paint, AddressOf Label6_Paint
        AddHandler Label6.Paint, AddressOf Label6_Paint
        Label6.Invalidate()
    End Sub

    Private Sub Label6_Paint(sender As Object, e As PaintEventArgs)
        Dim g = e.Graphics
        g.SmoothingMode = SmoothingMode.AntiAlias

        Dim items As New List(Of (label As String, couleur As Color)) From {
            ("Réunion", clrReunion),
            ("Formation", clrFormation),
            ("Entretien", clrEntretien),
            ("Congé", clrConge),
            ("Annonce", clrAnnonce)
        }

        Dim x = 10
        Dim fnt = New Font("Segoe UI", 9, FontStyle.Regular)
        Dim cy = Label6.Height \ 2

        For Each item In items
            ' Cercle coloré
            Using br As New SolidBrush(item.couleur)
                g.FillEllipse(br, New Rectangle(x, cy - 6, 12, 12))
            End Using
            x += 16

            ' Texte
            Dim sz = g.MeasureString(item.label, fnt)
            Using br As New SolidBrush(clrMuted)
                g.DrawString(item.label, fnt, br, x, cy - sz.Height / 2)
            End Using
            x += CInt(sz.Width) + 20
        Next
    End Sub

    ' ══════════════════════════════════════════
    ' CHARGER TOUS LES ÉVÉNEMENTS
    ' ══════════════════════════════════════════
    Private Sub ChargerTousEvenements()
        _events.Clear()
        ChargerDepuisBase()
    End Sub

    ' ══════════════════════════════════════════
    ' CHARGER DEPUIS POSTGRESQL
    ' ══════════════════════════════════════════
    Private Sub ChargerDepuisBase()
        Dim nextId = 1
        Try
            Using conn = ConnexionBD.GetConnection()

                ' ── Congés validés ──
                Try
                    Dim cmd1 As New NpgsqlCommand("
        SELECT u.nom || ' ' || u.prenom AS nom,
               dc.date_debut, dc.date_fin
        FROM DemandeConge dc
        JOIN Employe e ON e.id_employe = dc.id_employe
        JOIN Utilisateur u ON u.id_utilisateur = e.id_utilisateur
        WHERE dc.statut IN ('Approuvé','Validé','Validé','Approuve')
          AND dc.date_debut <= @fin
          AND dc.date_fin   >= @deb", conn)
                    cmd1.Parameters.AddWithValue("@deb", _currentMonday)
                    cmd1.Parameters.AddWithValue("@fin", _currentMonday.AddDays(4))
                    Dim da1 As New NpgsqlDataAdapter(cmd1)
                    Dim dt1 As New DataTable() : da1.Fill(dt1)
                    For Each row As DataRow In dt1.Rows
                        Dim dateDebut = DateTime.Parse(row("date_debut").ToString()).Date
                        Dim dateFin = DateTime.Parse(row("date_fin").ToString()).Date

                        ' Répéter sur chaque jour du congé
                        Dim d = dateDebut
                        While d <= dateFin
                            _events.Add(New CalEvent With {
            .Id = nextId,
            .Titre = "Congé — " & row("nom").ToString(),
            .TypeEvt = "conge",
            .DateDebut = d,
            .HeureDebut = "08:00",
            .HeureFin = "17:00",
            .Destinataires = "RH",
            .Description = "Congé validé",
            .Source = "Auto"
        })
                            nextId += 1
                            d = d.AddDays(1)
                        End While
                    Next
                Catch
                End Try

                ' ── Formations planifiées ──
                Try
                    Dim cmd2 As New NpgsqlCommand("
                        SELECT titre, date_debut
                        FROM Formation
                        WHERE DATE(date_debut) BETWEEN @deb AND @fin", conn)
                    cmd2.Parameters.AddWithValue("@deb", _currentMonday)
                    cmd2.Parameters.AddWithValue("@fin", _currentMonday.AddDays(4))
                    Dim da2 As New NpgsqlDataAdapter(cmd2)
                    Dim dt2 As New DataTable() : da2.Fill(dt2)
                    For Each row As DataRow In dt2.Rows
                        _events.Add(New CalEvent With {
                            .Id = nextId,
                            .Titre = row("titre").ToString(),
                            .TypeEvt = "formation",
                            .DateDebut = DateTime.Parse(row("date_debut").ToString()).Date,
                            .HeureDebut = "09:00",
                            .HeureFin = "17:00",
                            .Destinataires = "Tous",
                            .Description = "Formation planifiée",
                            .Source = "Auto"
                        })
                        nextId += 1
                    Next
                Catch
                End Try

                ' ── Entretiens recrutement ──
                Try
                    Dim cmd3 As New NpgsqlCommand("
                        SELECT nom || ' ' || prenom AS nom,
                               date_entretien, poste_vise
                        FROM Candidat
                        WHERE date_entretien IS NOT NULL
                          AND DATE(date_entretien) BETWEEN @deb AND @fin", conn)
                    cmd3.Parameters.AddWithValue("@deb", _currentMonday)
                    cmd3.Parameters.AddWithValue("@fin", _currentMonday.AddDays(4))
                    Dim da3 As New NpgsqlDataAdapter(cmd3)
                    Dim dt3 As New DataTable() : da3.Fill(dt3)
                    For Each row As DataRow In dt3.Rows
                        Dim dtEntr = DateTime.Parse(row("date_entretien").ToString())
                        _events.Add(New CalEvent With {
                            .Id = nextId,
                            .Titre = "Entretien — " & row("nom").ToString(),
                            .TypeEvt = "entretien",
                            .DateDebut = dtEntr.Date,
                            .HeureDebut = dtEntr.ToString("HH:mm"),
                            .HeureFin = dtEntr.AddHours(1).ToString("HH:mm"),
                            .Destinataires = "Responsable RH",
                            .Description = "Poste : " & row("poste_vise").ToString(),
                            .Source = "Auto"
                        })
                        nextId += 1
                    Next
                Catch
                End Try

                ' ── Événements manuels (table Evenement) ──
                Try
                    Dim cmd4 As New NpgsqlCommand("
        SELECT id_evenement, titre, type_evenement,
               date_debut, date_fin, description, source
        FROM Evenement
        WHERE DATE(date_debut) BETWEEN @deb AND @fin
        ORDER BY date_debut", conn)
                    cmd4.Parameters.AddWithValue("@deb", _currentMonday)
                    cmd4.Parameters.AddWithValue("@fin", _currentMonday.AddDays(4))
                    Dim da4 As New NpgsqlDataAdapter(cmd4)
                    Dim dt4 As New DataTable() : da4.Fill(dt4)
                    For Each row As DataRow In dt4.Rows
                        Dim dd = DateTime.Parse(row("date_debut").ToString())
                        Dim df = If(IsDBNull(row("date_fin")), dd.AddHours(1),
                    DateTime.Parse(row("date_fin").ToString()))
                        _events.Add(New CalEvent With {
            .Id = CInt(row("id_evenement")) + 10000,
            .Titre = row("titre").ToString(),
            .TypeEvt = row("type_evenement").ToString().ToLower(),
            .DateDebut = dd.Date,
            .HeureDebut = dd.ToString("HH:mm"),
            .HeureFin = df.ToString("HH:mm"),
            .Destinataires = "",
            .Description = If(IsDBNull(row("description")), "",
                             row("description").ToString()),
            .Source = "Manuel"
        })
                    Next
                Catch ex As Exception
                    MessageBox.Show("Erreur événements : " & ex.Message)
                End Try
            End Using
        Catch
        End Try
    End Sub

    ' ══════════════════════════════════════════
    ' UTILITAIRES
    ' ══════════════════════════════════════════
    Private Function GetMonday(d As Date) As Date
        Dim dow = CInt(d.DayOfWeek)
        If dow = 0 Then dow = 7
        Return d.AddDays(-(dow - 1)).Date
    End Function

    ' Convertit une heure "HH:mm" en pixels Y dans la grille
    ' Chaque créneau d'1h = 70px, la journée commence à 08:00 (y=0)
    Private Function HeuresToPixels(heure As String) As Integer
        Try
            Dim parts = heure.Split(":")
            Dim h = CInt(parts(0))
            Dim m = CInt(parts(1))
            Dim slot = (h - 8) + m / 60.0
            Return CInt(slot * 70)
        Catch
            Return 0
        End Try
    End Function

    ' Calcule la hauteur en pixels d'un événement entre heureDebut et heureFin.
    ' On ajoute 70px car HeuresToPixels("17:00") pointe sur le DÉBUT de la ligne 17h,
    ' pas sur sa FIN — sans ce correctif l'événement 09:00→17:00 s'arrête visuellement à 16:00.
    Private Function CalcHauteurEvenement(heureDebut As String, heureFin As String) As Integer
        Dim startY = HeuresToPixels(heureDebut)
        Dim endY = HeuresToPixels(If(String.IsNullOrEmpty(heureFin), heureDebut, heureFin))
        ' +70 pour inclure le créneau final (ex : 16:00→17:00)
        Dim h = endY - startY
        Return Math.Max(h, 38)
    End Function

    Private Function GetEventColor(typeEvt As String) As Color
        Select Case typeEvt.ToLower()
            Case "reunion" : Return clrReunion
            Case "formation" : Return clrFormation
            Case "entretien" : Return clrEntretien
            Case "conge" : Return clrConge
            Case "annonce" : Return clrAnnonce
            Case Else : Return clrMuted
        End Select
    End Function

    Private Function GetEventBgColor(typeEvt As String) As Color
        Select Case typeEvt.ToLower()
            Case "reunion" : Return clrReunionBg
            Case "formation" : Return clrFormationBg
            Case "entretien" : Return clrEntretienBg
            Case "conge" : Return clrCongeBg
            Case "annonce" : Return clrAnnonceBg
            Case Else : Return Color.FromArgb(240, 240, 240)
        End Select
    End Function

    Private Function GetTypeLabel(typeEvt As String) As String
        Select Case typeEvt.ToLower()
            Case "reunion" : Return "Réunion"
            Case "formation" : Return "Formation"
            Case "entretien" : Return "Entretien"
            Case "conge" : Return "Congé"
            Case "annonce" : Return "Annonce"
            Case Else : Return typeEvt
        End Select
    End Function

    ' ══════════════════════════════════════════
    ' RENDER CALENDRIER
    ' ══════════════════════════════════════════
    Private Sub RenderCalendrier()
        Dim friday = _currentMonday.AddDays(4)
        Dim moisFr As String() = {
            "janvier", "février", "mars", "avril", "mai", "juin",
            "juillet", "août", "septembre", "octobre", "novembre", "décembre"}

        Label5.Text = "Semaine du " & _currentMonday.Day & " " &
                      moisFr(_currentMonday.Month - 1) & " au " &
                      friday.Day & " " & moisFr(friday.Month - 1) & " " & friday.Year

        Dim joursFr = {"Lun", "Mar", "Mer", "Jeu", "Ven"}
        For i = 0 To 4
            Dim dayDate = _currentMonday.AddDays(i)
            Dim isToday = dayDate.Date = Date.Today
            With _dayLabels(i)
                .Text = joursFr(i) & " " & dayDate.Day
                .Font = New Font("Segoe UI", 9,
                    If(isToday, FontStyle.Bold, FontStyle.Regular))
                .ForeColor = If(isToday, clrBlueAccent, clrMuted)
                .BackColor = If(isToday, Color.FromArgb(235, 242, 255), Color.White)
                .TextAlign = ContentAlignment.MiddleCenter
            End With
        Next

        DrawHeurePanel()
        For i = 0 To 4
            DrawDayPanel(_dayPanels(i), _currentMonday.AddDays(i))
        Next
    End Sub

    ' ══════════════════════════════════════════
    ' DESSIN PANEL HEURES
    ' ══════════════════════════════════════════
    Private Sub DrawHeurePanel()
        _heurePanel.Controls.Clear()
        _heurePanel.BackColor = Color.FromArgb(248, 250, 252)
        _heurePanel.Height = 770

        Dim heures = {"08:00", "09:00", "10:00", "11:00", "12:00",
                      "13:00", "14:00", "15:00", "16:00", "17:00", "18:00"}

        For i = 0 To heures.Length - 1
            Dim sep As New Panel()
            sep.Size = New Size(_heurePanel.Width, 1)
            sep.Location = New Point(0, i * 70)
            sep.BackColor = clrBorder
            _heurePanel.Controls.Add(sep)

            Dim lbl As New Label()
            lbl.Text = heures(i)
            lbl.Font = New Font("Segoe UI", 8, FontStyle.Regular)
            lbl.ForeColor = clrMuted
            lbl.Size = New Size(_heurePanel.Width, 70)
            lbl.Location = New Point(0, i * 70 + 2)
            lbl.TextAlign = ContentAlignment.TopCenter
            lbl.BackColor = Color.Transparent
            _heurePanel.Controls.Add(lbl)
        Next
    End Sub

    ' ══════════════════════════════════════════
    ' DESSIN COLONNE JOUR
    ' ══════════════════════════════════════════
    Private Sub DrawDayPanel(panel As Panel, dayDate As Date)
        panel.Controls.Clear()
        panel.BackColor = Color.White
        panel.Height = 770

        For i = 0 To 10
            Dim sep As New Panel()
            sep.Size = New Size(panel.Width, 1)
            sep.Location = New Point(0, i * 70)
            sep.BackColor = Color.FromArgb(240, 243, 248)
            sep.Anchor = AnchorStyles.Left Or AnchorStyles.Right Or AnchorStyles.Top
            panel.Controls.Add(sep)
        Next

        Dim dayEvents = _events.Where(
        Function(ev) ev.DateDebut.Date = dayDate.Date).ToList()

        For i = 0 To dayEvents.Count - 1
            Dim ev = dayEvents(i)
            Dim startY = HeuresToPixels(ev.HeureDebut)
            Dim height = CalcHauteurEvenement(ev.HeureDebut, ev.HeureFin)

            Dim evColor = GetEventColor(ev.TypeEvt)
            Dim evBg = GetEventBgColor(ev.TypeEvt)

            ' ── Détecter chevauchements ──
            Dim overlappingEvents = dayEvents.Where(Function(other)
                                                        Return other.Id <> ev.Id AndAlso
                   other.HeureDebut = ev.HeureDebut
                                                    End Function).ToList()

            Dim colWidth As Integer
            Dim colX As Integer

            If overlappingEvents.Count > 0 Then
                ' Diviser en deux colonnes
                colWidth = (panel.Width - 12) \ 2
                ' Trouver la position de cet événement parmi les chevauchants
                Dim allOverlapping = dayEvents.Where(Function(other)
                                                         Return other.HeureDebut = ev.HeureDebut
                                                     End Function).ToList()
                Dim pos = allOverlapping.IndexOf(ev)
                colX = 5 + pos * colWidth
            Else
                colWidth = panel.Width - 10
                colX = 5
            End If

            Dim evPanel As New Panel()
            evPanel.Size = New Size(colWidth - 2, height - 2)
            evPanel.Location = New Point(colX, startY + 2)
            evPanel.BackColor = evBg
            evPanel.Cursor = Cursors.Hand
            evPanel.Tag = ev.Id

            Dim capturedColor = evColor
            Dim capturedBg = evBg

            AddHandler evPanel.Paint,
            Sub(s As Object, pe As PaintEventArgs)
                pe.Graphics.FillRectangle(
                    New SolidBrush(capturedColor),
                    New Rectangle(0, 0, 4, CType(s, Panel).Height))
            End Sub

            Dim lblTitre As New Label()
            lblTitre.Text = ev.Titre
            lblTitre.Font = New Font("Segoe UI", 8, FontStyle.Bold)
            lblTitre.ForeColor = evColor
            lblTitre.Location = New Point(8, 4)
            lblTitre.Size = New Size(evPanel.Width - 12, 16)
            lblTitre.AutoEllipsis = True
            lblTitre.BackColor = Color.Transparent
            lblTitre.Cursor = Cursors.Hand
            lblTitre.Tag = ev.Id
            AddHandler lblTitre.Click, AddressOf EventClick
            evPanel.Controls.Add(lblTitre)

            If height > 40 Then
                Dim lblHeure As New Label()
                lblHeure.Text = ev.HeureDebut & " – " & ev.HeureFin
                lblHeure.Font = New Font("Segoe UI", 7.5F, FontStyle.Regular)
                lblHeure.ForeColor = Color.FromArgb(150, evColor.R, evColor.G, evColor.B)
                lblHeure.Location = New Point(8, 22)
                lblHeure.Size = New Size(evPanel.Width - 12, 14)
                lblHeure.BackColor = Color.Transparent
                lblHeure.Cursor = Cursors.Hand
                lblHeure.Tag = ev.Id
                AddHandler lblHeure.Click, AddressOf EventClick
                evPanel.Controls.Add(lblHeure)
            End If

            AddHandler evPanel.MouseEnter,
            Sub(s As Object, me2 As EventArgs)
                CType(s, Panel).BackColor = ControlPaint.Light(capturedBg, 0.3F)
            End Sub
            AddHandler evPanel.MouseLeave,
            Sub(s As Object, me2 As EventArgs)
                CType(s, Panel).BackColor = capturedBg
            End Sub

            AddHandler evPanel.Click, AddressOf EventClick
            panel.Controls.Add(evPanel)
        Next
    End Sub

    ' ══════════════════════════════════════════
    ' CLIC ÉVÉNEMENT
    ' ══════════════════════════════════════════
    Private Sub EventClick(sender As Object, e As EventArgs)
        Dim id As Integer = CInt(CType(sender, Control).Tag)
        ShowDetailEvent(id)
    End Sub

    Private Sub ShowDetailEvent(id As Integer)
        Dim ev = _events.FirstOrDefault(Function(x) x.Id = id)
        If ev Is Nothing Then Exit Sub

        Dim label = GetTypeLabel(ev.TypeEvt)
        Dim msg = "╔══ " & label.ToUpper() & " ══╗" & vbCrLf &
                  "Titre        : " & ev.Titre & vbCrLf &
                  "Date         : " & ev.DateDebut.ToString("dd/MM/yyyy") & vbCrLf &
                  "Horaire      : " & ev.HeureDebut & " — " & ev.HeureFin & vbCrLf &
                  "Destinataires: " & ev.Destinataires & vbCrLf &
                  If(ev.Description <> "",
                     "Description  : " & ev.Description & vbCrLf, "") &
                  "Source       : " & ev.Source

        If ev.Source = "Manuel" Then
            Dim rep = MessageBox.Show(msg & vbCrLf & vbCrLf &
                      "Voulez-vous supprimer cet événement ?",
                      "Détail — " & label,
                      MessageBoxButtons.YesNo, MessageBoxIcon.Information)
            If rep = DialogResult.Yes Then SupprimerEvenement(id)
        Else
            MessageBox.Show(msg, "Détail — " & label,
                MessageBoxButtons.OK, MessageBoxIcon.Information)
        End If
    End Sub

    ' ══════════════════════════════════════════
    ' SUPPRIMER ÉVÉNEMENT
    ' ══════════════════════════════════════════
    Private Sub SupprimerEvenement(id As Integer)
        _events.RemoveAll(Function(x) x.Id = id)
        Try
            If id > 10000 Then
                Using conn = ConnexionBD.GetConnection()
                    Dim cmd As New NpgsqlCommand(
                        "DELETE FROM Evenement WHERE id_evenement = @id", conn)
                    cmd.Parameters.AddWithValue("@id", id - 10000)
                    cmd.ExecuteNonQuery()
                End Using
            End If
        Catch
        End Try
        RenderCalendrier()
        MessageBox.Show("Événement supprimé ✔", "Succès",
            MessageBoxButtons.OK, MessageBoxIcon.Information)
    End Sub

    ' ══════════════════════════════════════════
    ' NAVIGATION SEMAINES
    ' ══════════════════════════════════════════
    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        _currentMonday = _currentMonday.AddDays(-7)
        ChargerTousEvenements()
        RenderCalendrier()
    End Sub

    Private Sub Button6_Click(sender As Object, e As EventArgs) Handles Button6.Click
        _currentMonday = _currentMonday.AddDays(7)
        ChargerTousEvenements()
        RenderCalendrier()
    End Sub

    ' ══════════════════════════════════════════
    ' BOUTON + AJOUTER ÉVÉNEMENT
    ' ══════════════════════════════════════════
    Private Sub Button7_Click(sender As Object, e As EventArgs) Handles Button7.Click
        Dim frm As New nouvel_eve()
        If frm.ShowDialog() = DialogResult.OK Then
            ChargerTousEvenements()
            RenderCalendrier()
        End If
    End Sub

    ' ══════════════════════════════════════════
    ' NAVIGATION PRINCIPALE
    ' ══════════════════════════════════════════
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

    Private Sub Label4_Click(sender As Object, e As EventArgs) Handles Label4.Click
    End Sub

End Class