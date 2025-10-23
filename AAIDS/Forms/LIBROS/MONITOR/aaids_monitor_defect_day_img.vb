
Imports System.Threading
Imports System.IO

Public Class aaids_monitor_defect_day_img
    dIM TIMER_RELOJ AS INT64
    Private Sub aaids_monitor_defect_day_img_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        _direccion_imagenes = Configuration.ConfigurationManager.AppSettings("aaids_monitor_imagenes")
        'Dim lecturadearchivos As String = _direccion_imagenes
        'Dim lecturadearchivos As String = Environment.GetFolderPath(Environment.SpecialFolder.Desktop)
        Dim ficheros As String() = Directory.GetFiles(_direccion_imagenes, "*.jpg*")
        TIMER_RELOJ = Configuration.ConfigurationManager.AppSettings("aaids_timer_defect")
        For Each ruta As String In ficheros
            pb_img.Image = Image.FromFile(ruta)
            Application.DoEvents()
            Thread.Sleep(TIMER_RELOJ)
            'ListBox.Items.Add(ruta)
        Next
        ''mando a llamar nuevamente al MONITOR DE DEFECTOS 
        Me.Close()

        Dim posicion As Point 'Punto de control
        Dim display As New aaids_monitor_defect_day
        Try
            display.Location = New Point(Screen.AllScreens(1).Bounds.X, Screen.AllScreens(1).Bounds.Y)
        Catch
            display.Location = New Point(0, 0)
        End Try

        display.Show()

    End Sub
End Class