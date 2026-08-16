' ============================================================
'  BIOSPHÈRE RH — Classes\Session.vb
'  Données de l'utilisateur connecté (partagées globalement)
' ============================================================

Imports System.Security.Cryptography
Imports System.Text
Imports Npgsql

Public Class Session
    Public Shared IdUtilisateur As Integer
    Public Shared Nom As String
    Public Shared Prenom As String
    Public Shared Email As String
    Public Shared Role As String   ' Admin / ResponsableRH / Employe
    Public Shared IdEmploye As Integer
    Public Shared Matricule As String
    Public Shared IdResponsable As Integer

    Public Shared Sub Vider()
        IdUtilisateur = 0
        Nom = ""
        Prenom = ""
        Email = ""
        Role = ""
        IdEmploye = 0
        Matricule = ""
        IdResponsable = 0
    End Sub

    Public Shared ReadOnly Property NomComplet As String
        Get
            Return Prenom & " " & Nom
        End Get
    End Property

    Public Shared ReadOnly Property EstRH As Boolean
        Get
            Return Role = "ResponsableRH" OrElse Role = "Admin"
        End Get
    End Property
End Class


