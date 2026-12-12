Imports MySql.Data.MySqlClient

Public Class pesanan1

    Private selectedIdPesanan As String = ""
    Private sedangMuat As Boolean = False
    Private Sub loadData()
        Try
            Using db As MySqlConnection = getConnection()
                Dim query As String =
                    "SELECT ps.id_pesanan, " &
                    "ps.id_makanan, COALESCE(mk.nama_makanan, '-') AS nama_makanan, " &
                    "ps.id_minuman, COALESCE(mn.nama_minuman, '-') AS nama_minuman, " &
                    "ps.id_pembeli, COALESCE(pb.nama_pembeli, '-') AS nama_pembeli, " &
                    "ps.id_petugas, COALESCE(pt.nama_petugas, '-') AS nama_petugas, " &
                    "COALESCE(pm.total_bayar, 0) AS total_bayar " &
                    "FROM pesanan ps " &
                    "LEFT JOIN makanan mk ON ps.id_makanan = mk.id_makanan " &
                    "LEFT JOIN minuman mn ON ps.id_minuman = mn.id_minuman " &
                    "LEFT JOIN pembeli pb ON ps.id_pembeli = pb.id_pembeli " &
                    "LEFT JOIN petugas pt ON ps.id_petugas = pt.id_petugas " &
                    "LEFT JOIN pembayaran pm ON ps.id_pesanan = pm.id_pesanan " &
                    "ORDER BY ps.id_pesanan ASC"
                Using adapter As New MySqlDataAdapter(query, db)
                    Dim dt As New DataTable()
                    adapter.Fill(dt)
                    dgvpesanan.Columns.Clear()
                    dgvpesanan.DataSource = dt
                    dgvpesanan.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells
                    If dgvpesanan.Columns.Contains("total_bayar") Then
                        dgvpesanan.Columns("total_bayar").DefaultCellStyle.Format = "N0"
                    End If
                End Using
            End Using
        Catch ex As Exception
            MsgBox("Terjadi kesalahan saat memuat data: " & ex.Message, MsgBoxStyle.Critical, "Error")
        End Try
    End Sub
    Private Sub IsiCombo(cmb As ComboBox, query As String, tampil As String, nilai As String)
        Using db As MySqlConnection = getConnection()
            Using adapter As New MySqlDataAdapter(query, db)
                Dim dt As New DataTable()
                adapter.Fill(dt)
                cmb.DataSource = Nothing
                cmb.DisplayMember = tampil
                cmb.ValueMember = nilai
                cmb.DataSource = dt
                cmb.DropDownStyle = ComboBoxStyle.DropDownList
                cmb.SelectedIndex = -1
            End Using
        End Using
    End Sub

    Private Sub LoadCombo()
        sedangMuat = True
        Try
            IsiCombo(cmbMakanan,
                     "SELECT id_makanan, nama_makanan, harga FROM makanan ORDER BY id_makanan",
                     "nama_makanan", "id_makanan")
            IsiCombo(cmbMinuman,
                     "SELECT id_minuman, nama_minuman, harga FROM minuman ORDER BY id_minuman",
                     "nama_minuman", "id_minuman")
            IsiCombo(cmbPembeli,
                     "SELECT id_pembeli, CONCAT(id_pembeli, ' - ', nama_pembeli) AS tampil FROM pembeli ORDER BY id_pembeli",
                     "tampil", "id_pembeli")
            IsiCombo(cmbPetugas,
                     "SELECT id_petugas, CONCAT(id_petugas, ' - ', nama_petugas) AS tampil FROM petugas ORDER BY id_petugas",
                     "tampil", "id_petugas")
        Catch ex As Exception
            MsgBox("Terjadi kesalahan saat memuat pilihan: " & ex.Message, MsgBoxStyle.Critical, "Error")
        Finally
            sedangMuat = False
        End Try
    End Sub

    Private Sub PilihCombo(cmb As ComboBox, nilai As Object)
        If nilai Is Nothing OrElse IsDBNull(nilai) Then
            cmb.SelectedIndex = -1
        Else
            cmb.SelectedValue = nilai
        End If
    End Sub

    Private Function NilaiCombo(cmb As ComboBox) As Object
        If cmb.SelectedValue Is Nothing Then Return DBNull.Value
        Return cmb.SelectedValue
    End Function
    Private Function HargaDariCombo(cmb As ComboBox) As Decimal
        Dim item As DataRowView = TryCast(cmb.SelectedItem, DataRowView)
        If item Is Nothing OrElse IsDBNull(item("harga")) Then Return 0
        Return Convert.ToDecimal(item("harga"))
    End Function

    Private Function HitungTotal() As Decimal
        Dim total As Decimal = HargaDariCombo(cmbMakanan) + HargaDariCombo(cmbMinuman)
        lbltotal.Text = "Rp " & total.ToString("N0")
        Return total
    End Function

    Private Sub HitungUlangTotal(sender As Object, e As EventArgs) Handles cmbMakanan.SelectedIndexChanged, cmbMinuman.SelectedIndexChanged
        If Not sedangMuat Then HitungTotal()
    End Sub
    Private Function GenerateIdPesananBaru() As String
        Dim nextNumber As Integer = 1
        Try
            Using conn As MySqlConnection = getConnection()
                conn.Open()
                Using cmd As New MySqlCommand("SELECT id_pesanan FROM pesanan ORDER BY id_pesanan DESC LIMIT 1", conn)
                    Dim lastIdObj As Object = cmd.ExecuteScalar()
                    If lastIdObj IsNot Nothing AndAlso Not IsDBNull(lastIdObj) Then
                        Dim lastId As String = lastIdObj.ToString().Trim()
                        Dim parsed As Integer
                        If lastId.StartsWith("PS", StringComparison.OrdinalIgnoreCase) AndAlso
                           Integer.TryParse(lastId.Substring(2), parsed) Then
                            nextNumber = parsed + 1
                        End If
                    End If
                End Using
            End Using
        Catch
            nextNumber = 1
        End Try
        Return "PS" & nextNumber.ToString("000")
    End Function

    Private Function BuatIdPembayaran(idPesanan As String) As String
        Return "BY" & idPesanan.Substring(2)
    End Function
    Private Function ValidasiForm() As Boolean
        If cmbPembeli.SelectedValue Is Nothing Then
            MessageBox.Show("Pembeli wajib dipilih.", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            cmbPembeli.Focus()
            Return False
        End If
        If cmbMakanan.SelectedValue Is Nothing AndAlso cmbMinuman.SelectedValue Is Nothing Then
            MessageBox.Show("Pilih minimal satu makanan atau minuman.", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            cmbMakanan.Focus()
            Return False
        End If
        Return True
    End Function
    Sub resetform()
        sedangMuat = True
        txtpesanan.Text = GenerateIdPesananBaru()
        cmbMakanan.SelectedIndex = -1
        cmbMinuman.SelectedIndex = -1
        cmbPembeli.SelectedIndex = -1
        cmbPetugas.SelectedIndex = -1
        lbltotal.Text = "Rp 0"
        selectedIdPesanan = ""
        sedangMuat = False
        cmbMakanan.Focus()
    End Sub

    Private Sub MuatFormPesanan(sender As Object, e As EventArgs) Handles MyBase.Load
        txtpesanan.ReadOnly = True
        LoadCombo()
        loadData()
        resetform()
    End Sub
    Private Sub btnSimpan_Click(sender As Object, e As EventArgs) Handles btnsimpan.Click
        If Not ValidasiForm() Then Exit Sub

        Try
            Dim idBaru As String = GenerateIdPesananBaru()
            Dim idBayar As String = BuatIdPembayaran(idBaru)
            Dim total As Decimal = HitungTotal()

            Using conn As MySqlConnection = getConnection()
                conn.Open()
                Using trx As MySqlTransaction = conn.BeginTransaction()
                    Try
                        Dim qPesanan As String =
                            "INSERT INTO pesanan (id_pesanan, id_makanan, id_minuman, id_pembeli, id_petugas) " &
                            "VALUES (@id_pesanan, @id_makanan, @id_minuman, @id_pembeli, @id_petugas)"
                        Using cmd As New MySqlCommand(qPesanan, conn, trx)
                            cmd.Parameters.AddWithValue("@id_pesanan", idBaru)
                            cmd.Parameters.AddWithValue("@id_makanan", NilaiCombo(cmbMakanan))
                            cmd.Parameters.AddWithValue("@id_minuman", NilaiCombo(cmbMinuman))
                            cmd.Parameters.AddWithValue("@id_pembeli", NilaiCombo(cmbPembeli))
                            cmd.Parameters.AddWithValue("@id_petugas", NilaiCombo(cmbPetugas))
                            cmd.ExecuteNonQuery()
                        End Using

                        Dim qBayar As String =
                            "INSERT INTO pembayaran (id_pembayaran, id_pesanan, total_bayar) " &
                            "VALUES (@id_pembayaran, @id_pesanan, @total_bayar)"
                        Using cmd As New MySqlCommand(qBayar, conn, trx)
                            cmd.Parameters.AddWithValue("@id_pembayaran", idBayar)
                            cmd.Parameters.AddWithValue("@id_pesanan", idBaru)
                            cmd.Parameters.AddWithValue("@total_bayar", total)
                            cmd.ExecuteNonQuery()
                        End Using

                        trx.Commit()
                    Catch
                        trx.Rollback()
                        Throw
                    End Try
                End Using
            End Using

            MessageBox.Show("Pesanan " & idBaru & " dan pembayarannya (Rp " & total.ToString("N0") & ") berhasil disimpan.",
                            "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information)
            loadData()
            resetform()
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub
    Private Sub btnReset_Click(sender As Object, e As EventArgs) Handles btnreset.Click
        resetform()
    End Sub


    Private Sub dgvPesanan_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvpesanan.CellClick
        If e.RowIndex < 0 Then Return

        Dim row As DataGridViewRow = dgvpesanan.Rows(e.RowIndex)
        selectedIdPesanan = If(row.Cells("id_pesanan").Value, "").ToString()
        txtpesanan.Text = selectedIdPesanan

        sedangMuat = True
        PilihCombo(cmbMakanan, row.Cells("id_makanan").Value)
        PilihCombo(cmbMinuman, row.Cells("id_minuman").Value)
        PilihCombo(cmbPembeli, row.Cells("id_pembeli").Value)
        PilihCombo(cmbPetugas, row.Cells("id_petugas").Value)
        sedangMuat = False

        HitungTotal()
    End Sub
    Private Sub btnEdit_Click(sender As Object, e As EventArgs) Handles btnedit.Click
        If selectedIdPesanan = "" Then
            MessageBox.Show("Belum ada data yang dipilih.", "Pilih Data", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If
        If Not ValidasiForm() Then Return

        Try
            Dim total As Decimal = HitungTotal()

            Using conn As MySqlConnection = getConnection()
                conn.Open()
                Using trx As MySqlTransaction = conn.BeginTransaction()
                    Try
                        Dim baris As Integer
                        Dim qPesanan As String =
                            "UPDATE pesanan SET id_makanan=@id_makanan, id_minuman=@id_minuman, " &
                            "id_pembeli=@id_pembeli, id_petugas=@id_petugas WHERE id_pesanan=@id_pesanan"
                        Using cmd As New MySqlCommand(qPesanan, conn, trx)
                            cmd.Parameters.AddWithValue("@id_pesanan", selectedIdPesanan)
                            cmd.Parameters.AddWithValue("@id_makanan", NilaiCombo(cmbMakanan))
                            cmd.Parameters.AddWithValue("@id_minuman", NilaiCombo(cmbMinuman))
                            cmd.Parameters.AddWithValue("@id_pembeli", NilaiCombo(cmbPembeli))
                            cmd.Parameters.AddWithValue("@id_petugas", NilaiCombo(cmbPetugas))
                            baris = cmd.ExecuteNonQuery()
                        End Using

                        Dim barisBayar As Integer
                        Using cmd As New MySqlCommand("UPDATE pembayaran SET total_bayar=@total_bayar WHERE id_pesanan=@id_pesanan", conn, trx)
                            cmd.Parameters.AddWithValue("@total_bayar", total)
                            cmd.Parameters.AddWithValue("@id_pesanan", selectedIdPesanan)
                            barisBayar = cmd.ExecuteNonQuery()
                        End Using

                        If barisBayar = 0 Then
                            Using cmd As New MySqlCommand("INSERT INTO pembayaran (id_pembayaran, id_pesanan, total_bayar) VALUES (@id_pembayaran, @id_pesanan, @total_bayar)", conn, trx)
                                cmd.Parameters.AddWithValue("@id_pembayaran", BuatIdPembayaran(selectedIdPesanan))
                                cmd.Parameters.AddWithValue("@id_pesanan", selectedIdPesanan)
                                cmd.Parameters.AddWithValue("@total_bayar", total)
                                cmd.ExecuteNonQuery()
                            End Using
                        End If

                        trx.Commit()

                        If baris = 0 Then
                            MessageBox.Show("Tidak ada data pesanan yang diubah.", "Data Tidak Ditemukan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                        Else
                            MessageBox.Show("Data pesanan dan pembayaran berhasil diubah.", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information)
                        End If
                    Catch
                        trx.Rollback()
                        Throw
                    End Try
                End Using
            End Using

            loadData()
            resetform()
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnBuang_Click(sender As Object, e As EventArgs) Handles btnbuang.Click
        If selectedIdPesanan = "" Then
            MessageBox.Show("Belum ada data yang dipilih.", "Pilih Data", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Dim jawab As DialogResult = MessageBox.Show(
            "Hapus Pesanan " & selectedIdPesanan & " beserta pembayarannya?" & vbCrLf &
            "Tindakan ini tidak dapat dibatalkan.",
            "Konfirmasi Hapus", MessageBoxButtons.YesNo, MessageBoxIcon.Warning)
        If jawab <> DialogResult.Yes Then Return

        Try
            Using conn As MySqlConnection = getConnection()
                conn.Open()
                Using trx As MySqlTransaction = conn.BeginTransaction()
                    Try
                        Using cmd As New MySqlCommand("DELETE FROM pembayaran WHERE id_pesanan=@id_pesanan", conn, trx)
                            cmd.Parameters.AddWithValue("@id_pesanan", selectedIdPesanan)
                            cmd.ExecuteNonQuery()
                        End Using

                        Dim baris As Integer
                        Using cmd As New MySqlCommand("DELETE FROM pesanan WHERE id_pesanan=@id_pesanan", conn, trx)
                            cmd.Parameters.AddWithValue("@id_pesanan", selectedIdPesanan)
                            baris = cmd.ExecuteNonQuery()
                        End Using

                        trx.Commit()

                        If baris > 0 Then
                            MessageBox.Show("Data pesanan dan pembayaran berhasil dihapus.", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information)
                        Else
                            MessageBox.Show("Data tidak ditemukan atau sudah dihapus.", "Tidak Ditemukan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                        End If
                    Catch
                        trx.Rollback()
                        Throw
                    End Try
                End Using
            End Using

            loadData()
            resetform()
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnbayar_Click(sender As Object, e As EventArgs) Handles btnBayar.Click
        If selectedIdPesanan = "" Then
            MessageBox.Show("Pilih pesanan di tabel terlebih dahulu.", "Pilih Data", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Dim f As New pembayaran()
        f.IdPesananDipilih = selectedIdPesanan
        AddHandler f.FormClosed, Sub() Me.Show()
        f.Show()
        Me.Hide()
    End Sub

End Class