Imports MySql.Data.MySqlClient
Public Class FrmDataMahasiswa

    'membuat style data grid'
    Sub Aktifdatagridmahasiswa()
        With DataGridMahasiswa
            .EnableHeadersVisualStyles = False
            .ColumnHeadersDefaultCellStyle.Font = New Font("Arial", 9, FontStyle.Bold)
            .DefaultCellStyle.Font = New Font("Arial", 9)
            .ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.EnableResizing
            .ColumnHeadersHeight = 35

            'memberikan nama header'

            DataGridMahasiswa.Columns(0).Width = 130
            DataGridMahasiswa.Columns(0).HeaderText = "NIM"
            DataGridMahasiswa.Columns(0).HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter

            DataGridMahasiswa.Columns(1).Width = 290
            DataGridMahasiswa.Columns(1).HeaderText = "Nama"
            DataGridMahasiswa.Columns(1).HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter

            DataGridMahasiswa.Columns(2).Width = 200
            DataGridMahasiswa.Columns(2).HeaderText = "Jenis Kelamin"
            DataGridMahasiswa.Columns(2).HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter

            DataGridMahasiswa.Columns(3).Width = 200
            DataGridMahasiswa.Columns(3).HeaderText = "Tempat Lahir"
            DataGridMahasiswa.Columns(3).HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter

            DataGridMahasiswa.Columns(4).Width = 200
            DataGridMahasiswa.Columns(4).HeaderText = "Tanggal Lahir"
            DataGridMahasiswa.Columns(4).HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter

            DataGridMahasiswa.Columns(5).Width = 300
            DataGridMahasiswa.Columns(5).HeaderText = "Alamat"
            DataGridMahasiswa.Columns(5).HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter

            DataGridMahasiswa.Columns(6).Width = 420
            DataGridMahasiswa.Columns(6).HeaderText = "Nama Prodi"
            DataGridMahasiswa.Columns(6).HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter

            DataGridMahasiswa.Columns(7).Width = 120
            DataGridMahasiswa.Columns(7).HeaderText = "Status"
            DataGridMahasiswa.Columns(7).HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter
        End With
    End Sub

    'mengambil data dari database dengan query'
    Sub TampilkanDataGridMahasiswa()
        Call KoneksiDB()
        DA = New MySqlDataAdapter(" SELECT DISTINCT " &
                         " tbl_mahasiswa.NIK_Mhs, " &
                         " tbl_mahasiswa.Nm_Mhs, " &
                         " tbl_mahasiswa.JK_Mhs, " &
                         " tbl_mahasiswa.TmptLahir_Mhs, " &
                         " tbl_mahasiswa.TglLahir_Mhs, " &
                         " tbl_mahasiswa.Alamat_Mhs, " &
                         " tbl_prodi.Nm_Prodi, " &
                         " tbl_mahasiswa.Status_Mhs " &
                         " FROM " &
                         " tbl_mahasiswa " &
                         " INNER JOIN tbl_prodi ON tbl_mahasiswa.Kd_Prodi = tbl_prodi.Kd_Prodi " &
                         " ORDER BY NIK_Mhs ASC;", DbKoneksi)
        DS = New DataSet
        DS.Clear()
        DataGridMahasiswa.Columns.Clear()
        DA.Fill(DS)
        DataGridMahasiswa.DataSource = DS.Tables(0)
        DataGridMahasiswa.ReadOnly = True
        Call Aktifdatagridmahasiswa()
    End Sub

    'membuat drop down menggunakan cmd'
    Sub TampilkanNamaProdi()
        Call KoneksiDB()
        Kode_Jurusan = ""
        CMD = New MySqlCommand("SELECT tbl_prodi.Nm_Prodi FROM tbl_prodi 
                               ORDER BY tbl_prodi.Kd_Prodi", DbKoneksi)
        DR = CMD.ExecuteReader
        CmbNamaProdi.Items.Clear()
        Do While DR.Read
            CmbNamaProdi.Items.Add(DR.Item("Nm_Prodi"))
        Loop
        DR.Close()
    End Sub

    'filter jurusan'
    Sub FilterNamaProdiMahasiswa()
        Call KoneksiDB()

        'Menampilkan Filter Data Berdasarkan Prodi
        DA = New MySqlDataAdapter("SELECT DISTINCT
                                  tbl_mahasiswa.Nik_Mhs,
                                  tbl_mahasiswa.Nm_Mhs,
                                  tbl_mahasiswa.JK_Mhs,
                                  tbl_mahasiswa.tmptlahir_Mhs,
                                  tbl_mahasiswa.TglLahir_Mhs,
                                  tbl_mahasiswa.Alamat_Mhs,
                                  tbl_prodi.Nm_Prodi,
                                  tbl_mahasiswa.Status_Mhs 
                                  FROM tbl_mahasiswa
                                  INNER JOIN tbl_prodi ON tbl_mahasiswa.Kd_Prodi = tbl_prodi.Kd_Prodi 
                                  WHERE tbl_prodi.Nm_Prodi LIKE '" + CmbNamaProdi.Text + "'", DbKoneksi)
        DS = New DataSet
        DS.Clear()
        DA.Fill(DS)
        DataGridMahasiswa.DataSource = DS.Tables(0)
        DataGridMahasiswa.ReadOnly = True

        'memvalidassi data jurusan yang belum ada di datagrid atau database
        CMD = New MySqlCommand("SELECT DISTINCT
                                  tbl_mahasiswa.Nik_Mhs,
                                  tbl_mahasiswa.Nm_Mhs,
                                  tbl_mahasiswa.JK_Mhs,
                                  tbl_mahasiswa.tmptlahir_Mhs,
                                  tbl_mahasiswa.TglLahir_Mhs,
                                  tbl_mahasiswa.Alamat_Mhs,
                                  tbl_prodi.Nm_Prodi,
                                  tbl_mahasiswa.Status_Mhs 
                                  FROM tbl_mahasiswa
                                  INNER JOIN tbl_prodi ON tbl_mahasiswa.Kd_Prodi = tbl_prodi.Kd_Prodi 
                                  WHERE tbl_prodi.Nm_Prodi LIKE '" + CmbNamaProdi.Text + "'", DbKoneksi)
        DR = CMD.ExecuteReader
        DR.Read()

        If DR.HasRows Then
            CmbNamaProdi.Text = DR.Item("Nm_Prodi")
        Else
            MsgBox("Data Mahasiswa Jurusan " & CmbNamaProdi.Text & " Belum ada!!", vbCritical + vbOKOnly, "Warning")
            TampilkanDataGridMahasiswa()
            'CbNamaProdi.Select()
            Exit Sub
        End If
    End Sub

    'Memanggil Filter Jurusan'
    Private Sub CmbNamaJurusan_SelectedIndexChanged(sender As Object, e As EventArgs) Handles CmbNamaProdi.SelectedIndexChanged
        Call KoneksiDB()
        CMD = New MySqlCommand("SELECT * FROM tbl_prodi WHERE tbl_prodi.Nm_Prodi='" & CmbNamaProdi.Text & "'", DbKoneksi)
        DR = CMD.ExecuteReader
        DR.Read()
        If DR.HasRows Then
            Kode_Jurusan = DR.Item("Kd_Prodi")
            LbKdProdi.Text = Microsoft.VisualBasic.Right(Kode_Jurusan, 2)
        End If
        DR.Close()
        Call FilterNamaProdiMahasiswa()
    End Sub


    Private Sub TxtCariNama_TextChanged(sender As Object, e As EventArgs) Handles TxtCariNama.TextChanged

    End Sub

    'Untuk mencari Nama Mahasiswa Pada Data Grid'
    Private Sub BtnCari_Click(sender As Object, e As EventArgs) Handles BtnCari.Click
        Call KoneksiDB()
        'DA = New MySqlDataAdapter("SELECT * FROM tbl_mahasiswa WHERE tbl_mahasiswa.Nm_Mhs LIKE '%" & TxtCariNama.Text & "%'", DbKoneksi)
        DA = New MySqlDataAdapter("SELECT tbl_mahasiswa.*,tbl_prodi.Nm_Prodi FROM tbl_mahasiswa INNER JOIN tbl_prodi ON
                                    tbl_mahasiswa.Kd_Prodi=tbl_prodi.Kd_Prodi WHERE 
                                    tbl_prodi.Nm_Prodi='" & CmbNamaProdi.Text & "'
                                    AND tbl_mahasiswa.Nm_Mhs LIKE '%" & TxtCariNama.Text & "%'", DbKoneksi)
        DS = New DataSet
        DA.Fill(DS)
        DataGridMahasiswa.DataSource = DS.Tables(0)
    End Sub

    'Untuk Membuat Nim Mahasiswa'
    Sub MembuatNimMahasiswa(KodeProdi As String)
        Call KoneksiDB()
        Try
            'ambil tahun sekarang (misal 2025)
            Dim TahunSekarang As String = Format(Date.Now, "yyyy")

            'query : ambil Nim terakhir berdasarkan tahun dan kode prodi
            Dim SQL As String = "SELECT NIK_Mhs FROM tbl_mahasiswa " &
                    "WHERE LEFT(NIK_Mhs,6) = '" & TahunSekarang & KodeProdi & "' " &
                    "ORDER BY NIK_Mhs DESC LIMIT 1"
            Dim CMD As New MySqlCommand(SQL, DbKoneksi)
            Dim DR As MySqlDataReader = CMD.ExecuteReader()

            Dim Hasil As String
            Dim Hitung As Long

            If DR.Read() Then
                'ambil 3 digit terakhir dari NIM terakhir, lalu ditambah 1
                Hitung = CLng(Microsoft.VisualBasic.Right(DR.GetString(0), 3)) + 1
            Else
                'jika belum ada data di tahun ini dan prodi ini
                Hitung = 1
            End If

            DR.Close()

            'gabungkan jadi format : YYYY + kode prodi + 3 digit nomor urut
            Hasil = TahunSekarang & KodeProdi & Microsoft.VisualBasic.Right("000" & Hitung, 3)

            'tampil ke label atau textbox
            FrmBiodata.LbNIM.Text = Hasil

        Catch ex As Exception
            MessageBox.Show("Terjadi kesalahan saat membuat NIM" & ex.Message)
        End Try
    End Sub

    'Untuk Menampilkan Form tambah data'
    Private Sub BtnTambah_Click(sender As Object, e As EventArgs) Handles BtnTambah.Click
        If CmbNamaProdi.SelectedIndex = -1 Then
            MsgBox("Silahkan Pilih Nama prodi terlebih Dahulu", vbCritical + vbYes, "Peringatan")
            CmbNamaProdi.Focus()
        Else
            FrmBiodata.Show()
            Call MembuatNimMahasiswa(LbKdProdi.Text)
            Me.Enabled = False
            FrmBiodata.CmbJurusan.Text = CmbNamaProdi.Text
            FrmBiodata.BtnHapusInputan.Enabled = False
            FrmBiodata.BtnHapusInputan.BackColor = Color.Red
        End If
    End Sub

    Private Sub DataGridMahasiswa_CellMouseDoubleClick(sender As Object, e As DataGridViewCellMouseEventArgs) Handles DataGridMahasiswa.CellMouseDoubleClick
        On Error Resume Next
        FrmBiodata.Show()
        Me.Enabled = False

        FrmBiodata.BtnHapusInputan.Enabled = True
        FrmBiodata.BtnSimpanInputan.Enabled = True
        FrmBiodata.BtnSimpanInputan.Text = "UBAH"
        FrmBiodata.BackColor = Color.LightGray

        FrmBiodata.BtnKeluarInputan.Text = "BATAL"
        FrmBiodata.BtnHapusInputan.Enabled = True
        FrmBiodata.BtnHapusInputan.BackColor = Color.CornflowerBlue

        Call KoneksiDB()
        Dim baris As Integer
        CMD = New MySqlCommand("SELECT DISTINCT
                                  tbl_mahasiswa.NIK_Mhs,tbl_mahasiswa.Nm_Mhs,
                                  tbl_mahasiswa.JK_Mhs,tbl_mahasiswa.tmptlahir_Mhs,
                                  tbl_mahasiswa.TglLahir_Mhs,tbl_mahasiswa.Alamat_Mhs,tbl_mahasiswa.Status_Mhs 
                                  FROM tbl_mahasiswa
                                  INNER JOIN tbl_prodi ON tbl_mahasiswa.Kd_Prodi = tbl_prodi.Kd_Prodi 
                                  WHERE tbl_mahasiswa.NIK_Mhs='" + DataGridMahasiswa.Item(0, baris).Value + "'", DbKoneksi)
        DR = CMD.ExecuteReader
        DR.Read()
        baris = Me.DataGridMahasiswa.CurrentRow.Index
        With DataGridMahasiswa.Rows.Item(baris)
            FrmBiodata.LbNIM.Text = .Cells(0).Value
            FrmBiodata.TxtNama.Text = .Cells(1).Value
            FrmBiodata.CmbJenisKelamin.Text = .Cells(2).Value
            FrmBiodata.TxtTempatLahir.Text = .Cells(3).Value
            FrmBiodata.DTTanggalLahir.Value = .Cells(4).Value
            FrmBiodata.TxtAlamat.Text = .Cells(5).Value
            FrmBiodata.CmbJurusan.Text = CmbNamaProdi.Text
            FrmBiodata.CmbStatus.Text = .Cells(6).Value
        End With
    End Sub


    'load berfungsi bakal awal muncul  from'
    Private Sub Data_Mahasiswa_load(sender As Object, e As EventArgs) Handles MyBase.Load
        Call KoneksiDB()
        Call TampilkanDataGridMahasiswa()
        Call TampilkanNamaProdi()
    End Sub

    Private Sub BtnKeluar_Click(sender As Object, e As EventArgs) Handles BtnKeluar.Click
        If MsgBox("Anda Yakin Ingin Keluar Dari Form Data Mahasiswa ?", vbQuestion + vbYesNo, "Informasi") = vbYes Then
            Me.Close()
        End If
    End Sub
End Class