Imports MySql.Data.MySqlClient

Public Class FrmDataJurusan

    'menonaktifkan beberapa fungsi form
    Sub FormNonAktif()
        TxtCariProdi.Enabled = False
        BtnCari.Enabled = False
        DataGridProdi.Enabled = False

        'mengubah tulisan 
        BtnTambah.Text = "Aktif Form"
        BtnTambah.BackColor = Color.CornflowerBlue
        BtnTambah.ForeColor = Color.White

        BtnKeluar.Text = "Batal"
        BtnKeluar.BackColor = Color.CornflowerBlue
        BtnKeluar.ForeColor = Color.White
    End Sub

    'menganktifkan seluruh fungsi form 
    Sub FormAktif()
        TxtCariProdi.Enabled = True
        BtnCari.Enabled = True
        DataGridProdi.Enabled = True

        'mengembalikan pada tulisan yang awal
        BtnTambah.Text = "Tambah Data"
        BtnTambah.BackColor = Color.White
        BtnTambah.ForeColor = Color.Black

        BtnKeluar.Text = "Keluar"
        BtnKeluar.BackColor = Color.White
        BtnKeluar.ForeColor = Color.Black

    End Sub

    'mengaktifkan data grid jurusan 
    Sub AktifdatagridJurusan()

        'style data grid jurusan 
        With DataGridProdi
            .EnableHeadersVisualStyles = False
            .ColumnHeadersDefaultCellStyle.Font = New Font("Arial", 9, FontStyle.Bold)
            .DefaultCellStyle.Font = New Font("Arial", 9)
            .ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.EnableResizing
            .ColumnHeadersHeight = 35

            'style dan penamaan header data grid 
            .Columns(0).Width = 130
            .Columns(0).HeaderText = "KODE PRODI"
            .Columns(0).HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter

            .Columns(1).Width = 350
            .Columns(1).HeaderText = "NAMA JURUSAN"
            .Columns(1).HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter
        End With
    End Sub

    ' Sub untuk menampilkan data ke Grid
    Sub TampilkanDataJurusan()
        Call KoneksiDB()
        DA = New MySqlDataAdapter("SELECT * FROM tbl_prodi ORDER BY Kd_Prodi ASC", DbKoneksi)
        DS = New DataSet
        DS.Clear()
        DA.Fill(DS)
        DataGridProdi.Columns.Clear()
        DataGridProdi.DataSource = DS.Tables(0)
        DataGridProdi.ReadOnly = True
        Call AktifdatagridJurusan()
    End Sub

    'untuk menjalkan beberapa sub saat awal mulai
    Private Sub FrmDataJurusan_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Call KoneksiDB()
        Call TampilkanDataJurusan()

        If FrmMenuUtama.LevelUser = "MAHASISWA" Then
            BtnTambah.Enabled = False
            TxtCariProdi.Enabled = True
            BtnCari.Enabled = True
            DataGridProdi.Enabled = True
            BtnKeluar.Enabled = True
        Else
            Call FormNonAktif()
        End If
    End Sub

    ' Tombol cari nama jurusan / prodi 
    Private Sub Btncari_Click(sender As Object, e As EventArgs) Handles BtnCari.Click
        Call KoneksiDB()
        DA = New MySqlDataAdapter("SELECT * FROM tbl_prodi WHERE Nm_Prodi LIKE '%" & TxtCariProdi.Text & "%'", DbKoneksi)
        DS = New DataSet
        DS.Clear()
        DA.Fill(DS)


        DataGridProdi.Columns.Clear()
        DataGridProdi.DataSource = DS.Tables(0)

        ' Panggil lagi formatting-nya
        Call AktifdatagridJurusan()
    End Sub

    ' Tombol Tambah Data 
    Private Sub BtnTambah_Click(sender As Object, e As EventArgs) Handles BtnTambah.Click
        'pemicu awal untuk mengaktifkan seluruh fungsi form
        If BtnTambah.Text = "Aktif Form" Then
            Call FormAktif()
            Exit Sub
        End If
        FrmJurusan.Show()
        Me.Enabled = False

        ' membersihakan form 
        FrmJurusan.Kosongkan()
        FrmJurusan.BtnSimpan.Text = "SIMPAN"

        Call FrmJurusan.MembuatKode()

        FrmJurusan.LbKdProdi.Enabled = True

        FrmJurusan.BtnHapus.Enabled = False
        FrmJurusan.BtnHapus.BackColor = Color.Red
    End Sub

    ' Double klik untuk melakukan pengediatan data 
    Private Sub DataGridProdi_CellMouseDoubleClick(sender As Object, e As DataGridViewCellMouseEventArgs) Handles DataGridProdi.CellMouseDoubleClick
        'pengecekan error 

        'logika tolak CRUD untuk Mahasiswa
        If FrmMenuUtama.LevelUser = "MAHASISWA" Then Exit Sub
        If BtnTambah.Text = "Aktif Form" Then Exit Sub

        If e.RowIndex < 0 Then Exit Sub

        Try
            'menampilkan inputtan jurasan 
            FrmJurusan.Show()
            Me.Enabled = False

            ' warna tampilan form inputan jurusan 
            FrmJurusan.BackColor = Color.LightGray


            Dim baris As Integer = DataGridProdi.CurrentRow.Index
            FrmJurusan.LbKdProdi.Text = DataGridProdi.Rows(baris).Cells(0).Value
            FrmJurusan.TxtNamaProdi.Text = DataGridProdi.Rows(baris).Cells(1).Value

            ' Setting Tombol jadi mode UBAH
            With FrmJurusan.BtnSimpan
                .Text = "UBAH"
                .BackColor = Color.CornflowerBlue
                .ForeColor = Color.White
                .FlatStyle = FlatStyle.Flat
            End With

            ' Aktifin tombol Hapus
            With FrmJurusan.BtnHapus
                .Enabled = True
                .BackColor = Color.Red
                .ForeColor = Color.White
                .FlatStyle = FlatStyle.Flat
            End With

            ' Tombol Keluar jadi Batal
            FrmJurusan.BtnKeluar.Text = "BATAL"

            ' disable kode prodi 
            FrmJurusan.LbKdProdi.Enabled = False

        Catch ex As Exception
            MsgBox("Error pilih data: " & ex.Message)
            Me.Enabled = True
        End Try
        If FrmMenuUtama.LevelUser = "MAHASISWA" Then Exit Sub
        If BtnTambah.Text = "Aktif Form" Then Exit Sub

    End Sub

    'buttom keluar 
    Private Sub BtnKeluar_Click(sender As Object, e As EventArgs) Handles BtnKeluar.Click
        'klik batal = keluar dan memangil form dalam keadaan disanble
        If BtnKeluar.Text = "Batal" Then
            Call FormNonAktif()
            Me.Close()
            Exit Sub
        End If

        'konfiramsi keluar
        If MsgBox("Yakin ingin tutup data jurusan?", vbQuestion + vbYesNo, "Konfirmasi") = vbYes Then
            Me.Close()
        End If
    End Sub
End Class