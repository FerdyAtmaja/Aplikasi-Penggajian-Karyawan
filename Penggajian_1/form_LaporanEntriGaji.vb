Public Class form_LaporanEntriGaji
    Private Sub TransaksiBindingNavigatorSaveItem_Click(sender As Object, e As EventArgs) Handles TransaksiBindingNavigatorSaveItem.Click
        Me.Validate()
        Me.TransaksiBindingSource.EndEdit()
        Me.TableAdapterManager.UpdateAll(Me.Db_penggajianDataSet)

    End Sub

    Private Sub form_LaporanEntriGaji_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        'TODO: This line of code loads data into the 'Db_penggajianDataSet.transaksi' table. You can move, or remove it, as needed.
        Me.TransaksiTableAdapter.Fill(Me.Db_penggajianDataSet.transaksi)

    End Sub

    Private Sub btnExit_Click(sender As Object, e As EventArgs) Handles btnExit.Click
        form_menuhrd.Show()
        Me.Close()
    End Sub
End Class