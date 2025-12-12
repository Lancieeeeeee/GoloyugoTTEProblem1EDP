Imports MySql.Data.MySqlClient
Public Class Form1
    Dim connectionString As String = "server=localhost;userid=root;password=root;database=musicstudio_db;"
    Dim selectedID As Integer = 0

    Private Sub LoadData()
        Using conn As New MySqlConnection(connectionString)
            Dim query As String = "SELECT * FROM tracks_tbl WHERE is_deleted = 0"
            Dim adapter As New MySqlDataAdapter(query, conn)
            Dim table As New DataTable()
            adapter.Fill(table)
            DataGridView1.DataSource = table
        End Using
    End Sub

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadData()
    End Sub
    Private Sub btnAddTrack_Click(sender As Object, e As EventArgs) Handles btnAddTrack.Click
        Using conn As New MySqlConnection(connectionString)
            conn.Open()

            Dim query As String = "INSERT INTO tracks_tbl (title, genre, duration, artist)
                                   VALUES (@title, @genre, @duration, @artist)"

            Using cmd As New MySqlCommand(query, conn)
                cmd.Parameters.AddWithValue("@title", txtTrackTitle.Text)
                cmd.Parameters.AddWithValue("@genre", cmbGenre.Text)
                cmd.Parameters.AddWithValue("@duration", txtSeconds.Text)
                cmd.Parameters.AddWithValue("@artist", txtArtist.Text)
                cmd.ExecuteNonQuery()
            End Using
        End Using

        MessageBox.Show("Record added successfully!")
        LoadData()

    End Sub

    Private Sub btnUpdateTrack_Click(sender As Object, e As EventArgs) Handles btnUpdateTrack.Click
        If selectedID = 0 Then
            MessageBox.Show("Please select a record first.")
            Return
        End If

        Using conn As New MySqlConnection(connectionString)
            conn.Open()

            Dim query As String = "UPDATE tracks_tbl
                                   SET title=@title, genre=@genre, duration=@duration, artist=@artist
                                   WHERE id=@id"

            Using cmd As New MySqlCommand(query, conn)
                cmd.Parameters.AddWithValue("@title", txtTrackTitle.Text)
                cmd.Parameters.AddWithValue("@genre", cmbGenre.Text)
                cmd.Parameters.AddWithValue("@duration", txtSeconds.Text)
                cmd.Parameters.AddWithValue("@artist", txtArtist.Text)
                cmd.Parameters.AddWithValue("@id", selectedID)
                cmd.ExecuteNonQuery()
            End Using
        End Using

        MessageBox.Show("Record updated successfully!")
        LoadData()

    End Sub

    Private Sub btnDeleteTrack_Click(sender As Object, e As EventArgs) Handles btnDeleteTrack.Click
        If selectedID = 0 Then
            MessageBox.Show("Please select a record first.")
            Return
        End If

        Using conn As New MySqlConnection(connectionString)
            conn.Open()

            Dim query As String = "UPDATE tracks_tbl SET is_deleted = 1 WHERE id=@id"

            Using cmd As New MySqlCommand(query, conn)
                cmd.Parameters.AddWithValue("@id", selectedID)
                cmd.ExecuteNonQuery()
            End Using
        End Using

        MessageBox.Show("Record deleted successfully!")
        LoadData()
    End Sub
End Class