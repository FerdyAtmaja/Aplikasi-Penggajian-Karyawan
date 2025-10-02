<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class HRD
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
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
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.dgHRD = New System.Windows.Forms.DataGridView()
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
        Me.txtId = New System.Windows.Forms.TextBox()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.dateTglLahir = New System.Windows.Forms.DateTimePicker()
        Me.dateTglMasuk = New System.Windows.Forms.DateTimePicker()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        CType(Me.dgHRD, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupBox1.SuspendLayout()
        Me.SuspendLayout()
        '
        'dgHRD
        '
        Me.dgHRD.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgHRD.Location = New System.Drawing.Point(36, 175)
        Me.dgHRD.Margin = New System.Windows.Forms.Padding(2)
        Me.dgHRD.Name = "dgHRD"
        Me.dgHRD.RowHeadersWidth = 51
        Me.dgHRD.RowTemplate.Height = 24
        Me.dgHRD.Size = New System.Drawing.Size(482, 114)
        Me.dgHRD.TabIndex = 45
        '
        'btnExit
        '
        Me.btnExit.Location = New System.Drawing.Point(437, 307)
        Me.btnExit.Margin = New System.Windows.Forms.Padding(2)
        Me.btnExit.Name = "btnExit"
        Me.btnExit.Size = New System.Drawing.Size(60, 32)
        Me.btnExit.TabIndex = 44
        Me.btnExit.Text = "Exit"
        Me.btnExit.UseVisualStyleBackColor = True
        '
        'btnUpdate
        '
        Me.btnUpdate.Location = New System.Drawing.Point(340, 307)
        Me.btnUpdate.Margin = New System.Windows.Forms.Padding(2)
        Me.btnUpdate.Name = "btnUpdate"
        Me.btnUpdate.Size = New System.Drawing.Size(60, 32)
        Me.btnUpdate.TabIndex = 43
        Me.btnUpdate.Text = "Update"
        Me.btnUpdate.UseVisualStyleBackColor = True
        '
        'btnDelete
        '
        Me.btnDelete.Location = New System.Drawing.Point(244, 307)
        Me.btnDelete.Margin = New System.Windows.Forms.Padding(2)
        Me.btnDelete.Name = "btnDelete"
        Me.btnDelete.Size = New System.Drawing.Size(60, 32)
        Me.btnDelete.TabIndex = 42
        Me.btnDelete.Text = "Delete"
        Me.btnDelete.UseVisualStyleBackColor = True
        '
        'btnSave
        '
        Me.btnSave.Location = New System.Drawing.Point(146, 307)
        Me.btnSave.Margin = New System.Windows.Forms.Padding(2)
        Me.btnSave.Name = "btnSave"
        Me.btnSave.Size = New System.Drawing.Size(60, 32)
        Me.btnSave.TabIndex = 41
        Me.btnSave.Text = "Save"
        Me.btnSave.UseVisualStyleBackColor = True
        '
        'btnCreate
        '
        Me.btnCreate.Location = New System.Drawing.Point(50, 307)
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
        Me.Label8.Location = New System.Drawing.Point(283, 140)
        Me.Label8.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(81, 13)
        Me.Label8.TabIndex = 38
        Me.Label8.Text = "Tanggal Masuk"
        '
        'rbBelumKawin
        '
        Me.rbBelumKawin.AutoSize = True
        Me.rbBelumKawin.Location = New System.Drawing.Point(61, 12)
        Me.rbBelumKawin.Margin = New System.Windows.Forms.Padding(2)
        Me.rbBelumKawin.Name = "rbBelumKawin"
        Me.rbBelumKawin.Size = New System.Drawing.Size(86, 17)
        Me.rbBelumKawin.TabIndex = 37
        Me.rbBelumKawin.TabStop = True
        Me.rbBelumKawin.Text = "Belum Kawin"
        Me.rbBelumKawin.UseVisualStyleBackColor = True
        '
        'rbKawin
        '
        Me.rbKawin.AutoSize = True
        Me.rbKawin.Location = New System.Drawing.Point(5, 12)
        Me.rbKawin.Margin = New System.Windows.Forms.Padding(2)
        Me.rbKawin.Name = "rbKawin"
        Me.rbKawin.Size = New System.Drawing.Size(54, 17)
        Me.rbKawin.TabIndex = 36
        Me.rbKawin.TabStop = True
        Me.rbKawin.Text = "Kawin"
        Me.rbKawin.UseVisualStyleBackColor = True
        '
        'cbAgama
        '
        Me.cbAgama.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cbAgama.FormattingEnabled = True
        Me.cbAgama.Items.AddRange(New Object() {"Islam", "Kristen", "Katolik", "Hindu", "Buddha"})
        Me.cbAgama.Location = New System.Drawing.Point(376, 71)
        Me.cbAgama.Margin = New System.Windows.Forms.Padding(2)
        Me.cbAgama.Name = "cbAgama"
        Me.cbAgama.Size = New System.Drawing.Size(151, 21)
        Me.cbAgama.TabIndex = 35
        '
        'rbPerempuan
        '
        Me.rbPerempuan.AutoSize = True
        Me.rbPerempuan.Location = New System.Drawing.Point(193, 118)
        Me.rbPerempuan.Margin = New System.Windows.Forms.Padding(2)
        Me.rbPerempuan.Name = "rbPerempuan"
        Me.rbPerempuan.Size = New System.Drawing.Size(79, 17)
        Me.rbPerempuan.TabIndex = 34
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
        Me.rbLaki.TabIndex = 33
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
        'txtId
        '
        Me.txtId.Location = New System.Drawing.Point(128, 69)
        Me.txtId.Margin = New System.Windows.Forms.Padding(2)
        Me.txtId.Name = "txtId"
        Me.txtId.Size = New System.Drawing.Size(143, 20)
        Me.txtId.TabIndex = 30
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Location = New System.Drawing.Point(283, 104)
        Me.Label7.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(37, 13)
        Me.Label7.TabIndex = 29
        Me.Label7.Text = "Status"
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Location = New System.Drawing.Point(283, 73)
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
        Me.Label3.Size = New System.Drawing.Size(62, 13)
        Me.Label3.TabIndex = 25
        Me.Label3.Text = "Nama HRD"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(34, 73)
        Me.Label2.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(45, 13)
        Me.Label2.TabIndex = 24
        Me.Label2.Text = "ID HRD"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Times New Roman", 13.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(223, 24)
        Me.Label1.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(102, 22)
        Me.Label1.TabIndex = 23
        Me.Label1.Text = "Form HRD"
        '
        'dateTglLahir
        '
        Me.dateTglLahir.Location = New System.Drawing.Point(128, 140)
        Me.dateTglLahir.Name = "dateTglLahir"
        Me.dateTglLahir.Size = New System.Drawing.Size(143, 20)
        Me.dateTglLahir.TabIndex = 93
        '
        'dateTglMasuk
        '
        Me.dateTglMasuk.Location = New System.Drawing.Point(376, 136)
        Me.dateTglMasuk.Name = "dateTglMasuk"
        Me.dateTglMasuk.Size = New System.Drawing.Size(151, 20)
        Me.dateTglMasuk.TabIndex = 94
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.rbKawin)
        Me.GroupBox1.Controls.Add(Me.rbBelumKawin)
        Me.GroupBox1.Location = New System.Drawing.Point(376, 95)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(151, 33)
        Me.GroupBox1.TabIndex = 95
        Me.GroupBox1.TabStop = False
        '
        'HRD
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(560, 360)
        Me.Controls.Add(Me.GroupBox1)
        Me.Controls.Add(Me.dateTglMasuk)
        Me.Controls.Add(Me.dateTglLahir)
        Me.Controls.Add(Me.dgHRD)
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
        Me.Controls.Add(Me.txtId)
        Me.Controls.Add(Me.Label7)
        Me.Controls.Add(Me.Label6)
        Me.Controls.Add(Me.Label5)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.Label1)
        Me.Margin = New System.Windows.Forms.Padding(2)
        Me.Name = "HRD"
        Me.Text = "Form HRD"
        CType(Me.dgHRD, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents dgHRD As DataGridView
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
    Friend WithEvents txtId As TextBox
    Friend WithEvents Label7 As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents dateTglLahir As DateTimePicker
    Friend WithEvents dateTglMasuk As DateTimePicker
    Friend WithEvents GroupBox1 As GroupBox
End Class

