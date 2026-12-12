<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class menu_makanan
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
        Me.dgv_menumakanan = New System.Windows.Forms.DataGridView()
        Me.Column1 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Column3 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Column4 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Column5 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.id_makanan = New System.Windows.Forms.Label()
        Me.txtIdMakanan = New System.Windows.Forms.TextBox()
        Me.nama_makanan = New System.Windows.Forms.Label()
        Me.txtNamaMakanan = New System.Windows.Forms.TextBox()
        Me.tingkat_pedas = New System.Windows.Forms.Label()
        Me.txtTingkatPedas = New System.Windows.Forms.TextBox()
        Me.txtHarga = New System.Windows.Forms.TextBox()
        Me.harga = New System.Windows.Forms.Label()
        Me.PictureBox1 = New System.Windows.Forms.PictureBox()
        Me.btnsimpan = New System.Windows.Forms.Button()
        Me.btnedit = New System.Windows.Forms.Button()
        Me.btnreset = New System.Windows.Forms.Button()
        Me.btnbuang = New System.Windows.Forms.Button()
        Me.PictureBox2 = New System.Windows.Forms.PictureBox()
        CType(Me.dgv_menumakanan, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PictureBox2, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'dgv_menumakanan
        '
        Me.dgv_menumakanan.AllowUserToAddRows = False
        Me.dgv_menumakanan.AllowUserToDeleteRows = False
        Me.dgv_menumakanan.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.dgv_menumakanan.BackgroundColor = System.Drawing.SystemColors.Menu
        Me.dgv_menumakanan.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgv_menumakanan.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.Column1, Me.Column3, Me.Column4, Me.Column5})
        Me.dgv_menumakanan.Location = New System.Drawing.Point(335, 70)
        Me.dgv_menumakanan.MultiSelect = False
        Me.dgv_menumakanan.Name = "dgv_menumakanan"
        Me.dgv_menumakanan.ReadOnly = True
        Me.dgv_menumakanan.RowHeadersVisible = False
        Me.dgv_menumakanan.Size = New System.Drawing.Size(455, 324)
        Me.dgv_menumakanan.TabIndex = 0
        '
        'Column1
        '
        Me.Column1.DataPropertyName = "id_makanan"
        Me.Column1.HeaderText = "id_makanan"
        Me.Column1.Name = "Column1"
        Me.Column1.ReadOnly = True
        '
        'Column3
        '
        Me.Column3.DataPropertyName = "nama_makanan"
        Me.Column3.HeaderText = "nama_makanan"
        Me.Column3.Name = "Column3"
        Me.Column3.ReadOnly = True
        '
        'Column4
        '
        Me.Column4.DataPropertyName = "tingkat_pedas"
        Me.Column4.HeaderText = "tingkat_pedas"
        Me.Column4.Name = "Column4"
        Me.Column4.ReadOnly = True
        '
        'Column5
        '
        Me.Column5.DataPropertyName = "harga"
        Me.Column5.HeaderText = "harga"
        Me.Column5.Name = "Column5"
        Me.Column5.ReadOnly = True
        '
        'id_makanan
        '
        Me.id_makanan.AutoSize = True
        Me.id_makanan.Location = New System.Drawing.Point(220, 175)
        Me.id_makanan.Name = "id_makanan"
        Me.id_makanan.Size = New System.Drawing.Size(65, 13)
        Me.id_makanan.TabIndex = 1
        Me.id_makanan.Text = "id_makanan"
        '
        'txtIdMakanan
        '
        Me.txtIdMakanan.Location = New System.Drawing.Point(188, 204)
        Me.txtIdMakanan.Name = "txtIdMakanan"
        Me.txtIdMakanan.Size = New System.Drawing.Size(128, 20)
        Me.txtIdMakanan.TabIndex = 2
        '
        'nama_makanan
        '
        Me.nama_makanan.AutoSize = True
        Me.nama_makanan.Location = New System.Drawing.Point(216, 236)
        Me.nama_makanan.Name = "nama_makanan"
        Me.nama_makanan.Size = New System.Drawing.Size(83, 13)
        Me.nama_makanan.TabIndex = 1
        Me.nama_makanan.Text = "nama_makanan"
        '
        'txtNamaMakanan
        '
        Me.txtNamaMakanan.Location = New System.Drawing.Point(188, 264)
        Me.txtNamaMakanan.Name = "txtNamaMakanan"
        Me.txtNamaMakanan.Size = New System.Drawing.Size(128, 20)
        Me.txtNamaMakanan.TabIndex = 2
        '
        'tingkat_pedas
        '
        Me.tingkat_pedas.AutoSize = True
        Me.tingkat_pedas.Location = New System.Drawing.Point(220, 293)
        Me.tingkat_pedas.Name = "tingkat_pedas"
        Me.tingkat_pedas.Size = New System.Drawing.Size(74, 13)
        Me.tingkat_pedas.TabIndex = 1
        Me.tingkat_pedas.Text = "tingkat_pedas"
        '
        'txtTingkatPedas
        '
        Me.txtTingkatPedas.Location = New System.Drawing.Point(188, 323)
        Me.txtTingkatPedas.Name = "txtTingkatPedas"
        Me.txtTingkatPedas.Size = New System.Drawing.Size(128, 20)
        Me.txtTingkatPedas.TabIndex = 2
        '
        'txtHarga
        '
        Me.txtHarga.Location = New System.Drawing.Point(188, 374)
        Me.txtHarga.Name = "txtHarga"
        Me.txtHarga.Size = New System.Drawing.Size(128, 20)
        Me.txtHarga.TabIndex = 2
        '
        'harga
        '
        Me.harga.AutoSize = True
        Me.harga.Location = New System.Drawing.Point(237, 346)
        Me.harga.Name = "harga"
        Me.harga.Size = New System.Drawing.Size(34, 13)
        Me.harga.TabIndex = 1
        Me.harga.Text = "harga"
        '
        'PictureBox1
        '
        Me.PictureBox1.BackColor = System.Drawing.Color.Transparent
        Me.PictureBox1.Image = Global.WindowsApp8.My.Resources.Resources._12
        Me.PictureBox1.Location = New System.Drawing.Point(201, 77)
        Me.PictureBox1.Name = "PictureBox1"
        Me.PictureBox1.Size = New System.Drawing.Size(115, 95)
        Me.PictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.PictureBox1.TabIndex = 3
        Me.PictureBox1.TabStop = False
        '
        'btnsimpan
        '
        Me.btnsimpan.BackColor = System.Drawing.Color.DodgerBlue
        Me.btnsimpan.Image = Global.WindowsApp8.My.Resources.Resources.bookmark
        Me.btnsimpan.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnsimpan.Location = New System.Drawing.Point(240, 420)
        Me.btnsimpan.Name = "btnsimpan"
        Me.btnsimpan.Size = New System.Drawing.Size(113, 41)
        Me.btnsimpan.TabIndex = 4
        Me.btnsimpan.Text = "simpan"
        Me.btnsimpan.UseVisualStyleBackColor = False
        '
        'btnedit
        '
        Me.btnedit.BackColor = System.Drawing.Color.Gold
        Me.btnedit.Image = Global.WindowsApp8.My.Resources.Resources.edit__1_
        Me.btnedit.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnedit.Location = New System.Drawing.Point(404, 420)
        Me.btnedit.Name = "btnedit"
        Me.btnedit.Size = New System.Drawing.Size(113, 41)
        Me.btnedit.TabIndex = 5
        Me.btnedit.Text = "edit"
        Me.btnedit.UseVisualStyleBackColor = False
        '
        'btnreset
        '
        Me.btnreset.BackColor = System.Drawing.Color.Red
        Me.btnreset.Image = Global.WindowsApp8.My.Resources.Resources.circular
        Me.btnreset.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnreset.Location = New System.Drawing.Point(545, 420)
        Me.btnreset.Name = "btnreset"
        Me.btnreset.Size = New System.Drawing.Size(113, 41)
        Me.btnreset.TabIndex = 6
        Me.btnreset.Text = "reset"
        Me.btnreset.UseVisualStyleBackColor = False
        '
        'btnbuang
        '
        Me.btnbuang.Image = Global.WindowsApp8.My.Resources.Resources.trash
        Me.btnbuang.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnbuang.Location = New System.Drawing.Point(687, 420)
        Me.btnbuang.Name = "btnbuang"
        Me.btnbuang.Size = New System.Drawing.Size(113, 41)
        Me.btnbuang.TabIndex = 7
        Me.btnbuang.Text = "buang"
        Me.btnbuang.UseVisualStyleBackColor = True
        '
        'PictureBox2
        '
        Me.PictureBox2.BackColor = System.Drawing.Color.Transparent
        Me.PictureBox2.Image = Global.WindowsApp8.My.Resources.Resources.b4359073fd138921c60591454f730f3f
        Me.PictureBox2.Location = New System.Drawing.Point(-28, -25)
        Me.PictureBox2.Name = "PictureBox2"
        Me.PictureBox2.Size = New System.Drawing.Size(322, 105)
        Me.PictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.PictureBox2.TabIndex = 8
        Me.PictureBox2.TabStop = False
        '
        'menu_makanan
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackgroundImage = Global.WindowsApp8.My.Resources.Resources.Gemini_Generated_Image_j7uyrxj7uyrxj7uy
        Me.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.ClientSize = New System.Drawing.Size(874, 507)
        Me.Controls.Add(Me.PictureBox2)
        Me.Controls.Add(Me.btnbuang)
        Me.Controls.Add(Me.btnreset)
        Me.Controls.Add(Me.btnedit)
        Me.Controls.Add(Me.btnsimpan)
        Me.Controls.Add(Me.PictureBox1)
        Me.Controls.Add(Me.txtHarga)
        Me.Controls.Add(Me.txtTingkatPedas)
        Me.Controls.Add(Me.harga)
        Me.Controls.Add(Me.tingkat_pedas)
        Me.Controls.Add(Me.txtNamaMakanan)
        Me.Controls.Add(Me.nama_makanan)
        Me.Controls.Add(Me.txtIdMakanan)
        Me.Controls.Add(Me.id_makanan)
        Me.Controls.Add(Me.dgv_menumakanan)
        Me.Name = "menu_makanan"
        Me.Text = "menu_makanan"
        CType(Me.dgv_menumakanan, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PictureBox2, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents dgv_menumakanan As DataGridView
    Friend WithEvents Column1 As DataGridViewTextBoxColumn
    Friend WithEvents Column3 As DataGridViewTextBoxColumn
    Friend WithEvents Column4 As DataGridViewTextBoxColumn
    Friend WithEvents Column5 As DataGridViewTextBoxColumn
    Friend WithEvents id_makanan As Label
    Friend WithEvents txtIdMakanan As TextBox
    Friend WithEvents nama_makanan As Label
    Friend WithEvents txtNamaMakanan As TextBox
    Friend WithEvents tingkat_pedas As Label
    Friend WithEvents txtTingkatPedas As TextBox
    Friend WithEvents txtHarga As TextBox
    Friend WithEvents harga As Label
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents btnsimpan As Button
    Friend WithEvents btnedit As Button
    Friend WithEvents btnreset As Button
    Friend WithEvents btnbuang As Button
    Friend WithEvents PictureBox2 As PictureBox
End Class
