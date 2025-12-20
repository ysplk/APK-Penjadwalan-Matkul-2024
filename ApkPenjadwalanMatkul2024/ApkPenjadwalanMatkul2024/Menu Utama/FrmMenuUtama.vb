Public Class FrmMenuUtama

    'globel level user untuk hak akses
    Public LevelUser As String = ""

    'menampilkan form login
    Private Sub LoginSistemToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles LoginSistemToolStripMenuItem.Click
        FrmLogin.Show()
        FrmLogin.MdiParent = Me
    End Sub

    'menampilkan form  datagrid mahasiswa
    Private Sub InputDataMahasiswaToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles InputDataMahasiswaToolStripMenuItem.Click
        FrmDataMahasiswa.Show()
        FrmDataMahasiswa.MdiParent = Me
    End Sub

    'menampilkan form datagrid jurusan 
    Private Sub FormJurusanToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles FormJurusanToolStripMenuItem.Click
        FrmDataJurusan.Show()
        FrmDataJurusan.MdiParent = Me
    End Sub

    'menampilkan informasi aplikasi 
    Private Sub TentangAplikasiToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles TentangAplikasiToolStripMenuItem.Click
        TentangAplikasi.Show()
        TentangAplikasi.MdiParent = Me
    End Sub

    'berfubgsi saat form dijalankan dan disable kecuali login terlebih dahulu 
    Private Sub MenuUtama_Load(sender As Object, e As EventArgs) Handles Me.Load
        'menonaktifkan beberapa fungsi sebelum login
        DATAMASTERToolStripMenuItem.Enabled = False
        ABOUTBOXToolStripMenuItem.Enabled = False
        LogOutSistemToolStripMenuItem.Enabled = False
    End Sub

    'berfungsi untuk keluar dari menu utama
    Private Sub ExitToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ExitToolStripMenuItem.Click
        Dim PesanExit As String
        PesanExit = MsgBox("Anda Yakin Ingin Keluar ?", vbQuestion + vbYesNo, "Informasi")
        If PesanExit = vbYes Then
            Me.Close()
        End If
    End Sub

    'berfungsi untuk logout dari sistem
    Private Sub LogOutSistemToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles LogOutSistemToolStripMenuItem.Click
        If MsgBox("Yakin ingin Logout dan ganti akun?", vbQuestion + vbYesNo, "Konfirmasi") = vbYes Then

            LoginSistemToolStripMenuItem.Enabled = True
            LogOutSistemToolStripMenuItem.Enabled = False
            DATAMASTERToolStripMenuItem.Enabled = False  ' Kunci lagi data masternya
            ABOUTBOXToolStripMenuItem.Enabled = False    ' Kunci juga kalo perlu

            Me.Show()

            FrmLogin.Show()
            FrmLogin.TxtUser.Text = ""
            FrmLogin.TxtPasswd.Text = ""
            FrmLogin.TxtUser.Focus()
        End If
    End Sub

End Class