Imports System.Data.SqlClient
Public Class HRD
    Dim koneksi = Module1.Koneksi
    Dim gender As String
    Dim Status As String
    Dim CMD As SqlCommand
    Dim RD As SqlDataReader

    Private Sub HRD_Activated(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Activated
        Call PanggilData()
        Call FormMati()
        btnSave.Enabled = False
        btnDelete.Enabled = False
        btnUpdate.Enabled = False
    End Sub

    Sub FormKosong()
        txtId.Text = ""
        txtNama.Text = ""
        rbLaki.Checked = True
        rbPerempuan.Checked = False
        cbAgama.Text = ""
        rbKawin.Checked = True
        rbBelumKawin.Checked = False
        cbAgama.Text = "Islam"

        txtId.Focus()
    End Sub

    Sub FormHidup()
        'txtno.Enabled = True
        txtNama.Enabled = True
        rbLaki.Enabled = True
        rbPerempuan.Enabled = True
        cbAgama.Enabled = True
        rbKawin.Enabled = True
        rbBelumKawin.Enabled = True
        dateTglLahir.Enabled = True
        dateTglMasuk.Enabled = True
    End Sub

    Sub FormMati()
        txtId.ReadOnly = True
        txtNama.Enabled = False
        rbLaki.Enabled = False
        rbPerempuan.Enabled = False
        cbAgama.Enabled = False
        rbKawin.Enabled = False
        rbBelumKawin.Enabled = False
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

    Sub Kode_Otomatis()
        'Dim Urutan As String
        CMD = New SqlCommand("Select * From hrd where no_hrd in(select max(no_hrd) from hrd) ", koneksi)
        RD = CMD.ExecuteReader
        RD.Read()
        If RD.HasRows = 0 Then
            txtId.Text = "1"
            RD.Close()
        End If
        If Not RD.HasRows Then
            txtId.Text = "1"
            RD.Close()
        Else
            txtId.Text = Val(RD.Item("no_hrd").ToString) + 1
            'txtno.Text = Urutan + 1
            RD.Close()
        End If
    End Sub

    Sub GridBerwarna()
        With Me.dgHRD
            .RowsDefaultCellStyle.BackColor = Color.BlanchedAlmond
            .AlternatingRowsDefaultCellStyle.BackColor = Color.Azure
        End With
    End Sub

    Sub PanggilData()
        Dim Adapter As New SqlDataAdapter("select * from hrd", Module1.Koneksi)
        Dim dt As New DataTable("hrd")
        Adapter.Fill(dt)
        dgHRD.DataSource = dt
        Call GridBerwarna()
    End Sub

    Private Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click
        Dim peringatan As MessageBoxOptions
        peringatan = MessageBox.Show("Apakah anda ingin menghapus HRD Dengan Nama " & txtNama.Text & " ?", "Hapus Data", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
        If peringatan = vbYes Then
            If dgHRD.CurrentRow.Index > -1 Then
                Dim Sql As String = String.Empty
                Sql = "DELETE from hrd WHERE no_hrd = '" & txtId.Text & "'"
                Dim command As New SqlCommand(Sql, Module1.Koneksi)
                command.ExecuteNonQuery()
                Module1.Koneksi.Close()
                MessageBox.Show("HRD dengan Nama " & txtNama.Text & " Sudah di hapus", " Penghapusan Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information)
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

        If txtId.Text = "" Then
            MessageBox.Show("Nomor HRD Belum Di Input", "Simpan gagal", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Call FormHidup()
            txtId.Focus()

        ElseIf txtNama.Text = "" Then
            MessageBox.Show("Masukan Nama HRD", "Simpan gagal", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Call FormHidup()
            txtNama.Focus()
        ElseIf cbAgama.Text = "" Then
            MessageBox.Show("Pilih Agama", "Simpan gagal", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Call FormHidup()
            cbAgama.Focus()

        Else
            Sql = "UPDATE hrd set no_hrd = '" & txtId.Text & "', namaHrd = '" & txtNama.Text & "', jenkel_hrd = '" & gender & "', tglLhr = '" & Format(dateTglLahir.Value, "yyy-MM-dd") & "', agamaHrd = '" & cbAgama.Text & "', statusHrd = '" & Status & "', tgl_msk = '" & Format(dateTglMasuk.Value, "yyy-MM-dd") & "' where	no_hrd = '" & txtId.Text & "'"
            Dim command As New SqlCommand(Sql, Module1.Koneksi)
            command.ExecuteNonQuery()
            Module1.Koneksi.Close()
            MessageBox.Show("Data dengan No " & txtId.Text & " Sudah di Update", "Update data sukses", MessageBoxButtons.OK, MessageBoxIcon.Information)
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
        Call Kode_Otomatis()
        btnSave.Enabled = True
        btnCreate.Enabled = False
        btnDelete.Enabled = False
        btnUpdate.Enabled = False
        btnExit.Text = "&Cancel"
        txtNama.Focus()
    End Sub

    Private Sub btnSave_Click1(sender As Object, e As EventArgs) Handles btnSave.Click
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

        If txtId.Text = "" Then
            MessageBox.Show("Nomor HRD Belum Di Input", "Simpan gagal", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Call FormHidup()
            txtId.Focus()

        ElseIf txtNama.Text = "" Then
            MessageBox.Show("Masukan Nama HRD", "Simpan gagal", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Call FormHidup()
            txtNama.Focus()
        ElseIf cbAgama.Text = "" Then
            MessageBox.Show("Pilih Agama", "Simpan gagal", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Call FormHidup()
            cbAgama.Focus()

        Else
            Sql = "INSERT INTO hrd (no_hrd,namaHrd,jenkel_hrd,tglLhr,agamaHrd,statusHrd,tgl_msk)" & "VALUES ('" & txtId.Text & "','" & txtNama.Text & "','" & gender & "','" & Format(dateTglLahir.Value, "yyy-MM-dd") & "','" & cbAgama.Text & "','" & Status & "','" & Format(dateTglMasuk.Value, "yyy-MM-dd") & "') "
            Dim command As New SqlCommand(Sql, Module1.Koneksi)
            command.ExecuteNonQuery()
            Module1.Koneksi.Close()
            MessageBox.Show("Pendaftaran HRD dengan Nama " & txtNama.Text & " Berhasil", " Simpan data Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information)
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

    Private Sub txtId_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtId.KeyPress
        If e.KeyChar = Chr(Keys.Enter) Then
            txtNama.Focus()
        End If
    End Sub

    Private Sub txtNama_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtNama.KeyPress
        If e.KeyChar = Chr(Keys.Enter) Then
            rbLaki.Focus()
        End If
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
            dateTglMasuk.Focus()
        End If
    End Sub

    Private Sub rbBelumKawin_KeyPress(sender As Object, e As KeyPressEventArgs) Handles rbBelumKawin.KeyPress
        If e.KeyChar = Chr(Keys.Enter) Then
            dateTglMasuk.Focus()
        End If
    End Sub

    Private Sub dateTglMasuk_KeyPress(sender As Object, e As KeyPressEventArgs) Handles dateTglMasuk.KeyPress
        If e.KeyChar = Chr(Keys.Enter) Then
            btnSave.Focus()
        End If
    End Sub

    Private Sub dgHRD_Click(sender As Object, e As EventArgs) Handles dgHRD.Click
        Dim i As Integer
        i = dgHRD.CurrentRow.Index
        txtId.Text = dgHRD.Item(0, i).Value
        txtNama.Text = dgHRD.Item(1, i).Value

        If dgHRD.Item(2, i).Value = "Laki - laki" Then
            rbLaki.Checked = True
        Else
            rbPerempuan.Checked = True
        End If

        dateTglLahir.Text = dgHRD.Item(3, i).Value
        cbAgama.Text = dgHRD.Item(4, i).Value

        If dgHRD.Item(5, i).Value = "Kawin" Then
            rbKawin.Checked = True
        Else
            rbBelumKawin.Checked = True
        End If

        dateTglMasuk.Text = dgHRD.Item(6, i).Value

        Call FormHidup()
        btnDelete.Enabled = True
        btnUpdate.Enabled = True
        btnCreate.Enabled = False
        btnExit.Text = "&Cancel"
        btnSave.Enabled = False
    End Sub
End Class