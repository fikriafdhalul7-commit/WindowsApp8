Imports MySql.Data.MySqlClient
Public Class pembeli

    Private Sub loadData()
        Try
            Using db As MySqlConnection = getConnection()
                Dim query As String = "SELECT id_pembeli, nama_pembeli FROM pembeli ORDER BY id_pembeli ASC"
                Using adapter As New MySqlDataAdapter(query, db)
                    Dim dt As New DataTable()
                    adapter.Fill(dt)
                    dgv_pembeli.DataSource = dt
                End Using
            End Using
        Catch ex As Exception
            MsgBox("Terjadi kesalahan saat memuat data: " & ex.Message, MsgBoxStyle.Critical, "Error")
        End Try
    End Sub

    Private Sub FormPembeli_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        loadData()
        resetform()
    End Sub

    Sub resetform()
        txtIdPembeli.Clear()
        txtNamaPembeli.Clear()
        txtIdPembeli.ReadOnly = False
        txtIdPembeli.Focus()
    End Sub

    Private Sub btnRefresh_Click(sender As Object, e As EventArgs) Handles btnRefresh.Click
        loadData()
        resetform()
    End Sub

    Private Sub btnSimpan_Click(sender As Object, e As EventArgs) Handles btnsimpan.Click
        If txtIdPembeli.Text.Trim() = "" OrElse txtNamaPembeli.Text.Trim() = "" Then
            MessageBox.Show("ID Pembeli dan Nama Pembeli wajib diisi.", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        Try
            Using conn As MySqlConnection = getConnection()
                conn.Open()
                Dim query As String =
                    "INSERT INTO pembeli (id_pembeli, nama_pembeli) " &
                    "VALUES (@id_pembeli, @nama_pembeli)"
                Using cmd As New MySqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@id_pembeli", txtIdPembeli.Text.Trim())
                    cmd.Parameters.AddWithValue("@nama_pembeli", txtNamaPembeli.Text.Trim())
                    cmd.ExecuteNonQuery()
                End Using

                MessageBox.Show("Data Pembeli Berhasil Disimpan.", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information)
                resetform()
                loadData()
            End Using
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnReset_Click(sender As Object, e As EventArgs) Handles btnreset.Click
        resetform()
    End Sub

    Private Sub dgvPembeli_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgv_pembeli.CellClick
        If e.RowIndex < 0 Then Return

        Dim row As DataGridViewRow = dgv_pembeli.Rows(e.RowIndex)
        txtIdPembeli.Text = If(row.Cells(0).Value, "").ToString()
        txtNamaPembeli.Text = If(row.Cells(1).Value, "").ToString()

        txtIdPembeli.ReadOnly = True
    End Sub

    Private Sub btnEdit_Click(sender As Object, e As EventArgs) Handles btnedit.Click
        If Not txtIdPembeli.ReadOnly OrElse txtIdPembeli.Text.Trim() = "" Then
            MessageBox.Show("Belum ada data yang dipilih.", "Pilih Data", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        If txtNamaPembeli.Text.Trim() = "" Then
            MessageBox.Show("Nama Pembeli wajib diisi.", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Try
            Using conn As MySqlConnection = getConnection()
                conn.Open()
                Dim query As String =
                    "UPDATE pembeli SET nama_pembeli=@nama_pembeli " &
                    "WHERE id_pembeli=@id_pembeli"
                Dim baris As Integer
                Using cmd As New MySqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@id_pembeli", txtIdPembeli.Text.Trim())
                    cmd.Parameters.AddWithValue("@nama_pembeli", txtNamaPembeli.Text.Trim())
                    baris = cmd.ExecuteNonQuery()
                End Using

                If baris = 0 Then
                    MessageBox.Show("Tidak ada data yang diubah. Pastikan ID Pembeli benar.", "Data Tidak Ditemukan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Else
                    MessageBox.Show("Data Pembeli Berhasil Diubah.", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information)
                End If

                loadData()
                resetform()
            End Using
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnBuang_Click(sender As Object, e As EventArgs) Handles btnbuang.Click
        If Not txtIdPembeli.ReadOnly OrElse txtIdPembeli.Text.Trim() = "" Then
            MessageBox.Show("Belum ada data yang dipilih.", "Pilih Data", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Dim jawab As DialogResult = MessageBox.Show(
            "Hapus Pembeli " & txtIdPembeli.Text & ": " & txtNamaPembeli.Text & "?" & vbCrLf &
            "Tindakan ini tidak dapat dibatalkan.",
            "Konfirmasi Hapus", MessageBoxButtons.YesNo,
            MessageBoxIcon.Warning
        )
        If jawab <> DialogResult.Yes Then Return

        Try
            Using conn As MySqlConnection = getConnection()
                conn.Open()
                Dim baris As Integer
                Dim query As String = "DELETE FROM pembeli WHERE id_pembeli=@id_pembeli"
                Using cmd As New MySqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@id_pembeli", txtIdPembeli.Text.Trim())
                    baris = cmd.ExecuteNonQuery()
                End Using

                If baris > 0 Then
                    MessageBox.Show("Data Pembeli Berhasil Dihapus.", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Else
                    MessageBox.Show("Data tidak ditemukan atau sudah dihapus.", "Tidak Ditemukan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                End If

                loadData()
                resetform()
            End Using
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub


End Class