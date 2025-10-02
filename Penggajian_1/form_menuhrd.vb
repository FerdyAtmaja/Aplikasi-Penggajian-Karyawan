Public Class form_menuhrd
    Private Sub ExitToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ExitToolStripMenuItem.Click
        Application.Exit()
    End Sub

    Private Sub KaryawanToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles KaryawanToolStripMenuItem.Click
        form_karyawan.Show()
        Me.Close()
    End Sub

    Private Sub EntryDataGajiToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles EntryDataGajiToolStripMenuItem.Click
        form_entrigaji.Show()
        Me.Close()
    End Sub

    Private Sub HRDToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles HRDToolStripMenuItem.Click
        HRD.Show()
        Me.Close()
    End Sub


    Private Sub EntriGajiMenuStrip_Click(sender As Object, e As EventArgs) Handles EntriGajiMenuStrip.Click
        form_LaporanEntriGaji.Show()
        Me.Close()
    End Sub

    Private Sub HRDMenuStrip_Click(sender As Object, e As EventArgs) Handles HRDMenuStrip.Click
        form_laporanHRD.Show()
        Me.Close()
    End Sub

    Private Sub KaryawanMenuStrip_Click(sender As Object, e As EventArgs) Handles KaryawanMenuStrip.Click
        form_laporanKaryawan.Show()
        Me.Close()
    End Sub
End Class