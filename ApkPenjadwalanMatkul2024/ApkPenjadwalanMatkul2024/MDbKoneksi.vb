Module MDbKoneksi
    'Membuat Variabel'
    Public DbKoneksi As MySqlConnection
    Public DA As MySqlDataAdapter 'memasukan query
    Public DS As DataSet  'mengumpulkan data dari da 
    Public CMD As MySqlCommand 'menuliskan syntax / perintah mysql
    Public DR As MySqlDataReader 'membaca kedalam database
    Public Hitung As Integer = 1
    Public Kode_Jurusan As String
    Public Kode_Semester As String
    Public Nomer As Integer
    Public Query As String

    'membuat variabel perintah data sql dan lokasi sql'

    Public LokasiDatabase As String
    Public SQLInsert As String
    Public SQLUpdate As String
    Public SQLHapus As String
    Public pesan As String
    Public PesanMK1 As String
    Public PesanSmtr As String

    'membuat prosedur public untuk koneksi database'
    Public Sub KoneksiDB()
        Try
            LokasiDatabase = "Server=localhost;Port=3307;Uid=root;Database=db_akademik_2024;Pwd=123"
            DbKoneksi = New MySqlConnection(LokasiDatabase)
            If DbKoneksi.State = ConnectionState.Closed Then
                DbKoneksi.Open()
            End If
        Catch ex As Exception
            MsgBox("Koneksi Gagal", vbExclamation, "Koneksi Ke Database Gagal")
        End Try

    End Sub


    'fungsi untuk mencaput atau melepas koneksi db 
    Function diskonek()
        DbKoneksi.Close()
        Return DbKoneksi
    End Function

    'Mengatasi error pada penginputan data dengan kutip satu (') atau seagel queto
    'dengan cara memanggil rep

    Public Function rep(ByVal kata As String) As String
        rep = Replace(kata, "'", "'")
    End Function

End Module
