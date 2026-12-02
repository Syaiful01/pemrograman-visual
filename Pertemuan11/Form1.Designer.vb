<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(disposing As Boolean)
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
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        lblAsisten = New Label()
        lblJagaDurasi = New Label()
        pnlTimer = New Panel()
        lblSisa = New Label()
        lblKeterangan = New Label()
        lblTahap = New Label()
        btnMulai = New Button()
        btnUlangi = New Button()
        btnRingkas = New Button()
        chkTeratas = New CheckBox()
        lblDurasi = New Label()
        nudMenit = New NumericUpDown()
        lblMenit = New Label()
        lblDetik = New Label()
        nudDetik = New NumericUpDown()
        chkBunyi = New CheckBox()
        lblF9 = New Label()
        lblTimerSiap = New Label()
        pnlTimer.SuspendLayout()
        CType(nudMenit, ComponentModel.ISupportInitialize).BeginInit()
        CType(nudDetik, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' lblAsisten
        ' 
        lblAsisten.AutoSize = True
        lblAsisten.Font = New Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblAsisten.Location = New Point(36, 33)
        lblAsisten.Name = "lblAsisten"
        lblAsisten.Size = New Size(201, 30)
        lblAsisten.TabIndex = 0
        lblAsisten.Text = "Asisten Presentasi"
        ' 
        ' lblJagaDurasi
        ' 
        lblJagaDurasi.AutoSize = True
        lblJagaDurasi.Location = New Point(36, 73)
        lblJagaDurasi.Name = "lblJagaDurasi"
        lblJagaDurasi.Size = New Size(352, 25)
        lblJagaDurasi.TabIndex = 1
        lblJagaDurasi.Text = "Jaga durasi tanpa meninggalkan slide anda"
        ' 
        ' pnlTimer
        ' 
        pnlTimer.BackColor = SystemColors.ActiveCaptionText
        pnlTimer.Controls.Add(lblSisa)
        pnlTimer.Controls.Add(lblKeterangan)
        pnlTimer.Controls.Add(lblTahap)
        pnlTimer.Location = New Point(36, 131)
        pnlTimer.Name = "pnlTimer"
        pnlTimer.Size = New Size(574, 178)
        pnlTimer.TabIndex = 2
        ' 
        ' lblSisa
        ' 
        lblSisa.AutoSize = True
        lblSisa.BackColor = Color.Transparent
        lblSisa.Font = New Font("Segoe UI", 36F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblSisa.ForeColor = SystemColors.Window
        lblSisa.Location = New Point(172, 34)
        lblSisa.Name = "lblSisa"
        lblSisa.Size = New Size(224, 96)
        lblSisa.TabIndex = 18
        lblSisa.Text = "00.00"
        ' 
        ' lblKeterangan
        ' 
        lblKeterangan.AutoSize = True
        lblKeterangan.ForeColor = SystemColors.Window
        lblKeterangan.Location = New Point(130, 143)
        lblKeterangan.Name = "lblKeterangan"
        lblKeterangan.Size = New Size(322, 25)
        lblKeterangan.TabIndex = 17
        lblKeterangan.Text = "Atur durasi, lalu mulai ketika Anda siap."
        ' 
        ' lblTahap
        ' 
        lblTahap.AutoSize = True
        lblTahap.ForeColor = SystemColors.Window
        lblTahap.Location = New Point(222, 10)
        lblTahap.Name = "lblTahap"
        lblTahap.Size = New Size(130, 25)
        lblTahap.TabIndex = 16
        lblTahap.Text = "Siap Presentasi"
        ' 
        ' btnMulai
        ' 
        btnMulai.BackColor = SystemColors.MenuHighlight
        btnMulai.CausesValidation = False
        btnMulai.Font = New Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnMulai.ForeColor = SystemColors.ControlLightLight
        btnMulai.Location = New Point(36, 324)
        btnMulai.Name = "btnMulai"
        btnMulai.Size = New Size(352, 44)
        btnMulai.TabIndex = 3
        btnMulai.Text = "Mulai Presentasi"
        btnMulai.UseVisualStyleBackColor = False
        ' 
        ' btnUlangi
        ' 
        btnUlangi.BackColor = SystemColors.Window
        btnUlangi.CausesValidation = False
        btnUlangi.Font = New Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnUlangi.ForeColor = SystemColors.InfoText
        btnUlangi.Location = New Point(404, 324)
        btnUlangi.Name = "btnUlangi"
        btnUlangi.Size = New Size(206, 44)
        btnUlangi.TabIndex = 4
        btnUlangi.Text = "Ulangi"
        btnUlangi.UseVisualStyleBackColor = False
        ' 
        ' btnRingkas
        ' 
        btnRingkas.BackColor = SystemColors.Window
        btnRingkas.CausesValidation = False
        btnRingkas.Font = New Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnRingkas.ForeColor = SystemColors.InfoText
        btnRingkas.Location = New Point(404, 383)
        btnRingkas.Name = "btnRingkas"
        btnRingkas.Size = New Size(206, 44)
        btnRingkas.TabIndex = 5
        btnRingkas.Text = "Mode Ringkas"
        btnRingkas.UseVisualStyleBackColor = False
        ' 
        ' chkTeratas
        ' 
        chkTeratas.AutoSize = True
        chkTeratas.Location = New Point(36, 398)
        chkTeratas.Name = "chkTeratas"
        chkTeratas.Size = New Size(195, 29)
        chkTeratas.TabIndex = 6
        chkTeratas.Text = "Tetap di aplikasi lain"
        chkTeratas.UseVisualStyleBackColor = True
        ' 
        ' lblDurasi
        ' 
        lblDurasi.AutoSize = True
        lblDurasi.Font = New Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblDurasi.Location = New Point(36, 450)
        lblDurasi.Name = "lblDurasi"
        lblDurasi.Size = New Size(158, 25)
        lblDurasi.TabIndex = 7
        lblDurasi.Text = "Durasi Presentasi"
        ' 
        ' nudMenit
        ' 
        nudMenit.Location = New Point(99, 492)
        nudMenit.Name = "nudMenit"
        nudMenit.Size = New Size(95, 31)
        nudMenit.TabIndex = 8
        ' 
        ' lblMenit
        ' 
        lblMenit.AutoSize = True
        lblMenit.Location = New Point(36, 492)
        lblMenit.Name = "lblMenit"
        lblMenit.Size = New Size(57, 25)
        lblMenit.TabIndex = 9
        lblMenit.Text = "Menit"
        ' 
        ' lblDetik
        ' 
        lblDetik.AutoSize = True
        lblDetik.Location = New Point(222, 492)
        lblDetik.Name = "lblDetik"
        lblDetik.Size = New Size(53, 25)
        lblDetik.TabIndex = 10
        lblDetik.Text = "Detik"
        ' 
        ' nudDetik
        ' 
        nudDetik.Location = New Point(281, 492)
        nudDetik.Name = "nudDetik"
        nudDetik.Size = New Size(95, 31)
        nudDetik.TabIndex = 11
        ' 
        ' chkBunyi
        ' 
        chkBunyi.AutoSize = True
        chkBunyi.Location = New Point(404, 492)
        chkBunyi.Name = "chkBunyi"
        chkBunyi.Size = New Size(174, 29)
        chkBunyi.TabIndex = 12
        chkBunyi.Text = "Bunyi saat selesai"
        chkBunyi.UseVisualStyleBackColor = True
        ' 
        ' lblF9
        ' 
        lblF9.AutoSize = True
        lblF9.Font = New Font("Segoe UI", 8F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblF9.Location = New Point(36, 550)
        lblF9.Name = "lblF9"
        lblF9.Size = New Size(174, 21)
        lblF9.TabIndex = 13
        lblF9.Text = "Ctrl+Alt+F9: mulai/jeda"
        ' 
        ' lblTimerSiap
        ' 
        lblTimerSiap.AutoSize = True
        lblTimerSiap.Font = New Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblTimerSiap.Location = New Point(36, 639)
        lblTimerSiap.Name = "lblTimerSiap"
        lblTimerSiap.Size = New Size(545, 25)
        lblTimerSiap.TabIndex = 15
        lblTimerSiap.Text = "Timer siap. Aktifkan Tetap di atas agar terlihat saat berganti aplikasi."
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(10F, 25F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(644, 687)
        Controls.Add(lblTimerSiap)
        Controls.Add(lblF9)
        Controls.Add(chkBunyi)
        Controls.Add(nudDetik)
        Controls.Add(lblDetik)
        Controls.Add(lblMenit)
        Controls.Add(nudMenit)
        Controls.Add(lblDurasi)
        Controls.Add(chkTeratas)
        Controls.Add(btnRingkas)
        Controls.Add(btnUlangi)
        Controls.Add(btnMulai)
        Controls.Add(pnlTimer)
        Controls.Add(lblJagaDurasi)
        Controls.Add(lblAsisten)
        Name = "Form1"
        Text = "Form1"
        pnlTimer.ResumeLayout(False)
        pnlTimer.PerformLayout()
        CType(nudMenit, ComponentModel.ISupportInitialize).EndInit()
        CType(nudDetik, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents lblAsisten As Label
    Friend WithEvents lblJagaDurasi As Label
    Friend WithEvents pnlTimer As Panel
    Friend WithEvents btnMulai As Button
    Friend WithEvents btnUlangi As Button
    Friend WithEvents btnRingkas As Button
    Friend WithEvents chkTeratas As CheckBox
    Friend WithEvents lblDurasi As Label
    Friend WithEvents nudMenit As NumericUpDown
    Friend WithEvents lblMenit As Label
    Friend WithEvents lblDetik As Label
    Friend WithEvents nudDetik As NumericUpDown
    Friend WithEvents chkBunyi As CheckBox
    Friend WithEvents lblTahap As Label
    Friend WithEvents lblF9 As Label
    Friend WithEvents lblTimerSiap As Label
    Friend WithEvents lblKeterangan As Label
    Friend WithEvents lblSisa As Label

End Class
