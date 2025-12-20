Imports MySql.Data.MySqlClient

Public Class FrmJurusan

    'mengosongkan form jika ada isiniya 
    Sub Kosongkan()
        LbKdProdi.Text = ""
        TxtNamaProdi.Text = ""
    End Sub

    'membuiat kode prodi secara otomatis
    Sub MembuatKode()
        Call KoneksiDB()
        CMD = New MySqlCommand("SELECT Kd_Prodi FROM tbl_prodi ORDER BY Kd_Prodi DESC LIMIT 1", DbKoneksi)
        DR = CMD.ExecuteReader
        DR.Read()
        If Not DR.HasRows Then
            LbKdProdi.Text = "PR001"
        Else
            Dim Hitung As Long = Microsoft.VisualBasic.Right(DR.GetString(0), 3) + 1
            LbKdProdi.Text = "PR" & Microsoft.VisualBasic.Right("000" & Hitung, 3)
        End If
        DR.Close()
    End Sub

    Private Sub BtnKeluar_Click(sender As Object, e As EventArgs) Handles BtnKeluar.Click
        FrmDataJurusan.Enabled = True

        If BtnKeluar.Text = "KELUAR" Then
            Me.Close()
        Else
            ' Logika Batal
            Call Kosongkan()
            Me.Close()
        End If
    End Sub

    Private Sub BtnSimpan_Click(sender As Object, e As EventArgs) Handles BtnSimpan.Click
        If LbKdProdi.Text = "" Or TxtNamaProdi.Text = "" Then
            MsgBox("Data tidak boleh kosong!", vbExclamation)
            Exit Sub
        End If

        Call KoneksiDB()
        Try
            'menyimpan data inputan
            If BtnSimpan.Text = "SIMPAN" Then
                Dim SQL As String = "INSERT INTO tbl_prodi VALUES ('" & LbKdProdi.Text & "', '" & TxtNamaProdi.Text & "')"
                CMD = New MySqlCommand(SQL, DbKoneksi)
                CMD.ExecuteNonQuery()
                MsgBox("Data Jurusan Berhasil Disimpan", vbInformation)

                'mengubah data
            ElseIf BtnSimpan.Text = "UBAH" Then
                Dim SQL As String = "UPDATE tbl_prodi SET Nm_Prodi='" & TxtNamaProdi.Text & "' WHERE Kd_Prodi='" & LbKdProdi.Text & "'"
                CMD = New MySqlCommand(SQL, DbKoneksi)
                CMD.ExecuteNonQuery()
                MsgBox("Data Jurusan Berhasil Diubah", vbInformation)
            End If

            ' Refresh Grid di form sebelah & Tutup form ini
            FrmDataJurusan.TampilkanDataJurusan()
            FrmDataJurusan.Enabled = True
            Me.Close()

        Catch ex As Exception
            MsgBox("Gagal proses: " & ex.Message)
        End Try
    End Sub

    'menghapus data jurusan
    Private Sub BtnHapus_Click(sender As Object, e As EventArgs) Handles BtnHapus.Click
        If MsgBox("Yakin ingin menghapus jurusan " & TxtNamaProdi.Text & "?", vbQuestion + vbYesNo) = vbYes Then
            Try
                Call KoneksiDB()
                Dim SQL As String = "DELETE FROM tbl_prodi WHERE Kd_Prodi='" & LbKdProdi.Text & "'"
                CMD = New MySqlCommand(SQL, DbKoneksi)
                CMD.ExecuteNonQuery()
                'konfirmasi data sudah dihapus
                MsgBox("Data Terhapus", vbInformation)

                FrmDataJurusan.TampilkanDataJurusan()
                FrmDataJurusan.Enabled = True
                Me.Close()
            Catch ex As Exception
                'konfirmasi gagal menghapus karena prodi memiliki data didalamya
                MsgBox("Gagal Menghapus data karena Prodi Memeiliki data Mahasiswa: " & ex.Message)
            End Try
        End If
    End Sub
End Class