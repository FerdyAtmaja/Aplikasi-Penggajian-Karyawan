<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class form_entrigaji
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
        Me.Label1 = New System.Windows.Forms.Label()
        Me.txtBonus = New System.Windows.Forms.TextBox()
        Me.Label11 = New System.Windows.Forms.Label()
        Me.txtAsuransi = New System.Windows.Forms.TextBox()
        Me.Label12 = New System.Windows.Forms.Label()
        Me.txtTotalJamLembur = New System.Windows.Forms.TextBox()
        Me.Label10 = New System.Windows.Forms.Label()
        Me.dgTransaksi = New System.Windows.Forms.DataGridView()
        Me.btnExit = New System.Windows.Forms.Button()
        Me.btnDelete = New System.Windows.Forms.Button()
        Me.btnSave = New System.Windows.Forms.Button()
        Me.btnCreate = New System.Windows.Forms.Button()
        Me.txtBiayaLembur = New System.Windows.Forms.TextBox()
        Me.Label8 = New System.Windows.Forms.Label()
        Me.txtSlip = New System.Windows.Forms.TextBox()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.txtNama = New System.Windows.Forms.TextBox()
        Me.txtGajiBersih = New System.Windows.Forms.TextBox()
        Me.txtGajiPokok = New System.Windows.Forms.TextBox()
        Me.Label9 = New System.Windows.Forms.Label()
        Me.Label13 = New System.Windows.Forms.Label()
        Me.btnUpdate = New System.Windows.Forms.Button()
        Me.dateTglMasuk = New System.Windows.Forms.DateTimePicker()
        Me.dateTglGajian = New System.Windows.Forms.DateTimePicker()
        Me.txtNIP = New System.Windows.Forms.ComboBox()
        Me.cbJabatan = New System.Windows.Forms.TextBox()
        CType(Me.dgTransaksi, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Times New Roman", 13.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(219, 18)
        Me.Label1.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(192, 22)
        Me.Label1.TabIndex = 24
        Me.Label1.Text = "Form Entry Data Gaji"
        '
        'txtBonus
        '
        Me.txtBonus.Location = New System.Drawing.Point(401, 173)
        Me.txtBonus.Margin = New System.Windows.Forms.Padding(2)
        Me.txtBonus.Name = "txtBonus"
        Me.txtBonus.Size = New System.Drawing.Size(143, 20)
        Me.txtBonus.TabIndex = 83
        '
        'Label11
        '
        Me.Label11.AutoSize = True
        Me.Label11.Location = New System.Drawing.Point(298, 177)
        Me.Label11.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.Label11.Name = "Label11"
        Me.Label11.Size = New System.Drawing.Size(96, 13)
        Me.Label11.TabIndex = 82
        Me.Label11.Text = "Bonus Gaji Lembur"
        '
        'txtAsuransi
        '
        Me.txtAsuransi.Location = New System.Drawing.Point(401, 150)
        Me.txtAsuransi.Margin = New System.Windows.Forms.Padding(2)
        Me.txtAsuransi.Name = "txtAsuransi"
        Me.txtAsuransi.Size = New System.Drawing.Size(143, 20)
        Me.txtAsuransi.TabIndex = 81
        '
        'Label12
        '
        Me.Label12.AutoSize = True
        Me.Label12.Location = New System.Drawing.Point(298, 154)
        Me.Label12.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.Label12.Name = "Label12"
        Me.Label12.Size = New System.Drawing.Size(47, 13)
        Me.Label12.TabIndex = 80
        Me.Label12.Text = "Asuransi"
        '
        'txtTotalJamLembur
        '
        Me.txtTotalJamLembur.Location = New System.Drawing.Point(401, 126)
        Me.txtTotalJamLembur.Margin = New System.Windows.Forms.Padding(2)
        Me.txtTotalJamLembur.Name = "txtTotalJamLembur"
        Me.txtTotalJamLembur.Size = New System.Drawing.Size(143, 20)
        Me.txtTotalJamLembur.TabIndex = 79
        '
        'Label10
        '
        Me.Label10.AutoSize = True
        Me.Label10.Location = New System.Drawing.Point(298, 130)
        Me.Label10.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.Label10.Name = "Label10"
        Me.Label10.Size = New System.Drawing.Size(91, 13)
        Me.Label10.TabIndex = 78
        Me.Label10.Text = "Total Jam Lembur"
        '
        'dgTransaksi
        '
        Me.dgTransaksi.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgTransaksi.Location = New System.Drawing.Point(46, 205)
        Me.dgTransaksi.Margin = New System.Windows.Forms.Padding(2)
        Me.dgTransaksi.Name = "dgTransaksi"
        Me.dgTransaksi.RowHeadersWidth = 51
        Me.dgTransaksi.RowTemplate.Height = 24
        Me.dgTransaksi.Size = New System.Drawing.Size(496, 114)
        Me.dgTransaksi.TabIndex = 75
        '
        'btnExit
        '
        Me.btnExit.Location = New System.Drawing.Point(11, 8)
        Me.btnExit.Margin = New System.Windows.Forms.Padding(2)
        Me.btnExit.Name = "btnExit"
        Me.btnExit.Size = New System.Drawing.Size(78, 23)
        Me.btnExit.TabIndex = 74
        Me.btnExit.Text = "Exit"
        Me.btnExit.UseVisualStyleBackColor = True
        '
        'btnDelete
        '
        Me.btnDelete.Location = New System.Drawing.Point(282, 337)
        Me.btnDelete.Margin = New System.Windows.Forms.Padding(2)
        Me.btnDelete.Name = "btnDelete"
        Me.btnDelete.Size = New System.Drawing.Size(74, 32)
        Me.btnDelete.TabIndex = 73
        Me.btnDelete.Text = "Delete"
        Me.btnDelete.UseVisualStyleBackColor = True
        '
        'btnSave
        '
        Me.btnSave.Location = New System.Drawing.Point(204, 337)
        Me.btnSave.Margin = New System.Windows.Forms.Padding(2)
        Me.btnSave.Name = "btnSave"
        Me.btnSave.Size = New System.Drawing.Size(74, 32)
        Me.btnSave.TabIndex = 71
        Me.btnSave.Text = "Save"
        Me.btnSave.UseVisualStyleBackColor = True
        '
        'btnCreate
        '
        Me.btnCreate.Location = New System.Drawing.Point(126, 337)
        Me.btnCreate.Margin = New System.Windows.Forms.Padding(2)
        Me.btnCreate.Name = "btnCreate"
        Me.btnCreate.Size = New System.Drawing.Size(74, 32)
        Me.btnCreate.TabIndex = 70
        Me.btnCreate.Text = "Create"
        Me.btnCreate.UseVisualStyleBackColor = True
        '
        'txtBiayaLembur
        '
        Me.txtBiayaLembur.Location = New System.Drawing.Point(401, 102)
        Me.txtBiayaLembur.Margin = New System.Windows.Forms.Padding(2)
        Me.txtBiayaLembur.Name = "txtBiayaLembur"
        Me.txtBiayaLembur.Size = New System.Drawing.Size(143, 20)
        Me.txtBiayaLembur.TabIndex = 69
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.Location = New System.Drawing.Point(298, 106)
        Me.Label8.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(71, 13)
        Me.Label8.TabIndex = 68
        Me.Label8.Text = "Biaya Lembur"
        '
        'txtSlip
        '
        Me.txtSlip.Location = New System.Drawing.Point(135, 54)
        Me.txtSlip.Margin = New System.Windows.Forms.Padding(2)
        Me.txtSlip.Name = "txtSlip"
        Me.txtSlip.ReadOnly = True
        Me.txtSlip.Size = New System.Drawing.Size(143, 20)
        Me.txtSlip.TabIndex = 60
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Location = New System.Drawing.Point(44, 178)
        Me.Label7.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(57, 13)
        Me.Label7.TabIndex = 59
        Me.Label7.Text = "Gaji Bersih"
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Location = New System.Drawing.Point(44, 154)
        Me.Label6.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(45, 13)
        Me.Label6.TabIndex = 58
        Me.Label6.Text = "Jabatan"
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Location = New System.Drawing.Point(41, 128)
        Me.Label5.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(81, 13)
        Me.Label5.TabIndex = 57
        Me.Label5.Text = "Tanggal Masuk"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(41, 105)
        Me.Label4.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(35, 13)
        Me.Label4.TabIndex = 56
        Me.Label4.Text = "Nama"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(41, 82)
        Me.Label3.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(25, 13)
        Me.Label3.TabIndex = 55
        Me.Label3.Text = "NIP"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(41, 58)
        Me.Label2.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(44, 13)
        Me.Label2.TabIndex = 54
        Me.Label2.Text = "No. Slip"
        '
        'txtNama
        '
        Me.txtNama.Location = New System.Drawing.Point(135, 102)
        Me.txtNama.Margin = New System.Windows.Forms.Padding(2)
        Me.txtNama.Name = "txtNama"
        Me.txtNama.Size = New System.Drawing.Size(143, 20)
        Me.txtNama.TabIndex = 84
        '
        'txtGajiBersih
        '
        Me.txtGajiBersih.Location = New System.Drawing.Point(135, 176)
        Me.txtGajiBersih.Margin = New System.Windows.Forms.Padding(2)
        Me.txtGajiBersih.Name = "txtGajiBersih"
        Me.txtGajiBersih.Size = New System.Drawing.Size(143, 20)
        Me.txtGajiBersih.TabIndex = 85
        '
        'txtGajiPokok
        '
        Me.txtGajiPokok.Location = New System.Drawing.Point(401, 80)
        Me.txtGajiPokok.Margin = New System.Windows.Forms.Padding(2)
        Me.txtGajiPokok.Name = "txtGajiPokok"
        Me.txtGajiPokok.Size = New System.Drawing.Size(143, 20)
        Me.txtGajiPokok.TabIndex = 90
        '
        'Label9
        '
        Me.Label9.AutoSize = True
        Me.Label9.Location = New System.Drawing.Point(299, 82)
        Me.Label9.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(59, 13)
        Me.Label9.TabIndex = 88
        Me.Label9.Text = "Gaji Pokok"
        '
        'Label13
        '
        Me.Label13.AutoSize = True
        Me.Label13.Location = New System.Drawing.Point(299, 58)
        Me.Label13.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.Label13.Name = "Label13"
        Me.Label13.Size = New System.Drawing.Size(79, 13)
        Me.Label13.TabIndex = 87
        Me.Label13.Text = "Tanggal Gajian"
        '
        'btnUpdate
        '
        Me.btnUpdate.Location = New System.Drawing.Point(360, 337)
        Me.btnUpdate.Margin = New System.Windows.Forms.Padding(2)
        Me.btnUpdate.Name = "btnUpdate"
        Me.btnUpdate.Size = New System.Drawing.Size(74, 32)
        Me.btnUpdate.TabIndex = 91
        Me.btnUpdate.Text = "Update"
        Me.btnUpdate.UseVisualStyleBackColor = True
        '
        'dateTglMasuk
        '
        Me.dateTglMasuk.Location = New System.Drawing.Point(135, 126)
        Me.dateTglMasuk.Name = "dateTglMasuk"
        Me.dateTglMasuk.Size = New System.Drawing.Size(143, 20)
        Me.dateTglMasuk.TabIndex = 92
        '
        'dateTglGajian
        '
        Me.dateTglGajian.Location = New System.Drawing.Point(399, 55)
        Me.dateTglGajian.Name = "dateTglGajian"
        Me.dateTglGajian.Size = New System.Drawing.Size(143, 20)
        Me.dateTglGajian.TabIndex = 93
        '
        'txtNIP
        '
        Me.txtNIP.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.txtNIP.FormattingEnabled = True
        Me.txtNIP.Items.AddRange(New Object() {"Sekretaris", "Karyawan Full Time", "Karyawan Part Time"})
        Me.txtNIP.Location = New System.Drawing.Point(135, 79)
        Me.txtNIP.Name = "txtNIP"
        Me.txtNIP.Size = New System.Drawing.Size(143, 21)
        Me.txtNIP.TabIndex = 95
        '
        'cbJabatan
        '
        Me.cbJabatan.Location = New System.Drawing.Point(135, 150)
        Me.cbJabatan.Margin = New System.Windows.Forms.Padding(2)
        Me.cbJabatan.Name = "cbJabatan"
        Me.cbJabatan.Size = New System.Drawing.Size(143, 20)
        Me.cbJabatan.TabIndex = 96
        '
        'form_entrigaji
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(577, 395)
        Me.Controls.Add(Me.cbJabatan)
        Me.Controls.Add(Me.txtNIP)
        Me.Controls.Add(Me.dateTglGajian)
        Me.Controls.Add(Me.dateTglMasuk)
        Me.Controls.Add(Me.btnUpdate)
        Me.Controls.Add(Me.txtGajiPokok)
        Me.Controls.Add(Me.Label9)
        Me.Controls.Add(Me.Label13)
        Me.Controls.Add(Me.txtGajiBersih)
        Me.Controls.Add(Me.txtNama)
        Me.Controls.Add(Me.txtBonus)
        Me.Controls.Add(Me.Label11)
        Me.Controls.Add(Me.txtAsuransi)
        Me.Controls.Add(Me.Label12)
        Me.Controls.Add(Me.txtTotalJamLembur)
        Me.Controls.Add(Me.Label10)
        Me.Controls.Add(Me.dgTransaksi)
        Me.Controls.Add(Me.btnExit)
        Me.Controls.Add(Me.btnDelete)
        Me.Controls.Add(Me.btnSave)
        Me.Controls.Add(Me.btnCreate)
        Me.Controls.Add(Me.txtBiayaLembur)
        Me.Controls.Add(Me.Label8)
        Me.Controls.Add(Me.txtSlip)
        Me.Controls.Add(Me.Label7)
        Me.Controls.Add(Me.Label6)
        Me.Controls.Add(Me.Label5)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.Label1)
        Me.Margin = New System.Windows.Forms.Padding(2)
        Me.Name = "form_entrigaji"
        Me.Text = "Form Entry Data Gaji"
        CType(Me.dgTransaksi, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents txtBonus As TextBox
    Friend WithEvents Label11 As Label
    Friend WithEvents txtAsuransi As TextBox
    Friend WithEvents Label12 As Label
    Friend WithEvents txtTotalJamLembur As TextBox
    Friend WithEvents Label10 As Label
    Friend WithEvents dgTransaksi As DataGridView
    Friend WithEvents btnExit As Button
    Friend WithEvents btnDelete As Button
    Friend WithEvents btnSave As Button
    Friend WithEvents btnCreate As Button
    Friend WithEvents txtBiayaLembur As TextBox
    Friend WithEvents Label8 As Label
    Friend WithEvents txtSlip As TextBox
    Friend WithEvents Label7 As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents txtNama As TextBox
    Friend WithEvents txtGajiBersih As TextBox
    Friend WithEvents txtGajiPokok As TextBox
    Friend WithEvents Label9 As Label
    Friend WithEvents Label13 As Label
    Friend WithEvents btnUpdate As Button
    Friend WithEvents dateTglMasuk As DateTimePicker
    Friend WithEvents dateTglGajian As DateTimePicker
    Friend WithEvents txtNIP As ComboBox
    Friend WithEvents cbJabatan As TextBox
End Class
