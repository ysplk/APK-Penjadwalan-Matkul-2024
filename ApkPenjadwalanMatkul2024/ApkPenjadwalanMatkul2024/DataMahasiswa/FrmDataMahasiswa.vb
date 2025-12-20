Imports MySql.Data.MySqlClient

Public Class FrmDataMahasiswa

    Private isloading As Boolean = True

    '===================================================================
    ' 1. PENGATURAN FORM & OBJEK
    '===================================================================

    Sub FormNonaktif()
        CmbNamaProdi.Enabled = False
        TxtCariNama.Enabled = False
        BtnCari.Enabled = False
        DataGridMahasiswa.Enabled = False
        CmbAngkatan.Enabled = False
    End Sub

    Sub FormAktif()
        CmbNamaProdi.Enabled = True
        TxtCariNama.Enabled = True
        BtnCari.Enabled = True
        DataGridMahasiswa.Enabled = True
        CmbAngkatan.Enabled = True

        BtnTambah.Enabled = True
        BtnTambah.Text = "Tambah Data"
        BtnTambah.BackColor = Color.White
        BtnTambah.ForeColor = Color.Black

        BtnKeluar.Enabled = True
        BtnKeluar.Text = "Keluar"
        BtnKeluar.BackColor = Color.White
        BtnKeluar.ForeColor = Color.Black
    End Sub

    Sub KosongkanData()
        CmbNamaProdi.SelectedIndex = -1
        CmbAngkatan.SelectedIndex = -1
        TxtCariNama.Text = ""
        LbKdProdi.Text = ""
    End Sub

    Sub FormNormal()
        Call KosongkanData()
        Call FormAktif()
        BtnKeluar.Text = "Keluar"
    End Sub

    '===================================================================
    ' 2. PENGATURAN DATAGRID (TAMPILAN)
    '===================================================================
    Sub Aktifdatagridmahasiswa()
        With DataGridMahasiswa
            .EnableHeadersVisualStyles = False
            .ColumnHeadersDefaultCellStyle.Font = New Font("Arial", 9, FontStyle.Bold)
            .DefaultCellStyle.Font = New Font("Arial", 9)
            .ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.EnableResizing
            .ColumnHeadersHeight = 35

            ' -- KOLOM 0: NIM --
            .Columns(0).Width = 130
            .Columns(0).HeaderText = "NIM"
            .Columns(0).HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter

            ' -- KOLOM 1: NAMA --
            .Columns(1).Width = 290
            .Columns(1).HeaderText = "NAMA"
            .Columns(1).HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter

            ' -- KOLOM 2: JK --
            .Columns(2).Width = 200
            .Columns(2).HeaderText = "JENIS KELAMIN"
            .Columns(2).HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter

            ' -- KOLOM 3: TEMPAT LAHIR --
            .Columns(3).Width = 200
            .Columns(3).HeaderText = "TEMPAT LAHIR"
            .Columns(3).HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter

            ' -- KOLOM 4: TGL LAHIR --
            .Columns(4).Width = 200
            .Columns(4).HeaderText = "TANGGAL LAHIR"
            .Columns(4).HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter

            ' -- KOLOM 5: ALAMAT --
            .Columns(5).Width = 300
            .Columns(5).HeaderText = "ALAMAT"
            .Columns(5).HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter

            ' -- KOLOM 6: NAMA PRODI (Ini udah bener posisinya sebelum Status) --
            .Columns(6).Width = 420
            .Columns(6).HeaderText = "NAMA PRODI"
            .Columns(6).HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter

            ' -- KOLOM 7: STATUS --
            .Columns(7).Width = 120
            .Columns(7).HeaderText = "STATUS"
            .Columns(7).HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter
        End With
    End Sub

    '===================================================================
    ' 3. LOAD DATA AWAL (DEFAULT)
    '===================================================================
    Sub TampilkanDataGridMahasiswa()
        Call KoneksiDB()
        ' Query ini udah bener urutannya: Alamat -> Nm_Prodi -> Status
        DA = New MySqlDataAdapter("SELECT DISTINCT " &
                                  "tbl_mahasiswa.NIK_Mhs, " &
                                  "tbl_mahasiswa.Nm_Mhs, " &
                                  "tbl_mahasiswa.JK_Mhs, " &
                                  "tbl_mahasiswa.TmptLahir_Mhs, " &
                                  "tbl_mahasiswa.TglLahir_Mhs, " &
                                  "tbl_mahasiswa.Alamat_Mhs, " &
                                  "tbl_prodi.Nm_Prodi, " &
                                  "tbl_mahasiswa.Status_Mhs " &
                                  "FROM tbl_mahasiswa " &
                                  "INNER JOIN tbl_prodi ON tbl_mahasiswa.Kd_Prodi = tbl_prodi.Kd_Prodi " &
                                  "ORDER BY NIK_Mhs ASC;", DbKoneksi)
        DS = New DataSet
        DS.Clear()
        DataGridMahasiswa.Columns.Clear()
        DA.Fill(DS)
        DataGridMahasiswa.DataSource = DS.Tables(0)
        DataGridMahasiswa.ReadOnly = True
        Call Aktifdatagridmahasiswa()
    End Sub

    '===================================================================
    ' 4. COMBIBOX & FILTER PRODI
    '===================================================================
    Sub TampilkanNamaProdi()
        Try
            Call KoneksiDB()
            Dim Query As String = "SELECT tbl_prodi.Kd_Prodi, tbl_prodi.Nm_Prodi FROM tbl_prodi ORDER BY tbl_prodi.Kd_Prodi"
            DA = New MySqlDataAdapter(Query, DbKoneksi)
            Dim DT As New DataTable
            DA.Fill(DT)

            CmbNamaProdi.DataSource = DT
            CmbNamaProdi.DisplayMember = "Nm_Prodi"
            CmbNamaProdi.ValueMember = "Kd_Prodi"
            CmbNamaProdi.SelectedIndex = -1
            LbKdProdi.Text = ""

        Catch ex As Exception
            MsgBox("Gagal memuat data Prodi: " & ex.Message, vbCritical)
        End Try
    End Sub

    Sub FilterNamaProdiMahasiswa()
        Try
            If CmbNamaProdi.SelectedIndex < 0 Then Exit Sub
            If CmbNamaProdi.SelectedValue Is Nothing Then Exit Sub

            Call KoneksiDB()
            ' Query Filter Prodi: Pastikan urutan Alamat, Nama Prodi, Status konsisten
            Dim Query As String = "SELECT DISTINCT tbl_mahasiswa.NIK_Mhs, tbl_mahasiswa.Nm_Mhs, " &
                                  "tbl_mahasiswa.JK_Mhs, tbl_mahasiswa.tmptlahir_Mhs, tbl_mahasiswa.TglLahir_Mhs, " &
                                  "tbl_mahasiswa.Alamat_Mhs, tbl_prodi.Nm_Prodi, tbl_mahasiswa.Status_Mhs " &
                                  "FROM tbl_mahasiswa " &
                                  "INNER JOIN tbl_prodi ON tbl_mahasiswa.Kd_Prodi = tbl_prodi.Kd_Prodi " &
                                  "WHERE tbl_prodi.Kd_Prodi = @KdProdi"

            DA = New MySqlDataAdapter(Query, DbKoneksi)
            DA.SelectCommand.Parameters.AddWithValue("@KdProdi", CmbNamaProdi.SelectedValue)

            DS = New DataSet
            DA.Fill(DS)

            DataGridMahasiswa.DataSource = DS.Tables(0)
            DataGridMahasiswa.ReadOnly = True

            If DS.Tables(0).Rows.Count = 0 Then
                MsgBox("Data Mahasiswa Jurusan " & CmbNamaProdi.Text & " Belum ada!!", vbInformation, "Informasi")
                CmbNamaProdi.Focus()
            End If

        Catch ex As Exception
            MsgBox("Terjadi kesalahan Filter data: " & ex.Message, vbCritical, "Error")
        End Try
    End Sub

    Private Sub CmbNamaProdi_SelectedIndexChanged(sender As Object, e As EventArgs) Handles CmbNamaProdi.SelectedIndexChanged
        If isloading Then Exit Sub
        If CmbNamaProdi.SelectedIndex < 0 Then Exit Sub
        If CmbNamaProdi.SelectedValue Is Nothing Then Exit Sub

        Try
            Dim Kode_Jurusan As String = CmbNamaProdi.SelectedValue.ToString()
            LbKdProdi.Text = Microsoft.VisualBasic.Right(Kode_Jurusan, 2)

            Call TampilkanDataAngkatan()
            CmbAngkatan.Text = ""
            Call FilterNamaProdiMahasiswa() ' Panggil filter yang udah dibenerin di atas

        Catch ex As Exception
            MsgBox("Error Memilih Prodi: " & ex.Message, vbCritical)
        End Try
    End Sub

    '===================================================================
    ' 5. COMBOBOX ANGKATAN
    '===================================================================
    Sub MengisiTahunAngkatan()
        Call KoneksiDB()
        CMD = New MySqlCommand("select distinct left (Nik_Mhs,4) as Angkatan From tbl_mahasiswa order by Angkatan desc", DbKoneksi)
        DR = CMD.ExecuteReader

        CmbAngkatan.Items.Clear()
        CmbAngkatan.Items.Add("All")

        While DR.Read
            CmbAngkatan.Items.Add(DR("Angkatan"))
        End While
        DR.Close()
    End Sub

    Sub TampilkanDataAngkatan()
        Try
            Call KoneksiDB()
            Dim Query As String = "SELECT DISTINCT LEFT(NIK_Mhs, 4) AS TahunAngkatan FROM tbl_mahasiswa " &
                                  "WHERE Kd_Prodi = @KdProdi ORDER BY TahunAngkatan DESC"

            DA = New MySqlDataAdapter(Query, DbKoneksi)
            DA.SelectCommand.Parameters.AddWithValue("@KdProdi", CmbNamaProdi.SelectedValue)

            Dim DT As New DataTable
            DA.Fill(DT)

            Dim row As DataRow = DT.NewRow()
            row("TahunAngkatan") = "ALL"
            DT.Rows.InsertAt(row, 0)

            CmbAngkatan.DataSource = DT
            CmbAngkatan.DisplayMember = "TahunAngkatan"
            CmbAngkatan.SelectedIndex = 0

        Catch ex As Exception
            MsgBox("Error Saat mengambil Tahun Angkatan:" & ex.Message, vbCritical)
        End Try
    End Sub

    Private Sub CmbAngkatan_SelectedIndexChanged(sender As Object, e As EventArgs) Handles CmbAngkatan.SelectedIndexChanged
        If isloading Then Exit Sub
        If CmbAngkatan.SelectedIndex < 0 Then Exit Sub
        Call TampilkanMahasiswaFilter()
    End Sub

    '===================================================================
    ' 6. PENCARIAN DATA (TOMBOL CARI) - SUDAH DIBENERIN JOIN NYA
    '===================================================================
    Private Sub BtnCari_Click(sender As Object, e As EventArgs) Handles BtnCari.Click
        Try
            Call KoneksiDB()

            If TxtCariNama.Text = "" Then
                MsgBox("Silahkan Inputkan nama yang akan dicari dahulu ", vbExclamation)
                TxtCariNama.Focus()
                Exit Sub
            End If

            If CmbNamaProdi.Text = "" Then
                MsgBox("Pilih Prodi terlebih dahulu!", vbExclamation)
                CmbNamaProdi.Focus()
                Exit Sub
            End If

            If CmbAngkatan.Text = "" Then
                MsgBox("Pilih Tahun Angkatan terlebih dahulu!", vbExclamation)
                CmbAngkatan.Focus()
                Exit Sub
            End If

            ' QUERY DIBENERIN MAR: Tambahin tbl_prodi.Nm_Prodi sebelom Status_Mhs
            Dim Query As String = "SELECT DISTINCT tbl_mahasiswa.NIK_Mhs, tbl_mahasiswa.Nm_Mhs, " &
                                  "tbl_mahasiswa.JK_Mhs, tbl_mahasiswa.tmptlahir_Mhs, tbl_mahasiswa.TglLahir_Mhs, " &
                                  "tbl_mahasiswa.Alamat_Mhs, tbl_prodi.Nm_Prodi, tbl_mahasiswa.Status_Mhs " &
                                  "FROM tbl_mahasiswa INNER JOIN " &
                                  "tbl_prodi ON tbl_mahasiswa.Kd_Prodi = tbl_prodi.Kd_Prodi " &
                                  "WHERE tbl_prodi.Nm_Prodi = @NmProdi AND LEFT(tbl_mahasiswa.NIK_Mhs, 4) = @TahunAngkatan " &
                                  "AND tbl_mahasiswa.Nm_Mhs LIKE @NamaMhs"

            ' Kalo Angkatan ALL, Query juga harus konsisten kolomnya
            If CmbAngkatan.Text = "ALL" Then
                Query = "SELECT DISTINCT tbl_mahasiswa.NIK_Mhs, tbl_mahasiswa.Nm_Mhs, tbl_mahasiswa.JK_Mhs, " &
                        "tbl_mahasiswa.tmptlahir_Mhs, tbl_mahasiswa.TglLahir_Mhs, tbl_mahasiswa.Alamat_Mhs, " &
                        "tbl_prodi.Nm_Prodi, tbl_mahasiswa.Status_Mhs " &
                        "FROM tbl_mahasiswa INNER JOIN tbl_prodi ON tbl_mahasiswa.Kd_Prodi = tbl_prodi.Kd_Prodi " &
                        "WHERE tbl_prodi.Nm_Prodi = @NmProdi AND tbl_mahasiswa.Nm_Mhs LIKE @NamaMhs"
            End If

            DA = New MySqlDataAdapter(Query, DbKoneksi)
            DA.SelectCommand.Parameters.AddWithValue("@NmProdi", CmbNamaProdi.Text)
            If CmbAngkatan.Text <> "ALL" Then
                DA.SelectCommand.Parameters.AddWithValue("@TahunAngkatan", CmbAngkatan.Text)
            End If
            DA.SelectCommand.Parameters.AddWithValue("@NamaMhs", "%" & TxtCariNama.Text & "%")

            DS = New DataSet
            DA.Fill(DS)

            DataGridMahasiswa.DataSource = DS.Tables(0)
            DataGridMahasiswa.Enabled = True

            If DS.Tables(0).Rows.Count = 0 Then
                MsgBox("Data mahasiswa tidak ditemukan!", vbInformation)
            End If

        Catch ex As Exception
            MsgBox("Terjadi kesalahan saat pencarian data: " & ex.Message, vbCritical)
        End Try
    End Sub

    '===================================================================
    ' 7. LOGIKA FILTERING (DIPANGGIL OTOMATIS) - SUDAH DIBENERIN JOIN NYA
    '===================================================================
    Sub TampilkanMahasiswaFilter(Optional Nama As String = "")
        If CmbNamaProdi.SelectedIndex < 0 Then Exit Sub
        If CmbAngkatan.SelectedIndex < 0 Then Exit Sub
        If CmbAngkatan.Text = "" Then Exit Sub

        Try
            Call KoneksiDB()

            ' QUERY DIBENERIN MAR: 
            ' 1. Tambahin tbl_prodi.Nm_Prodi
            ' 2. Tambahin INNER JOIN ke tbl_prodi (Kalo gak, lu ga bisa ambil nama prodi)
            Dim Query As String = "SELECT tbl_mahasiswa.NIK_Mhs, tbl_mahasiswa.Nm_Mhs, tbl_mahasiswa.JK_Mhs, " &
                                  "tbl_mahasiswa.tmptlahir_Mhs, tbl_mahasiswa.TglLahir_Mhs, tbl_mahasiswa.Alamat_Mhs, " &
                                  "tbl_prodi.Nm_Prodi, tbl_mahasiswa.Status_Mhs " &
                                  "FROM tbl_mahasiswa " &
                                  "INNER JOIN tbl_prodi ON tbl_mahasiswa.Kd_Prodi = tbl_prodi.Kd_Prodi " &
                                  "WHERE tbl_mahasiswa.Kd_Prodi = @KdProdi"

            ' Filter Tahun (Jika bukan ALL)
            If CmbAngkatan.Text <> "ALL" Then
                Query &= " AND LEFT(tbl_mahasiswa.NIK_Mhs, 4) = @TahunAngkatan"
            End If

            ' Filter nama (Optional)
            If Nama <> "" Then
                Query &= " AND tbl_mahasiswa.Nm_Mhs LIKE @Nama"
            End If

            DA = New MySqlDataAdapter(Query, DbKoneksi)
            DA.SelectCommand.Parameters.AddWithValue("@KdProdi", CmbNamaProdi.SelectedValue)

            If CmbAngkatan.Text <> "ALL" Then
                DA.SelectCommand.Parameters.AddWithValue("@TahunAngkatan", CmbAngkatan.Text)
            End If

            If Nama <> "" Then
                DA.SelectCommand.Parameters.AddWithValue("@Nama", "%" & Nama & "%")
            End If

            Dim DT As New DataTable
            DA.Fill(DT)

            DataGridMahasiswa.DataSource = DT
            DataGridMahasiswa.Enabled = True

            If DT.Rows.Count = 0 Then
                ' Bisa di-uncomment kalo mau notif
                ' MsgBox("Data mahasiswa tidak ditemukan", vbInformation)
            End If

        Catch ex As Exception
            MsgBox("Kesalahan filter Tahun Angkatan:" & ex.Message, vbCritical)
        End Try
    End Sub

    '===================================================================
    ' 8. GENERATE NIM
    '===================================================================
    Sub MembuatNimMahasiswa(KodeProdi As String)
        Call KoneksiDB()
        Try
            Dim TahunSekarang As String = Format(Date.Now, "yyyy")
            Dim SQL As String = "SELECT NIK_Mhs FROM tbl_mahasiswa " &
                                "WHERE LEFT(NIK_Mhs,6) = '" & TahunSekarang & KodeProdi & "' " &
                                "ORDER BY NIK_Mhs DESC LIMIT 1"
            Dim CMD As New MySqlCommand(SQL, DbKoneksi)
            Dim DR As MySqlDataReader = CMD.ExecuteReader()

            Dim Hasil As String
            Dim Hitung As Long

            If DR.Read() Then
                Hitung = CLng(Microsoft.VisualBasic.Right(DR.GetString(0), 3)) + 1
            Else
                Hitung = 1
            End If
            DR.Close()

            Hasil = TahunSekarang & KodeProdi & Microsoft.VisualBasic.Right("000" & Hitung, 3)
            FrmBiodata.LbNIM.Text = Hasil

        Catch ex As Exception
            MessageBox.Show("Terjadi kesalahan saat membuat NIM" & ex.Message)
        End Try
    End Sub

    '===================================================================
    ' 9. INTERAKSI TOMBOL & GRID LAINNYA
    '===================================================================
    Private Sub BtnTambah_Click(sender As Object, e As EventArgs) Handles BtnTambah.Click
        If BtnTambah.Text = "Aktif Form" Then
            Call FormAktif()
            Call KosongkanData()
            CmbNamaProdi.Focus()
            Exit Sub
        End If

        Call KoneksiDB()
        If CmbNamaProdi.SelectedIndex = -1 Then
            MsgBox("Silahkan Pilih Nama Prodi terlebih Dahulu!!", vbCritical + vbYes, "Peringatan")
            CmbNamaProdi.Focus()
        Else
            FrmBiodata.Show()
            FrmBiodata.MdiParent = FrmMenuUtama
            Call MembuatNimMahasiswa(LbKdProdi.Text)
            Me.Enabled = False
            FrmBiodata.CmbJurusan.Text = CmbNamaProdi.Text
            FrmBiodata.BtnHapusInputan.Enabled = False
            FrmBiodata.BtnHapusInputan.BackColor = Color.Red
        End If
    End Sub

    Private Sub DataGridMahasiswa_CellMouseDoubleClick(sender As Object, e As DataGridViewCellMouseEventArgs) Handles DataGridMahasiswa.CellMouseDoubleClick
        On Error Resume Next

        If FrmMenuUtama.LevelUser = "MAHASISWA" Then Exit Sub
        If BtnTambah.Text = "Aktif Form" Then Exit Sub

        FrmBiodata.Show()
        Me.Enabled = False

        FrmBiodata.BtnHapusInputan.Enabled = True
        FrmBiodata.BtnSimpanInputan.Enabled = True
        FrmBiodata.BtnSimpanInputan.Text = "UBAH"
        FrmBiodata.BtnSimpanInputan.BackColor = Color.CornflowerBlue

        FrmBiodata.BtnKeluarInputan.Text = "BATAL"
        FrmBiodata.BtnKeluarInputan.Enabled = True
        FrmBiodata.BtnKeluarInputan.BackColor = Color.CornflowerBlue

        FrmBiodata.BtnHapusInputan.Enabled = True
        FrmBiodata.BtnHapusInputan.BackColor = Color.CornflowerBlue

        Call KoneksiDB()
        Dim baris As Integer
        baris = Me.DataGridMahasiswa.CurrentRow.Index

        ' QUERY UNTUK NGAMBIL DATA KLIK - UDAH DISESUAIIN SAMA URUTAN GRID
        CMD = New MySqlCommand("SELECT DISTINCT " &
                                  "tbl_mahasiswa.NIK_Mhs, " &
                                  "tbl_mahasiswa.Nm_Mhs, " &
                                  "tbl_mahasiswa.JK_Mhs, " &
                                  "tbl_mahasiswa.TmptLahir_Mhs, " &
                                  "tbl_mahasiswa.TglLahir_Mhs, " &
                                  "tbl_mahasiswa.Alamat_Mhs, " &
                                  "tbl_prodi.Nm_Prodi, " &
                                  "tbl_mahasiswa.Status_Mhs " &
                                  "FROM tbl_mahasiswa " &
                                  "INNER JOIN tbl_prodi ON tbl_mahasiswa.Kd_Prodi = tbl_prodi.Kd_Prodi " &
                                  "WHERE tbl_mahasiswa.NIK_Mhs='" + DataGridMahasiswa.Item(0, baris).Value + "'", DbKoneksi)
        DR = CMD.ExecuteReader
        DR.Read()
        With DataGridMahasiswa.Rows.Item(baris)
            FrmBiodata.LbNIM.Text = .Cells(0).Value
            FrmBiodata.TxtNama.Text = .Cells(1).Value
            FrmBiodata.CmbJenisKelamin.Text = .Cells(2).Value
            FrmBiodata.TxtTempatLahir.Text = .Cells(3).Value
            FrmBiodata.DTTanggalLahir.Value = .Cells(4).Value
            FrmBiodata.TxtAlamat.Text = .Cells(5).Value
            FrmBiodata.CmbJurusan.Text = .Cells(6).Value
            FrmBiodata.CmbStatus.Text = .Cells(7).Value
        End With
        DR.Close()
    End Sub

    Private Sub Data_Mahasiswa_load(sender As Object, e As EventArgs) Handles MyBase.Load
        isloading = True
        Call KoneksiDB()
        Call FormNonaktif()
        Call TampilkanDataGridMahasiswa()
        Call TampilkanNamaProdi()
        Call MengisiTahunAngkatan()
        Call TampilkanDataAngkatan()
        Me.AcceptButton = BtnCari
        DataGridMahasiswa.Enabled = False
        isloading = False

        If FrmMenuUtama.LevelUser = "MAHASISWA" Then
            BtnTambah.Enabled = False
        Else
            BtnTambah.Enabled = True
            BtnTambah.Text = "Aktif Form"
            BtnTambah.BackColor = Color.CornflowerBlue
            BtnTambah.ForeColor = Color.White
            BtnKeluar.Enabled = True
            BtnKeluar.Text = "Batal"
            BtnKeluar.BackColor = Color.CornflowerBlue
            BtnKeluar.ForeColor = Color.White
        End If
    End Sub

    Private Sub BtnKeluar_Click(sender As Object, e As EventArgs) Handles BtnKeluar.Click
        If BtnKeluar.Text = "Batal" Then
            Me.Close()
            Exit Sub
        End If

        If MsgBox("Anda Yakin Ingin Keluar Dari Form Data Mahasiswa ?", vbQuestion + vbYesNo, "Informasi") = vbYes Then
            Me.Close()
        End If
    End Sub

    Private Sub DataGridMahasiswa_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridMahasiswa.CellContentClick

    End Sub
End Class