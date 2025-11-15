Imports System.IO

Public Class aaids_monitor_standards

    Private Sub aaids_monitor_standards_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Try

            CargaCarpetas()
        Catch ex As Exception
            DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "AAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Public Sub CargaCarpetas()
        Dim i As Int32 = 0
        If NavBarControl1.Groups.Count <= 0 Then
            Dim navBarGroup As DevExpress.XtraNavBar.NavBarGroup
            Dim item As DevExpress.XtraNavBar.NavBarItem
            Dim folder As New DirectoryInfo(Configuration.ConfigurationManager.AppSettings("aaids_monitor_standard_dir"))

            For Each file As DirectoryInfo In folder.GetDirectories
                navBarGroup = NavBarControl1.Groups.Add
                navBarGroup.Caption = file.Name
                Dim subfolder As New DirectoryInfo(Configuration.ConfigurationManager.AppSettings("aaids_monitor_standard_dir") & file.Name)
                For Each file2 As FileInfo In subfolder.GetFiles
                    item = NavBarControl1.Items.Add
                    item.Caption = file2.Name.Substring(0, file2.Name.Length - 4)
                    NavBarControl1.Groups(i).ItemLinks.Add(item)
                Next
                i += 1
            Next
        End If
    End Sub

    Private Sub NavBarControl1_LinkClicked(ByVal sender As System.Object, ByVal e As DevExpress.XtraNavBar.NavBarLinkEventArgs) Handles NavBarControl1.LinkClicked
        Try
            AxAcroPDF1.LoadFile(Configuration.ConfigurationManager.AppSettings("aaids_monitor_standard_dir") & e.Link.Group.Caption & "\" & e.Link.Caption & ".pdf")
        Catch ex As Exception
            MessageBox.Show(ex.Message, "CAIDS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub
End Class