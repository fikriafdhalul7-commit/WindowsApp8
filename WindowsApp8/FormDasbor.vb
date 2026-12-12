Imports MySql.Data.MySqlClient

Public Class FormDasbor

    Private Sub TampilJumlah(query As String, lbl As Label)
        Try
            Using conn As MySqlConnection = getConnection()
                conn.Open()
                Using cmd As New MySqlCommand(query, conn)
                    Dim total As Object = cmd.ExecuteScalar()
                    lbl.Text = If(total IsNot Nothing AndAlso Not IsDBNull(total), total.ToString(), "0")
                End Using
            End Using
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Function AmbilKolom(query As String) As List(Of String)
        Dim hasil As New List(Of String)
        Using conn As MySqlConnection = getConnection()
            conn.Open()
            Using cmd As New MySqlCommand(query, conn)
                Using rd As MySqlDataReader = cmd.ExecuteReader()
                    While rd.Read()
                        hasil.Add(rd(0).ToString())
                    End While
                End Using
            End Using
        End Using
        Return hasil
    End Function

    Private Sub LoadData()
        Try
            Dim minuman As List(Of String) = AmbilKolom("SELECT nama_minuman FROM minuman")
            Dim makanan As List(Of String) = AmbilKolom("SELECT nama_makanan FROM makanan")
            Dim pembeli As List(Of String) = AmbilKolom("SELECT nama_pembeli FROM pembeli")
            Dim petugas As List(Of String) = AmbilKolom("SELECT nama_petugas FROM petugas")

            Dim dt As New DataTable()
            dt.Columns.Add("Minuman")
            dt.Columns.Add("Makanan")
            dt.Columns.Add("Pembeli")
            dt.Columns.Add("Petugas")

            Dim maks As Integer = Math.Max(Math.Max(minuman.Count, makanan.Count), Math.Max(pembeli.Count, petugas.Count))
            For i As Integer = 0 To maks - 1
                dt.Rows.Add(
                    If(i < minuman.Count, minuman(i), ""),
                    If(i < makanan.Count, makanan(i), ""),
                    If(i < pembeli.Count, pembeli(i), ""),
                    If(i < petugas.Count, petugas(i), ""))
            Next

            dgvDashboard.Columns.Clear()
            dgvDashboard.DataSource = dt
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub LoadDashboard()
        TampilJumlah("SELECT COUNT(*) FROM minuman", lblJumlahMinuman)
        TampilJumlah("SELECT COUNT(*) FROM makanan", lblJumlahMakanan)
        TampilJumlah("SELECT COUNT(*) FROM pembeli", lblJumlahPembeli)
        TampilJumlah("SELECT COUNT(*) FROM petugas", lblJumlahPetugas)
        LoadData()
    End Sub

    Private Sub FormDasbor_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadDashboard()
    End Sub

End Class