<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class petugas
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
        Me.txtNoHp = New System.Windows.Forms.TextBox()
        Me.txtShift = New System.Windows.Forms.TextBox()
        Me.txtJabatan = New System.Windows.Forms.TextBox()
        Me.ukuran = New System.Windows.Forms.Label()
        Me.penyajian = New System.Windows.Forms.Label()
        Me.jenis_minuman = New System.Windows.Forms.Label()
        Me.txtNamaPetugas = New System.Windows.Forms.TextBox()
        Me.nama_minuman = New System.Windows.Forms.Label()
        Me.txtIdPetugas = New System.Windows.Forms.TextBox()
        Me.id_petugas = New System.Windows.Forms.Label()
        Me.dgv_petugas = New System.Windows.Forms.DataGridView()
        Me.Column1 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Column3 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Column4 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Column5 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Column2 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.PictureBox2 = New System.Windows.Forms.PictureBox()
        Me.btnbuang = New System.Windows.Forms.Button()
        Me.btnreset = New System.Windows.Forms.Button()
        Me.btnedit = New System.Windows.Forms.Button()
        Me.btnsimpan = New System.Windows.Forms.Button()
        Me.PictureBox1 = New System.Windows.Forms.PictureBox()
        CType(Me.dgv_petugas, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PictureBox2, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'txtNoHp
        '
        Me.txtNoHp.Location = New System.Drawing.Point(207, 343)
        Me.txtNoHp.Name = "txtNoHp"
        Me.txtNoHp.Size = New System.Drawing.Size(128, 20)
        Me.txtNoHp.TabIndex = 38
        '
        'txtShift
        '
        Me.txtShift.Location = New System.Drawing.Point(207, 285)
        Me.txtShift.Name = "txtShift"
        Me.txtShift.Size = New System.Drawing.Size(128, 20)
        Me.txtShift.TabIndex = 37
        '
        'txtJabatan
        '
        Me.txtJabatan.Location = New System.Drawing.Point(207, 222)
        Me.txtJabatan.Name = "txtJabatan"
        Me.txtJabatan.Size = New System.Drawing.Size(128, 20)
        Me.txtJabatan.TabIndex = 40
        '
        'ukuran
        '
        Me.ukuran.AutoSize = True
        Me.ukuran.Location = New System.Drawing.Point(246, 308)
        Me.ukuran.Name = "ukuran"
        Me.ukuran.Size = New System.Drawing.Size(37, 13)
        Me.ukuran.TabIndex = 32
        Me.ukuran.Text = "no_hp"
        '
        'penyajian
        '
        Me.penyajian.AutoSize = True
        Me.penyajian.Location = New System.Drawing.Point(257, 254)
        Me.penyajian.Name = "penyajian"
        Me.penyajian.Size = New System.Drawing.Size(26, 13)
        Me.penyajian.TabIndex = 33
        Me.penyajian.Text = "shift"
        '
        'jenis_minuman
        '
        Me.jenis_minuman.AutoSize = True
        Me.jenis_minuman.Location = New System.Drawing.Point(257, 206)
        Me.jenis_minuman.Name = "jenis_minuman"
        Me.jenis_minuman.Size = New System.Drawing.Size(42, 13)
        Me.jenis_minuman.TabIndex = 34
        Me.jenis_minuman.Text = "jabatan"
        '
        'txtNamaPetugas
        '
        Me.txtNamaPetugas.Location = New System.Drawing.Point(207, 173)
        Me.txtNamaPetugas.Name = "txtNamaPetugas"
        Me.txtNamaPetugas.Size = New System.Drawing.Size(128, 20)
        Me.txtNamaPetugas.TabIndex = 41
        '
        'nama_minuman
        '
        Me.nama_minuman.AutoSize = True
        Me.nama_minuman.Location = New System.Drawing.Point(239, 148)
        Me.nama_minuman.Name = "nama_minuman"
        Me.nama_minuman.Size = New System.Drawing.Size(77, 13)
        Me.nama_minuman.TabIndex = 35
        Me.nama_minuman.Text = "nama_petugas"
        '
        'txtIdPetugas
        '
        Me.txtIdPetugas.Location = New System.Drawing.Point(207, 125)
        Me.txtIdPetugas.Name = "txtIdPetugas"
        Me.txtIdPetugas.Size = New System.Drawing.Size(128, 20)
        Me.txtIdPetugas.TabIndex = 42
        '
        'id_petugas
        '
        Me.id_petugas.AutoSize = True
        Me.id_petugas.Location = New System.Drawing.Point(257, 96)
        Me.id_petugas.Name = "id_petugas"
        Me.id_petugas.Size = New System.Drawing.Size(59, 13)
        Me.id_petugas.TabIndex = 36
        Me.id_petugas.Text = "id_petugas"
        '
        'dgv_petugas
        '
        Me.dgv_petugas.AllowUserToAddRows = False
        Me.dgv_petugas.AllowUserToDeleteRows = False
        Me.dgv_petugas.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.dgv_petugas.BackgroundColor = System.Drawing.SystemColors.Menu
        Me.dgv_petugas.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgv_petugas.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.Column1, Me.Column3, Me.Column4, Me.Column5, Me.Column2})
        Me.dgv_petugas.Location = New System.Drawing.Point(341, 96)
        Me.dgv_petugas.MultiSelect = False
        Me.dgv_petugas.Name = "dgv_petugas"
        Me.dgv_petugas.ReadOnly = True
        Me.dgv_petugas.RowHeadersVisible = False
        Me.dgv_petugas.Size = New System.Drawing.Size(553, 209)
        Me.dgv_petugas.TabIndex = 30
        '
        'Column1
        '
        Me.Column1.DataPropertyName = "id_petugas"
        Me.Column1.HeaderText = "id_petugas"
        Me.Column1.Name = "Column1"
        Me.Column1.ReadOnly = True
        '
        'Column3
        '
        Me.Column3.DataPropertyName = "nama_petugas"
        Me.Column3.HeaderText = "nama_petugas"
        Me.Column3.Name = "Column3"
        Me.Column3.ReadOnly = True
        '
        'Column4
        '
        Me.Column4.DataPropertyName = "jabatan"
        Me.Column4.HeaderText = "jabatan"
        Me.Column4.Name = "Column4"
        Me.Column4.ReadOnly = True
        '
        'Column5
        '
        Me.Column5.DataPropertyName = "shift"
        Me.Column5.HeaderText = "shift"
        Me.Column5.Name = "Column5"
        Me.Column5.ReadOnly = True
        '
        'Column2
        '
        Me.Column2.DataPropertyName = "no_hp"
        Me.Column2.HeaderText = "no_hp"
        Me.Column2.Name = "Column2"
        Me.Column2.ReadOnly = True
        '
        'PictureBox2
        '
        Me.PictureBox2.BackColor = System.Drawing.Color.Transparent
        Me.PictureBox2.Image = Global.WindowsApp8.My.Resources.Resources.b4359073fd138921c60591454f730f3f
        Me.PictureBox2.Location = New System.Drawing.Point(422, -34)
        Me.PictureBox2.Name = "PictureBox2"
        Me.PictureBox2.Size = New System.Drawing.Size(322, 105)
        Me.PictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.PictureBox2.TabIndex = 29
        Me.PictureBox2.TabStop = False
        '
        'btnbuang
        '
        Me.btnbuang.Image = Global.WindowsApp8.My.Resources.Resources.trash
        Me.btnbuang.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnbuang.Location = New System.Drawing.Point(771, 332)
        Me.btnbuang.Name = "btnbuang"
        Me.btnbuang.Size = New System.Drawing.Size(113, 41)
        Me.btnbuang.TabIndex = 28
        Me.btnbuang.Text = "buang"
        Me.btnbuang.UseVisualStyleBackColor = True
        '
        'btnreset
        '
        Me.btnreset.BackColor = System.Drawing.Color.Red
        Me.btnreset.Image = Global.WindowsApp8.My.Resources.Resources.circular
        Me.btnreset.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnreset.Location = New System.Drawing.Point(644, 332)
        Me.btnreset.Name = "btnreset"
        Me.btnreset.Size = New System.Drawing.Size(113, 41)
        Me.btnreset.TabIndex = 27
        Me.btnreset.Text = "reset"
        Me.btnreset.UseVisualStyleBackColor = False
        '
        'btnedit
        '
        Me.btnedit.BackColor = System.Drawing.Color.Gold
        Me.btnedit.Image = Global.WindowsApp8.My.Resources.Resources.edit__1_
        Me.btnedit.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnedit.Location = New System.Drawing.Point(525, 332)
        Me.btnedit.Name = "btnedit"
        Me.btnedit.Size = New System.Drawing.Size(113, 41)
        Me.btnedit.TabIndex = 26
        Me.btnedit.Text = "edit"
        Me.btnedit.UseVisualStyleBackColor = False
        '
        'btnsimpan
        '
        Me.btnsimpan.BackColor = System.Drawing.Color.DodgerBlue
        Me.btnsimpan.Image = Global.WindowsApp8.My.Resources.Resources.bookmark
        Me.btnsimpan.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnsimpan.Location = New System.Drawing.Point(386, 332)
        Me.btnsimpan.Name = "btnsimpan"
        Me.btnsimpan.Size = New System.Drawing.Size(113, 41)
        Me.btnsimpan.TabIndex = 25
        Me.btnsimpan.Text = "simpan"
        Me.btnsimpan.UseVisualStyleBackColor = False
        '
        'PictureBox1
        '
        Me.PictureBox1.BackColor = System.Drawing.Color.Transparent
        Me.PictureBox1.Image = Global.WindowsApp8.My.Resources.Resources.Professional_Anime_Waiter_Holding_a_Serving_Tray_Stock_Vector
        Me.PictureBox1.Location = New System.Drawing.Point(81, -13)
        Me.PictureBox1.Name = "PictureBox1"
        Me.PictureBox1.Size = New System.Drawing.Size(144, 132)
        Me.PictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.PictureBox1.TabIndex = 24
        Me.PictureBox1.TabStop = False
        '
        'petugas
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackgroundImage = Global.WindowsApp8.My.Resources.Resources.Gemini_Generated_Image_qqf9s1qqf9s1qqf9
        Me.ClientSize = New System.Drawing.Size(896, 521)
        Me.Controls.Add(Me.txtNoHp)
        Me.Controls.Add(Me.txtShift)
        Me.Controls.Add(Me.txtJabatan)
        Me.Controls.Add(Me.ukuran)
        Me.Controls.Add(Me.penyajian)
        Me.Controls.Add(Me.jenis_minuman)
        Me.Controls.Add(Me.txtNamaPetugas)
        Me.Controls.Add(Me.nama_minuman)
        Me.Controls.Add(Me.txtIdPetugas)
        Me.Controls.Add(Me.id_petugas)
        Me.Controls.Add(Me.dgv_petugas)
        Me.Controls.Add(Me.PictureBox2)
        Me.Controls.Add(Me.btnbuang)
        Me.Controls.Add(Me.btnreset)
        Me.Controls.Add(Me.btnedit)
        Me.Controls.Add(Me.btnsimpan)
        Me.Controls.Add(Me.PictureBox1)
        Me.Name = "petugas"
        Me.Text = "petugas"
        CType(Me.dgv_petugas, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PictureBox2, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents txtNoHp As TextBox
    Friend WithEvents txtShift As TextBox
    Friend WithEvents txtJabatan As TextBox
    Friend WithEvents ukuran As Label
    Friend WithEvents penyajian As Label
    Friend WithEvents jenis_minuman As Label
    Friend WithEvents txtNamaPetugas As TextBox
    Friend WithEvents nama_minuman As Label
    Friend WithEvents txtIdPetugas As TextBox
    Friend WithEvents id_petugas As Label
    Friend WithEvents dgv_petugas As DataGridView
    Friend WithEvents PictureBox2 As PictureBox
    Friend WithEvents btnbuang As Button
    Friend WithEvents btnreset As Button
    Friend WithEvents btnedit As Button
    Friend WithEvents btnsimpan As Button
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents Column1 As DataGridViewTextBoxColumn
    Friend WithEvents Column3 As DataGridViewTextBoxColumn
    Friend WithEvents Column4 As DataGridViewTextBoxColumn
    Friend WithEvents Column5 As DataGridViewTextBoxColumn
    Friend WithEvents Column2 As DataGridViewTextBoxColumn
End Class
