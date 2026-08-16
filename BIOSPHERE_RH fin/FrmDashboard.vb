Imports Npgsql
Imports System.Drawing

Public Class FrmDashboard

    ' Classe pour stocker les données des ListBox
    Public Class ItemDashboard
        Public Property Nom As String
        Public Property Statut As String
        Public Property Poste As String ' seulement pour candidatures
    End Class

    Private Sub FrmDashboard_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        ' Tester connexion
        If Not ConnexionBD.TesterConnexion() Then
            Exit Sub
        End If

        ' Paramètres ListBox pour style personnalisé
        lstConges.DrawMode = DrawMode.OwnerDrawFixed
        lstCandidatures.DrawMode = DrawMode.OwnerDrawFixed
        lstConges.ItemHeight = 30
        lstCandidatures.ItemHeight = 35

        ChargerDashboard()

    End Sub

    ' =========================================
    ' DASHBOARD GLOBAL
    ' =========================================
    Private Sub ChargerDashboard()

        Using conn As NpgsqlConnection = ConnexionBD.GetConnection()

            ' EMPLOYÉS ACTIFS
            Dim cmd1 As New NpgsqlCommand("SELECT COUNT(*) FROM employe WHERE statut='Actif'", conn)
            lblEmployes.Text = cmd1.ExecuteScalar().ToString()

            ' CONGÉS EN ATTENTE
            Dim cmd2 As New NpgsqlCommand("SELECT COUNT(*) FROM demandeconge WHERE statut='En attente'", conn)
            lblConges.Text = cmd2.ExecuteScalar().ToString()

            ' CANDIDATURES
            Dim cmd3 As New NpgsqlCommand("SELECT COUNT(*) FROM candidat", conn)
            lblCandidatures.Text = cmd3.ExecuteScalar().ToString()

            ' FORMATIONS PLANIFIÉES
            Dim cmd4 As New NpgsqlCommand("SELECT COUNT(*) FROM formation WHERE statut='Planifiée'", conn)
            lblFormations.Text = cmd4.ExecuteScalar().ToString()

        End Using

        ChargerCongesRecents()
        ChargerCandidatures()

    End Sub

    ' =========================================
    ' CONGÉS RÉCENTS
    ' =========================================
    Private Sub ChargerCongesRecents()

        Using conn As NpgsqlConnection = ConnexionBD.GetConnection()

            Dim cmd As New NpgsqlCommand("
                SELECT u.nom, d.statut
                FROM demandeconge d
                JOIN employe e ON d.id_employe = e.id_employe
                JOIN utilisateur u ON e.id_utilisateur = u.id_utilisateur
                ORDER BY d.date_soumission DESC
                LIMIT 5", conn)

            Dim reader = cmd.ExecuteReader()

            lstConges.Items.Clear()

            While reader.Read()
                lstConges.Items.Add(New ItemDashboard With {
                    .Nom = reader("nom").ToString(),
                    .Statut = reader("statut").ToString()
                })
            End While

        End Using

    End Sub

    ' =========================================
    ' CANDIDATURES RÉCENTES
    ' =========================================
    Private Sub ChargerCandidatures()

        Using conn As NpgsqlConnection = ConnexionBD.GetConnection()

            Dim cmd As New NpgsqlCommand("
                SELECT nom, poste_vise, statut 
                FROM candidat
                ORDER BY date_candidature DESC 
                LIMIT 5", conn)

            Dim reader = cmd.ExecuteReader()

            lstCandidatures.Items.Clear()

            While reader.Read()
                lstCandidatures.Items.Add(New ItemDashboard With {
                    .Nom = reader("nom").ToString(),
                    .Poste = reader("poste_vise").ToString(),
                    .Statut = reader("statut").ToString()
                })
            End While

        End Using

    End Sub

    ' =========================================
    ' DESSIN PERSONNALISÉ - CONGÉS
    ' =========================================
    Private Sub lstConges_DrawItem(sender As Object, e As DrawItemEventArgs) Handles lstConges.DrawItem
        If e.Index < 0 Then Return

        Dim item As ItemDashboard = CType(lstConges.Items(e.Index), ItemDashboard)
        e.DrawBackground()

        ' Nom
        e.Graphics.DrawString(item.Nom, New Font("Segoe UI", 10, FontStyle.Bold),
                          Brushes.Black, 10, e.Bounds.Top + 5)

        ' Badge couleur — mêmes couleurs que FrmConges
        Dim badgeColor As Color
        Dim textColor As Color

        Select Case item.Statut
            Case "Validé"
                badgeColor = Color.FromArgb(212, 237, 218)  ' clrValideBg
                textColor = Color.FromArgb(21, 87, 36)       ' clrValideFg
            Case "Refusé"
                badgeColor = Color.FromArgb(248, 215, 218)  ' clrRefusBg
                textColor = Color.FromArgb(114, 28, 36)      ' clrRefusFg
            Case "En attente"
                badgeColor = Color.FromArgb(255, 243, 205)  ' clrAttenteBg
                textColor = Color.FromArgb(133, 100, 4)      ' clrAttenteFg
            Case Else
                badgeColor = Color.LightGray
                textColor = Color.Black
        End Select

        Dim rect As New Rectangle(e.Bounds.Right - 110, e.Bounds.Top + 5, 100, 20)
        e.Graphics.SmoothingMode = Drawing2D.SmoothingMode.AntiAlias

        ' Fond arrondi (pill) comme FrmConges
        Dim bh As Integer = rect.Height
        Using br As New SolidBrush(badgeColor)
            e.Graphics.FillEllipse(br, New Rectangle(rect.X, rect.Y, bh, bh))
            e.Graphics.FillEllipse(br, New Rectangle(rect.X + rect.Width - bh, rect.Y, bh, bh))
            e.Graphics.FillRectangle(br, New Rectangle(rect.X + bh \ 2, rect.Y, rect.Width - bh, bh))
        End Using

        ' Texte
        Using br As New SolidBrush(textColor)
            e.Graphics.DrawString(item.Statut,
            New Font("Segoe UI", 8.5F, FontStyle.Bold),
            br, rect,
            New StringFormat With {
                .Alignment = StringAlignment.Center,
                .LineAlignment = StringAlignment.Center})
        End Using

        e.DrawFocusRectangle()
    End Sub

    ' =========================================
    ' DESSIN PERSONNALISÉ - CANDIDATURES
    ' =========================================
    Private Sub lstCandidatures_DrawItem(sender As Object, e As DrawItemEventArgs) Handles lstCandidatures.DrawItem
        If e.Index < 0 Then Return

        Dim item As ItemDashboard = CType(lstCandidatures.Items(e.Index), ItemDashboard)
        e.DrawBackground()

        ' Nom
        e.Graphics.DrawString(item.Nom,
        New Font("Segoe UI", 10, FontStyle.Bold),
        Brushes.Black, 10, e.Bounds.Top + 2)

        ' Poste
        e.Graphics.DrawString(item.Poste,
        New Font("Segoe UI", 9),
        Brushes.Gray, 10, e.Bounds.Top + 18)

        ' Badge couleur — cohérent avec FrmConges
        Dim badgeColor As Color
        Dim textColor As Color

        Select Case item.Statut
            Case "Retenu"
                badgeColor = Color.FromArgb(212, 237, 218)  ' vert doux
                textColor = Color.FromArgb(21, 87, 36)
            Case "Présélectionné"
                badgeColor = Color.FromArgb(255, 243, 205)  ' jaune doux
                textColor = Color.FromArgb(133, 100, 4)
            Case "Refusé"
                badgeColor = Color.FromArgb(248, 215, 218)  ' rouge doux
                textColor = Color.FromArgb(114, 28, 36)
            Case "Reçu"
                badgeColor = Color.FromArgb(229, 231, 235)  ' gris doux
                textColor = Color.FromArgb(55, 65, 81)
            Case "Entretien"
                badgeColor = Color.FromArgb(191, 219, 254)  ' bleu doux
                textColor = Color.FromArgb(30, 64, 175)
            Case Else
                badgeColor = Color.LightGray
                textColor = Color.Black
        End Select

        Dim rect As New Rectangle(e.Bounds.Right - 120, e.Bounds.Top + 8, 110, 20)
        e.Graphics.SmoothingMode = Drawing2D.SmoothingMode.AntiAlias

        ' Fond arrondi (pill)
        Dim bh As Integer = rect.Height
        Using br As New SolidBrush(badgeColor)
            e.Graphics.FillEllipse(br, New Rectangle(rect.X, rect.Y, bh, bh))
            e.Graphics.FillEllipse(br, New Rectangle(rect.X + rect.Width - bh, rect.Y, bh, bh))
            e.Graphics.FillRectangle(br, New Rectangle(rect.X + bh \ 2, rect.Y, rect.Width - bh, bh))
        End Using

        ' Texte
        Using br As New SolidBrush(textColor)
            e.Graphics.DrawString(item.Statut,
            New Font("Segoe UI", 8.5F, FontStyle.Bold),
            br, rect,
            New StringFormat With {
                .Alignment = StringAlignment.Center,
                .LineAlignment = StringAlignment.Center})
        End Using

        e.DrawFocusRectangle()
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Dim dashboard As New FrmDashboard()
        dashboard.Show()
        Me.Hide()
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Dim frm As New FrmEmployes()
        frm.Show()
        Me.Hide()
    End Sub

    Private Sub Button10_Click(sender As Object, e As EventArgs) Handles Button10.Click
        Dim frm As New FrmConges()
        frm.Show()
        Me.Hide()
    End Sub

    Private Sub Button11_Click(sender As Object, e As EventArgs) Handles Button11.Click
        Dim frm As New FrmRecrutement()
        frm.Show()
        Me.Hide()
    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        Dim frm As New FrmPaie()
        frm.Show()
        Me.Hide()
    End Sub

    Private Sub Button9_Click(sender As Object, e As EventArgs) Handles Button9.Click
        Dim frm As New Frmpointage()
        frm.Show()
        Me.Hide()
    End Sub

    Private Sub Button6_Click(sender As Object, e As EventArgs) Handles Button6.Click
        Dim frm As New FrmFormation()
        frm.Show()
        Me.Hide()
    End Sub

    Private Sub Button12_Click(sender As Object, e As EventArgs) Handles Button12.Click
        Dim frm As New FrmCommunication()
        frm.Show()
        Me.Hide()
    End Sub

    Private Sub Button5_Click(sender As Object, e As EventArgs) Handles Button5.Click
        Dim rep = MessageBox.Show("Voulez-vous vous déconnecter ?", "Déconnexion",
            MessageBoxButtons.YesNo, MessageBoxIcon.Question)
        If rep = DialogResult.Yes Then
            Dim frm As New FrmLogin() : frm.Show() : Me.Close()
        End If
    End Sub

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        Try
            Dim save As New SaveFileDialog()
            save.Filter = "CSV (*.csv)|*.csv"
            save.FileName = "Rapport_Dashboard_" & DateTime.Now.ToString("yyyyMMdd_HHmm") & ".csv"

            If save.ShowDialog() = DialogResult.OK Then
                Dim sb As New System.Text.StringBuilder()

                ' ===== EN-TÊTE =====
                sb.AppendLine("BIOSPHÈRE RH — Rapport Tableau de bord")
                sb.AppendLine("Généré le : " & DateTime.Now.ToString("dd/MM/yyyy HH:mm"))
                sb.AppendLine("")

                ' ===== KPI =====
                sb.AppendLine("=== INDICATEURS CLÉS ===")
                sb.AppendLine("Employés Actifs;" & lblEmployes.Text)
                sb.AppendLine("Congés en attente;" & lblConges.Text)
                sb.AppendLine("Candidatures reçues;" & lblCandidatures.Text)
                sb.AppendLine("Formations planifiées;" & lblFormations.Text)
                sb.AppendLine("")

                ' ===== CONGÉS RÉCENTS =====
                sb.AppendLine("=== DEMANDES DE CONGÉ RÉCENTES ===")
                sb.AppendLine("Employé;Statut")
                For Each obj As Object In lstConges.Items
                    Dim item = CType(obj, ItemDashboard)
                    sb.AppendLine(item.Nom & ";" & item.Statut)
                Next
                sb.AppendLine("")

                ' ===== CANDIDATURES RÉCENTES =====
                sb.AppendLine("=== CANDIDATURES RÉCENTES ===")
                sb.AppendLine("Candidat;Poste;Statut")
                For Each obj As Object In lstCandidatures.Items
                    Dim item = CType(obj, ItemDashboard)
                    sb.AppendLine(item.Nom & ";" & item.Poste & ";" & item.Statut)
                Next

                System.IO.File.WriteAllText(save.FileName, sb.ToString(),
                    System.Text.Encoding.UTF8)

                MessageBox.Show("✔ Rapport exporté avec succès !" & vbCrLf & save.FileName,
                    "Export réussi", MessageBoxButtons.OK, MessageBoxIcon.Information)
            End If

        Catch ex As Exception
            MessageBox.Show("Erreur export : " & ex.Message, "Erreur",
                MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub Button8_Click(sender As Object, e As EventArgs) Handles Button8.Click
        Dim frm As New FrmCalendrier()
        frm.Show()
        Me.Hide()
    End Sub
End Class