Imports MySql.Data.MySqlClient

Public Class FrmBiodata

    'MengAktifkan Form Data Grid Mahasiswa'
    Sub FormAktif()
        TxtNama.Enabled = True
        CmbJenisKelamin.Enabled = True
        TxtTempatLahir.Enabled = True
        DTTanggalLahir.Enabled = True
        TxtAlamat.Enabled = True
        CmbJurusan.Enabled = True
        CmbStatus.Enabled = True
    End Sub

    'Menonaktifkan form Data Grid Mahasiswa'
    Sub FormNonaktif()
        TxtNama.Enabled = False
        CmbJenisKelamin.Enabled = False
        TxtTempatLahir.Enabled = False
        DTTanggalLahir.Enabled = False
        TxtAlamat.Enabled = False
        CmbJurusan.Enabled = False
        CmbStatus.Enabled = False
    End Sub

    'Mengosongkan Seluruh data pada form inputan biodata mahasiswa'
    Sub KosongkanData()
        LbNIM.Text = ""
        TxtNama.Text = ""
        CmbJenisKelamin.SelectedIndex = -1
        TxtTempatLahir.Text = ""
        TxtAlamat.Text = ""
        LbKdProdi.Text = ""
        CmbJurusan.SelectedIndex = -1
        CmbStatus.Text = ""
    End Sub

    ' Logika Mengembalikan Form kepada awalnay
    Sub FormNormal()
        Call FormAktif()

        BtnSimpanInputan.Enabled = True
        BtnSimpanInputan.Text = "SIMPAN"
        BtnSimpanInputan.BackColor = Color.CornflowerBlue

        BtnHapusInputan.Enabled = False
        BtnHapusInputan.Text = "HAPUS"
        BtnHapusInputan.BackColor = Color.Red

        BtnKeluarInputan.Text = "KELUAR"
    End Sub
    'drop down status mahasiswa 
    Sub StatusMahasiswa()
        CmbStatus.Items.Clear()
        CmbStatus.Items.Add("AKTIF")
        CmbStatus.Items.Add("NON AKTIF")
        CmbStatus.Items.Add("CUTI AKADEMIK")
        CmbStatus.Items.Add("DROP OUT")
    End Sub

    'drop down jenis kelamin mahasiswa
    Sub JenisKelamin()
        CmbJenisKelamin.Items.Clear()
        CmbJenisKelamin.Items.Add("LAKI-LAKI")
        CmbJenisKelamin.Items.Add("PEREMPUAN")
    End Sub

    'menamoilkan nama prodi dengan query 
    Sub TampilNamaProdi()
        Call KoneksiDB()
        Kode_Jurusan = ""
        CMD = New MySqlCommand("SELECT Nm_Prodi FROM tbl_prodi ORDER BY Kd_Prodi", DbKoneksi)
        DR = CMD.ExecuteReader
        CmbJurusan.Items.Clear()
        Do While DR.Read
            CmbJurusan.Items.Add(DR.Item("Nm_Prodi"))
        Loop
        DR.Close()
    End Sub

    Private Sub FrmBiodata_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Call KoneksiDB()
        Call TampilNamaProdi()
        Call JenisKelamin()
        Call StatusMahasiswa()
    End Sub

    Private Sub BtnKeluarInputan_Click(sender As Object, e As EventArgs) Handles BtnKeluarInputan.Click
        FrmDataMahasiswa.Enabled = True

        If BtnKeluarInputan.Text = "KELUAR" Then
            If MsgBox("Anda yakin ingin exit?", vbQuestion + vbYesNo, "Informasi") = vbYes Then
                Me.Close()
            End If
        Else
            ' Logika Batal
            Call KosongkanData()
            BtnSimpanInputan.Enabled = False
            BtnSimpanInputan.BackColor = Color.Red

            BtnHapusInputan.Enabled = False
            BtnHapusInputan.BackColor = Color.Red

            BtnSimpanInputan.Text = "SIMPAN"
            BtnKeluarInputan.Text = "KELUAR"
        End If
    End Sub

    Private Sub BtnSimpanInputan_Click(sender As Object, e As EventArgs) Handles BtnSimpanInputan.Click
        Call KoneksiDB()

        If TxtNama.Text = "" Then
            MsgBox("Silahkan Isi Datanya", vbInformation, "Informasi")
            Exit Sub
        End If

        Try
            'kode simpan data 
            If BtnSimpanInputan.Text = "SIMPAN" Then

                SQLInsert = "INSERT INTO tbl_mahasiswa VALUES ('" & LbNIM.Text & "','" _
                            & TxtNama.Text & "','" _
                            & CmbJenisKelamin.Text & "','" _
                            & TxtTempatLahir.Text & "','" _
                            & Format(DTTanggalLahir.Value, "yyyy-MM-dd") & "','" _
                            & TxtAlamat.Text & "','" _
                            & Kode_Jurusan & "','" _
                            & CmbStatus.Text & "')"

                CMD = New MySqlCommand(SQLInsert, DbKoneksi)
                CMD.ExecuteNonQuery()

                MsgBox("Data Berhasil Disimpan", vbInformation, "Sukses")

                'kode  update 
            ElseIf BtnSimpanInputan.Text = "UBAH" Then
                SQLUpdate = "UPDATE tbl_mahasiswa SET " &
                            "Nm_Mhs = '" & TxtNama.Text & "', " &
                            "JK_Mhs = '" & CmbJenisKelamin.Text & "', " &
                            "tmptlahir_Mhs = '" & TxtTempatLahir.Text & "', " &
                            "TglLahir_Mhs = '" & Format(DTTanggalLahir.Value, "yyyy-MM-dd") & "', " &
                            "Alamat_Mhs = '" & TxtAlamat.Text & "', " &
                            "Kd_Prodi = '" & Kode_Jurusan & "', " &
                            "Status_Mhs = '" & CmbStatus.Text & "' " &
                            "WHERE NIK_Mhs = '" & LbNIM.Text & "'"

                CMD = New MySqlCommand(SQLUpdate, DbKoneksi)
                CMD.ExecuteNonQuery()

                MsgBox("Data Berhasil Diubah", vbInformation, "Sukses")
            End If

            ' Refresh DataGrid di form sebelah
            FrmDataMahasiswa.FilterNamaProdiMahasiswa()
            FrmDataMahasiswa.Enabled = True
            Me.Close()

        Catch ex As Exception
            MsgBox("Gagal Menyimpan Data: " & ex.Message, vbCritical, "Error")
        End Try
    End Sub

    Private Sub CmbJurusan_SelectedIndexChanged(sender As Object, e As EventArgs) Handles CmbJurusan.SelectedIndexChanged
        Call KoneksiDB()

        If CmbJurusan.Text = "" Then Exit Sub

        CMD = New MySqlCommand("SELECT Kd_Prodi FROM tbl_prodi WHERE Nm_Prodi='" & CmbJurusan.Text & "'", DbKoneksi)
        DR = CMD.ExecuteReader
        If DR.Read() Then
            Kode_Jurusan = DR.Item("Kd_Prodi")
            LbKdProdi.Text = Kode_Jurusan
        End If
        DR.Close()
    End Sub

    Private Sub BtnHapusInputan_Click(sender As Object, e As EventArgs) Handles BtnHapusInputan.Click
        If MsgBox("Anda yakin akan menghapus data ini?", vbYesNo + vbQuestion, "Konfirmasi") = vbYes Then
            Try
                Call KoneksiDB()
                SQLHapus = "DELETE FROM tbl_mahasiswa WHERE NIK_Mhs ='" & LbNIM.Text & "'"
                CMD = New MySqlCommand(SQLHapus, DbKoneksi)
                CMD.ExecuteNonQuery()

                MsgBox("Data Terhapus", vbInformation, "Info")

                FrmDataMahasiswa.FilterNamaProdiMahasiswa()
                FrmDataMahasiswa.Enabled = True
                Me.Close()
            Catch ex As Exception
                MsgBox("Gagal Hapus: " & ex.Message)
            End Try
        End If
    End Sub
End Class