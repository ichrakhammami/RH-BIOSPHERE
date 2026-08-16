Imports System.Security.Cryptography
Imports System.Text
Imports Npgsql

Public Class Utilitaires

    Public Shared Function HashSHA256(motDePasse As String) As String
        Using sha256 As SHA256 = SHA256.Create()
            Dim bytes As Byte() = sha256.ComputeHash(Encoding.UTF8.GetBytes(motDePasse))
            Dim sb As New StringBuilder()
            For Each b As Byte In bytes
                sb.Append(b.ToString("x2"))
            Next
            Return sb.ToString()
        End Using
    End Function

    Public Shared Function FormatDate(d As Date) As String
        Return d.ToString("dd/MM/yyyy")
    End Function

    Public Shared Function FormatMontant(montant As Decimal) As String
        Return montant.ToString("N3") & " TND"
    End Function

    Public Shared Function GenererMatricule() As String
        Dim maxNum As Integer = 0
        Try
            Using conn = ConnexionBD.GetConnection()
                Dim cmd As New NpgsqlCommand(
                    "SELECT COALESCE(MAX(CAST(SUBSTRING(matricule FROM 5) AS INTEGER)), 0) FROM Employe", conn)
                Dim result = cmd.ExecuteScalar()
                If result IsNot DBNull.Value AndAlso result IsNot Nothing Then
                    maxNum = CInt(result)
                End If
            End Using
        Catch
        End Try
        Return "EMP-" & (maxNum + 1).ToString("D3")
    End Function

End Class