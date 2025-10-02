Imports System.Data.SqlClient
Public Class form_entrigaji
    Dim koneksi = Module1.Koneksi
    Dim f, G As Double
    Dim CMD As SqlCommand
    Dim RD As SqlDataReader

    Private Sub EntryDataGaji_Activated(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Activated
        Dim RD2 As SqlDataReader
        Call FormMati()
        Call PanggilData()
        btnSave.Enabled = False
        btnDelete.Enabled = False
        btnUpdate.Enabled = False
        Dim aksi2 As String = String.Empty
        'aksi = "select * from user where username = '" + txtusername.Text + "' AND password = '" + txtpassword.Text + "'"
        aksi2 = "SELECT * FROM karyawan"
        'Dim Sqlku As New MySqlCommand(aksi, Module1.Koneksi)
        'Dim Myreder As MySqlDataReader

        'Myreder = Sqlku.ExecuteReader

        Dim comDB As New SqlCommand(aksi2, Module1.Koneksi)
        RD2 = comDB.ExecuteReader
        If RD2.HasRows = True Then
            txtNIP.Items.Clear()
            While RD2.Read()
                txtNIP.Items.Add(RD2("NIP"))
            End While
        End If
        RD2.Close()
    End Sub

    Sub FormKosong()
        txtSlip.Text = ""
        txtNIP.Text = ""
        txtNama.Text = ""
        cbJabatan.Text = ""
        txtGajiBersih.Text = ""
        txtGajiPokok.Text = ""
        txtBiayaLembur.Text = ""
        txtTotalJamLembur.Text = ""
        txtAsuransi.Text = ""
        txtBonus.Text = ""

        txtSlip.Focus()
    End Sub

    Sub FormHidup()
        'txtslip.Enabled = True
        txtNIP.Enabled = True
        txtNama.Enabled = True
        cbJabatan.Enabled = True
        txtGajiBersih.Enabled = True
        txtGajiPokok.Enabled = True
        txtBiayaLembur.Enabled = True
        txtTotalJamLembur.Enabled = True
        txtAsuransi.Enabled = True
        txtBonus.Enabled = True
        dateTglGajian.Enabled = True

    End Sub

    Sub FormMati()
        'txtslip.Enabled = False
        txtNIP.Enabled = False
        txtNama.Enabled = False
        cbJabatan.Enabled = False
        txtGajiBersih.Enabled = False
        txtBiayaLembur.Enabled = False
        txtBiayaLembur.Enabled = False
        txtTotalJamLembur.Enabled = False
        txtAsuransi.Enabled = False
        txtBonus.Enabled = False
        dateTglMasuk.Enabled = False
        dateTglGajian.Enabled = False
    End Sub

    Sub FormRedOnly()
        txtNama.ReadOnly = True
        cbJabatan.ReadOnly = True
        txtGajiPokok.ReadOnly = True
        txtBiayaLembur.ReadOnly = True
        txtAsuransi.ReadOnly = True
        txtBonus.ReadOnly = True
        dateTglMasuk.Enabled = False
    End Sub

    Sub FormRedOnlyOFF()
        txtNama.ReadOnly = False
        cbJabatan.ReadOnly = False
        txtGajiPokok.ReadOnly = False
        txtBiayaLembur.ReadOnly = False
        txtAsuransi.ReadOnly = False
        txtBonus.ReadOnly = False
    End Sub

    Sub FormNormal()
        Call FormKosong()
        btnCreate.Enabled = True
        btnDelete.Enabled = False
        btnSave.Enabled = False
        btnUpdate.Enabled = False
        btnExit.Text = "&Exit"
        btnCreate.Focus()
    End Sub

    Sub GridBerwarna()
        With Me.dgTransaksi
            .RowsDefaultCellStyle.BackColor = Color.BlanchedAlmond
            .AlternatingRowsDefaultCellStyle.BackColor = Color.Azure
        End With
    End Sub

    Sub PanggilData()
        Dim Adapter As New SqlDataAdapter("select * from transaksi", Module1.Koneksi)
        Dim dt As New DataTable("transaksi")
        Adapter.Fill(dt)
        dgTransaksi.DataSource = dt
        Call GridBerwarna()
    End Sub

    Sub Kode_Otomatis()
        Dim Urutan As String
        Dim Hitung, Cari As Long
        CMD = New SqlCommand("Select * From transaksi where no_slip in(select max(no_slip) from transaksi) ", Module1.Koneksi)
        RD = CMD.ExecuteReader
        RD.Read()
        If Not RD.HasRows Then
            Urutan = "Slip/" & "000001"
        Else
            Cari = Microsoft.VisualBasic.Right(RD.GetString(0), 6)
            'If Microsoft.VisualBasic.Left(RD.GetString(0), 9) <> "RKMI" & Date.Now.Year & "/" & Cari Then
            If Not RD.HasRows Then
                Urutan = "Slip/" & "000001"
                'Urutan = "RKM/" & Date.Now.Year & "/" & Val(Microsoft.VisualBasic.Right(RD.GetString(0), 6)) + 1
            Else
                Hitung = Microsoft.VisualBasic.Right(RD.GetString(0), 6) + 1
                Urutan = "Slip/" & Microsoft.VisualBasic.Right("000000" & Hitung, 6)
            End If
        End If
        RD.Close()
        txtSlip.Text = Urutan
    End Sub

    Private Sub dgTransaksi_Click(sender As Object, e As EventArgs) Handles dgTransaksi.Click
        Dim i As Integer
        i = dgTransaksi.CurrentRow.Index
        txtSlip.Text = dgTransaksi.Item(0, i).Value
        dateTglGajian.Text = dgTransaksi.Item(1, i).Value
        txtNIP.Text = dgTransaksi.Item(2, i).Value
        txtNama.Text = dgTransaksi.Item(3, i).Value
        dateTglMasuk.Text = dgTransaksi.Item(4, i).Value
        cbJabatan.Text = dgTransaksi.Item(5, i).Value
        txtGajiPokok.Text = dgTransaksi.Item(6, i).Value
        txtBiayaLembur.Text = dgTransaksi.Item(7, i).Value
        txtTotalJamLembur.Text = dgTransaksi.Item(8, i).Value
        txtBonus.Text = dgTransaksi.Item(9, i).Value
        txtAsuransi.Text = dgTransaksi.Item(10, i).Value
        txtGajiBersih.Text = dgTransaksi.Item(11, i).Value

        Call FormHidup()
        'txtslip.Enabled = False
        btnDelete.Enabled = True
        btnUpdate.Enabled = True
        btnCreate.Enabled = False
        btnExit.Text = "&Cancel"
        btnSave.Enabled = False
        txtSlip.ReadOnly = True
        txtNama.ReadOnly = True
        dateTglMasuk.Enabled = False
        cbJabatan.ReadOnly = True
        txtGajiPokok.ReadOnly = True
        txtBiayaLembur.ReadOnly = True
        txtAsuransi.ReadOnly = True
        txtBonus.ReadOnly = True
    End Sub

    Private Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click
        Dim peringatan As MessageBoxOptions
        peringatan = MessageBox.Show("Apakah anda ingin menghapus Slip Denagn Nomor " & txtSlip.Text & " ?", "Hapus Data", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
        If peringatan = vbYes Then
            If dgTransaksi.CurrentRow.Index > -1 Then
                Dim Sql As String = String.Empty
                Sql = "DELETE from transaksi WHERE no_slip = '" & txtSlip.Text & "'"
                Dim command As New SqlCommand(Sql, Module1.Koneksi)
                command.ExecuteNonQuery()
                Module1.Koneksi.Close()
                MessageBox.Show("Slip dengan nomor " & txtSlip.Text & " Sudah di hapus", " Penghapusan Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Call FormKosong()
                Call FormMati()
                Call PanggilData()
                Call FormNormal()
                btnDelete.Enabled = False
                btnUpdate.Enabled = False
            Else
                MessageBox.Show("Pilih dulu data yang akan di hapus", "Tidak ada data yang akan di hapus", MessageBoxButtons.OK, MessageBoxIcon.Information)
            End If
        Else
            Call FormNormal()
            Call FormKosong()
            Call FormMati()
            btnCreate.Focus()
        End If
    End Sub

    Private Sub btnUpdate_Click(sender As Object, e As EventArgs) Handles btnUpdate.Click
        Dim Sql As String = String.Empty

        If txtSlip.Text = "" Then
            MessageBox.Show("No Slip Belum Di Masukan", "Simpan gagal", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Call FormHidup()
            txtSlip.Focus()

        ElseIf txtNIP.Text = "" Then
            MessageBox.Show("NIP Belum Di Input", "Simpan gagal", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Call FormHidup()
            txtNIP.Focus()
        ElseIf txtNama.Text = "" Then
            MessageBox.Show("Anda Belum Menekan Enter Di Kolom NIP", "Simpan gagal", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Call FormHidup()
            txtNIP.Focus()
        ElseIf txtGajiBersih.Text = "" Then
            MessageBox.Show("Gaji Bersih Belum Di Input", "Simpan gagal", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Call FormHidup()
            txtGajiBersih.Focus()
        ElseIf txtTotalJamLembur.Text = "" Then
            MessageBox.Show("Total Lembur Belum Di Input", "Simpan gagal", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Call FormHidup()
            txtTotalJamLembur.Focus()

        ElseIf txtBonus.Text = "" Then
            MessageBox.Show("Anda Belum Menekan Enter Di Kolom Total Jam Lembur", "Simpan gagal", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Call FormHidup()
            txtBiayaLembur.Focus()
        Else
            Sql = "UPDATE transaksi set no_slip = '" & txtSlip.Text & "', tgl_gajian = '" & Format(dateTglGajian.Value, "yyy-MM-dd") & "', NIP = '" & txtNIP.Text & "', namaKar = '" & txtNama.Text & "', tgl_masuk = '" & Format(dateTglMasuk.Value, "yyy-MM-dd") & "', jabatan = '" & cbJabatan.Text & "', gajiPokok = '" & txtGajiPokok.Text & "', biayaLembur = '" & txtBiayaLembur.Text & "', totalLembur = '" & txtTotalJamLembur.Text & "', bonus = '" & txtBonus.Text & "', Asuransi = '" & txtAsuransi.Text & "', gajiBersih = '" & txtGajiBersih.Text & "' where no_slip = '" & txtSlip.Text & "'"
            Dim command As New SqlCommand(Sql, Module1.Koneksi)
            command.ExecuteNonQuery()
            Module1.Koneksi.Close()
            MessageBox.Show("Data dengan kode " & txtSlip.Text & " Sudah di Update", "Update data sukses", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Call FormKosong()
            Call FormMati()
            Call PanggilData()
            Call FormNormal()
            btnCreate.Focus()
            btnDelete.Enabled = False
            btnUpdate.Enabled = False
        End If
    End Sub

    Private Sub btnCreate_Click(sender As Object, e As EventArgs) Handles btnCreate.Click
        Call FormHidup()
        Call FormKosong()
        Call PanggilData()
        Call FormRedOnly()
        Call Kode_Otomatis()
        btnSave.Enabled = True
        btnCreate.Enabled = False
        btnDelete.Enabled = False
        btnUpdate.Enabled = False
        btnExit.Text = "&Cancel"
        txtNIP.Focus()
    End Sub

    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        Dim Sql As String = String.Empty
        If txtSlip.Text = "" Then
            MessageBox.Show("No Slip Belum Di Masukan", "Simpan gagal", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Call FormHidup()
            txtSlip.Focus()

        ElseIf txtNIP.Text = "" Then
            MessageBox.Show("NIP Belum Di Input", "Simpan gagal", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Call FormNormal()
            txtNIP.Focus()
        ElseIf txtNama.Text = "" Then
            MessageBox.Show("Anda Belum Menekan Enter Di Kolom NIP", "Simpan gagal", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Call FormNormal()
            txtNIP.Focus()
        ElseIf txtGajiBersih.Text = "" Then
            MessageBox.Show("Gaji Bersih Belum Di Input", "Simpan gagal", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Call FormNormal()
            txtGajiBersih.Focus()
        ElseIf txtBiayaLembur.Text = "" Then
            MessageBox.Show("Total Lembur Belum Di Input", "Simpan gagal", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Call FormNormal()
            txtBiayaLembur.Focus()

            'ElseIf txtbonus.Text = "" Then
            'MessageBox.Show("Anda Belum Menekan Enter Di Kolom Total Jam Lembur", "Simpan gagal", MessageBoxButtons.OK, MessageBoxIcon.Information)
            'Call FormHidup()
            'txtlembur.Focus()
        Else
            Sql = "INSERT INTO transaksi (no_slip,tgl_gajian,NIP,namaKar,tgl_masuk,jabatan,gajiPokok,biayaLembur,totalLembur,bonus,Asuransi,gajiBersih)" & "VALUES ('" & txtSlip.Text & "','" & Format(dateTglGajian.Value, "yyy-MM-dd") & "','" & txtNIP.Text & "','" & txtNama.Text & "','" & Format(dateTglMasuk.Value, "yyy-MM-dd") & "','" & cbJabatan.Text & "','" & txtGajiPokok.Text & "','" & txtBiayaLembur.Text & "','" & txtTotalJamLembur.Text & "','" & txtBonus.Text & "','" & txtAsuransi.Text & "','" & txtGajiBersih.Text & "') "
            Dim command As New SqlCommand(Sql, Module1.Koneksi)
            command.ExecuteNonQuery()
            Module1.Koneksi.Close()
            MessageBox.Show("Data dengan No Slip " & txtSlip.Text & " Berhasil Di Simpan", " Simpan data Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Call PanggilData()
            btnSave.Enabled = False
        End If
    End Sub

    Private Sub btnExit_Click(sender As Object, e As EventArgs) Handles btnExit.Click
        If btnExit.Text = "&Exit" Then
            'Me.Close()
            form_menuhrd.Show()
            Me.Hide()
        Else
            Call FormNormal()
            Call FormMati()
            Call PanggilData()
        End If
    End Sub

    Private Sub txtSlip_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtSlip.KeyPress
        If e.KeyChar = Chr(Keys.Enter) Then
            txtNIP.Focus()
        End If
    End Sub



    Private Sub txtTotalJamLembur_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtTotalJamLembur.KeyPress
        If Not ((e.KeyChar >= "0" And e.KeyChar <= "9") Or e.KeyChar = vbBack) Then
            e.Handled = True
        End If

        If e.KeyChar = Chr(Keys.Enter) Then
            'Dim total As Integer
            Dim biaya, lembur, gajipok, asuran, us As Double

            gajipok = txtGajiPokok.Text
            biaya = txtBiayaLembur.Text
            lembur = txtTotalJamLembur.Text
            txtAsuransi.Text = 200000
            asuran = txtAsuransi.Text

            If txtTotalJamLembur.Text = "0" Then
                'asuran = txtasuransi.Text
                txtBonus.Text = "0"
                txtGajiBersih.Text = gajipok - asuran
            Else
                txtBonus.Text = biaya * lembur
                us = txtBonus.Text
                txtBonus.Text = Format(us, "#,###")
                'txtbonus.ReadOnly = True
                'txtasuransi.ReadOnly = True
                'gajipok = txtgaji.Text
                txtGajiBersih.Text = gajipok + us - asuran
                'txtgajibersih.ReadOnly = True
            End If
            dateTglGajian.Focus()
        End If
    End Sub

    Private Sub txtGajiBersih_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtGajiBersih.KeyPress
        If Not ((e.KeyChar >= "0" And e.KeyChar <= "9") Or e.KeyChar = vbBack) Then
            e.Handled = True
        End If

        If e.KeyChar = Chr(Keys.Enter) Then
            btnSave.Focus()
        End If
    End Sub

    Private Sub txtGajiPokok_TextChanged(sender As Object, e As EventArgs) Handles txtGajiPokok.TextChanged
        If txtGajiPokok.Text = "" Or Not IsNumeric(txtGajiPokok.Text) Then
            Exit Sub
        End If
        f = txtGajiPokok.Text
        txtGajiPokok.Text = Format(f, "#,###") 'menjadikan format corrency
        txtGajiPokok.SelectionStart = Len(txtGajiPokok.Text)
    End Sub

    Private Sub txtBiayaLembur_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtBiayaLembur.KeyPress
        If txtBiayaLembur.Text = "" Or Not IsNumeric(txtBiayaLembur.Text) Then
            Exit Sub
        End If
        f = txtBiayaLembur.Text
        txtBiayaLembur.Text = Format(f, "#,###") 'menjadikan format corrency
        txtBiayaLembur.SelectionStart = Len(txtBiayaLembur.Text)
    End Sub

    Private Sub txtAsuransi_TextChanged(sender As Object, e As EventArgs) Handles txtAsuransi.TextChanged
        If txtAsuransi.Text = "" Or Not IsNumeric(txtAsuransi.Text) Then
            Exit Sub
        End If
        f = txtAsuransi.Text
        txtAsuransi.Text = Format(f, "#,###") 'menjadikan format corrency
        txtAsuransi.SelectionStart = Len(txtAsuransi.Text)
    End Sub

    Private Sub txtGajiBersih_TextChanged(sender As Object, e As EventArgs) Handles txtGajiBersih.TextChanged
        If txtGajiBersih.Text = "" Or Not IsNumeric(txtGajiBersih.Text) Then
            Exit Sub
        End If
        f = txtGajiBersih.Text
        txtGajiBersih.Text = Format(f, "#,###") 'menjadikan format corrency
        txtGajiBersih.SelectionStart = Len(txtGajiBersih.Text)
    End Sub

    Private Sub txtBonus_TextChanged(sender As Object, e As EventArgs) Handles txtBonus.TextChanged
        'If txtbonus.Text = "" Or Not IsNumeric(txtbonus.Text) Then
        'Exit Sub
        'End If
        'f = txtbonus.Text
        'txtbonus.Text = Format(f, "#,###") 'menjadikan format corrency
        'txtbonus.SelectionStart = Len(txtbonus.Text)
    End Sub

    Private Sub dateTanggalGajian_KeyPress(sender As Object, e As KeyPressEventArgs) Handles dateTglGajian.KeyPress
        If e.KeyChar = Chr(Keys.Enter) Then
            btnSave.Focus()
        End If
    End Sub

    Private Sub TextBox1_TextChanged(sender As Object, e As EventArgs) Handles cbJabatan.TextChanged

    End Sub

    Private Sub dgTransaksi_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgTransaksi.CellContentClick

    End Sub

    Private Sub txtNIP_TextChanged(sender As Object, e As EventArgs)
        Dim aksi As String '= String.Empty
        aksi = "select * from karyawan where NIP = '" & txtNIP.Text & "'"
        Dim sqlku As New SqlCommand(aksi, Module1.Koneksi)
        Dim myreader As SqlDataReader
        myreader = sqlku.ExecuteReader
        If myreader.Read Then
            txtNama.Text = myreader.Item(1)
            dateTglMasuk.Text = myreader.Item(8)
            cbJabatan.Text = myreader.Item(9)
            txtGajiPokok.Text = myreader.Item(10)

            txtNama.ReadOnly = True
            dateTglMasuk.Enabled = False
            cbJabatan.ReadOnly = True
            txtGajiPokok.ReadOnly = True

            txtBiayaLembur.Text = 150000
            txtBiayaLembur.ReadOnly = True
            txtTotalJamLembur.Focus()
        Else
            'MessageBox.Show("NIP Karyawan tidak terdaftar ....", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtNIP.Text = ""
            'cbNIP.Focus()
        End If
    End Sub

    Private Sub txtNIP_DropDownClosed(sender As Object, e As EventArgs) Handles txtNIP.DropDownClosed
        Dim aksi As String = String.Empty
        aksi = "select * from karyawan where NIP = '" & txtNIP.Text & "'"
        Dim sqlku As New SqlCommand(aksi, Module1.Koneksi)
        Dim myreader As SqlDataReader
        myreader = sqlku.ExecuteReader
        If myreader.Read Then
            txtNama.Text = myreader.Item(1)
            dateTglMasuk.Text = myreader.Item(8)
            cbJabatan.Text = myreader.Item(9)
            txtGajiPokok.Text = myreader.Item(10)

            txtNama.ReadOnly = True
            dateTglMasuk.Enabled = False
            cbJabatan.ReadOnly = True
            txtGajiPokok.ReadOnly = True

            txtBiayaLembur.Text = 150000
            txtBiayaLembur.ReadOnly = True
            txtTotalJamLembur.Focus()
        Else
            MessageBox.Show("NIP Karyawan tidak terdaftar ....", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtNIP.Text = ""
            txtNIP.Focus()
        End If
    End Sub
End Class