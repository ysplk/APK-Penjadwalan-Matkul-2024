Imports MySql.Data.MySqlClient
Public Class FrmBiodata
    Sub StatusMahasiswa()
        'membuat status mahasiswa yang akan ditampilkan kedalam objek combobox
        CmbStatus.Items.Clear()
        CmbStatus.Items.Add("AKTIF")
        CmbStatus.Items.Add("NON AKTIF")
        CmbStatus.Items.Add("CUTI AKADEMIK")
        CmbStatus.Items.Add("DROP OUT")
    End Sub

    Sub JenisKelamin()
        CmbJenisKelamin.Items.Clear()
        CmbJenisKelamin.Items.Add("LAKI-LAKI")
        CmbJenisKelamin.Items.Add("PEREMPUAN")
    End Sub

    Sub TampilNamaProdi()
        Call KoneksiDB()
        Kode_Jurusan = ""
        CMD = New MySqlCommand("SELECT tbl_prodi.Nm_Prodi
                                FROM tbl_prodi
                                ORDER BY tbl_prodi.Kd_Prodi", DbKoneksi)
        DR = CMD.ExecuteReader
        CmbJurusan.Items.Clear()
        Do While DR.Read
            CmbJurusan.Items.Add(DR.Item("Nm_Prodi"))
        Loop
        DR.Close()
    End Sub

    Private Sub BtnKeluarInputan_Click(sender As Object, e As EventArgs) Handles BtnKeluarInputan.Click
        FrmDataMahasiswa.Enabled = True
        If BtnKeluarInputan.Text = "KELUAR" Then
            pesan = MsgBox("Anda yakin ingin exit?", vbQuestion + vbYesNo, "Informasi")
            If pesan = vbYes Then
                Me.Close()
            End If
        Else
            BtnSimpanInputan.BackColor = Color.Red
            BtnSimpanInputan.Enabled = False
            BtnHapusInputan.BackColor = Color.Red
            BtnKeluarInputan.Text = "KELUAR"
        End If
    End Sub

    Private Sub BtnSimpanInputan_Click(sender As Object, e As EventArgs) Handles BtnSimpanInputan.Click
        Call KoneksiDB()

        If TxtNama.Text = "" Then
            MsgBox("Silahkan Isi Datanya", vbInformation, "Informasi")
        Else
            'PERINTA INSERT untuk menyimpan data ke dalam tabel mahasiswa
            Try


                If BtnSimpanInputan.Text = "SIMPAN" Then
                    SQLInsert = "INSERT INTO tbl_mahasiswa VALUE('" & LbNIM.Text & "','" _
                        & TxtNama.Text & "','" _
                        & CmbJenisKelamin.Text & "','" _
                        & TxtTempatLahir.Text & "','" _
                        & Format(DTTanggalLahir.Value, "yyyy-MM-dd") & "','" _
                        & TxtAlamat.Text & "','" _
                        & Kode_Jurusan & "','" _
                        & CmbStatus.Text & "')"
                    CMD = New MySqlCommand(SQLInsert, DbKoneksi)
                    CMD.ExecuteNonQuery()
                    FrmDataMahasiswa.FilterNamaProdiMahasiswa()
                    Me.Close()
                    FrmDataMahasiswa.Enabled = True

                    'Perintah untuk ubah / update data mahasiswa
                ElseIf BtnSimpanInputan.Text = "UBAH" Then
                    SQLUpdate = "UPDATE db_akademik_2024.tbl_mahasiswa 
                                    SET Nm_Mhs = '" & TxtNama.Text & "',
                                    JK_Mhs = '" & CmbJenisKelamin.Text & "',
                                    tmptlahir_Mhs = '" & TxtTempatLahir.Text & "',
                                    TglLahir_Mhs = '" & Format(DTTanggalLahir.Value, "yyyy-MM-dd") & "',
                                    Alamat_Mhs = '" & TxtAlamat.Text & "',
                                    Kd_Prodi = '" & Kode_Jurusan & "',
                                    Status_Mhs = '" & CmbStatus.Text & "' 
                                    WHERE
                                    NIK_Mhs = '" & LbNIM.Text & "'"

                    CMD = New MySqlCommand(SQLUpdate, DbKoneksi)
                    CMD.ExecuteReader()
                    FrmDataMahasiswa.FilterNamaProdiMahasiswa()
                    MsgBox("Data Berhasil Diubah:", vbInformation, "INFO")
                End If

                Me.Close()
                FrmDataMahasiswa.Show()
                FrmDataMahasiswa.Enabled = True
                FrmDataMahasiswa.TampilkanDataGridMahasiswa()
            Catch ex As Exception
                MsgBox("Gagal Menyimpan Data:" & ex.Message, vbCritical, "error")
            End Try
        End If

    End Sub

    Private Sub FrmBiodata_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Call KoneksiDB()
        Call TampilNamaProdi()
        Call JenisKelamin()
        Call StatusMahasiswa()
    End Sub

    Private Sub CmbJurusan_SelectedIndexChanged(sender As Object, e As EventArgs) Handles CmbJurusan.SelectedIndexChanged
        Call KoneksiDB()
        CMD = New MySqlCommand("SELECT * FROM tbl_prodi WHERE Nm_Prodi='" & CmbJurusan.Text & "'", DbKoneksi)
        DR = CMD.ExecuteReader
        DR.Read()
        If DR.HasRows Then
            Kode_Jurusan = DR.Item("Kd_Prodi")
            LbKdProdi.Text = Kode_Jurusan
        End If
        DR.Close()
    End Sub

    Private Sub CmbJurusan_DropDown(sender As Object, e As EventArgs) Handles CmbJurusan.DropDown
        CmbJurusan.SelectedIndex = -1
    End Sub

    Private Sub BtnHapusInputan_Click(sender As Object, e As EventArgs) Handles BtnHapusInputan.Click
        Call KoneksiDB()
        Dim Konfirmasi As String
        Konfirmasi = MsgBox("Anda yakin akan menghapus data ini?", vbYesNo + vbQuestion, "Informasi")
        If Konfirmasi = vbYes Then
            SQLHapus = "DELETE FROM tbl_mahasiswa WHERE tbl_mahasiswa.NIK_Mhs ='" & LbNIM.Text & "'"
            CMD = New MySqlCommand(SQLHapus, DbKoneksi)
            CMD.ExecuteNonQuery()
            Call FrmDataMahasiswa.TampilkanDataGridMahasiswa()

            BtnSimpanInputan.Enabled = False
            BtnSimpanInputan.BackColor = Color.Red

            BtnHapusInputan.Enabled = False
            BtnHapusInputan.BackColor = Color.Red
        Else
            Call FrmDataMahasiswa.TampilkanDataGridMahasiswa()
            BtnHapusInputan.Enabled = False
            BtnHapusInputan.BackColor = Color.Red
        End If

    End Sub
End Class