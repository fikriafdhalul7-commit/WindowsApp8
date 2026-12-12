Imports MySql.Data.MySqlClient
Public Class petugas

    Private Sub loadData()
        Try
            Using db As MySqlConnection = getConnection()
                Dim query As String = "SELECT id_petugas, nama_petugas, jabatan, shift, no_hp FROM petugas ORDER BY id_petugas ASC"
                Using adapter As New MySqlDataAdapter(query, db)
                    Dim dt As New DataTable()
                    adapter.Fill(dt)
                    dgv_petugas.DataSource = dt
                End Using
            End Using
        Catch ex As Exception
            MsgBox("Terjadi kesalahan saat memuat data: " & ex.Message, MsgBoxStyle.Critical, "Error")
        End Try
    End Sub

    Private Sub petugas_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        loadData()
        resetform()
    End Sub

    Sub resetform()
        txtIdPetugas.Clear()
        txtNamaPetugas.Clear()
        txtJabatan.Clear()
        txtShift.Clear()
        txtNoHp.Clear()
        txtIdPetugas.ReadOnly = False
        txtIdPetugas.Focus()
    End Sub

    Private Sub btnsimpan_Click(sender As Object, e As EventArgs) Handles btnsimpan.Click
        If txtIdPetugas.Text.Trim() = "" OrElse txtNamaPetugas.Text.Trim() = "" Then
            MessageBox.Show("ID Petugas dan Nama Petugas wajib diisi.", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        Try
            Using conn As MySqlConnection = getConnection()
                conn.Open()
                Dim query As String =
                    "INSERT INTO petugas (id_petugas, nama_petugas, jabatan, shift, no_hp) " &
                    "VALUES (@id_petugas, @nama_petugas, @jabatan, @shift, @no_hp)"
                Using cmd As New MySqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@id_petugas", txtIdPetugas.Text.Trim())
                    cmd.Parameters.AddWithValue("@nama_petugas", txtNamaPetugas.Text.Trim())
                    cmd.Parameters.AddWithValue("@jabatan", txtJabatan.Text.Trim())
                    cmd.Parameters.AddWithValue("@shift", txtShift.Text.Trim())
                    cmd.Parameters.AddWithValue("@no_hp", txtNoHp.Text.Trim())
                    cmd.ExecuteNonQuery()
                End Using

                MessageBox.Show("Data Petugas Berhasil Disimpan.", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information)
                resetform()
                loadData()
            End Using
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnreset_Click(sender As Object, e As EventArgs) Handles btnreset.Click
        If txtIdPetugas.Text.Trim() = "" OrElse Not txtIdPetugas.ReadOnly Then
            MessageBox.Show("Mohon pilih datanya terlebih dahulu.", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Exit Sub
        End If
        resetform()
    End Sub

    Private Sub dgv_petugas_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgv_petugas.CellClick
        If e.RowIndex < 0 Then Return

        Dim row As DataGridViewRow = dgv_petugas.Rows(e.RowIndex)
        txtIdPetugas.Text = If(row.Cells(0).Value, "").ToString()
        txtNamaPetugas.Text = If(row.Cells(1).Value, "").ToString()
        txtJabatan.Text = If(row.Cells(2).Value, "").ToString()
        txtShift.Text = If(row.Cells(3).Value, "").ToString()
        txtNoHp.Text = If(row.Cells(4).Value, "").ToString()

        txtIdPetugas.ReadOnly = True
    End Sub

    ' --- UPDATE (Ubah Data) ---
    Private Sub btnedit_Click(sender As Object, e As EventArgs) Handles btnedit.Click
        If Not txtIdPetugas.ReadOnly OrElse txtIdPetugas.Text.Trim() = "" Then
            MessageBox.Show("Belum ada data yang dipilih.", "Pilih Data", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        If txtNamaPetugas.Text.Trim() = "" Then
            MessageBox.Show("Nama Petugas wajib diisi.", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Try
            Using conn As MySqlConnection = getConnection()
                conn.Open()
                Dim query As String =
                    "UPDATE petugas SET nama_petugas=@nama_petugas, jabatan=@jabatan, shift=@shift, no_hp=@no_hp " &
                    "WHERE id_petugas=@id_petugas"
                Dim baris As Integer
                Using cmd As New MySqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@id_petugas", txtIdPetugas.Text.Trim())
                    cmd.Parameters.AddWithValue("@nama_petugas", txtNamaPetugas.Text.Trim())
                    cmd.Parameters.AddWithValue("@jabatan", txtJabatan.Text.Trim())
                    cmd.Parameters.AddWithValue("@shift", txtShift.Text.Trim())
                    cmd.Parameters.AddWithValue("@no_hp", txtNoHp.Text.Trim())
                    baris = cmd.ExecuteNonQuery()
                End Using

                If baris = 0 Then
                    MessageBox.Show("Tidak ada data yang diubah. Pastikan ID Petugas benar.", "Data Tidak Ditemukan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Else
                    MessageBox.Show("Data Petugas Berhasil Diubah.", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information)
                End If

                loadData()
                resetform()
            End Using
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnbuang_Click(sender As Object, e As EventArgs) Handles btnbuang.Click
        If Not txtIdPetugas.ReadOnly OrElse txtIdPetugas.Text.Trim() = "" Then
            MessageBox.Show("Belum ada data yang dipilih.", "Pilih Data", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Dim jawab As DialogResult = MessageBox.Show(
            "Hapus Petugas " & txtIdPetugas.Text & ": " & txtNamaPetugas.Text & "?" & vbCrLf &
            "Tindakan ini tidak dapat dibatalkan.",
            "Konfirmasi Hapus", MessageBoxButtons.YesNo,
            MessageBoxIcon.Warning
        )
        If jawab <> DialogResult.Yes Then Return

        Try
            Using conn As MySqlConnection = getConnection()
                conn.Open()
                Dim baris As Integer
                Dim query As String = "DELETE FROM petugas WHERE id_petugas=@id_petugas"
                Using cmd As New MySqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@id_petugas", txtIdPetugas.Text.Trim())
                    baris = cmd.ExecuteNonQuery()
                End Using

                If baris > 0 Then
                    MessageBox.Show("Data Petugas Berhasil Dihapus.", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information)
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