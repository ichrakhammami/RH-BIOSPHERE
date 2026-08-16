Imports Npgsql
Imports System.Drawing

Public Class FrmConges

    ' ============================
    ' Couleurs utilisées
    ' ============================
    Private ReadOnly clrNavy As Color = Color.FromArgb(26, 42, 74)
    Private ReadOnly clrText As Color = Color.FromArgb(26, 42, 74)
    Private ReadOnly clrAttenteBg As Color = Color.FromArgb(255, 243, 205)
    Private ReadOnly clrAttenteFg As Color = Color.FromArgb(133, 100, 4)
    Private ReadOnly clrValideBg As Color = Color.FromArgb(212, 237, 218)
    Private ReadOnly clrValideFg As Color = Color.FromArgb(21, 87, 36)
    Private ReadOnly clrRefusBg As Color = Color.FromArgb(248, 215, 218)
    Private ReadOnly clrRefusFg As Color = Color.FromArgb(114, 28, 36)
    Private ReadOnly clrPanelBorder As Color = Color.FromArgb(200, 216, 240)

    ' ============================
    ' LOAD
    ' ============================
    Private Sub FrmConges_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.BackColor = Color.FromArgb(234, 242, 251)
        ChargerConges()
        ChargerEmployesPourCombo()
        InitialiserTypeConge()
    End Sub

    ' ============================
    ' CHARGER EMPLOYÉS COMBO
    ' ============================
    Private Sub ChargerEmployesPourCombo()
        Try
            Using conn = ConnexionBD.GetConnection()
                Dim da As New NpgsqlDataAdapter(
                    "SELECT e.id_employe, u.nom || ' ' || u.prenom AS nom_complet
                     FROM Employe e
                     JOIN Utilisateur u ON u.id_utilisateur = e.id_utilisateur
                     ORDER BY u.nom", conn)
                Dim dt As New DataTable()
                da.Fill(dt)

                ' Ajouter ligne vide au début
                Dim rowVide As DataRow = dt.NewRow()
                rowVide("id_employe") = DBNull.Value
                rowVide("nom_complet") = "-- Sélectionner un employé --"
                dt.Rows.InsertAt(rowVide, 0)

                CmbEmploye.DataSource = dt
                CmbEmploye.DisplayMember = "nom_complet"
                CmbEmploye.ValueMember = "id_employe"
                CmbEmploye.SelectedIndex = 0
            End Using
        Catch ex As Exception
            MessageBox.Show("Erreur chargement employés : " & ex.Message)
        End Try
    End Sub

    ' ============================
    ' INIT TYPE CONGÉ
    ' ============================
    Private Sub InitialiserTypeConge()
        ComboBoxtypeconge.Items.Clear()
        ComboBoxtypeconge.Items.AddRange({
            "-- Sélectionner --",
            "Annuel",
            "Maladie",
            "Exceptionnel",
            "Maternité",
            "Sans solde"
        })
        ComboBoxtypeconge.SelectedIndex = 0
    End Sub

    ' ============================
    ' SOLDE AUTO AU CHOIX EMPLOYÉ
    ' ============================
    Private Sub CmbEmploye_SelectedIndexChanged(sender As Object, e As EventArgs) Handles CmbEmploye.SelectedIndexChanged
        TxtSolde.Text = ""
        If CmbEmploye.SelectedIndex <= 0 Then Exit Sub  ' ← ligne vide sélectionnée

        Try
            ' ← Récupérer l'id correctement depuis le DataRowView
            Dim row As DataRowView = CType(CmbEmploye.SelectedItem, DataRowView)
            If row Is Nothing OrElse IsDBNull(row("id_employe")) Then Exit Sub
            Dim idEmploye As Integer = CInt(row("id_employe"))

            Using conn = ConnexionBD.GetConnection()
                Dim cmd As New NpgsqlCommand(
                "SELECT solde_conge FROM Employe WHERE id_employe = @id", conn)
                cmd.Parameters.AddWithValue("@id", idEmploye)
                Dim solde = cmd.ExecuteScalar()
                If solde IsNot Nothing AndAlso Not IsDBNull(solde) Then
                    TxtSolde.Text = solde.ToString()
                Else
                    TxtSolde.Text = "0"
                End If
            End Using
        Catch ex As Exception
            MessageBox.Show("Erreur solde : " & ex.Message)
        End Try
    End Sub

    ' ============================
    ' CALCUL JOURS AUTO
    ' ============================
    Private Sub DateDebut_ValueChanged(sender As Object, e As EventArgs) Handles DateDebut.ValueChanged
        CalculerJours()
    End Sub

    Private Sub DateFin_ValueChanged(sender As Object, e As EventArgs) Handles DateFin.ValueChanged
        CalculerJours()
    End Sub

    Private Sub CalculerJours()
        Dim jours As Integer = (DateFin.Value.Date - DateDebut.Value.Date).Days + 1
        If jours > 0 Then
            TxtNbJours.Text = jours.ToString()
        Else
            TxtNbJours.Text = "0"
        End If
    End Sub

    ' ============================
    ' ENREGISTRER NOUVELLE DEMANDE
    ' ============================
    Private Sub Buttonenre_Click(sender As Object, e As EventArgs) Handles Buttonenre.Click
        ' Validations
        If CmbEmploye.SelectedValue Is Nothing OrElse IsDBNull(CmbEmploye.SelectedValue) Then
            MessageBox.Show("Veuillez sélectionner un employé.", "Champ requis",
                MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        If ComboBoxtypeconge.SelectedIndex = 0 Then
            MessageBox.Show("Veuillez sélectionner un type de congé.", "Champ requis",
                MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        If DateFin.Value.Date < DateDebut.Value.Date Then
            MessageBox.Show("La date de fin doit être après la date de début.", "Date invalide",
                MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        Dim nbJours As Integer = CInt(TxtNbJours.Text)
        If nbJours <= 0 Then
            MessageBox.Show("Nombre de jours invalide.", "Erreur",
                MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        ' Vérifier solde suffisant
        Dim solde As Decimal = 0
        If Decimal.TryParse(TxtSolde.Text, solde) Then
            If nbJours > solde Then
                Dim rep = MessageBox.Show(
                    "Le nombre de jours demandé (" & nbJours & ") dépasse le solde disponible (" & solde & ")." &
                    vbCrLf & "Voulez-vous continuer quand même ?",
                    "Solde insuffisant", MessageBoxButtons.YesNo, MessageBoxIcon.Warning)
                If rep = DialogResult.No Then Exit Sub
            End If
        End If

        Try
            Using conn = ConnexionBD.GetConnection()
                Dim cmd As New NpgsqlCommand(
                    "INSERT INTO DemandeConge (id_employe, type_conge, date_debut, date_fin, nombre_jours, motif, statut)
                     VALUES (@idEmp, @type, @debut, @fin, @jours, @motif, 'En attente')", conn)

                cmd.Parameters.AddWithValue("@idEmp", CInt(CmbEmploye.SelectedValue))
                cmd.Parameters.AddWithValue("@type", ComboBoxtypeconge.SelectedItem.ToString())
                cmd.Parameters.AddWithValue("@debut", DateDebut.Value.Date)
                cmd.Parameters.AddWithValue("@fin", DateFin.Value.Date)
                cmd.Parameters.AddWithValue("@jours", nbJours)
                cmd.Parameters.AddWithValue("@motif",
                    If(TextBoxmotif.Text.Trim() = "", DBNull.Value, TextBoxmotif.Text.Trim()))
                cmd.ExecuteNonQuery()
            End Using

            MessageBox.Show("✔ Demande enregistrée avec succès !", "Succès",
                MessageBoxButtons.OK, MessageBoxIcon.Information)

            ResetFormulaireNouvelledemande()
            ChargerConges()
            TabControl1.SelectedIndex = 0  ' ← retour à l'onglet liste

        Catch ex As Exception
            MessageBox.Show("Erreur enregistrement : " & ex.Message, "Erreur",
                MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' ============================
    ' ANNULER
    ' ============================
    Private Sub Buttonann_Click(sender As Object, e As EventArgs) Handles Buttonann.Click
        ResetFormulaireNouvelledemande()
        TabControl1.SelectedIndex = 0  ' ← retour à l'onglet liste
    End Sub

    ' ============================
    ' RESET FORMULAIRE
    ' ============================
    Private Sub ResetFormulaireNouvelledemande()
        CmbEmploye.SelectedIndex = 0
        TxtSolde.Text = ""
        ComboBoxtypeconge.SelectedIndex = 0
        DateDebut.Value = DateTime.Now
        DateFin.Value = DateTime.Now
        TxtNbJours.Text = ""
        TextBoxmotif.Text = ""
    End Sub

    ' ============================
    ' CHARGER DONNÉES LISTE
    ' ============================
    Private Sub ChargerConges()
        Try
            Using conn = ConnexionBD.GetConnection()
                Dim query As String = "
                    SELECT
                        d.id_demande,
                        e.matricule,
                        u.nom || ' ' || u.prenom AS employe,
                        d.type_conge AS type,
                        TO_CHAR(d.date_debut,'DD/MM/YY') AS du,
                        TO_CHAR(d.date_fin,'DD/MM/YY') AS au,
                        d.nombre_jours AS jours,
                        e.solde_conge AS solde,
                        d.statut
                    FROM DemandeConge d
                    JOIN Employe e ON e.id_employe = d.id_employe
                    JOIN Utilisateur u ON u.id_utilisateur = e.id_utilisateur
                    ORDER BY CASE d.statut WHEN 'En attente' THEN 0 ELSE 1 END, d.date_debut DESC"

                Dim da As New NpgsqlDataAdapter(query, conn)
                Dim dt As New DataTable()
                da.Fill(dt)

                DataGridView1.Columns.Clear()
                DataGridView1.DataSource = dt

                StylerDGV()
                ConfigurerColonnes()
                AjouterColonneAction()

                Dim nbAttente As Integer = 0
                For Each row As DataRow In dt.Rows
                    If row("statut").ToString() = "En attente" Then nbAttente += 1
                Next
                If nbAttente > 0 Then
                    LblCompteur.Text = "  ⚠  " & nbAttente & " demande(s) en attente de validation"
                    LblCompteur.ForeColor = Color.FromArgb(133, 100, 4)
                    PanelCompteur.BackColor = Color.FromArgb(255, 243, 205)
                Else
                    LblCompteur.Text = "  ✓  Aucune demande en attente"
                    LblCompteur.ForeColor = Color.FromArgb(21, 87, 36)
                    PanelCompteur.BackColor = Color.FromArgb(212, 237, 218)
                End If
            End Using
        Catch ex As Exception
            MessageBox.Show("Erreur : " & ex.Message, "Erreur",
                MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' ============================
    ' STYLER DATAGRIDVIEW
    ' ============================
    Private Sub StylerDGV()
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
            .MultiSelect = False
            .AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None
            .RowTemplate.Height = 42
            .ColumnHeadersHeight = 44
            .ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing
            .DefaultCellStyle.WrapMode = DataGridViewTriState.False
            .ScrollBars = ScrollBars.Both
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

    ' ============================
    ' CONFIGURER COLONNES
    ' ============================
    Private Sub ConfigurerColonnes()
        If DataGridView1.Columns.Contains("id_demande") Then
            DataGridView1.Columns("id_demande").Visible = False
        End If

        Dim defs As New Dictionary(Of String, (header As String, width As Integer))
        defs("matricule") = ("Matricule", 100)
        defs("employe") = ("Employé", 160)
        defs("type") = ("Type", 120)
        defs("du") = ("Du", 85)
        defs("au") = ("Au", 85)
        defs("jours") = ("Jours", 65)
        defs("solde") = ("Solde", 65)
        defs("statut") = ("Statut", 115)

        For Each kv In defs
            If DataGridView1.Columns.Contains(kv.Key) Then
                DataGridView1.Columns(kv.Key).HeaderText = kv.Value.header
                DataGridView1.Columns(kv.Key).Width = kv.Value.width
                DataGridView1.Columns(kv.Key).AutoSizeMode = DataGridViewAutoSizeColumnMode.None
            End If
        Next

        For Each col As String In {"du", "au", "jours", "solde"}
            If DataGridView1.Columns.Contains(col) Then
                DataGridView1.Columns(col).DefaultCellStyle.Alignment =
                    DataGridViewContentAlignment.MiddleCenter
            End If
        Next
    End Sub

    ' ============================
    ' COLONNE ACTION
    ' ============================
    Private Sub AjouterColonneAction()
        If DataGridView1.Columns.Contains("col_actions") Then
            DataGridView1.Columns.Remove("col_actions")
        End If

        Dim colAct As New DataGridViewTextBoxColumn()
        colAct.Name = "col_actions"
        colAct.HeaderText = "Action"
        colAct.Width = 175
        colAct.AutoSizeMode = DataGridViewAutoSizeColumnMode.None
        colAct.ReadOnly = True
        DataGridView1.Columns.Add(colAct)
    End Sub

    ' ============================
    ' RECTANGLES BOUTONS
    ' ============================
    Private Function GetValiderRect(cb As Rectangle) As Rectangle
        Return New Rectangle(cb.X + 6, cb.Y + (cb.Height - 26) \ 2, 75, 26)
    End Function

    Private Function GetRefuserRect(cb As Rectangle) As Rectangle
        Return New Rectangle(cb.X + 90, cb.Y + (cb.Height - 26) \ 2, 75, 26)
    End Function

    ' ============================
    ' CELL PAINTING
    ' ============================
    Private Sub DataGridView1_CellPainting(sender As Object, e As DataGridViewCellPaintingEventArgs) Handles DataGridView1.CellPainting
        If e.RowIndex < 0 OrElse e.ColumnIndex < 0 Then Exit Sub

        Dim colName As String = DataGridView1.Columns(e.ColumnIndex).Name.ToLower()

        If colName = "statut" Then
            If e.Value Is Nothing Then Exit Sub
            e.PaintBackground(e.ClipBounds, True)
            Dim statut As String = e.Value.ToString().Trim()
            Dim bgC As Color, fgC As Color
            Select Case statut
                Case "En attente" : bgC = clrAttenteBg : fgC = clrAttenteFg
                Case "Validé" : bgC = clrValideBg : fgC = clrValideFg
                Case "Refusé" : bgC = clrRefusBg : fgC = clrRefusFg
                Case Else : bgC = Color.Transparent : fgC = clrText
            End Select

            Dim fnt As New Font("Segoe UI", 8.5F, FontStyle.Bold)
            Dim sz As SizeF = e.Graphics.MeasureString(statut, fnt)
            Dim bw As Integer = CInt(sz.Width) + 20
            Dim bh As Integer = 22
            Dim bx As Integer = e.CellBounds.X + (e.CellBounds.Width - bw) \ 2
            Dim by As Integer = e.CellBounds.Y + (e.CellBounds.Height - bh) \ 2
            e.Graphics.SmoothingMode = Drawing2D.SmoothingMode.AntiAlias

            Using br As New SolidBrush(bgC)
                e.Graphics.FillEllipse(br, New Rectangle(bx, by, bh, bh))
                e.Graphics.FillEllipse(br, New Rectangle(bx + bw - bh, by, bh, bh))
                e.Graphics.FillRectangle(br, New Rectangle(bx + bh \ 2, by, bw - bh, bh))
            End Using
            Using br As New SolidBrush(fgC)
                Dim sf As New StringFormat() With {
                    .Alignment = StringAlignment.Center,
                    .LineAlignment = StringAlignment.Center}
                e.Graphics.DrawString(statut, fnt, br, New RectangleF(bx, by, bw, bh), sf)
            End Using
            fnt.Dispose()
            e.Handled = True
            Exit Sub
        End If

        If colName = "col_actions" Then
            e.PaintBackground(e.ClipBounds, True)
            e.Graphics.SmoothingMode = Drawing2D.SmoothingMode.AntiAlias

            Dim statutVal As String = DataGridView1.Rows(e.RowIndex).Cells("statut").Value.ToString().Trim()

            If statutVal = "En attente" Then
                Dim btnV As Rectangle = GetValiderRect(e.CellBounds)
                Dim btnR As Rectangle = GetRefuserRect(e.CellBounds)

                Using br As New SolidBrush(Color.FromArgb(40, 167, 69))
                    e.Graphics.FillRectangle(br, btnV)
                End Using
                Using br As New SolidBrush(Color.White)
                    Dim fnt As New Font("Segoe UI", 8.5F, FontStyle.Bold)
                    e.Graphics.DrawString("✓ Valider", fnt, br, btnV,
                        New StringFormat With {
                            .Alignment = StringAlignment.Center,
                            .LineAlignment = StringAlignment.Center})
                    fnt.Dispose()
                End Using

                Using br As New SolidBrush(Color.FromArgb(220, 53, 69))
                    e.Graphics.FillRectangle(br, btnR)
                End Using
                Using br As New SolidBrush(Color.White)
                    Dim fnt As New Font("Segoe UI", 8.5F, FontStyle.Bold)
                    e.Graphics.DrawString("✗ Refuser", fnt, br, btnR,
                        New StringFormat With {
                            .Alignment = StringAlignment.Center,
                            .LineAlignment = StringAlignment.Center})
                    fnt.Dispose()
                End Using
            Else
                Using br As New SolidBrush(Color.Gray)
                    Dim fnt As New Font("Segoe UI", 13.0F)
                    e.Graphics.DrawString("—", fnt, br, e.CellBounds,
                        New StringFormat With {
                            .Alignment = StringAlignment.Center,
                            .LineAlignment = StringAlignment.Center})
                    fnt.Dispose()
                End Using
            End If

            e.Handled = True
        End If
    End Sub

    ' ============================
    ' CLIC SOURIS
    ' ============================
    Private Sub DataGridView1_CellMouseClick(sender As Object, e As DataGridViewCellMouseEventArgs) Handles DataGridView1.CellMouseClick
        If e.RowIndex < 0 OrElse
           DataGridView1.Columns(e.ColumnIndex).Name <> "col_actions" Then Exit Sub

        Dim statutVal = DataGridView1.Rows(e.RowIndex).Cells("statut").Value.ToString().Trim()
        If statutVal <> "En attente" Then Exit Sub

        Dim cellBounds As Rectangle = DataGridView1.GetCellDisplayRectangle(e.ColumnIndex, e.RowIndex, False)
        Dim clickPt As New Point(cellBounds.X + e.X, cellBounds.Y + e.Y)

        Dim idDemande As Integer = Convert.ToInt32(DataGridView1.Rows(e.RowIndex).Cells("id_demande").Value)
        Dim employe As String = DataGridView1.Rows(e.RowIndex).Cells("employe").Value.ToString()

        If GetValiderRect(cellBounds).Contains(clickPt) Then
            If MessageBox.Show("Valider la demande de " & employe & " ?", "Confirmation",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
                ChangerStatut(idDemande, "Validé")
            End If
        ElseIf GetRefuserRect(cellBounds).Contains(clickPt) Then
            If MessageBox.Show("Refuser la demande de " & employe & " ?", "Confirmation",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning) = DialogResult.Yes Then
                ChangerStatut(idDemande, "Refusé")
            End If
        End If
    End Sub

    ' ============================
    ' CHANGER STATUT EN BASE
    ' ============================
    Private Sub ChangerStatut(idDemande As Integer, decision As String)
        Try
            Using conn = ConnexionBD.GetConnection()
                Dim cmd As New NpgsqlCommand("SELECT sp_ValiderConge(@id, @dec, @com)", conn)
                cmd.Parameters.AddWithValue("@id", idDemande)
                cmd.Parameters.AddWithValue("@dec", decision)
                cmd.Parameters.AddWithValue("@com", "")
                cmd.ExecuteScalar()
            End Using
            MessageBox.Show("Statut mis à jour avec succès.", "Succès",
                MessageBoxButtons.OK, MessageBoxIcon.Information)
            ChargerConges()
        Catch ex As Exception
            MessageBox.Show("Erreur : " & ex.Message, "Erreur",
                MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' ============================
    ' NAVIGATION
    ' ============================
    Private Sub Panel1_Paint(sender As Object, e As PaintEventArgs) Handles Panel1.Paint
    End Sub

    Private Sub Button_bord_Click(sender As Object, e As EventArgs) Handles Button_bord.Click
        Dim dashboard As New FrmDashboard() : dashboard.Show() : Me.Hide()
    End Sub
    Private Sub Button_emp_Click(sender As Object, e As EventArgs) Handles Button_emp.Click
        Dim dashboard As New FrmEmployes() : dashboard.Show() : Me.Hide()
    End Sub
    Private Sub Button_conge_Click(sender As Object, e As EventArgs) Handles Button_conge.Click
        Dim dashboard As New FrmConges() : dashboard.Show() : Me.Hide()
    End Sub
    Private Sub Button_rec_Click(sender As Object, e As EventArgs) Handles Button_rec.Click
        Dim dashboard As New FrmRecrutement() : dashboard.Show() : Me.Hide()
    End Sub
    Private Sub Button_paie_Click(sender As Object, e As EventArgs) Handles Button_paie.Click
        Dim dashboard As New FrmPaie() : dashboard.Show() : Me.Hide()
    End Sub
    Private Sub Button_poi_Click(sender As Object, e As EventArgs) Handles Button_poi.Click
        Dim dashboard As New Frmpointage() : dashboard.Show() : Me.Hide()
    End Sub
    Private Sub Button_forma_Click(sender As Object, e As EventArgs) Handles Button_forma.Click
        Dim dashboard As New FrmFormation() : dashboard.Show() : Me.Hide()
    End Sub
    Private Sub Button_comm_Click(sender As Object, e As EventArgs) Handles Button_comm.Click
        Dim dashboard As New FrmCommunication() : dashboard.Show() : Me.Hide()
    End Sub
    Private Sub Button5_Click(sender As Object, e As EventArgs) Handles Button5.Click
        Dim rep = MessageBox.Show("Voulez-vous vous déconnecter ?", "Déconnexion",
            MessageBoxButtons.YesNo, MessageBoxIcon.Question)
        If rep = DialogResult.Yes Then
            Dim frm As New FrmLogin() : frm.Show() : Me.Close()
        End If
    End Sub
    Private Sub TabPage1_Click(sender As Object, e As EventArgs) Handles TabPage1.Click
    End Sub

    Private Sub Button8_Click(sender As Object, e As EventArgs) Handles Button8.Click
        Dim frm As New FrmCalendrier() : frm.Show() : Me.Hide()
    End Sub
End Class