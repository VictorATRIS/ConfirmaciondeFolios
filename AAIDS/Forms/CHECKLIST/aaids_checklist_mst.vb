Public Class aaids_checklist_mst 

    Private Sub aaids_checklist_mst_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        try
             Dim ucontrol As New aaids_monitor_checklist
                ucontrol.Size = New Size(panel1.Width, panel1.Height)
                panel1.Controls.Clear()
                panel1.Controls.Add(ucontrol)
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    End Try
    End Sub
End Class