
Imports MySql.Data.MySqlClient

Public Class pembayaran

    Public Property IdPesananDipilih As String = ""

    Private metodeTerpilih As String = ""
    Private Sub loadData()

        Try
            Using conn As MySqlConnection = getConnection()

                Dim query As String =
                    "SELECT id_pembayaran, id_pesanan, total_bayar, " &
                    "metode_bayar AS METODE " &
                    "FROM pembayaran ORDER BY id_pembayaran ASC"

                Using adapter As New MySqlDataAdapter(query, conn)

                    Dim dt As New DataTable()
                    adapter.Fill(dt)

                    dgvPembayaran.DataSource = dt

                End Using

            End Using

        Catch ex As Exception
            MessageBox.Show("Gagal memuat data: " & ex.Message)
        End Try

    End Sub

    ' =====================================
    ' MENGAMBIL METODE PEMBAYARAN
    ' =====================================
    Private Function AmbilMetodePembayaran() As String

        If rdoQris.Checked Then
            Return "QRIS"

        ElseIf rdoDana.Checked Then
            Return "DANA"

        ElseIf rdoGopay.Checked Then
            Return "GOPAY"

        ElseIf rdoOvo.Checked Then
            Return "OVO"

        ElseIf rdoTunai.Checked Then
            Return "TUNAI"

        ElseIf rbtransfer.Checked Then
            Return "TRANSFER BANK"

        End If

        Return ""

    End Function

    ' =====================================
    ' MEMASTIKAN HANYA SATU RADIOBUTTON
    ' =====================================
    Private Sub RadioMetode_CheckedChanged(
        sender As Object,
        e As EventArgs
    )

        Dim rb As RadioButton = DirectCast(sender, RadioButton)

        If Not rb.Checked Then Return

        Dim semuaRadio As RadioButton() = {
            rdoQris,
            rdoDana,
            rdoGopay,
            rdoOvo,
            rdoTunai,
            rbtransfer
        }

        For Each item As RadioButton In semuaRadio

            If item IsNot rb Then
                item.Checked = False
            End If

        Next

    End Sub

    ' =====================================
    ' FORM LOAD
    ' =====================================
    Private Sub pembayaran_Load(
        sender As Object,
        e As EventArgs
    ) Handles MyBase.Load

        ' Hubungkan event semua RadioButton
        AddHandler rdoQris.CheckedChanged, AddressOf RadioMetode_CheckedChanged
        AddHandler rdoDana.CheckedChanged, AddressOf RadioMetode_CheckedChanged
        AddHandler rdoGopay.CheckedChanged, AddressOf RadioMetode_CheckedChanged
        AddHandler rdoOvo.CheckedChanged, AddressOf RadioMetode_CheckedChanged
        AddHandler rdoTunai.CheckedChanged, AddressOf RadioMetode_CheckedChanged
        AddHandler rbtransfer.CheckedChanged, AddressOf RadioMetode_CheckedChanged

        dgvPembayaran.AutoSizeColumnsMode =
            DataGridViewAutoSizeColumnsMode.Fill

        dgvPembayaran.ReadOnly = True
        dgvPembayaran.AllowUserToAddRows = False
        dgvPembayaran.SelectionMode =
            DataGridViewSelectionMode.FullRowSelect

        loadData()
        resetform()

        If IdPesananDipilih <> "" Then
            TampilkanPembayaran(IdPesananDipilih)
        End If

    End Sub

    ' =====================================
    ' MENAMPILKAN PESANAN
    ' =====================================
    Private Sub TampilkanPembayaran(idPesanan As String)

        Try
            Using conn As MySqlConnection = getConnection()

                conn.Open()

                ' Cek pembayaran sebelumnya
                Dim queryCek As String =
                    "SELECT id_pembayaran, total_bayar, metode_bayar " &
                    "FROM pembayaran WHERE id_pesanan=@id LIMIT 1"

                Using cmd As New MySqlCommand(queryCek, conn)

                    cmd.Parameters.AddWithValue("@id", idPesanan)

                    Using rd As MySqlDataReader = cmd.ExecuteReader()

                        If rd.Read() Then

                            txtIdPembayaran.Text =
                                rd("id_pembayaran").ToString()

                            txtIdPesanan.Text = idPesanan

                            lbltotal.Text =
                                Convert.ToDecimal(rd("total_bayar")).ToString("0")

                            PilihMetode(rd("metode_bayar").ToString())

                            txtIdPembayaran.ReadOnly = True

                            Return

                        End If

                    End Using

                End Using

                ' Menghitung total pesanan
                Dim queryTotal As String =
                    "SELECT COALESCE(mk.harga,0) + COALESCE(mn.harga,0) " &
                    "FROM pesanan ps " &
                    "LEFT JOIN makanan mk ON ps.id_makanan=mk.id_makanan " &
                    "LEFT JOIN minuman mn ON ps.id_minuman=mn.id_minuman " &
                    "WHERE ps.id_pesanan=@id"

                Using cmd As New MySqlCommand(queryTotal, conn)

                    cmd.Parameters.AddWithValue("@id", idPesanan)

                    Dim hasil As Object = cmd.ExecuteScalar()

                    Dim total As Decimal =
                        If(hasil Is Nothing OrElse IsDBNull(hasil),
                           0D,
                           Convert.ToDecimal(hasil))

                    lbltotal.Text = total.ToString("0")

                End Using

                txtIdPesanan.Text = idPesanan

                If idPesanan.Length > 2 Then
                    txtIdPembayaran.Text =
                        "BY" & idPesanan.Substring(2)
                End If

                txtIdPembayaran.ReadOnly = False

            End Using

        Catch ex As Exception

            MessageBox.Show("Gagal menampilkan pesanan: " & ex.Message)

        End Try

    End Sub

    ' =====================================
    ' MEMILIH RADIOBUTTON DARI DATABASE
    ' =====================================
    Private Sub PilihMetode(metode As String)

        rdoQris.Checked = (metode = "QRIS")
        rdoDana.Checked = (metode = "DANA")
        rdoGopay.Checked = (metode = "GOPAY")
        rdoOvo.Checked = (metode = "OVO")
        rdoTunai.Checked = (metode = "TUNAI")
        rbtransfer.Checked = (metode = "TRANSFER BANK")

    End Sub

    ' =====================================
    ' RESET FORM
    ' =====================================
    Private Sub resetform()

        txtIdPembayaran.Clear()
        txtIdPesanan.Clear()

        lbltotal.Text = ""

        rdoQris.Checked = False
        rdoDana.Checked = False
        rdoGopay.Checked = False
        rdoOvo.Checked = False
        rdoTunai.Checked = False
        rbtransfer.Checked = False

        metodeTerpilih = ""

        txtIdPembayaran.ReadOnly = False

    End Sub


    Private Sub btnBayar_Click(
    sender As Object,
    e As EventArgs
) Handles btnBayar.Click

        ' Ambil metode pembayaran
        metodeTerpilih = AmbilMetodePembayaran()

        ' Validasi metode
        If metodeTerpilih = "" Then

            MessageBox.Show(
            "Silakan pilih metode pembayaran terlebih dahulu!",
            "Peringatan",
            MessageBoxButtons.OK,
            MessageBoxIcon.Warning
        )

            Exit Sub
        End If

        ' Validasi ID
        If txtIdPembayaran.Text.Trim() = "" OrElse
       txtIdPesanan.Text.Trim() = "" Then

            MessageBox.Show("ID pembayaran atau ID pesanan kosong!")
            Exit Sub

        End If

        Try

            Using conn As MySqlConnection = getConnection()

                conn.Open()

                Dim query As String =
                "UPDATE pembayaran SET " &
                "metode_bayar=@metode, " &
                "status='Lunas' " &
                "WHERE id_pembayaran=@id " &
                "AND id_pesanan=@pesanan"

                Using cmd As New MySqlCommand(query, conn)

                    cmd.Parameters.AddWithValue(
                    "@metode", metodeTerpilih)

                    cmd.Parameters.AddWithValue(
                    "@id", txtIdPembayaran.Text.Trim())

                    cmd.Parameters.AddWithValue(
                    "@pesanan", txtIdPesanan.Text.Trim())

                    Dim hasil As Integer = cmd.ExecuteNonQuery()

                    If hasil = 0 Then

                        MessageBox.Show(
                        "Data pembayaran tidak ditemukan!",
                        "Peringatan",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    )

                        Exit Sub

                    End If

                End Using

            End Using


            loadData()

            MessageBox.Show(
            "Pembayaran berhasil!" & vbCrLf & vbCrLf &
            "ID Pembayaran : " & txtIdPembayaran.Text & vbCrLf &
            "ID Pesanan : " & txtIdPesanan.Text & vbCrLf &
            "Metode : " & metodeTerpilih,
            "Pembayaran Berhasil",
            MessageBoxButtons.OK,
            MessageBoxIcon.Information
        )

            resetform()

        Catch ex As Exception

            MessageBox.Show(
            "Pembayaran gagal: " & ex.Message,
            "Error",
            MessageBoxButtons.OK,
            MessageBoxIcon.Error
        )

        End Try

    End Sub


    ' =====================================
    ' TOMBOL RESET
    ' =====================================
    Private Sub btnReset_Click(
        sender As Object,
        e As EventArgs
    ) Handles btnReset.Click

        resetform()

    End Sub

    ' =====================================
    ' KLIK DATA GRID VIEW
    ' =====================================
    Private Sub dgvPembayaran_CellClick(
        sender As Object,
        e As DataGridViewCellEventArgs
    ) Handles dgvPembayaran.CellClick

        If e.RowIndex < 0 Then Return

        Dim row As DataGridViewRow =
            dgvPembayaran.Rows(e.RowIndex)

        txtIdPembayaran.Text =
            row.Cells("id_pembayaran").Value.ToString()

        txtIdPesanan.Text =
            row.Cells("id_pesanan").Value.ToString()

        lbltotal.Text =
            row.Cells("total_bayar").Value.ToString()

        PilihMetode(
            row.Cells("METODE").Value.ToString()
        )

        txtIdPembayaran.ReadOnly = True

    End Sub

End Class
