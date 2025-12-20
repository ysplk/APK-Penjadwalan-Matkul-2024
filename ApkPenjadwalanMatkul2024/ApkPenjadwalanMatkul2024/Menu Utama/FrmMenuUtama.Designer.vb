<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmMenuUtama
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.ADMINToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.LoginSistemToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.LogOutSistemToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.ExitToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.DATAMASTERToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.InputDataMahasiswaToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.FormJurusanToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.ABOUTBOXToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.TentangAplikasiToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.MenuStrip1 = New System.Windows.Forms.MenuStrip()
        Me.ToolStripStatusLabel1 = New System.Windows.Forms.ToolStripStatusLabel()
        Me.StatusStrip1 = New System.Windows.Forms.StatusStrip()
        Me.MenuStrip1.SuspendLayout()
        Me.StatusStrip1.SuspendLayout()
        Me.SuspendLayout()
        '
        'ADMINToolStripMenuItem
        '
        Me.ADMINToolStripMenuItem.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.LoginSistemToolStripMenuItem, Me.LogOutSistemToolStripMenuItem, Me.ExitToolStripMenuItem})
        Me.ADMINToolStripMenuItem.Name = "ADMINToolStripMenuItem"
        Me.ADMINToolStripMenuItem.Size = New System.Drawing.Size(58, 20)
        Me.ADMINToolStripMenuItem.Text = "ADMIN"
        '
        'LoginSistemToolStripMenuItem
        '
        Me.LoginSistemToolStripMenuItem.Name = "LoginSistemToolStripMenuItem"
        Me.LoginSistemToolStripMenuItem.Size = New System.Drawing.Size(152, 22)
        Me.LoginSistemToolStripMenuItem.Text = "Login Sistem "
        '
        'LogOutSistemToolStripMenuItem
        '
        Me.LogOutSistemToolStripMenuItem.Name = "LogOutSistemToolStripMenuItem"
        Me.LogOutSistemToolStripMenuItem.Size = New System.Drawing.Size(152, 22)
        Me.LogOutSistemToolStripMenuItem.Text = "LogOut Sistem"
        '
        'ExitToolStripMenuItem
        '
        Me.ExitToolStripMenuItem.Name = "ExitToolStripMenuItem"
        Me.ExitToolStripMenuItem.Size = New System.Drawing.Size(152, 22)
        Me.ExitToolStripMenuItem.Text = "Exit "
        '
        'DATAMASTERToolStripMenuItem
        '
        Me.DATAMASTERToolStripMenuItem.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.InputDataMahasiswaToolStripMenuItem, Me.FormJurusanToolStripMenuItem})
        Me.DATAMASTERToolStripMenuItem.Name = "DATAMASTERToolStripMenuItem"
        Me.DATAMASTERToolStripMenuItem.Size = New System.Drawing.Size(96, 20)
        Me.DATAMASTERToolStripMenuItem.Text = "DATA MASTER"
        '
        'InputDataMahasiswaToolStripMenuItem
        '
        Me.InputDataMahasiswaToolStripMenuItem.Name = "InputDataMahasiswaToolStripMenuItem"
        Me.InputDataMahasiswaToolStripMenuItem.Size = New System.Drawing.Size(190, 22)
        Me.InputDataMahasiswaToolStripMenuItem.Text = "Input Data Mahasiswa"
        '
        'FormJurusanToolStripMenuItem
        '
        Me.FormJurusanToolStripMenuItem.Name = "FormJurusanToolStripMenuItem"
        Me.FormJurusanToolStripMenuItem.Size = New System.Drawing.Size(190, 22)
        Me.FormJurusanToolStripMenuItem.Text = "Input Data Jurusan"
        '
        'ABOUTBOXToolStripMenuItem
        '
        Me.ABOUTBOXToolStripMenuItem.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.TentangAplikasiToolStripMenuItem})
        Me.ABOUTBOXToolStripMenuItem.Name = "ABOUTBOXToolStripMenuItem"
        Me.ABOUTBOXToolStripMenuItem.Size = New System.Drawing.Size(81, 20)
        Me.ABOUTBOXToolStripMenuItem.Text = "ABOUTBOX"
        '
        'TentangAplikasiToolStripMenuItem
        '
        Me.TentangAplikasiToolStripMenuItem.Name = "TentangAplikasiToolStripMenuItem"
        Me.TentangAplikasiToolStripMenuItem.Size = New System.Drawing.Size(161, 22)
        Me.TentangAplikasiToolStripMenuItem.Text = "Tentang Aplikasi"
        '
        'MenuStrip1
        '
        Me.MenuStrip1.ImageScalingSize = New System.Drawing.Size(20, 20)
        Me.MenuStrip1.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.ADMINToolStripMenuItem, Me.DATAMASTERToolStripMenuItem, Me.ABOUTBOXToolStripMenuItem})
        Me.MenuStrip1.Location = New System.Drawing.Point(0, 0)
        Me.MenuStrip1.Name = "MenuStrip1"
        Me.MenuStrip1.Padding = New System.Windows.Forms.Padding(4, 2, 0, 2)
        Me.MenuStrip1.Size = New System.Drawing.Size(600, 24)
        Me.MenuStrip1.TabIndex = 0
        Me.MenuStrip1.Text = "MenuStrip1"
        '
        'ToolStripStatusLabel1
        '
        Me.ToolStripStatusLabel1.Name = "ToolStripStatusLabel1"
        Me.ToolStripStatusLabel1.Size = New System.Drawing.Size(209, 17)
        Me.ToolStripStatusLabel1.Text = "Umar Maualana Sidiq  NIM: 202404016"
        '
        'StatusStrip1
        '
        Me.StatusStrip1.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.ToolStripStatusLabel1})
        Me.StatusStrip1.Location = New System.Drawing.Point(0, 344)
        Me.StatusStrip1.Name = "StatusStrip1"
        Me.StatusStrip1.Size = New System.Drawing.Size(600, 22)
        Me.StatusStrip1.TabIndex = 2
        Me.StatusStrip1.Text = "StatusStrip1"
        '
        'FrmMenuUtama
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(600, 366)
        Me.Controls.Add(Me.StatusStrip1)
        Me.Controls.Add(Me.MenuStrip1)
        Me.IsMdiContainer = True
        Me.MainMenuStrip = Me.MenuStrip1
        Me.Margin = New System.Windows.Forms.Padding(2)
        Me.Name = "FrmMenuUtama"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "FrmMenuUtama"
        Me.WindowState = System.Windows.Forms.FormWindowState.Maximized
        Me.MenuStrip1.ResumeLayout(False)
        Me.MenuStrip1.PerformLayout()
        Me.StatusStrip1.ResumeLayout(False)
        Me.StatusStrip1.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents ADMINToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents LoginSistemToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents LogOutSistemToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents ExitToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents DATAMASTERToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents InputDataMahasiswaToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents FormJurusanToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents ABOUTBOXToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents TentangAplikasiToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents MenuStrip1 As MenuStrip
    Friend WithEvents ToolStripStatusLabel1 As ToolStripStatusLabel
    Friend WithEvents StatusStrip1 As StatusStrip
End Class
