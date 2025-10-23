<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class aaids_defects_picture
    Inherits System.Windows.Forms.Form

    'Form reemplaza a Dispose para limpiar la lista de componentes.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Requerido por el Diseñador de Windows Forms
    Private components As System.ComponentModel.IContainer

    'NOTA: el Diseñador de Windows Forms necesita el siguiente procedimiento
    'Se puede modificar usando el Diseñador de Windows Forms.  
    'No lo modifique con el editor de código.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container
        Me.Timer1 = New System.Windows.Forms.Timer(Me.components)
        Me.PictureBox1 = New System.Windows.Forms.PictureBox
        Me.Lbl_nombre = New System.Windows.Forms.Label
        Me.Lbl_defecto = New System.Windows.Forms.Label
        Me.Label1 = New System.Windows.Forms.Label
        Me.Label2 = New System.Windows.Forms.Label
        Me.TB_noparte = New System.Windows.Forms.TextBox
        Me.Label3 = New System.Windows.Forms.Label
        Me.TB_linea = New System.Windows.Forms.TextBox
        Me.TB_conector = New System.Windows.Forms.TextBox
        Me.Label4 = New System.Windows.Forms.Label
        Me.TB_arnes = New System.Windows.Forms.TextBox
        Me.Label7 = New System.Windows.Forms.Label
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Timer1
        '
        Me.Timer1.Interval = 10000
        '
        'PictureBox1
        '
        Me.PictureBox1.Location = New System.Drawing.Point(387, 84)
        Me.PictureBox1.Name = "PictureBox1"
        Me.PictureBox1.Size = New System.Drawing.Size(623, 440)
        Me.PictureBox1.TabIndex = 0
        Me.PictureBox1.TabStop = False
        '
        'Lbl_nombre
        '
        Me.Lbl_nombre.Font = New System.Drawing.Font("Microsoft Sans Serif", 30.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Lbl_nombre.ForeColor = System.Drawing.Color.Black
        Me.Lbl_nombre.Location = New System.Drawing.Point(154, 539)
        Me.Lbl_nombre.Name = "Lbl_nombre"
        Me.Lbl_nombre.Size = New System.Drawing.Size(1061, 52)
        Me.Lbl_nombre.TabIndex = 1
        Me.Lbl_nombre.Text = "Operador"
        Me.Lbl_nombre.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'Lbl_defecto
        '
        Me.Lbl_defecto.Font = New System.Drawing.Font("Microsoft Sans Serif", 38.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Lbl_defecto.ForeColor = System.Drawing.Color.Red
        Me.Lbl_defecto.Location = New System.Drawing.Point(154, 608)
        Me.Lbl_defecto.Name = "Lbl_defecto"
        Me.Lbl_defecto.Size = New System.Drawing.Size(1053, 52)
        Me.Lbl_defecto.TabIndex = 2
        Me.Lbl_defecto.Text = "Defecto"
        Me.Lbl_defecto.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'Label1
        '
        Me.Label1.Font = New System.Drawing.Font("Microsoft Sans Serif", 46.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.ForeColor = System.Drawing.Color.Red
        Me.Label1.Location = New System.Drawing.Point(122, 14)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(1120, 59)
        Me.Label1.TabIndex = 4
        Me.Label1.Text = "Genero un Defecto"
        Me.Label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Microsoft Sans Serif", 16.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.Location = New System.Drawing.Point(212, 691)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(120, 26)
        Me.Label2.TabIndex = 5
        Me.Label2.Text = "No. Parte:"
        '
        'TB_noparte
        '
        Me.TB_noparte.Enabled = False
        Me.TB_noparte.Font = New System.Drawing.Font("Microsoft Sans Serif", 16.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TB_noparte.Location = New System.Drawing.Point(338, 688)
        Me.TB_noparte.Name = "TB_noparte"
        Me.TB_noparte.Size = New System.Drawing.Size(317, 32)
        Me.TB_noparte.TabIndex = 6
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Microsoft Sans Serif", 16.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.Location = New System.Drawing.Point(212, 774)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(77, 26)
        Me.Label3.TabIndex = 7
        Me.Label3.Text = "Linea:"
        '
        'TB_linea
        '
        Me.TB_linea.Enabled = False
        Me.TB_linea.Font = New System.Drawing.Font("Microsoft Sans Serif", 16.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TB_linea.Location = New System.Drawing.Point(338, 768)
        Me.TB_linea.Name = "TB_linea"
        Me.TB_linea.Size = New System.Drawing.Size(317, 32)
        Me.TB_linea.TabIndex = 8
        '
        'TB_conector
        '
        Me.TB_conector.Enabled = False
        Me.TB_conector.Font = New System.Drawing.Font("Microsoft Sans Serif", 16.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TB_conector.Location = New System.Drawing.Point(853, 768)
        Me.TB_conector.Name = "TB_conector"
        Me.TB_conector.Size = New System.Drawing.Size(317, 32)
        Me.TB_conector.TabIndex = 10
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Font = New System.Drawing.Font("Microsoft Sans Serif", 16.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label4.Location = New System.Drawing.Point(732, 774)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(115, 26)
        Me.Label4.TabIndex = 9
        Me.Label4.Text = "Conector:"
        '
        'TB_arnes
        '
        Me.TB_arnes.Enabled = False
        Me.TB_arnes.Font = New System.Drawing.Font("Microsoft Sans Serif", 16.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TB_arnes.Location = New System.Drawing.Point(858, 685)
        Me.TB_arnes.Name = "TB_arnes"
        Me.TB_arnes.Size = New System.Drawing.Size(312, 32)
        Me.TB_arnes.TabIndex = 12
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Font = New System.Drawing.Font("Microsoft Sans Serif", 16.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label7.Location = New System.Drawing.Point(732, 688)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(81, 26)
        Me.Label7.TabIndex = 11
        Me.Label7.Text = "Arnes:"
        '
        'aaids_defects_picture
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.Yellow
        Me.ClientSize = New System.Drawing.Size(1610, 910)
        Me.ControlBox = False
        Me.Controls.Add(Me.TB_arnes)
        Me.Controls.Add(Me.Label7)
        Me.Controls.Add(Me.TB_conector)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.TB_linea)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.TB_noparte)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.Lbl_defecto)
        Me.Controls.Add(Me.Lbl_nombre)
        Me.Controls.Add(Me.PictureBox1)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D
        Me.Name = "aaids_defects_picture"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.WindowState = System.Windows.Forms.FormWindowState.Maximized
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents Timer1 As System.Windows.Forms.Timer
    Friend WithEvents PictureBox1 As System.Windows.Forms.PictureBox
    Friend WithEvents Lbl_nombre As System.Windows.Forms.Label
    Friend WithEvents Lbl_defecto As System.Windows.Forms.Label
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents TB_noparte As System.Windows.Forms.TextBox
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents TB_linea As System.Windows.Forms.TextBox
    Friend WithEvents TB_conector As System.Windows.Forms.TextBox
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents TB_arnes As System.Windows.Forms.TextBox
    Friend WithEvents Label7 As System.Windows.Forms.Label
End Class
