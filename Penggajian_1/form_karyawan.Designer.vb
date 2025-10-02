<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class form_karyawan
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
        Me.dgKaryawan = New System.Windows.Forms.DataGridView()
        Me.btnExit = New System.Windows.Forms.Button()
        Me.btnUpdate = New System.Windows.Forms.Button()
        Me.btnDelete = New System.Windows.Forms.Button()
        Me.btnSave = New System.Windows.Forms.Button()
        Me.btnCreate = New System.Windows.Forms.Button()
        Me.Label8 = New System.Windows.Forms.Label()
        Me.rbBelumKawin = New System.Windows.Forms.RadioButton()
        Me.rbKawin = New System.Windows.Forms.RadioButton()
        Me.cbAgama = New System.Windows.Forms.ComboBox()
        Me.rbPerempuan = New System.Windows.Forms.RadioButton()
        Me.rbLaki = New System.Windows.Forms.RadioButton()
        Me.txtNama = New System.Windows.Forms.TextBox()
        Me.txtNIP = New System.Windows.Forms.TextBox()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.dateTglLahir = New System.Windows.Forms.DateTimePicker()
        Me.dateTglMasuk = New System.Windows.Forms.DateTimePicker()
        Me.txtGajiPokok = New System.Windows.Forms.TextBox()
        Me.Label9 = New System.Windows.Forms.Label()
        Me.Label10 = New System.Windows.Forms.Label()
        Me.txtAlamat = New System.Windows.Forms.TextBox()
        Me.cbJabatan = New System.Windows.Forms.ComboBox()
        Me.Label11 = New System.Windows.Forms.Label()
        Me.txtTlpn = New System.Windows.Forms.TextBox()
        Me.Label12 = New System.Windows.Forms.Label()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        CType(Me.dgKaryawan, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupBox1.SuspendLayout()
        Me.SuspendLayout()
        '
        'dgKaryawan
        '
        Me.dgKaryawan.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgKaryawan.Location = New System.Drawing.Point(38, 241)
        Me.dgKaryawan.Margin = New System.Windows.Forms.Padding(2)
        Me.dgKaryawan.Name = "dgKaryawan"
        Me.dgKaryawan.RowHeadersWidth = 51
        Me.dgKaryawan.RowTemplate.Height = 24
        Me.dgKaryawan.Size = New System.Drawing.Size(482, 147)
        Me.dgKaryawan.TabIndex = 45
        '
        'btnExit
        '
        Me.btnExit.Location = New System.Drawing.Point(11, 11)
        Me.btnExit.Margin = New System.Windows.Forms.Padding(2)
        Me.btnExit.Name = "btnExit"
        Me.btnExit.Size = New System.Drawing.Size(64, 22)
        Me.btnExit.TabIndex = 44
        Me.btnExit.Text = "Exit"
        Me.btnExit.UseVisualStyleBackColor = True
        '
        'btnUpdate
        '
        Me.btnUpdate.Location = New System.Drawing.Point(391, 392)
        Me.btnUpdate.Margin = New System.Windows.Forms.Padding(2)
        Me.btnUpdate.Name = "btnUpdate"
        Me.btnUpdate.Size = New System.Drawing.Size(60, 32)
        Me.btnUpdate.TabIndex = 43
        Me.btnUpdate.Text = "Update"
        Me.btnUpdate.UseVisualStyleBackColor = True
        '
        'btnDelete
        '
        Me.btnDelete.Location = New System.Drawing.Point(292, 392)
        Me.btnDelete.Margin = New System.Windows.Forms.Padding(2)
        Me.btnDelete.Name = "btnDelete"
        Me.btnDelete.Size = New System.Drawing.Size(60, 32)
        Me.btnDelete.TabIndex = 42
        Me.btnDelete.Text = "Delete"
        Me.btnDelete.UseVisualStyleBackColor = True
        '
        'btnSave
        '
        Me.btnSave.Location = New System.Drawing.Point(206, 392)
        Me.btnSave.Margin = New System.Windows.Forms.Padding(2)
        Me.btnSave.Name = "btnSave"
        Me.btnSave.Size = New System.Drawing.Size(60, 32)
        Me.btnSave.TabIndex = 41
        Me.btnSave.Text = "Save"
        Me.btnSave.UseVisualStyleBackColor = True
        '
        'btnCreate
        '
        Me.btnCreate.Location = New System.Drawing.Point(109, 392)
        Me.btnCreate.Margin = New System.Windows.Forms.Padding(2)
        Me.btnCreate.Name = "btnCreate"
        Me.btnCreate.Size = New System.Drawing.Size(60, 32)
        Me.btnCreate.TabIndex = 40
        Me.btnCreate.Text = "Create"
        Me.btnCreate.UseVisualStyleBackColor = True
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.Location = New System.Drawing.Point(288, 141)
        Me.Label8.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(81, 13)
        Me.Label8.TabIndex = 38
        Me.Label8.Text = "Tanggal Masuk"
        '
        'rbBelumKawin
        '
        Me.rbBelumKawin.AutoSize = True
        Me.rbBelumKawin.Location = New System.Drawing.Point(63, 8)
        Me.rbBelumKawin.Margin = New System.Windows.Forms.Padding(2)
        Me.rbBelumKawin.Name = "rbBelumKawin"
        Me.rbBelumKawin.Size = New System.Drawing.Size(86, 17)
        Me.rbBelumKawin.TabIndex = 16
        Me.rbBelumKawin.TabStop = True
        Me.rbBelumKawin.Text = "Belum Kawin"
        Me.rbBelumKawin.UseVisualStyleBackColor = True
        '
        'rbKawin
        '
        Me.rbKawin.AutoSize = True
        Me.rbKawin.Location = New System.Drawing.Point(5, 8)
        Me.rbKawin.Margin = New System.Windows.Forms.Padding(2)
        Me.rbKawin.Name = "rbKawin"
        Me.rbKawin.Size = New System.Drawing.Size(54, 17)
        Me.rbKawin.TabIndex = 15
        Me.rbKawin.TabStop = True
        Me.rbKawin.Text = "Kawin"
        Me.rbKawin.UseVisualStyleBackColor = True
        '
        'cbAgama
        '
        Me.cbAgama.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cbAgama.FormattingEnabled = True
        Me.cbAgama.Items.AddRange(New Object() {"Islam", "Kristen", "Katolik", "Hindu", "Buddha"})
        Me.cbAgama.Location = New System.Drawing.Point(128, 165)
        Me.cbAgama.Margin = New System.Windows.Forms.Padding(2)
        Me.cbAgama.Name = "cbAgama"
        Me.cbAgama.Size = New System.Drawing.Size(143, 21)
        Me.cbAgama.TabIndex = 35
        '
        'rbPerempuan
        '
        Me.rbPerempuan.AutoSize = True
        Me.rbPerempuan.Location = New System.Drawing.Point(193, 118)
        Me.rbPerempuan.Margin = New System.Windows.Forms.Padding(2)
        Me.rbPerempuan.Name = "rbPerempuan"
        Me.rbPerempuan.Size = New System.Drawing.Size(79, 17)
        Me.rbPerempuan.TabIndex = 6
        Me.rbPerempuan.TabStop = True
        Me.rbPerempuan.Text = "Perempuan"
        Me.rbPerempuan.UseVisualStyleBackColor = True
        '
        'rbLaki
        '
        Me.rbLaki.AutoSize = True
        Me.rbLaki.Location = New System.Drawing.Point(128, 118)
        Me.rbLaki.Margin = New System.Windows.Forms.Padding(2)
        Me.rbLaki.Name = "rbLaki"
        Me.rbLaki.Size = New System.Drawing.Size(64, 17)
        Me.rbLaki.TabIndex = 5
        Me.rbLaki.TabStop = True
        Me.rbLaki.Text = "Laki laki"
        Me.rbLaki.UseVisualStyleBackColor = True
        '
        'txtNama
        '
        Me.txtNama.Location = New System.Drawing.Point(128, 95)
        Me.txtNama.Margin = New System.Windows.Forms.Padding(2)
        Me.txtNama.Name = "txtNama"
        Me.txtNama.Size = New System.Drawing.Size(143, 20)
        Me.txtNama.TabIndex = 31
        '
        'txtNIP
        '
        Me.txtNIP.Location = New System.Drawing.Point(128, 69)
        Me.txtNIP.Margin = New System.Windows.Forms.Padding(2)
        Me.txtNIP.Name = "txtNIP"
        Me.txtNIP.Size = New System.Drawing.Size(143, 20)
        Me.txtNIP.TabIndex = 30
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Location = New System.Drawing.Point(34, 194)
        Me.Label7.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(37, 13)
        Me.Label7.TabIndex = 29
        Me.Label7.Text = "Status"
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Location = New System.Drawing.Point(35, 169)
        Me.Label6.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(40, 13)
        Me.Label6.TabIndex = 28
        Me.Label6.Text = "Agama"
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Location = New System.Drawing.Point(34, 144)
        Me.Label5.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(72, 13)
        Me.Label5.TabIndex = 27
        Me.Label5.Text = "Tanggal Lahir"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(34, 120)
        Me.Label4.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(71, 13)
        Me.Label4.TabIndex = 26
        Me.Label4.Text = "Jenis Kelamin"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(34, 98)
        Me.Label3.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(85, 13)
        Me.Label3.TabIndex = 25
        Me.Label3.Text = "Nama Karyawan"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(34, 73)
        Me.Label2.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(25, 13)
        Me.Label2.TabIndex = 24
        Me.Label2.Text = "NIP"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Times New Roman", 13.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(223, 24)
        Me.Label1.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(145, 22)
        Me.Label1.TabIndex = 23
        Me.Label1.Text = "Form Karyawan"
        '
        'dateTglLahir
        '
        Me.dateTglLahir.Location = New System.Drawing.Point(128, 140)
        Me.dateTglLahir.Name = "dateTglLahir"
        Me.dateTglLahir.Size = New System.Drawing.Size(143, 20)
        Me.dateTglLahir.TabIndex = 94
        '
        'dateTglMasuk
        '
        Me.dateTglMasuk.Location = New System.Drawing.Point(375, 135)
        Me.dateTglMasuk.Name = "dateTglMasuk"
        Me.dateTglMasuk.Size = New System.Drawing.Size(142, 20)
        Me.dateTglMasuk.TabIndex = 95
        '
        'txtGajiPokok
        '
        Me.txtGajiPokok.Location = New System.Drawing.Point(374, 187)
        Me.txtGajiPokok.Margin = New System.Windows.Forms.Padding(2)
        Me.txtGajiPokok.Name = "txtGajiPokok"
        Me.txtGajiPokok.Size = New System.Drawing.Size(143, 20)
        Me.txtGajiPokok.TabIndex = 97
        '
        'Label9
        '
        Me.Label9.AutoSize = True
        Me.Label9.Location = New System.Drawing.Point(288, 184)
        Me.Label9.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(59, 13)
        Me.Label9.TabIndex = 96
        Me.Label9.Text = "Gaji Pokok"
        '
        'Label10
        '
        Me.Label10.AutoSize = True
        Me.Label10.Location = New System.Drawing.Point(288, 163)
        Me.Label10.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.Label10.Name = "Label10"
        Me.Label10.Size = New System.Drawing.Size(45, 13)
        Me.Label10.TabIndex = 98
        Me.Label10.Text = "Jabatan"
        '
        'txtAlamat
        '
        Me.txtAlamat.Location = New System.Drawing.Point(375, 66)
        Me.txtAlamat.Margin = New System.Windows.Forms.Padding(2)
        Me.txtAlamat.Multiline = True
        Me.txtAlamat.Name = "txtAlamat"
        Me.txtAlamat.Size = New System.Drawing.Size(143, 37)
        Me.txtAlamat.TabIndex = 101
        '
        'cbJabatan
        '
        Me.cbJabatan.FormattingEnabled = True
        Me.cbJabatan.Items.AddRange(New Object() {"Sekretaris", "Karyawan Full Time", "Karyawan Part Time"})
        Me.cbJabatan.Location = New System.Drawing.Point(375, 161)
        Me.cbJabatan.Name = "cbJabatan"
        Me.cbJabatan.Size = New System.Drawing.Size(142, 21)
        Me.cbJabatan.TabIndex = 102
        '
        'Label11
        '
        Me.Label11.AutoSize = True
        Me.Label11.Location = New System.Drawing.Point(288, 113)
        Me.Label11.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.Label11.Name = "Label11"
        Me.Label11.Size = New System.Drawing.Size(63, 13)
        Me.Label11.TabIndex = 103
        Me.Label11.Text = "No Telepon"
        '
        'txtTlpn
        '
        Me.txtTlpn.Location = New System.Drawing.Point(375, 110)
        Me.txtTlpn.Margin = New System.Windows.Forms.Padding(2)
        Me.txtTlpn.Name = "txtTlpn"
        Me.txtTlpn.Size = New System.Drawing.Size(143, 20)
        Me.txtTlpn.TabIndex = 104
        '
        'Label12
        '
        Me.Label12.AutoSize = True
        Me.Label12.Location = New System.Drawing.Point(288, 76)
        Me.Label12.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.Label12.Name = "Label12"
        Me.Label12.Size = New System.Drawing.Size(39, 13)
        Me.Label12.TabIndex = 105
        Me.Label12.Text = "Alamat"
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.rbKawin)
        Me.GroupBox1.Controls.Add(Me.rbBelumKawin)
        Me.GroupBox1.Location = New System.Drawing.Point(127, 190)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(144, 30)
        Me.GroupBox1.TabIndex = 106
        Me.GroupBox1.TabStop = False
        '
        'form_karyawan
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(560, 434)
        Me.Controls.Add(Me.GroupBox1)
        Me.Controls.Add(Me.Label12)
        Me.Controls.Add(Me.txtTlpn)
        Me.Controls.Add(Me.Label11)
        Me.Controls.Add(Me.cbJabatan)
        Me.Controls.Add(Me.txtAlamat)
        Me.Controls.Add(Me.Label10)
        Me.Controls.Add(Me.txtGajiPokok)
        Me.Controls.Add(Me.Label9)
        Me.Controls.Add(Me.dateTglMasuk)
        Me.Controls.Add(Me.dateTglLahir)
        Me.Controls.Add(Me.dgKaryawan)
        Me.Controls.Add(Me.btnExit)
        Me.Controls.Add(Me.btnUpdate)
        Me.Controls.Add(Me.btnDelete)
        Me.Controls.Add(Me.btnSave)
        Me.Controls.Add(Me.btnCreate)
        Me.Controls.Add(Me.Label8)
        Me.Controls.Add(Me.cbAgama)
        Me.Controls.Add(Me.rbPerempuan)
        Me.Controls.Add(Me.rbLaki)
        Me.Controls.Add(Me.txtNama)
        Me.Controls.Add(Me.txtNIP)
        Me.Controls.Add(Me.Label7)
        Me.Controls.Add(Me.Label6)
        Me.Controls.Add(Me.Label5)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.Label1)
        Me.Margin = New System.Windows.Forms.Padding(2)
        Me.Name = "form_karyawan"
        Me.Text = "Form karyawan"
        CType(Me.dgKaryawan, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents dgKaryawan As DataGridView
    Friend WithEvents btnExit As Button
    Friend WithEvents btnUpdate As Button
    Friend WithEvents btnDelete As Button
    Friend WithEvents btnSave As Button
    Friend WithEvents btnCreate As Button
    Friend WithEvents Label8 As Label
    Friend WithEvents rbBelumKawin As RadioButton
    Friend WithEvents rbKawin As RadioButton
    Friend WithEvents cbAgama As ComboBox
    Friend WithEvents rbPerempuan As RadioButton
    Friend WithEvents rbLaki As RadioButton
    Friend WithEvents txtNama As TextBox
    Friend WithEvents txtNIP As TextBox
    Friend WithEvents Label7 As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents dateTglLahir As DateTimePicker
    Friend WithEvents dateTglMasuk As DateTimePicker
    Friend WithEvents txtGajiPokok As TextBox
    Friend WithEvents Label9 As Label
    Friend WithEvents Label10 As Label
    Friend WithEvents txtAlamat As TextBox
    Friend WithEvents cbJabatan As ComboBox
    Friend WithEvents Label11 As Label
    Friend WithEvents txtTlpn As TextBox
    Friend WithEvents Label12 As Label
    Friend WithEvents GroupBox1 As GroupBox
End Class
