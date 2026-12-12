Imports MySql.Data.MySqlClient
Public Class menu_minuman
    Private Sub loadData()
        Try
            Using db As MySqlConnection = getConnection()
                Dim query As String = "SELECT id_minuman, nama_minuman, jenis_minuman, penyajian, ukuran, harga FROM minuman ORDER BY id_minuman ASC"
                Using adapter As New MySqlDataAdapter(query, db)
                    Dim dt As New DataTable()
                    adapter.Fill(dt)
                    dgv_menuminuman.DataSource = dt
                End Using
            End Using
        Catch ex As Exception
            MsgBox("Terjadi kesalahan saat memuat data: " & ex.Message, MsgBoxStyle.Critical, "Error")
        End Try
    End Sub

    Private Sub menu_minuman_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        loadData()
        resetform()
    End Sub

    Sub resetform()
        txtIdMinuman.Clear()
        txtNamaMinuman.Clear()
        txtJenisMinuman.Clear()
        txtPenyajian.Clear()
        txtukuran.Clear()
        txtHarga.Clear()
        txtIdMinuman.ReadOnly = False
        txtIdMinuman.Focus()
    End Sub

    Private Sub btnsimpan_Click(sender As Object, e As EventArgs) Handles btnsimpan.Click
        If txtIdMinuman.Text.Trim() = "" OrElse txtNamaMinuman.Text.Trim() = "" Then
            MessageBox.Show("ID Minuman dan Nama Minuman wajib diisi.", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        Dim hargaAngka As Integer
        If Not Integer.TryParse(txtHarga.Text.Trim(), hargaAngka) Then
            MessageBox.Show("Harga harus berupa angka.", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        Try
            Using conn As MySqlConnection = getConnection()
                conn.Open()
                Dim query As String =
                    "INSERT INTO minuman (id_minuman, nama_minuman, jenis_minuman, penyajian, ukuran, harga) " &
                    "VALUES (@id_minuman, @nama_minuman, @jenis_minuman, @penyajian, @ukuran, @harga)"
                Using cmd As New MySqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@id_minuman", txtIdMinuman.Text.Trim())
                    cmd.Parameters.AddWithValue("@nama_minuman", txtNamaMinuman.Text.Trim())
                    cmd.Parameters.AddWithValue("@jenis_minuman", txtJenisMinuman.Text.Trim())
                    cmd.Parameters.AddWithValue("@penyajian", txtPenyajian.Text.Trim())
                    cmd.Parameters.AddWithValue("@ukuran", txtukuran.Text.Trim())
                    cmd.Parameters.AddWithValue("@harga", hargaAngka)
                    cmd.ExecuteNonQuery()
                End Using

                MessageBox.Show("Data Minuman Berhasil Disimpan.", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information)
                resetform()
                loadData()
            End Using
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnreset_Click(sender As Object, e As EventArgs) Handles btnreset.Click
        If txtIdMinuman.Text.Trim() = "" OrElse Not txtIdMinuman.ReadOnly Then
            MessageBox.Show("Mohon pilih datanya terlebih dahulu.", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Exit Sub
        End If
        resetform()
    End Sub

    Private Sub dgv_menuminuman_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgv_menuminuman.CellClick
        If e.RowIndex < 0 Then Return

        Dim row As DataGridViewRow = dgv_menuminuman.Rows(e.RowIndex)
        txtIdMinuman.Text = If(row.Cells(0).Value, "").ToString()
        txtNamaMinuman.Text = If(row.Cells(1).Value, "").ToString()
        txtJenisMinuman.Text = If(row.Cells(2).Value, "").ToString()
        txtPenyajian.Text = If(row.Cells(3).Value, "").ToString()
        txtukuran.Text = If(row.Cells(4).Value, "").ToString()
        txtHarga.Text = If(row.Cells(5).Value, "").ToString()

        txtIdMinuman.ReadOnly = True
    End Sub
    Private Sub btnedit_Click(sender As Object, e As EventArgs) Handles btnedit.Click
        If Not txtIdMinuman.ReadOnly OrElse txtIdMinuman.Text.Trim() = "" Then
            MessageBox.Show("Belum ada data yang dipilih.", "Pilih Data", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        If txtNamaMinuman.Text.Trim() = "" Then
            MessageBox.Show("Nama Minuman wajib diisi.", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Dim hargaAngka As Integer
        If Not Integer.TryParse(txtHarga.Text.Trim(), hargaAngka) Then
            MessageBox.Show("Harga harus berupa angka.", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        Try
            Using conn As MySqlConnection = getConnection()
                conn.Open()
                Dim query As String =
                    "UPDATE minuman SET nama_minuman=@nama_minuman, jenis_minuman=@jenis_minuman, penyajian=@penyajian, ukuran=@ukuran, harga=@harga " &
                    "WHERE id_minuman=@id_minuman"
                Dim baris As Integer
                Using cmd As New MySqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@id_minuman", txtIdMinuman.Text.Trim())
                    cmd.Parameters.AddWithValue("@nama_minuman", txtNamaMinuman.Text.Trim())
                    cmd.Parameters.AddWithValue("@jenis_minuman", txtJenisMinuman.Text.Trim())
                    cmd.Parameters.AddWithValue("@penyajian", txtPenyajian.Text.Trim())
                    cmd.Parameters.AddWithValue("@ukuran", txtukuran.Text.Trim())
                    cmd.Parameters.AddWithValue("@harga", hargaAngka)
                    baris = cmd.ExecuteNonQuery()
                End Using

                If baris = 0 Then
                    MessageBox.Show("Tidak ada data yang diubah. Pastikan ID Minuman benar.", "Data Tidak Ditemukan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Else
                    MessageBox.Show("Data Minuman Berhasil Diubah.", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information)
                End If

                loadData()
                resetform()
            End Using
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnbuang_Click(sender As Object, e As EventArgs) Handles btnbuang.Click
        If Not txtIdMinuman.ReadOnly OrElse txtIdMinuman.Text.Trim() = "" Then
            MessageBox.Show("Belum ada data yang dipilih.", "Pilih Data", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Dim jawab As DialogResult = MessageBox.Show(
            "Hapus Menu " & txtIdMinuman.Text & ": " & txtNamaMinuman.Text & "?" & vbCrLf &
            "Tindakan ini tidak dapat dibatalkan.",
            "Konfirmasi Hapus", MessageBoxButtons.YesNo,
            MessageBoxIcon.Warning
        )
        If jawab <> DialogResult.Yes Then Return

        Try
            Using conn As MySqlConnection = getConnection()
                conn.Open()
                Dim baris As Integer
                Dim query As String = "DELETE FROM minuman WHERE id_minuman=@id_minuman"
                Using cmd As New MySqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@id_minuman", txtIdMinuman.Text.Trim())
                    baris = cmd.ExecuteNonQuery()
                End Using

                If baris > 0 Then
                    MessageBox.Show("Data Minuman Berhasil Dihapus.", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information)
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