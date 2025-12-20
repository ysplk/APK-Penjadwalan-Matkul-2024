Imports MySql.Data.MySqlClient
Public Class FrmLogin
    Private Sub BtnLogin_Click(sender As Object, e As EventArgs) Handles BtnLogin.Click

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

            If Not DR.HasRows = 0 Then
                DR.Close()
                CMD = New MySqlCommand("SELECT * FROM tbl_user WHERE  Pass_User='" &
               TxtPasswd.Text & "'", DbKoneksi)
                DR = CMD.ExecuteReader
                DR.Read()
                If Not DR.HasRows = 0 Then
                    If DR.Item("Level_User") = "ADMINISTRATOR" And DR.Item("Nm_user") =
                 TxtUser.Text Then

                        With FrmMenuUtama
                            Me.Close()
                            .Show()
                            .DATAMASTERToolStripMenuItem.Enabled = True
                            .ABOUTBOXToolStripMenuItem.Enabled = True
                            .LoginSistemToolStripMenuItem.Enabled = False
                            .LogOutSistemToolStripMenuItem.Enabled = True
                        End With

                    ElseIf DR.Item("Level_User") = "USER" Or DR.Item("Level_User") =
                   "Mahasiswa" And DR.Item("Nm_user") = TxtUser.Text Then
                    Else
                        MsgBox("Anda tidak berhak menggunakan program ini!", vbCritical + vbOKOnly,
                       "Informasi")
                        TxtUser.Text = ""
                        TxtPasswd.Text = ""

                        Exit Sub
                    End If

                Else

                    If Hitung < 2 Then

                        MsgBox("Password masih salah, Silahkan Ulangi Lagi!! : " & Hitung,
                    vbCritical + vbOKOnly, "Warning")
                        TxtPasswd.Text = ""
                        TxtPasswd.Focus()
                        Hitung = Hitung + 1

                    Else
                        MsgBox("Anda Bukan User yang berhak!!", vbCritical + vbOKOnly, "Warning")
                        Me.Close()

                    End If
                End If
            Else
                MsgBox("Anda Belum Terdaftar!!", vbCritical + vbOKOnly, "Warning")
                TxtUser.Text = ""
                TxtPasswd.Text = ""
                TxtUser.Focus()
            End If
        End If
    End Sub

End Class