Public Class form_laporanKaryawan
    Private Sub KaryawanBindingNavigatorSaveItem_Click(sender As Object, e As EventArgs) Handles KaryawanBindingNavigatorSaveItem.Click
        Me.Validate()
        Me.KaryawanBindingSource.EndEdit()
        Me.TableAdapterManager.UpdateAll(Me.Db_penggajianDataSet)

    End Sub

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        'TODO: This line of code loads data into the 'Db_penggajianDataSet.karyawan' table. You can move, or remove it, as needed.
        Me.KaryawanTableAdapter.Fill(Me.Db_penggajianDataSet.karyawan)
    End Sub

    Private Sub btnExit_Click(sender As Object, e As EventArgs) Handles btnExit.Click
        form_menuhrd.Show()
        Me.Close()
    End Sub
End Class