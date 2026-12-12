
Public Class FormLogin
        Private percobaan As Integer = 0

        ' Daftar user yang boleh masuk (password = username)
        Private ReadOnly daftarUser As String() = {"fikri", "aini", "naurah"}

        Private Sub FormLogin_Load(sender As Object, e As EventArgs) Handles MyBase.Load
            txtPassword.UseSystemPasswordChar = True
            Me.AcceptButton = btnLogin
            txtUsername.Focus()
        End Sub

        Private Sub btnLogin_Click(sender As Object, e As EventArgs) Handles btnLogin.Click
            Dim user As String = txtUsername.Text.Trim().ToLower()
            Dim pass As String = txtPassword.Text

            ' 1. Kolom kosong
            If user = "" OrElse pass = "" Then
                MessageBox.Show("Username dan password harus diisi.", "Peringatan",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning)
                txtUsername.Focus()
                Return
            End If

            ' 2. Cek: username ada di daftar DAN password sama dengan username
            If Array.IndexOf(daftarUser, user) >= 0 AndAlso pass = user Then
                Me.Hide()
            Kuliner_Nusantara.Show()      ' langsung masuk ke form utama
        Else
                percobaan += 1
                If percobaan >= 3 Then
                    MessageBox.Show("Salah 3 kali. Aplikasi akan ditutup.", "Akses Ditolak",
                                    MessageBoxButtons.OK, MessageBoxIcon.Stop)
                    Application.Exit()
                Else
                    MessageBox.Show("Username atau password salah. Sisa percobaan: " & (3 - percobaan),
                                    "Login Gagal", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    txtpassword.Clear()
                    txtpassword.Focus()
                End If
            End If
        End Sub

        Private Sub lnkLupa_LinkClicked(sender As Object, e As LinkLabelLinkClickedEventArgs) Handles lnkLupa.LinkClicked
            MessageBox.Show("Silakan hubungi administrator.", "Lupa Password",
                            MessageBoxButtons.OK, MessageBoxIcon.Information)
        End Sub
    End Class
