<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FormDasbor
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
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

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.pnlKuliner = New System.Windows.Forms.Panel()
        Me.lblJumlahMinuman = New System.Windows.Forms.Label()
        Me.lblMinuman = New System.Windows.Forms.Label()
        Me.picKuliner = New System.Windows.Forms.PictureBox()
        Me.Panel2 = New System.Windows.Forms.Panel()
        Me.lblJumlahPembeli = New System.Windows.Forms.Label()
        Me.lblPembeli = New System.Windows.Forms.Label()
        Me.PictureBox2 = New System.Windows.Forms.PictureBox()
        Me.Panel3 = New System.Windows.Forms.Panel()
        Me.lblJumlahPetugas = New System.Windows.Forms.Label()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.PictureBox3 = New System.Windows.Forms.PictureBox()
        Me.Panel4 = New System.Windows.Forms.Panel()
        Me.lblJumlahMakanan = New System.Windows.Forms.Label()
        Me.lblMakanan = New System.Windows.Forms.Label()
        Me.picMakanan = New System.Windows.Forms.PictureBox()
        Me.dgvDashboard = New System.Windows.Forms.DataGridView()
        Me.minuman = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.makanan = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.pembeli = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.petugas = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.pnlKuliner.SuspendLayout()
        CType(Me.picKuliner, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel2.SuspendLayout()
        CType(Me.PictureBox2, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel3.SuspendLayout()
        CType(Me.PictureBox3, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel4.SuspendLayout()
        CType(Me.picMakanan, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dgvDashboard, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'pnlKuliner
        '
        Me.pnlKuliner.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.pnlKuliner.Controls.Add(Me.lblJumlahMinuman)
        Me.pnlKuliner.Controls.Add(Me.lblMinuman)
        Me.pnlKuliner.Controls.Add(Me.picKuliner)
        Me.pnlKuliner.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.pnlKuliner.Location = New System.Drawing.Point(168, 3)
        Me.pnlKuliner.Name = "pnlKuliner"
        Me.pnlKuliner.Size = New System.Drawing.Size(320, 130)
        Me.pnlKuliner.TabIndex = 0
        '
        'lblJumlahMinuman
        '
        Me.lblJumlahMinuman.AutoSize = True
        Me.lblJumlahMinuman.Font = New System.Drawing.Font("Segoe UI", 27.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblJumlahMinuman.Location = New System.Drawing.Point(252, 71)
        Me.lblJumlahMinuman.Name = "lblJumlahMinuman"
        Me.lblJumlahMinuman.Size = New System.Drawing.Size(43, 50)
        Me.lblJumlahMinuman.TabIndex = 2
        Me.lblJumlahMinuman.Text = "0"
        Me.lblJumlahMinuman.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'lblMinuman
        '
        Me.lblMinuman.AutoSize = True
        Me.lblMinuman.Font = New System.Drawing.Font("Segoe Print", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblMinuman.Location = New System.Drawing.Point(107, 27)
        Me.lblMinuman.Name = "lblMinuman"
        Me.lblMinuman.Size = New System.Drawing.Size(142, 28)
        Me.lblMinuman.TabIndex = 1
        Me.lblMinuman.Text = "Nama Minuman"
        '
        'picKuliner
        '
        Me.picKuliner.Image = Global.WindowsApp8.My.Resources.Resources.drink
        Me.picKuliner.Location = New System.Drawing.Point(17, 19)
        Me.picKuliner.Name = "picKuliner"
        Me.picKuliner.Size = New System.Drawing.Size(59, 56)
        Me.picKuliner.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.picKuliner.TabIndex = 1
        Me.picKuliner.TabStop = False
        '
        'Panel2
        '
        Me.Panel2.BackColor = System.Drawing.Color.FromArgb(CType(CType(128, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.Panel2.Controls.Add(Me.lblJumlahPembeli)
        Me.Panel2.Controls.Add(Me.lblPembeli)
        Me.Panel2.Controls.Add(Me.PictureBox2)
        Me.Panel2.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Panel2.Location = New System.Drawing.Point(554, 162)
        Me.Panel2.Name = "Panel2"
        Me.Panel2.Size = New System.Drawing.Size(320, 130)
        Me.Panel2.TabIndex = 3
        '
        'lblJumlahPembeli
        '
        Me.lblJumlahPembeli.AutoSize = True
        Me.lblJumlahPembeli.Font = New System.Drawing.Font("Segoe UI", 27.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblJumlahPembeli.Location = New System.Drawing.Point(252, 71)
        Me.lblJumlahPembeli.Name = "lblJumlahPembeli"
        Me.lblJumlahPembeli.Size = New System.Drawing.Size(43, 50)
        Me.lblJumlahPembeli.TabIndex = 2
        Me.lblJumlahPembeli.Text = "0"
        Me.lblJumlahPembeli.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'lblPembeli
        '
        Me.lblPembeli.AutoSize = True
        Me.lblPembeli.Font = New System.Drawing.Font("Segoe Print", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblPembeli.Location = New System.Drawing.Point(142, 28)
        Me.lblPembeli.Name = "lblPembeli"
        Me.lblPembeli.Size = New System.Drawing.Size(74, 28)
        Me.lblPembeli.TabIndex = 1
        Me.lblPembeli.Text = "Pembeli"
        '
        'PictureBox2
        '
        Me.PictureBox2.Image = Global.WindowsApp8.My.Resources.Resources.teamwork
        Me.PictureBox2.Location = New System.Drawing.Point(33, 20)
        Me.PictureBox2.Name = "PictureBox2"
        Me.PictureBox2.Size = New System.Drawing.Size(51, 56)
        Me.PictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.PictureBox2.TabIndex = 1
        Me.PictureBox2.TabStop = False
        '
        'Panel3
        '
        Me.Panel3.BackColor = System.Drawing.Color.LightSteelBlue
        Me.Panel3.Controls.Add(Me.lblJumlahPetugas)
        Me.Panel3.Controls.Add(Me.Label6)
        Me.Panel3.Controls.Add(Me.PictureBox3)
        Me.Panel3.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Panel3.Location = New System.Drawing.Point(168, 162)
        Me.Panel3.Name = "Panel3"
        Me.Panel3.Size = New System.Drawing.Size(320, 130)
        Me.Panel3.TabIndex = 3
        '
        'lblJumlahPetugas
        '
        Me.lblJumlahPetugas.AutoSize = True
        Me.lblJumlahPetugas.Font = New System.Drawing.Font("Segoe UI", 27.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblJumlahPetugas.Location = New System.Drawing.Point(252, 71)
        Me.lblJumlahPetugas.Name = "lblJumlahPetugas"
        Me.lblJumlahPetugas.Size = New System.Drawing.Size(43, 50)
        Me.lblJumlahPetugas.TabIndex = 2
        Me.lblJumlahPetugas.Text = "0"
        Me.lblJumlahPetugas.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Font = New System.Drawing.Font("Segoe Print", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label6.Location = New System.Drawing.Point(151, 28)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(73, 28)
        Me.Label6.TabIndex = 1
        Me.Label6.Text = "Petugas"
        '
        'PictureBox3
        '
        Me.PictureBox3.BackColor = System.Drawing.Color.SteelBlue
        Me.PictureBox3.Image = Global.WindowsApp8.My.Resources.Resources.businessman
        Me.PictureBox3.Location = New System.Drawing.Point(45, 20)
        Me.PictureBox3.Name = "PictureBox3"
        Me.PictureBox3.Size = New System.Drawing.Size(63, 56)
        Me.PictureBox3.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.PictureBox3.TabIndex = 1
        Me.PictureBox3.TabStop = False
        '
        'Panel4
        '
        Me.Panel4.BackColor = System.Drawing.Color.Yellow
        Me.Panel4.Controls.Add(Me.lblJumlahMakanan)
        Me.Panel4.Controls.Add(Me.lblMakanan)
        Me.Panel4.Controls.Add(Me.picMakanan)
        Me.Panel4.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Panel4.Location = New System.Drawing.Point(554, 3)
        Me.Panel4.Name = "Panel4"
        Me.Panel4.Size = New System.Drawing.Size(320, 130)
        Me.Panel4.TabIndex = 3
        '
        'lblJumlahMakanan
        '
        Me.lblJumlahMakanan.AutoSize = True
        Me.lblJumlahMakanan.Font = New System.Drawing.Font("Segoe UI", 27.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblJumlahMakanan.Location = New System.Drawing.Point(265, 80)
        Me.lblJumlahMakanan.Name = "lblJumlahMakanan"
        Me.lblJumlahMakanan.Size = New System.Drawing.Size(43, 50)
        Me.lblJumlahMakanan.TabIndex = 2
        Me.lblJumlahMakanan.Text = "0"
        Me.lblJumlahMakanan.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'lblMakanan
        '
        Me.lblMakanan.AutoEllipsis = True
        Me.lblMakanan.AutoSize = True
        Me.lblMakanan.Font = New System.Drawing.Font("Segoe Print", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblMakanan.Location = New System.Drawing.Point(115, 28)
        Me.lblMakanan.Name = "lblMakanan"
        Me.lblMakanan.Size = New System.Drawing.Size(138, 28)
        Me.lblMakanan.TabIndex = 1
        Me.lblMakanan.Text = "Nama Makanan"
        '
        'picMakanan
        '
        Me.picMakanan.Image = Global.WindowsApp8.My.Resources.Resources.bibimbap
        Me.picMakanan.Location = New System.Drawing.Point(28, 20)
        Me.picMakanan.Name = "picMakanan"
        Me.picMakanan.Size = New System.Drawing.Size(55, 56)
        Me.picMakanan.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.picMakanan.TabIndex = 1
        Me.picMakanan.TabStop = False
        '
        'dgvDashboard
        '
        Me.dgvDashboard.AllowUserToAddRows = False
        Me.dgvDashboard.AllowUserToDeleteRows = False
        Me.dgvDashboard.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.dgvDashboard.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.dgvDashboard.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvDashboard.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.minuman, Me.makanan, Me.pembeli, Me.petugas})
        Me.dgvDashboard.Location = New System.Drawing.Point(228, 325)
        Me.dgvDashboard.MultiSelect = False
        Me.dgvDashboard.Name = "dgvDashboard"
        Me.dgvDashboard.ReadOnly = True
        Me.dgvDashboard.RowHeadersVisible = False
        Me.dgvDashboard.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgvDashboard.Size = New System.Drawing.Size(1020, 230)
        Me.dgvDashboard.TabIndex = 5
        '
        'minuman
        '
        Me.minuman.DataPropertyName = "minuman"
        Me.minuman.HeaderText = "Minuman"
        Me.minuman.Name = "minuman"
        Me.minuman.ReadOnly = True
        '
        'makanan
        '
        Me.makanan.DataPropertyName = "makanan"
        Me.makanan.HeaderText = "Makanan"
        Me.makanan.Name = "makanan"
        Me.makanan.ReadOnly = True
        '
        'pembeli
        '
        Me.pembeli.DataPropertyName = "pembeli"
        Me.pembeli.HeaderText = "Pembeli"
        Me.pembeli.Name = "pembeli"
        Me.pembeli.ReadOnly = True
        '
        'petugas
        '
        Me.petugas.DataPropertyName = "petugas"
        Me.petugas.HeaderText = "Petugas"
        Me.petugas.Name = "petugas"
        Me.petugas.ReadOnly = True
        '
        'FormDasbor
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1370, 624)
        Me.Controls.Add(Me.dgvDashboard)
        Me.Controls.Add(Me.Panel3)
        Me.Controls.Add(Me.Panel2)
        Me.Controls.Add(Me.Panel4)
        Me.Controls.Add(Me.pnlKuliner)
        Me.Name = "FormDasbor"
        Me.Text = "FormDasbor"
        Me.pnlKuliner.ResumeLayout(False)
        Me.pnlKuliner.PerformLayout()
        CType(Me.picKuliner, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel2.ResumeLayout(False)
        Me.Panel2.PerformLayout()
        CType(Me.PictureBox2, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel3.ResumeLayout(False)
        Me.Panel3.PerformLayout()
        CType(Me.PictureBox3, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel4.ResumeLayout(False)
        Me.Panel4.PerformLayout()
        CType(Me.picMakanan, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dgvDashboard, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents pnlKuliner As Panel
    Friend WithEvents lblMinuman As Label
    Friend WithEvents picKuliner As PictureBox
    Friend WithEvents lblJumlahMinuman As Label
    Friend WithEvents Panel2 As Panel
    Friend WithEvents lblJumlahPembeli As Label
    Friend WithEvents lblPembeli As Label
    Friend WithEvents PictureBox2 As PictureBox
    Friend WithEvents Panel3 As Panel
    Friend WithEvents lblJumlahPetugas As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents PictureBox3 As PictureBox
    Friend WithEvents Panel4 As Panel
    Friend WithEvents lblJumlahMakanan As Label
    Friend WithEvents lblMakanan As Label
    Friend WithEvents picMakanan As PictureBox
    Friend WithEvents dgvDashboard As DataGridView
    Friend WithEvents minuman As DataGridViewTextBoxColumn
    Friend WithEvents makanan As DataGridViewTextBoxColumn
    Friend WithEvents pembeli As DataGridViewTextBoxColumn
    Friend WithEvents petugas As DataGridViewTextBoxColumn
End Class
