
Imports Npgsql

Public Class ConnexionBD

    Private Shared ReadOnly _connectionString As String =
        "Host=localhost;" &
        "Port=5432;" &
        "Database=GRH;" &
        "Username=postgres;" &
        "Password=postgres;" &
        "Encoding=UTF8;"

    Public Shared Function GetConnection() As NpgsqlConnection
        Dim conn As New NpgsqlConnection(_connectionString)
        conn.Open()
        Return conn
    End Function

    Public Shared Function TesterConnexion() As Boolean
        Try
            Using conn As NpgsqlConnection = GetConnection()
                Return True
            End Using
        Catch ex As Exception
            MessageBox.Show(
            "Détail de l'erreur :" & vbCrLf & ex.Message,
            "Diagnostic BD",
            MessageBoxButtons.OK,
            MessageBoxIcon.Error)
            Return False
        End Try
    End Function

End Class
