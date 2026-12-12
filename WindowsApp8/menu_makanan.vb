Imports MySql.Data.MySqlClient
Public Class menu_makanan
    Private Sub loadData()
        Try
            Using db As MySqlConnection = getConnection()
                Dim query As String = "SELECT id_makanan, nama_makanan, tingkat_pedas, harga FROM makanan ORDER BY id_makanan ASC"
                Using adapter As New MySqlDataAdapter(query, db)
                    Dim dt As New DataTable()
                    adapter.Fill(dt)
                    dgv_menumakanan.DataSource = dt
                End Using
            End Using
        Catch ex As Exception
            MsgBox("Terjadi kesalahan saat memuat data: " & ex.Message, MsgBoxStyle.Critical, "Error")
        End Try
    End Sub

    Private Sub menu_restaurant_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        loadData()
        resetform()
    End Sub


    Sub resetform()
        txtIdMakanan.Clear()
        txtNamaMakanan.Clear()
        txtTingkatPedas.Clear()
        txtHarga.Clear()
        txtIdMakanan.ReadOnly = False
        txtIdMakanan.Focus()
    End Sub

    Private Sub btnsimpan_Click(sender As Object, e As EventArgs) Handles btnsimpan.Click
        If txtIdMakanan.Text.Trim() = "" OrElse txtNamaMakanan.Text.Trim() = "" Then
            MessageBox.Show("ID Makanan dan Nama Makanan wajib diisi.", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning)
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
                    "INSERT INTO makanan (id_makanan, nama_makanan, tingkat_pedas, harga) " &
                    "VALUES (@id_makanan, @nama_makanan, @tingkat_pedas, @harga)"
                Using cmd As New MySqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@id_makanan", txtIdMakanan.Text.Trim())
                    cmd.Parameters.AddWithValue("@nama_makanan", txtNamaMakanan.Text.Trim())
                    cmd.Parameters.AddWithValue("@tingkat_pedas", txtTingkatPedas.Text.Trim())
                    cmd.Parameters.AddWithValue("@harga", hargaAngka)
                    cmd.ExecuteNonQuery()
                End Using

                MessageBox.Show("Data Makanan Berhasil Disimpan.", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information)
                resetform()
                loadData()
            End Using
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnreset_Click(sender As Object, e As EventArgs) Handles btnreset.Click
        If txtIdMakanan.Text.Trim() = "" OrElse Not txtIdMakanan.ReadOnly Then
            MessageBox.Show("Mohon pilih datanya terlebih dahulu.", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Exit Sub
        End If
        resetform()
    End Sub

    Private Sub dgvMakanan_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgv_menumakanan.CellClick
        If e.RowIndex < 0 Then Return

        Dim row As DataGridViewRow = dgv_menumakanan.Rows(e.RowIndex)
        txtIdMakanan.Text = If(row.Cells(0).Value, "").ToString()
        txtNamaMakanan.Text = If(row.Cells(1).Value, "").ToString()
        txtTingkatPedas.Text = If(row.Cells(2).Value, "").ToString()
        txtHarga.Text = If(row.Cells(3).Value, "").ToString()

        txtIdMakanan.ReadOnly = True
    End Sub


    Private Sub btnedit_Click(sender As Object, e As EventArgs) Handles btnedit.Click
        If Not txtIdMakanan.ReadOnly OrElse txtIdMakanan.Text.Trim() = "" Then
            MessageBox.Show("Belum ada data yang dipilih.", "Pilih Data", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        If txtNamaMakanan.Text.Trim() = "" Then
            MessageBox.Show("Nama Makanan wajib diisi.", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning)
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
                    "UPDATE makanan SET nama_makanan=@nama_makanan, tingkat_pedas=@tingkat_pedas, harga=@harga " &
                    "WHERE id_makanan=@id_makanan"
                Dim baris As Integer
                Using cmd As New MySqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@id_makanan", txtIdMakanan.Text.Trim())
                    cmd.Parameters.AddWithValue("@nama_makanan", txtNamaMakanan.Text.Trim())
                    cmd.Parameters.AddWithValue("@tingkat_pedas", txtTingkatPedas.Text.Trim())
                    cmd.Parameters.AddWithValue("@harga", hargaAngka)
                    baris = cmd.ExecuteNonQuery()
                End Using

                If baris = 0 Then
                    MessageBox.Show("Tidak ada data yang diubah. Pastikan ID Makanan benar.", "Data Tidak Ditemukan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Else
                    MessageBox.Show("Data Makanan Berhasil Diubah.", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information)
                End If

                loadData()
                resetform()
            End Using
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnbuang_Click(sender As Object, e As EventArgs) Handles btnbuang.Click
        If Not txtIdMakanan.ReadOnly OrElse txtIdMakanan.Text.Trim() = "" Then
            MessageBox.Show("Belum ada data yang dipilih.", "Pilih Data", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Dim jawab As DialogResult = MessageBox.Show(
            "Hapus Menu " & txtIdMakanan.Text & ": " & txtNamaMakanan.Text & "?" & vbCrLf &
            "Tindakan ini tidak dapat dibatalkan.",
            "Konfirmasi Hapus", MessageBoxButtons.YesNo,
            MessageBoxIcon.Warning
        )
        If jawab <> DialogResult.Yes Then Return

        Try
            Using conn As MySqlConnection = getConnection()
                conn.Open()
                Dim baris As Integer
                Dim query As String = "DELETE FROM makanan WHERE id_makanan=@id_makanan"
                Using cmd As New MySqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@id_makanan", txtIdMakanan.Text.Trim())
                    baris = cmd.ExecuteNonQuery()
                End Using

                If baris > 0 Then
                    MessageBox.Show("Data Makanan Berhasil Dihapus.", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information)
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