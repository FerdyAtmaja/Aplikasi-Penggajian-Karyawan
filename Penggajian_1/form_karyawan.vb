Imports System.Data.SqlClient
Public Class form_karyawan
    Dim koneksi = Module1.Koneksi
    Dim gender As String
    Dim Status As String
    Dim f As Double
    Dim dt As String
    Dim Adapter As String

    Private Sub karyawan_Activated(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Activated
        Call PanggilData()
        Call FormMati()
        btnSave.Enabled = False
        btnDelete.Enabled = False
        btnUpdate.Enabled = False
        cbJabatan.Text = "Pilih Jabatan"
    End Sub

    Sub FormKosong()
        txtNIP.Text = ""
        txtNama.Text = ""
        rbLaki.Checked = True
        rbPerempuan.Checked = False
        cbAgama.Text = ""
        rbKawin.Checked = True
        rbBelumKawin.Checked = False
        txtAlamat.Text = ""
        txtTlpn.Text = ""
        cbJabatan.Text = ""
        txtGajiPokok.Text = ""
        cbAgama.Text = "Islam"
        txtNIP.Focus()
    End Sub

    Sub FormHidup()
        txtNIP.Enabled = True
        txtNama.Enabled = True
        rbLaki.Enabled = True
        rbPerempuan.Enabled = True
        cbAgama.Enabled = True
        rbKawin.Enabled = True
        rbBelumKawin.Enabled = True
        txtAlamat.Enabled = True
        txtTlpn.Enabled = True
        cbJabatan.Enabled = True
        'txtgaji.Enabled = True
        dateTglLahir.Enabled = True
        dateTglMasuk.Enabled = True
    End Sub

    Sub FormMati()
        txtNIP.Enabled = False
        txtNama.Enabled = False
        rbLaki.Enabled = False
        rbPerempuan.Enabled = False
        cbAgama.Enabled = False
        rbKawin.Enabled = False
        rbBelumKawin.Enabled = False
        txtAlamat.Enabled = False
        txtTlpn.Enabled = False
        cbJabatan.Enabled = False
        'txtgaji.Enabled = False
        dateTglLahir.Enabled = False
        dateTglMasuk.Enabled = False
    End Sub

    Sub FormNormal()
        Call FormKosong()
        btnCreate.Enabled = True
        btnDelete.Enabled = False
        btnSave.Enabled = False
        btnUpdate.Enabled = False
        btnExit.Text = "Exit"
        btnCreate.Focus()
    End Sub
    Sub GridBerwarna()
        With Me.dgKaryawan
            .RowsDefaultCellStyle.BackColor = Color.BlanchedAlmond
            .AlternatingRowsDefaultCellStyle.BackColor = Color.Azure
        End With
    End Sub

    Sub PanggilData()
        Dim Adapter As New SqlDataAdapter("select * from karyawan", Module1.Koneksi)
        Dim dt As New DataTable("karyawan")
        Adapter.Fill(dt)
        dgKaryawan.DataSource = dt
        Call GridBerwarna()
    End Sub

    Private Sub dgKaryawan_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgKaryawan.CellContentClick
        Dim i As Integer
        i = dgKaryawan.CurrentRow.Index
        Call FormHidup()
        txtNIP.Text = dgKaryawan.Item(0, i).Value
        txtNama.Text = dgKaryawan.Item(1, i).Value

        If dgKaryawan.Item(2, i).Value = "Laki - laki" Then
            rbLaki.Checked = True
        Else
            rbPerempuan.Checked = True
        End If

        txtAlamat.Text = dgKaryawan.Item(3, i).Value
        txtTlpn.Text = dgKaryawan.Item(4, i).Value
        dateTglLahir.Text = dgKaryawan.Item(5, i).Value
        cbAgama.Text = dgKaryawan.Item(6, i).Value

        If dgKaryawan.Item(7, i).Value = "Kawin" Then
            rbKawin.Checked = True
        Else
            rbBelumKawin.Checked = True
        End If

        dateTglMasuk.Text = dgKaryawan.Item(8, i).Value
        cbJabatan.Text = dgKaryawan.Item(9, i).Value
        txtGajiPokok.Text = dgKaryawan.Item(10, i).Value


        btnDelete.Enabled = True
        btnUpdate.Enabled = True
        btnCreate.Enabled = False
        btnExit.Text = "&Cancel"
        btnSave.Enabled = False
    End Sub

    Private Sub txtJabatan_TextChanged(sender As Object, e As EventArgs)

    End Sub

    Private Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click
        Dim peringatan As MessageBoxOptions
        peringatan = MessageBox.Show("Apakah anda ingin menghapus Karyawan Dengan NIP " & txtNIP.Text & " ?", "Hapus Data", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
        If peringatan = vbYes Then
            If dgKaryawan.CurrentRow.Index > -1 Then
                Dim Sql As String = String.Empty
                Sql = "DELETE from karyawan WHERE NIP = '" & txtNIP.Text & "'"
                Dim command As New SqlCommand(Sql, Module1.Koneksi)
                command.ExecuteNonQuery()
                Module1.Koneksi.Close()
                MessageBox.Show("Karyawan Dengan NIP " & txtNIP.Text & " Sudah di hapus", " Penghapusan Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information)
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

        If rbLaki.Checked = True Then
            gender = rbLaki.Text
        ElseIf rbPerempuan.Checked = True Then
            gender = rbPerempuan.Text
        End If

        If rbKawin.Checked = True Then
            Status = rbKawin.Text
        Else
            Status = rbBelumKawin.Text
        End If
        If txtNIP.Text = "" Then
            MessageBox.Show("NIP Karyawan Belum Di Masukan", "Simpan gagal", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Call FormHidup()
            txtNIP.Focus()

        ElseIf txtNama.Text = "" Then
            MessageBox.Show("Nama Karyawan Belum Di Masukan", "Simpan gagal", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Call FormHidup()
            txtNama.Focus()
        ElseIf cbAgama.Text = "" Then
            MessageBox.Show("Agama Belum Di Pilih", "Simpan gagal", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Call FormHidup()
            cbAgama.Focus()
        ElseIf txtAlamat.Text = "" Then
            MessageBox.Show("Alamat Karyawan Belum Di Masukan", "Simpan gagal", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Call FormHidup()
            txtAlamat.Focus()
        ElseIf txtTlpn.Text = "" Then
            MessageBox.Show("Nomor Telepon Belum Di Masukan", "Simpan gagal", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Call FormHidup()
            txtTlpn.Focus()
        ElseIf cbJabatan.Text = "" Then
            MessageBox.Show("Jabatan Belum Di Pilih", "Simpan gagal", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Call FormHidup()
            cbJabatan.Focus()
        ElseIf txtGajiPokok.Text = "" Then
            MessageBox.Show("Masukan Gaji Karyawan", "Simpan gagal", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Call FormHidup()
            txtGajiPokok.Focus()

        Else
            Sql = "UPDATE karyawan set NIP = '" & txtNIP.Text & "', namaKar = '" & txtNama.Text & "', Jenkel = '" & gender & "', alamat = '" & txtAlamat.Text & "', no_hp = '" & txtTlpn.Text & "', tgl_lahir = '" & Format(dateTglLahir.Value, "yyy-MM-dd") & "', agama = '" & cbAgama.Text & "', status = '" & Status & "', tgl_masuk = '" & Format(dateTglMasuk.Value, "yyy-MM-dd") & "', jabatan = '" & cbJabatan.Text & "', gajiPokok = '" & txtGajiPokok.Text & "' where NIP = '" & txtNIP.Text & "'"
            Dim command As New SqlCommand(Sql, Module1.Koneksi)
            command.ExecuteNonQuery()
            Module1.Koneksi.Close()
            MessageBox.Show("Data dengan NIP " & txtNIP.Text & " Sudah di Update", "Update data sukses", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Call FormKosong()
            Call FormMati()
            Call PanggilData()
            Call FormNormal()
            btnCreate.Focus()
            btnDelete.Enabled = False
            btnUpdate.Enabled = False
        End If
    End Sub

    Private Sub btnCreate_Click1(sender As Object, e As EventArgs) Handles btnCreate.Click
        Call FormHidup()
        Call FormKosong()
        Call PanggilData()
        txtNIP.Enabled = True
        btnSave.Enabled = True
        btnCreate.Enabled = False
        btnDelete.Enabled = False
        btnUpdate.Enabled = False
        btnExit.Text = "&Cancel"
        txtNIP.Focus()
    End Sub

    Private Sub btnSave_Click1(sender As Object, e As EventArgs) Handles btnSave.Click
        Dim Sql As String = String.Empty

        If rbLaki.Checked = True Then
            gender = rbLaki.Text
        ElseIf rbPerempuan.Checked = True Then
            gender = rbPerempuan.Text
        End If

        If rbKawin.Checked = True Then
            Status = rbBelumKawin.Text
        Else
            Status = rbBelumKawin.Text
        End If

        If txtNIP.Text = "" Then
            MessageBox.Show("NIP Karyawan Belum Di Masukan", "Simpan gagal", MessageBoxButtons.OK, MessageBoxIcon.Information)
            txtNIP.Enabled = True
            txtNIP.Focus()
            btnSave.Enabled = True

        ElseIf txtNama.Enabled = False Then
            MessageBox.Show("Anda Belum Menekan ENTER di NIP", "Simpan gagal", MessageBoxButtons.OK, MessageBoxIcon.Information)
            txtNIP.Enabled = True
            txtNIP.Focus()
            btnSave.Enabled = True
        ElseIf txtNama.Text = "" Then
            MessageBox.Show("Nama Karyawan Belum Di Masukan", "Simpan gagal", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Call FormHidup()
            txtNama.Focus()
            btnSave.Enabled = True
        ElseIf cbAgama.Text = "" Then
            MessageBox.Show("Agama Belum Di Pilih", "Simpan gagal", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Call FormHidup()
            cbAgama.Focus()
            btnSave.Enabled = True
        ElseIf txtAlamat.Text = "" Then
            MessageBox.Show("Alamat Karyawan Belum Di Masukan", "Simpan gagal", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Call FormHidup()
            txtAlamat.Focus()
            btnSave.Enabled = True
        ElseIf txtTlpn.Text = "" Then
            MessageBox.Show("Nomor Telepon Belum Di Masukan", "Simpan gagal", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Call FormHidup()
            txtTlpn.Focus()
            btnSave.Enabled = True
        ElseIf cbJabatan.Text = "" Then
            MessageBox.Show("Jabatan Belum Di Pilih", "Simpan gagal", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Call FormHidup()
            cbJabatan.Focus()
            btnSave.Enabled = True
        ElseIf txtGajiPokok.Text = "" Then
            MessageBox.Show("Masukan Gaji Karyawan", "Simpan gagal", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Call FormHidup()
            txtGajiPokok.Focus()
            btnSave.Enabled = True

        Else
            Sql = "INSERT INTO karyawan (NIP,namaKar,Jenkel,alamat,no_hp,tgl_lahir,agama,status,tgl_masuk,jabatan,gajiPokok)" & "VALUES ('" & txtNIP.Text & "','" & txtNama.Text & "','" & gender & "','" & txtAlamat.Text & "','" & txtTlpn.Text & "','" & Format(dateTglLahir.Value, "yyy-MM-dd") & "','" & cbAgama.Text & "','" & Status & "','" & Format(dateTglMasuk.Value, "yyy-MM-dd") & "','" & cbJabatan.Text & "','" & txtGajiPokok.Text & "') "
            Dim command As New SqlCommand(Sql, Module1.Koneksi)
            command.ExecuteNonQuery()
            Module1.Koneksi.Close()
            MessageBox.Show("Pendaftaran Karyawan Dengan Nama " & txtNama.Text & " Berhasil", " Simpan data Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Call FormKosong()
            Call FormMati()
            Call FormNormal()
            Call PanggilData()
            btnCreate.Focus()
        End If
    End Sub

    Private Sub btnExit_Click1(sender As Object, e As EventArgs) Handles btnExit.Click
        If btnExit.Text = "Exit" Then
            'Me.Close()
            form_menuhrd.Show()
            Me.Hide()
        Else
            Call FormNormal()
            Call FormMati()
            Call PanggilData()
        End If
    End Sub

    Private Sub txtNIP_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtNIP.KeyPress
        Dim Adapter As New SqlDataAdapter("SELECT * FROM karyawan where NIP = '" & txtNIP.Text & "' ", Module1.Koneksi)
        Dim dt As New DataTable("karyawan")
        Adapter.Fill(dt)
        If e.KeyChar = Chr(Keys.Enter) Then
            If txtNIP.Text = "" Then
                MessageBox.Show("NIP Belum di Input", "Ditemukan data yang sama", MessageBoxButtons.OK, MessageBoxIcon.Information)
                txtNIP.Enabled = True
                txtNIP.Text = ""
                txtNIP.Focus()
                dgKaryawan.DataSource = dt
                btnSave.Enabled = True
            ElseIf dt.Rows.Count <> 0 Then
                MessageBox.Show("NIP " & txtNIP.Text & " Sudah ada, inputkan data lain", "Ditemukan data yang sama", MessageBoxButtons.OK, MessageBoxIcon.Information)
                txtNIP.Enabled = True
                txtNIP.Text = ""
                txtNIP.Focus()
                dgKaryawan.DataSource = dt
                btnSave.Enabled = True
            Else
                Call FormHidup()
                txtNama.Focus()
            End If
        End If
    End Sub

    Private Sub txtNama_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtNama.KeyPress
        If e.KeyChar = Chr(Keys.Enter) Then
            rbLaki.Focus()
        End If
    End Sub

    Private Sub rbLaki_CheckedChanged(sender As Object, e As EventArgs) Handles rbLaki.CheckedChanged

    End Sub

    Private Sub rbLaki_KeyPress(sender As Object, e As KeyPressEventArgs) Handles rbLaki.KeyPress
        If e.KeyChar = Chr(Keys.Enter) Then
            dateTglLahir.Focus()
        End If
    End Sub

    Private Sub rbPerempuan_KeyPress(sender As Object, e As KeyPressEventArgs) Handles rbPerempuan.KeyPress
        If e.KeyChar = Chr(Keys.Enter) Then
            dateTglLahir.Focus()
        End If
    End Sub

    Private Sub dateTglLahir_KeyPress(sender As Object, e As KeyPressEventArgs) Handles dateTglLahir.KeyPress
        If e.KeyChar = Chr(Keys.Enter) Then
            cbAgama.Focus()
        End If
    End Sub
    Private Sub cbAgama_KeyPress(sender As Object, e As KeyPressEventArgs) Handles cbAgama.KeyPress
        If e.KeyChar = Chr(Keys.Enter) Then
            rbKawin.Focus()
        End If
    End Sub

    Private Sub rbKawin_KeyPress(sender As Object, e As KeyPressEventArgs) Handles rbKawin.KeyPress
        If e.KeyChar = Chr(Keys.Enter) Then
            txtAlamat.Focus()
        End If
    End Sub

    Private Sub rbBelumKawin_KeyPress(sender As Object, e As KeyPressEventArgs) Handles rbBelumKawin.KeyPress
        If e.KeyChar = Chr(Keys.Enter) Then
            txtAlamat.Focus()
        End If
    End Sub

    Private Sub txtTlpn_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtTlpn.KeyPress
        If Not ((e.KeyChar >= "0" And e.KeyChar <= "9") Or e.KeyChar = vbBack) Then
            e.Handled = True
        End If

        If e.KeyChar = Chr(Keys.Enter) Then
            dateTglMasuk.Focus()
        End If
    End Sub

    Private Sub dateTglMasuk_KeyPress(sender As Object, e As KeyPressEventArgs) Handles dateTglMasuk.KeyPress
        If e.KeyChar = Chr(Keys.Enter) Then
            cbJabatan.Focus()
        End If
    End Sub

    Private Sub cbJabatan_DropDownClosed(sender As Object, e As EventArgs) Handles cbJabatan.DropDownClosed
        If cbJabatan.Text = "Sekretaris" Then
            txtGajiPokok.Text = "4000000"
        ElseIf cbJabatan.Text = "Karyawan Full Time" Then
            txtGajiPokok.Text = "3500000"
        Else
            cbJabatan.Text = "Karyawan Part Time"
            txtGajiPokok.Text = "2500000"
        End If
    End Sub

    Private Sub cbJabatan_KeyPress(sender As Object, e As KeyPressEventArgs) Handles cbJabatan.KeyPress
        If e.KeyChar = Chr(Keys.Enter) Then
            btnSave.Focus()
            If cbJabatan.Text = "Sekretaris" Then
                txtGajiPokok.Text = "4000000"
            ElseIf cbJabatan.Text = "Karyawan Full Time" Then
                txtGajiPokok.Text = "3500000"
            Else
                cbJabatan.Text = "Karyawan Part Time"
                txtGajiPokok.Text = "2500000"
            End If
        End If
    End Sub

    Private Sub txtGajiPokok_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtGajiPokok.KeyPress
        If Not ((e.KeyChar >= "0" And e.KeyChar <= "9") Or e.KeyChar = vbBack) Then
            e.Handled = True
        End If
        If e.KeyChar = Chr(Keys.Enter) Then
            btnSave.Focus()
        End If
    End Sub

    Private Sub txtAlamat_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtAlamat.KeyPress
        If e.KeyChar = Chr(Keys.Enter) Then
            txtTlpn.Focus()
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

    Private Sub dateTglLahir_Leave(sender As Object, e As EventArgs) Handles dateTglLahir.Leave
        Call FormHidup()
        cbAgama.Focus()
        dateTglMasuk.Enabled = True
        btnSave.Enabled = True
    End Sub

    Private Sub dateTglLahir_LostFocus(sender As Object, e As EventArgs) Handles dateTglLahir.LostFocus

    End Sub
End Class