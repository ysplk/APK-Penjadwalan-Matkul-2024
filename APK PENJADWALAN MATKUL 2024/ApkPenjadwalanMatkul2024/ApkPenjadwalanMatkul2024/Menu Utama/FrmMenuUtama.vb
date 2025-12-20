Public Class FrmMenuUtama
    Private Sub LoginSistemToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles LoginSistemToolStripMenuItem.Click
        FrmLogin.Show()
        FrmLogin.MdiParent = Me
    End Sub

    Private Sub InputDataMahasiswaToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles InputDataMahasiswaToolStripMenuItem.Click
        FrmDataMahasiswa.Show()
        FrmDataMahasiswa.MdiParent = Me
    End Sub

    Private Sub TentangAplikasiToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles TentangAplikasiToolStripMenuItem.Click
        TentangAplikasi.Show()
        TentangAplikasi.MdiParent = Me
    End Sub





    Private Sub MenuUtama_Load(sender As Object, e As EventArgs) Handles Me.Load
        'DATAMASTERToolStripMenuItem.Enabled = False
        'ABOUTBOXToolStripMenuItem.Enabled = False
        LogOutSistemToolStripMenuItem.Enabled = False
    End Sub

End Class