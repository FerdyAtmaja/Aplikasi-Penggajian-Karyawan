Public Class form_laporanHRD
    Private Sub HrdBindingNavigatorSaveItem_Click(sender As Object, e As EventArgs) Handles HrdBindingNavigatorSaveItem.Click
        Me.Validate()
        Me.HrdBindingSource.EndEdit()
        Me.TableAdapterManager.UpdateAll(Me.Db_penggajianDataSet)

    End Sub

    Private Sub form_laporanHRD_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        'TODO: This line of code loads data into the 'Db_penggajianDataSet.hrd' table. You can move, or remove it, as needed.
        Me.HrdTableAdapter.Fill(Me.Db_penggajianDataSet.hrd)

    End Sub

    Private Sub btnExit_Click(sender As Object, e As EventArgs) Handles btnExit.Click
        form_menuhrd.Show()
        Me.Close()
    End Sub
End Class