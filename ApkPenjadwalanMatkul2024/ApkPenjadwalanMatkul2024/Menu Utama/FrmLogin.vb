Imports MySql.Data.MySqlClient
Public Class FrmLogin
    'kode untuk masuk kedalam sistem
    Private Sub BtnLogin_Click(sender As Object, e As EventArgs) Handles BtnLogin.Click
        'memanggil koneksi database 
        Call KoneksiDB()
        If TxtUser.Text = "" Then
            MsgBox("Nama User tidak boleh kosong", MsgBoxStyle.Exclamation, "Kosong!")
            TxtUser.Focus()
        ElseIf TxtPasswd.Text = "" Then
            MsgBox("Nama Password tidak boleh kosong", MsgBoxStyle.Exclamation,
         "Kosong!")
            TxtPasswd.Focus()

        Else
            CMD = New MySqlCommand("SELECT * FROM tbl_user WHERE  Nm_user='" &
         TxtUser.Text & "'", DbKoneksi)
            DR = CMD.ExecuteReader
            DR.Read()
            'logika masuk sebagai administrator 
            If Not DR.HasRows = 0 Then
                DR.Close()
                CMD = New MySqlCommand("SELECT * FROM tbl_user WHERE  Pass_User='" &
               TxtPasswd.Text & "'", DbKoneksi)
                DR = CMD.ExecuteReader
                DR.Read()
                If Not DR.HasRows = 0 Then
                    If DR.Item("Level_User") = "ADMINISTRATOR" And DR.Item("Nm_user") =
                 TxtUser.Text Then

                        'jika berhasil masuk maka fungsi dapat digunakan
                        With FrmMenuUtama
                            .LevelUser = "ADMINISTRATOR"
                            Me.Close()
                            .Show()
                            'menu data master
                            .DATAMASTERToolStripMenuItem.Enabled = True

                            'menu inpudatan data master
                            .FormJurusanToolStripMenuItem.Enabled = True
                            .InputDataMahasiswaToolStripMenuItem.Enabled = True

                            'Aplikasi 
                            .ABOUTBOXToolStripMenuItem.Enabled = True

                            'login dan loguot
                            .LoginSistemToolStripMenuItem.Enabled = False
                            .LogOutSistemToolStripMenuItem.Enabled = True
                        End With
                        'logika masuk sebagai mahasiswa 
                    ElseIf DR.Item("Level_User") = "USER" Or DR.Item("Level_User") =
                   "MAHASISWA" And DR.Item("Nm_user") = TxtUser.Text Then
                        'jika berhasil masuk maka fungsi dapat digunakan 
                        With FrmMenuUtama
                            .LevelUser = "MAHASISWA"
                            Me.Close()
                            .Show()
                            .DATAMASTERToolStripMenuItem.Enabled = True

                            .InputDataMahasiswaToolStripMenuItem.Enabled = False
                            .FormJurusanToolStripMenuItem.Enabled = True

                            .ABOUTBOXToolStripMenuItem.Enabled = True
                            .LoginSistemToolStripMenuItem.Enabled = False
                            .LogOutSistemToolStripMenuItem.Enabled = True

                        End With
                    Else
                        'pesan penolakan jika  tidak terdaftar
                        MsgBox("Anda tidak berhak menggunakan program ini!", vbCritical + vbOKOnly,
                       "Informasi")
                        TxtUser.Text = ""
                        TxtPasswd.Text = ""

                        Exit Sub
                    End If

                Else
                    'logika memasukan paswd sebanayak 3 kali 
                    If Hitung < 2 Then

                        MsgBox("Password masih salah, Silahkan Ulangi Lagi!! : " & Hitung,
                    vbCritical + vbOKOnly, "Warning")
                        TxtPasswd.Text = ""
                        TxtPasswd.Focus()
                        Hitung = Hitung + 1

                    Else
                        'pesan jika sudah salah dalam 3 kali
                        MsgBox("Anda Bukan User yang berhak!!", vbCritical + vbOKOnly, "Warning")
                        Me.Close()

                    End If
                End If
            Else
                'pasan jika beum terdaftar 
                MsgBox("Anda Belum Terdaftar!!", vbCritical + vbOKOnly, "Warning")
                TxtUser.Text = ""
                TxtPasswd.Text = ""
                TxtUser.Focus()
            End If
        End If
    End Sub

    'button batal 
    Private Sub BtnBatal_Click(sender As Object, e As EventArgs) Handles BtnBatal.Click
        Dim Pesan As String
        Pesan = MsgBox("Anda yakin Mau Keluar ?", vbQuestion + vbYesNo, "QUESTION")
        If Pesan = vbYes Then
            Me.Close()
        Else
            'jika batal maka kursor balik ke inputan user 
            TxtUser.Focus()
        End If
    End Sub
End Class