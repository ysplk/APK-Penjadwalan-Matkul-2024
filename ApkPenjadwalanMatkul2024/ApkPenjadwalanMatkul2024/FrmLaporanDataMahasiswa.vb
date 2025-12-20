Imports MySql.Data.MySqlClient
Imports System.Data.Odbc
Imports CrystalDecisions.CrystalReports.Engine

Public Class FrmLaporanDataMahasiswa

    Sub TampilkanFilterNamaProdi()
        Call KoneksiDB()
        Kode_Jurusan = ""
        CMD = New MySqlCommand("SELECT tbl_prodi.Nm_Prodi 
                                FROM tbl_prodi 
                                ORDER BY tbl_prodi.Kd_Prodi", DbKoneksi)
        DR = CMD.ExecuteReader
        CmbCariProdi.Items.Clear()
        Do While DR.Read
            CmbCariProdi.Items.Add(DR.Item("Nm_Prodi"))
        Loop
    End Sub

    Private Sub FrmLapDataMahasiwa_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Call KoneksiDB()
        Call TampilkanFilterNamaProdi()
    End Sub


    Private Sub BtnKeluar_Click(sender As Object, e As EventArgs) Handles BtnKeluar.Click
        If BtnKeluar.Text = "Keluar" Then
            pesan = MsgBox("Anda Yakin Ingin Keluar dari Laporan Mahasiswa Perprodi", vbQuestion + vbYesNo, "Informasi")
            If pesan = vbYes Then
                Me.Close()
            End If
        End If
    End Sub

    Private Sub BtnPrint_Click(sender As Object, e As EventArgs) Handles BtnPrint.Click
        Call KoneksiDB()

        Dim queryCek As String = "SELECT COUNT(*) FROM vlapmahasiswa WHERE Nm_Prodi = '" & CmbCariProdi.Text & "'"
        CMD = New MySqlCommand(queryCek, DbKoneksi)

        Dim jumlahData As Integer = 0
        Try
            Dim hasil = CMD.ExecuteScalar()
            If Not IsDBNull(hasil) Then
                jumlahData = Convert.ToInt32(hasil)
            End If
        Catch ex As Exception
            MsgBox("Error ngecek data: " & ex.Message, MsgBoxStyle.Critical)
            Exit Sub
        End Try

        If jumlahData = 0 Then
            CrystalReportViewer1.ReportSource = Nothing
            CrystalReportViewer1.Refresh()

            MsgBox("Data Pada Prodi " & CmbCariProdi.Text & "Kosong", vbInformation, "Informasi")

            Exit Sub
        End If

        Dim LapDataMahasiswa As New ReportDocument
        LapDataMahasiswa.Load(Application.StartupPath + "\CryLaporanDataMahasiswa.rpt")
        LapDataMahasiswa.Refresh()
        CrystalReportViewer1.ReportSource = LapDataMahasiswa
        CrystalReportViewer1.SelectionFormula = "totext({vlapmahasiswa1.Nm_Prodi})='" & CmbCariProdi.Text & "'"
        CrystalReportViewer1.RefreshReport()
        LapDataMahasiswa.Clone()
    End Sub
End Class