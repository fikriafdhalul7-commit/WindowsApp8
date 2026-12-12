<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class pesanan1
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
        Me.makanan = New System.Windows.Forms.Label()
        Me.dgvpesanan = New System.Windows.Forms.DataGridView()
        Me.Column1 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Column2 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Column3 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Column4 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Column5 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.txtpesanan = New System.Windows.Forms.TextBox()
        Me.id_pesanan = New System.Windows.Forms.Label()
        Me.cmbMakanan = New System.Windows.Forms.ComboBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.cmbMinuman = New System.Windows.Forms.ComboBox()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.cmbPembeli = New System.Windows.Forms.ComboBox()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.cmbPetugas = New System.Windows.Forms.ComboBox()
        Me.lbltotal = New System.Windows.Forms.Label()
        Me.btnBayar = New System.Windows.Forms.Button()
        Me.PictureBox2 = New System.Windows.Forms.PictureBox()
        Me.btnbuang = New System.Windows.Forms.Button()
        Me.btnreset = New System.Windows.Forms.Button()
        Me.btnedit = New System.Windows.Forms.Button()
        Me.btnsimpan = New System.Windows.Forms.Button()
        Me.PictureBox1 = New System.Windows.Forms.PictureBox()
        CType(Me.dgvpesanan, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PictureBox2, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'makanan
        '
        Me.makanan.AutoSize = True
        Me.makanan.Location = New System.Drawing.Point(241, 157)
        Me.makanan.Name = "makanan"
        Me.makanan.Size = New System.Drawing.Size(51, 13)
        Me.makanan.TabIndex = 13
        Me.makanan.Text = "makanan"
        '
        'dgvpesanan
        '
        Me.dgvpesanan.AllowUserToAddRows = False
        Me.dgvpesanan.AllowUserToDeleteRows = False
        Me.dgvpesanan.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.dgvpesanan.BackgroundColor = System.Drawing.SystemColors.Menu
        Me.dgvpesanan.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvpesanan.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.Column1, Me.Column2, Me.Column3, Me.Column4, Me.Column5})
        Me.dgvpesanan.Location = New System.Drawing.Point(383, 85)
        Me.dgvpesanan.MultiSelect = False
        Me.dgvpesanan.Name = "dgvpesanan"
        Me.dgvpesanan.ReadOnly = True
        Me.dgvpesanan.RowHeadersVisible = False
        Me.dgvpesanan.Size = New System.Drawing.Size(472, 324)
        Me.dgvpesanan.TabIndex = 9
        '
        'Column1
        '
        Me.Column1.DataPropertyName = "id_pesanan"
        Me.Column1.HeaderText = "id_pesanan"
        Me.Column1.Name = "Column1"
        Me.Column1.ReadOnly = True
        '
        'Column2
        '
        Me.Column2.DataPropertyName = "id_makanan"
        Me.Column2.HeaderText = "id_makanan"
        Me.Column2.Name = "Column2"
        Me.Column2.ReadOnly = True
        '
        'Column3
        '
        Me.Column3.DataPropertyName = "id_minuman"
        Me.Column3.HeaderText = "id_minuman"
        Me.Column3.Name = "Column3"
        Me.Column3.ReadOnly = True
        '
        'Column4
        '
        Me.Column4.DataPropertyName = "id_pembeli"
        Me.Column4.HeaderText = "id_pembeli"
        Me.Column4.Name = "Column4"
        Me.Column4.ReadOnly = True
        '
        'Column5
        '
        Me.Column5.DataPropertyName = "id_petugas"
        Me.Column5.HeaderText = "id_petugas"
        Me.Column5.Name = "Column5"
        Me.Column5.ReadOnly = True
        '
        'txtpesanan
        '
        Me.txtpesanan.Location = New System.Drawing.Point(203, 124)
        Me.txtpesanan.Name = "txtpesanan"
        Me.txtpesanan.Size = New System.Drawing.Size(128, 20)
        Me.txtpesanan.TabIndex = 24
        '
        'id_pesanan
        '
        Me.id_pesanan.AutoSize = True
        Me.id_pesanan.Location = New System.Drawing.Point(235, 108)
        Me.id_pesanan.Name = "id_pesanan"
        Me.id_pesanan.Size = New System.Drawing.Size(62, 13)
        Me.id_pesanan.TabIndex = 25
        Me.id_pesanan.Text = "id_pesanan"
        '
        'cmbMakanan
        '
        Me.cmbMakanan.FormattingEnabled = True
        Me.cmbMakanan.Location = New System.Drawing.Point(203, 182)
        Me.cmbMakanan.Name = "cmbMakanan"
        Me.cmbMakanan.Size = New System.Drawing.Size(128, 21)
        Me.cmbMakanan.TabIndex = 26
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(246, 217)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(49, 13)
        Me.Label1.TabIndex = 13
        Me.Label1.Text = "minuman"
        '
        'cmbMinuman
        '
        Me.cmbMinuman.FormattingEnabled = True
        Me.cmbMinuman.Location = New System.Drawing.Point(203, 233)
        Me.cmbMinuman.Name = "cmbMinuman"
        Me.cmbMinuman.Size = New System.Drawing.Size(128, 21)
        Me.cmbMinuman.TabIndex = 26
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(248, 270)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(43, 13)
        Me.Label2.TabIndex = 13
        Me.Label2.Text = "pembeli"
        '
        'cmbPembeli
        '
        Me.cmbPembeli.FormattingEnabled = True
        Me.cmbPembeli.Location = New System.Drawing.Point(203, 286)
        Me.cmbPembeli.Name = "cmbPembeli"
        Me.cmbPembeli.Size = New System.Drawing.Size(128, 21)
        Me.cmbPembeli.TabIndex = 26
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(246, 320)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(45, 13)
        Me.Label3.TabIndex = 13
        Me.Label3.Text = "petugas"
        '
        'cmbPetugas
        '
        Me.cmbPetugas.FormattingEnabled = True
        Me.cmbPetugas.Location = New System.Drawing.Point(203, 336)
        Me.cmbPetugas.Name = "cmbPetugas"
        Me.cmbPetugas.Size = New System.Drawing.Size(128, 21)
        Me.cmbPetugas.TabIndex = 26
        '
        'lbltotal
        '
        Me.lbltotal.AutoSize = True
        Me.lbltotal.Location = New System.Drawing.Point(218, 383)
        Me.lbltotal.Name = "lbltotal"
        Me.lbltotal.Size = New System.Drawing.Size(45, 13)
        Me.lbltotal.TabIndex = 27
        Me.lbltotal.Text = "TOTAL:"
        '
        'btnBayar
        '
        Me.btnBayar.BackColor = System.Drawing.Color.DodgerBlue
        Me.btnBayar.Image = Global.WindowsApp8.My.Resources.Resources.bookmark
        Me.btnBayar.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnBayar.Location = New System.Drawing.Point(203, 435)
        Me.btnBayar.Name = "btnBayar"
        Me.btnBayar.Size = New System.Drawing.Size(113, 41)
        Me.btnBayar.TabIndex = 28
        Me.btnBayar.Text = "Bayar"
        Me.btnBayar.UseVisualStyleBackColor = False
        '
        'PictureBox2
        '
        Me.PictureBox2.BackColor = System.Drawing.Color.Transparent
        Me.PictureBox2.Image = Global.WindowsApp8.My.Resources.Resources.b4359073fd138921c60591454f730f3f
        Me.PictureBox2.Location = New System.Drawing.Point(478, -16)
        Me.PictureBox2.Name = "PictureBox2"
        Me.PictureBox2.Size = New System.Drawing.Size(322, 105)
        Me.PictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.PictureBox2.TabIndex = 23
        Me.PictureBox2.TabStop = False
        '
        'btnbuang
        '
        Me.btnbuang.Image = Global.WindowsApp8.My.Resources.Resources.trash
        Me.btnbuang.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnbuang.Location = New System.Drawing.Point(742, 432)
        Me.btnbuang.Name = "btnbuang"
        Me.btnbuang.Size = New System.Drawing.Size(113, 41)
        Me.btnbuang.TabIndex = 22
        Me.btnbuang.Text = "buang"
        Me.btnbuang.UseVisualStyleBackColor = True
        '
        'btnreset
        '
        Me.btnreset.BackColor = System.Drawing.Color.Red
        Me.btnreset.Image = Global.WindowsApp8.My.Resources.Resources.circular
        Me.btnreset.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnreset.Location = New System.Drawing.Point(613, 435)
        Me.btnreset.Name = "btnreset"
        Me.btnreset.Size = New System.Drawing.Size(113, 41)
        Me.btnreset.TabIndex = 21
        Me.btnreset.Text = "reset"
        Me.btnreset.UseVisualStyleBackColor = False
        '
        'btnedit
        '
        Me.btnedit.BackColor = System.Drawing.Color.Gold
        Me.btnedit.Image = Global.WindowsApp8.My.Resources.Resources.edit__1_
        Me.btnedit.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnedit.Location = New System.Drawing.Point(478, 435)
        Me.btnedit.Name = "btnedit"
        Me.btnedit.Size = New System.Drawing.Size(113, 41)
        Me.btnedit.TabIndex = 20
        Me.btnedit.Text = "edit"
        Me.btnedit.UseVisualStyleBackColor = False
        '
        'btnsimpan
        '
        Me.btnsimpan.BackColor = System.Drawing.Color.DodgerBlue
        Me.btnsimpan.Image = Global.WindowsApp8.My.Resources.Resources.bookmark
        Me.btnsimpan.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnsimpan.Location = New System.Drawing.Point(349, 435)
        Me.btnsimpan.Name = "btnsimpan"
        Me.btnsimpan.Size = New System.Drawing.Size(113, 41)
        Me.btnsimpan.TabIndex = 19
        Me.btnsimpan.Text = "simpan"
        Me.btnsimpan.UseVisualStyleBackColor = False
        '
        'PictureBox1
        '
        Me.PictureBox1.BackColor = System.Drawing.Color.Transparent
        Me.PictureBox1.Image = Global.WindowsApp8.My.Resources.Resources._12
        Me.PictureBox1.Location = New System.Drawing.Point(12, 108)
        Me.PictureBox1.Name = "PictureBox1"
        Me.PictureBox1.Size = New System.Drawing.Size(115, 95)
        Me.PictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.PictureBox1.TabIndex = 18
        Me.PictureBox1.TabStop = False
        '
        'pesanan1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(886, 485)
        Me.Controls.Add(Me.btnBayar)
        Me.Controls.Add(Me.lbltotal)
        Me.Controls.Add(Me.cmbPetugas)
        Me.Controls.Add(Me.cmbPembeli)
        Me.Controls.Add(Me.cmbMinuman)
        Me.Controls.Add(Me.cmbMakanan)
        Me.Controls.Add(Me.id_pesanan)
        Me.Controls.Add(Me.txtpesanan)
        Me.Controls.Add(Me.PictureBox2)
        Me.Controls.Add(Me.btnbuang)
        Me.Controls.Add(Me.btnreset)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.btnedit)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.btnsimpan)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.PictureBox1)
        Me.Controls.Add(Me.makanan)
        Me.Controls.Add(Me.dgvpesanan)
        Me.Name = "pesanan1"
        Me.Text = "pesanan1"
        CType(Me.dgvpesanan, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PictureBox2, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents PictureBox2 As PictureBox
    Friend WithEvents btnbuang As Button
    Friend WithEvents btnreset As Button
    Friend WithEvents btnedit As Button
    Friend WithEvents btnsimpan As Button
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents makanan As Label
    Friend WithEvents dgvpesanan As DataGridView
    Friend WithEvents Column1 As DataGridViewTextBoxColumn
    Friend WithEvents Column2 As DataGridViewTextBoxColumn
    Friend WithEvents Column3 As DataGridViewTextBoxColumn
    Friend WithEvents Column4 As DataGridViewTextBoxColumn
    Friend WithEvents Column5 As DataGridViewTextBoxColumn
    Friend WithEvents txtpesanan As TextBox
    Friend WithEvents id_pesanan As Label
    Friend WithEvents cmbMakanan As ComboBox
    Friend WithEvents Label1 As Label
    Friend WithEvents cmbMinuman As ComboBox
    Friend WithEvents Label2 As Label
    Friend WithEvents cmbPembeli As ComboBox
    Friend WithEvents Label3 As Label
    Friend WithEvents cmbPetugas As ComboBox
    Friend WithEvents lbltotal As Label
    Friend WithEvents btnBayar As Button
End Class
