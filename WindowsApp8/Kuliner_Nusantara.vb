
Public Class Kuliner_Nusantara

    Private currentForm As Form = Nothing

    Public Sub LoadForm(ByVal form As Form)

        ' Menghapus form sebelumnya
        If currentForm IsNot Nothing Then
            pnlconten.Controls.Remove(currentForm)
            currentForm.Close()
            currentForm.Dispose()
            currentForm = Nothing
        End If

        form.TopLevel = False
        form.FormBorderStyle = FormBorderStyle.None
        form.Dock = DockStyle.Fill
        pnlconten.Controls.Add(form)
        currentForm = form
        form.Show()
    End Sub

    Private Sub btnMenuMakanan_Click(sender As Object, e As EventArgs) Handles btnMenuMakanan.Click
        LoadForm(New menu_makanan())
    End Sub

    Private Sub btnpembeli_Click(sender As Object, e As EventArgs) Handles btnpembeli.Click
        LoadForm(New pembeli())
    End Sub

    Private Sub btnpetugas_Click(sender As Object, e As EventArgs) Handles btnpetugas.Click
        LoadForm(New petugas())
    End Sub
    Private Sub btnbayar_Click(sender As Object, e As EventArgs) Handles btnbayar.Click
        LoadForm(New pembayaran())
    End Sub
    Private Sub DASHBOARD_Click(sender As Object, e As EventArgs) Handles DASHBOARD.Click, btnexit.Click
        LoadForm(New FormDasbor())
    End Sub
    Private Sub MINUMAN_Click(sender As Object, e As EventArgs) Handles btnMenuMinuman.Click
        LoadForm(New menu_minuman())
    End Sub

    Private Sub pesanan1_Click(sender As Object, e As EventArgs) Handles btnpesanan.Click
        LoadForm(New pesanan1())
    End Sub

    Private Sub btnexit_Click(sender As Object, e As EventArgs) Handles btnexit.Click
        Application.Exit()
    End Sub

    Private Sub Kuliner_Nusantara_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadForm(New FormDasbor)

    End Sub
End Class
